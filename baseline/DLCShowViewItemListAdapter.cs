using System.Collections.Generic;
using Com.TheFallenGames.OSA.Core;
using Com.TheFallenGames.OSA.CustomParams;
using Com.TheFallenGames.OSA.DataHelpers;
using SweetPotato;
using UnityEngine;

public class DLCShowViewItemListAdapter : OSA<BaseParamsWithPrefab, DLCShowViewItemHolder>
{
	public Sprite[] sprites_have;

	public Sprite[] sprites_open;

	public Sprite[] sprites_dlc;

	public DLCShowView showView;

	public SimpleDataHelper<DLCShowViewItemModel> Data { get; set; }

	protected override void Awake()
	{
		base.Awake();
		if (!base.IsInitialized)
		{
			Init();
		}
		Data = new SimpleDataHelper<DLCShowViewItemModel>(this);
		base.Parameters.ItemPrefab.SetActivate(active: false);
	}

	protected override void Start()
	{
		base.Start();
	}

	protected override DLCShowViewItemHolder CreateViewsHolder(int itemIndex)
	{
		DLCShowViewItemHolder dLCShowViewItemHolder = new DLCShowViewItemHolder();
		dLCShowViewItemHolder.Init(_Params.ItemPrefab, _Params.Content, itemIndex);
		dLCShowViewItemHolder.Adapter = this;
		return dLCShowViewItemHolder;
	}

	protected override void UpdateViewsHolder(DLCShowViewItemHolder newOrRecycled)
	{
		DLCShowViewItemModel model = Data[newOrRecycled.ItemIndex];
		newOrRecycled.UpdateFromModel(model);
		newOrRecycled.MarkForRebuild();
		ScheduleComputeVisibilityTwinPass();
	}

	public void SetData(List<DLCShowViewItemModel> models)
	{
		if (models.Count >= 1)
		{
			models[0].Selected = true;
		}
		models.Add(new DLCShowViewItemModel
		{
			isLast = true
		});
		Data.ResetItems(models);
	}

	public void SetAllUnSelect()
	{
		for (int i = 0; i < Data.Count; i++)
		{
			Data[i].Selected = false;
			ForceUpdateViewsHolderIfVisible(i);
		}
	}

	public void RefreshAllVH()
	{
		for (int i = 0; i < Data.Count; i++)
		{
			BaseItemViewsHolder baseItemViewsHolder = GetBaseItemViewsHolder(i);
			DLCShowViewItemModel model = Data[i];
			if (baseItemViewsHolder != null)
			{
				(baseItemViewsHolder as DLCShowViewItemHolder).UpdateFromModel(model);
			}
		}
	}
}
