using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using frame8.Logic.Misc.Other.Extensions;

public class XiaYunLuViewBaiHuaHolder : UIItemSlotHolder
{
	public TextMeshProUGUI nameText;

	public TextMeshProUGUI haoganText;

	public Image haoganFill;

	public TextMeshProUGUI chenghaoText;

	public TextMeshProUGUI rankText;

	private XiaYunLuViewBaiHuaListItemModel m_Model;

	private XiaYunLuView m_XiaYunLuView;

	public override void CollectViews()
	{
		base.CollectViews();
		selectImage = views.FindChildGameObjectRecursively("highlight");
		if (selectImage != null)
		{
			selectImage.gameObject.SetActive(value: false);
		}
		m_XiaYunLuView = FormManager.Instance.Find("XiaYunLuView") as XiaYunLuView;
		views.GetComponentAtPath<TextMeshProUGUI>("name", out nameText);
		views.GetComponentAtPath<TextMeshProUGUI>("haoganval", out haoganText);
		views.GetComponentAtPath<Image>("Slider/Fill", out haoganFill);
		views.GetComponentAtPath<TextMeshProUGUI>("owner", out chenghaoText);
		views.GetComponentAtPath<TextMeshProUGUI>("rankicon/num", out rankText);
		views.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
		{
			OnClickItem();
		};
	}

	protected override void OnSelected()
	{
		base.OnSelected();
		m_XiaYunLuView.OnClickBtnBaiHua(m_Model.guid, ItemIndex + 1);
	}

	protected override void OnDeselected()
	{
		base.OnDeselected();
	}

	public override void UpdateFromModel(UIItemData model)
	{
		m_Model = model as XiaYunLuViewBaiHuaListItemModel;
		if (!(WorldManager.Instance.GetEntity(m_Model.guid) is NpcEntity npcEntity))
		{
			if (m_Model.guid != 0L)
			{
				Debuger.LogError($"id={m_Model.guid}的npc不存在！！！");
			}
			nameText.SetLocalText("??");
			haoganFill.fillAmount = 0f;
			haoganText.SetLocalText("<color=#f0f0f0>??</color>");
			rankText.SetLocalText("??");
			chenghaoText.SetLocalText("??");
			return;
		}
		nameText.SetLocalText(npcEntity.GetNpcName());
		int haoganValue = RelationShipManager.Instance.GetHaoganValue(WorldManager.Instance.m_PlayerEntity.guid, m_Model.guid);
		haoganFill.fillAmount = (float)Mathf.Clamp(Mathf.Abs(haoganValue), 0, 100) * 1f / 100f;
		haoganText.SetLocalText($"{haoganValue}");
		chenghaoText.SetLocalText(DataManager.ParseString(null, npcEntity.titleId));
		if (string.IsNullOrEmpty(chenghaoText.text))
		{
			chenghaoText.SetLocalText("??");
		}
		rankText.SetLocalText($"{ItemIndex + 1}");
		ColorUtility.TryParseHtmlString((haoganValue < 0) ? "#575e63" : "#955c5c", out var color);
		haoganText.color = color;
		haoganFill.sprite = (Adapter as XiaYunLuViewBaiHuaListAdapter).haoganSprites[(haoganValue <= 0) ? 1 : 0];
	}
}
