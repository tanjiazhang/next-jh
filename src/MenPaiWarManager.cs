using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using LitJson;
using SweetPotato;
using UnityEngine;

public class MenPaiWarManager : Singleton<MenPaiWarManager>
{
	private bool m_InitShiLi;

	private bool m_IsCreateNpc;

	private double m_LastUpdateTime = 900.0;

	private Dictionary<int, MenPaiWarInfo> m_BattleDict = new Dictionary<int, MenPaiWarInfo>();

	private Dictionary<int, List<long>> m_ExtraNpcDict = new Dictionary<int, List<long>>();

	private Dictionary<int, Dictionary<int, List<MenPaiSoldierTeamInfo>>> m_ForceEndBattleDict = new Dictionary<int, Dictionary<int, List<MenPaiSoldierTeamInfo>>>();

	private List<long> m_HideNpcList = new List<long>();

	public static float WAR_TIME_SCALE = 1f;

	public static float AUTO_BATTLE_TIME = 300f;

	public static int MENPAI_TEAM_INDEX = 1000000;

	public static int PLAYER_MENPAI = 0;

	public static bool PLAYER_IN_WAR = false;

	public static float REAL_BATTLE_RANGE = 12f;

	public static float REAL_BATTLE_FAILED_RANGE = 20f;

	private bool m_IsOldWar;

	private Dictionary<int, List<MenPaiEntity>> m_ShiLiDict = new Dictionary<int, List<MenPaiEntity>>();

	private MenPaiWarInfo m_RealBattle;

	private MenPaiWarInfo m_OneOnOneBattle;

	private List<int> m_BattleRemoveList = new List<int>();

	private Coroutine routine_CreateNpc;

	private Dictionary<int, int> m_JingJieDict = new Dictionary<int, int>();

	private static readonly List<MenPaiEntity> s_menpaiListCache = new List<MenPaiEntity>();

	private static readonly List<MenPaiEntity> s_filteredListCache = new List<MenPaiEntity>();

	private static readonly List<MenPaiEntity> s_distanceListCache = new List<MenPaiEntity>();

	public bool WarBegin { get; private set; }

	public float UpdateTimer { get; private set; }

	public MenPaiWarInfo RealBattle => m_RealBattle;

	public MenPaiEntity m_RandomMenPai => Singleton<MenPaiManager>.Instance.GetMenPaiEntity(9999L);

	public void ManagerUpdate()
	{
		if (WarBegin)
		{
			UpdateEvent();
			UpdateMenPaiWarState();
			UpdateBattleInfo();
		}
	}

	public void InitMenPaiWar()
	{
		InitShiLiDict(newGame: true);
		CreateBaseNpc();
	}

	public void OnMenPaiWarStart()
	{
		WarBegin = true;
		MenPaiEntity menPai = WorldManager.Instance.m_PlayerEntity.GetMenPai();
		PLAYER_MENPAI = menPai.m_MenPaiId;
		menPai.AssignNpcJob(1L, MenPaiWorkType.掌门);
	}

	public void OnMenPaiWarStop()
	{
		Clear();
		foreach (KeyValuePair<long, MapAreaShiLiPrototype> mTemplate in MapAreaShiLiPrototype.mTemplateList)
		{
			Singleton<MenPaiManager>.Instance.GetMenPaiEntity(mTemplate.Key).OnMenPaiWarStop();
		}
	}

	private void UpdateEvent()
	{
		if (!m_IsCreateNpc)
		{
			m_LastUpdateTime -= Time.unscaledDeltaTime * WAR_TIME_SCALE;
			if (m_LastUpdateTime < 0.0)
			{
				BeginNewRound();
				m_LastUpdateTime = 900.0;
			}
		}
	}

	private void UpdateMenPaiWarState()
	{
		UpdateTimer += Time.unscaledDeltaTime * WAR_TIME_SCALE;
		if (!(UpdateTimer > 1f))
		{
			return;
		}
		foreach (KeyValuePair<int, List<MenPaiEntity>> item in m_ShiLiDict)
		{
			for (int i = 0; i < item.Value.Count; i++)
			{
				item.Value[i].UpdateWarState();
			}
		}
		m_RandomMenPai.UpdateWarState();
		UpdateTimer = 0f;
	}

