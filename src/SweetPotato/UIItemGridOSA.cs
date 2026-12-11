using System.Collections.Generic;
using Com.TheFallenGames.OSA.CustomAdapters.GridView;
using Com.TheFallenGames.OSA.DataHelpers;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SweetPotato;

public class UIItemGridOSA<TData, TCellVH> : GridAdapter<GridParams, TCellVH>, IItemGrid where TData : UIItemData where TCellVH : UIItemSlotHolder, new()
{
	public Navigation.Mode m_NavigationMode = Navigation.Mode.Vertical;

	public bool mAutoSelected = true;

	public bool mMoveClickItem = true;

	public bool mMultiSelected;

	private int mCurrentSelectedIndex = -1;

	public SimpleDataHelper<TData> Data { get; private set; }

	protected override void Awake()
	{
		base.Awake();
		if (!base.IsInitialized)
		{
			Init();
		}
		Data = new SimpleDataHelper<TData>(this);
		base.Parameters.Grid.CellPrefab.SetActivate(active: false);
	}

	protected override void Start()
	{
		base.Start();
	}

	protected override CellGroupViewsHolder<TCellVH> CreateViewsHolder(int itemIndex)
	{
		CellGroupViewsHolder<TCellVH> cellGroupViewsHolder = base.CreateViewsHolder(itemIndex);
		TCellVH[] containingCellViewsHolders = cellGroupViewsHolder.ContainingCellViewsHolders;
		foreach (TCellVH val in containingCellViewsHolders)
		{
			if (val != null)
			{
				val.Adapter = this;
			}
		}
		return cellGroupViewsHolder;
	}

	protected override void UpdateViewsHolder(CellGroupViewsHolder<TCellVH> newOrRecycled)
	{
		base.UpdateViewsHolder(newOrRecycled);
		newOrRecycled.MarkForRebuild();
		ScheduleComputeVisibilityTwinPass();
	}

	protected override void UpdateCellViewsHolder(TCellVH viewsHolder)
	{
		viewsHolder.ItemData = Data[viewsHolder.ItemIndex];
		viewsHolder.UpdateFromModel(Data[viewsHolder.ItemIndex]);
		if (viewsHolder.selectImage != null)
		{
			viewsHolder.selectImage.SetActive(viewsHolder.IsSelected);
		}
		viewsHolder.MarkForRebuild();
		ScheduleComputeVisibilityTwinPass();
	}

	protected override void RebuildLayoutDueToScrollViewSizeChange()
	{
		SetAllModelsHavePendingSizeChange();
		base.RebuildLayoutDueToScrollViewSizeChange();
	}

	protected virtual void SetAllModelsHavePendingSizeChange()
	{
	}

	public void AddItemsAt(int index, IList<TData> items)
	{
		Data.InsertItems(index, items);
	}

	public void RemoveItemsFrom(int index, int count)
	{
		Data.RemoveItems(index, count);
	}

	public virtual void SetItems(List<TData> items)
	{
		if (items != null)
		{
			int num = CurrentSelectedIndex();
			if (num != -1)
			{
				num = -1;
				SelectHolder(-1);
			}
			Data.ResetItems(items);
			if (num != -1)
			{
				SelectHolder(num);
			}
		}
	}

	public void AutoSelectFirst()
	{
		SelectHolder(0);
	}

	public int CurrentSelectedIndex()
	{
		return mCurrentSelectedIndex;
	}

	public void SelectHolder(int currentIndex)
	{
		TCellVH val = null;
		if (mCurrentSelectedIndex != -1)
		{
			val = GetCellViewsHolder(mCurrentSelectedIndex);
			if (val != null)
			{
				val.IsSelected = false;
			}
		}
		for (int i = 0; i < Data.Count; i++)
		{
			val = GetCellViewsHolder(i);
			if (val != null)
			{
				val.IsSelected = false;
			}
			Data[i].m_Select = false;
		}
		if (currentIndex >= 0 && currentIndex < Data.Count)
		{
			val = GetCellViewsHolderIfVisible(currentIndex);
			if (val != null)
			{
				val.IsSelected = true;
			}
		}
		mCurrentSelectedIndex = currentIndex;
	}

	public void SelectHolder(TData item)
	{
		for (int i = 0; i < base.CellsCount; i++)
		{
			TCellVH cellViewsHolder = GetCellViewsHolder(i);
			if (cellViewsHolder.ItemData == item)
			{
				SelectHolder(cellViewsHolder.ItemIndex);
				break;
			}
		}
	}

	public void RefreshAllVH()
	{
		for (int i = 0; i < Data.Count; i++)
		{
			TCellVH cellViewsHolderIfVisible = GetCellViewsHolderIfVisible(i);
			TData model = Data[i];
			cellViewsHolderIfVisible?.UpdateFromModel(model);
		}
	}

	private bool MoveItem(int dir)
	{
		int num = mCurrentSelectedIndex + dir;
		if (num < 0 || num >= Data.Count)
		{
			return false;
		}
		TCellVH cellViewsHolderIfVisible = GetCellViewsHolderIfVisible(num);
		if (cellViewsHolderIfVisible == null)
		{
			ScrollTo(num);
		}
		cellViewsHolderIfVisible = GetCellViewsHolderIfVisible(num);
		if (cellViewsHolderIfVisible != null)
		{
			if (mMoveClickItem)
			{
				cellViewsHolderIfVisible.OnClickItem();
			}
			else
			{
				SelectHolder(num);
			}
			FormManager.Instance.MoveSelectedTip(cellViewsHolderIfVisible.views);
		}
		return true;
	}

	public override void OnMove(AxisEventData eventData)
	{
		if (!eventData.IsLeftMove)
		{
			base.OnMove(eventData);
			return;
		}
		switch (eventData.moveDir)
		{
		case MoveDirection.Right:
			if ((m_NavigationMode & Navigation.Mode.Horizontal) != Navigation.Mode.None && MoveItem(1))
			{
				return;
			}
			break;
		case MoveDirection.Up:
			if ((m_NavigationMode & Navigation.Mode.Vertical) != Navigation.Mode.None && MoveItem(-1))
			{
				return;
			}
			break;
		case MoveDirection.Left:
			if ((m_NavigationMode & Navigation.Mode.Horizontal) != Navigation.Mode.None && MoveItem(-1))
			{
				return;
			}
			break;
		case MoveDirection.Down:
			if ((m_NavigationMode & Navigation.Mode.Vertical) != Navigation.Mode.None && MoveItem(1))
			{
				return;
			}
			break;
		}
		base.OnMove(eventData);
	}

	public bool IsMultiSelected()
	{
		return mMultiSelected;
	}
}
