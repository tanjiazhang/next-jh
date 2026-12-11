using System;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MifaItem : UIItemSlot
{
	public MiFaSelectView selectView;

	private RectTransform selectedImage;

	private RectTransform hoverImage;

	private Image icon;

	private new TextMeshProUGUI name;

	private TextMeshProUGUI xinFaText;

	public AssisantXinfaItemData itemData;

	private Color xinFaTextDefaultColor;

	private Color xinFaTextSelectedColor;

	protected override void Awake()
	{
		base.Awake();
		selectedImage = base.transform.FindChildCustom("SelectedImage") as RectTransform;
		if (selectedImage != null)
		{
			mSelectSprite = selectedImage.GetComponent<Image>();
		}
		hoverImage = base.transform.FindChildCustom("HoverImage") as RectTransform;
		hoverImage.SetActivate(active: false);
		icon = base.transform.FindChildCustom("IconBg/Icon").GetComponent<Image>();
		name = base.transform.FindChildCustom("XinFaName").GetComponent<TextMeshProUGUI>();
		xinFaText = base.transform.FindChildCustom("XinFaText").GetComponent<TextMeshProUGUI>();
		xinFaText.color = xinFaTextDefaultColor;
		PointerInOutClickComponnet orAddComponent = base.transform.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent.On_MouseClick = (Action<PointerEventData>)Delegate.Combine(orAddComponent.On_MouseClick, (Action<PointerEventData>)delegate
		{
			OnClickItem();
		});
		orAddComponent.On_MouseIn = (Action<PointerEventData>)Delegate.Combine(orAddComponent.On_MouseIn, (Action<PointerEventData>)delegate
		{
			hoverImage.gameObject.SetActive(value: true);
		});
		orAddComponent.On_MouseOut = (Action<PointerEventData>)Delegate.Combine(orAddComponent.On_MouseOut, (Action<PointerEventData>)delegate
		{
			hoverImage.gameObject.SetActive(value: false);
		});
		ColorUtility.TryParseHtmlString("#9a9a9a", out xinFaTextDefaultColor);
		ColorUtility.TryParseHtmlString("#141313", out xinFaTextSelectedColor);
	}

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<AssisantXinfaItemData>();
		if (itemData != null)
		{
			SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(itemData.xinfaId);
			if (spellProtype != null)
			{
				icon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, spellProtype.icon);
				name.SetLocalText(SpellPrototype.GetNameStr(spellProtype.id));
			}
		}
	}

	protected override void OnSelected()
	{
		base.OnSelected();
		selectView.SelectXinFa(itemData);
	}
}
