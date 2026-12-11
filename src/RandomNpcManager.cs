using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using LitJson;
using SweetPotato;
using Unity.Profiling;
using UnityEngine;

public class RandomNpcManager : MonoBehaviour
{
	public enum EnumRefresh
	{
		WolrdRefresh,
		PlayerAreaRefresh
	}

	public Dictionary<long, SpawnPointEntity> m_SpawnPointEntityDir = new Dictionary<long, SpawnPointEntity>();

	private List<int> deadSpawnPointList = new List<int>();

	private double worldRefreshTime = -1.0;

	private double playerAreaRefreshTime = -1.0;

	private Dictionary<int, int> areaBlockIndexCountDir = new Dictionary<int, int>();

	public static RandomNpcManager Instance;

	private static readonly int randomSpawnPointCountMax = 2000;

	public float m_WorldRefreshInterval = 7200f;

	public float m_PlayerAreaRefreshInterval = 60f;

	public int g_nGuid = 20000000;

	public int g_nPointGuid = 100000000;

	public bool isClear;

	public static int removeIndex = 20020000;

	private Coroutine m_UpdateRealIE;

	private static readonly ProfilerMarker m_CreateObject1 = new ProfilerMarker("33333");

	private void Awake()
	{
		if (Instance == null)
		{
			Instance = this;
		}
	}

	public void ClearData()
	{
		m_SpawnPointEntityDir.Clear();
		deadSpawnPointList.Clear();
		worldRefreshTime = -1.0;
		playerAreaRefreshTime = -1.0;
		areaBlockIndexCountDir.Clear();
		if (m_UpdateRealIE != null)
		{
			StopCoroutine(m_UpdateRealIE);
			m_UpdateRealIE = null;
		}
	}

	public void Save(JsonWriterWrap data)
	{
		if (!AppGame.Instance.mbRandomNpc)
		{
			return;
		}
		data.WriteProperty("rnmGuid", g_nGuid);
		data.WriteProperty("rnmPointGuid", g_nPointGuid);
		JsonWriterWrap jsonWriterWrap = data.NewJsonData("rnmrefreshEntitys");
		jsonWriterWrap.WriteObjectStart();
		List<long> list = new List<long>();
		Dictionary<long, long> dictionary = new Dictionary<long, long>();
		foreach (KeyValuePair<long, SpawnPointEntity> item in m_SpawnPointEntityDir)
		{
			if (item.Value.m_SpawnPointPrototype.id != item.Key)
			{
				dictionary.Add(item.Key, item.Value.m_SpawnPointPrototype.id);
			}
			if (item.Value.m_SpawnPointChildList.Count != 0)
			{
				JsonWriterWrap jsonWriterWrap2 = data.NewJsonData(item.Key.ToString());
				jsonWriterWrap2.WriteObjectStart();
				item.Value.Save(jsonWriterWrap2);
				list.Add(item.Key);
				jsonWriterWrap2.WriteEndObject();
			}
		}
		jsonWriterWrap.WriteEndObject();
		if (list.Count > 0)
		{
			data.WritePropertyJson("rnmrefreshids", list);
			data.WritePropertyJson("rnmrefreshDic", dictionary);
		}
		data.WriteProperty("rnmWorldRefreshTime", worldRefreshTime);
		data.WriteProperty("playerAreaRefreshTime", playerAreaRefreshTime);
		if (deadSpawnPointList != null && deadSpawnPointList.Count != 0)
		{
			data.WritePropertyJson("rnmDead", deadSpawnPointList);
		}
		if (areaBlockIndexCountDir != null && areaBlockIndexCountDir.Count != 0)
		{
			data.WritePropertyJson("areaBlockIndexCountDir", areaBlockIndexCountDir);
		}
		data.WriteProperty("isClear", isClear);
	}

