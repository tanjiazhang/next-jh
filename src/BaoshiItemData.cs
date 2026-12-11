using SweetPotato;
using UnityEngine.UI;

public class BaoshiItemData : UIItemSlot
{
	public UpEquipView upEquipView;

	public ItemPrototype itemData;

	public Text nameText;

	public Button xiangqian;

	public Text des;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<ItemPrototype>();
		if (itemData != null)
		{
			if (nameText != null)
			{
				nameText.text = ItemPrototype.GetNameStr(itemData);
			}
			if (itemData.icon != null)
			{
				base.transform.Find("icon").GetComponent<Image>().sprite = Tools.GetIconSprite(IconType.IT_ITEM, itemData.icon);
			}
			else
			{
				base.transform.Find("icon").GetComponent<Image>().sprite = GetComponent<Image>().sprite;
			}
		}
	}

	protected override void OnSelected()
	{
	}
}
