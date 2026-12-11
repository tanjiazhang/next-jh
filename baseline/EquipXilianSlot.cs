using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class EquipXilianSlot : EnhanceItemSlot
{
	public UpEquipView upEquipView;

	public Item itemData;

	public Text nameText;

	public Image imageShadow;

	public Text des;

	public Button xilian;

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
			if (itemData.GetEquip().partTypeId == 1)
			{
				des.text = LocalString.weili + itemData.GetEquipWeaponWeiLi(0);
			}
			else
			{
				_ = itemData.GetEquip().partTypeId;
				_ = 2;
			}
		}
		List<UIItemData> list = new List<UIItemData>();
		int itemCount = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(810002L);
		Item item = new Item();
		item.m_pProtoId = 810002L;
		item.SetOverlap(itemCount);
		list.Add(item);
		upEquipView.transform.Find("xilianDetail/materialDetail/materialgrid").GetComponent<UIItemGrid>().DataProvider = list;
		if (itemCount <= 0)
		{
			xilian.interactable = false;
		}
	}

	protected override void OnSelected()
	{
		base.OnSelected();
		OnReset();
		xilian.GetComponentInChildren<Text>().text = LocalString.xilian;
		xilian.onClick.RemoveAllListeners();
		if (WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(810002L) <= 0)
		{
			xilian.interactable = false;
		}
		else
		{
			xilian.interactable = true;
		}
		xilian.onClick.AddListener(delegate
		{
			if (WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(810002L) > 0)
			{
				if (itemData.power_up < 2.0 || (itemData.GetEquip().partTypeId == 1 && itemData.GetEquipWeaponWeiLi(0) < 2 * itemData.GetEquip().weiliMax))
				{
					WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(810002L, 1);
					float num = Random.Range(0.03f, 0.05f);
					itemData.power_up += num;
				}
				else
				{
					HintUILayer.Instance.PopMsgBox(LocalString.xilianmax);
				}
			}
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.RefreshEquip();
			OnReset();
		});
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