	public void Load(JsonData data)
	{
		if (!AppGame.Instance.mbRandomNpc)
		{
			return;
		}
		m_SpawnPointEntityDir.Clear();
		deadSpawnPointList.Clear();
		worldRefreshTime = -1.0;
		playerAreaRefreshTime = -1.0;
		if (data.ContainsKey("isClear"))
		{
			isClear = (bool)data["isClear"];
		}
		if (data.Keys.Contains("rnmGuid"))
		{
			g_nGuid = int.Parse(data["rnmGuid"].ToString());
		}
		if (data.Keys.Contains("rnmPointGuid"))
		{
			g_nPointGuid = int.Parse(data["rnmPointGuid"].ToString());
		}
		if (data.ContainsKey("rnmrefreshids"))
		{
			List<int> list = JsonMapper.ToObject<List<int>>(data["rnmrefreshids"].ToString());
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			if (data.ContainsKey("rnmrefreshDic"))
			{
				dictionary = JsonMapper.ToObject<Dictionary<int, int>>(data["rnmrefreshDic"].ToString());
			}
			int num = 0;
			foreach (int item in list)
			{
				int num2 = item;
				if (dictionary.ContainsKey(item))
				{
					num2 = dictionary[item];
				}
				SpawnPointPrototype infoById = SpawnPointPrototype.GetInfoById(num2);
				if (infoById == null || infoById.isActive == 0)
				{
					continue;
				}
				SpawnPointEntity spawnPointEntity = new SpawnPointEntity();
				spawnPointEntity.m_SpawnPointPrototype = infoById;
				spawnPointEntity.Load(data["rnmrefreshEntitys"][item.ToString()]);
				if (spawnPointEntity.m_FromSingleRefresh)
				{
					spawnPointEntity.key = item;
				}
				if (spawnPointEntity.m_SpawnPointPrototype.refreshType == 11)
				{
					for (int i = 0; i < spawnPointEntity.m_SpawnPointChildList.Count; i++)
					{
						if (spawnPointEntity.m_SpawnPointChildList[i].guid != 0)
						{
							spawnPointEntity.m_SpawnPointChildList[i].CreateUnitEntity();
						}
					}
				}
				bool flag = true;
				if (spawnPointEntity.m_SpawnPointPrototype.refreshType != 3 && spawnPointEntity.m_FromSingleRefresh && spawnPointEntity.m_SpawnPointChildList.Count == 0)
				{
					flag = false;
					num++;
				}
				if (flag)
				{
					m_SpawnPointEntityDir.Add(item, spawnPointEntity);
				}
			}
			if (Debuger.EnableLog)
			{
				Debuger.Log("Remove RandomNpc Empty: " + num);
			}
		}
		if (data.Keys.Contains("rnmWorldRefreshTime"))
		{
			worldRefreshTime = double.Parse(data["rnmWorldRefreshTime"].ToString());
		}
		if (data.Keys.Contains("playerAreaRefreshTime"))
		{
			playerAreaRefreshTime = double.Parse(data["playerAreaRefreshTime"].ToString());
		}
		if (data.Keys.Contains("rnmDead"))
		{
			deadSpawnPointList = JsonMapper.ToObject<List<int>>(data["rnmDead"].ToString());
		}
		if (data.Keys.Contains("areaBlockIndexCountDir"))
		{
			areaBlockIndexCountDir = JsonMapper.ToObject<Dictionary<int, int>>(data["areaBlockIndexCountDir"].ToString());
		}
		List<long> list2 = new List<long>();
		foreach (KeyValuePair<long, SpawnPointEntity> item2 in m_SpawnPointEntityDir)
		{
			if (item2.Value.m_FromSingleRefresh && MenPaiZhongMenDaBiPrototype.IsMeiPaiTiaoZhanProto(item2.Value.m_SpawnPointPrototype.id))
			{
				list2.Add(item2.Key);
			}
		}
		foreach (long item3 in list2)
		{
			m_SpawnPointEntityDir.Remove(item3);
		}
		if (Debuger.EnableLog)
		{
			Debuger.Log("Remove RandomNpc MenPai :" + list2.Count);
		}
		if (Debuger.EnableLog)
		{
			Debuger.Log("RandomNpc All : " + m_SpawnPointEntityDir.Count);
		}
	}

