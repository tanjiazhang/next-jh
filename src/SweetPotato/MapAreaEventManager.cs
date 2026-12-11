using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using LitJson;
using UnityEngine;

namespace SweetPotato;

public class MapAreaEventManager : Singleton<MapAreaEventManager>
{
	public Dictionary<long, MapAreaEvent> m_MapAreaEvents = new Dictionary<long, MapAreaEvent>();

	public List<long> m_FinisedMapAreaEvents = new List<long>();

	public List<long> m_UsedEventPoints = new List<long>();

	public Dictionary<MapAreaEvent, Item> m_MapAreaEvent_Item_Temp = new Dictionary<MapAreaEvent, Item>();

	public Dictionary<long, Dictionary<int, List<int>>> m_NpcSpawnCorrelation = new Dictionary<long, Dictionary<int, List<int>>>();

	private float m_RefreshInterval = 900f;

	private float m_ManagerUpdateInterval = 0.2f;

	private float m_ManagerLastUpdateTime;

	private float m_LastDoOtherActionTime;

	private float m_LastMoveTime;

	private float m_LeiJiTime;

	private float m_StopMoveWaitTime = 300f;

	private bool m_Inited;

	private List<long> m_NeedRemove = new List<long>();

	private bool IsLoadComplete;

	public new void Init()
	{
		m_Inited = true;
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
	}

	private bool OnMPEventHandler(MPEventArgs args)
	{
		switch (args.Type)
		{
		case MPETypes.START_MOVE:
		case MPETypes.END_MOVE:
			m_LastMoveTime = Time.time;
			break;
		case MPETypes.BAG_ADD_ITEM:
		{
			if (args.Params.Count < 2 || !(args.Params[0] is Item) || !(args.Params[1] is NpcEntity))
			{
				break;
			}
			Item item = args.Params[0] as Item;
			if (!((args.Params[1] as NpcEntity) is PlayerEntity))
			{
				break;
			}
			foreach (List<EntrustEventPrototype> value in EntrustEventPrototype.mTemplateList_MapAreaEvent_MapGroupId.Values)
			{
				foreach (EntrustEventPrototype item2 in value.Where((EntrustEventPrototype e) => !string.IsNullOrEmpty(e.autoAcceptCondition)))
				{
					string[] array2 = item2.autoAcceptCondition.Split("&");
					if (array2.Length >= 2 && int.Parse(array2[0]) == 1 && (from e in array2[1].Split("|").ToList()
						select long.Parse(e)).ToList().Contains(item.m_pProtoId))
					{
						MapAreaEvent mapAreaEvent = AcceptEvent(item2.id);
						if (mapAreaEvent != null)
						{
							m_MapAreaEvent_Item_Temp[mapAreaEvent] = item;
						}
					}
				}
			}
			break;
		}
		case MPETypes.MapAreaEventRefresh:
			ForceRefreshOneEvent();
			break;
		case MPETypes.ENTITY_REMOVED:
			if (args.Params.Count > 0 && args.Params[0] is NpcEntity)
			{
				NpcEntity npcEntity = args.Params[0] as NpcEntity;
				if (m_NpcSpawnCorrelation.ContainsKey(npcEntity.guid))
				{
					m_NpcSpawnCorrelation.Remove(npcEntity.guid);
				}
			}
			break;
		case MPETypes.BUBBLE_TALK:
			foreach (List<EntrustEventPrototype> value2 in EntrustEventPrototype.mTemplateList_MapAreaEvent_MapGroupId.Values)
			{
				foreach (EntrustEventPrototype item3 in value2.Where((EntrustEventPrototype e) => !string.IsNullOrEmpty(e.autoAcceptCondition)))
				{
					string[] array = item3.autoAcceptCondition.Split("&");
					if (array.Length >= 2 && int.Parse(array[0]) == 2 && uint.Parse(array[1]) == args.UID)
					{
						AcceptEvent(item3.id);
					}
				}
			}
			break;
		}
		return true;
	}

	public void OnStartOrEndMove()
	{
		m_LastMoveTime = Time.time;
	}

