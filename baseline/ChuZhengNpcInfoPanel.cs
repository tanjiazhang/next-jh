using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChuZhengNpcInfoPanel : MonoBehaviour
{
	[SerializeField]
	private Image img_Icon;

	[Space]
	[SerializeField]
	private Slider slider_Money;

	[SerializeField]
	private TextMeshProUGUI txt_Money;

	[SerializeField]
	private Slider slider_Food;

	[SerializeField]
	private TextMeshProUGUI txt_Food;

	[Space]
	[SerializeField]
	private TextMeshProUGUI txt_Name;

	[SerializeField]
	private TextMeshProUGUI[] txt_AttriValue;

	[SerializeField]
	private TextMeshProUGUI[] txt_WuXingValue;

	[SerializeField]
	private Toggle toggle_ZhaoShi;

	[SerializeField]
	private Toggle toggle_BeiDong;

	[SerializeField]
	private ScrollRect scoll_Skill;

	[SerializeField]
	private UIItemGrid grid_Skill;

	private MenPaiChuZhengPanel BasePanel;

	private NpcEntity m_Entity;

	public int Money => (int)slider_Money.value;

	public int Food => (int)slider_Food.value;

	private void Awake()
	{
		slider_Money.value = 0f;
		slider_Food.value = 0f;
		txt_Money.SetLocalText(string.Empty);
		txt_Food.SetLocalText(string.Empty);
		slider_Money.onValueChanged.AddListener(OnSliderMoneyValueChange);
		slider_Food.onValueChanged.AddListener(OnSliderFoodValueChange);
		toggle_ZhaoShi.onValueChanged.AddListener(OnToggleZhaoShiValueChange);
		toggle_BeiDong.onValueChanged.AddListener(OnToggleBeiDongValueChange);
	}

	public void OpenPanel(long npcId)
	{
		base.gameObject.SetActivate(active: true);
		if (BasePanel == null)
		{
			BasePanel = GetComponentInParent<MenPaiChuZhengPanel>();
		}
		if (npcId == 0L)
		{
			ClosePanel();
			return;
		}
		m_Entity = WorldManager.Instance.GetEntity(npcId) as NpcEntity;
		if (m_Entity == null)
		{
			ClosePanel();
			return;
		}
		img_Icon.sprite = Tools.GetIconSprite(IconType.IT_CHATPORTRAIT, m_Entity.GetHeadIcon().ToString());
		txt_Name.SetLocalText(m_Entity.GetNpcName());
		slider_Money.maxValue = BasePanel.MaxMoney;
		slider_Food.maxValue = BasePanel.MaxFood;
		OnSliderMoneyValueChange(slider_Money.value);
		OnSliderFoodValueChange(slider_Food.value);
		ShowNpcAttri();
		if (!toggle_ZhaoShi.isOn)
		{
			toggle_ZhaoShi.isOn = true;
		}
		else
		{
			ShowNpcSkill(SpellType.ST_ZHAOSHI);
		}
	}

	public void ClosePanel(bool clearData = false)
	{
		base.gameObject.SetActivate(active: false);
		if (clearData)
		{
			slider_Money.value = 0f;
			slider_Food.value = 0f;
		}
	}

	private void ShowNpcAttri()
	{
		AttriManager attriManager = m_Entity.m_AttriManager;
		txt_AttriValue[0].SetLocalText(attriManager.GetAttriResult(AttriType.HpMax).ToString());
		txt_AttriValue[1].SetLocalText(attriManager.GetAttriResult(AttriType.MpMax).ToString());
		txt_AttriValue[2].SetLocalText(attriManager.GetAttriResult(AttriType.WaiAttack).ToString());
		txt_AttriValue[3].SetLocalText(attriManager.GetAttriResult(AttriType.NeiAttack).ToString());
		txt_AttriValue[4].SetLocalText(attriManager.GetAttriResult(AttriType.WaiDefence).ToString());
		txt_AttriValue[5].SetLocalText(attriManager.GetAttriResult(AttriType.NeiDefence).ToString());
		txt_WuXingValue[0].SetLocalText(attriManager.GetAttriResult(AttriType.Yin).ToString());
		txt_WuXingValue[1].SetLocalText(attriManager.GetAttriResult(AttriType.Yang).ToString());
		txt_WuXingValue[2].SetLocalText(attriManager.GetAttriResult(AttriType.Gang).ToString());
		txt_WuXingValue[3].SetLocalText(attriManager.GetAttriResult(AttriType.Rou).ToString());
		txt_WuXingValue[4].SetLocalText(attriManager.GetAttriResult(AttriType.Du).ToString());
	}

	private void OnToggleZhaoShiValueChange(bool isOn)
	{
		if (isOn)
		{
			ShowNpcSkill(SpellType.ST_ZHAOSHI);
		}
	}

	private void OnToggleBeiDongValueChange(bool isOn)
	{
		if (isOn)
		{
			ShowNpcSkill(SpellType.ST_AOYI);
		}
	}

	private void ShowNpcSkill(SpellType spellType)
	{
		List<long> equipSpell = m_Entity.m_SpellManager.GetEquipSpell(spellType, m_Entity.m_SpellManager.curTaoluType);
		List<UIItemData> list = new List<UIItemData>();
		ChuZhengNpcSkillItemData chuZhengNpcSkillItemData = null;
		foreach (long item in equipSpell)
		{
			chuZhengNpcSkillItemData = new ChuZhengNpcSkillItemData();
			chuZhengNpcSkillItemData.spellId = item;
			list.Add(chuZhengNpcSkillItemData);
		}
		scoll_Skill.content.anchoredPosition = Vector2.zero;
		grid_Skill.DataProvider = list;
	}

	private void OnSliderMoneyValueChange(float value)
	{
		txt_Money.SetLocalText($"{slider_Money.value}/{slider_Money.maxValue}");
	}

	private void OnSliderFoodValueChange(float value)
	{
		txt_Food.SetLocalText($"{(int)slider_Food.value}/{slider_Food.maxValue}");
	}
}
