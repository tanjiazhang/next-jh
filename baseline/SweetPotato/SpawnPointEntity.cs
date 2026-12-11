using System;
using System.Collections.Generic;
using Excalibur;
using LitJson;
using UnityEngine;

namespace SweetPotato;

public class SpawnPointEntity
{
	[MemoryInclude(false)]
	public SpawnPointPrototype m_SpawnPointPrototype;

	[MemoryInclude(false)]
	public List<SpawnPointChild> m_SpawnPointChildList = new List<SpawnPointChild>();

	public float refreshTime = -1f;

	public bool shichengCreated;

	public List<int> m_SpawnProtoIdList = new List<int>();

	public bool m_FromSingleRefresh;

	public long key;

	public bool isActive = true;

	public bool isRepeatRefresh;

	public int m_ForceSetNpcTemplateId;

	public bool m_NotCreateRelationShip;

	public bool m_NotAddMenPai;

	public bool IsRefreshManagerFrom { get; set; }

	public bool IsGridRefresh
	{
		get
		{
			if (IsRefreshManagerFrom)
			{
				return m_SpawnPointPrototype.refreshType <= 3;
			}
			return false;
		}
	}

	public bool IsAuctionNpcPoint
	{
		get
		{
			if (m_SpawnPointPrototype.id > 800115)
			{
				return m_SpawnPointPrototype.id < 800124;
			}
			return false;
		}
	}

	public void Init()
	{
		switch ((SpawnPointPrototype.REFRESH_TYPE)m_SpawnPointPrototype.refreshType)
		{
		case SpawnPointPrototype.REFRESH_TYPE.RRT_SHICHENG:
		{
			foreach (int[] item in m_SpawnPointPrototype.parseTemplete)
			{
				m_SpawnProtoIdList.Add(item[0]);
			}
			break;
		}
		case SpawnPointPrototype.REFRESH_TYPE.RRT_BY_NPC:
			refreshTime = AppGame.Instance.GetRealGamePassTime() + (float)m_SpawnPointPrototype.refreshInterval;
			break;
		}
	}

	public bool ManagedUpdate()
	{
		UpdateRefresh();
		bool result = UpdateChild();
		UpdateShiChengRefresh();
		return result;
	}

	public void UpdateRefresh()
	{
		switch ((SpawnPointPrototype.REFRESH_TYPE)m_SpawnPointPrototype.refreshType)
		{
		case SpawnPointPrototype.REFRESH_TYPE.RRT_INTERVAL:
			if (refreshTime >= 0f && AppGame.Instance.GetRealGamePassTime() > refreshTime)
			{
				Refresh();
			}
			break;
		case SpawnPointPrototype.REFRESH_TYPE.RRT_BY_NPC:
			if (m_SpawnPointChildList.Count == 0 && refreshTime >= 0f && AppGame.Instance.GetRealGamePassTime() > refreshTime)
			{
				Refresh();
			}
			break;
		}
	}

	public bool UpdateChild()
	{
		if (IsGridRefresh)
		{
			return false;
		}
		for (int i = 0; i < m_SpawnPointChildList.Count; i++)
		{
			if (m_SpawnPointChildList[i].guid == 0 && AppGame.Instance.GetRealGamePassTime() > m_SpawnPointChildList[i].refreshTime && !m_SpawnPointChildList[i].CreateUnitEntity())
			{
				m_SpawnPointChildList.RemoveAt(i);
			}
		}
		return true;
	}

	public bool ForceCreatAllChild()
	{
		for (int i = 0; i < m_SpawnPointChildList.Count; i++)
		{
			if (m_SpawnPointChildList[i].guid == 0)
			{
				m_SpawnPointChildList[i].CreateUnitEntity();
			}
		}
		return true;
	}

	public List<int> GetChildIdList()
	{
		List<int> list = new List<int>();
		foreach (SpawnPointChild spawnPointChild in m_SpawnPointChildList)
		{
			list.Add(spawnPointChild.guid);
		}
		return list;
	}

