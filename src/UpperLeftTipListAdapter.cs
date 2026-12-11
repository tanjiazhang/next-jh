using System.Collections.Generic;
using Com.TheFallenGames.OSA.Core;
using Com.TheFallenGames.OSA.CustomParams;
using Com.TheFallenGames.OSA.DataHelpers;
using SweetPotato;

public class UpperLeftTipListAdapter : OSA<BaseParamsWithPrefab, UpperLeftTipListItemViewsHolder>
{
	public SimpleDataHelper<UpperLeftTipListItemModel> Data { get; private set; }

	protected override void Awake()
	{
		base.Awake();
		if (!base.IsInitialized)
		{
			Init();
		}
		Data = new SimpleDataHelper<UpperLeftTipListItemModel>(this);
		base.Parameters.ItemPrefab.SetActivate(active: false);
	}

	protected override void Start()
	{
		base.Start();
	}

	protected override UpperLeftTipListItemViewsHolder CreateViewsHolder(int itemIndex)
	{
		UpperLeftTipListItemViewsHolder upperLeftTipListItemViewsHolder = new UpperLeftTipListItemViewsHolder();
		upperLeftTipListItemViewsHolder.Init(_Params.ItemPrefab, _Params.Content, itemIndex);
		upperLeftTipListItemViewsHolder._adapter = this;
		return upperLeftTipListItemViewsHolder;
	}

	protected override void UpdateViewsHolder(UpperLeftTipListItemViewsHolder newOrRecycled)
	{
		UpperLeftTipListItemModel model = Data[newOrRecycled.ItemIndex];
		newOrRecycled.UpdataFromModel(model);
		ScheduleComputeVisibilityTwinPass(preferContentEndEdgeStationaryIfSizeChanges: true);
	}

	public void AddItemsAt(int index, IList<UpperLeftTipListItemModel> items)
	{
		Data.InsertItems(index, items);
		SmoothScrollTo(index, 0.2f);
	}

	public void RemoveItemsFrom(int index, int count)
	{
		Data.RemoveItems(index, count);
	}

	public void SetItems(IList<UpperLeftTipListItemModel> items)
	{
		Data.ResetItems(items);
	}

	public void CheckRemoveAllAnimatedItem()
	{
		if (Data.Count >= 10 && Data[0].m_Animated)
		{
			Data.RemoveItems(0, 1);
		}
	}
}