	private void UpdateBattleInfo()
	{
		m_BattleRemoveList.Clear();
		foreach (KeyValuePair<int, MenPaiWarInfo> item in m_BattleDict)
		{
			if (!item.Value.IsInBattle && !item.Value.IsOneOnOne)
			{
				m_BattleRemoveList.Add(item.Key);
			}
			else
			{
				item.Value.Update();
			}
		}
		if (m_BattleRemoveList.Count > 0)
		{
			foreach (int battleRemove in m_BattleRemoveList)
			{
				m_BattleDict.Remove(battleRemove);
			}
		}
		m_BattleRemoveList.Clear();
		foreach (KeyValuePair<int, Dictionary<int, List<MenPaiSoldierTeamInfo>>> item2 in m_ForceEndBattleDict)
		{
			if (m_BattleDict.TryGetValue(item2.Key, out var value))
			{
				if (value.IsInBattle)
				{
					value.ForceEndBattle();
				}
				continue;
			}
			foreach (KeyValuePair<int, List<MenPaiSoldierTeamInfo>> item3 in item2.Value)
			{
				foreach (MenPaiSoldierTeamInfo item4 in item3.Value)
				{
					OnSoldierTeamJoinBattle(item4);
				}
			}
			m_BattleRemoveList.Add(item2.Key);
		}
		if (m_BattleRemoveList.Count <= 0)
		{
			return;
		}
		foreach (int battleRemove2 in m_BattleRemoveList)
		{
			m_ForceEndBattleDict.Remove(battleRemove2);
		}
	}

	public void Clear()
	{
		m_InitShiLi = false;
		WarBegin = false;
		UpdateTimer = 0f;
		m_LastUpdateTime = 900.0;
		PLAYER_MENPAI = 0;
		PLAYER_IN_WAR = false;
		WAR_TIME_SCALE = 1f;
		m_IsCreateNpc = false;
		m_IsOldWar = false;
		m_RealBattle = null;
		m_OneOnOneBattle = null;
		if (routine_CreateNpc != null)
		{
			AppGame.Instance.StopCoroutine(routine_CreateNpc);
			routine_CreateNpc = null;
		}
		m_ShiLiDict.Clear();
		m_BattleDict.Clear();
		m_ExtraNpcDict.Clear();
		m_HideNpcList.Clear();
		m_ForceEndBattleDict.Clear();
	}

	private void InitShiLiDict(bool newGame = false)
	{
		Singleton<MenPaiManager>.Instance.InitMenPaiDefaultJobDict();
		MenPaiEntity menPaiEntity = null;
		foreach (KeyValuePair<long, MapAreaShiLiPrototype> mTemplate in MapAreaShiLiPrototype.mTemplateList)
		{
			menPaiEntity = Singleton<MenPaiManager>.Instance.GetMenPaiEntity(mTemplate.Key);
			if (newGame)
			{
				menPaiEntity.ResetShiLi();
			}
			AddShiLiData(menPaiEntity);
		}
		m_InitShiLi = true;
	}

	private void AddShiLiData(MenPaiEntity menpai)
	{
		int mainMenPaiId = menpai.MainMenPaiId;
		if (!m_ShiLiDict.ContainsKey(mainMenPaiId))
		{
			m_ShiLiDict.Add(mainMenPaiId, new List<MenPaiEntity>());
		}
		if (!m_ShiLiDict[mainMenPaiId].Contains(menpai))
		{
			m_ShiLiDict[mainMenPaiId].Add(menpai);
		}
	}

	public bool MainMenPaiHaveOtherMenPai(MenPaiEntity menPai)
	{
		if (m_ShiLiDict.TryGetValue(menPai.MainMenPaiId, out var value))
		{
			return value.Count > 1;
		}
		return true;
	}

	public void ChangeShiLi(MenPaiEntity menPai, int afterShiLi)
	{
		if (menPai.IsMain)
		{
			List<MenPaiEntity> list = new List<MenPaiEntity>();
			if (m_ShiLiDict.ContainsKey(menPai.m_MenPaiId))
			{
				list = m_ShiLiDict[menPai.m_MenPaiId];
				m_ShiLiDict.Remove(menPai.m_MenPaiId);
			}
			list.Remove(menPai);
			list.Add(menPai);
			{
				foreach (MenPaiEntity item in list)
				{
					item.SoldierManager.ClearSoldierTeam();
					item.MainMenPaiId = afterShiLi;
					AddShiLiData(item);
				}
				return;
			}
		}
		if (m_ShiLiDict.ContainsKey(menPai.MainMenPaiId))
		{
			m_ShiLiDict[menPai.MainMenPaiId].Remove(menPai);
			if (m_ShiLiDict[menPai.MainMenPaiId].Count == 0)
			{
				m_ShiLiDict.Remove(menPai.MainMenPaiId);
			}
		}
		menPai.SoldierManager.ClearSoldierTeam();
		menPai.MainMenPaiId = afterShiLi;
		AddShiLiData(menPai);
	}

