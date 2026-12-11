using SweetPotato;
using UnityEngine.UI;

public class BaoshiEnchanceItemSlot : EnhanceItemSlot
{
	public UpEquipView upEquipView;

	public Item itemData;

	public Text nameText;

	public Image imageShadow;

	public Text des;

	public Button xiangqian;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<Item>();
		if (itemData != null)
		{
			if (nameText != null)
			{
				nameText.text = ItemPrototype.GetNameStr(itemData.GetItemPro()) + "x" + itemData.GetOverlap();
			}
			if (image != null)
			{
				image.sprite = Tools.GetIconSprite(IconType.IT_ITEM, itemData.GetItemPro().icon);
			}
		}
	}

	protected override void OnSelected()
	{
	}
}
