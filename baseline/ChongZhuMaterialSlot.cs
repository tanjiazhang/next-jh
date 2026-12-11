using SweetPotato;
using UnityEngine.UI;

public class ChongZhuMaterialSlot : UIItemSlot
{
	public UpEquipView upEquipView;

	public Item itemData;

	public Text nameText;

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
			if (itemData.GetItemPro().icon != null)
			{
				base.transform.Find("icon").GetComponent<Image>().sprite = Tools.GetIconSprite(IconType.IT_ITEM, itemData.GetItemPro().icon);
			}
			else
			{
				base.transform.Find("icon").GetComponent<Image>().sprite = GetComponent<Image>().sprite;
			}
			if (itemData.GetOverlap() == 0)
			{
				base.transform.Find("iconless").gameObject.SetActive(value: true);
			}
		}
	}

	protected override void OnSelected()
	{
		base.OnSelected();
	}
}
