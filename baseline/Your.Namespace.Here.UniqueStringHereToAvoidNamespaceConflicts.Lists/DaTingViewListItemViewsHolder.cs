using System.Collections.Generic;
using System.Linq;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using frame8.Logic.Misc.Other.Extensions;

namespace Your.Namespace.Here.UniqueStringHereToAvoidNamespaceConflicts.Lists;

public class DaTingViewListItemViewsHolder : UIItemSlotHolder
{
	public Transform selectGO;

	public Transform equipGO;

	public Image qualityImg;

	public Image iconImg;

	public Image typeImg;

	public TextMeshProUGUI nameText;

	public RectTransform nameBg;

	public TextMeshProUGUI priceText;

	public Button btn;

	private Item m_Data;

	private int costMoney;

	public override void CollectViews()
	{
		base.CollectViews();
		views.GetComponentAtPath<Transform>("select", out selectGO);
		selectImage = views.FindChildGameObjectRecursively("select");
		views.GetComponentAtPath<Transform>("equip", out equipGO);
		views.GetComponentAtPath<Image>("quality", out qualityImg);
		views.GetComponentAtPath<Image>("icon", out iconImg);
		views.GetComponentAtPath<Image>("type", out typeImg);
		views.GetComponentAtPath<TextMeshProUGUI>("nameBg/name", out nameText);
		views.GetComponentAtPath<RectTransform>("nameBg", out nameBg);
		views.GetComponentAtPath<TextMeshProUGUI>("price", out priceText);
		PointerInOutClickComponnet orAddComponent = views.GetOrAddComponent<PointerInOutClickComponnet>();
		if (!AppGame.Instance.m_MobileTest)
		{
			orAddComponent.On_MouseIn = OnPointerEnter;
			orAddComponent.On_MouseOut = OnPointerExit;
			orAddComponent.On_MouseClick = OnPointerClick;
		}
		else
		{
			orAddComponent.On_MouseClick = delegate(PointerEventData e)
			{
				OnPointerClick(e);
				OnPointerEnter(e);
			};
		}
	}

	public override void OnClickItem()
	{
		base.OnClickItem();
		if (m_Data != null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogFormat($"OnClickItem {m_Data.GetItemPro().itemId}");
			}
			DaTingView.Instance.OnItemSelect(m_Data, costMoney);
			(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).m_QuestRewardItemTip.HideItemTip();
			CommonTipView.Instance.ShowItemDetail(null, Input.mousePosition);
		}
	}

	public override void UpdateFromModel(UIItemData model)
	{
		Item item = new Item();
		item = (m_Data = (model as DaTingViewListItemModel).m_ItemProp);
		equipGO.SetActivate(item.IsEquiped_NOS);
		iconImg.sprite = item.Icon_NOS();
		typeImg.SetActivate(active: true);
		if (item.IsEquip_NOS)
		{
			typeImg.sprite = item.WeaponTypeIcon_NOS();
		}
		else
		{
			typeImg.sprite = item.ItemTypeIcon_NOS();
		}
		DaTingItems daTingItems = (from e in DaTingItems.mTemplateList
			where e.Value.npcId == 0 || e.Value.npcId == DaTingView.Instance.m_FromNpc.protoGuid
			where e.Value.itemId == m_Data.m_pProtoId
			select e.Value).FirstOrDefault();
		if (daTingItems != null)
		{
			costMoney = DaTingItems.GetCostMoney(daTingItems.id);
			int attriResult = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.BuYeJingPoint);
			costMoney -= Mathf.CeilToInt((float)costMoney * WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.DatingReduceMoney, attriResult));
		}
		priceText.SetLocalText(costMoney.ToString());
		string text = m_Data.Name_NOS;
		if (text.Length >= 7)
		{
			nameText.fontSize = 24f;
			text = text.Substring(0, 6) + "\n" + text.Substring(6);
		}
		else
		{
			nameText.fontSize = 27f;
		}
		nameText.SetLocalText(text);
		LayoutRebuilder.ForceRebuildLayoutImmediate(nameBg);
		if (AppGame.Instance.m_MobileTest)
		{
			qualityImg.sprite = RoleBagItemListHolder.GetIconByQua(m_Data.m_Quality);
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		OnClickItem();
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		ItemPrototype itemPro = m_Data.GetItemPro();
		if (itemPro != null)
		{
			if (itemPro.type == 1)
			{
				(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).m_QuestRewardItemTip.ShowItemTip(m_Data, mbFromDaTing: true);
				return;
			}
			Vector2 pos = (AppGame.Instance.m_MobileTest ? new Vector2(500f, 0f) : new Vector2(-500f, 0f));
			CommonTipView.Instance.ShowItemDetail(m_Data, pos, mbFromDaTing: true);
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (m_Data == null)
		{
			return;
		}
		ItemPrototype itemPro = m_Data.GetItemPro();
		if (itemPro != null)
		{
			if (itemPro.type == 1)
			{
				(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).m_QuestRewardItemTip.HideItemTip();
			}
			else
			{
				CommonTipView.Instance.ShowItemDetail(null, Input.mousePosition);
			}
		}
	}
}
