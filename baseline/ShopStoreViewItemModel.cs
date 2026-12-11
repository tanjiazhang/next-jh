using SweetPotato;

public class ShopStoreViewItemModel : UIItemData
{
	public ShopStoreItemData m_ShopStoreItemData;

	public Item m_Item;

	private Item _TempItem;

	public long shopId;

	public bool isPlayer;

	public bool Selected;

	public bool m_PiLiang;

	public bool m_SetCanvasSort;

	public int selectedNum;

	public Item m_TempItem
	{
		get
		{
			if (_TempItem == null)
			{
				Item item = null;
				if (m_Item != null)
				{
					item = m_Item;
				}
				else if (m_ShopStoreItemData != null)
				{
					ShopStoreItemData shopStoreItemData = m_ShopStoreItemData;
					item = shopStoreItemData.ToItem();
					item.SetOverlap(shopStoreItemData.amount);
				}
				_TempItem = item;
			}
			return _TempItem;
		}
		set
		{
			_TempItem = value;
		}
	}

	public bool HasPendingSizeChange { get; set; }

	public ShopStoreViewItemModel()
	{
		HasPendingSizeChange = true;
	}
}