	public List<MenPaiEntity> GetAllMenPaiInShiLi(MenPaiEntity menPai)
	{
		return GetAllMenPaiInShiLi(menPai.MainMenPaiId);
	}

	public List<MenPaiEntity> GetAllMenPaiInShiLi(int mainMenPaiId)
	{
		List<MenPaiEntity> result = new List<MenPaiEntity>();
		if (m_ShiLiDict.ContainsKey(mainMenPaiId))
		{
			result = m_ShiLiDict[mainMenPaiId];
		}
		return result;
	}

	public List<int> GetAllMenPaiIdInShiLi(int menPaiId)
	{
		List<int> list = new List<int>();
		MenPaiEntity menPaiEntity = Singleton<MenPaiManager>.Instance.GetMenPaiEntity(menPaiId);
		foreach (MenPaiEntity item in GetAllMenPaiInShiLi(menPaiEntity))
		{
			list.Add(item.m_MenPaiId);
		}
		return list;
	}

	private void CreateBaseNpc()
	{
		m_IsCreateNpc = true;
		if (routine_CreateNpc != null)
		{
			AppGame.Instance.StopCoroutine(routine_CreateNpc);
		}
		routine_CreateNpc = AppGame.Instance.StartCoroutine(OnCreateNpc());
	}

	private IEnumerator OnCreateNpc()
	{
		MenPaiEntity menPai = WorldManager.Instance.m_PlayerEntity.GetMenPai();
		MenPaiAttriManager attriManager = menPai.AttriManager;
		if (attriManager.needInitCount == 0)
		{
			attriManager.needInitCount = Random.Range(8, 14);
			attriManager.curInitCount = 0;
		}
		while (attriManager.curInitCount < attriManager.needInitCount)
		{
			NpcEntity npcEntity = CreateMenPaiNpc(menPai.ShiLiInfo.battlePos);
			if (npcEntity != null)
			{
				Singleton<MenPaiManager>.Instance.NpcJoinShiLi(npcEntity, menPai.m_MenPaiId);
				attriManager.curInitCount++;
			}
		}
		yield return null;
		foreach (KeyValuePair<long, MapAreaShiLiPrototype> mTemplate in MapAreaShiLiPrototype.mTemplateList)
		{
			menPai = Singleton<MenPaiManager>.Instance.GetMenPaiEntity(mTemplate.Key);
			attriManager = menPai.AttriManager;
			if (attriManager.needInitCount == 0)
			{
				attriManager.needInitCount = Random.Range(8, 14);
				attriManager.curInitCount = 0;
			}
			while (attriManager.curInitCount < attriManager.needInitCount)
			{
				NpcEntity npcEntity = CreateMenPaiNpc(mTemplate.Value.battlePos);
				if (npcEntity != null)
				{
					Singleton<MenPaiManager>.Instance.NpcJoinShiLi(npcEntity, menPai.m_MenPaiId);
					attriManager.curInitCount++;
				}
			}
			yield return null;
		}
		CheckCreateNpc();
	}

	public NpcEntity CreateMenPaiNpc(Vector3 _CreatePos)
	{
		List<SpawnPointPrototype> list = WorldManager.Instance.RandomMinDistanceSpawnPointList(_CreatePos);
		NpcEntity npcEntity = null;
		if (list.Count > 0)
		{
			int index = Random.Range(0, list.Count);
			long realPointId = RandomNpcManager.Instance.SingleRefresh(list[index].id, needUpdateOnce: true);
			long guid = RandomNpcManager.Instance.GetNpcGuidListFirst(realPointId);
			npcEntity = WorldManager.Instance.GetEntity(guid) as NpcEntity;
			npcEntity.isActive = false;
		}
		return npcEntity;
	}

