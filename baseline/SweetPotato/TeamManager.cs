using System.Collections;
using System.Collections.Generic;
using Excalibur;
using LitJson;
using UnityEngine;

namespace SweetPotato;

public class TeamManager
{
	private static TeamManager _instance;

	private Dictionary<long, List<long>> m_TeamInfo = new Dictionary<long, List<long>>();

	private Dictionary<long, List<long>> m_HostilityInfo = new Dictionary<long, List<long>>();

	private List<int> m_NeutralityInfo = new List<int>();

	private List<long> m_DeployInfo = new List<long>();

	private List<long> m_TempDeployInfo = new List<long>();

	private Dictionary<long, PlayerMemberSrcInfo> m_PlayerMemeberScrInfos = new Dictionary<long, PlayerMemberSrcInfo>();

	public static int MAX_TEAM_COUNT = 10;

	public static int MAX_DEPLOY_COUNT = 4;

	public static int PLAYER_TEAM_ID = 1;

	public static int PLAYER_PLOT_TEAM_ID = 101;

	public static int PLAYER_TEMP_TEAM_ID = 102;

	public static int PLAYER_TEMP_TEAM_MAIL = 103;

	public List<long> m_PlayerTempTeamInfo = new List<long>();

	private List<TeamMemberModify> m_TeamMemberModifyList = new List<TeamMemberModify>();

	private List<HostilyModify> m_HostilyModifyList = new List<HostilyModify>();

	private List<NeutralityModify> m_NeutralityModifyList = new List<NeutralityModify>();

	private List<TuneNeutrality2HostilityModify> m_TurnNeutrality2HostilityModifyList = new List<TuneNeutrality2HostilityModify>();

	public Dictionary<long, Coroutine> m_CoroutineList = new Dictionary<long, Coroutine>();

	private Dictionary<long, double> m_PlayerMemberDeadTime = new Dictionary<long, double>();

	private Dictionary<long, double> m_DeadingPlayerMember = new Dictionary<long, double>();

	private float m_UpdateTime = 30f;

