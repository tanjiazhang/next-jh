using SweetPotato;
using UnityEngine.UI;

public class characterbaoshiitem : UIItemSlot
{
	public ItemPrototype itemData;

	public Text nameText;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<ItemPrototype>();
		if (itemData != null)
		{
			if (nameText != null)
			{
				nameText.text = DataManager.GetStringLangById(itemData.useDesc);
			}
			if (itemData.icon != null)
			{
				base.transform.Find("icon").GetComponent<Image>().sprite = Tools.GetIconSprite(IconType.IT_ITEM, itemData.icon);
			}
			else
			{
				base.transform.Find("icon").GetComponent<Image>().sprite = base.transform.Find("image").GetComponent<Image>().sprite;
			}
		}
	}

	protected override void OnSelected()
	{
	}
}
