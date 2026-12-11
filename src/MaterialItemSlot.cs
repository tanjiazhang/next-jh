using System.Collections;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class MaterialItemSlot : UIItemSlot
{
	public MaterialItemData itemData;

	public Text nameText;

	public Image icon;

	public Text countText;

	public Image iconLess;

	public Transform itemDetailPos;

	public Transform matDescPart;

	public Text matDesc;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<MaterialItemData>();
		if (itemData != null)
		{
			bool flag = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(itemData.srcId) < itemData.srcCount;
			if (nameText != null)
			{
				nameText.text = itemData.nameText;
			}
			if (icon != null)
			{
				icon.sprite = itemData.icon;
			}
			if (countText != null)
			{
				countText.text = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(itemData.srcId) + "/" + itemData.srcCount;
				countText.color = (flag ? Color.red : Color.white);
			}
			if (iconLess != null)
			{
				iconLess.gameObject.SetActive(flag);
			}
		}
	}

	protected override void OnSelected()
	{
		if (itemData == null)
		{
			return;
		}
		base.OnSelected();
		if (itemDetailPos == null)
		{
			if (matDescPart != null && matDesc != null)
			{
				matDescPart.gameObject.SetActive(value: true);
				ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(itemData.srcId);
				if (itemPrototype != null)
				{
					matDesc.text = itemData.nameText + ":" + DataManager.GetStringLangById(itemPrototype.baseDescId);
				}
			}
		}
		else
		{
			StartCoroutine(ShowItemDetailRoutine());
		}
	}

	private IEnumerator ShowItemDetailRoutine()
	{
		SpellTip tips = HintUILayer.Instance.PushForm("SpellTip") as SpellTip;
		yield return null;
		if (!(itemDetailPos == null))
		{
			Item item = new Item(itemData.srcId, 0, 1);
			tips.OnShowItemDetail(item, itemDetailPos.position, 0L);
		}
	}
}