	public static TeamManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new TeamManager();
			}
			return _instance;
		}
		private set
		{
		}
	}

	private PlayerEntity m_Player => WorldManager.Instance.m_PlayerEntity;

	public List<int> GetNeutralityInfo()
	{
		return m_NeutralityInfo;
	}

	public List<long> GetDeployInfo()
	{
		return m_DeployInfo;
	}

	public List<long> GetTeamInfo(int teamId)
	{
		if (m_TeamInfo.TryGetValue(teamId, out var value))
		{
			return value;
		}
		return null;
	}

	public void InitData(bool isAdd = true)
	{
		m_TeamMemberModifyList.Clear();
		m_HostilyModifyList.Clear();
		m_NeutralityModifyList.Clear();
		m_TurnNeutrality2HostilityModifyList.Clear();
		m_TeamInfo.Clear();
		m_DeployInfo.Clear();
		m_TempDeployInfo.Clear();
		m_HostilityInfo.Clear();
		m_NeutralityInfo.Clear();
		if (!isAdd)
		{
			return;
		}
		foreach (NpcTeam mTemplate in NpcTeam.mTemplateList)
		{
			AddTeamMember(mTemplate.teamId, mTemplate.npcid, fromDB: true);
		}
		foreach (NpcTeamRelation mTemplate2 in NpcTeamRelation.mTemplateList)
		{
			if (mTemplate2.relation == 1)
			{
				AddHostility(mTemplate2.team1, mTemplate2.team2, fromDB: true);
			}
			else if (mTemplate2.relation == 2 && mTemplate2.team1 == 1)
			{
				AddNeutrality(mTemplate2.team2, fromDB: true);
			}
		}
	}

	public void ClearData()
	{
		m_DeadingPlayerMember.Clear();
		m_PlayerMemberDeadTime.Clear();
		InitData(isAdd: false);
	}

	public bool IsPlayerMailTempTeam(long _guid)
	{
		return m_PlayerTempTeamInfo.Contains(_guid);
	}

	public void AddTeamMember(long teamId, long npcId, bool fromDB = false, bool popItemMsgBox = true, bool isTemp = false)
	{
		if (teamId == 0L)
		{
			return;
		}
		if (m_TeamInfo.ContainsKey(teamId))
		{
			if (teamId == 1 && m_TeamInfo[teamId].Count >= MAX_TEAM_COUNT - 1)
			{
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.limitteamnum);
				return;
			}
			if (!m_TeamInfo[teamId].Contains(npcId))
			{
				m_TeamInfo[teamId].Add(npcId);
				if (IsPlayerTeamID(teamId) && !IsPlayerMailTempTeam(npcId))
				{
					AddToPlayerMemeberScrInfos(npcId, teamId, popItemMsgBox);
				}
			}
		}
		else
		{
			m_TeamInfo.Add(teamId, new List<long>());
			m_TeamInfo[teamId].Add(npcId);
			if (IsPlayerTeamID(teamId) && !IsPlayerMailTempTeam(npcId))
			{
				AddToPlayerMemeberScrInfos(npcId, teamId, popItemMsgBox);
			}
		}
		if (!fromDB)
		{
			m_TeamMemberModifyList.Add(new TeamMemberModify(teamId, npcId, isa: true));
		}
		if (WorldManager.Instance.GetEntity(npcId) is NpcEntity npcEntity)
		{
			npcEntity.m_TeamId = teamId;
		}
		if (!fromDB && IsPlayerTeamID(teamId))
		{
			if (IsPlayerTempTeamID(teamId))
			{
				DeployTempTeamMember(teamId, npcId);
			}
			else if (m_DeployInfo.Count < MAX_DEPLOY_COUNT - 1)
			{
				DeployMember(npcId);
			}
		}
	}

	public void AddToPlayerMemeberScrInfos(long npcId, long teamId, bool popItemMsgBox = true)
	{
		if (!WorldManager.Instance.m_PlayerEntity.m_JoinTeamIdList.Contains(npcId))
		{
			WorldManager.Instance.m_PlayerEntity.m_JoinTeamIdList.Add(npcId);
		}
		if (!(WorldManager.Instance.GetEntity(npcId) is NpcEntity npcEntity))
		{
			return;
		}
		npcEntity.m_TeamId = teamId;
		if (IsPlayerTempTeamID(teamId))
		{
			npcEntity.isActive = true;
			if (!m_PlayerMemeberScrInfos.ContainsKey(npcId))
			{
				m_PlayerMemeberScrInfos.Add(npcId, new PlayerMemberSrcInfo(npcEntity.isActive, npcEntity.savePos));
			}
			return;
		}
		npcEntity.m_JingJieGraphMgr.RefreshNodeActiveByJingJieLevel();
		npcEntity.isActive = false;
		if (!m_PlayerMemeberScrInfos.ContainsKey(npcId))
		{
			m_PlayerMemeberScrInfos.Add(npcId, new PlayerMemberSrcInfo(npcEntity.isActive, npcEntity.savePos));
			MPEventArgs e = new MPEventArgs(MPETypes.TeamStateChange);
			e.Params.Add(true);
			e.Params.Add(false);
			MPEventManager.Instance.AddNewEventImmediately(e);
			ItemStorage itemStorage = WorldManager.Instance.m_PlayerEntity.m_itemStorage;
			List<Item> equipedItemList = npcEntity.m_itemStorage.GetEquipedItemList();
			for (int i = 0; i < equipedItemList.Count; i++)
			{
				equipedItemList[i].equipedNpcId = npcId;
				itemStorage.CreateAndAddByItemId(equipedItemList[i].GetItemPro().itemId, equipedItemList[i].GetOverlap(), popItemMsgBox).CreateData(equipedItemList[i]);
			}
			List<Item> allItemsAsItem = npcEntity.m_itemStorage.GetAllItemsAsItem(IncEqu: false);
			for (int j = 0; j < allItemsAsItem.Count; j++)
			{
				itemStorage.CreateAndAddByItemId(allItemsAsItem[j].GetItemPro().itemId, allItemsAsItem[j].GetOverlap(), popItemMsgBox);
			}
			if ((npcEntity.IsRandomNpc() || npcEntity.IsNotRandomNpcRandomSpellAndNoNpcFight()) && npcEntity.m_SpellManager.IsNoFightNpcFirstEnterPlayerTeam)
			{
				npcEntity.m_SpellManager.NoFightNpcFirstEnterPlayerTeam();
			}
			List<long> list = NpcFight.GetNpcSpell(npcEntity.m_NpcFight, SpellType.ST_ZHAOSHI);
			if (npcEntity.IsRandomNpc() || npcEntity.IsNotRandomNpcRandomSpellAndNoNpcFight())
			{
				list = npcEntity.m_SpellManager.GetNoFightNpcSpellId(SpellType.ST_ZHAOSHI);
			}
			List<long> list2 = NpcFight.GetNpcSpell(npcEntity.m_NpcFight, SpellType.ST_AOYI);
			if (npcEntity.IsRandomNpc() || npcEntity.IsNotRandomNpcRandomSpellAndNoNpcFight())
			{
				list2 = npcEntity.m_SpellManager.GetNoFightNpcSpellId(SpellType.ST_AOYI);
			}
			npcEntity.m_SpellManager.ClearEquipSpell();
			for (int k = 0; k < list.Count; k++)
			{
				npcEntity.m_SpellManager.LearnSpell(list[k]);
			}
			for (int l = 0; l < list2.Count; l++)
			{
				npcEntity.m_SpellManager.LearnSpell(list2[l]);
			}
			List<long> list3 = NpcFight.GetNpcSpell(npcEntity.m_NpcFight, SpellType.ST_GONGTI);
			if (npcEntity.IsRandomNpc() || npcEntity.IsNotRandomNpcRandomSpellAndNoNpcFight())
			{
				list3 = npcEntity.m_SpellManager.GetNoFightNpcSpellId(SpellType.ST_GONGTI);
			}
			if (list3.Count > 0)
			{
				npcEntity.m_SpellManager.LearnSpell(list3[0]);
			}
			if (Singleton<BuYeJingManager>.Instance.IsAuctionRobQuestNpc(npcEntity.guid))
			{
				Singleton<BuYeJingManager>.Instance.RemoveAuctionRobQuestNpc(npcEntity.guid);
			}
		}
		npcEntity.RefreshExtralAttr(isAdd: false);
		npcEntity.ChangeAttriByTeam(isAdd: true);
	}

	public void RemoveFromPlayerMemeberScrInfos(long npcId, bool popItemMsgBox = true)
	{
		if (!(WorldManager.Instance.GetEntity(npcId) is NpcEntity npcEntity))
		{
			return;
		}
		bool isActive = true;
		PlayerMemberSrcInfo value = null;
		if (m_PlayerMemeberScrInfos.TryGetValue(npcId, out value))
		{
			Vector3 vector = (npcEntity.savePos = new Vector3(value.srcPosx, value.srcPosy, value.srcPosz));
			if (npcEntity.m_UnitController != null)
			{
				npcEntity.m_UnitController.transform.position = vector;
				npcEntity.m_UnitController.BreakAnimatorMove();
				npcEntity.m_UnitController.StopAllMove();
				npcEntity.m_UnitController.SetPosition(vector, findFhy: false);
			}
			m_PlayerMemeberScrInfos.Remove(npcId);
			if (IsPlayerMailTempTeam(npcId))
			{
				npcEntity.isActive = value.isActive;
				return;
			}
			MPEventArgs e = new MPEventArgs(MPETypes.TeamStateChange);
			e.Params.Add(true);
			e.Params.Add(false);
			MPEventManager.Instance.AddNewEventImmediately(e);
			ItemStorage itemStorage = WorldManager.Instance.m_PlayerEntity.m_itemStorage;
			List<Item> equipedItemList = npcEntity.m_itemStorage.GetEquipedItemList();
			for (int i = 0; i < equipedItemList.Count; i++)
			{
				Item equipItemWithEquipedId = itemStorage.GetEquipItemWithEquipedId(equipedItemList[i]);
				if (equipItemWithEquipedId != null)
				{
					itemStorage.RemoveItem(equipItemWithEquipedId, equipItemWithEquipedId.GetOverlap(), popItemMsgBox);
				}
			}
			List<Item> allItemsAsItem = npcEntity.m_itemStorage.GetAllItemsAsItem(IncEqu: false);
			List<Item> list = new List<Item>();
			for (int j = 0; j < allItemsAsItem.Count; j++)
			{
				if (!itemStorage.RemoveItem(allItemsAsItem[j].GetItemPro().itemId, allItemsAsItem[j].GetOverlap(), popItemMsgBox))
				{
					list.Add(allItemsAsItem[j]);
				}
			}
			while (list.Count > 0)
			{
				npcEntity.m_itemStorage.RemoveItem(list[0], list[0].GetOverlap(), popItemMsgBox);
				list.RemoveAt(0);
			}
		}
		npcEntity.isActive = isActive;
		npcEntity.RefreshExtralAttr(isAdd: true);
		npcEntity.ChangeAttriByTeam(isAdd: false);
	}

	public int GetTeamMemberCount(int teamId)
	{
		int result = 0;
		if (m_TeamInfo.ContainsKey(teamId))
		{
			result = m_TeamInfo[teamId].Count;
		}
		return result;
	}

	public void RemoveTeamMember(long teamId, long npcId, bool fromDB = false)
	{
		if (m_TeamInfo.ContainsKey(teamId) && m_TeamInfo[teamId].Contains(npcId))
		{
			m_TeamInfo[teamId].Remove(npcId);
		}
		if (!fromDB)
		{
			if (IsPlayerTeamID(teamId))
			{
				for (int num = m_TeamMemberModifyList.Count - 1; num >= 0; num--)
				{
					if (m_TeamMemberModifyList[num].teamid == teamId && m_TeamMemberModifyList[num].npcid == npcId)
					{
						m_TeamMemberModifyList.RemoveAt(num);
					}
				}
			}
			else
			{
				m_TeamMemberModifyList.Add(new TeamMemberModify(teamId, npcId, isa: false));
			}
		}
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(npcId) as NpcEntity;
		if (npcEntity != null)
		{
			npcEntity.m_TeamId = 0L;
		}
		if (IsPlayerTeamID(teamId))
		{
			npcEntity?.FollowNpc(0L, follow: false);
			if (IsPlayerMailTempTeam(npcId))
			{
				UnDeployMember(npcId);
				RemoveFromPlayerMemeberScrInfos(npcId, popItemMsgBox: false);
			}
			else if (IsPlayerTempTeamID(teamId))
			{
				RemoveTempTeamMember(npcId);
			}
			else
			{
				UnDeployMember(npcId);
				RemoveFromPlayerMemeberScrInfos(npcId);
			}
		}
	}

	public bool HasTeamMember(long npcid)
	{
		foreach (KeyValuePair<long, List<long>> item in m_TeamInfo)
		{
			if ((item.Key == PLAYER_TEAM_ID || item.Key == PLAYER_PLOT_TEAM_ID || item.Key == PLAYER_TEMP_TEAM_ID || item.Key == PLAYER_TEMP_TEAM_MAIL) && item.Value.Contains(npcid))
			{
				return true;
			}
		}
		return false;
	}

	public void SetTeamInCombat(bool set)
	{
		foreach (KeyValuePair<long, List<long>> item in m_TeamInfo)
		{
			if (item.Key != PLAYER_TEAM_ID && item.Key != PLAYER_PLOT_TEAM_ID && item.Key != PLAYER_TEMP_TEAM_ID && item.Key != PLAYER_TEMP_TEAM_MAIL)
			{
				continue;
			}
			foreach (long item2 in item.Value)
			{
				NpcController npc = WorldManager.Instance.GetNpc(item2);
				if (npc != null)
				{
					if (set)
					{
						npc.EnterTeamFight();
					}
					else
					{
						npc.ExitTeamFight();
					}
				}
			}
		}
	}

	public List<long> GetAllPlayerTeam()
	{
		if (!m_TeamInfo.ContainsKey(PLAYER_TEAM_ID) && !m_TeamInfo.ContainsKey(PLAYER_PLOT_TEAM_ID) && !m_TeamInfo.ContainsKey(PLAYER_TEMP_TEAM_ID) && !m_TeamInfo.ContainsKey(PLAYER_TEMP_TEAM_MAIL))
		{
			return null;
		}
		List<long> list = new List<long>();
		if (m_TeamInfo.ContainsKey(PLAYER_PLOT_TEAM_ID))
		{
			list.AddRange(m_TeamInfo[PLAYER_PLOT_TEAM_ID]);
		}
		if (m_TeamInfo.ContainsKey(PLAYER_TEAM_ID))
		{
			list.AddRange(m_TeamInfo[PLAYER_TEAM_ID]);
		}
		if (m_TeamInfo.ContainsKey(PLAYER_TEMP_TEAM_ID))
		{
			list.AddRange(m_TeamInfo[PLAYER_TEMP_TEAM_ID]);
		}
		if (m_TeamInfo.ContainsKey(PLAYER_TEMP_TEAM_MAIL))
		{
			list.AddRange(m_TeamInfo[PLAYER_TEMP_TEAM_MAIL]);
		}
		if (list.Count > 0 && m_PlayerTempTeamInfo.Count > 0)
		{
			for (int i = 0; i < m_PlayerTempTeamInfo.Count; i++)
			{
				list.Remove(list[i]);
			}
		}
		return list;
	}

	public List<long> GetPlayerTeamById(int teamId)
	{
		if (m_TeamInfo.ContainsKey(teamId))
		{
			return m_TeamInfo[teamId];
		}
		return null;
	}

	private void CheckDeployMember(List<long> list)
	{
		for (int i = 0; i < m_TeamInfo[PLAYER_TEAM_ID].Count; i++)
		{
			long item = m_TeamInfo[PLAYER_TEAM_ID][i];
			if (!m_DeployInfo.Contains(item) && !list.Contains(item))
			{
				list.Add(item);
			}
		}
	}

	public void OnDeadNpc(long npcId)
	{
		CheckDeadNpc(npcId, PLAYER_TEAM_ID);
		CheckDeadNpc(npcId, PLAYER_PLOT_TEAM_ID);
		CheckDeadNpc(npcId, PLAYER_TEMP_TEAM_ID);
		CheckDeadNpc(npcId, PLAYER_TEMP_TEAM_MAIL);
	}

	private void CheckDeadNpc(long npcId, int teamId)
	{
		if (m_TeamInfo.ContainsKey(teamId) && m_TeamInfo[teamId].Contains(npcId))
		{
			RemoveTeamMember(teamId, npcId);
		}
	}

	public List<long> GetDeployMember()
	{
		return m_DeployInfo;
	}

	public bool IsInPlayerTeam(long npcId)
	{
		if ((m_TeamInfo.ContainsKey(PLAYER_TEAM_ID) && m_TeamInfo[PLAYER_TEAM_ID].Contains(npcId)) || IsInPlayerPlotTeam(npcId) || IsInPlayerTempTeam(npcId))
		{
			return true;
		}
		return false;
	}

	public bool IsInPlayerPlotTeam(long npcId)
	{
		if (m_TeamInfo.ContainsKey(PLAYER_PLOT_TEAM_ID) && m_TeamInfo[PLAYER_PLOT_TEAM_ID].Contains(npcId))
		{
			return true;
		}
		return false;
	}

	public bool IsInPlayerTempTeam(long npcId)
	{
		if ((m_TeamInfo.ContainsKey(PLAYER_TEMP_TEAM_ID) && m_TeamInfo[PLAYER_TEMP_TEAM_ID].Contains(npcId)) || IsInPlayerTempTeamMail(npcId))
		{
			return true;
		}
		return false;
	}

	public bool IsInPlayerTempTeamMail(long npcId)
	{
		if (m_TeamInfo.ContainsKey(PLAYER_TEMP_TEAM_MAIL) && m_TeamInfo[PLAYER_TEMP_TEAM_MAIL].Contains(npcId))
		{
			return true;
		}
		return false;
	}

	public bool IsPlayerTeamID(long teamId)
	{
		if (teamId != PLAYER_PLOT_TEAM_ID && teamId != PLAYER_TEAM_ID)
		{
			return IsPlayerTempTeamID(teamId);
		}
		return true;
	}

	public bool IsPlayerTempTeamID(long teamId)
	{
		if (teamId != PLAYER_TEMP_TEAM_ID)
		{
			return teamId == PLAYER_TEMP_TEAM_MAIL;
		}
		return true;
	}

	public bool IsInTeam(long npcid)
	{
		foreach (KeyValuePair<long, List<long>> item in m_TeamInfo)
		{
			foreach (long item2 in item.Value)
			{
				if (item2 == npcid)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool IsInDeployTeam(long npcid)
	{
		return m_DeployInfo.Contains(npcid);
	}

	private IEnumerator WaitSetFollow(long npcId)
	{
		yield return null;
		if (WorldManager.Instance.GetEntity(npcId) is NpcEntity npcEntity)
		{
			if (npcEntity.m_UnitController != null)
			{
				npcEntity.FollowNpc(1L);
				if (PlayerController.Instance.IsInSightCombat())
				{
					NpcController npcController = npcEntity.m_UnitController as NpcController;
					if (npcController != null)
					{
						npcController.EnterTeamFight();
					}
				}
			}
			else
			{
				while (npcEntity.m_UnitController == null || PlayerController.Instance == null)
				{
					yield return null;
				}
				npcEntity.savePos = PlayerController.Instance.transform.position;
				if (PlayerController.Instance != null && PlayerController.Instance.IsInSightCombat())
				{
					NpcController npcController2 = npcEntity.m_UnitController as NpcController;
					if (npcController2 != null)
					{
						npcController2.EnterTeamFight();
					}
				}
				npcEntity.FollowNpc(1L);
			}
		}
		if (m_CoroutineList.ContainsKey(npcId))
		{
			m_CoroutineList.Remove(npcId);
		}
	}

	public bool IsPlayerMemberDead(int npcId)
	{
		return m_DeadingPlayerMember.ContainsKey(npcId);
	}

	public void OnPlayerMemberDead(NpcController npcController)
	{
		if (npcController != null)
		{
			npcController.m_NpcEntity.SetDead(isDead: true);
			long guid = npcController.m_NpcEntity.guid;
			npcController.m_AnimationComponent.BreakPrimAnm();
			npcController.m_AnimationComponent.ClearPrimAnm();
			npcController.m_AnimationComponent.ClearSecondAnm();
			npcController.m_AnimationComponent.PlayAnim("dead");
			if (m_DeadingPlayerMember.ContainsKey(guid))
			{
				m_DeadingPlayerMember[guid] = Time.time + 2f;
			}
			else
			{
				m_DeadingPlayerMember.Add(guid, Time.time + 2f);
			}
		}
	}

	public int GetTeamIdBySectId(int sectId)
	{
		NpcTeamSect value = null;
		if (NpcTeamSect.mTemplateList.TryGetValue(sectId, out value))
		{
			return value.teamId;
		}
		return 0;
	}

	public void OnAddTempPlayerTeam(long _guid)
	{
		if (!m_PlayerTempTeamInfo.Contains(_guid))
		{
			m_PlayerTempTeamInfo.Add(_guid);
		}
		AddTeamMember(PLAYER_TEMP_TEAM_MAIL, _guid);
		DeployMember(_guid);
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(_guid) as NpcEntity;
		if (!m_PlayerMemeberScrInfos.ContainsKey(_guid))
		{
			m_PlayerMemeberScrInfos.Add(_guid, new PlayerMemberSrcInfo(npcEntity.isActive, npcEntity.savePos));
		}
	}

	public void RemovePlayerMailTempTeam(long _guid)
	{
		RemoveTeamMember(PLAYER_TEMP_TEAM_MAIL, _guid);
		m_PlayerTempTeamInfo.Remove(_guid);
	}

	public bool IsPlayerMemberDead(long npcId)
	{
		if (m_PlayerMemberDeadTime.ContainsKey(npcId) && (double)Time.time < m_PlayerMemberDeadTime[npcId] + 300.0)
		{
			return true;
		}
		return false;
	}

	public void DeployMember(long npcId, bool isButtonClick = false)
	{
		if (m_DeployInfo.Count - m_PlayerTempTeamInfo.Count >= MAX_DEPLOY_COUNT - 1)
		{
			if (isButtonClick)
			{
				HintUILayer.Instance.PopMsgBox(string.Format(LocalString.shangzhennum, MAX_DEPLOY_COUNT - 1));
			}
			return;
		}
		if (IsPlayerMemberDead(npcId))
		{
			HintUILayer.Instance.PopMsgBox(LocalString.matehurt);
			return;
		}
		if (!m_DeployInfo.Contains(npcId))
		{
			m_DeployInfo.Add(npcId);
			MPEventArgs e = new MPEventArgs(MPETypes.TeamStateChange);
			e.Params.Add(false);
			e.Params.Add(true);
			MPEventManager.Instance.AddNewEventImmediately(e);
		}
		UnitEntity entity = WorldManager.Instance.GetEntity(npcId);
		if (entity != null)
		{
			entity.isActive = true;
			entity.savePos = WorldManager.Instance.m_PlayerEntity.savePos;
		}
		if (m_CoroutineList.ContainsKey(npcId) && m_CoroutineList[npcId] != null)
		{
			AppGame.Instance.StopCoroutine(m_CoroutineList[npcId]);
			m_CoroutineList.Remove(npcId);
		}
		Coroutine value = AppGame.Instance.StartCoroutine(WaitSetFollow(npcId));
		if (m_CoroutineList.ContainsKey(npcId))
		{
			m_CoroutineList[npcId] = value;
		}
		else
		{
			m_CoroutineList.Add(npcId, value);
		}
		MPEventArgs args = new MPEventArgs(MPETypes.TeamMateChanged);
		MPEventManager.Instance.AddNewEvent(args);
	}

	public void UnDeployMember(long npcId)
	{
		if (m_CoroutineList.ContainsKey(npcId) && m_CoroutineList[npcId] != null)
		{
			AppGame.Instance.StopCoroutine(m_CoroutineList[npcId]);
		}
		if (m_DeployInfo.Contains(npcId))
		{
			m_DeployInfo.Remove(npcId);
			MPEventArgs e = new MPEventArgs(MPETypes.TeamStateChange);
			e.Params.Add(false);
			e.Params.Add(true);
			MPEventManager.Instance.AddNewEventImmediately(e);
		}
		UnitEntity entity = WorldManager.Instance.GetEntity(npcId);
		if (entity != null)
		{
			entity.isActive = false;
		}
		if (WorldManager.Instance.GetEntity(npcId) is NpcEntity npcEntity)
		{
			npcEntity.saveMoving = false;
			npcEntity.FollowNpc(0L, follow: false);
			NpcController npcController = npcEntity.m_UnitController as NpcController;
			if (npcController != null)
			{
				npcController.ExitTeamFight();
				npcController.StopAllMove();
				npcController.StopMove();
				npcController.FollowNpc(0L, follow: false);
				npcController.m_AnimationComponent?.PlayAnim("idle");
			}
			else
			{
				npcEntity.saveAnim = string.Empty;
			}
		}
		MPEventArgs args = new MPEventArgs(MPETypes.TeamMateChanged);
		MPEventManager.Instance.AddNewEvent(args);
	}

	public void DeployTempTeamMember(long teamId, long npcId)
	{
		if (!m_TempDeployInfo.Contains(npcId))
		{
			m_TempDeployInfo.Add(npcId);
		}
		if (WorldManager.Instance.GetEntity(npcId) is NpcEntity npcEntity)
		{
			npcEntity.isActive = true;
			npcEntity.savePos = WorldManager.Instance.m_PlayerEntity.savePos;
			npcEntity.m_TeamId = teamId;
		}
		if (m_CoroutineList.ContainsKey(npcId) && m_CoroutineList[npcId] != null)
		{
			AppGame.Instance.StopCoroutine(m_CoroutineList[npcId]);
			m_CoroutineList.Remove(npcId);
		}
		Coroutine value = AppGame.Instance.StartCoroutine(WaitSetFollow(npcId));
		if (m_CoroutineList.ContainsKey(npcId))
		{
			m_CoroutineList[npcId] = value;
		}
		else
		{
			m_CoroutineList.Add(npcId, value);
		}
	}

	public void RemoveTempTeamMember(long npcId)
	{
		if (m_TempDeployInfo.Contains(npcId))
		{
			if (m_CoroutineList.ContainsKey(npcId) && m_CoroutineList[npcId] != null)
			{
				AppGame.Instance.StopCoroutine(m_CoroutineList[npcId]);
			}
			m_TempDeployInfo.Remove(npcId);
			WorldManager.Instance.RemoveEntity(npcId);
		}
	}

	public void ManagedUpdate()
	{
		m_UpdateTime -= Time.deltaTime;
		if (m_UpdateTime < 0f)
		{
			m_UpdateTime = 30f;
			CheckPlayerTeam();
			CheckPlayerTeamId();
		}
		if (m_DeadingPlayerMember.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<long, double> item in m_DeadingPlayerMember)
		{
			if ((double)Time.time > item.Value)
			{
				long key = item.Key;
				NpcEntity npcEntity = WorldManager.Instance.GetEntity(key) as NpcEntity;
				UnDeployMember(key);
				npcEntity?.SetDead(isDead: false);
				if (!m_PlayerMemberDeadTime.ContainsKey(key))
				{
					m_PlayerMemberDeadTime.Add(key, Time.time);
				}
				else
				{
					m_PlayerMemberDeadTime[key] = Time.time;
				}
				m_DeadingPlayerMember.Remove(item.Key);
				break;
			}
		}
	}

	public void TemporaryTeam()
	{
	}

	public void CheckPlayerTeamId()
	{
		if (!(PlayerController.Instance != null))
		{
			return;
		}
		List<long> playerTeamById = GetPlayerTeamById(PLAYER_PLOT_TEAM_ID);
		if (playerTeamById != null)
		{
			for (int num = playerTeamById.Count - 1; num >= 0; num--)
			{
				if (WorldManager.Instance.GetEntity(playerTeamById[num]) is NpcEntity npcEntity)
				{
					npcEntity.m_TeamId = PLAYER_PLOT_TEAM_ID;
				}
				else
				{
					m_TeamInfo[PLAYER_PLOT_TEAM_ID].Remove(playerTeamById[num]);
				}
			}
		}
		playerTeamById = GetPlayerTeamById(PLAYER_TEAM_ID);
		if (playerTeamById == null)
		{
			return;
		}
		for (int num2 = playerTeamById.Count - 1; num2 >= 0; num2--)
		{
			if (WorldManager.Instance.GetEntity(playerTeamById[num2]) is NpcEntity npcEntity2)
			{
				npcEntity2.m_TeamId = PLAYER_TEAM_ID;
			}
			else
			{
				m_TeamInfo[PLAYER_TEAM_ID].Remove(playerTeamById[num2]);
			}
		}
	}

	public bool IsQuestTeamNpcShow(long npcId)
	{
		Dictionary<long, int> dictionary = new Dictionary<long, int>
		{
			{ 5L, 2005 },
			{ 21L, 2021 },
			{ 42L, 2042 },
			{ 53L, 2053 },
			{ 54L, 2054 },
			{ 57L, 2057 },
			{ 160078L, 132103 },
			{ 20454L, 132099 }
		};
		if (dictionary.ContainsKey(npcId))
		{
			int num = dictionary[npcId];
			if (WorldManager.Instance.FindEntity(num) is NpcEntity npcEntity)
			{
				return npcEntity.isActive;
			}
			return false;
		}
		return false;
	}

	public void CheckPlayerTeam()
	{
		if (!(PlayerController.Instance != null))
		{
			return;
		}
		Vector3 position = PlayerController.Instance.transform.position;
		NpcEntity npcEntity = null;
		for (int num = m_DeployInfo.Count - 1; num >= 0; num--)
		{
			if (WorldManager.Instance.GetEntity(m_DeployInfo[num]) is NpcEntity npcEntity2)
			{
				if (!IsQuestTeamNpcShow(npcEntity2.guid))
				{
					npcEntity2.isActive = true;
					if ((npcEntity2.savePos - position).sqrMagnitude > 900f)
					{
						npcEntity2.savePos = position;
					}
				}
			}
			else
			{
				m_DeployInfo.RemoveAt(num);
			}
		}
		for (int i = 0; i < m_TempDeployInfo.Count; i++)
		{
			if (WorldManager.Instance.GetEntity(m_TempDeployInfo[i]) is NpcEntity npcEntity3)
			{
				npcEntity3.isActive = true;
				if ((npcEntity3.savePos - position).sqrMagnitude > 900f)
				{
					npcEntity3.savePos = position;
				}
			}
		}
	}

	public void SetAllDeployPos()
	{
		if (!(PlayerController.Instance != null))
		{
			return;
		}
		Vector3 position = PlayerController.Instance.transform.position;
		NpcEntity npcEntity = null;
		for (int i = 0; i < m_DeployInfo.Count; i++)
		{
			if (WorldManager.Instance.GetEntity(m_DeployInfo[i]) is NpcEntity npcEntity2)
			{
				npcEntity2.isActive = true;
				if ((npcEntity2.savePos - position).sqrMagnitude > 300f)
				{
					npcEntity2.savePos = position;
				}
			}
		}
		for (int j = 0; j < m_TempDeployInfo.Count; j++)
		{
			if (WorldManager.Instance.GetEntity(m_TempDeployInfo[j]) is NpcEntity npcEntity3)
			{
				npcEntity3.isActive = true;
				if ((npcEntity3.savePos - position).sqrMagnitude > 300f)
				{
					npcEntity3.savePos = position;
				}
			}
		}
	}

	public void AddHostility(long team1, long team2, bool fromDB = false)
	{
		if (team1 != 0L && team2 != 0L && (!m_HostilityInfo.ContainsKey(team1) || !m_HostilityInfo[team1].Contains(team2)))
		{
			if (!fromDB)
			{
				m_HostilyModifyList.Add(new HostilyModify(team1, team2, isa: true));
			}
			AddToHostility(team1, team2);
			AddToHostility(team2, team1);
		}
	}

	public void RemoveAllHostilityByIndex(long team1)
	{
		if (m_HostilityInfo.ContainsKey(team1))
		{
			m_HostilityInfo[team1].Clear();
		}
	}

	public void RemoveHostility(long team1, long team2, bool fromDB = false)
	{
		if (!fromDB)
		{
			m_HostilyModifyList.Add(new HostilyModify(team1, team2, isa: false));
		}
		RemoveToHostility(team1, team2);
		RemoveToHostility(team2, team1);
	}

	public void AddNeutrality(int teamId, bool fromDB = false)
	{
		if (!fromDB)
		{
			m_NeutralityModifyList.Add(new NeutralityModify(teamId, isa: true));
		}
		if (!m_NeutralityInfo.Contains(teamId))
		{
			m_NeutralityInfo.Add(teamId);
		}
	}

	public void RemoveNeutrality(int teamId, bool fromDB = false)
	{
		if (!fromDB)
		{
			m_NeutralityModifyList.Add(new NeutralityModify(teamId, isa: false));
		}
		if (m_NeutralityInfo.Contains(teamId))
		{
			RemoveHostility(1L, teamId);
			m_NeutralityInfo.Remove(teamId);
		}
	}

	public void TurnNeutrality2Hostility(int teamId, bool fromDB = false)
	{
		if (!fromDB)
		{
			m_TurnNeutrality2HostilityModifyList.Add(new TuneNeutrality2HostilityModify(teamId, isa: true));
		}
		if (m_NeutralityInfo.Contains(teamId))
		{
			AddHostility(1L, teamId);
		}
	}

	public void TurnHostility2Neutrality(int teamId, bool fromDB = false)
	{
		if (!fromDB)
		{
			m_TurnNeutrality2HostilityModifyList.Add(new TuneNeutrality2HostilityModify(teamId, isa: false));
		}
		if (m_NeutralityInfo.Contains(teamId))
		{
			RemoveHostility(1L, teamId);
		}
	}

	public bool HostilityInfoContainsKey(int _key)
	{
		return m_HostilityInfo.ContainsKey(_key);
	}

	public bool IsHostility(long team1, long team2)
	{
		if (m_HostilityInfo.ContainsKey(team1) && m_HostilityInfo[team1].Contains(team2))
		{
			return true;
		}
		return false;
	}

	public bool IsFriend(long team1, long team2)
	{
		if (IsPlayerTeamID(team1) && IsPlayerTeamID(team2))
		{
			return true;
		}
		if (team1 == team2)
		{
			return true;
		}
		return false;
	}

	public void InitHostilyModifyList()
	{
	}

	public void Save(JsonWriterWrap data)
	{
		data.WritePropertyJson("m_TeamInfo", m_TeamInfo);
		if (m_NeutralityModifyList.Count > 0)
		{
			data.WritePropertyJson("m_NeutralityModifyList", m_NeutralityModifyList);
		}
		if (m_TurnNeutrality2HostilityModifyList.Count > 0)
		{
			data.WritePropertyJson("m_TuneNeutrality2HostilityModifyList", m_TurnNeutrality2HostilityModifyList);
		}
		if (m_PlayerMemeberScrInfos.Count > 0)
		{
			data.WritePropertyJson("m_PlayerMemeberScrInfos", m_PlayerMemeberScrInfos);
		}
		if (m_DeployInfo.Count > 0)
		{
			data.WritePropertyJson("m_DeployInfo", m_DeployInfo);
		}
		if (m_TempDeployInfo.Count > 0)
		{
			data.WritePropertyJson("m_TempDeployInfo", m_TempDeployInfo);
		}
		InitHostilyModifyList();
	}

	public void Load(JsonData data)
	{
		if (data.Keys.Contains("m_TeamMemberModifyList"))
		{
			m_TeamMemberModifyList = JsonMapper.ToObject<List<TeamMemberModify>>(data["m_TeamMemberModifyList"].ToString());
		}
		if (data.Keys.Contains("m_TeamInfo"))
		{
			m_TeamInfo = JsonMapper.ToObject<Dictionary<long, List<long>>>(data["m_TeamInfo"].ToString());
		}
		if (data.Keys.Contains("m_NeutralityModifyList"))
		{
			m_NeutralityModifyList = JsonMapper.ToObject<List<NeutralityModify>>(data["m_NeutralityModifyList"].ToString());
		}
		if (data.Keys.Contains("m_TuneNeutrality2HostilityModifyList"))
		{
			m_TurnNeutrality2HostilityModifyList = JsonMapper.ToObject<List<TuneNeutrality2HostilityModify>>(data["m_TuneNeutrality2HostilityModifyList"].ToString());
		}
		if (data.Keys.Contains("m_PlayerMemeberScrInfos"))
		{
			m_PlayerMemeberScrInfos = JsonMapper.ToObject<Dictionary<long, PlayerMemberSrcInfo>>(data["m_PlayerMemeberScrInfos"].ToString());
		}
		if (data.Keys.Contains("m_DeployInfo"))
		{
			m_DeployInfo = JsonMapper.ToObject<List<long>>(data["m_DeployInfo"].ToString());
		}
		if (data.Keys.Contains("m_TempDeployInfo"))
		{
			m_TempDeployInfo = JsonMapper.ToObject<List<long>>(data["m_TempDeployInfo"].ToString());
		}
		bool flag = true;
		while (flag)
		{
			TeamMemberModify teamMemberModify = null;
			for (int num = m_TeamMemberModifyList.Count - 1; num >= 0; num--)
			{
				if (IsPlayerTeamID(m_TeamMemberModifyList[num].teamid) && !m_TeamMemberModifyList[num].isAdd)
				{
					teamMemberModify = m_TeamMemberModifyList[num];
					for (int num2 = num - 1; num2 >= 0; num2--)
					{
						if (m_TeamMemberModifyList[num2].teamid == teamMemberModify.teamid && m_TeamMemberModifyList[num2].npcid == teamMemberModify.npcid)
						{
							m_TeamMemberModifyList.Remove(m_TeamMemberModifyList[num2]);
						}
					}
					break;
				}
			}
			if (teamMemberModify == null)
			{
				flag = false;
			}
			else
			{
				m_TeamMemberModifyList.Remove(teamMemberModify);
			}
		}
		for (int i = 0; i < m_TeamMemberModifyList.Count; i++)
		{
			if (m_TeamMemberModifyList[i].isAdd)
			{
				AddTeamMember(m_TeamMemberModifyList[i].teamid, m_TeamMemberModifyList[i].npcid, fromDB: true);
			}
			else
			{
				RemoveTeamMember(m_TeamMemberModifyList[i].teamid, m_TeamMemberModifyList[i].npcid, fromDB: true);
			}
		}
		for (int j = 0; j < m_HostilyModifyList.Count; j++)
		{
			if (m_HostilyModifyList[j].isAdd)
			{
				AddHostility(m_HostilyModifyList[j].teamid1, m_HostilyModifyList[j].teamid2, fromDB: true);
			}
			else
			{
				AddHostility(m_HostilyModifyList[j].teamid1, m_HostilyModifyList[j].teamid2, fromDB: true);
			}
		}
		for (int k = 0; k < m_NeutralityModifyList.Count; k++)
		{
			if (m_NeutralityModifyList[k].isAdd)
			{
				AddNeutrality(m_NeutralityModifyList[k].teamid, fromDB: true);
			}
			else
			{
				RemoveNeutrality(m_NeutralityModifyList[k].teamid, fromDB: true);
			}
		}
		for (int l = 0; l < m_TurnNeutrality2HostilityModifyList.Count; l++)
		{
			if (m_TurnNeutrality2HostilityModifyList[l].isAdd)
			{
				TurnNeutrality2Hostility(m_TurnNeutrality2HostilityModifyList[l].teamid, fromDB: true);
			}
			else
			{
				TurnHostility2Neutrality(m_TurnNeutrality2HostilityModifyList[l].teamid, fromDB: true);
			}
		}
		InitTeamId();
	}

	public void InitTeamId()
	{
		foreach (KeyValuePair<long, List<long>> item in m_TeamInfo)
		{
			foreach (long item2 in item.Value)
			{
				if (WorldManager.Instance.GetEntity(item2) is NpcEntity npcEntity)
				{
					if (IsPlayerTeamID(item.Key) && IsInPlayerTeam(item2) && npcEntity.needRandomRefresh)
					{
						npcEntity.needRandomRefresh = false;
					}
					if (item.Key == PLAYER_TEMP_TEAM_MAIL && !m_PlayerTempTeamInfo.Contains(item2))
					{
						m_PlayerTempTeamInfo.Add(item2);
					}
					npcEntity.m_TeamId = item.Key;
				}
			}
		}
	}

	public void AddToHostility(long team1, long team2)
	{
		if (m_HostilityInfo.ContainsKey(team1))
		{
			if (!m_HostilityInfo[team1].Contains(team2))
			{
				m_HostilityInfo[team1].Add(team2);
			}
		}
		else
		{
			m_HostilityInfo.Add(team1, new List<long>());
			m_HostilityInfo[team1].Add(team2);
		}
	}

	public void RemoveToHostility(long team1, long team2)
	{
		if (m_HostilityInfo.ContainsKey(team1) && m_HostilityInfo[team1].Contains(team2))
		{
			m_HostilityInfo[team1].Remove(team2);
		}
	}

	public bool IsPlayerTeamInCombat()
	{
		if (WorldManager.Instance.m_PlayerEntity.m_UnitController.IsInSightCombat())
		{
			return true;
		}
		NpcEntity npcEntity = null;
		for (int i = 0; i < m_DeployInfo.Count; i++)
		{
			if (WorldManager.Instance.GetEntity(m_DeployInfo[i]) is NpcEntity npcEntity2 && !(npcEntity2.m_UnitController == null) && npcEntity2.m_UnitController.IsInSightCombat())
			{
				return true;
			}
		}
		for (int j = 0; j < m_TempDeployInfo.Count; j++)
		{
			if (WorldManager.Instance.GetEntity(m_TempDeployInfo[j]) is NpcEntity npcEntity3 && !(npcEntity3.m_UnitController == null) && npcEntity3.m_UnitController.IsInSightCombat())
			{
				return true;
			}
		}
		return false;
	}
}
