using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ShuangXiuMedicineView : UIItemSlotHolder
{
	private ShuangXiuMedicineData m_Data;

	private GameObject go_NotUse;

	private GameObject go_Use;

	private Image img_Icon;

	private TextMeshProUGUI txt_Amount;

	private GameObject go_LackMask;

	private Image img_Select;

	public override void CollectViews()
	{
		base.CollectViews();
		go_NotUse = views.Find("NotUse").gameObject;
		go_Use = views.Find("Use").gameObject;
		img_Icon = views.Find("Use/Icon").GetComponent<Image>();
		txt_Amount = views.Find("Use/Txt_Amount").GetComponent<TextMeshProUGUI>();
		go_LackMask = views.Find("Use/LackMask").gameObject;
		img_Select = views.Find("Select").GetComponent<Image>();
		img_Select.SetActivate(active: false);
		selectImage = img_Select.gameObject;
		PointerInOutClickComponnet orAddComponent = views.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent.On_MouseIn = OnPointerEnter;
		orAddComponent.On_MouseOut = OnPointerExit;
		orAddComponent.On_MouseClick = OnPointerClick;
	}

	public override void UpdateFromModel(UIItemData model)
	{
		m_Data = model as ShuangXiuMedicineData;
		if (m_Data.itemId == -1)
		{
			go_NotUse.SetActive(value: true);
			go_Use.SetActive(value: false);
			return;
		}
		ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(m_Data.itemId);
		go_NotUse.SetActivate(active: false);
		go_Use.SetActive(value: true);
		img_Icon.sprite = Tools.GetIconSprite(IconType.IT_ITEM, itemPrototype.icon);
		int itemCount = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(itemPrototype.itemId);
		txt_Amount.SetLocalText($"{itemCount}/{m_Data.costAmount}");
		go_LackMask.SetActivate(itemCount < m_Data.costAmount);
	}

	public override void OnClickItem()
	{
		if (m_Data != null && !base.IsSelected)
		{
			base.OnClickItem();
			ShuangXiuView.Instance.SelectMedicine(m_Data.itemId);
			Color color = img_Select.color;
			color.a = 1f;
			img_Select.color = color;
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (!base.IsSelected)
		{
			img_Select.SetActivate(active: true);
			Color color = img_Select.color;
			color.a = 0.55f;
			img_Select.color = color;
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (!base.IsSelected)
		{
			img_Select.SetActivate(active: false);
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		OnClickItem();
	}
}
