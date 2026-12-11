using System;
using System.Collections;
using System.Collections.Generic;
using Com.TheFallenGames.OSA.Core;
using SweetPotato;
using UnityEngine;
using UnityEngine.EventSystems;
using frame8.Logic.Misc.Visual.UI;

namespace Com.TheFallenGames.OSA.Demos.Hierarchy;

public class TuJianTreeListAdapter : OSA<TuJianViewParams, TuJianTreeViewsHolder>, IHierarchyOSA, IOSA, IScrollRectProxy, IInitializePotentialDragHandler, IEventSystemHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IScrollHandler
{
	private bool _BusyWithAnimation;

	protected override void Awake()
	{
		base.Awake();
		if (!base.IsInitialized)
		{
			Init();
		}
		base.Parameters.ItemPrefab.SetActivate(active: false);
	}

	protected override void Start()
	{
		base.Start();
	}

	protected override TuJianTreeViewsHolder CreateViewsHolder(int itemIndex)
	{
		TuJianTreeViewsHolder tuJianTreeViewsHolder = new TuJianTreeViewsHolder();
		tuJianTreeViewsHolder.Init(_Params.ItemPrefab, _Params.Content, itemIndex);
		tuJianTreeViewsHolder._adapter = this;
		tuJianTreeViewsHolder.SetOnToggleFoldoutListener(OnDirectoryFoldOutClicked);
		return tuJianTreeViewsHolder;
	}

	protected override void UpdateViewsHolder(TuJianTreeViewsHolder newOrRecycled)
	{
		IHierarchyNodeModel model = _Params.FlattenedVisibleHierarchy[newOrRecycled.ItemIndex];
		newOrRecycled.UpdateViews(model);
		newOrRecycled.MarkForRebuild();
		ScheduleComputeVisibilityTwinPass();
	}

	public void RefreshTreeList()
	{
		TuJianItemModel tuJianItemModel = new TuJianItemModel();
		List<TuJianItemModel> treeModel = GetTreeModel();
		tuJianItemModel.Depth = 0;
		if (treeModel != null)
		{
			IHierarchyNodeModel[] children = treeModel.ToArray();
			tuJianItemModel.Children = children;
		}
		_Params.HierarchyRootNode = tuJianItemModel;
		_Params.FlattenedVisibleHierarchy = new List<IHierarchyNodeModel>(_Params.HierarchyRootNode.Children);
		ResetItems(_Params.FlattenedVisibleHierarchy.Count);
	}

	private List<TuJianItemModel> GetTreeModel()
	{
		List<TuJianItemModel> list = new List<TuJianItemModel>();
		foreach (TuJianPrototype mRoot in TuJianPrototype.mRootList)
		{
			TuJianItemModel tuJianItemModel = new TuJianItemModel();
			tuJianItemModel.Depth = 1;
			tuJianItemModel.TuJianPrototype = mRoot;
			tuJianItemModel.Title = Stringlang.GetStr(mRoot.title);
			List<TuJianItemModel> childrenModel = GetChildrenModel(tuJianItemModel);
			if (childrenModel != null)
			{
				IHierarchyNodeModel[] children = childrenModel.ToArray();
				tuJianItemModel.Children = children;
			}
			list.Add(tuJianItemModel);
		}
		return list;
	}

	private List<TuJianItemModel> GetChildrenModel(TuJianItemModel parent)
	{
		int num = parent.Depth + 1;
		if (!TuJianPrototype.mParentMapChildrens.TryGetValue(parent.TuJianPrototype.id, out var value) || num > 10)
		{
			return null;
		}
		List<TuJianItemModel> list = new List<TuJianItemModel>();
		foreach (TuJianPrototype item in value)
		{
			TuJianItemModel tuJianItemModel = new TuJianItemModel();
			tuJianItemModel.Depth = num;
			tuJianItemModel.TuJianPrototype = item;
			tuJianItemModel.Title = Stringlang.GetStr(item.title);
			tuJianItemModel.Parent = parent;
			List<TuJianItemModel> childrenModel = GetChildrenModel(tuJianItemModel);
			if (childrenModel != null)
			{
				IHierarchyNodeModel[] children = childrenModel.ToArray();
				tuJianItemModel.Children = children;
			}
			list.Add(tuJianItemModel);
		}
		return list;
	}

	public void UnSelectAll()
	{
		for (int i = 0; i < base.VisibleItemsCount; i++)
		{
			(GetBaseItemViewsHolder(i) as TuJianTreeViewsHolder).UnSelect();
		}
	}

	public void CollapseAll()
	{
		if (_BusyWithAnimation)
		{
			return;
		}
		int num = 0;
		while (num < _Params.FlattenedVisibleHierarchy.Count)
		{
			IHierarchyNodeModel hierarchyNodeModel = _Params.FlattenedVisibleHierarchy[num];
			hierarchyNodeModel.Expanded = false;
			if (hierarchyNodeModel.Depth > 1)
			{
				_Params.FlattenedVisibleHierarchy.RemoveAt(num);
			}
			else
			{
				num++;
			}
		}
		ResetItems(_Params.FlattenedVisibleHierarchy.Count);
	}

