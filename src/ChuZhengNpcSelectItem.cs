using System.Collections.Generic;
using System.Linq;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChuZhengNpcSelectItem : MonoBehaviour
{
	[SerializeField]
	private Button btn_Self;

	[SerializeField]
	private Image img_Title;

	[SerializeField]
	private Image img_Select;

	[SerializeField]
	private Image img_Icon;

	[SerializeField]
	private TextMeshProUGUI txt_Name;

	[SerializeField]
	private TextMeshProUGUI txt_FenDuo;

	[SerializeField]
	private TextMeshProUGUI txt_ShenFen;

	[SerializeField]
	private Image img_JingJie;

	[SerializeField]
	private TextMeshProUGUI txt_ZhongCheng;

	[SerializeField]
	private TextMeshProUGUI txt_JianShu;

	[SerializeField]
	private TextMeshProUGUI txt_DaoFa;

	[SerializeField]
	private TextMeshProUGUI txt_QiangGun;

	[SerializeField]
	private TextMeshProUGUI txt_BoJi;

	[SerializeField]
	private TextMeshProUGUI txt_BinDao;

	private ChuZhengNpcSelectPanel BasePanel;

	private long m_NpcId;

	private List<TextMeshProUGUI> m_TxtList = new List<TextMeshProUGUI>();

	public long NpcId => m_NpcId;

	private void Awake()
	{
		btn_Self.onClick.AddListener(OnButtonSelfClick);
	}

	public void InitItem(long npcId)
	{
		if (BasePanel == null)
		{
			BasePanel = GetComponentInParent<ChuZhengNpcSelectPanel>();
		}
		m_NpcId = 0L;
		if (WorldManager.Instance.GetEntity(npcId) is NpcEntity npcEntity)
		{
			m_NpcId = npcId;
			img_Icon.sprite = Tools.GetIconSprite(IconType.IT_HEAD, npcEntity.GetHeadIcon().ToString());
			txt_Name.SetLocalText(npcEntity.GetNpcName());
			txt_ShenFen.SetLocalText(npcEntity.GenrePostName_NOS);
			img_JingJie.sprite = BasePanel.GetRealmSprite(npcEntity.jingjieGangLevel);
			txt_JianShu.SetLocalText(npcEntity.m_AttriManager.GetAttriResult(AttriType.JianShu).ToString());
			txt_DaoFa.SetLocalText(npcEntity.m_AttriManager.GetAttriResult(AttriType.DaoFa).ToString());
			txt_QiangGun.SetLocalText(npcEntity.m_AttriManager.GetAttriResult(AttriType.QiangGun).ToString());
			txt_BoJi.SetLocalText(npcEntity.m_AttriManager.GetAttriResult(AttriType.BoJi).ToString());
			txt_BinDao.SetLocalText(npcEntity.m_AttriManager.GetAttriResult(AttriType.BinXue).ToString());
			RefreshSelectState();
		}
	}

	public void RefreshSelectState()
	{
		img_Title.sprite = BasePanel.GetTitleSprite();
		bool flag = m_NpcId != 0L && BasePanel.SelectNpcId == m_NpcId;
		img_Title.SetActivate(flag);
		img_Select.SetActivate(flag);
		if (m_TxtList.Count == 0)
		{
			m_TxtList = GetComponentsInChildren<TextMeshProUGUI>().ToList();
		}
		ColorUtility.TryParseHtmlString(flag ? "#f0f0f0" : "#cecece", out var color);
		foreach (TextMeshProUGUI txt in m_TxtList)
		{
			txt.color = color;
		}
	}

	private void OnButtonSelfClick()
	{
		BasePanel.OnNpcItemSelect(m_NpcId);
	}
}