	public void ForceAddRefreshTime(float addTime)
	{
		worldRefreshTime += addTime;
		playerAreaRefreshTime += addTime;
	}

	private void Update()
	{
		if (!GameSaving.Instance.IsLoadingData && !WorldManager.Instance.m_bEnterEditMode && !WorldManager.Instance.m_bLoadingSceneMain && !WorldManager.Instance.m_bLoadingScene && AppGame.Instance.mbRandomNpc && !WorldManager.Instance.m_IsInJuQing)
		{
			if (worldRefreshTime >= 0.0 && AppGame.Instance.GetMainQuestTime() > worldRefreshTime)
			{
				Refresh(5, SpawnPointPrototype.mRandomIdList, EnumRefresh.WolrdRefresh);
			}
			if (playerAreaRefreshTime >= 0.0 && AppGame.Instance.GetMainQuestTime() > playerAreaRefreshTime)
			{
				PlayerAreaRefresh();
			}
			if (m_UpdateRealIE == null)
			{
				m_UpdateRealIE = StartCoroutine(UpdateRealIE());
			}
		}
	}

	private void UpdateOld()
	{
		List<long> list = new List<long>(m_SpawnPointEntityDir.Keys);
		for (int i = 0; i < list.Count; i++)
		{
			m_SpawnPointEntityDir[list[i]].ManagedUpdate();
			if (m_SpawnPointEntityDir[list[i]].m_SpawnPointChildList.Count == 0)
			{
				RemoveSpawnPointEntity(list[i]);
			}
		}
	}

	private IEnumerator UpdateRealIE()
	{
		List<long> allkeys = new List<long>(m_SpawnPointEntityDir.Keys);
		int updateCount = 0;
		for (int i = 0; i < allkeys.Count; i++)
		{
			try
			{
				m_SpawnPointEntityDir[allkeys[i]].ManagedUpdate();
				if (m_SpawnPointEntityDir[allkeys[i]].m_SpawnPointChildList.Count == 0)
				{
					RemoveSpawnPointEntity(allkeys[i]);
				}
			}
			catch (Exception)
			{
			}
			updateCount++;
			if (updateCount >= 5)
			{
				updateCount = 0;
				yield return null;
			}
		}
		m_UpdateRealIE = null;
	}

	public void Init()
	{
		m_SpawnPointEntityDir.Clear();
		deadSpawnPointList.Clear();
		worldRefreshTime = -1.0;
		Refresh(400, SpawnPointPrototype.mRandomIdList, EnumRefresh.WolrdRefresh);
		WorldFixedRefresh();
	}

	private void WorldFixedRefresh()
	{
		for (int i = 0; i < SpawnPointPrototype.mRandomFixedIdList.Count; i++)
		{
			SingleRefreshBySystem(SpawnPointPrototype.mRandomFixedIdList[i]);
		}
	}

