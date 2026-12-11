using System;
using Com.TheFallenGames.OSA.CustomAdapters.GridView;
using SweetPotato;

namespace Your.Namespace.Here.UniqueStringHereToAvoidNamespaceConflicts.Grids;

public class MainViewQuestListAdapter : UIItemGridOSA<MainViewQuestListItemModel, MainViewQuestListItemViewsHolder>
{
	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (MPEventManager.Instance != null)
		{
			MPEventManager instance = MPEventManager.Instance;
			instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
		}
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		if (MPEventManager.Instance != null)
		{
			MPEventManager instance = MPEventManager.Instance;
			instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		if (MPEventManager.Instance != null)
		{
			MPEventManager instance = MPEventManager.Instance;
			instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
		}
	}

	protected override void Update()
	{
		base.Update();
		int numVisibleCells = GetNumVisibleCells();
		for (int i = 0; i < numVisibleCells; i++)
		{
			GetCellViewsHolder(i)?.JustUpdate();
		}
	}

	protected override CellGroupViewsHolder<MainViewQuestListItemViewsHolder> GetNewCellGroupViewsHolder()
	{
		return new MyCellGroupViewsHolder();
	}

	public bool IsHaveCondUIDoingAnim()
	{
		if (base.Data == null)
		{
			return false;
		}
		for (int i = 0; i < base.Data.Count; i++)
		{
			MainViewQuestListItemViewsHolder cellViewsHolderIfVisible = GetCellViewsHolderIfVisible(i);
			if (cellViewsHolderIfVisible != null && cellViewsHolderIfVisible.IsHaveCondSlotDoingDeleteAnim())
			{
				return true;
			}
		}
		return false;
	}

	public void UpdateUI()
	{
		for (int i = 0; i < base.Data.Count; i++)
		{
			GetCellViewsHolderIfVisible(i)?.UpdateFromModel(base.Data[i]);
		}
	}

	private bool OnEvent(MPEventArgs args)
	{
		if (args.Type == MPETypes.AchiveCondition)
		{
			for (int i = 0; i < base.Data.Count; i++)
			{
				MainViewQuestListItemViewsHolder cellViewsHolderIfVisible = GetCellViewsHolderIfVisible(i);
				if (cellViewsHolderIfVisible != null && !cellViewsHolderIfVisible.OnCondFinish((int)args.Params[0]))
				{
					ForceUpdateViewsHolderIfVisible(i);
				}
			}
		}
		else if (args.Type == MPETypes.ON_NPCCHATVIEW_CLOSE)
		{
			for (int j = 0; j < base.Data.Count; j++)
			{
				GetCellViewsHolderIfVisible(j)?.JustUpdate();
			}
		}
		return true;
	}
}
