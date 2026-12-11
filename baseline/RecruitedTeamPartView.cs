using System;
using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class RecruitedTeamPartView : MonoBehaviour
{
	public Transform slotLayout;

	public GameObject itemSlotPre;

	public List<long> plotTeamList;

	public List<long> normalTeamList;

	public List<TeammateSlot> itemSlotList = new List<TeammateSlot>();

	private ToggleGroup toggleGroup;

	private TeammateSlot curSlot;

	public NpcEntity selectedEntity;

	private bool isNewOpen = true;

	private CanvasGroup canvasGp;

	public bool isPlayer
	{
		get
		{
			if (curSlot == null)
			{
				return false;
			}
			return curSlot.IsPlayer;
		}
	}

	private int TotalTeamCount
	{
		get
		{
			int num = 0;
			if (plotTeamList != null)
			{
				num += plotTeamList.Count;
			}
			if (normalTeamList != null)
			{
				num += normalTeamList.Count;
			}
			return num;
		}
	}

	private void Awake()
	{
		canvasGp = GetComponent<CanvasGroup>();
		OnInit();
	}

	private void OnEnable()
	{
		OnOpen();
	}

	private void OnDisable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEvent));
		plotTeamList = null;
		normalTeamList = null;
		RefreshTeamSlot();
	}

	public void OnInit()
	{
		toggleGroup = GetComponentInChildren<ToggleGroup>();
		TeammateSlot component = UnityEngine.Object.Instantiate(itemSlotPre, slotLayout).GetComponent<TeammateSlot>();
		component.SetActivate(active: true);
		component.InitItem(isPlayer: true, -1, toggleGroup);
		itemSlotList.Add(component);
		component.SetSlotEnabled(enabled: true);
		for (int i = 0; i < TeamManager.MAX_TEAM_COUNT - 1; i++)
		{
			component = UnityEngine.Object.Instantiate(itemSlotPre, slotLayout).GetComponent<TeammateSlot>();
			component.SetActivate(active: true);
			component.InitItem(isPlayer: false, i, toggleGroup);
			component.SetSlotEnabled(enabled: false);
			itemSlotList.Add(component);
		}
	}

	private void OnOpen()
	{
		for (int i = 0; i < itemSlotList.Count; i++)
		{
			toggleGroup.UnregisterToggle(itemSlotList[i].toggle);
		}
		for (int j = 0; j < itemSlotList.Count; j++)
		{
			toggleGroup.RegisterToggle(itemSlotList[j].toggle);
		}
		plotTeamList = TeamManager.Instance.GetPlayerTeamById(TeamManager.PLAYER_PLOT_TEAM_ID);
		normalTeamList = TeamManager.Instance.GetPlayerTeamById(TeamManager.PLAYER_TEAM_ID);
		curSlot = null;
		isNewOpen = true;
		itemSlotList[0].OnSlotSelected(isOn: true);
		RefreshTeamSlot();
		itemSlotList[0].toggle.isOn = true;
		for (int k = 1; k < itemSlotList.Count; k++)
		{
			itemSlotList[k].toggle.isOn = false;
		}
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEvent));
		MPEventManager instance2 = MPEventManager.Instance;
		instance2.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance2.onMPEvent, new MPEventManager.OnEventHandler(OnMPEvent));
	}

	private void TeammateCountChange()
	{
		if (plotTeamList == null)
		{
			plotTeamList = TeamManager.Instance.GetPlayerTeamById(TeamManager.PLAYER_PLOT_TEAM_ID);
		}
		if (normalTeamList == null)
		{
			normalTeamList = TeamManager.Instance.GetPlayerTeamById(TeamManager.PLAYER_TEAM_ID);
		}
		RefreshTeamSlot();
	}

	private void TeammateDeployStateChange()
	{
		if (normalTeamList != null || plotTeamList != null)
		{
			for (int i = 0; i < itemSlotList.Count; i++)
			{
				itemSlotList[i].CheckDeployState();
			}
		}
	}

	private void RefreshTeamSlot()
	{
		itemSlotList[0].SetSlotEnabled(enabled: true);
		AddOrRemoveSlot();
		for (int i = 1; i < itemSlotList.Count; i++)
		{
			itemSlotList[i].SetSlotEnabled(itemSlotList[i].Index < TotalTeamCount);
		}
		if (TotalTeamCount == 0)
		{
			itemSlotList[0].OnSlotSelected(isOn: true);
			return;
		}
		if (curSlot != null)
		{
			if (curSlot.CanSelected)
			{
				curSlot.OnSlotSelected(isOn: true);
			}
			else
			{
				itemSlotList[0].OnSlotSelected(isOn: true);
			}
		}
		TeammateDeployStateChange();
	}

	private void AddOrRemoveSlot()
	{
		TeammateSlot teammateSlot = null;
		if (plotTeamList == null || plotTeamList.Count == 0)
		{
			if (itemSlotList.Count > TeamManager.MAX_TEAM_COUNT)
			{
				for (int num = itemSlotList.Count - 1; num > TeamManager.MAX_TEAM_COUNT - 1; num--)
				{
					teammateSlot = itemSlotList[num];
					itemSlotList.Remove(teammateSlot);
					UnityEngine.Object.Destroy(teammateSlot.gameObject);
				}
			}
			return;
		}
		int num2 = itemSlotList.Count - TeamManager.MAX_TEAM_COUNT - plotTeamList.Count;
		if (num2 > 0)
		{
			for (int i = 0; i < num2; i++)
			{
				teammateSlot = itemSlotList[itemSlotList.Count - 1];
				itemSlotList.Remove(teammateSlot);
				UnityEngine.Object.Destroy(teammateSlot.gameObject);
			}
			return;
		}
		for (int j = 0; j < Mathf.Abs(num2); j++)
		{
			teammateSlot = UnityEngine.Object.Instantiate(itemSlotPre, slotLayout).GetComponent<TeammateSlot>();
			teammateSlot.InitItem(isPlayer: false, itemSlotList.Count - 1, toggleGroup);
			teammateSlot.SetSlotEnabled(enabled: false);
			itemSlotList.Add(teammateSlot);
		}
	}

	public void SlotSelected(TeammateSlot slot)
	{
		if (TotalTeamCount <= slot.Index)
		{
			return;
		}
		if (!isNewOpen)
		{
			if (LearnViewNew.Instance != null && ((slot.IsPlayer && !LearnViewNew.Instance.isShowNpc) || (LearnViewNew.Instance.npcEntity != null && !slot.IsPlayer && LearnViewNew.Instance.isShowNpc && LearnViewNew.Instance.npcEntity.guid == GetNpcId(slot.Index))))
			{
				return;
			}
		}
		else
		{
			isNewOpen = false;
		}
		if (LearnViewNew.Instance != null)
		{
			LearnViewNew.Instance.isShowNpc = !slot.IsPlayer;
			if (!slot.IsPlayer)
			{
				LearnViewNew.Instance.npcEntity = WorldManager.Instance.GetEntity(GetNpcId(slot.Index)) as NpcEntity;
				selectedEntity = LearnViewNew.Instance.npcEntity;
				if (LearnViewNew.Instance.npcEntity == null)
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogError("选中的Npc无法获得实体");
					}
					return;
				}
			}
		}
		curSlot = slot;
		MPEventArgs args = new MPEventArgs(MPETypes.Switch_Teammate);
		MPEventManager.Instance.AddNewEventImmediately(args);
	}

	private bool OnMPEvent(MPEventArgs args)
	{
		if (args.Type == MPETypes.TeamStateChange)
		{
			bool num = (bool)args.Params[0];
			bool flag = (bool)args.Params[1];
			if (num)
			{
				TeammateCountChange();
			}
			if (flag)
			{
				TeammateDeployStateChange();
			}
		}
		return true;
	}

	public void ShowOrHideView(bool isShow)
	{
		if (canvasGp != null)
		{
			canvasGp.alpha = (isShow ? 1 : 0);
			canvasGp.blocksRaycasts = isShow;
		}
	}

	public long GetNpcId(int index)
	{
		if (index < 0)
		{
			return -1L;
		}
		if (plotTeamList != null && plotTeamList.Count > 0)
		{
			if (index < plotTeamList.Count)
			{
				return plotTeamList[index];
			}
			index -= plotTeamList.Count;
		}
		if (index < 0)
		{
			return -1L;
		}
		if (normalTeamList != null && normalTeamList.Count > 0 && index < normalTeamList.Count)
		{
			return normalTeamList[index];
		}
		return -1L;
	}
}
