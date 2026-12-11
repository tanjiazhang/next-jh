using System;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using LitJson;
using SweetPotato;
using SweetPotato.Event_CaiDian;
using UnityEngine;

public class MapAreaEvent
{
	public UnitEntity m_ScriptEntity;

	public long m_ProtoId;

	public double m_AcceptTime;

	public MapAreaEventState m_MapAreaEventState;

	public long m_RandomSwapPointId;

	public bool m_RandomSwapPointNpcLoadFinished;

	public bool m_RandomSwapPointNpcSetNpcBack;

	public bool m_RandomSwapPointNpcFindWayFinished;

	public long m_RandonEventPointId;

	public List<int> m_RandomSwapPointNpcGuids = new List<int>();

	public Dictionary<string, long> m_EventRandomItems = new Dictionary<string, long>();

	public Dictionary<int, List<int>> m_RandomSwapPointNpcGuidsDic = new Dictionary<int, List<int>>();

	public EntrustEventPrototype Prototype;

	public List<Item> m_RewardItems = new List<Item>();

	public Dictionary<int, int> m_RewardAttris = new Dictionary<int, int>();

	private EventCaiDian_DianGroup m_EventCaiDianDianGroup;

	private List<string> m_CaiLeDeDian = new List<string>();

	public bool m_IsZhiYing;

	private bool IsLoadComplete;

	public void Init(long m_ProtoId)
	{
		this.m_ProtoId = m_ProtoId;
		m_AcceptTime = PlayerQuest.mainQuestTimeSecond;
		Prototype = EntrustEventPrototype.mTemplateList[m_ProtoId];
		m_MapAreaEventState = MapAreaEventState.None;
		m_RandomSwapPointId = 0L;
		m_RandomSwapPointNpcLoadFinished = false;
		m_RandomSwapPointNpcSetNpcBack = false;
		m_RandomSwapPointNpcFindWayFinished = false;
		m_RandonEventPointId = 0L;
		m_ScriptEntity = new UnitEntity();
		m_RewardItems.Clear();
		m_RewardAttris.Clear();
		GenerateRewardItems2(Prototype);
	}

	public void Update()
	{
		EntrustEventPrototype prototype = Prototype;
		switch (m_MapAreaEventState)
		{
		case MapAreaEventState.WaitingPreActionFinished:
			DoEventAcceptPreActionFinishedCheck(prototype);
			break;
		case MapAreaEventState.PreActionFinished:
			DoAccept();
			break;
		case MapAreaEventState.WaitingAcceptScriptFinished:
			DoCheckWaitingAcceptScriptFinished();
			break;
		case MapAreaEventState.WaitingFinishedScriptFinished:
			DoCheckWaitingFinishedScriptFinished();
			break;
		case MapAreaEventState.None:
		case MapAreaEventState.WaitingFinishedActionFinished:
		case MapAreaEventState.FinishedActionFinished:
		case MapAreaEventState.Finished:
			break;
		}
	}

