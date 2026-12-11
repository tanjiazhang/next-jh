using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using UnityEngine;

namespace SweetPotato.YunBiao;

public class BiaoTeamManager
{
	private BiaoState m_State;

	private long m_Holder;

	private UnitController m_HolderCon;

	private NpcEntity m_HolderEntity;

	private BiaoTeamInfo m_BiaoShi;

	private BiaoTeamInfo m_JieFei;

	private NpcController m_BiaoShiLeader;

	private NpcController m_JieFeiLeader;

	private int m_PlayerTeam;

	private bool m_IsInteract;

	private bool m_IsStartDestroy;

	private double m_DestroyTime;

	private float m_PlayerDistance;

	private double time_DuiZhi;

	private Coroutine co_Battle;

	public bool IsPlayerInteract { get; private set; }

	public bool IsDuiZhi => m_State == BiaoState.对峙;

	public bool IsBattle => m_State == BiaoState.战斗;

	public bool IsBattleOver => m_State == BiaoState.战斗结束;

	public int PlayerTeam => m_PlayerTeam;

	private PlayerController m_PlayerCon => PlayerController.Instance;

	public BiaoTeamManager(long guid)
	{
		m_Holder = guid;
	}

	public void ManagedUpdate()
	{
		if (m_IsInteract || (m_BiaoShi == null && m_JieFei == null))
		{
			return;
		}
		if (m_HolderEntity == null)
		{
			m_HolderEntity = WorldManager.Instance.GetEntity(m_Holder) as NpcEntity;
		}
		if (m_HolderEntity == null && !m_IsStartDestroy)
		{
			StartOrStopDestory(isDestory: true);
		}
		if (m_HolderEntity.m_UnitController == null && !m_IsStartDestroy)
		{
			StartOrStopDestory(isDestory: true);
		}
		if (m_IsStartDestroy && (double)AppGame.Instance.GetRealGamePassTime() > m_DestroyTime)
		{
			ClearTeam();
			if (m_HolderCon != null)
			{
				(m_HolderCon as NpcController).m_AutomatAIScript.JumpState("Entry");
			}
			return;
		}
		if (m_HolderCon == null)
		{
			m_HolderCon = (WorldManager.Instance.GetEntity(m_Holder) as NpcEntity).m_UnitController;
		}
		if (!(m_HolderCon == null) && !(m_PlayerCon == null) && m_State != BiaoState.None)
		{
			m_PlayerDistance = (m_HolderCon.Position - m_PlayerCon.Position).sqrMagnitude;
			if (m_PlayerDistance < (float)m_HolderEntity.m_LoadDis)
			{
				StartOrStopDestory(isDestory: false);
			}
			else if (!m_IsStartDestroy)
			{
				StartOrStopDestory(isDestory: true);
			}
			if (m_BiaoShiLeader == null)
			{
				m_BiaoShiLeader = GetTeamLeader(1);
			}
			if (m_JieFeiLeader == null)
			{
				m_JieFeiLeader = GetTeamLeader(2);
			}
			UpdateState();
		}
	}

	private void StartOrStopDestory(bool isDestory)
	{
		m_IsStartDestroy = isDestory;
		if (isDestory)
		{
			m_DestroyTime = AppGame.Instance.GetRealGamePassTime() + 10f;
		}
	}

