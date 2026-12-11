using SweetPotato;
using UnityEngine;

public class ShopPageItemUI : UIItemSlot
{
	private ShopPageData pageData;

	[SerializeField]
	private UIItemGrid itemGrid;

	private void Start()
	{
	}

	protected override void OnReset()
	{
		base.OnReset();
		pageData = GetItemData<ShopPageData>();
		if (pageData != null)
		{
			itemGrid.DataProvider = pageData.ShopDatas;
		}
	}
}
