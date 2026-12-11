using SweetPotato;
using TMPro;
using UnityEngine.UI;

public class MiJuanSubItemSlot : UIItemSlot
{
	public Image icon;

	public TextMeshProUGUI textName;

	public TextMeshProUGUI textCountState;

	public MiJuanSubItemData itemData;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<MiJuanSubItemData>();
		if (itemData == null)
		{
			return;
		}
		ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(itemData.itemId);
		if (itemPrototype != null)
		{
			icon.sprite = Tools.GetIconSprite(IconType.IT_ITEM, itemPrototype.icon);
			textName.SetLocalText(ItemPrototype.GetNameStr(itemData.itemId));
			int itemCount = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(itemData.itemId);
			if (itemCount < itemData.itemNeedCount)
			{
				textCountState.SetLocalText($"<color=#F45454>{itemData.itemNeedCount.ToString()}</color>" + "/" + itemCount);
			}
			else
			{
				textCountState.SetLocalText(itemData.itemNeedCount + "/" + itemCount);
			}
		}
	}
}
