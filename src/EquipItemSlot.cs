using System.Collections;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class EquipItemSlot : UIItemSlot
{
	public EquipedItemData itemData;

	public Image iconBg;

	public Image icon;

	public Image iconQuality;

	public Item m_item;

	public ItemEquip.EQUIP_PART part;

	public bool m_ClickShowTip;

	public Transform itemDetailPos;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<EquipedItemData>();
		if (itemData == null)
		{
			return;
		}
		m_item = itemData.item;
		if (m_item == null)
		{
			icon.gameObject.SetActive(value: false);
			if (iconBg != null)
			{
				iconBg.gameObject.SetActive(value: true);
			}
			return;
		}
		icon.gameObject.SetActive(value: true);
		icon.sprite = Tools.GetIconSprite(IconType.IT_ITEM, m_item.GetItemPro().icon);
		if (iconBg != null)
		{
			iconBg.gameObject.SetActive(value: false);
		}
	}

	protected override void OnSelected()
	{
		if (itemData != null && m_item != null)
		{
			base.OnSelected();
			if (m_ClickShowTip)
			{
				StartCoroutine(ShowItemDetailRoutine());
			}
		}
	}

	private IEnumerator ShowItemDetailRoutine()
	{
		SpellTip tips = HintUILayer.Instance.PushForm("SpellTip") as SpellTip;
		yield return null;
		if (!(itemDetailPos == null))
		{
			tips.OnShowItemDetail(m_item, itemDetailPos.position, itemData.guid);
		}
	}
}
