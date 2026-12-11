using System.Collections.Generic;
using SweetPotato;
using UnityEngine.UI;

public class EquipChongZhuSlot : EnhanceItemSlot
{
	public UpEquipView upEquipView;

	public Item itemData;

	public Text nameText;

	public Image imageShadow;

	public Text des;

	public Button chongzhu;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<Item>();
		if (itemData != null)
		{
			if (nameText != null)
			{
				nameText.text = ItemPrototype.GetNameStr(itemData.GetItemPro());
			}
			if (image != null)
			{
				image.sprite = Tools.GetIconSprite(IconType.IT_ITEM, itemData.GetItemPro().icon);
			}
			des.text = "";
		}
		List<UIItemData> list = new List<UIItemData>();
		int itemCount = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(810001L);
		Item item = new Item();
		item.m_pProtoId = 810001L;
		item.SetOverlap(itemCount);
		list.Add(item);
		upEquipView.transform.Find("chongzhuDetail/materialDetail/materialgrid").GetComponent<UIItemGrid>().DataProvider = list;
		if (itemCount <= 0)
		{
			chongzhu.interactable = false;
		}
	}

	public static void ChongZhu(Item itemData, bool init = false)
	{
	}

	protected override void OnSelected()
	{
		base.OnSelected();
		OnReset();
		chongzhu.GetComponentInChildren<Text>().text = LocalString.remake;
		chongzhu.onClick.RemoveAllListeners();
		if (WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(810001L) <= 0 || itemData.GetEquip().buffgroupid == 0)
		{
			chongzhu.interactable = false;
		}
		else
		{
			chongzhu.interactable = true;
		}
		_ = upEquipView != null;
		if (enhanceScrollView != null)
		{
			enhanceScrollView.SetHorizontalTargetItemIndex(this);
		}
		SpellTip spellTip = HintUILayer.Instance.GetFormFromStack(FormType.FORM_TYPE_SPELL_TIP) as SpellTip;
		if (spellTip != null && !spellTip.IsClosed())
		{
			SpellTip.Instance.OnClickClose();
		}
	}
}
