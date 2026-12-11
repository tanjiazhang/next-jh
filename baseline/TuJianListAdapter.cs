using System.Collections.Generic;
using Com.TheFallenGames.OSA.Core;
using Com.TheFallenGames.OSA.CustomParams;
using Com.TheFallenGames.OSA.DataHelpers;
using SweetPotato;

public class TuJianListAdapter : OSA<BaseParamsWithPrefab, TuJianListItemViewsHolder>
{
	public SimpleDataHelper<TuJianListItemModel> Data { get; private set; }

	protected override void Awake()
	{
		base.Awake();
		if (!base.IsInitialized)
		{
			Init();
		}
		Data = new SimpleDataHelper<TuJianListItemModel>(this);
		base.Parameters.ItemPrefab.SetActivate(active: false);
	}

	protected override void Start()
	{
		base.Start();
	}

	public void RefreshTreeList()
	{
		TuJianListItemModel tuJianListItemModel = new TuJianListItemModel();
		List<TuJianListItemModel> treeModel = GetTreeModel();
		tuJianListItemModel.Depth = 0;
		if (treeModel != null)
		{
			tuJianListItemModel.Children = treeModel.ToArray();
		}
		SetItems(treeModel);
	}

	private List<TuJianListItemModel> GetTreeModel()
	{
		List<TuJianListItemModel> list = new List<TuJianListItemModel>();
		foreach (TuJianPrototype mRoot in TuJianPrototype.mRootList)
		{
			TuJianListItemModel tuJianListItemModel = new TuJianListItemModel();
			tuJianListItemModel.Depth = 1;
			tuJianListItemModel.TuJianPrototype = mRoot;
			tuJianListItemModel.Title = Stringlang.GetStr(mRoot.title);
			List<TuJianListItemModel> childrenModel = GetChildrenModel(tuJianListItemModel);
			if (childrenModel != null)
			{
				tuJianListItemModel.Children = childrenModel.ToArray();
			}
			list.Add(tuJianListItemModel);
		}
		return list;
	}

	private List<TuJianListItemModel> GetChildrenModel(TuJianListItemModel parent)
	{
		int num = parent.Depth + 1;
		if (!TuJianPrototype.mParentMapChildrens.TryGetValue(parent.TuJianPrototype.id, out var value) || num > 10)
		{
			return null;
		}
		List<TuJianListItemModel> list = new List<TuJianListItemModel>();
		foreach (TuJianPrototype item3 in value)
		{
			TuJianListItemModel tuJianListItemModel = new TuJianListItemModel();
			tuJianListItemModel.Depth = num;
			tuJianListItemModel.TuJianPrototype = item3;
			tuJianListItemModel.Title = Stringlang.GetStr(item3.title);
			if (num == 3)
			{
				string text = DataManager.GetOrigStringLangByStr(tuJianListItemModel.Title);
				if (!AnswerViewNew.IsMatchMultCondition(tuJianListItemModel.TuJianPrototype.showCondition2, null))
				{
					text += "(未持有)";
				}
				if (!AnswerViewNew.IsMatchMultCondition(tuJianListItemModel.TuJianPrototype.showCondition, null))
				{
					text = "???";
				}
				if (tuJianListItemModel.TuJianPrototype.type == TuJianType.Item)
				{
					ItemPrototype.mTemplateList.TryGetValue(tuJianListItemModel.TuJianPrototype.infoID, out var value2);
					Item item = new Item();
					item.Create(value2);
					text = string.Format(Tools.GetQualityColorStr(item.m_Quality), text);
				}
				else if (tuJianListItemModel.TuJianPrototype.type == TuJianType.Assembly)
				{
					AssemblyData recipeidData = LivingAssemblyConfig.GetRecipeidData(tuJianListItemModel.TuJianPrototype.infoID);
					ItemPrototype.mTemplateList.TryGetValue(recipeidData.itemId, out var value3);
					Item item2 = new Item();
					item2.Create(value3);
					text = string.Format(Tools.GetQualityColorStr(item2.m_Quality), text);
				}
				tuJianListItemModel.Title = text;
			}
			tuJianListItemModel.Parent = parent;
			List<TuJianListItemModel> childrenModel = GetChildrenModel(tuJianListItemModel);
			if (childrenModel != null)
			{
				tuJianListItemModel.Children = childrenModel.ToArray();
			}
			list.Add(tuJianListItemModel);
		}
		return list;
	}

	protected override TuJianListItemViewsHolder CreateViewsHolder(int itemIndex)
	{
		TuJianListItemViewsHolder tuJianListItemViewsHolder = new TuJianListItemViewsHolder();
		tuJianListItemViewsHolder.Init(_Params.ItemPrefab, _Params.Content, itemIndex);
		tuJianListItemViewsHolder._adapter = this;
		return tuJianListItemViewsHolder;
	}

	protected override void UpdateViewsHolder(TuJianListItemViewsHolder newOrRecycled)
	{
		TuJianListItemModel model = Data[newOrRecycled.ItemIndex];
		newOrRecycled.UpdataFromModel(model);
		newOrRecycled.MarkForRebuild();
		ScheduleComputeVisibilityTwinPass(preferContentEndEdgeStationaryIfSizeChanges: true);
	}

	public void AddItemsAt(int index, IList<TuJianListItemModel> items)
	{
		Data.InsertItems(index, items);
	}

	public void RemoveItemsFrom(int index, int count)
	{
		Data.RemoveItems(index, count);
	}

	public void SetItems(IList<TuJianListItemModel> items)
	{
		Data.ResetItems(items);
	}
}