	private void GenerateRewardItems2(EntrustEventPrototype entrustEventPrototype)
	{
		if (entrustEventPrototype.diffLevel <= 0 || string.IsNullOrEmpty(entrustEventPrototype.rewardId2))
		{
			return;
		}
		int diffLevel = entrustEventPrototype.diffLevel;
		string[] array = entrustEventPrototype.rewardId2.Split("&");
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split("|");
			if (array2.Length < 2)
			{
				continue;
			}
			int num = int.Parse(array2[0]);
			int num2 = int.Parse(array2[1]);
			List<Loot_items> infoByGroupID = Loot_items.GetInfoByGroupID(num);
			int num3 = diffLevel;
			float num4 = 0.2f;
			float num5 = 0f;
			if (UnityEngine.Random.Range(0f, 1f) < num4 + num5)
			{
				_ = WorldManager.Instance.m_PlayerEntity.jingjieGangLevel;
				num3++;
				if (num3 > 7)
				{
					num3 = diffLevel;
				}
			}
			infoByGroupID = GetEntrustLevelLootItems(infoByGroupID, diffLevel);
			if (infoByGroupID.Count <= 0 || num2 <= 0)
			{
				continue;
			}
			for (int j = 0; j < num2; j++)
			{
				Loot_items loot_items = infoByGroupID[UnityEngine.Random.Range(0, infoByGroupID.Count)];
				sbyte loottype = loot_items.loottype;
				if (loottype == 0)
				{
					int num6 = UnityEngine.Random.Range(loot_items.countMin, loot_items.countMax + 1);
					if (num6 > 0)
					{
						ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(loot_items.lootItemid);
						if (itemPrototype != null)
						{
							Item item = new Item();
							item.Create(itemPrototype);
							item.SetOverlap(num6);
							m_RewardItems.Add(item);
						}
					}
				}
				else
				{
					if (!m_RewardAttris.ContainsKey(loottype))
					{
						m_RewardAttris[loottype] = 0;
					}
					int num7 = UnityEngine.Random.Range(loot_items.countMin, loot_items.countMax + 1);
					m_RewardAttris[loottype] += num7;
				}
			}
		}
	}

	private List<Loot_items> GetEntrustLevelLootItems(List<Loot_items> lootItemsList, int entrustLevel)
	{
		List<Loot_items> list = new List<Loot_items>();
		list = lootItemsList.Where(delegate(Loot_items e)
		{
			ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(e.lootItemid);
			return (itemPrototype != null && (BaseProbability.IsInValue(itemPrototype.levelPro, entrustLevel) || e.lootlevel == entrustLevel)) ? true : false;
		}).ToList();
		if (list.Count <= 0)
		{
			for (int num = entrustLevel; num >= 0; num--)
			{
				int level = num;
				list = lootItemsList.Where(delegate(Loot_items e)
				{
					ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(e.lootItemid);
					return (itemPrototype != null && (BaseProbability.IsInValue(itemPrototype.levelPro, level) || e.lootlevel == level)) ? true : false;
				}).ToList();
				if (list.Count > 0)
				{
					return list;
				}
			}
			for (int num2 = entrustLevel; num2 <= 10; num2++)
			{
				int level2 = num2;
				list = lootItemsList.Where(delegate(Loot_items e)
				{
					ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(e.lootItemid);
					return (itemPrototype != null && (BaseProbability.IsInValue(itemPrototype.levelPro, level2) || e.lootlevel == level2)) ? true : false;
				}).ToList();
				if (list.Count > 0)
				{
					return list;
				}
			}
		}
		return list;
	}

	public void DoAccept()
	{
		EntrustEventPrototype fieldEventPrototype = Prototype;
		switch (m_MapAreaEventState)
		{
		case MapAreaEventState.None:
			DoEventAcceptPreAction(fieldEventPrototype);
			if (m_MapAreaEventState != MapAreaEventState.None)
			{
				break;
			}
			if (fieldEventPrototype.eventAcceptDialog > 0)
			{
				NpcChatView npcChatView2 = MainUILayer.Instance.FindOrElsePushForm("NpcChatView") as NpcChatView;
				if (m_RandomSwapPointNpcGuids.Count > 0)
				{
					npcChatView2.SetReplaceParamsE(m_RandomSwapPointNpcGuids.First());
					npcChatView2.ShowNpcTalk(fieldEventPrototype.eventAcceptDialog, m_RandomSwapPointNpcGuids.First(), showInteract: false, useNpcName: true);
				}
				else
				{
					npcChatView2.ShowNpcTalk(fieldEventPrototype.eventAcceptDialog, 0L);
				}
				npcChatView2.OnDialogClose = delegate
				{
					DoAcceptEventAction(fieldEventPrototype);
				};
			}
			else
			{
				DoAcceptEventAction(fieldEventPrototype);
			}
			break;
		case MapAreaEventState.PreActionFinished:
			if (fieldEventPrototype.eventAcceptDialog > 0)
			{
				NpcChatView npcChatView = MainUILayer.Instance.FindOrElsePushForm("NpcChatView") as NpcChatView;
				if (m_RandomSwapPointNpcGuids.Count > 0)
				{
					npcChatView.SetReplaceParamsE(m_RandomSwapPointNpcGuids.First());
					npcChatView.ShowNpcTalk(fieldEventPrototype.eventAcceptDialog, m_RandomSwapPointNpcGuids.First(), showInteract: false, useNpcName: true);
				}
				else
				{
					npcChatView.ShowNpcTalk(fieldEventPrototype.eventAcceptDialog, 0L);
				}
				npcChatView.OnDialogClose = delegate
				{
					DoAcceptEventAction(fieldEventPrototype);
					if (m_MapAreaEventState == MapAreaEventState.PreActionFinished)
					{
						m_MapAreaEventState = MapAreaEventState.None;
					}
				};
			}
			else
			{
				DoAcceptEventAction(fieldEventPrototype);
				if (m_MapAreaEventState == MapAreaEventState.PreActionFinished)
				{
					m_MapAreaEventState = MapAreaEventState.None;
				}
			}
			break;
		}
	}

	private void DoEventAcceptPreAction(EntrustEventPrototype fieldEventPrototype)
	{
		switch ((EntrustEventPrototype.MapAreaEventType)fieldEventPrototype.eventType)
		{
		case EntrustEventPrototype.MapAreaEventType.FET_NpcZhanDou:
		case EntrustEventPrototype.MapAreaEventType.FET_NpcWeiTuo:
		case EntrustEventPrototype.MapAreaEventType.FET_XiaoYouXi:
		case EntrustEventPrototype.MapAreaEventType.FET_NpcJiaoLiu:
		{
			if (!Tools.IsStrAvailable(fieldEventPrototype.npcCondition))
			{
				break;
			}
			string text = fieldEventPrototype.npcCondition.Split("&")[0];
			string[] array = fieldEventPrototype.npcCondition.Split("&")[1].Split("|");
			int num = int.Parse(array[UnityEngine.Random.Range(0, array.Length)]);
			long num2 = RandomNpcManager.Instance.SingleRefresh(num, needUpdateOnce: true);
			if (num2 == -1 && Debuger.EnableLog)
			{
				Debuger.LogWarningFormat("DoEventAcceptPreAction刷npc失败:{0}", num);
			}
			if (text.Equals("1"))
			{
				List<SpawnPointChild> npcGuidListRef = RandomNpcManager.Instance.GetNpcGuidListRef(num2);
				if (npcGuidListRef != null)
				{
					foreach (SpawnPointChild item in npcGuidListRef)
					{
						if (WorldManager.Instance.GetEntity(item.guid) is NpcEntity npcEntity)
						{
							SetNpcEntityPosOnPlayerBack(npcEntity);
						}
					}
				}
			}
			m_RandomSwapPointId = num2;
			m_MapAreaEventState = MapAreaEventState.WaitingPreActionFinished;
			break;
		}
		case EntrustEventPrototype.MapAreaEventType.FET_CaiDian:
		{
			GameObject go = UnityEngine.Object.Instantiate(Resources.Load<GameObject>(Prototype.eventAcceptAction.paramStr), AppGame.Instance.transform);
			m_EventCaiDianDianGroup = go.GetOrAddComponent<EventCaiDian_DianGroup>();
			m_EventCaiDianDianGroup.m_MapAreaEvent = this;
			m_EventCaiDianDianGroup.Init(m_CaiLeDeDian);
			m_EventCaiDianDianGroup.SetTarget(PlayerController.Instance.transform);
			break;
		}
		}
	}

	private void DoEventAcceptPreActionFinishedCheck(EntrustEventPrototype fieldEventPrototype)
	{
		EntrustEventPrototype.MapAreaEventType eventType = (EntrustEventPrototype.MapAreaEventType)fieldEventPrototype.eventType;
		if ((uint)(eventType - 4) > 3u)
		{
			return;
		}
		if (!Tools.IsStrAvailable(fieldEventPrototype.npcCondition))
		{
			m_MapAreaEventState = MapAreaEventState.PreActionFinished;
			return;
		}
		string text = fieldEventPrototype.npcCondition.Split("&")[0];
		List<SpawnPointChild> npcGuidListRef = RandomNpcManager.Instance.GetNpcGuidListRef(m_RandomSwapPointId);
		if (!m_RandomSwapPointNpcLoadFinished)
		{
			if (npcGuidListRef != null && npcGuidListRef.Count > 0)
			{
				m_RandomSwapPointNpcLoadFinished = true;
			}
			foreach (SpawnPointChild item in npcGuidListRef)
			{
				if (!(WorldManager.Instance.GetEntity(item.guid) is NpcEntity npcEntity))
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogWarningFormat("事件刷出的随机npc：{0},找不到", item);
					}
					m_RandomSwapPointNpcLoadFinished = false;
				}
				else if (Vector3.Distance(npcEntity.savePos, PlayerController.Instance.Position) >= (float)WorldManager.Instance.loaddis)
				{
					SetNpcEntityPosOnPlayerBack(npcEntity);
					m_RandomSwapPointNpcLoadFinished = false;
				}
				else if (npcEntity.m_UnitController == null)
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogWarningFormat("事件刷出的随机npcController：{0},找不到", item);
					}
					m_RandomSwapPointNpcLoadFinished = false;
					SetNpcEntityPosOnPlayerBack(npcEntity);
				}
				else if (!npcEntity.m_UnitController.m_MeshComponent.IsLoadComplete())
				{
					m_RandomSwapPointNpcLoadFinished = false;
				}
			}
			if (npcGuidListRef != null && npcGuidListRef.Count > 0 && m_RandomSwapPointNpcLoadFinished)
			{
				m_RandomSwapPointNpcGuids.Clear();
				for (int i = 0; i < npcGuidListRef?.Count; i++)
				{
					m_RandomSwapPointNpcGuids.Add(npcGuidListRef[i].guid);
				}
			}
		}
		if (!m_RandomSwapPointNpcLoadFinished || !text.Equals("1"))
		{
			return;
		}
		if (!m_RandomSwapPointNpcSetNpcBack)
		{
			if (npcGuidListRef != null)
			{
				foreach (SpawnPointChild item2 in npcGuidListRef)
				{
					NpcEntity npcEntity2 = WorldManager.Instance.GetEntity(item2.guid) as NpcEntity;
					SetNpcEntityPosOnPlayerBack(npcEntity2);
					npcEntity2.m_Controller.SetPosition(npcEntity2.savePos, findFhy: true, savePos: true);
				}
			}
			m_RandomSwapPointNpcSetNpcBack = true;
			return;
		}
		if (!m_RandomSwapPointNpcFindWayFinished)
		{
			m_RandomSwapPointNpcFindWayFinished = true;
			if (npcGuidListRef != null)
			{
				foreach (SpawnPointChild item3 in npcGuidListRef)
				{
					NpcEntity npcEntity3 = WorldManager.Instance.GetEntity(item3.guid) as NpcEntity;
					NpcController npcController = npcEntity3.m_UnitController as NpcController;
					Vector3 vector = PlayerController.Instance.transform.position + PlayerController.Instance.transform.forward * 1f;
					if (Vector3.Distance(vector, npcController.Position) > 0.2f)
					{
						npcEntity3.m_UnitController.AutoFindWay(vector, 0.15f, 4f, delegate
						{
							npcController?.m_AnimationComponent.BreakPrimAnm();
							npcController?.m_AnimationComponent.PlayAnim("idel");
							npcController?.FaceToHero(isImmil: true);
						});
						m_RandomSwapPointNpcFindWayFinished = false;
					}
					if (!npcController.m_MoveComponent.IsNavStop())
					{
						m_RandomSwapPointNpcFindWayFinished = false;
					}
					if (Vector3.Distance(PlayerController.Instance.transform.position, npcController.Position) <= 1.2f)
					{
						npcEntity3.m_UnitController.StopMove();
						npcController?.m_AnimationComponent.BreakPrimAnm();
						npcController?.m_AnimationComponent.PlayAnim("idel");
						npcController?.FaceToHero(isImmil: true);
						PlayerController.Instance.FaceTarget(npcController.Position);
						m_RandomSwapPointNpcFindWayFinished = true;
					}
				}
			}
		}
		if (m_RandomSwapPointNpcFindWayFinished)
		{
			m_MapAreaEventState = MapAreaEventState.PreActionFinished;
		}
	}

	private void DoAcceptEventAction(EntrustEventPrototype fieldEventPrototype)
	{
		if (Tools.IsStrAvailable(fieldEventPrototype.acceptAddItems))
		{
			AddItems(fieldEventPrototype.acceptAddItems);
		}
		if (fieldEventPrototype.acceptScript > 0)
		{
			AutomatScriptManager.Instance.ExeScript((uint)fieldEventPrototype.acceptScript, m_ScriptEntity, AutomatScript.ScriptType.ST_NONE);
			m_MapAreaEventState = MapAreaEventState.WaitingAcceptScriptFinished;
		}
		m_AcceptTime = PlayerQuest.mainQuestTimeSecond;
		DoEventAcceptAction(fieldEventPrototype);
	}

	private void DoEventAcceptAction(EntrustEventPrototype fieldEventPrototype)
	{
		if (fieldEventPrototype.eventType != 5)
		{
			return;
		}
		if (m_RandomSwapPointNpcGuids.Count < 0)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("FieldEventType.FET_NpcWeiTuo: this.m_RandomSwapPointNpcGuids.Count < 0");
			}
			Singleton<MapAreaEventManager>.Instance.RejectEvent(m_ScriptEntity);
			return;
		}
		if (WorldManager.Instance.GetEntity(m_RandomSwapPointNpcGuids.First()) is NpcEntity { m_EntrustManager: not null } npcEntity)
		{
			int num = fieldEventPrototype.eventAcceptAction.paramIntArr[0];
			npcEntity.m_EntrustManager.m_EventFinishedTimeByAreaEvent.Remove(num);
			npcEntity.m_EntrustManager.m_DirectChatWeituo = true;
			npcEntity.m_EntrustManager.AcceptEntrust(num);
			return;
		}
		if (Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("npcid:{0} npcEntity == null || npcEntity.m_EntrustManager == null", m_RandomSwapPointNpcGuids.First());
		}
		Singleton<MapAreaEventManager>.Instance.RejectEvent(m_ScriptEntity);
	}

	public void DoFinish()
	{
		if (Prototype.eventFinishDialog > 0)
		{
			DoFinisedEventDialog(Prototype);
		}
		else
		{
			DoFinisedEventAction(Prototype);
		}
	}

	private void DoFinisedEventDialog(EntrustEventPrototype fieldEventPrototype)
	{
		int eventFinishDialog = fieldEventPrototype.eventFinishDialog;
		NpcChatView npcChatView = MainUILayer.Instance.FindOrElsePushForm("NpcChatView") as NpcChatView;
		if (m_RandomSwapPointNpcGuids.Count > 0)
		{
			npcChatView.SetReplaceParamsE(m_RandomSwapPointNpcGuids.First());
			npcChatView.ShowNpcTalk(eventFinishDialog, m_RandomSwapPointNpcGuids.First(), showInteract: false, useNpcName: true);
		}
		else
		{
			npcChatView.ShowNpcTalk(eventFinishDialog, 0L);
		}
		npcChatView.OnDialogClose = delegate
		{
			DoFinisedEventAction(Prototype);
		};
	}

	private void DoFinisedEventAction(EntrustEventPrototype fieldEventPrototype)
	{
		if (Tools.IsStrAvailable(fieldEventPrototype.finishAddItems))
		{
			AddItems(fieldEventPrototype.finishAddItems);
		}
		DoReward(fieldEventPrototype);
		if (fieldEventPrototype.finishScript > 0)
		{
			AutomatScriptManager.Instance.ExeScript((uint)fieldEventPrototype.finishScript, m_ScriptEntity, AutomatScript.ScriptType.ST_NONE);
			m_MapAreaEventState = MapAreaEventState.WaitingFinishedScriptFinished;
		}
		DoEventFinisedAction(fieldEventPrototype);
	}

	private void DoEventFinisedAction(EntrustEventPrototype fieldEventPrototype)
	{
		if (fieldEventPrototype.eventType != 5)
		{
			return;
		}
		if (m_RandomSwapPointNpcGuids.Count < 0)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("FieldEventType.FET_NpcWeiTuo: this.m_RandomSwapPointNpcGuids.Count < 0");
			}
		}
		else if (WorldManager.Instance.GetEntity(m_RandomSwapPointNpcGuids.First()) is NpcEntity { m_EntrustManager: not null } npcEntity)
		{
			int num = fieldEventPrototype.eventAcceptAction.paramIntArr[0];
			npcEntity.m_EntrustManager.m_EventFinishedTimeByAreaEvent.Remove(num);
			npcEntity.m_EntrustManager.m_DirectChatWeituo = false;
		}
		else if (Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("npcid:{0} npcEntity == null || npcEntity.m_EntrustManager == null", m_RandomSwapPointNpcGuids.First());
		}
	}

	public bool IsTimeOver()
	{
		if (Prototype == null || Prototype.timeLimit <= 0)
		{
			return false;
		}
		if (m_MapAreaEventState != MapAreaEventState.None)
		{
			return false;
		}
		if (PlayerQuest.mainQuestTimeSecond - m_AcceptTime >= (double)Prototype.timeLimit)
		{
			return true;
		}
		return false;
	}

	public bool CanFinish()
	{
		if (m_MapAreaEventState == MapAreaEventState.Finished)
		{
			return true;
		}
		if (m_MapAreaEventState != MapAreaEventState.None)
		{
			return false;
		}
		bool flag = true;
		bool flag2 = true;
		EntrustEventPrototype prototype = Prototype;
		AnswerViewNew.SetCurrentMatchEntity(m_ScriptEntity);
		if (prototype.finishCondition != null && !AnswerViewNew.IsMatchMultCondition(prototype.finishCondition, null))
		{
			flag = false;
		}
		if (Prototype.eventType == 10)
		{
			flag2 = false;
			if (m_EventCaiDianDianGroup != null && m_EventCaiDianDianGroup.IsCaiLeAll())
			{
				flag2 = true;
			}
		}
		return flag && flag2;
	}

	public void Clear()
	{
		if (m_EventCaiDianDianGroup != null)
		{
			UnityEngine.Object.Destroy(m_EventCaiDianDianGroup.gameObject);
		}
	}

	public void SwapEventRandomNpc(string swapStr, int customGroupId = -1)
	{
		string[] array = Prototype.npcCondition.Split(";");
		if (!string.IsNullOrEmpty(swapStr))
		{
			array = swapStr.Split(";");
		}
		List<int> list = new List<int>();
		for (int i = 0; i < array.Length; i++)
		{
			string obj = array[i];
			string text = obj.Split("&")[0];
			string[] array2 = obj.Split("&")[1].Split("|");
			int num = int.Parse(array2[UnityEngine.Random.Range(0, array2.Length)]);
			long num2 = RandomNpcManager.Instance.SingleRefresh(num, needUpdateOnce: true);
			if (num2 == -1 && Debuger.EnableLog)
			{
				Debuger.LogWarningFormat("SwapEventRandomNpc刷npc失败:{0}", num);
			}
			List<SpawnPointChild> npcGuidListRef = RandomNpcManager.Instance.GetNpcGuidListRef(num2);
			if (!m_RandomSwapPointNpcGuidsDic.ContainsKey(i))
			{
				m_RandomSwapPointNpcGuidsDic[i] = new List<int>();
			}
			for (int j = 0; j < npcGuidListRef?.Count; j++)
			{
				NpcController npcController = WorldManager.Instance.GetUnit(npcGuidListRef[j].guid) as NpcController;
				if (npcController != null)
				{
					npcController.ReloadAiScript();
				}
				list.Add(npcGuidListRef[j].guid);
				m_RandomSwapPointNpcGuidsDic[i].Add(npcGuidListRef[j].guid);
			}
			if (!text.Equals("1"))
			{
				continue;
			}
			List<SpawnPointChild> npcGuidListRef2 = RandomNpcManager.Instance.GetNpcGuidListRef(num2);
			if (npcGuidListRef2 == null)
			{
				continue;
			}
			foreach (SpawnPointChild item in npcGuidListRef2)
			{
				if (WorldManager.Instance.GetEntity(item.guid) is NpcEntity npcEntity)
				{
					SetNpcEntityPosOnPlayerBack(npcEntity);
				}
			}
		}
		if (m_RandomSwapPointNpcGuidsDic.Count <= 0)
		{
			return;
		}
		foreach (int item2 in list)
		{
			Singleton<MapAreaEventManager>.Instance.m_NpcSpawnCorrelation[item2] = new Dictionary<int, List<int>>();
			foreach (KeyValuePair<int, List<int>> item3 in m_RandomSwapPointNpcGuidsDic)
			{
				if (!Singleton<MapAreaEventManager>.Instance.m_NpcSpawnCorrelation[item2].ContainsKey(item3.Key))
				{
					Singleton<MapAreaEventManager>.Instance.m_NpcSpawnCorrelation[item2][item3.Key] = new List<int>();
				}
				Singleton<MapAreaEventManager>.Instance.m_NpcSpawnCorrelation[item2][item3.Key].AddRange(item3.Value);
			}
		}
	}

	public void FieldEventSetNpcsCanBeKill(int groupId = -1)
	{
		if (groupId != -1)
		{
			foreach (int item in m_RandomSwapPointNpcGuidsDic[groupId])
			{
				NpcController npcController = WorldManager.Instance.GetUnit(item) as NpcController;
				if (!(npcController == null))
				{
					npcController.m_NpcEntity.SetCanBeKill();
				}
			}
			return;
		}
		foreach (int randomSwapPointNpcGuid in m_RandomSwapPointNpcGuids)
		{
			NpcController npcController2 = WorldManager.Instance.GetUnit(randomSwapPointNpcGuid) as NpcController;
			if (!(npcController2 == null))
			{
				npcController2.m_NpcEntity.SetCanBeKill();
			}
		}
	}

	public void FieldEventSetNpcsCanBeWin(int groupId = -1)
	{
		if (groupId != -1)
		{
			foreach (int item in m_RandomSwapPointNpcGuidsDic[groupId])
			{
				NpcController npcController = WorldManager.Instance.GetUnit(item) as NpcController;
				if (!(npcController == null))
				{
					npcController.m_NpcEntity.SetCanBeWin();
				}
			}
			return;
		}
		foreach (int randomSwapPointNpcGuid in m_RandomSwapPointNpcGuids)
		{
			NpcController npcController2 = WorldManager.Instance.GetUnit(randomSwapPointNpcGuid) as NpcController;
			if (!(npcController2 == null))
			{
				npcController2.m_NpcEntity.SetCanBeWin();
			}
		}
	}

	public void FieldEventSetScriptSwapNpcsCanBeKillOrWin(int group, bool isWin)
	{
		if (!m_RandomSwapPointNpcGuidsDic.ContainsKey(group))
		{
			return;
		}
		foreach (int item in m_RandomSwapPointNpcGuidsDic[group])
		{
			if (WorldManager.Instance.GetEntity(item) is NpcEntity npcEntity)
			{
				if (isWin)
				{
					npcEntity.SetCanBeWin();
				}
				else
				{
					npcEntity.SetCanBeKill();
				}
			}
		}
	}

	public void GroupRandomNpcsFindWay(int groupId, Vector3 desPos)
	{
		if (!m_RandomSwapPointNpcGuidsDic.ContainsKey(groupId))
		{
			return;
		}
		foreach (int item in m_RandomSwapPointNpcGuidsDic[groupId])
		{
			NpcController npcController = WorldManager.Instance.GetUnit(item) as NpcController;
			if (!(npcController == null))
			{
				npcController.m_MoveComponent.AutoFindWay(desPos, 0.2f, 4f, delegate
				{
				});
			}
		}
	}

	public void GroupRandomNpcsStopFindWay(int groupId)
	{
		if (!m_RandomSwapPointNpcGuidsDic.ContainsKey(groupId))
		{
			return;
		}
		foreach (int item in m_RandomSwapPointNpcGuidsDic[groupId])
		{
			NpcController npcController = WorldManager.Instance.GetUnit(item) as NpcController;
			if (!(npcController == null))
			{
				npcController.m_MoveComponent.StopFindWay();
			}
		}
	}

	public bool GroupRandomNpcsFindWayFinished(int groupId)
	{
		bool result = true;
		if (!m_RandomSwapPointNpcGuidsDic.ContainsKey(groupId))
		{
			return false;
		}
		foreach (int item in m_RandomSwapPointNpcGuidsDic[groupId])
		{
			NpcController npcController = WorldManager.Instance.GetUnit(item) as NpcController;
			if (npcController == null)
			{
				result = false;
			}
			else if (!npcController.m_MoveComponent.IsNavStop())
			{
				result = false;
			}
		}
		return result;
	}

	public bool GroupRandomNpcsFaceToUnit(int groupId, int targetUnitId)
	{
		bool result = true;
		if (!m_RandomSwapPointNpcGuidsDic.ContainsKey(groupId))
		{
			return false;
		}
		UnitController unit = WorldManager.Instance.GetUnit(targetUnitId);
		if (unit == null)
		{
			return false;
		}
		foreach (int item in m_RandomSwapPointNpcGuidsDic[groupId])
		{
			NpcController npcController = WorldManager.Instance.GetUnit(item) as NpcController;
			if (npcController == null)
			{
				result = false;
			}
			else
			{
				npcController.SetDirection(unit.Position - npcController.Position, isImmi: true);
			}
		}
		return result;
	}

	public void SetGroupNpcsPos(int groupId, string setPosStr)
	{
		if (!m_RandomSwapPointNpcGuidsDic.ContainsKey(groupId) || string.IsNullOrEmpty(setPosStr))
		{
			return;
		}
		foreach (int item in m_RandomSwapPointNpcGuidsDic[groupId])
		{
			if (!(WorldManager.Instance.GetEntity(item) is NpcEntity npcEntity))
			{
				continue;
			}
			string text = setPosStr.Split("&")[0];
			string obj = setPosStr.Split("&")[1];
			float x = float.Parse(obj.Split("|")[0]);
			float y = float.Parse(obj.Split("|")[1]);
			float z = float.Parse(obj.Split("|")[2]);
			bool flag = false;
			bool flag2 = false;
			float result = 0f;
			float result2 = 0f;
			float result3 = 0f;
			float result4 = 0f;
			if (setPosStr.Split("&").Length > 2)
			{
				flag = true;
				string text2 = setPosStr.Split("&")[2];
				float.TryParse(text2.Split("|")[0], out result);
				float.TryParse(text2.Split("|")[1], out result2);
				if (text2.Split("|").Length > 2)
				{
					flag2 = true;
					float.TryParse(text2.Split("|")[2], out result3);
					float.TryParse(text2.Split("|")[3], out result4);
				}
			}
			if (text.Equals("0"))
			{
				NpcController npcController = npcEntity.m_UnitController as NpcController;
				if (npcController != null)
				{
					npcController.SetPosition(new Vector3(x, y, z), findFhy: true, savePos: true);
				}
				else
				{
					npcEntity.savePos = new Vector3(x, y, z);
				}
			}
			else if (text.Equals("1"))
			{
				if (flag)
				{
					SetNpcEntityPosOnPlayerBack(npcEntity, result, result2);
				}
				else
				{
					SetNpcEntityPosOnPlayerBack(npcEntity);
				}
			}
			else if (text.Equals("2") && flag && flag2)
			{
				SetNpcEntityPosOnPlayerCantSeeHighOrLowPos(npcEntity, result, result2, result3, result4);
			}
		}
	}

	public bool CheckGroupNpcLoadComplete(int groupId)
	{
		bool result = true;
		if (!m_RandomSwapPointNpcGuidsDic.ContainsKey(groupId))
		{
			return false;
		}
		foreach (int item in m_RandomSwapPointNpcGuidsDic[groupId])
		{
			NpcController npcController = WorldManager.Instance.GetUnit(item) as NpcController;
			if (npcController == null || !npcController.m_LoadBodyComplete)
			{
				result = false;
				break;
			}
		}
		return result;
	}

	public bool RandomOneEventPoint(int type, float r)
	{
		if (EntrustEventPointPrototype.mTemplateListByType.TryGetValue(type, out var value))
		{
			List<EntrustEventPointPrototype> list = (from e in value
				where !Singleton<MapAreaEventManager>.Instance.m_UsedEventPoints.Contains(e.id)
				where Vector3.Distance(PlayerController.Instance.Position, e.GetPos()) <= r
				select e).ToList();
			if (list.Count > 0)
			{
				m_RandonEventPointId = list[UnityEngine.Random.Range(0, list.Count)].id;
				return true;
			}
		}
		return false;
	}

	public bool SetGroupNpcsPosToRandomEventPoint(int groupId)
	{
		if (!m_RandomSwapPointNpcGuidsDic.ContainsKey(groupId))
		{
			return false;
		}
		if (m_RandonEventPointId > 0 && EntrustEventPointPrototype.mTemplateList.TryGetValue(m_RandonEventPointId, out var value))
		{
			Vector3 vector = new Vector3(value.x, value.y, value.z);
			foreach (int item in m_RandomSwapPointNpcGuidsDic[groupId])
			{
				if (WorldManager.Instance.GetEntity(item) is NpcEntity npcEntity)
				{
					NpcController npcController = npcEntity.m_UnitController as NpcController;
					if (npcController != null)
					{
						npcController.SetPosition(vector, findFhy: true, savePos: true);
					}
					else
					{
						npcEntity.savePos = vector;
					}
				}
			}
		}
		return false;
	}

	public bool FieldEventSetGroupNpcPosToWoDianChildPos(int groupId, int woDianGroupId, string posObjName)
	{
		if (!m_RandomSwapPointNpcGuidsDic.ContainsKey(groupId))
		{
			return false;
		}
		if (!m_RandomSwapPointNpcGuidsDic.ContainsKey(woDianGroupId))
		{
			return false;
		}
		List<int> list = m_RandomSwapPointNpcGuidsDic[groupId];
		int num = m_RandomSwapPointNpcGuidsDic[woDianGroupId].First();
		NpcController npcController = WorldManager.Instance.GetUnit(num) as NpcController;
		if (npcController == null || npcController.m_WoDianObj == null)
		{
			return false;
		}
		Transform transform = Tools.FindChildRecursive(npcController.m_WoDianObj.transform, posObjName);
		if (transform == null)
		{
			return false;
		}
		Vector3 vector = transform.position;
		foreach (int item in list)
		{
			if (WorldManager.Instance.GetEntity(item) is NpcEntity npcEntity)
			{
				NpcController npcController2 = npcEntity.m_UnitController as NpcController;
				vector = Tools.GetPhyPos(vector);
				vector = MoveComponent.GetPositionOnNavMesh(vector);
				if (npcController2 != null)
				{
					npcController2.SetPosition(vector, findFhy: true, savePos: true);
				}
				else
				{
					npcEntity.savePos = vector;
				}
			}
		}
		return true;
	}

	public void FieldEventRandomOneItem(string key, string lootGroupStrIds)
	{
		List<int> list = (from e in lootGroupStrIds.Split(",")
			select int.Parse(e)).ToList();
		if (list.Count > 0)
		{
			int lootGroupId = list[UnityEngine.Random.Range(0, list.Count)];
			Loot_items oneItemByGroupId = LootMgr.Instance.GetOneItemByGroupId(lootGroupId);
			if (oneItemByGroupId != null)
			{
				m_EventRandomItems[key] = oneItemByGroupId.lootItemid;
			}
		}
	}

	public bool FieldEventRandomOneNpcExistItem(string key, int npcId)
	{
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(npcId) as NpcEntity;
		if (npcEntity == null || npcEntity.m_itemStorage == null)
		{
			return false;
		}
		List<Item> list = (from e in npcEntity.m_itemStorage.GetAllItems(IncEqu: true)
			select e as Item into e
			where e.GetItemPro().type != 2 && e.GetSlot() >= npcEntity.m_itemStorage.SubSlotBagBegin
			select e).ToList();
		if (list.Count <= 0)
		{
			return false;
		}
		Item item = list[UnityEngine.Random.Range(0, list.Count)];
		m_EventRandomItems[key] = item.m_pProtoId;
		if (Debuger.EnableLog)
		{
			Debuger.LogFormat($"FieldEventRandomOnePlayerExistItem(string {key}) itemId {m_EventRandomItems[key]}");
		}
		return true;
	}

	public bool FieldEventRandomOneGroupNpcExistItem(string key, int groupId)
	{
		if (!m_RandomSwapPointNpcGuidsDic.ContainsKey(groupId))
		{
			return false;
		}
		int num = m_RandomSwapPointNpcGuidsDic[groupId].FirstOrDefault();
		if (!(WorldManager.Instance.GetEntity(num) is NpcEntity { m_itemStorage: not null } npcEntity))
		{
			return false;
		}
		List<Item> list = (from e in npcEntity.m_itemStorage.GetAllItems(IncEqu: true)
			select e as Item into e
			where e.GetItemPro().type != 2
			select e).ToList();
		if (list.Count <= 0)
		{
			return false;
		}
		Item item = list[UnityEngine.Random.Range(0, list.Count)];
		m_EventRandomItems[key] = item.m_pProtoId;
		if (Debuger.EnableLog)
		{
			Debuger.LogFormat($"FieldEventRandomOneGroupNpcExistItem(string {key}, int {groupId}) itemId {m_EventRandomItems[key]}");
		}
		return true;
	}

	public bool FieldEventCheckGroupNpcBeWin(int groupId)
	{
		if (m_RandomSwapPointNpcGuidsDic.ContainsKey(groupId))
		{
			bool flag = true;
			foreach (int item in m_RandomSwapPointNpcGuidsDic[groupId])
			{
				if (!WorldManager.Instance.m_PlayerEntity.m_WinedNpc.Contains(item))
				{
					flag = false;
				}
			}
			if (flag)
			{
				return true;
			}
		}
		return false;
	}

	public void DoFail()
	{
		if (Debuger.EnableLog)
		{
			Debuger.LogFormat("MapAreaEvent.DoFail({0})", m_ProtoId);
		}
	}

	public void DoReject()
	{
		if (Debuger.EnableLog)
		{
			Debuger.LogFormat("MapAreaEvent.DoReject({0})", m_ProtoId);
		}
	}

	private void DoReward(EntrustEventPrototype fieldEventPrototype)
	{
		if (fieldEventPrototype.rewardId > 0)
		{
			LootMgr.Instance.LootItemsByGroupId(fieldEventPrototype.rewardId);
		}
		foreach (KeyValuePair<int, int> rewardAttri in m_RewardAttris)
		{
			int key = rewardAttri.Key;
			int value = rewardAttri.Value;
			if (value != 0)
			{
				WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField((AttriType)key, value);
			}
		}
		foreach (Item rewardItem in m_RewardItems)
		{
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(rewardItem.m_pProtoId, rewardItem.GetOverlap(), mbPopMsgBox: true, rewardItem.weaponWeiLi, rewardItem.m_Quality);
		}
	}

	private void AddItems(string addExpression)
	{
		string[] array = addExpression.Split("&");
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split("|");
			if (array2.Length == 2)
			{
				int num = int.Parse(array2[0]);
				int num2 = int.Parse(array2[1]);
				if (num2 > 0)
				{
					PlayerController.Instance.m_Entity.m_itemStorage.CreateAndAddByItemId(num, Mathf.Abs(num2));
				}
				else if (num2 < 0)
				{
					PlayerController.Instance.m_Entity.m_itemStorage.RemoveItem(num, Mathf.Abs(num2));
				}
			}
		}
	}

	public void SetNpcEntityPosOnPlayerBackS(NpcEntity npcEntity, float rangeMin = 10f, float rangeMax = 15f)
	{
		SetNpcEntityPosOnPlayerBack(npcEntity, rangeMin, rangeMax);
	}

	public static void SetNpcEntityPosOnPlayerBack(NpcEntity npcEntity, float rangeMin = 10f, float rangeMax = 15f)
	{
		if (npcEntity == null)
		{
			return;
		}
		Vector3 playerBackRandomPos = GetPlayerBackRandomPos(rangeMin, rangeMax);
		Vector3 hitPos = playerBackRandomPos;
		int num = 10;
		while (!MoveComponent.GetPositionOnNavMesh(playerBackRandomPos, out hitPos, (float)num / 10f))
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogWarningFormat("pos:{0} can not nav", playerBackRandomPos);
			}
			playerBackRandomPos = GetPlayerBackRandomPos(rangeMin, rangeMax);
			num++;
			if (num > 1000)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("pos:{0} can not find nav pos", playerBackRandomPos);
				}
				break;
			}
		}
		npcEntity.savePos = hitPos;
		if (npcEntity.m_UnitController != null)
		{
			npcEntity.m_UnitController.SetPosition(hitPos, findFhy: false);
		}
	}

	public static Vector3 GetPlayerBackRandomPos(float rangeMin = 10f, float rangeMax = 15f)
	{
		Vector3 forward = CameraControllerNew.Instance.transform.forward;
		forward.y = 0f;
		Vector3 result = CameraControllerNew.Instance.transform.position - forward * UnityEngine.Random.Range(rangeMin, rangeMax);
		result += CameraControllerNew.Instance.transform.right * UnityEngine.Random.Range(-5f, 5f);
		result.y = PlayerController.Instance.Position.y;
		return result;
	}

	private void SetNpcEntityPosOnPlayerCantSeeHighOrLowPos(NpcEntity npcEntity, float rangeMin = 10f, float rangeMax = 15f, float minHigh = -10f, float maxHigh = 10f)
	{
		Vector3 playerCantSeeHighOrLowPos = GetPlayerCantSeeHighOrLowPos(rangeMin, rangeMax, minHigh, maxHigh);
		if (!(playerCantSeeHighOrLowPos == Vector3.zero))
		{
			npcEntity.savePos = playerCantSeeHighOrLowPos;
			if (npcEntity.m_UnitController != null)
			{
				npcEntity.m_UnitController.SetPosition(playerCantSeeHighOrLowPos, findFhy: false);
			}
		}
	}

	public Vector3 GetPlayerCantSeeHighOrLowPos(float rangeMin = 10f, float rangeMax = 15f, float minHigh = -10f, float maxHigh = 10f)
	{
		Vector3 vector = Vector3.zero;
		Vector3 position = PlayerController.Instance.Position;
		bool flag = false;
		int num = 0;
		while (num < 1000)
		{
			num++;
			if (num >= 900 && !flag)
			{
				flag = true;
				num = 0;
			}
			Vector3 vector2 = position + new Vector3(UnityEngine.Random.Range(0f - rangeMax, rangeMax), UnityEngine.Random.Range(0f - rangeMax, rangeMax), UnityEngine.Random.Range(0f - rangeMax, rangeMax));
			float num2 = Vector3.Distance(position, vector2);
			if (!(num2 <= rangeMax) || !(num2 >= rangeMin))
			{
				continue;
			}
			Vector3 hitPos = Vector3.zero;
			float num3 = position.y + minHigh;
			float num4 = position.y + maxHigh;
			if (!MoveComponent.GetPositionOnNavMesh(vector2, out hitPos) || (!flag && !(hitPos.y <= num3) && !(hitPos.y >= num4)))
			{
				continue;
			}
			Vector3 direction = hitPos + Vector3.up - (position + Vector3.up);
			RaycastHit[] array = Physics.RaycastAll(position + Vector3.up, direction, Vector3.Distance(hitPos + Vector3.up, position + Vector3.up), 32785, QueryTriggerInteraction.Collide);
			if (array.Length == 0)
			{
				continue;
			}
			bool flag2 = false;
			RaycastHit[] array2 = array;
			foreach (RaycastHit raycastHit in array2)
			{
				if (raycastHit.transform.gameObject.layer == LayerManager.layerWater)
				{
					flag2 = true;
				}
			}
			if (!flag2 && !Physics.Raycast(hitPos + Vector3.up * 100f, Vector3.down, 99.5f, (1 << LayerManager.layerDefault) | (1 << LayerManager.layerWater), QueryTriggerInteraction.Collide))
			{
				vector = hitPos;
				break;
			}
		}
		if (Debuger.EnableLog)
		{
			Debuger.LogFormat("GetPlayerCantSeeHighOrLowPos:{0}", vector);
		}
		return vector;
	}

	private void DoCheckWaitingAcceptScriptFinished()
	{
		if (Prototype.acceptScript <= 0)
		{
			m_MapAreaEventState = MapAreaEventState.None;
		}
		else if (!AutomatScriptManager.Instance.IsExeScript(Prototype.acceptScript, m_ScriptEntity))
		{
			m_MapAreaEventState = MapAreaEventState.None;
		}
	}

	private void DoCheckWaitingFinishedScriptFinished()
	{
		if (Prototype.acceptScript <= 0)
		{
			m_MapAreaEventState = MapAreaEventState.None;
		}
		else if (!AutomatScriptManager.Instance.IsExeScript(Prototype.finishScript, m_ScriptEntity))
		{
			m_MapAreaEventState = MapAreaEventState.None;
		}
	}

	public string GetQuestShowDes()
	{
		string result = "";
		if (Prototype == null)
		{
			return result;
		}
		if (Prototype.eventType == 10 && m_EventCaiDianDianGroup != null)
		{
			int totalCount = m_EventCaiDianDianGroup.GetTotalCount();
			int finishedCount = m_EventCaiDianDianGroup.GetFinishedCount();
			result = string.Format(LocalString.targetcomplete, finishedCount, totalCount);
		}
		return result;
	}

	public float GetRemainTime()
	{
		if (Prototype.timeLimit > 0)
		{
			return Mathf.Max((float)(m_AcceptTime + (double)Prototype.timeLimit - PlayerQuest.mainQuestTimeSecond), 0f);
		}
		return -1f;
	}

	public bool GetZhiYingTargetPos(out Vector3 targetPos)
	{
		targetPos = Vector3.zero;
		if (Prototype != null && Prototype.eventType == 10 && m_EventCaiDianDianGroup != null && !m_EventCaiDianDianGroup.IsCaiLeAll())
		{
			targetPos = m_EventCaiDianDianGroup.GetFirstDianPos();
			return true;
		}
		return false;
	}

	public Dictionary<object, Vector3> GetMuBiaoPosDic()
	{
		Dictionary<object, Vector3> dictionary = new Dictionary<object, Vector3>();
		if (Prototype != null && Prototype.eventType == 10 && m_EventCaiDianDianGroup != null && !m_EventCaiDianDianGroup.IsCaiLeAll())
		{
			foreach (EventCaiDian_Dian item in m_EventCaiDianDianGroup.GetAllMeiCaiDian())
			{
				dictionary[item] = item.transform.position;
			}
		}
		return dictionary;
	}

	public void OnCaiDianCaiLe(string posStr)
	{
		if (!m_CaiLeDeDian.Contains(posStr))
		{
			m_CaiLeDeDian.Add(posStr);
		}
		Singleton<MapAreaEventManager>.Instance?.NotifyUI();
	}

	public void Save(JsonWriterWrap data)
	{
		data.WriteProperty("m_ProtoId", m_ProtoId);
		data.WriteProperty("m_AcceptTime", m_AcceptTime);
		data.WriteProperty("m_MapAreaEventState", (int)m_MapAreaEventState);
		data.WriteProperty("m_RandomSwapPointId", m_RandomSwapPointId);
		data.WriteProperty("m_RandomSwapPointNpcLoadFinished", m_RandomSwapPointNpcLoadFinished);
		data.WriteProperty("m_RandomSwapPointNpcSetNpcBack", m_RandomSwapPointNpcSetNpcBack);
		data.WriteProperty("m_RandomSwapPointNpcFindWayFinished", m_RandomSwapPointNpcFindWayFinished);
		data.WritePropertyJson("m_RandomSwapPointNpcGuids", m_RandomSwapPointNpcGuids);
		data.WritePropertyJson("m_RandomSwapPointNpcGuidsDic", m_RandomSwapPointNpcGuidsDic);
		data.WriteProperty("m_RandonEventPointId", m_RandonEventPointId);
		data.WritePropertyJson("m_EventRandomItems", m_EventRandomItems);
		data.WritePropertyJson("m_CaiLeDeDian", m_CaiLeDeDian);
		if (m_ScriptEntity == null)
		{
			return;
		}
		foreach (int item in m_ScriptEntity.m_NeedSaveScript.Keys.ToList())
		{
			int id = item;
			AutomatScript script = AutomatScriptManager.Instance.GetScript((uint)id, m_ScriptEntity);
			if (script == null)
			{
				m_ScriptEntity.m_NeedSaveScript[item] = "";
			}
			else
			{
				m_ScriptEntity.m_NeedSaveScript[item] = script.GetCurrentStateName();
			}
		}
		data.WritePropertyJson("m_NeedSaveScript", m_ScriptEntity.m_NeedSaveScript);
	}

	public void Load(JsonData data)
	{
		try
		{
			IsLoadComplete = false;
			m_ScriptEntity = new UnitEntity();
			if (data.ContainsKey("m_NeedSaveScript"))
			{
				m_ScriptEntity.m_NeedSaveScript = JsonMapper.ToObject<Dictionary<int, string>>(data["m_NeedSaveScript"].ToString());
			}
			if (data.ContainsKey("m_ProtoId"))
			{
				m_ProtoId = (int)data["m_ProtoId"];
				if (!EntrustEventPrototype.mTemplateList.TryGetValue(m_ProtoId, out Prototype) && Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("没有找到ID为{0}的FieldEventPrototype", m_ProtoId);
				}
			}
			if (data.ContainsKey("m_AcceptTime") && !double.TryParse(data["m_AcceptTime"].ToString(), out m_AcceptTime) && Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("float.TryParse(data[\"m_AcceptTime\"].ToString(), out this.m_AcceptTime)");
			}
			if (data.ContainsKey("m_MapAreaEventState"))
			{
				m_MapAreaEventState = (MapAreaEventState)(int)data["m_MapAreaEventState"];
			}
			if (data.ContainsKey("m_RandomSwapPointId"))
			{
				m_RandomSwapPointId = (int)data["m_RandomSwapPointId"];
			}
			if (data.ContainsKey("m_RandomSwapPointNpcLoadFinished"))
			{
				m_RandomSwapPointNpcLoadFinished = (bool)data["m_RandomSwapPointNpcLoadFinished"];
			}
			if (data.ContainsKey("m_RandomSwapPointNpcSetNpcBack"))
			{
				m_RandomSwapPointNpcSetNpcBack = (bool)data["m_RandomSwapPointNpcSetNpcBack"];
			}
			if (data.ContainsKey("m_RandomSwapPointNpcFindWayFinished"))
			{
				m_RandomSwapPointNpcFindWayFinished = (bool)data["m_RandomSwapPointNpcFindWayFinished"];
			}
			if (data.ContainsKey("m_RandomSwapPointNpcGuids"))
			{
				m_RandomSwapPointNpcGuids = JsonMapper.ToObject<List<int>>(data["m_RandomSwapPointNpcGuids"].ToString());
			}
			if (data.ContainsKey("m_RandomSwapPointNpcGuidsDic"))
			{
				m_RandomSwapPointNpcGuidsDic = JsonMapper.ToObject<Dictionary<int, List<int>>>(data["m_RandomSwapPointNpcGuidsDic"].ToString());
			}
			if (data.ContainsKey("m_RandonEventPointId"))
			{
				m_RandonEventPointId = (int)data["m_RandonEventPointId"];
			}
			if (data.ContainsKey("m_EventRandomItems"))
			{
				m_EventRandomItems = JsonMapper.ToObject<Dictionary<string, long>>(data["m_EventRandomItems"].ToString());
			}
			if (data.ContainsKey("m_CaiLeDeDian"))
			{
				m_CaiLeDeDian = JsonMapper.ToObject<List<string>>(data["m_CaiLeDeDian"].ToString());
			}
		}
		catch (Exception message)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("MapAreaEvent load error");
			}
			if (Debuger.EnableLog)
			{
				Debuger.LogError(message);
			}
		}
	}

	public void LoadComplete()
	{
		if (IsLoadComplete)
		{
			return;
		}
		IsLoadComplete = true;
		if (m_ScriptEntity != null)
		{
			foreach (KeyValuePair<int, string> item in m_ScriptEntity.m_NeedSaveScript.Where((KeyValuePair<int, string> e) => !string.IsNullOrEmpty(e.Value)))
			{
				AutomatScriptManager.Instance.ExeScript((uint)item.Key, m_ScriptEntity, AutomatScript.ScriptType.ST_NONE)?.JumpState(item.Value);
			}
		}
		if (Prototype != null && Prototype.eventType == 10)
		{
			GameObject go = UnityEngine.Object.Instantiate(Resources.Load<GameObject>(Prototype.eventAcceptAction.paramStr), AppGame.Instance.transform);
			m_EventCaiDianDianGroup = go.GetOrAddComponent<EventCaiDian_DianGroup>();
			m_EventCaiDianDianGroup.m_MapAreaEvent = this;
			m_EventCaiDianDianGroup.Init(m_CaiLeDeDian);
			m_EventCaiDianDianGroup.SetTarget(PlayerController.Instance.transform);
			MainView.instance?.RefreshQuest();
		}
	}
}