	public void Clear()
	{
		List<int> list = new List<int>();
		foreach (SpawnPointChild spawnPointChild in m_SpawnPointChildList)
		{
			list.Add(spawnPointChild.guid);
			Singleton<SpawnPonitGrid>.Instance.RemoveSpawnPointChild(spawnPointChild);
		}
		m_SpawnPointChildList.Clear();
		foreach (int item in list)
		{
			WorldManager.Instance.RemoveEntity(item);
		}
	}

	public void SplitGrid()
	{
		if ((m_SpawnPointPrototype.rateType == 1 || m_SpawnPointPrototype.rateType == 2) && m_SpawnPointChildList.Count > m_SpawnPointPrototype.refreshCount)
		{
			m_SpawnPointChildList.RemoveRange(m_SpawnPointPrototype.refreshCount, m_SpawnPointChildList.Count - m_SpawnPointPrototype.refreshCount);
		}
		if (!IsRefreshManagerFrom || !IsGridRefresh)
		{
			return;
		}
		foreach (SpawnPointChild spawnPointChild in m_SpawnPointChildList)
		{
			Singleton<SpawnPonitGrid>.Instance.AddSpawnPointChild(spawnPointChild);
		}
	}

	public void Refresh()
	{
		if (m_SpawnPointPrototype.condition2 != null && !AnswerViewNew.IsMatchMultCondition(m_SpawnPointPrototype.condition2, null))
		{
			refreshTime = AppGame.Instance.GetRealGamePassTime() + 1f;
			return;
		}
		NewCondEx newCondEx = m_SpawnPointPrototype.newCondEx;
		if (newCondEx != null && newCondEx.m_NewCondCheckType > 0)
		{
			bool flag = true;
			foreach (NewCondDef activeCondition in newCondEx.m_ActiveConditions)
			{
				bool flag2 = false;
				try
				{
					flag2 = ConditionPrototype.CheckOneNewCondDef(activeCondition);
				}
				catch (Exception message)
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogError("SpawnPointPrototype id=" + m_SpawnPointPrototype.id + " 配置错误");
					}
					if (Debuger.EnableLog)
					{
						Debuger.LogError(message);
					}
				}
				flag = flag2;
				if (newCondEx.m_NewConditionTag == 1)
				{
					if (flag)
					{
						break;
					}
				}
				else if (newCondEx.m_NewConditionTag == 0 && !flag)
				{
					break;
				}
			}
			if (!flag)
			{
				refreshTime = AppGame.Instance.GetRealGamePassTime() + 1f;
				return;
			}
		}
		if (m_SpawnPointPrototype.rateType == 1)
		{
			List<int[]> parseTemplete = m_SpawnPointPrototype.parseTemplete;
			parseTemplete = Tools.RandomSortList(parseTemplete);
			for (int i = 0; i < m_SpawnPointPrototype.refreshCount && i < parseTemplete.Count; i++)
			{
				if (parseTemplete[i].Length < 3)
				{
					continue;
				}
				int protoid = parseTemplete[i][0];
				int count = parseTemplete[i][1];
				int interval = parseTemplete[i][2];
				int num = 1;
				if (parseTemplete[i].Length == 4)
				{
					num = parseTemplete[i][3];
				}
				if (!HasProtoid(protoid))
				{
					for (int j = 0; j < num; j++)
					{
						Add2SpawnPointChildList(protoid, count, interval);
					}
					isRepeatRefresh = num > 1;
				}
			}
		}
		else if (m_SpawnPointPrototype.rateType == 2)
		{
			List<int[]> parseTemplete2 = m_SpawnPointPrototype.parseTemplete;
			for (int k = 0; k < m_SpawnPointPrototype.refreshCount && k < parseTemplete2.Count; k++)
			{
				if (parseTemplete2[k].Length < 4)
				{
					continue;
				}
				int protoid2 = parseTemplete2[k][0];
				int count2 = parseTemplete2[k][1];
				int interval2 = parseTemplete2[k][2];
				int num2 = parseTemplete2[k][3];
				int num3 = 1;
				if (parseTemplete2[k].Length == 5)
				{
					num3 = parseTemplete2[k][4];
				}
				if (!HasProtoid(protoid2) && UnityEngine.Random.Range(0, 10000) < num2)
				{
					int num4 = 0;
					while (k < num3)
					{
						Add2SpawnPointChildList(protoid2, count2, interval2);
						num4++;
					}
					isRepeatRefresh = num3 > 1;
				}
			}
		}
		refreshTime = AppGame.Instance.GetRealGamePassTime() + (float)m_SpawnPointPrototype.refreshInterval;
	}

	public void Add2SpawnPointChildList(int protoid, int count, int interval)
	{
		SpawnPointChild spawnPointChild = new SpawnPointChild();
		spawnPointChild.m_SpawnPointEntity_NOS = this;
		spawnPointChild.guid = 0;
		spawnPointChild.protoId = protoid;
		spawnPointChild.maxcount = count;
		spawnPointChild.interval = interval;
		spawnPointChild.count = 0;
		spawnPointChild.SetRefresh(0f);
		m_SpawnPointChildList.Add(spawnPointChild);
		if (IsRefreshManagerFrom && IsGridRefresh)
		{
			Singleton<SpawnPonitGrid>.Instance.AddSpawnPointChild(spawnPointChild);
		}
	}

	public bool HasProtoid(int protoid)
	{
		foreach (SpawnPointChild spawnPointChild in m_SpawnPointChildList)
		{
			if (spawnPointChild.protoId == protoid)
			{
				return true;
			}
		}
		return false;
	}

	public void RemoveSpawnPointChild(SpawnPointChild item)
	{
		m_SpawnPointChildList.Remove(item);
		Singleton<SpawnPonitGrid>.Instance.RemoveSpawnPointChild(item);
	}

	public void RemoveUnitEntity(long guid, long protoId)
	{
		SpawnPointPrototype.REFRESH_TYPE refreshType = (SpawnPointPrototype.REFRESH_TYPE)m_SpawnPointPrototype.refreshType;
		switch (refreshType)
		{
		case SpawnPointPrototype.REFRESH_TYPE.RRT_RANDOM_UNREFRESH:
		case SpawnPointPrototype.REFRESH_TYPE.RRT_RANDOM_ORDER:
		case SpawnPointPrototype.REFRESH_TYPE.RRT_RANDOM_FIXED:
			RandomNpcManager.Instance.CheckSpawnPointEntity(m_FromSingleRefresh ? key : m_SpawnPointPrototype.id, guid);
			return;
		case SpawnPointPrototype.REFRESH_TYPE.RRT_RANDOM_INTERVAL:
			foreach (SpawnPointChild spawnPointChild in m_SpawnPointChildList)
			{
				if (spawnPointChild.guid == guid)
				{
					RemoveSpawnPointChild(spawnPointChild);
				}
			}
			if (m_SpawnPointChildList.Count == 0)
			{
				RandomNpcManager.Instance.RemoveSpawnPointEntity(m_FromSingleRefresh ? key : m_SpawnPointPrototype.id);
			}
			return;
		case SpawnPointPrototype.REFRESH_TYPE.RRT_SHICHENG:
			return;
		}
		foreach (SpawnPointChild spawnPointChild2 in m_SpawnPointChildList)
		{
			if (spawnPointChild2.guid != guid)
			{
				continue;
			}
			spawnPointChild2.count++;
			if (spawnPointChild2.maxcount != 0 && spawnPointChild2.count >= spawnPointChild2.maxcount)
			{
				RemoveSpawnPointChild(spawnPointChild2);
				if (refreshType == SpawnPointPrototype.REFRESH_TYPE.RRT_BY_NPC)
				{
					refreshTime = AppGame.Instance.GetRealGamePassTime() + (float)m_SpawnPointPrototype.refreshInterval;
				}
				break;
			}
			spawnPointChild2.SetRefresh(AppGame.Instance.GetRealGamePassTime() + (float)spawnPointChild2.interval);
		}
	}

	public void UpdateShiChengRefresh()
	{
		if (m_SpawnPointPrototype.refreshType != 3)
		{
			return;
		}
		int num = m_SpawnPointPrototype.param1;
		if (num < m_SpawnPointPrototype.refreshInterval)
		{
			num += 24;
		}
		int gameTimeHour = Tools.GetGameTimeHour(PlayerQuest.mainQuestTimeSecond);
		if (!shichengCreated)
		{
			if (gameTimeHour < m_SpawnPointPrototype.refreshInterval || gameTimeHour >= num)
			{
				return;
			}
			shichengCreated = true;
			{
				foreach (int spawnProtoId in m_SpawnProtoIdList)
				{
					Add2SpawnPointChildList(spawnProtoId, 1, 0);
				}
				return;
			}
		}
		if (gameTimeHour < m_SpawnPointPrototype.refreshInterval || gameTimeHour >= num)
		{
			shichengCreated = false;
			Clear();
		}
	}

	public void Load(JsonData data)
	{
		bool flag = IsRefreshManagerFrom && m_SpawnPointPrototype.refreshType == 2;
		if (data.ContainsKey("m_FromSingleRefresh"))
		{
			m_FromSingleRefresh = (bool)data["m_FromSingleRefresh"];
		}
		if (m_SpawnPointPrototype.refreshType == 3)
		{
			if (data.ContainsKey("protoids"))
			{
				m_SpawnProtoIdList = JsonMapper.ToObject<List<int>>(data["protoids"].ToString());
			}
		}
		else if (data.ContainsKey("content") && !flag)
		{
			m_SpawnPointChildList = JsonMapper.ToObject<List<SpawnPointChild>>(data["content"].ToString());
			for (int num = m_SpawnPointChildList.Count - 1; num >= 0; num--)
			{
				m_SpawnPointChildList[num].m_SpawnPointEntity_NOS = this;
				UnitEntity unitEntity = WorldManager.Instance.FindEntityInDir(m_SpawnPointChildList[num].guid);
				if (unitEntity != null)
				{
					unitEntity.spawnPointChild = m_SpawnPointChildList[num];
				}
				else if (m_SpawnPointChildList[num].guid != 0)
				{
					m_SpawnPointChildList[num].guid = 0;
					if (m_FromSingleRefresh)
					{
						m_SpawnPointChildList.RemoveAt(num);
					}
				}
			}
		}
		if (data.ContainsKey("spawnActive"))
		{
			isActive = (bool)data["spawnActive"];
		}
		else
		{
			isActive = true;
		}
		if (data.ContainsKey("isRepeatRefresh"))
		{
			isRepeatRefresh = (bool)data["isRepeatRefresh"];
		}
		else
		{
			isRepeatRefresh = false;
		}
	}

	public bool Save(JsonWriterWrap data)
	{
		bool flag = IsRefreshManagerFrom && m_SpawnPointPrototype.refreshType == 2;
		if (m_SpawnPointPrototype.refreshType == 3)
		{
			data.WritePropertyJson("protoids", m_SpawnProtoIdList);
		}
		else if (!flag)
		{
			data.WritePropertyJson("content", m_SpawnPointChildList);
		}
		if (m_FromSingleRefresh)
		{
			data.WriteProperty("m_FromSingleRefresh", m_FromSingleRefresh);
		}
		data.WriteProperty("isRepeatRefresh", isRepeatRefresh);
		data.WriteProperty("spawnActive", isActive);
		return true;
	}
}
