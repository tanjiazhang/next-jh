using System.Collections.Generic;
using Com.TheFallenGames.OSA.Core;
using Com.TheFallenGames.OSA.CustomParams;
using Com.TheFallenGames.OSA.DataHelpers;
using SweetPotato;

public class QuestViewNeiRongListAdapter : OSA<BaseParamsWithPrefab, QuestViewNeiRongListHolder>
{
	public SimpleDataHelper<QuestViewNeiRongListAdapterModel> Data { get; private set; }

	protected override void Awake()
	{
		base.Awake();
		if (!base.IsInitialized)
		{
			Init();
		}
		Data = new SimpleDataHelper<QuestViewNeiRongListAdapterModel>(this);
		base.Parameters.ItemPrefab.SetActivate(active: false);
	}

	protected override void Start()
	{
		base.Start();
	}

	protected override QuestViewNeiRongListHolder CreateViewsHolder(int itemIndex)
	{
		QuestViewNeiRongListHolder questViewNeiRongListHolder = new QuestViewNeiRongListHolder();
		questViewNeiRongListHolder.Init(_Params.ItemPrefab, _Params.Content, itemIndex);
		return questViewNeiRongListHolder;
	}

	protected override void UpdateViewsHolder(QuestViewNeiRongListHolder newOrRecycled)
	{
		QuestViewNeiRongListAdapterModel questViewNeiRongListAdapterModel = Data[newOrRecycled.ItemIndex];
		if (questViewNeiRongListAdapterModel._str != null)
		{
			newOrRecycled._questViewNeiRongItem.m_Data = new ScrollViewItemData(questViewNeiRongListAdapterModel._str);
			newOrRecycled._LayoutGroup.padding.left = 0;
		}
		else if (questViewNeiRongListAdapterModel._dialoguelist != null)
		{
			newOrRecycled._questViewNeiRongItem.m_Data = new ScrollViewItemData(questViewNeiRongListAdapterModel._dialoguelist);
			newOrRecycled._LayoutGroup.padding.left = newOrRecycled._left;
		}
		newOrRecycled._questViewNeiRongItem.questViewNeiRongListAdapterModel = questViewNeiRongListAdapterModel;
		newOrRecycled._questViewNeiRongItem.Reset();
		if (questViewNeiRongListAdapterModel.HasPendingSizeChange)
		{
			newOrRecycled.MarkForRebuild();
			ScheduleComputeVisibilityTwinPass();
		}
	}

	protected override void OnItemHeightChangedPreTwinPass(QuestViewNeiRongListHolder vh)
	{
		base.OnItemHeightChangedPreTwinPass(vh);
		Data[vh.ItemIndex].HasPendingSizeChange = false;
	}

	protected override void RebuildLayoutDueToScrollViewSizeChange()
	{
		SetAllModelsHavePendingSizeChange();
		base.RebuildLayoutDueToScrollViewSizeChange();
	}

	private void SetAllModelsHavePendingSizeChange()
	{
		foreach (QuestViewNeiRongListAdapterModel item in (IEnumerable<QuestViewNeiRongListAdapterModel>)Data)
		{
			item.HasPendingSizeChange = true;
		}
	}

	public void AddItemsAt(int index, IList<QuestViewNeiRongListAdapterModel> items)
	{
		Data.InsertItems(index, items);
	}

	public void RemoveItemsFrom(int index, int count)
	{
		Data.RemoveItems(index, count);
	}

	public void SetItems(IList<QuestViewNeiRongListAdapterModel> items)
	{
		Data.ResetItems(items);
	}
}