	private void UpdateState()
	{
		switch (m_State)
		{
		case BiaoState.运镖:
			if (m_BiaoShiLeader == null)
			{
				break;
			}
			m_BiaoShiLeader.AutoFindWay(m_HolderCon.Position, 0.1f, 0.8f, null, STATE_ID.ACTION_STATE_WALK);
			FollowLeader(1, 0.8f, STATE_ID.ACTION_STATE_WALK);
			if (!(m_JieFeiLeader == null))
			{
				m_JieFeiLeader.AutoFindWay(m_BiaoShiLeader.Position, 0.1f, 3f);
				FollowLeader(2, 3f);
				if (Vector3.Distance(m_BiaoShiLeader.Position, m_JieFeiLeader.Position) < BiaoBasicInfo.distance_DuiZhi)
				{
					DuiZhi();
				}
			}
			break;
		case BiaoState.对峙:
			if ((double)AppGame.Instance.GetRealGamePassTime() > time_DuiZhi || m_PlayerTeam != 0)
			{
				EnterFight();
			}
			break;
		case BiaoState.战斗:
			if (m_PlayerTeam != 0 && co_Battle == null)
			{
				co_Battle = AppGame.Instance.StartCoroutine(PlayerInFight());
			}
			break;
		case BiaoState.战斗结束:
		case BiaoState.结束:
			break;
		}
	}

