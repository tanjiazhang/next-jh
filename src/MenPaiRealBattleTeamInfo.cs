using System.Collections.Generic;
using SweetPotato;
using UnityEngine;

public class MenPaiRealBattleTeamInfo
{
	public static Vector3 BATTLE_POS;

	private static int LIMIT_COUNT = 5;

	private bool m_IsBattleBegin;

	private int m_MainMenPaiId;

	private List<long> m_NpcList = new List<long>();

	private float m_AngleY;

	private Vector3 m_CenterPoint;

	private int m_NpcIndex;

	private int m_PointIndex;

	private List<NpcEntity> m_AliveNpcList = new List<NpcEntity>();

	public bool IsPlayerShiLi => m_MainMenPaiId == MenPaiWarManager.PLAYER_MENPAI;

	public int RemainCount => m_AliveNpcList.Count + m_NpcList.Count - m_NpcIndex;

	public int TotalCount => m_NpcList.Count;

	private bool AllCreate => m_NpcIndex >= m_NpcList.Count;

	private float DirectionY => m_AngleY - 90f;

	private bool CanCreate => m_AliveNpcList.Count < LIMIT_COUNT;

	public MenPaiRealBattleTeamInfo(int mainMenPaiId, List<long> allNpcList, float angleY)
	{
		m_MainMenPaiId = mainMenPaiId;
		m_NpcList = allNpcList;
		m_AngleY = angleY;
		m_CenterPoint = Tools.PolarCoordinates(BATTLE_POS, m_AngleY, 5f);
		m_NpcIndex = (m_PointIndex = 0);
		SortByJingJie();
	}

	private void SortByJingJie(bool isAscending = true)
	{
		if (m_NpcList != null && m_NpcList.Count >= 1)
		{
			m_NpcList.Sort(delegate(long a, long b)
			{
				NpcEntity npcEntity = WorldManager.Instance.GetEntity(a) as NpcEntity;
				NpcEntity npcEntity2 = WorldManager.Instance.GetEntity(b) as NpcEntity;
				int value = npcEntity?.jingjieGangLevel ?? 0;
				int value2 = npcEntity2?.jingjieGangLevel ?? 0;
				return (!isAscending) ? value2.CompareTo(value) : value.CompareTo(value2);
			});
		}
	}

	public void OnInit()
	{
		if (IsPlayerShiLi)
		{
			Vector3 npcPoint = GetNpcPoint(isPlayer: true);
			PlayerController.Instance.SetPosition(npcPoint);
			PlayerController.Instance.SetDirectionY(DirectionY);
			m_AliveNpcList.Add(WorldManager.Instance.m_PlayerEntity);
		}
		CreateNpc();
	}

	public void OnBattleBegin()
	{
		foreach (NpcEntity aliveNpc in m_AliveNpcList)
		{
			aliveNpc.SetCanBeKill();
		}
		m_IsBattleBegin = true;
		Update();
	}

	public void AddSoldier(List<long> npcList)
	{
		m_NpcList.AddRange(npcList);
		CreateNpc();
	}

	public void RemoveSoldier(List<long> npcList)
	{
		int num = 0;
		foreach (long npc in npcList)
		{
			if (!m_NpcList.Contains(npc))
			{
				continue;
			}
			num = m_NpcList.IndexOf(npc);
			m_NpcList.RemoveAt(num);
			if (num < m_NpcIndex)
			{
				if (IsAliveNpc(npc, out var entity))
				{
					m_AliveNpcList.Remove(entity);
					(entity.m_UnitController as NpcController).ExitFight();
					entity.m_TeamId = 0L;
					entity.isActive = false;
					entity.m_CanDead = false;
				}
				m_NpcIndex--;
			}
		}
		CreateNpc();
	}

	private bool IsAliveNpc(long guid, out NpcEntity entity)
	{
		entity = null;
		foreach (NpcEntity aliveNpc in m_AliveNpcList)
		{
			if (aliveNpc.guid == guid)
			{
				entity = aliveNpc;
				return true;
			}
		}
		return false;
	}

