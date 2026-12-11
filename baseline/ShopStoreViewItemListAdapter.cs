using SweetPotato;

public class ShopStoreViewItemListAdapter : UIItemGridOSA<ShopStoreViewItemModel, ShopStoreViewItemHolder>
{
	public void SetPiLiang(bool piliang)
	{
		for (int i = 0; i < base.Data.Count; i++)
		{
			ShopStoreViewItemModel shopStoreViewItemModel = base.Data[i];
			shopStoreViewItemModel.m_PiLiang = piliang;
			if (piliang)
			{
				shopStoreViewItemModel.Selected = false;
				shopStoreViewItemModel.selectedNum = 0;
			}
		}
		RefreshAllVH();
	}

	public void SetAllUnSelect()
	{
		for (int i = 0; i < base.Data.Count; i++)
		{
			ShopStoreViewItemModel shopStoreViewItemModel = base.Data[i];
			shopStoreViewItemModel.Selected = false;
			shopStoreViewItemModel.selectedNum = 0;
		}
		RefreshAllVH();
	}

	public new void RefreshAllVH()
	{
		for (int i = 0; i < base.Data.Count; i++)
		{
			ShopStoreViewItemHolder cellViewsHolderIfVisible = GetCellViewsHolderIfVisible(i);
			ShopStoreViewItemModel model = base.Data[i];
			cellViewsHolderIfVisible?.UpdateFromModel(model);
		}
	}

	public void SetCanvasOrder()
	{
		for (int i = 0; i < base.Data.Count; i++)
		{
			base.Data[i].m_SetCanvasSort = ShopStoreViewNew.Instance.m_IsCanvasOrderOverried;
			ForceUpdateViewsHolderIfVisible(i);
		}
	}
}
