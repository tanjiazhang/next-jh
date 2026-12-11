using System.Collections;
using System.Collections.Generic;
using Excalibur;
using LitJson;
using SweetPotato;
using UnityEngine;

public class NpcConditionalDialogueManager : Singleton<NpcConditionalDialogueManager>
{
	private Dictionary<int, NpcConditionalDialogueStats> m_Stats = new Dictionary<int, NpcConditionalDialogueStats>();

	private int updateStep;

	private float updateInterval = 0.2f;

	private Dictionary<int, NpcConditionalDialogueData> m_MeetConditionDatas = new Dictionary<int, NpcConditionalDialogueData>();

	private Dictionary<int, NpcConditionalDialogueData> m_ExcludeLowPriorityDatas = new Dictionary<int, NpcConditionalDialogueData>();

	private Dictionary<int, NpcConditionalDialogueData> m_UnexpiredDatas = new Dictionary<int, NpcConditionalDialogueData>();

	public void Clear()
	{
		updateStep = 0;
	}

	public void ManagedUpdate()
	{
		if (MainView.instance == null || !(updateInterval > 0f))
		{
			return;
		}
		updateInterval -= Time.deltaTime;
		if (updateInterval < 0f)
		{
			updateInterval = 0.2f;
			switch (updateStep)
			{
			case 0:
				updateStep = -1;
				AppGame.Instance.StartCoroutine(GetMeetTheConditionDatas());
				break;
			case 1:
				updateStep = 2;
				ExcludeLowPriorityDatas();
				break;
			case 2:
				updateStep = 0;
				GetUnexpiredDatas();
				break;
			}
		}
	}

	private IEnumerator GetMeetTheConditionDatas()
	{
		int nCount = 0;
		foreach (KeyValuePair<int, NpcConditionalDialogueData> npcConditionalDialogueData in NpcConditionalDialogueData.npcConditionalDialogueDatas)
		{
			nCount++;
			if (!m_MeetConditionDatas.ContainsKey(npcConditionalDialogueData.Key))
			{
				if (npcConditionalDialogueData.Value.condition != null && AnswerViewNew.IsMatchMultCondition(npcConditionalDialogueData.Value.condition, null) && (npcConditionalDialogueData.Value.ignoreCondition == null || !AnswerViewNew.IsMatchMultCondition(npcConditionalDialogueData.Value.ignoreCondition, null)))
				{
					m_MeetConditionDatas.Add(npcConditionalDialogueData.Key, npcConditionalDialogueData.Value);
				}
				if (nCount % 5 == 0)
				{
					yield return null;
				}
			}
		}
		updateStep = 1;
	}

	private void ExcludeLowPriorityDatas()
	{
		m_ExcludeLowPriorityDatas.Clear();
		foreach (NpcConditionalDialogueData value2 in m_MeetConditionDatas.Values)
		{
			if (m_ExcludeLowPriorityDatas.TryGetValue(value2.groupId, out var value))
			{
				if (value2.priority > value.priority)
				{
					m_ExcludeLowPriorityDatas[value2.groupId] = value2;
				}
			}
			else
			{
				m_ExcludeLowPriorityDatas[value2.groupId] = value2;
			}
		}
	}

	private void GetUnexpiredDatas()
	{
		Dictionary<int, NpcConditionalDialogueData> unexpiredDatas = m_UnexpiredDatas;
		m_UnexpiredDatas = m_ExcludeLowPriorityDatas;
		m_ExcludeLowPriorityDatas = unexpiredDatas;
		foreach (KeyValuePair<int, NpcConditionalDialogueStats> stat in m_Stats)
		{
			if (stat.Value.IsExpired(AppGame.Instance.GetRealGamePassTime()) && m_UnexpiredDatas.ContainsKey(stat.Key))
			{
				m_UnexpiredDatas.Remove(stat.Key);
			}
		}
	}

	private List<NpcConditionalDialogueData> ExcludeExclusiveNpcIdDatas(List<NpcConditionalDialogueData> srcDatas, long dstNpcId)
	{
		for (int num = srcDatas.Count - 1; num >= 0; num--)
		{
			if (srcDatas[num].npcId > 0 && srcDatas[num].npcId != dstNpcId)
			{
				srcDatas.RemoveAt(num);
			}
		}
		return srcDatas;
	}

	public NpcConditionalDialogueData GetAvailableData(long npcGuid)
	{
		List<NpcConditionalDialogueData> list = new List<NpcConditionalDialogueData>(m_UnexpiredDatas.Values);
		if (list.Count == 0)
		{
			return null;
		}
		NpcController npc = WorldManager.Instance.GetNpc(npcGuid);
		if (npc == null || npc.m_NpcEntity == null || npc.m_NpcEntity.m_NpcPrototype == null)
		{
			return null;
		}
		list = ExcludeExclusiveNpcIdDatas(list, npc.m_NpcEntity.m_NpcPrototype.id);
		if (list.Count == 0)
		{
			return null;
		}
		list.Sort((NpcConditionalDialogueData a, NpcConditionalDialogueData b) => b.urgent.CompareTo(a.urgent));
		int urgent = list[0].urgent;
		if (urgent > 0)
		{
			int num = 1;
			for (int num2 = 1; num2 < list.Count; num2++)
			{
				if (list[num2].urgent < urgent)
				{
					num = num2;
					break;
				}
			}
			list.RemoveRange(num, list.Count - num);
		}
		list.Sort((NpcConditionalDialogueData a, NpcConditionalDialogueData b) => b.priority.CompareTo(a.priority));
		int priority = list[0].priority;
		if (priority > 0)
		{
			int num3 = 1;
			for (int num4 = 1; num4 < list.Count; num4++)
			{
				if (list[num4].priority < priority)
				{
					num3 = num4;
					break;
				}
			}
			list.RemoveRange(num3, list.Count - num3);
		}
		int index = Random.Range(0, list.Count);
		NpcConditionalDialogueData npcConditionalDialogueData = list[index];
		if (m_Stats.TryGetValue(npcConditionalDialogueData.id, out var _))
		{
			m_Stats[npcConditionalDialogueData.id].AddTimes();
		}
		else
		{
			NpcConditionalDialogueStats value2 = new NpcConditionalDialogueStats(npcConditionalDialogueData.id, npcConditionalDialogueData.showTimes, npcConditionalDialogueData.showDuration, AppGame.Instance.GetRealGamePassTime());
			m_Stats.Add(npcConditionalDialogueData.id, value2);
		}
		return npcConditionalDialogueData;
	}

	public void Save(JsonWriterWrap data)
	{
		data.WritePropertyJson("NpcConditionalDialogueStats", m_Stats);
	}

	public void Load(JsonData data)
	{
		m_Stats = JsonMapper.ToObject<Dictionary<int, NpcConditionalDialogueStats>>(data["NpcConditionalDialogueStats"].ToString());
	}
}