	public void Update()
	{
		if (!m_IsBattleBegin)
		{
			return;
		}
		foreach (NpcEntity aliveNpc in m_AliveNpcList)
		{
			if (!(aliveNpc is PlayerEntity) && !aliveNpc.IsDead() && !(aliveNpc.m_UnitController == null) && !aliveNpc.m_UnitController.m_IsInSightCombat)
			{
				aliveNpc.m_UnitController.TryMoveToPos(Tools.PolarCoordinates(BATTLE_POS, Random.Range(0, 360), Random.Range(0, 1)), 0.1f, 0f, STATE_ID.ACTION_STATE_RUN, forceMove: true);
			}
		}
	}

	private NpcEntity GetNpc()
	{
		if (!(WorldManager.Instance.GetEntity(m_NpcList[m_NpcIndex++]) is NpcEntity npcEntity))
		{
			return null;
		}
		if (npcEntity.IsDead())
		{
			npcEntity.SetDead(isDead: false);
		}
		Vector3 pos = (npcEntity.savePos = GetNpcPoint());
		npcEntity.saveAngleY = DirectionY;
		npcEntity.isActive = true;
		UnitController unitController = npcEntity.m_UnitController;
		if (unitController != null)
		{
			unitController.m_MoveComponent.StopFindWay();
			unitController.SetPosition(pos);
			unitController.SetDirectionY(DirectionY);
		}
		else
		{
			WorldManager.Instance.CreateObject(npcEntity);
		}
		if (!TeamManager.Instance.IsPlayerTeamID(npcEntity.m_TeamId))
		{
			TeamManager.Instance.AddTeamMember(MenPaiWarManager.MENPAI_TEAM_INDEX + m_MainMenPaiId, npcEntity.guid);
		}
		m_AliveNpcList.Add(npcEntity);
		return npcEntity;
	}

	private Vector3 GetNpcPoint(bool isPlayer = false)
	{
		Vector3 vector = m_CenterPoint;
		if (isPlayer)
		{
			vector = Tools.PolarCoordinates(BATTLE_POS, m_AngleY, 4f);
		}
		else
		{
			int num = m_PointIndex++ % 5;
			if (num > 0)
			{
				vector = Tools.PolarCoordinates(m_CenterPoint, (num % 2 == 0) ? (m_AngleY + 90f) : (m_AngleY - 90f), 1 + (num - 1) / 2);
			}
		}
		if (Physics.Raycast(vector + Vector3.up * 3f, Vector3.down, out var hitInfo, 10f, (1 << LayerManager.layerDefault) | (1 << LayerManager.layerWater), QueryTriggerInteraction.Ignore))
		{
			if (hitInfo.collider.gameObject.layer == LayerManager.layerWater && Debuger.EnableLog)
			{
				Debuger.LogError("当前门派站交战地点处于水上，重新设置战斗地点");
			}
			vector.y = hitInfo.point.y;
		}
		return vector;
	}

	public bool OnNpcDead(NpcEntity npcEntity)
	{
		if (!m_AliveNpcList.Contains(npcEntity))
		{
			return false;
		}
		m_AliveNpcList.Remove(npcEntity);
		npcEntity.isActive = false;
		CreateNpc();
		MPEventArgs e = new MPEventArgs(MPETypes.OnMenPaiRealWarNpcRefresh);
		e.Params.Add(m_MainMenPaiId);
		MPEventManager.Instance.AddNewEvent(e);
		return true;
	}

	private void CreateNpc()
	{
		while (!AllCreate && CanCreate)
		{
			NpcEntity npc = GetNpc();
			if (m_IsBattleBegin)
			{
				npc.SetCanBeKill();
			}
		}
	}

	public void OnBattleEnd()
	{
		foreach (NpcEntity aliveNpc in m_AliveNpcList)
		{
			if (!(aliveNpc is PlayerEntity))
			{
				(aliveNpc.m_UnitController as NpcController).ExitFight();
				aliveNpc.m_TeamId = 0L;
				aliveNpc.isActive = false;
				aliveNpc.m_CanDead = false;
			}
		}
	}
}