	private void CheckCreateNpc()
	{
		MenPaiEntity menPaiEntity = null;
		foreach (KeyValuePair<long, MapAreaShiLiPrototype> mTemplate in MapAreaShiLiPrototype.mTemplateList)
		{
			menPaiEntity = Singleton<MenPaiManager>.Instance.GetMenPaiEntity(mTemplate.Key);
			if (menPaiEntity.AttriManager.curInitCount < menPaiEntity.AttriManager.needInitCount)
			{
				AppGame.Instance.StartCoroutine(OnCreateNpc());
				return;
			}
		}
		m_IsCreateNpc = false;
	}

	public NpcEntity CreateDefenderNpc(MenPaiEntity menPai)
	{
		NpcEntity npcEntity = CreateMenPaiNpc(menPai.ShiLiInfo.battlePos);
		Singleton<MenPaiManager>.Instance.NpcJoinShiLi(npcEntity, menPai.m_MenPaiId);
		if (!m_ExtraNpcDict.ContainsKey(menPai.m_MenPaiId))
		{
			m_ExtraNpcDict[menPai.m_MenPaiId] = new List<long>();
		}
		m_ExtraNpcDict[menPai.m_MenPaiId].Add(npcEntity.guid);
		return npcEntity;
	}

	public void AddHideNpc(long guid)
	{
		m_HideNpcList.Add(guid);
	}

	public bool IsNeedHideNpc(long guid)
	{
		if (m_HideNpcList.Count == 0)
		{
			return false;
		}
		return m_HideNpcList.Contains(guid);
	}

	public void OnNpcHide(long guid)
	{
		m_HideNpcList.Remove(guid);
	}

	public bool CanNpcRemove(long guid)
	{
		if (!m_InitShiLi)
		{
			return true;
		}
		MenPaiEntity npcMenPai = Singleton<MenPaiManager>.Instance.GetNpcMenPai(guid);
		if (npcMenPai != null && npcMenPai.BaseMainMenPaiId > 0 && npcMenPai.HaveWorker(guid))
		{
			return false;
		}
		return true;
	}

	public bool IsMenPaiInWar(int menPaiId)
	{
		return m_BattleDict.ContainsKey(menPaiId);
	}

	public bool CanTeamJoinWar(MenPaiSoldierTeamInfo soldierTeam)
	{
		if (soldierTeam.IsPlayerShiLi)
		{
			return true;
		}
		if (!m_BattleDict.ContainsKey(soldierTeam.TargetMenPaiId))
		{
			return true;
		}
		return m_BattleDict[soldierTeam.TargetMenPaiId].CanJoinBattle(soldierTeam);
	}

	public MenPaiWarInfo GetCurWarInfo(int target)
	{
		if (m_BattleDict.TryGetValue(target, out var value))
		{
			return value;
		}
		return null;
	}

	public Dictionary<int, MenPaiWarInfo> GetActiveWar()
	{
		Dictionary<int, MenPaiWarInfo> dictionary = new Dictionary<int, MenPaiWarInfo>();
		foreach (KeyValuePair<int, MenPaiWarInfo> item in m_BattleDict)
		{
			if (item.Value.IsInBattle)
			{
				dictionary.Add(item.Key, item.Value);
			}
		}
		return dictionary;
	}

	public void OnPlayerOneOnOne(int menPaiId)
	{
		if (m_OneOnOneBattle != null && m_OneOnOneBattle.IsOneOnOne)
		{
			m_OneOnOneBattle.CancelOneOnOneState();
		}
		m_OneOnOneBattle = new MenPaiWarInfo(menPaiId, isOneOnOne: true);
		m_BattleDict.Add(menPaiId, m_OneOnOneBattle);
		CheckTargetMenPaiJoinBattle(m_OneOnOneBattle);
	}

	public void OnSoldierTeamJoinBattle(MenPaiSoldierTeamInfo teamInfo)
	{
		if (!m_BattleDict.TryGetValue(teamInfo.TargetMenPaiId, out var value))
		{
			value = new MenPaiWarInfo(teamInfo.TargetMenPaiId);
			m_BattleDict.Add(teamInfo.TargetMenPaiId, value);
		}
		else if (teamInfo.IsPlayerShiLi && !value.HavePlayerShiLi())
		{
			value.ForceEndBattle();
			AddForceEndBattleTeam(teamInfo);
			teamInfo.SetState(MenPaiSoldierState.战斗);
			return;
		}
		value.JoinBattle(teamInfo);
		if (!value.HaveDefender() && teamInfo.SelfMenPai.MainMenPaiId != value.DefenderMenPai.MainMenPaiId)
		{
			CheckTargetMenPaiJoinBattle(value);
		}
	}