	public void ManagerUpdate()
	{
		if (WorldManager.Instance.m_PlayerEntity == null || MySceneManager.Instance.IsLoading())
		{
			return;
		}
		if (!m_Inited)
		{
			Init();
		}
		if (Time.time - m_ManagerLastUpdateTime < m_ManagerUpdateInterval)
		{
			return;
		}
		LoadComplete();
		if (Tools.HasOtherViewOpen() || PlayerController.Instance.IsInSightCombat())
		{
			m_LastDoOtherActionTime = Time.time;
			return;
		}
		foreach (KeyValuePair<long, MapAreaEvent> mapAreaEvent in m_MapAreaEvents)
		{
			if (mapAreaEvent.Value.IsTimeOver())
			{
				mapAreaEvent.Value.DoFail();
				m_NeedRemove.Add(mapAreaEvent.Key);
			}
		}
		if (m_NeedRemove.Count > 0)
		{
			foreach (long item in m_NeedRemove)
			{
				m_MapAreaEvents.Remove(item);
			}
			NotifyUI();
			m_NeedRemove.Clear();
		}
		foreach (KeyValuePair<long, MapAreaEvent> mapAreaEvent2 in m_MapAreaEvents)
		{
			mapAreaEvent2.Value.Update();
		}
		List<long> list = new List<long>();
		foreach (KeyValuePair<long, MapAreaEvent> mapAreaEvent3 in m_MapAreaEvents)
		{
			if (mapAreaEvent3.Value.CanFinish())
			{
				list.Add(mapAreaEvent3.Key);
			}
		}
		foreach (long item2 in list)
		{
			FinishEvent(item2);
		}
		if (m_LastDoOtherActionTime == 0f || !(Time.time - m_LastDoOtherActionTime < 120f))
		{
			if (Time.time - m_LastMoveTime > m_StopMoveWaitTime)
			{
				m_LeiJiTime = 0f;
			}
			else
			{
				m_LeiJiTime += Time.time - m_ManagerLastUpdateTime;
			}
			m_ManagerLastUpdateTime = Time.time;
			if (PlayerController.Instance.IsInSightCombat())
			{
				m_LeiJiTime = 0f;
			}
			if (!(m_LeiJiTime < m_RefreshInterval))
			{
				m_LeiJiTime = 0f;
				RefreshOneEvent();
			}
		}
	}

	private void RefreshOneEvent()
	{
		List<EntrustEventPrototype> list = new List<EntrustEventPrototype>();
		foreach (KeyValuePair<int, List<EntrustEventPrototype>> item in EntrustEventPrototype.mTemplateList_MapAreaEvent_MapGroupId)
		{
			int key = item.Key;
			if (MapManager.Instance.CheckPlayerIsInAreaGroup(key))
			{
				list.AddRange(item.Value);
			}
			else if (key == 0)
			{
				list.AddRange(item.Value);
			}
		}
		if (list.Count <= 0)
		{
			return;
		}
		List<EntrustEventPrototype> list2 = new List<EntrustEventPrototype>();
		foreach (EntrustEventPrototype item2 in list)
		{
			if (!m_MapAreaEvents.ContainsKey(item2.id) && (item2.isLoop != 0 || !m_FinisedMapAreaEvents.Contains(item2.id)))
			{
				if (item2.refreshCondition == null)
				{
					list2.Add(item2);
				}
				else if (AnswerViewNew.IsMatchMultCondition(item2.refreshCondition, null))
				{
					list2.Add(item2);
				}
			}
		}
		if (list2.Count > 0)
		{
			EntrustEventPrototype entrustEventPrototype = list2[UnityEngine.Random.Range(0, list2.Count)];
			AcceptEvent(entrustEventPrototype.id);
		}
	}

	public void ForceRefreshOneEvent()
	{
		m_LeiJiTime = m_RefreshInterval;
		m_LastDoOtherActionTime = float.MinValue;
	}

	public MapAreaEvent AcceptEvent(long fieldEventPrototypeId)
	{
		_ = EntrustEventPrototype.mTemplateList[fieldEventPrototypeId];
		if (m_MapAreaEvents.ContainsKey(fieldEventPrototypeId))
		{
			return null;
		}
		MapAreaEvent mapAreaEvent = new MapAreaEvent();
		mapAreaEvent.Init(fieldEventPrototypeId);
		mapAreaEvent.DoAccept();
		m_MapAreaEvents[fieldEventPrototypeId] = mapAreaEvent;
		if (Debuger.EnableLog)
		{
			Debuger.Log("AcceptEvent:" + fieldEventPrototypeId);
		}
		NotifyUI();
		return mapAreaEvent;
	}

	private void FinishEvent(long fieldEventPrototypeId)
	{
		if (m_MapAreaEvents.ContainsKey(fieldEventPrototypeId) && m_MapAreaEvents[fieldEventPrototypeId].CanFinish())
		{
			m_MapAreaEvents[fieldEventPrototypeId].DoFinish();
			m_MapAreaEvents.Remove(fieldEventPrototypeId);
			if (!m_FinisedMapAreaEvents.Contains(fieldEventPrototypeId))
			{
				m_FinisedMapAreaEvents.Add(fieldEventPrototypeId);
			}
			NotifyUI();
		}
	}

