using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class ExchangeItemSlot : UIItemSlot
{
	public Text text1;

	public Text text2;

	public Text text3;

	public Item m_item;

	public Image icon;

	public Text nameText;

	public Text count;

	public Transform itemDetailPos;

	protected override void OnReset()
	{
		base.OnReset();
		m_item = GetItemData<Item>();
		if (text1 != null)
		{
			text1.text = ItemPrototype.GetNameStr(m_item.GetItemPro());
			text1.gameObject.SetActive(value: true);
		}
		if (text2 != null)
		{
			text2.text = m_item.GetItemPro().cost.ToString();
			text2.gameObject.SetActive(value: true);
		}
		if (text3 != null)
		{
			text3.text = m_item.GetOverlap().ToString();
			text3.gameObject.SetActive(value: true);
		}
		if (count != null)
		{
			int overlap = m_item.GetOverlap();
			count.text = overlap.ToString();
			count.gameObject.SetActive(overlap != 0);
		}
		if (icon != null)
		{
			Sprite sprite = null;
			if (m_item.GetItemPro() != null)
			{
				sprite = Tools.GetIconSprite(IconType.IT_ITEM, m_item.GetItemPro().icon);
				icon.sprite = sprite;
			}
			icon.gameObject.SetActive(sprite != null);
		}
	}

	protected override void OnSelected()
	{
		if (m_item != null)
		{
			base.OnSelected();
		}
	}
}