	private void AddForceEndBattleTeam(MenPaiSoldierTeamInfo teamInfo)
	{
		if (teamInfo != null)
		{
			int targetMenPaiId = teamInfo.TargetMenPaiId;
			int selfMenPaiId = teamInfo.SelfMenPaiId;
			if (!m_ForceEndBattleDict.ContainsKey(targetMenPaiId))
			{
				m_ForceEndBattleDict[targetMenPaiId] = new Dictionary<int, List<MenPaiSoldierTeamInfo>>();
			}
			if (!m_ForceEndBattleDict[targetMenPaiId].ContainsKey(selfMenPaiId))
			{
				m_ForceEndBattleDict[targetMenPaiId][selfMenPaiId] = new List<MenPaiSoldierTeamInfo>();
			}
			if (!m_ForceEndBattleDict[targetMenPaiId][selfMenPaiId].Contains(teamInfo))
			{
				m_ForceEndBattleDict[targetMenPaiId][selfMenPaiId].Add(teamInfo);
			}
		}
	}

	private void RemoveForceEndBattleTeam(List<MenPaiSoldierTeamInfo> teamList)
	{
		int num = 0;
		int num2 = 0;
		foreach (MenPaiSoldierTeamInfo team in teamList)
		{
			num = team.TargetMenPaiId;
			num2 = team.SelfMenPaiId;
			if (m_ForceEndBattleDict.ContainsKey(num) && m_ForceEndBattleDict[num].ContainsKey(num2))
			{
				m_ForceEndBattleDict[num][num2].Remove(team);
				if (m_ForceEndBattleDict[num][num2].Count == 0)
				{
					m_ForceEndBattleDict[num].Remove(num2);
				}
				if (m_ForceEndBattleDict[num].Count == 0)
				{
					m_ForceEndBattleDict.Remove(num);
				}
			}
		}
	}

	private void CheckTargetMenPaiJoinBattle(MenPaiWarInfo warInfo)
	{
		if (warInfo.DefenderMenPai.IsPlayerShiLi)
		{
			return;
		}
		List<MenPaiSoldierTeamInfo> defenderTeam = warInfo.DefenderMenPai.SoldierManager.GetDefenderTeam();
		if (defenderTeam.Count == 0)
		{
			return;
		}
		for (int i = 0; i < defenderTeam.Count; i++)
		{
			if (defenderTeam[i].SoldierState != MenPaiSoldierState.战斗)
			{
				warInfo.JoinBattle(defenderTeam[i]);
			}
		}
	}

	public void CreateSupportTeam(MenPaiWarInfo warInfo)
	{
		if (warInfo.DefenderMenPai.IsPlayerShiLi || !m_ShiLiDict.TryGetValue(warInfo.DefenderMenPai.MainMenPaiId, out var value))
		{
			return;
		}
		int num = 0;
		foreach (MenPaiEntity item in value)
		{
			if (item.m_MenPaiId != warInfo.DefenderMenPaiId && item.CreateSupportTeam(warInfo.DefenderMenPaiId))
			{
				num++;
				if (num >= 2)
				{
					break;
				}
			}
		}
	}

	public void BeginRealBattle(int menPaiId)
	{
		if (m_BattleDict.TryGetValue(menPaiId, out var value))
		{
			m_RealBattle = value;
			m_RealBattle.OnRealBattleBegin();
		}
	}

	public List<MenPaiSoldierTeamInfo> GetTeamByDefenderMenPai(int defenderMenPaiId)
	{
		List<MenPaiSoldierTeamInfo> list = new List<MenPaiSoldierTeamInfo>();
		foreach (KeyValuePair<int, List<MenPaiEntity>> item in m_ShiLiDict)
		{
			foreach (MenPaiEntity item2 in item.Value)
			{
				List<MenPaiSoldierTeamInfo> soldierTeamByTarget = item2.GetSoldierTeamByTarget(defenderMenPaiId);
				if (soldierTeamByTarget.Count > 0)
				{
					list.AddRange(soldierTeamByTarget);
				}
			}
		}
		return list;
	}

