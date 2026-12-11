using System.Collections.Generic;
using Excalibur;
using LitJson;
using SweetPotato;
using UnityEngine;

public class VirtualEventManager : Singleton<VirtualEventManager>
{
	[GameSaveKey("1")]
	private List<VirtualEvent> m_VirtualEvents = new List<VirtualEvent>();

	private List<VirtualEvent> m_NeedRemove = new List<VirtualEvent>();

	private Dictionary<long, List<VirtualEvent>> m_NpcVirtualEvents = new Dictionary<long, List<VirtualEvent>>();

	private float m_UpdateInterval = 0.25f;

	private float m_LastUpdateTime;

	private int m_UpdateCount;

	public void ManagerUpdate()
	{
		if (Time.time - m_LastUpdateTime < m_UpdateInterval)
		{
			return;
		}
		m_LastUpdateTime = Time.time;
		m_UpdateCount = 0;
		if (m_VirtualEvents.Count > 0)
		{
			foreach (VirtualEvent virtualEvent in m_VirtualEvents)
			{
				virtualEvent.ManagerUpdate();
				m_UpdateCount++;
				if (m_UpdateCount >= 5)
				{
					break;
				}
			}
		}
		if (m_NeedRemove.Count <= 0)
		{
			return;
		}
		foreach (VirtualEvent item in m_NeedRemove)
		{
			m_VirtualEvents.Remove(item);
			if (m_NpcVirtualEvents.ContainsKey(item.m_RandomNpcId))
			{
				m_NpcVirtualEvents[item.m_RandomNpcId].Remove(item);
				if (m_NpcVirtualEvents[item.m_RandomNpcId].Count <= 0)
				{
					m_NpcVirtualEvents.Remove(item.m_RandomNpcId);
				}
			}
			if (!(WorldManager.Instance.GetEntity(item.m_RandomNpcId) is NpcEntity npcEntity))
			{
				continue;
			}
			if (npcEntity.targetOfRandomVirtualEvent == item)
			{
				npcEntity.targetOfRandomVirtualEvent = null;
			}
			if (item == null)
			{
				continue;
			}
			EntrustEventPrototype infoById = EntrustEventPrototype.GetInfoById(item.m_ProtoId);
			if (infoById == null)
			{
				EntrustEventPrototype.RandomNpcEventType eventType = (EntrustEventPrototype.RandomNpcEventType)infoById.eventType;
				if ((eventType == EntrustEventPrototype.RandomNpcEventType.EET_RandomNpcGrowVirtualEventAddAttriNoLimit || eventType == EntrustEventPrototype.RandomNpcEventType.EET_RandomNpcGrowVirtualEventAddAttriNoLimit_JingJie) && npcEntity != null && npcEntity.m_EntrustManager != null)
				{
					npcEntity.m_EntrustManager.m_VirtualEvent = null;
				}
			}
		}
		m_NeedRemove.Clear();
	}

	public VirtualEvent AcceptVirtualEvent(long entrustEventId, long randomNpcId = 0L, float finishTime = 0f)
	{
		if (EntrustEventPrototype.mTemplateList.TryGetValue(entrustEventId, out var _))
		{
			VirtualEvent virtualEvent = new VirtualEvent();
			virtualEvent.Init(entrustEventId, randomNpcId, finishTime);
			virtualEvent.DoAccept();
			m_VirtualEvents.Add(virtualEvent);
			if (!m_NpcVirtualEvents.ContainsKey(virtualEvent.m_RandomNpcId))
			{
				m_NpcVirtualEvents[virtualEvent.m_RandomNpcId] = new List<VirtualEvent>();
			}
			m_NpcVirtualEvents[virtualEvent.m_RandomNpcId].Add(virtualEvent);
			return virtualEvent;
		}
		return null;
	}

	public void FinishVirtualEvent(VirtualEvent item, bool mbFinishByTime = true)
	{
		item.DoFinish(mbFinishByTime);
		m_NeedRemove.Add(item);
	}

	public void ForceAddRefreshTime(float addTime)
	{
		for (int i = 0; i < m_VirtualEvents.Count; i++)
		{
			VirtualEvent virtualEvent = m_VirtualEvents[i];
			if (virtualEvent != null)
			{
				virtualEvent.m_AcceptTime += addTime;
			}
		}
	}

	public List<VirtualEvent> GetNpcVirtualEvents(long npcId)
	{
		if (m_NpcVirtualEvents.TryGetValue(npcId, out var value))
		{
			return value;
		}
		return new List<VirtualEvent>();
	}

	public void Save(JsonWriterWrap baseData)
	{
		JsonWriterWrap jsonWriterWrap = baseData.NewJsonData("VritualEventManager");
		jsonWriterWrap.WriteObjectStart();
		if (m_VirtualEvents.Count > 0)
		{
			jsonWriterWrap.WriteProperty(Tools.GetGameSaveKey(this, "m_VirtualEvents") + "_C", m_VirtualEvents.Count);
			for (int i = 0; i < m_VirtualEvents.Count; i++)
			{
				JsonWriterWrap jsonWriterWrap2 = jsonWriterWrap.NewJsonData(Tools.GetGameSaveKey(this, "m_VirtualEvents") + i);
				jsonWriterWrap2.WriteObjectStart();
				m_VirtualEvents[i].Save(jsonWriterWrap2);
				jsonWriterWrap2.WriteEndObject();
			}
		}
		jsonWriterWrap.WriteEndObject();
	}

	public void Load(JsonData baseData)
	{
		m_VirtualEvents.Clear();
		if (!baseData.ContainsKey("VritualEventManager"))
		{
			return;
		}
		JsonData jsonData = baseData["VritualEventManager"];
		if (!jsonData.ContainsKey(Tools.GetGameSaveKey(this, "m_VirtualEvents") + "_C"))
		{
			return;
		}
		int num = (int)jsonData[Tools.GetGameSaveKey(this, "m_VirtualEvents") + "_C"];
		for (int i = 0; i < num; i++)
		{
			VirtualEvent virtualEvent = new VirtualEvent();
			virtualEvent.Load(jsonData[Tools.GetGameSaveKey(this, "m_VirtualEvents") + i]);
			if (virtualEvent.m_RandomNpcId > 0)
			{
				if (!m_NpcVirtualEvents.ContainsKey(virtualEvent.m_RandomNpcId))
				{
					m_NpcVirtualEvents[virtualEvent.m_RandomNpcId] = new List<VirtualEvent>();
				}
				m_NpcVirtualEvents[virtualEvent.m_RandomNpcId].Add(virtualEvent);
			}
		}
	}

	public void Clear()
	{
		ReGenerateInstance();
	}
}
