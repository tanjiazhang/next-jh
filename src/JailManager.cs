using System;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using LitJson;
using SweetPotato;
using UnityEngine;

public class JailManager : Singleton<JailManager>
{
	public Dictionary<long, JailState> m_JailDict = new Dictionary<long, JailState>();

	public Dictionary<int, List<JailState>> m_ZhuaBuDict = new Dictionary<int, List<JailState>>();

	private Dictionary<int, List<long>> m_DaiRuYuDict = new Dictionary<int, List<long>>();

	private float m_ManagerUpdateInterval = 5f;

	private float m_ManagerLastUpdateTime;

	public void ManagerUpdate()
	{
		if (Time.time - m_ManagerLastUpdateTime < m_ManagerUpdateInterval)
		{
			return;
		}
		m_ManagerLastUpdateTime = Time.time;
		List<long> list = new List<long>();
		foreach (KeyValuePair<long, JailState> item in m_JailDict)
		{
			JailState value = item.Value;
			if (value.GetNpcEntity() == null)
			{
				list.Add(item.Key);
			}
			else
			{
				value.SetMovePos();
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			LeaveJail(list[i], 0L);
		}
	}

	public bool EnterJailByGroup(long npcId, int groupId)
	{
		JailInfo infoByGroup = JailInfo.GetInfoByGroup(groupId);
		if (infoByGroup == null)
		{
			if (groupId == 1 || groupId == 2)
			{
				ClearJingYuZhu(npcId);
				m_DaiRuYuDict.TryGetValue(groupId, out var value);
				if (value == null)
				{
					m_DaiRuYuDict[groupId] = new List<long>();
					value = m_DaiRuYuDict[groupId];
				}
				if (!value.Contains(npcId))
				{
					value.Add(npcId);
					(WorldManager.Instance.GetEntity(npcId) as NpcEntity).isActive = false;
				}
				return true;
			}
			return false;
		}
		ClearJingYuZhu(npcId);
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(infoByGroup.npcid) as NpcEntity;
		NpcController npc = WorldManager.Instance.GetNpc(npcId);
		if (npc != null)
		{
			npc.m_entity.mbSaveMapPos = true;
			npc.m_MoveComponent.StopFindWay();
			npc.SetPosition(npcEntity.savePos, findFhy: false);
			if (npcEntity.m_UnitController != null)
			{
				npc.SetDirectionY(npcEntity.m_UnitController.transform.eulerAngles.y);
			}
		}
		JailState jailState = new JailState();
		jailState.jailId = infoByGroup.npcid;
		jailState.npcId = npcId;
		if (!m_JailDict.ContainsKey(infoByGroup.npcid))
		{
			m_JailDict.Add(infoByGroup.npcid, jailState);
			npcEntity.AddJailNpc(npcId);
			if (groupId == 1 || groupId == 2)
			{
				m_ZhuaBuDict.TryGetValue(groupId, out var value2);
				if (value2 == null)
				{
					value2 = new List<JailState>();
					m_ZhuaBuDict[groupId] = value2;
				}
				if (!value2.Contains(jailState))
				{
					value2.Add(jailState);
				}
			}
		}
		return true;
	}

	public void LeaveJaillAndBack(long jailId)
	{
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(jailId) as NpcEntity;
		m_JailDict.TryGetValue(jailId, out var value);
		if (value != null)
		{
			npcEntity.LeaveJailNpc();
			m_JailDict.Remove(jailId);
		}
		NpcController npc = WorldManager.Instance.GetNpc(value.npcId);
		npc.m_entity.mbSaveMapPos = true;
		npc.SetPosition(npc.m_Entity.m_JailPos);
	}

	public void LeaveJail(long jailId, long npcId = 0L)
	{
		if (jailId == 0L)
		{
			if (!IsDaiRuYuNpc(npcId))
			{
				return;
			}
			{
				foreach (KeyValuePair<int, List<long>> item in m_DaiRuYuDict)
				{
					if (item.Value.Contains(npcId))
					{
						item.Value.Remove(npcId);
					}
				}
				return;
			}
		}
		if (!(WorldManager.Instance.GetEntity(jailId) is NpcEntity npcEntity))
		{
			m_JailDict.Remove(jailId);
			return;
		}
		if (m_JailDict.TryGetValue(jailId, out var value))
		{
			npcEntity.LeaveJailNpc();
			m_JailDict.Remove(jailId);
		}
		if (value == null || m_ZhuaBuDict == null || m_ZhuaBuDict.Count <= 0)
		{
			return;
		}
		foreach (List<JailState> value2 in m_ZhuaBuDict.Values)
		{
			if (value2 == null || value2.Count <= 0)
			{
				continue;
			}
			foreach (JailState item2 in value2)
			{
				if (item2 == value)
				{
					npcEntity.LeaveJailNpc();
					value2.Remove(item2);
					return;
				}
			}
		}
	}

	public void KaoWenNpcLeaveJail(int groupId, long npcId)
	{
		if (groupId != 1 && groupId != 2)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("非拷问监狱不能使用这个方法");
			}
			return;
		}
		m_ZhuaBuDict.TryGetValue(groupId, out var value);
		if (value == null || value.Count == 0)
		{
			return;
		}
		foreach (JailState item in value)
		{
			if (item.npcId == npcId)
			{
				LeaveJail(item.jailId, 0L);
				break;
			}
		}
	}

	public void JoinJailState(long jailId, long npcId)
	{
		JailState jailState = new JailState();
		jailState.jailId = jailId;
		jailState.npcId = npcId;
		JoinJailState(jailState);
	}

	public void JoinJailState(JailState jail)
	{
		if (m_JailDict.ContainsKey(jail.jailId))
		{
			return;
		}
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(jail.jailId) as NpcEntity;
		NpcEntity npcEntity2 = WorldManager.Instance.GetEntity(jail.npcId) as NpcEntity;
		if (npcEntity == null || npcEntity2 == null)
		{
			return;
		}
		npcEntity.AddJailNpc(jail.npcId);
		npcEntity2.savePos = npcEntity.savePos;
		JailInfo infoById = JailInfo.GetInfoById(jail.jailId);
		if (infoById.group == 1 || infoById.group == 2)
		{
			if (!m_ZhuaBuDict.ContainsKey(infoById.group))
			{
				m_ZhuaBuDict[infoById.group] = new List<JailState>();
			}
			m_ZhuaBuDict[infoById.group].Add(jail);
		}
		ClearJingYuZhu(jail.npcId);
		m_JailDict.Add(jail.jailId, jail);
	}

	public bool IsJailNpc(long _guid)
	{
		foreach (KeyValuePair<long, JailState> item in m_JailDict)
		{
			if (item.Value.GetNpcEntity() != null && item.Value.npcId == _guid)
			{
				return true;
			}
		}
		if (IsDaiRuYuNpc(_guid))
		{
			return true;
		}
		return false;
	}

	public bool IsJailedNpc(long guid, out long jailId)
	{
		jailId = 0L;
		foreach (KeyValuePair<long, JailState> item in m_JailDict)
		{
			if (item.Value.GetNpcEntity() != null && item.Value.npcId == guid)
			{
				jailId = item.Key;
				return true;
			}
		}
		if (IsDaiRuYuNpc(guid))
		{
			return true;
		}
		return false;
	}

	public bool HaveNpc(long _guid)
	{
		return m_JailDict.ContainsKey(_guid);
	}

	public void Clear()
	{
		m_JailDict.Clear();
		m_DaiRuYuDict.Clear();
		m_ZhuaBuDict.Clear();
	}

	public NpcEntity GetZhuaBuNpcEntity(int groupId)
	{
		if (groupId != 1 && groupId != 2)
		{
			return null;
		}
		NpcEntity result = null;
		m_ZhuaBuDict.TryGetValue(groupId, out var value);
		if (value == null)
		{
			return null;
		}
		for (int i = 0; i < value.Count; i++)
		{
			result = value[i].GetNpcEntity();
			if (result != null && !Singleton<XuanShangManager>.Instance.CheckNpcIsCreatedKaoWenQuestTarget(result, groupId))
			{
				return result;
			}
			result = null;
		}
		return result;
	}

	public bool IsDaiRuYuNpc(long npcId)
	{
		if (m_DaiRuYuDict == null || m_DaiRuYuDict.Count == 0)
		{
			return false;
		}
		foreach (KeyValuePair<int, List<long>> item in m_DaiRuYuDict)
		{
			if (item.Value.Contains(npcId))
			{
				return true;
			}
		}
		return false;
	}

	public bool CanJailInteract(long npcId)
	{
		JailInfo infoById = JailInfo.GetInfoById(npcId);
		if (!HaveNpc(npcId))
		{
			return true;
		}
		if (infoById.group != 1 && infoById.group != 2)
		{
			return true;
		}
		m_JailDict.TryGetValue(npcId, out var value);
		if (Singleton<XuanShangManager>.Instance.CheckNpcIsGuanMenQuestTarget(value.GetNpcEntity()))
		{
			return true;
		}
		return false;
	}

	public int GetJailGroupIdByNpcId(long npcId)
	{
		int result = 0;
		switch (npcId)
		{
		case 75154L:
			result = 1;
			break;
		case 75155L:
			result = 2;
			break;
		}
		return result;
	}

	public bool IsGuanMenQuestNpc(long npcId)
	{
		if (npcId != 75154)
		{
			return npcId == 75155;
		}
		return true;
	}

	private void ClearJingYuZhu(long npcId)
	{
		if (WorldManager.Instance.GetEntity(npcId) is NpcEntity { m_itemStorage: not null } npcEntity && npcEntity.m_itemStorage.GetItemCount(BuYeJingManager.m_JingYuZhuId) > 0)
		{
			Item firstItem = npcEntity.m_itemStorage.GetFirstItem(BuYeJingManager.m_JingYuZhuId);
			npcEntity.m_itemStorage.RemoveItem(firstItem, firstItem.GetOverlap());
		}
	}

	public void InitJailRemainCount(int groupId)
	{
		JailInfo infoByGroup = JailInfo.GetInfoByGroup(groupId);
		if (infoByGroup == null)
		{
			return;
		}
		m_DaiRuYuDict.TryGetValue(groupId, out var value);
		if (value == null || value.Count == 0)
		{
			return;
		}
		NpcEntity npcEntity = null;
		NpcEntity npcEntity2 = null;
		List<long> list = new List<long>();
		for (int i = 0; i < value.Count; i++)
		{
			npcEntity = WorldManager.Instance.GetEntity(value[i]) as NpcEntity;
			npcEntity2 = WorldManager.Instance.GetEntity(infoByGroup.npcid) as NpcEntity;
			if (npcEntity == null || npcEntity2 == null)
			{
				list.Add(value[i]);
				continue;
			}
			npcEntity.isActive = true;
			npcEntity.savePos = npcEntity2.savePos;
			EnterJailByGroup(value[i], groupId);
			list.Add(value[i]);
			infoByGroup = JailInfo.GetInfoByGroup(groupId);
			if (infoByGroup == null)
			{
				break;
			}
		}
		if (list.Count > 0)
		{
			for (int j = 0; j < list.Count; j++)
			{
				value.Remove(list[j]);
			}
		}
	}

	public void Load(JsonData data)
	{
		Clear();
		if (data.ContainsKey("m_JailDictKeys"))
		{
			foreach (int item in JsonMapper.ToObject<List<int>>(data["m_JailDictKeys"].ToString()))
			{
				string text = $"JailKeys_{item}";
				try
				{
					if (data.ContainsKey(text))
					{
						JailState jailState = new JailState();
						jailState.Load(data[text]);
						JoinJailState(jailState);
					}
				}
				catch (Exception exception)
				{
					Debug.LogException(exception);
				}
			}
		}
		if (data.ContainsKey("m_DaiRuYuDict"))
		{
			m_DaiRuYuDict = JsonMapper.ToObject<Dictionary<int, List<long>>>(data["m_DaiRuYuDict"].ToString());
		}
	}

	public void Save(JsonWriterWrap data)
	{
		data.WritePropertyJson("m_JailDictKeys", m_JailDict.Keys.ToList());
		foreach (KeyValuePair<long, JailState> item in m_JailDict)
		{
			long key = item.Key;
			string name = $"JailKeys_{key}";
			JsonWriterWrap jsonWriterWrap = data.NewJsonData(name);
			jsonWriterWrap.WriteObjectStart();
			item.Value.Save(jsonWriterWrap);
			jsonWriterWrap.WriteEndObject();
		}
		data.WritePropertyJson("m_DaiRuYuDict", m_DaiRuYuDict);
	}
}