	public void OnNpcDead(NpcEntity m_Entity = null)
	{
		if (m_RealBattle != null)
		{
			m_RealBattle.OnNpcDead(m_Entity);
		}
	}

	public void OnPlayerDead()
	{
		if (m_RealBattle != null)
		{
			m_RealBattle.OnPlayerDead();
		}
	}

	public void OnWarFinish(MenPaiWarInfo info)
	{
		if (!m_ExtraNpcDict.TryGetValue(info.DefenderMenPaiId, out var value))
		{
			return;
		}
		m_ExtraNpcDict.Remove(info.DefenderMenPaiId);
		foreach (long item in value)
		{
			Singleton<MenPaiManager>.Instance.NpcLeaveMenPai(item, info.DefenderMenPaiId);
			WorldManager.Instance.RemoveEntity(item, force: true);
		}
	}

	public void RemoveMenPaiTeam(List<MenPaiSoldierTeamInfo> teamList)
	{
		Dictionary<int, List<MenPaiSoldierTeamInfo>> dictionary = new Dictionary<int, List<MenPaiSoldierTeamInfo>>();
		foreach (MenPaiSoldierTeamInfo team in teamList)
		{
			if (m_BattleDict.TryGetValue(team.TargetMenPaiId, out var value) && value.IsInBattle)
			{
				if (!dictionary.ContainsKey(value.DefenderMenPaiId))
				{
					dictionary[value.DefenderMenPaiId] = new List<MenPaiSoldierTeamInfo>();
				}
				dictionary[value.DefenderMenPaiId].Add(team);
			}
		}
		foreach (KeyValuePair<int, List<MenPaiSoldierTeamInfo>> item in dictionary)
		{
			m_BattleDict[item.Key].RemoveBattleTeam(item.Value);
			if (m_RealBattle != null && m_RealBattle.DefenderMenPaiId == item.Key)
			{
				m_RealBattle.RealBattleUpdate();
			}
		}
		RemoveForceEndBattleTeam(teamList);
	}

	public void BeginNewRound()
	{
		InitJingJieDict();
		foreach (KeyValuePair<int, List<MenPaiEntity>> item in m_ShiLiDict)
		{
			foreach (MenPaiEntity item2 in item.Value)
			{
				if (!item2.IsPlayerShiLi)
				{
					item2.AttriManager.OnAttriGrowUp();
				}
				else
				{
					item2.UpdateMenPaiBuild();
				}
				if (item2.m_WarState == MenPaiWarState.None)
				{
					CheckMenPaiState(item2);
				}
			}
		}
	}

	private void InitJingJieDict()
	{
		m_JingJieDict.Clear();
		foreach (KeyValuePair<int, List<MenPaiEntity>> item in m_ShiLiDict)
		{
			foreach (MenPaiEntity item2 in item.Value)
			{
				m_JingJieDict[item2.m_MenPaiId] = item2.GetTotalJingJie();
			}
		}
	}

	private void CheckMenPaiState(MenPaiEntity menPai)
	{
		MenPaiEntity menPaiEntity = null;
		MenPaiWarEventType type = MenPaiWarEventType.LevelUp;
		if (!menPai.IsPlayerShiLi)
		{
			menPaiEntity = GetTargetMenPai(menPai);
			if (menPaiEntity != null && (m_ShiLiDict.Count < 9 || Tools.GetRandomResult(50, 0, 101)))
			{
				type = MenPaiWarEventType.War;
			}
		}
		menPai.SetWarEvent(menPaiEntity, type);
	}

