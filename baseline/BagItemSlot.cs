using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BagItemSlot : UIItemSlot
{
	public Image icon;

	public Image img_WeaponType;

	public Image img_Quality;

	public TextMeshProUGUI _name;

	public TextMeshProUGUI level;

	public TextMeshProUGUI quality;

	public TextMeshProUGUI count;

	public GameObject equipObj;

	private Item item;

	public ItemDetailView detailPanel;

	protected override void OnReset()
	{
		base.OnReset();
		item = GetItemData<Item>();
		if (item != null)
		{
			_name.SetLocalText(item.NameDesWithIntensify_NOS);
			icon.sprite = Tools.GetIconSprite(IconType.IT_ITEM, item.GetItemPro().icon);
			int overlap = item.GetOverlap();
			count.SetLocalText(overlap.ToString());
			quality.SetLocalText(Tools.GetQualityDes(item.m_Quality));
			quality.gameObject.SetActive(value: false);
			img_Quality.sprite = item.QualityIcon_NOS();
			bool flag = item.GetEquip() != null;
			level.SetLocalText(flag ? Tools.GetLevelDes(item.m_Level, equip: true) : Tools.GetLevelDes(item.m_Level, equip: false));
			equipObj.SetActive(item.IsEquiped_NOS);
			Sprite sprite = item.WeaponTypeIcon_NOS();
			img_WeaponType.gameObject.SetActive(sprite != null);
			count.transform.parent.gameObject.SetActive(sprite == null);
			count.SetLocalText(item.Amount_NOS.ToString());
			if (sprite != null)
			{
				img_WeaponType.sprite = sprite;
			}
		}
	}

	protected override void OnSelected()
	{
		base.OnSelected();
	}

	public override void OnClickItem()
	{
		base.OnClickItem();
		detailPanel.ShowItem(item);
		detailPanel.SetPosition(detailPanel.rtf_FromItem.localPosition);
	}
}
