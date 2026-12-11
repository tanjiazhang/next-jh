using System.Collections.Generic;
using SweetPotato;

public class TianGongTuViewItemListAdapter : UIItemGridOSA<TianGongTuViewItemModel, TianGongTuViewItemHolder>
{
	public void SetAllUnSelect()
	{
		for (int i = 0; i < base.Data.Count; i++)
		{
			base.Data[i].Selected = false;
			ForceUpdateViewsHolderIfVisible(i);
		}
	}

	public void SetItems(IList<TianGongTuViewItemModel> items)
	{
		base.Data.ResetItems(items);
	}
}