	private MenPaiEntity GetTargetMenPai(MenPaiEntity menPai)
	{
		s_menpaiListCache.Clear();
		s_filteredListCache.Clear();
		s_distanceListCache.Clear();
		foreach (KeyValuePair<int, List<MenPaiEntity>> item in m_ShiLiDict)
		{
			if (menPai.MainMenPaiId != item.Key)
			{
				s_menpaiListCache.AddRange(item.Value);
			}
		}
		foreach (MenPaiEntity item2 in s_menpaiListCache)
		{
			if (item2.m_MenPaiId != PLAYER_MENPAI && (!item2.IsMain || item2.IsSingle) && m_JingJieDict[item2.m_MenPaiId] <= m_JingJieDict[menPai.m_MenPaiId])
			{
				s_filteredListCache.Add(item2);
			}
		}
		if (s_filteredListCache.Count == 0)
		{
			return null;
		}
		Vector3 a = new Vector3(menPai.ShiLiInfo.battlePos.x, 0f, menPai.ShiLiInfo.battlePos.z);
		int num = 0;
		for (int i = 50; i <= 10000; i += 200)
		{
			for (int j = 0; j < s_filteredListCache.Count; j++)
			{
				MenPaiEntity menPaiEntity = s_filteredListCache[j];
				Vector3 battlePos = menPaiEntity.ShiLiInfo.battlePos;
				float num2 = Vector3.Distance(a, new Vector3(battlePos.x, 0f, battlePos.z));
				if (num2 >= (float)num && num2 <= (float)i)
				{
					s_distanceListCache.Add(menPaiEntity);
				}
			}
			if (s_distanceListCache.Count > 0)
			{
				break;
			}
		}
		if (s_distanceListCache.Count > 0)
		{
			return s_distanceListCache[Random.Range(0, s_distanceListCache.Count)];
		}
		return s_filteredListCache[Random.Range(0, s_filteredListCache.Count)];
	}

	public void AddArmy(MenPaiEntity menpai, MenPaiSoldierTeamInfo info, bool isEvent = false)
	{
		menpai.SoldierManager.AddSoldierTeam(info);
		if (isEvent)
		{
			info.SetState(MenPaiSoldierState.行军);
		}
		else
		{
			info.SetMovePosition(info.SelfMenPai.ShiLiInfo.battlePos);
		}
	}

	public void Save(JsonWriterWrap jsonData)
	{
		JsonWriterWrap jsonWriterWrap = jsonData.NewJsonData("m_MenPaiWarManager");
		jsonWriterWrap.WriteObjectStart();
		jsonWriterWrap.WriteProperty("m_InitShiLi", m_InitShiLi);
		if (m_InitShiLi)
		{
			jsonWriterWrap.WriteProperty("m_IsCreateNpc", m_IsCreateNpc);
			jsonWriterWrap.WriteProperty("WarBegin", WarBegin);
			if (WarBegin)
			{
				jsonWriterWrap.WriteProperty("m_LastUpdateTime", m_LastUpdateTime);
				if (m_BattleDict.Count > 0)
				{
					jsonWriterWrap.WritePropertyJson("m_BattleDictKeys", m_BattleDict.Keys.ToList());
					foreach (KeyValuePair<int, MenPaiWarInfo> item in m_BattleDict)
					{
						long num = item.Key;
						string name = $"m_BattleDictKeys_{num}";
						JsonWriterWrap jsonWriterWrap2 = jsonWriterWrap.NewJsonData(name);
						jsonWriterWrap2.WriteObjectStart();
						item.Value.Save(jsonWriterWrap2);
						jsonWriterWrap2.WriteEndObject();
					}
				}
				if (m_ExtraNpcDict.Count > 0)
				{
					jsonWriterWrap.WritePropertyJson("m_ExtraNpcDict", m_ExtraNpcDict);
				}
			}
			if (m_HideNpcList.Count > 0)
			{
				jsonWriterWrap.WritePropertyJson("m_HideNpcList", m_HideNpcList);
			}
			if (m_ForceEndBattleDict.Count > 0)
			{
				Dictionary<int, Dictionary<int, List<long>>> dictionary = new Dictionary<int, Dictionary<int, List<long>>>();
				foreach (KeyValuePair<int, Dictionary<int, List<MenPaiSoldierTeamInfo>>> item2 in m_ForceEndBattleDict)
				{
					dictionary[item2.Key] = new Dictionary<int, List<long>>();
					foreach (KeyValuePair<int, List<MenPaiSoldierTeamInfo>> item3 in item2.Value)
					{
						dictionary[item2.Key][item3.Key] = new List<long>();
						foreach (MenPaiSoldierTeamInfo item4 in item3.Value)
						{
							dictionary[item2.Key][item3.Key].Add(item4.MainNpcId);
						}
					}
				}
				jsonWriterWrap.WritePropertyJson("m_ForceEndBattleDict", dictionary);
			}
		}
		jsonWriterWrap.WriteEndObject();
	}

