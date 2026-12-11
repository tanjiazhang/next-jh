using TMPro;
using UnityEngine;

namespace SweetPotato.AuctionHouse;

public class ListingRecordItemSlot : UIItemSlot
{
	[SerializeField]
	private TextMeshProUGUI txt_ItemName;

	[SerializeField]
	private TextMeshProUGUI txt_DealType;

	[SerializeField]
	private TextMeshProUGUI txt_Title;

	[SerializeField]
	private TextMeshProUGUI txt_Price;

	protected override void OnReset()
	{
		base.OnReset();
		ListingItemDealData itemData = GetItemData<ListingItemDealData>();
		if (itemData != null)
		{
			txt_ItemName.SetLocalText(itemData.itemName);
			string text = string.Empty;
			switch (itemData.dealType)
			{
			case DealType.Listing:
				text = LocalString.shangjia;
				break;
			case DealType.Remove:
				text = LocalString.xiajia;
				break;
			case DealType.Sold:
				text = LocalString.shouchu;
				break;
			}
			txt_DealType.SetLocalText(text);
			txt_Title.SetLocalText((itemData.dealType == DealType.Sold) ? LocalString.income : LocalString.jiage);
			txt_Price.SetLocalText(itemData.price.ToString());
		}
	}
}