	public void RejectEvent(UnitEntity componentEntity)
	{
		long num = (from e in m_MapAreaEvents
			where e.Value.m_ScriptEntity == componentEntity
			select e.Key).FirstOrDefault();
		if (m_MapAreaEvents.ContainsKey(num))
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogFormat("RejectEvent:{0}", num);
			}
			m_MapAreaEvents[num].DoReject();
			m_MapAreaEvents.Remove(num);
		}
		NotifyUI();
	}

	public void FieldEventSetNpcsCanBeKill(UnitEntity componentEntity, int groupId = -1)
	{
		long num = (from e in m_MapAreaEvents
			where e.Value.m_ScriptEntity == componentEntity
			select e.Key).FirstOrDefault();
		if (m_MapAreaEvents.ContainsKey(num))
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogFormat("FieldEventSetNpcsCanBeKill:{0}", num);
			}
			m_MapAreaEvents[num].FieldEventSetNpcsCanBeKill(groupId);
		}
	}

	public void FieldEventSetNpcsCanBeWin(UnitEntity componentEntity, int groupId = -1)
	{
		long num = (from e in m_MapAreaEvents
			where e.Value.m_ScriptEntity == componentEntity
			select e.Key).FirstOrDefault();
		if (m_MapAreaEvents.ContainsKey(num))
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogFormat("FieldEventSetNpcsCanBeKill:{0}", num);
			}
			m_MapAreaEvents[num].FieldEventSetNpcsCanBeWin(groupId);
		}
	}

	public bool CheckHaveAvailableEventPoint(int type, float r)
	{
		if (EntrustEventPointPrototype.mTemplateListByType.TryGetValue(type, out var value))
		{
			List<EntrustEventPointPrototype> list = value.Where((EntrustEventPointPrototype e) => !m_UsedEventPoints.Contains(e.id)).ToList();
			if (list.Count > 0)
			{
				foreach (EntrustEventPointPrototype item in list)
				{
					if (Vector3.Distance(PlayerController.Instance.Position, item.GetPos()) <= r)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public bool RemoveClosedUsedEventPoint(Vector3 pos, float r)
	{
		if (m_UsedEventPoints.Count <= 0)
		{
			return true;
		}
		EntrustEventPointPrototype entrustEventPointPrototype = null;
		foreach (long usedEventPoint in m_UsedEventPoints)
		{
			if (EntrustEventPointPrototype.mTemplateList.TryGetValue(usedEventPoint, out var value) && Vector3.Distance(pos, value.GetPos()) <= r)
			{
				entrustEventPointPrototype = ((entrustEventPointPrototype == null || !(Vector3.Distance(pos, value.GetPos()) < Vector3.Distance(pos, entrustEventPointPrototype.GetPos()))) ? value : value);
			}
		}
		if (entrustEventPointPrototype != null)
		{
			m_UsedEventPoints.Remove(entrustEventPointPrototype.id);
			return true;
		}
		return false;
	}

	public void RemoveUsedEventPoint(long eventPointId)
	{
		m_UsedEventPoints.Remove(eventPointId);
	}

	public void RemoveNpcCorrelateGroupNpcs(long npcId, int groupId)
	{
		if (!m_NpcSpawnCorrelation.ContainsKey(npcId))
		{
			return;
		}
		Dictionary<int, List<int>> dictionary = m_NpcSpawnCorrelation[npcId];
		if (!dictionary.ContainsKey(groupId))
		{
			return;
		}
		foreach (int item in dictionary[groupId])
		{
			WorldManager.Instance.RemoveEntity(item);
		}
	}

	public void SetCorrelateNpcCanBeAttackOrWin(long npcId, int groupId, bool canBeKill)
	{
		if (!m_NpcSpawnCorrelation.ContainsKey(npcId))
		{
			return;
		}
		Dictionary<int, List<int>> dictionary = m_NpcSpawnCorrelation[npcId];
		if (!dictionary.ContainsKey(groupId))
		{
			return;
		}
		foreach (int item in dictionary[groupId])
		{
			if (WorldManager.Instance.GetEntity(item) is NpcEntity npcEntity)
			{
				if (canBeKill)
				{
					npcEntity.SetCanBeKill();
				}
				else
				{
					npcEntity.SetCanBeWin();
				}
			}
		}
	}

	public bool CheckNpcCorrelateGroupNpcsIsDead(long npcId, int groupId)
	{
		if (!m_NpcSpawnCorrelation.ContainsKey(npcId))
		{
			return true;
		}
		Dictionary<int, List<int>> dictionary = m_NpcSpawnCorrelation[npcId];
		if (dictionary.ContainsKey(groupId))
		{
			foreach (int item in dictionary[groupId])
			{
				if (WorldManager.Instance.GetEntity(item) is NpcEntity npcEntity && !npcEntity.IsDead())
				{
					return false;
				}
			}
		}
		return true;
	}

	public void GetMapAreaEventNeedShowInQuest(ref List<MapAreaEvent> outList)
	{
		foreach (KeyValuePair<long, MapAreaEvent> mapAreaEvent in m_MapAreaEvents)
		{
			MapAreaEvent value = mapAreaEvent.Value;
			if (value != null && value.Prototype != null && value.Prototype.eventType == 10)
			{
				outList.Add(value);
			}
		}
	}

	public void SetZhiYing(MapAreaEvent mapAreaEvent)
	{
		foreach (KeyValuePair<long, MapAreaEvent> mapAreaEvent2 in m_MapAreaEvents)
		{
			mapAreaEvent2.Value.m_IsZhiYing = false;
			if (mapAreaEvent2.Value == mapAreaEvent)
			{
				mapAreaEvent2.Value.m_IsZhiYing = true;
			}
		}
	}

	public MapAreaEvent GetZhiYing()
	{
		foreach (KeyValuePair<long, MapAreaEvent> mapAreaEvent in m_MapAreaEvents)
		{
			if (mapAreaEvent.Value.m_IsZhiYing)
			{
				return mapAreaEvent.Value;
			}
		}
		return null;
	}

	public void NotifyUI()
	{
		WaitOneFrameToNotityUI();
	}

	private void WaitOneFrameToNotityUI()
	{
		AppGame.Instance.StartCoroutine(WaitOneFrameToNotityUIIE());
	}

	private IEnumerator WaitOneFrameToNotityUIIE()
	{
		yield return null;
		MainView.instance?.RefreshQuest();
	}

	public MapAreaEvent FindFirstEventByEntity(UnitEntity entity)
	{
		foreach (KeyValuePair<long, MapAreaEvent> mapAreaEvent in m_MapAreaEvents)
		{
			if (mapAreaEvent.Value.m_ScriptEntity == entity)
			{
				return mapAreaEvent.Value;
			}
		}
		return null;
	}

	public void Save(JsonWriterWrap data)
	{
		data.WritePropertyJson("m_MapAreaEventsKeys", m_MapAreaEvents.Keys.ToList());
		foreach (long key in m_MapAreaEvents.Keys)
		{
			JsonWriterWrap jsonWriterWrap = data.NewJsonData("m_MapAreaEventsKeys_" + key);
			jsonWriterWrap.WriteObjectStart();
			m_MapAreaEvents[key].Save(jsonWriterWrap);
			jsonWriterWrap.WriteEndObject();
		}
		data.WritePropertyJson("m_UsedEventPoints", m_UsedEventPoints);
		data.WritePropertyJson("m_NpcSpawnCorrelation", m_NpcSpawnCorrelation);
		data.WritePropertyJson("m_FinisedMapAreaEvents", m_FinisedMapAreaEvents);
	}

	public void Load(JsonData data)
	{
		try
		{
			IsLoadComplete = false;
			m_MapAreaEvents.Clear();
			if (data.ContainsKey("m_MapAreaEventsKeys"))
			{
				foreach (int item in JsonMapper.ToObject<List<int>>(data["m_MapAreaEventsKeys"].ToString()))
				{
					if (data.ContainsKey("m_MapAreaEventsKeys_" + item))
					{
						MapAreaEvent mapAreaEvent = new MapAreaEvent();
						mapAreaEvent.Load(data["m_MapAreaEventsKeys_" + item]);
						m_MapAreaEvents[item] = mapAreaEvent;
					}
				}
			}
			if (data.ContainsKey("m_UsedEventPoints"))
			{
				m_UsedEventPoints = JsonMapper.ToObject<List<long>>(data["m_UsedEventPoints"].ToString());
			}
			if (data.ContainsKey("m_NpcSpawnCorrelation"))
			{
				m_NpcSpawnCorrelation = JsonMapper.ToObject<Dictionary<long, Dictionary<int, List<int>>>>(data["m_NpcSpawnCorrelation"].ToString());
			}
			if (data.ContainsKey("m_FinisedMapAreaEvents"))
			{
				m_FinisedMapAreaEvents = JsonMapper.ToObject<List<long>>(data["m_FinisedMapAreaEvents"].ToString());
			}
		}
		catch (Exception ex)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("MapAreaEventManager load error");
			}
			if (Debuger.EnableLog)
			{
				Debuger.LogError(ex);
			}
			throw ex;
		}
	}

	public void LoadComplete()
	{
		if (IsLoadComplete)
		{
			return;
		}
		IsLoadComplete = true;
		foreach (MapAreaEvent value in m_MapAreaEvents.Values)
		{
			value.LoadComplete();
		}
	}

	public void Clear()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
		foreach (KeyValuePair<long, MapAreaEvent> mapAreaEvent in m_MapAreaEvents)
		{
			if (mapAreaEvent.Value != null)
			{
				mapAreaEvent.Value.Clear();
			}
		}
		ReGenerateInstance();
	}
}