	public void Load(JsonData jsonData)
	{
		if (!jsonData.ContainsKey("m_MenPaiWarManager"))
		{
			return;
		}
		JsonData jsonData2 = jsonData["m_MenPaiWarManager"];
		m_IsOldWar = !jsonData.ContainsKey("INIT_SHILI");
		if (m_IsOldWar)
		{
			MenPaiEntity menPai = WorldManager.Instance.m_PlayerEntity.GetMenPai();
			if (menPai == null || menPai.BaseMainMenPaiId < 0)
			{
				OnMenPaiWarStop();
			}
			else if (WorldManager.Instance.m_PlayerEntity.IsMenPaiZhangMen())
			{
				OnMenPaiWarStart();
				Singleton<MenPaiManager>.Instance.CheckMainMenPai();
				InitShiLiDict();
				Singleton<MenPaiManager>.Instance.CheckMenPaiWorker();
			}
			else
			{
				OnMenPaiWarStop();
				InitShiLiDict(newGame: true);
				m_IsCreateNpc = true;
			}
			WorldManager.Instance.CheckBuildEntity();
			return;
		}
		m_InitShiLi = (bool)jsonData2["m_InitShiLi"];
		if (!m_InitShiLi)
		{
			return;
		}
		InitShiLiDict();
		m_IsCreateNpc = (bool)jsonData2["m_IsCreateNpc"];
		WarBegin = (bool)jsonData2["WarBegin"];
		if (WarBegin)
		{
			m_LastUpdateTime = (float)(long)jsonData2["m_LastUpdateTime"];
			if (jsonData2.ContainsKey("m_BattleDictKeys"))
			{
				foreach (int item in JsonMapper.ToObject<List<int>>(jsonData2["m_BattleDictKeys"].ToString()))
				{
					string text = $"m_BattleDictKeys_{item}";
					if (jsonData2.ContainsKey(text))
					{
						MenPaiWarInfo menPaiWarInfo = new MenPaiWarInfo();
						menPaiWarInfo.Load(jsonData2[text]);
						m_BattleDict[item] = menPaiWarInfo;
						if (menPaiWarInfo.IsOneOnOne)
						{
							m_OneOnOneBattle = menPaiWarInfo;
						}
					}
				}
			}
			if (jsonData2.ContainsKey("m_ExtraNpcDict"))
			{
				m_ExtraNpcDict = JsonMapper.ToObject<Dictionary<int, List<long>>>(jsonData2["m_ExtraNpcDict"].ToString());
			}
			if (jsonData2.ContainsKey("m_ForceEndBattleDict"))
			{
				Dictionary<int, Dictionary<int, List<long>>> dictionary = JsonMapper.ToObject<Dictionary<int, Dictionary<int, List<long>>>>(jsonData2["m_ForceEndBattleDict"].ToString());
				MenPaiEntity menPaiEntity = null;
				MenPaiSoldierTeamInfo menPaiSoldierTeamInfo = null;
				foreach (KeyValuePair<int, Dictionary<int, List<long>>> item2 in dictionary)
				{
					m_ForceEndBattleDict[item2.Key] = new Dictionary<int, List<MenPaiSoldierTeamInfo>>();
					foreach (KeyValuePair<int, List<long>> item3 in item2.Value)
					{
						menPaiEntity = Singleton<MenPaiManager>.Instance.GetMenPaiEntity(item3.Key);
						foreach (long item4 in item3.Value)
						{
							menPaiSoldierTeamInfo = menPaiEntity.GetSoldierTeamByMainNpc(item4);
							AddForceEndBattleTeam(menPaiSoldierTeamInfo);
						}
					}
				}
			}
		}
		if (jsonData2.ContainsKey("m_HideNpcList"))
		{
			m_HideNpcList = JsonMapper.ToObject<List<long>>(jsonData2["m_HideNpcList"].ToString());
		}
	}

	public void MainThreadCheck()
	{
		if (m_HideNpcList.Count > 0)
		{
			long num = 0L;
			NpcEntity npcEntity = null;
			while (m_HideNpcList.Count > 0)
			{
				num = m_HideNpcList[0];
				m_HideNpcList.RemoveAt(0);
				if (WorldManager.Instance.GetEntity(num) is NpcEntity npcEntity2)
				{
					npcEntity2.isActive = false;
				}
			}
		}
		if (m_IsOldWar)
		{
			if (WarBegin)
			{
				Singleton<MenPaiManager>.Instance.HideOldMenRen();
			}
			Singleton<MenPaiManager>.Instance.CheckMenPaiQuest();
		}
		if (m_IsCreateNpc)
		{
			CreateBaseNpc();
		}
	}
}
