using System.Collections.Generic;
using Com.TheFallenGames.OSA.Core;
using Com.TheFallenGames.OSA.CustomParams;
using Com.TheFallenGames.OSA.DataHelpers;
using SweetPotato;

public class JingYuZhuXuanRenListAdapter : OSA<BaseParamsWithPrefab, JingYuZhuXuanRenHolder>
{
	public SimpleDataHelper<JingYuZhuXuanRenModel> Data { get; private set; }

	protected override void Awake()
	{
		base.Awake();
		if (!base.IsInitialized)
		{
			Init();
		}
		Data = new SimpleDataHelper<JingYuZhuXuanRenModel>(this);
		base.Parameters.ItemPrefab.SetActivate(active: false);
	}

	protected override void Start()
	{
		base.Start();
	}

	protected override JingYuZhuXuanRenHolder CreateViewsHolder(int itemIndex)
	{
		JingYuZhuXuanRenHolder jingYuZhuXuanRenHolder = new JingYuZhuXuanRenHolder();
		jingYuZhuXuanRenHolder.Init(_Params.ItemPrefab, _Params.Content, itemIndex);
		jingYuZhuXuanRenHolder.Adapter = this;
		return jingYuZhuXuanRenHolder;
	}

	protected override void UpdateViewsHolder(JingYuZhuXuanRenHolder newOrRecycled)
	{
		JingYuZhuXuanRenModel model = Data[newOrRecycled.ItemIndex];
		newOrRecycled.UpdateFromModel(model);
		ScheduleComputeVisibilityTwinPass();
	}

	public void SetAllUnSelect()
	{
		for (int i = 0; i < Data.Count; i++)
		{
			Data[i].Selected = false;
			ForceUpdateViewsHolderIfVisible(i);
		}
	}

	public void AddItemsAt(int index, IList<JingYuZhuXuanRenModel> items)
	{
		Data.InsertItems(index, items);
	}

	public void RemoveItemsFrom(int index, int count)
	{
		Data.RemoveItems(index, count);
	}

	public void SetItems(IList<JingYuZhuXuanRenModel> items)
	{
		Data.ResetItems(items);
	}
}