	public bool CheckIsPlayerTeamOrMenPaiNpc(List<int> _SpawnPointChildList)
	{
		for (int i = 0; i < _SpawnPointChildList.Count; i++)
		{
			if (CheckIsPlayerTeamOrMenPaiNpc(_SpawnPointChildList[i]))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckIsPlayerTeamOrMenPaiNpc(long npcId)
	{
		if (TeamManager.Instance.HasTeamMember(npcId))
		{
			return true;
		}
		foreach (KeyValuePair<long, MenPaiEntity> item in Singleton<MenPaiManager>.Instance.MenPaiDic)
		{
			if (item.Value.CheckNpcJoinWork(npcId))
			{
				return true;
			}
		}
		return false;
	}

	private void Refresh(int plantCount, List<SpawnPointPrototype> rdmSourceList, EnumRefresh enumRefresh)
	{
		if (!AppGame.Instance.mbRandomNpc)
		{
			return;
		}
		int count = rdmSourceList.Count;
		int num = ((count > plantCount) ? plantCount : count);
		switch (enumRefresh)
		{
		case EnumRefresh.WolrdRefresh:
			worldRefreshTime = AppGame.Instance.GetMainQuestTime() + (double)m_WorldRefreshInterval;
			if (m_SpawnPointEntityDir.Count >= randomSpawnPointCountMax)
			{
				return;
			}
			break;
		case EnumRefresh.PlayerAreaRefresh:
		{
			playerAreaRefreshTime = AppGame.Instance.GetMainQuestTime() + (double)m_PlayerAreaRefreshInterval;
			if (m_SpawnPointEntityDir.Count < randomSpawnPointCountMax)
			{
				break;
			}
			int num2 = 0;
			List<long> list = m_SpawnPointEntityDir.Keys.ToList();
			System.Random random = new System.Random();
			for (int i = 0; i < num; i++)
			{
				if (list.Count <= 0)
				{
					break;
				}
				int index = random.Next(list.Count);
				long num3 = list[index];
				if (CheckIsPlayerTeamOrMenPaiNpc(m_SpawnPointEntityDir[num3].GetChildIdList()))
				{
					num2++;
					continue;
				}
				list.RemoveAt(index);
				RemoveSpawnPointEntity(num3);
			}
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat($"检测刷新了{plantCount}个Npc,移除了{m_SpawnPointEntityDir.Count - randomSpawnPointCountMax}个NPC,其中{num2}个Npc跳过检测（试图移除主角队友）");
			}
			break;
		}
		}
		List<int> list2 = new List<int>();
		System.Random random2 = new System.Random();
		for (int j = 0; j < num; j++)
		{
			int num4 = random2.Next(rdmSourceList.Count);
			if (!list2.Contains(num4) && SingleRefreshBySystem(rdmSourceList[num4]))
			{
				list2.Add(num4);
			}
		}
	}

	public void PlayerAreaRefresh()
	{
		int nBlockIndex = WorldManager.Instance.m_PlayerEntity.m_nBlockIndex;
		if (!SpawnPointPrototype.mTemplateListByEntityBlock.ContainsKey(nBlockIndex))
		{
			return;
		}
		int count = SpawnPointPrototype.mTemplateListByEntityBlock[nBlockIndex].Count;
		if (count <= 0)
		{
			return;
		}
		int num = 0;
		foreach (LocatableController value in WorldManager.Instance.m_Dir.Values)
		{
			NpcController npcController = value as NpcController;
			if (!(npcController == null) && npcController.m_NpcEntity != null && npcController.m_NpcEntity.IsRandomNpc() && npcController.DisToPlayer < 30f)
			{
				num++;
			}
		}
		if (num < 10)
		{
			if (areaBlockIndexCountDir.ContainsKey(nBlockIndex))
			{
				Refresh(10 - num, SpawnPointPrototype.mTemplateListByEntityBlock[nBlockIndex], EnumRefresh.PlayerAreaRefresh);
				areaBlockIndexCountDir[nBlockIndex]++;
			}
			else
			{
				Refresh(10 - num, SpawnPointPrototype.mTemplateListByEntityBlock[nBlockIndex], EnumRefresh.PlayerAreaRefresh);
				areaBlockIndexCountDir.Add(nBlockIndex, 1);
			}
		}
		else if (areaBlockIndexCountDir.ContainsKey(nBlockIndex))
		{
			int num2 = Mathf.Min(count, Mathf.Max((int)((float)count * 0.7f), 2));
			if (count > num2)
			{
				int num3 = 3;
				if (count - num2 < 3)
				{
					num3 = count - num2;
				}
				if (areaBlockIndexCountDir[nBlockIndex] <= num3)
				{
					int a = (count - num2) / num3;
					a = Mathf.Min(count - num2, Mathf.Max(a, 2));
					Refresh(a, SpawnPointPrototype.mTemplateListByEntityBlock[nBlockIndex], EnumRefresh.PlayerAreaRefresh);
					areaBlockIndexCountDir[nBlockIndex]++;
				}
			}
		}
		else
		{
			int plantCount = Mathf.Min(count, Mathf.Max((int)((float)count * 0.7f), 2));
			Refresh(plantCount, SpawnPointPrototype.mTemplateListByEntityBlock[nBlockIndex], EnumRefresh.PlayerAreaRefresh);
			areaBlockIndexCountDir.Add(nBlockIndex, 1);
		}
	}

	public long SingleRefresh(long spawnPointId, bool needUpdateOnce = false, int tempalteNpcId = 0, bool notAddMenPai = true)
	{
		if (!AppGame.Instance.mbRandomNpc)
		{
			return -1L;
		}
		SpawnPointPrototype infoById = SpawnPointPrototype.GetInfoById(spawnPointId);
		if (infoById == null)
		{
			return -1L;
		}
		if (infoById.isActive == 0)
		{
			return -1L;
		}
		long num = spawnPointId;
		if (m_SpawnPointEntityDir.Keys.Contains(spawnPointId))
		{
			num = g_nPointGuid++;
		}
		using (m_CreateObject1.Auto())
		{
			SpawnPointEntity spawnPointEntity = new SpawnPointEntity();
			spawnPointEntity.m_FromSingleRefresh = true;
			spawnPointEntity.m_SpawnPointPrototype = infoById;
			spawnPointEntity.m_ForceSetNpcTemplateId = tempalteNpcId;
			spawnPointEntity.key = num;
			spawnPointEntity.Refresh();
			m_SpawnPointEntityDir.Add(num, spawnPointEntity);
			if (needUpdateOnce)
			{
				m_SpawnPointEntityDir[num].ManagedUpdate();
			}
			List<SpawnPointChild> npcGuidListRef = Instance.GetNpcGuidListRef(num);
			if (npcGuidListRef != null)
			{
				foreach (SpawnPointChild item in npcGuidListRef)
				{
					if (WorldManager.Instance.GetEntity(item.guid) is NpcEntity npcEntity)
					{
						npcEntity.mbCanJoinGrowDeadEvent = false;
						npcEntity.m_NotChangeHaogan = true;
					}
				}
			}
		}
		return num;
	}

	public long RefreshHSLJNpcEntity(NpcEntity npcEntity, Vector3 pos)
	{
		npcEntity.guid = g_nPointGuid++;
		npcEntity.mbSaveMapPos = true;
		npcEntity.m_bNeedSave = false;
		npcEntity.isHSLJNpc = true;
		npcEntity.savePos = pos;
		npcEntity.isActive = true;
		npcEntity.m_TeamId = 0L;
		npcEntity.FollowNpc(0L, follow: false);
		npcEntity.saveMoving = false;
		npcEntity.m_nHostileColor = HOSTILE_COLOR.HOS_COLOR_BLUE;
		npcEntity.m_InitComponent = true;
		npcEntity.InitLoad();
		npcEntity.ChangeAttriEnterHSLJ(isAdd: true);
		WorldManager.Instance.AddEntity(npcEntity.guid, npcEntity);
		return npcEntity.guid;
	}

	public int SingleRefreshByCostomNpcId(int spawnPointId, int npcProtoId, bool notCreateRelationShip = true, bool guanqia = false, bool notAddMenPai = false)
	{
		if (!AppGame.Instance.mbRandomNpc && !(AppGame.Instance.IsDangMoJiangHu && guanqia))
		{
			return -1;
		}
		SpawnPointPrototype infoById = SpawnPointPrototype.GetInfoById(spawnPointId);
		if (infoById == null)
		{
			return -1;
		}
		if (!guanqia && infoById.isActive == 0)
		{
			return -1;
		}
		int num = spawnPointId;
		if (m_SpawnPointEntityDir.Keys.Contains(spawnPointId))
		{
			num = g_nPointGuid++;
		}
		SpawnPointEntity spawnPointEntity = new SpawnPointEntity();
		spawnPointEntity.m_FromSingleRefresh = true;
		spawnPointEntity.m_SpawnPointPrototype = infoById;
		spawnPointEntity.m_ForceSetNpcTemplateId = npcProtoId;
		spawnPointEntity.m_NotCreateRelationShip = notCreateRelationShip;
		spawnPointEntity.m_NotAddMenPai = notAddMenPai;
		if (npcProtoId > 0)
		{
			spawnPointEntity.Add2SpawnPointChildList(npcProtoId, 1, 0);
		}
		else
		{
			spawnPointEntity.Refresh();
		}
		m_SpawnPointEntityDir.Add(num, spawnPointEntity);
		m_SpawnPointEntityDir[num].ManagedUpdate();
		List<SpawnPointChild> npcGuidListRef = Instance.GetNpcGuidListRef(num);
		if (npcGuidListRef != null)
		{
			foreach (SpawnPointChild item in npcGuidListRef)
			{
				if (WorldManager.Instance.GetEntity(item.guid) is NpcEntity npcEntity)
				{
					npcEntity.mbCanJoinGrowDeadEvent = false;
				}
			}
		}
		return num;
	}

	public bool SingleRefreshBySystem(SpawnPointPrototype spawnPointId)
	{
		if (spawnPointId == null)
		{
			return false;
		}
		if (spawnPointId.isActive == 0)
		{
			return false;
		}
		if (m_SpawnPointEntityDir.ContainsKey(spawnPointId.id))
		{
			return false;
		}
		SpawnPointEntity spawnPointEntity = new SpawnPointEntity();
		spawnPointEntity.m_SpawnPointPrototype = spawnPointId;
		spawnPointEntity.Refresh();
		m_SpawnPointEntityDir.Add(spawnPointId.id, spawnPointEntity);
		return true;
	}

	public List<SpawnPointChild> GetNpcGuidListRef(long realPointId)
	{
		if (m_SpawnPointEntityDir.ContainsKey(realPointId))
		{
			return m_SpawnPointEntityDir[realPointId].m_SpawnPointChildList;
		}
		return null;
	}

	public int GetNpcGuidListFirst(long realPointId)
	{
		if (m_SpawnPointEntityDir.ContainsKey(realPointId))
		{
			List<SpawnPointChild> spawnPointChildList = m_SpawnPointEntityDir[realPointId].m_SpawnPointChildList;
			if (spawnPointChildList.Count > 0)
			{
				return spawnPointChildList[0].guid;
			}
		}
		return 0;
	}

	public SpawnPointEntity GetSpawnPointEntity(long realPointId)
	{
		if (m_SpawnPointEntityDir.TryGetValue(realPointId, out var value))
		{
			return value;
		}
		return null;
	}

	public void RemoveSpawnPointEntity(long spawnPointId)
	{
		if (m_SpawnPointEntityDir.TryGetValue(spawnPointId, out var value))
		{
			value.Clear();
			m_SpawnPointEntityDir.Remove(spawnPointId);
		}
	}

	public void CheckSpawnPointEntity(long spawnPointId, long guid)
	{
	}

	public void RemoveSpawnPointEntityOnEmpty(long spawnPointId)
	{
		if (m_SpawnPointEntityDir.TryGetValue(spawnPointId, out var value) && value.m_SpawnPointChildList.Count == 0)
		{
			m_SpawnPointEntityDir.Remove(spawnPointId);
			if (Debuger.EnableLog)
			{
				Debuger.Log("移除空SpawnPointEntity:" + spawnPointId);
			}
		}
	}

	public void RemoveAllRandomNpc()
	{
		List<long> list = new List<long>();
		foreach (KeyValuePair<long, UnitEntity> item in WorldManager.Instance.GetEntityDir())
		{
			if (item.Value is NpcEntity npcEntity && npcEntity.IsRandomNpc())
			{
				list.Add(item.Key);
			}
		}
		foreach (long item2 in list)
		{
			WorldManager.Instance.RemoveEntity(item2);
		}
	}
}
