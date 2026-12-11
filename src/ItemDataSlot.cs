using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemDataSlot : MonoBehaviour
{
	private Image itemType;

	private TextMeshProUGUI itemLevel;

	private Image itemIcon;

	private TextMeshProUGUI itemName;

	private Image line;

	public List<Sprite> sprites;

	public void Init(RectTransform root)
	{
		itemType = root.FindChildCustom<Image>("Type");
		itemLevel = root.FindChildCustom<TextMeshProUGUI>("Level");
		itemIcon = root.FindChildCustom<Image>("Icon");
		itemName = root.FindChildCustom<TextMeshProUGUI>("Name");
		line = root.FindChildCustom<Image>("Line");
	}

	public void UpdateFromModel(Item item)
	{
		itemIcon.sprite = item.Icon_NOS();
		itemIcon.SetActivate(itemIcon.sprite != null);
		if (item.IsEquip_NOS)
		{
			itemType.sprite = item.WeaponTypeIcon_NOS();
		}
		else
		{
			itemType.sprite = item.ItemTypeIcon_NOS();
		}
		ItemPrototype itemPro = item.GetItemPro();
		if (itemPro.quality >= 1000 || itemPro.levelPro > 16)
		{
			itemLevel.SetLocalText(LocalString.itemRarity_1);
			line.sprite = sprites[0];
		}
		else
		{
			itemLevel.SetLocalText(LocalStringArray.RarityDes[itemPro.levelPro - 10]);
			line.sprite = sprites[itemPro.levelPro - 10];
		}
		string text = item.Name_NOS;
		if (text.Length >= 7)
		{
			text = text.Substring(0, 6) + "\n" + text.Substring(6);
		}
		itemName.SetLocalText(text);
		LayoutRebuilder.ForceRebuildLayoutImmediate(itemName.rectTransform);
	}
}