	public void ExpandAll()
	{
		if (!_BusyWithAnimation)
		{
			_Params.FlattenedVisibleHierarchy = (_Params.HierarchyRootNode as TuJianItemModel).GetFlattenedHierarchyAndExpandAll();
			ResetItems(_Params.FlattenedVisibleHierarchy.Count);
		}
	}

	bool IHierarchyOSA.ToggleDirectoryFoldout(int itemIndex)
	{
		TuJianTreeViewsHolder itemViewsHolderIfVisible = GetItemViewsHolderIfVisible(itemIndex);
		return ToggleDirectoryFoldoutInternal(itemIndex, itemViewsHolderIfVisible);
	}

	private bool ToggleDirectoryFoldoutInternal(int itemIndex, IHierarchyNodeViewsHolder vhIfVisible)
	{
		if (_BusyWithAnimation)
		{
			return false;
		}
		IHierarchyNodeModel hierarchyNodeModel = _Params.FlattenedVisibleHierarchy[itemIndex];
		if (!hierarchyNodeModel.IsDirectory())
		{
			return false;
		}
		int num = itemIndex + 1;
		bool expanded = hierarchyNodeModel.Expanded;
		hierarchyNodeModel.Expanded = !expanded;
		if (expanded)
		{
			int i = itemIndex + 1;
			for (int count = _Params.FlattenedVisibleHierarchy.Count; i < count; i++)
			{
				IHierarchyNodeModel hierarchyNodeModel2 = _Params.FlattenedVisibleHierarchy[i];
				if (hierarchyNodeModel2.Depth <= hierarchyNodeModel.Depth)
				{
					break;
				}
				hierarchyNodeModel2.Expanded = false;
			}
			int num2 = i - num;
			if (num2 > 0)
			{
				if (_Params.animatedFoldOut)
				{
					GradualRemove(num, num2);
				}
				else
				{
					_Params.FlattenedVisibleHierarchy.RemoveRange(num, num2);
					RemoveItems(num, num2);
				}
			}
		}
		else if (hierarchyNodeModel.Children.Length != 0)
		{
			if (_Params.animatedFoldOut)
			{
				GradualAdd(num, hierarchyNodeModel.Children);
			}
			else
			{
				_Params.FlattenedVisibleHierarchy.InsertRange(num, hierarchyNodeModel.Children);
				InsertItems(num, hierarchyNodeModel.Children.Length);
			}
		}
		vhIfVisible?.UpdateViews(hierarchyNodeModel);
		return true;
	}

	private void OnDirectoryFoldOutClicked(IHierarchyNodeViewsHolder vh)
	{
		ToggleDirectoryFoldoutInternal(vh.ItemIndex, vh);
	}

	private void GradualAdd(int index, IHierarchyNodeModel[] children)
	{
		StartCoroutine(GradualAddOrRemove(index, children.Length, children));
	}

	private void GradualRemove(int index, int countToRemove)
	{
		StartCoroutine(GradualAddOrRemove(index, countToRemove, null));
	}

	private IEnumerator GetWaitSecondsYieldInstruction(float toWait)
	{
		if (_Params.UseUnscaledTime)
		{
			yield return new WaitForSecondsRealtime(toWait);
		}
		else
		{
			yield return new WaitForSeconds(toWait);
		}
	}

	private IEnumerator GradualAddOrRemove(int index, int count, IHierarchyNodeModel[] childrenIfAdd)
	{
		_BusyWithAnimation = true;
		int curIndexInChildren = 0;
		int remainingLen = count;
		int num = Mathf.Min(7, count);
		int maxChunkSize = count / num;
		float toWait = 0.01f;
		if (childrenIfAdd == null)
		{
			index = index + count - 1;
			while (remainingLen > 0)
			{
				int num2 = Math.Min(remainingLen, maxChunkSize);
				int num3 = index - num2 + 1;
				int num4 = index;
				while (num4 >= num3)
				{
					_Params.FlattenedVisibleHierarchy.RemoveAt(num4);
					num4--;
					int num5 = index - 1;
					index = num5;
				}
				RemoveItems(num3, num2);
				remainingLen -= num2;
				yield return GetWaitSecondsYieldInstruction(toWait);
			}
		}
		else
		{
			while (remainingLen > 0)
			{
				int num2 = Math.Min(remainingLen, maxChunkSize);
				int index2 = index;
				int num6 = 0;
				while (num6 < num2)
				{
					_Params.FlattenedVisibleHierarchy.Insert(index, childrenIfAdd[curIndexInChildren]);
					num6++;
					int num5 = index + 1;
					index = num5;
					num5 = curIndexInChildren + 1;
					curIndexInChildren = num5;
				}
				InsertItems(index2, num2);
				remainingLen -= num2;
				yield return GetWaitSecondsYieldInstruction(toWait);
			}
		}
		_BusyWithAnimation = false;
	}
}
