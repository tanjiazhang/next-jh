using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class YongLingItemSlot : UIItemSlot, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public Transform hoverTipPos;

	public Image icon;

	public TextMeshProUGUI text;

	public YongLingItemData itemData;

	private SpellPrototype spellPrototype;

	public void OnPointerEnter(PointerEventData eventData)
	{
	}

	public void OnPointerExit(PointerEventData eventData)
	{
	}

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<YongLingItemData>();
		if (itemData == null)
		{
			return;
		}
		spellPrototype = SpellPrototype.GetSpellProtype(itemData.spellId);
		if (spellPrototype != null)
		{
			if (icon != null)
			{
				icon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, spellPrototype.icon);
			}
			if (text != null)
			{
				text.SetLocalText(SpellPrototype.GetNameStr(itemData.spellId));
			}
		}
	}

	protected override void OnSelected()
	{
		base.OnSelected();
		if (itemData != null)
		{
			_ = spellPrototype;
		}
	}
}
