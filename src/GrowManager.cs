using System.Collections.Generic;
using LitJson;
using SweetPotato;
using Unity.Profiling;
using UnityEngine;

public class GrowManager : MonoBehaviour
{
	public static GrowManager Instance;

	private Dictionary<long, GrowInfo> m_GrowInfoDir = new Dictionary<long, GrowInfo>();

	public List<long> removeList = new List<long>();

	private static readonly ProfilerMarker sOnEntrustFinish = new ProfilerMarker("OnEntrustFinish");

	private void Awake()
	{
		if (Instance == null)
		{
			Instance = this;
		}
	}

	public void ManagerUpdate()
	{
		foreach (KeyValuePair<long, GrowInfo> item in m_GrowInfoDir)
		{
			if (item.Value != null)
			{
				item.Value.Update();
			}
		}
		for (int i = 0; i < removeList.Count; i++)
		{
			long key = removeList[i];
			if (m_GrowInfoDir.ContainsKey(key))
			{
				m_GrowInfoDir[key].OnGrowEnd();
			}
		}
		removeList.Clear();
	}

	public void Remove(long guid)
	{
		if (m_GrowInfoDir.ContainsKey(guid))
		{
			m_GrowInfoDir.Remove(guid);
		}
	}

	public void ClearData()
	{
		m_GrowInfoDir.Clear();
	}

	public void AddGrowInfo(NpcEntity npcEntity)
	{
		if (npcEntity != null && !m_GrowInfoDir.ContainsKey(npcEntity.guid) && npcEntity != null && npcEntity.IsRandomNpc())
		{
			GrowInfo growInfo = new GrowInfo();
			growInfo.m_UnitEntity = npcEntity;
			growInfo.Init();
			growInfo.Refresh();
			m_GrowInfoDir.Add(npcEntity.guid, growInfo);
		}
	}

	public void Save(JsonWriterWrap data)
	{
		JsonWriterWrap jsonWriterWrap = data.NewJsonData("growInfos");
		jsonWriterWrap.WriteObjectStart();
		foreach (KeyValuePair<long, GrowInfo> item in m_GrowInfoDir)
		{
			string text = item.Value.m_UnitEntity.guid.ToString();
			JsonWriterWrap jsonWriterWrap2 = jsonWriterWrap.NewJsonData(text);
			jsonWriterWrap2.WriteObjectStart();
			item.Value.Save(jsonWriterWrap2);
			jsonWriterWrap2.WriteEndObject();
		}
		jsonWriterWrap.WriteEndObject();
	}

	public void Load(JsonData data)
	{
		m_GrowInfoDir.Clear();
		if (!data.ContainsKey("growInfos"))
		{
			return;
		}
		foreach (string key in data["growInfos"].Keys)
		{
			int num = int.Parse(key);
			if (WorldManager.Instance.GetEntity(num) is NpcEntity unitEntity)
			{
				GrowInfo growInfo = new GrowInfo();
				growInfo.m_UnitEntity = unitEntity;
				growInfo.Load(data["growInfos"][key]);
				m_GrowInfoDir.Add(num, growInfo);
			}
		}
	}

	public void OnEntrustFinish(VirtualEvent virtualEvent, bool mbFinishByTime = true)
	{
		using (sOnEntrustFinish.Auto())
		{
			if (m_GrowInfoDir.ContainsKey(virtualEvent.m_RandomNpcId))
			{
				m_GrowInfoDir[virtualEvent.m_RandomNpcId].OnEntrustFinish(virtualEvent, mbFinishByTime);
			}
		}
	}

	public void GMForceAcceptLimitAttriEvent(long guid, AttriType attriType, int setAttrivalue)
	{
		if (m_GrowInfoDir.ContainsKey(guid))
		{
			m_GrowInfoDir[guid].GMForceAcceptLimitAttriEvent(attriType, setAttrivalue);
		}
	}

	public void GMForceAcceptJingJieAttriEvent(long guid, int setjingjielevel)
	{
		if (m_GrowInfoDir.ContainsKey(guid))
		{
			m_GrowInfoDir[guid].GMForceAcceptJingJieAttriEvent(setjingjielevel);
		}
	}

	public void ForceAddRefreshTime(float addTime)
	{
		foreach (KeyValuePair<long, GrowInfo> item in m_GrowInfoDir)
		{
			if (item.Value != null)
			{
				item.Value.refreshTime += addTime;
			}
		}
	}
}