	public void CreateTeam(int teamType)
	{
		if ((teamType == 1 && m_BiaoShi != null) || (teamType == 2 && m_JieFei != null))
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError($"{m_Holder}创建的队伍类型{teamType}已经存在，若要创建需要先执行清空操作");
			}
			return;
		}
		UnitController holderCon = WorldManager.Instance.GetNpc(m_Holder);
		if (WorldManager.Instance.IsPlayer(m_Holder))
		{
			holderCon = WorldManager.Instance.m_PlayerEntity.m_UnitController;
		}
		if (holderCon == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError($"{m_Holder}没有控制器");
			}
			return;
		}
		if (teamType == 2 && m_BiaoShi == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError($"{m_Holder}下的押镖队伍为空，无法创建劫镖队伍");
			}
			return;
		}
		long num = -1L;
		if (teamType == 1)
		{
			num = WayPoint.GetClosestPointIndex(holderCon.Position);
		}
		else
		{
			List<Vector3> randomPoint = WayPoint.GetRandomPoint(holderCon.Position, 10, BiaoBasicInfo.range_JieBiaoTeam);
			float num2 = 0f;
			Vector3 srcPoint = randomPoint[0];
			for (int i = 0; i < randomPoint.Count; i++)
			{
				float num3 = Vector3.Distance(holderCon.Position, randomPoint[i]);
				if (num3 > num2)
				{
					num2 = num3;
					srcPoint = randomPoint[i];
				}
			}
			num = WayPoint.GetClosestPointIndex(srcPoint);
		}
		if (num == -1)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError($"找不到{m_Holder}附近的waypoint点，无法生成Npc");
			}
			return;
		}
		Vector3 vector = Vector3.zero;
		if (WayPoint.mTemplateList.TryGetValue(num, out var value))
		{
			vector = value.position;
		}
		List<SpawnPointPrototype> list = (from e in SpawnPointPrototype.mTemplateList
			where e.Value.id >= 72000 && e.Value.id < 80000 && e.Value.isActive == 1
			where Vector3.Distance(holderCon.Position, new Vector3(e.Value.x, e.Value.y, e.Value.z)) > 50f
			select e.Value).ToList();
		if (list.Count <= 0)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError($"{m_Holder}附近没有合适的spawnpoint刷出运镖劫镖相关npc");
			}
			return;
		}
		BiaoBasicInfo biaoBasicInfo = null;
		biaoBasicInfo = ((teamType != 1) ? BiaoBasicInfo.jieFeiList[Random.Range(0, BiaoBasicInfo.jieFeiList.Count)] : BiaoBasicInfo.biaoShiList[Random.Range(0, BiaoBasicInfo.biaoShiList.Count)]);
		BiaoTeamInfo biaoTeamInfo = new BiaoTeamInfo();
		long num4 = RandomNpcManager.Instance.SingleRefresh(list[Random.Range(0, list.Count)].id, needUpdateOnce: true, biaoBasicInfo.leaderId);
		long guid = RandomNpcManager.Instance.GetNpcGuidListFirst(num4);
		if (!(WorldManager.Instance.GetEntity(guid) is NpcEntity npcEntity))
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError(string.Format("{0}中{1}队伍的头领创建失败，队伍创建失败", m_Holder, (teamType == 1) ? "镖师" : "劫匪"));
			}
			return;
		}
		if (teamType == 2 && !(WorldManager.Instance.GetEntity(m_BiaoShi.mainNpc) is NpcEntity))
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError($"{m_Holder}创建劫匪队伍时镖师队伍已经不存在，队伍创建失败");
			}
			return;
		}
		npcEntity.savePos = new Vector3(vector.x + Random.Range(-1f, 1f), vector.y, vector.z + Random.Range(-1f, 1f));
		npcEntity.biaoGroupId = m_Holder;
		npcEntity.m_CanInteract = false;
		RandomNpcManager.Instance.RemoveSpawnPointEntity(num4);
		biaoTeamInfo.npcList.Add(npcEntity.guid);
		biaoTeamInfo.mainNpc = npcEntity.guid;
		TeamManager.Instance.AddTeamMember(biaoTeamInfo.mainNpc, npcEntity.guid);
		for (int num5 = 0; num5 < biaoBasicInfo.memberCount; num5++)
		{
			num4 = RandomNpcManager.Instance.SingleRefresh(list[Random.Range(0, list.Count)].id, needUpdateOnce: true, biaoBasicInfo.memberId);
			guid = RandomNpcManager.Instance.GetNpcGuidListFirst(num4);
			if (!(WorldManager.Instance.GetEntity(guid) is NpcEntity npcEntity2))
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError($"{m_Holder}中模板为{biaoBasicInfo.memberId}的劫镖运镖Npc创建失败");
				}
				return;
			}
			npcEntity2.savePos = new Vector3(vector.x + Random.Range(-1f, 1f), vector.y, vector.z + Random.Range(-1f, 1f));
			npcEntity2.biaoGroupId = m_Holder;
			RandomNpcManager.Instance.RemoveSpawnPointEntity(num4);
			biaoTeamInfo.npcList.Add(npcEntity2.guid);
			npcEntity2.m_FollowNpcId = biaoTeamInfo.mainNpc;
			npcEntity2.m_Following = true;
			npcEntity2.m_CanInteract = false;
			TeamManager.Instance.AddTeamMember(biaoTeamInfo.mainNpc, npcEntity2.guid);
		}
		if (teamType == 1)
		{
			m_BiaoShi = biaoTeamInfo;
			m_State = BiaoState.运镖;
		}
		else
		{
			m_JieFei = biaoTeamInfo;
		}
	}

	private void FollowLeader(int teamType, float speed, STATE_ID state = STATE_ID.ACTION_STATE_RUN)
	{
		NpcController npcController = ((teamType == 1) ? m_BiaoShiLeader : m_JieFeiLeader);
		if (!(npcController != null))
		{
			return;
		}
		BiaoTeamInfo biaoTeamInfo = ((teamType == 1) ? m_BiaoShi : m_JieFei);
		NpcController npcController2 = null;
		int num = 0;
		Vector3 zero = Vector3.zero;
		Vector3 zero2 = Vector3.zero;
		for (int i = 1; i < biaoTeamInfo.npcList.Count; i++)
		{
			npcController2 = WorldManager.Instance.GetNpc(biaoTeamInfo.npcList[i]);
			if (npcController2 == null)
			{
				if (WorldManager.Instance.GetEntity(biaoTeamInfo.npcList[i]) is NpcEntity npcEntity && npcEntity != npcController.m_entity)
				{
					npcEntity.FollowNpc(npcController.guid);
				}
			}
			else if (npcController2 != npcController && !npcController2.m_Entity.IsDead())
			{
				zero = BiaoBasicInfo.queuePos[num];
				zero = npcController.Position + npcController.transform.right * zero.x + npcController.transform.forward * zero.z;
				num++;
				zero2 = zero - npcController2.Position;
				if (zero2.y < 0.5f)
				{
					zero2.y = 0f;
				}
				npcController2.FollowNpc(npcController.guid, follow: false);
				if (zero2.magnitude > 1.5f)
				{
					speed *= 1.2f;
				}
				if (zero2.magnitude > 0.8f)
				{
					npcController2.AutoFindWay(zero, 0.1f, speed, null, state);
				}
			}
		}
	}

	public void ClearTeam()
	{
		ResetData();
		NpcEntity npcEntity = null;
		if (m_BiaoShi != null)
		{
			foreach (long npc in m_BiaoShi.npcList)
			{
				int num = (int)npc;
				if (WorldManager.Instance.GetEntity(num) is NpcEntity npcEntity2)
				{
					npcEntity2.biaoGroupId = 0L;
					WorldManager.Instance.RemoveEntity(num);
				}
			}
			TeamManager.Instance.RemoveHostility(m_BiaoShi.mainNpc, 1L);
		}
		if (m_JieFei != null)
		{
			foreach (long npc2 in m_JieFei.npcList)
			{
				int num2 = (int)npc2;
				if (WorldManager.Instance.GetEntity(num2) is NpcEntity npcEntity3)
				{
					npcEntity3.biaoGroupId = 0L;
					WorldManager.Instance.RemoveEntity(num2);
				}
			}
			TeamManager.Instance.RemoveHostility(m_JieFei.mainNpc, 1L);
		}
		if (Singleton<YunBiaoManager>.Instance.interactNpc == m_Holder)
		{
			Singleton<YunBiaoManager>.Instance.interactNpc = 0L;
		}
		PauseOrContinueMove(isPause: false);
	}

	private void ResetData()
	{
		m_State = BiaoState.None;
		m_PlayerTeam = 0;
		m_IsInteract = false;
		IsPlayerInteract = false;
		m_BiaoShiLeader = null;
		m_JieFeiLeader = null;
		if (co_Battle != null)
		{
			AppGame.Instance.StopCoroutine(co_Battle);
			co_Battle = null;
		}
	}

	private void DuiZhi()
	{
		PauseOrContinueMove(isPause: true);
		Vector3 pos = (m_BiaoShiLeader.Position + m_JieFeiLeader.Position) / 2f;
		m_HolderCon.SetPosition(pos, findFhy: true, savePos: true);
		NpcController npcController = null;
		foreach (long npc in m_BiaoShi.npcList)
		{
			int num = (int)npc;
			npcController = WorldManager.Instance.GetNpc(num);
			if (!(npcController == null))
			{
				NpcDuiZhi(npcController, m_JieFeiLeader);
			}
		}
		foreach (long npc2 in m_JieFei.npcList)
		{
			int num2 = (int)npc2;
			npcController = WorldManager.Instance.GetNpc(num2);
			if (!(npcController == null))
			{
				NpcDuiZhi(npcController, m_BiaoShiLeader);
			}
		}
		time_DuiZhi = AppGame.Instance.GetRealGamePassTime() + BiaoBasicInfo.time_DuiZhi;
		m_State = BiaoState.对峙;
	}

	private void NpcDuiZhi(NpcController npcCon, NpcController lookTarget)
	{
		npcCon.StopAllMove();
		npcCon.FollowNpc(0L, follow: false);
		npcCon.LookAtTarget(lookTarget);
		npcCon.m_AnimationComponent.EnterState(STATE_ID.ACTION_STATE_COMBATIDLE);
		npcCon.m_AnimationComponent.BreakPrimAnm();
		npcCon.m_AnimationComponent.PlayAnim(npcCon.GetCombatIdleAnim());
	}

	private NpcController GetTeamLeader(int teamType)
	{
		BiaoTeamInfo biaoTeamInfo = ((teamType == 1) ? m_BiaoShi : m_JieFei);
		if (biaoTeamInfo == null)
		{
			return null;
		}
		if (!(WorldManager.Instance.GetEntity(biaoTeamInfo.mainNpc) is NpcEntity npcEntity) || npcEntity.IsDead())
		{
			for (int i = 1; i < biaoTeamInfo.npcList.Count; i++)
			{
				if (WorldManager.Instance.GetEntity(biaoTeamInfo.npcList[i]) is NpcEntity npcEntity2 && !npcEntity2.IsDead() && !(npcEntity2.m_UnitController == null))
				{
					return npcEntity2.m_UnitController as NpcController;
				}
			}
			return null;
		}
		if (npcEntity.m_UnitController == null)
		{
			return null;
		}
		return npcEntity.m_UnitController as NpcController;
	}

	private void PauseOrContinueMove(bool isPause)
	{
		if (m_HolderCon != null)
		{
			m_HolderCon.PauseOrContinueMoveBiaoPoint(isPause);
		}
		if (isPause)
		{
			if (m_BiaoShiLeader != null)
			{
				m_BiaoShiLeader.FollowNpc(0L, follow: false);
				m_BiaoShiLeader.StopAllMove();
			}
			if (m_JieFeiLeader != null)
			{
				m_JieFeiLeader.StopAllMove();
			}
		}
	}

	public void OnPlayerInteract()
	{
		PauseOrContinueMove(isPause: true);
		m_IsInteract = true;
	}

	public void PlayerInteract(int teamId)
	{
		m_PlayerTeam = teamId;
		switch (m_State)
		{
		case BiaoState.运镖:
			PauseOrContinueMove(isPause: false);
			break;
		case BiaoState.对峙:
			EnterFight();
			IsPlayerInteract = true;
			Singleton<YunBiaoManager>.Instance.interactNpc = 0L;
			break;
		}
		m_IsInteract = false;
	}

	private void EnterFight()
	{
		if (m_PlayerTeam == -1)
		{
			TeamManager.Instance.AddHostility(1L, m_BiaoShi.mainNpc);
			if (m_JieFei != null)
			{
				TeamManager.Instance.AddHostility(1L, m_JieFei.mainNpc);
			}
		}
		else if (m_PlayerTeam == 0)
		{
			TeamManager.Instance.AddHostility(m_BiaoShi.mainNpc, m_JieFei.mainNpc);
		}
		else if (m_PlayerTeam == 1)
		{
			TeamManager.Instance.AddHostility(1L, m_JieFei.mainNpc);
		}
		else if (m_PlayerTeam == 2)
		{
			TeamManager.Instance.AddHostility(1L, m_BiaoShi.mainNpc);
		}
		NpcEntity npcEntity = null;
		foreach (long npc in m_BiaoShi.npcList)
		{
			int num = (int)npc;
			if (WorldManager.Instance.GetEntity(num) is NpcEntity npcEntity2 && !npcEntity2.IsDead())
			{
				npcEntity2.SetCanBeKill();
			}
		}
		if (m_JieFei != null)
		{
			foreach (long npc2 in m_JieFei.npcList)
			{
				int num2 = (int)npc2;
				if (WorldManager.Instance.GetEntity(num2) is NpcEntity npcEntity3 && !npcEntity3.IsDead())
				{
					npcEntity3.SetCanBeKill();
				}
			}
			TeamManager.Instance.AddHostility(m_BiaoShi.mainNpc, m_JieFei.mainNpc);
		}
		m_State = BiaoState.战斗;
	}

	private IEnumerator PlayerInFight()
	{
		List<long> enemyList = new List<long>();
		if (m_PlayerTeam == -1)
		{
			enemyList.AddRange(m_BiaoShi.npcList);
			if (m_JieFei != null)
			{
				enemyList.AddRange(m_JieFei.npcList);
			}
		}
		else if (m_PlayerTeam == 1)
		{
			enemyList.AddRange(m_JieFei.npcList);
		}
		else if (m_PlayerTeam == 2)
		{
			enemyList.AddRange(m_BiaoShi.npcList);
		}
		bool isAttackPlayer = true;
		while (isAttackPlayer && !(m_HolderCon == null))
		{
			isAttackPlayer = false;
			foreach (long item in enemyList)
			{
				int num = (int)item;
				NpcController npc = WorldManager.Instance.GetNpc(num);
				if (npc != null && !npc.m_Entity.IsDead() && npc.m_IsInCombat && npc.GetAttackTargetController() == m_PlayerCon)
				{
					isAttackPlayer = true;
					break;
				}
			}
			if (!isAttackPlayer && Vector3.Distance(m_HolderCon.Position, m_PlayerCon.Position) < 15f)
			{
				isAttackPlayer = true;
			}
			if (isAttackPlayer)
			{
				yield return new WaitForEndOfFrame();
			}
		}
		if (m_State == BiaoState.战斗)
		{
			PlayerLeaveFight();
			m_PlayerTeam = 0;
			if (IsTeamAllDead(1) || IsTeamAllDead(2))
			{
				OnBattleOver();
			}
		}
	}

	private void PlayerLeaveFight()
	{
		if (m_PlayerTeam == 0)
		{
			return;
		}
		NpcController npcController = null;
		if (TeamManager.Instance.IsHostility(1L, m_BiaoShi.mainNpc))
		{
			TeamManager.Instance.RemoveHostility(1L, m_BiaoShi.mainNpc);
			foreach (long npc in m_BiaoShi.npcList)
			{
				int num = (int)npc;
				npcController = WorldManager.Instance.GetNpc(num);
				if (!(npcController == null) && !npcController.m_Entity.IsDead())
				{
					npcController.m_UnitHead.ShowName(mbShow: true);
				}
			}
		}
		if (m_JieFei == null || !TeamManager.Instance.IsHostility(1L, m_JieFei.mainNpc))
		{
			return;
		}
		TeamManager.Instance.RemoveHostility(1L, m_JieFei.mainNpc);
		foreach (long npc2 in m_JieFei.npcList)
		{
			int num2 = (int)npc2;
			npcController = WorldManager.Instance.GetNpc(num2);
			if (!(npcController == null) && !npcController.m_Entity.IsDead())
			{
				npcController.m_UnitHead.ShowName(mbShow: true);
			}
		}
	}

	public void OnNpcDead(long teamId)
	{
		int num = ((teamId == m_BiaoShi.mainNpc) ? 1 : 2);
		if ((m_PlayerTeam == -1 && IsTeamAllDead(1) && IsTeamAllDead(2)) || (m_PlayerTeam == 0 && IsTeamAllDead(num)) || (m_PlayerTeam == 1 && num == 2 && IsTeamAllDead(2)) || (m_PlayerTeam == 2 && num == 1 && IsTeamAllDead(1)))
		{
			OnBattleOver();
		}
	}

	private bool IsTeamAllDead(int teamType)
	{
		BiaoTeamInfo biaoTeamInfo = ((teamType == 1) ? m_BiaoShi : m_JieFei);
		if (biaoTeamInfo != null)
		{
			NpcEntity npcEntity = null;
			foreach (long npc in biaoTeamInfo.npcList)
			{
				int num = (int)npc;
				if (WorldManager.Instance.GetEntity(num) is NpcEntity npcEntity2 && !npcEntity2.IsDead())
				{
					return false;
				}
			}
		}
		return true;
	}

	public bool IsTeamAlive(int teamType)
	{
		return !IsTeamAllDead(teamType);
	}

	private void OnBattleOver()
	{
		if (co_Battle != null)
		{
			AppGame.Instance.StopCoroutine(co_Battle);
			co_Battle = null;
		}
		m_State = BiaoState.战斗结束;
		PauseOrContinueMove(isPause: false);
		PlayerLeaveFight();
	}
}
