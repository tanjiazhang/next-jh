using System.Collections.Generic;
using Excalibur;
using LitJson;
using SweetPotato;
using UnityEngine;

public class MenPaiSoldierTeamInfo
{
	private long m_MainNpcId;

	private List<long> m_NpcList = new List<long>();

	private int m_SelfMenPaiID;

	private int m_TargetMenPaiID;

	private int m_Money;

	private int m_Food;

	private MenPaiSoldierState m_SoldierState;

	private Vector3 m_TargetPos;

	private bool m_IsInRealBattle;

	private List<NpcEntity> m_RealBattleNpcList = new List<NpcEntity>();

	private Vector3 m_MoveDir;

	private bool m_ReachDestination;

	private NpcEntity m_MainNpc;

	private MenPaiEntity m_SelfMenPai;

	private MenPaiEntity m_TargetMenPai;

	public bool NeedRemove { get; private set; }

	public long MainNpcId => m_MainNpcId;

	public int SelfMenPaiId => m_SelfMenPaiID;

	public int TargetMenPaiId => m_TargetMenPaiID;

	public int Money => m_Money;

	public int Food => m_Food;

	public int TotalJingJie { get; private set; }

	public MenPaiSoldierState SoldierState => m_SoldierState;

	public bool HaveTargetMenPai
	{
		get
		{
			if (m_SoldierState != MenPaiSoldierState.待命)
			{
				return m_SoldierState != MenPaiSoldierState.移动;
			}
			return false;
		}
	}

	public bool IsPlayerShiLi => SelfMenPai.IsPlayerShiLi;

	public Vector3 TargetPos
	{
		get
		{
			if (m_SoldierState == MenPaiSoldierState.待命)
			{
				return MainNpcPos;
			}
			if (m_SoldierState == MenPaiSoldierState.移动)
			{
				return m_TargetPos;
			}
			return TargetMenPai.ShiLiInfo.battlePos;
		}
	}

	public NpcEntity MainNpc
	{
		get
		{
			if (m_MainNpc == null && m_MainNpcId != 0L)
			{
				m_MainNpc = WorldManager.Instance.GetEntity(m_MainNpcId) as NpcEntity;
			}
			return m_MainNpc;
		}
	}

	public MenPaiEntity SelfMenPai
	{
		get
		{
			if (m_SelfMenPai == null)
			{
				m_SelfMenPai = Singleton<MenPaiManager>.Instance.GetMenPaiEntity(m_SelfMenPaiID);
			}
			return m_SelfMenPai;
		}
	}

	public MenPaiEntity TargetMenPai
	{
		get
		{
			if (m_TargetMenPai == null || m_TargetMenPai.m_MenPaiId != m_TargetMenPaiID)
			{
				m_TargetMenPai = Singleton<MenPaiManager>.Instance.GetMenPaiEntity(m_TargetMenPaiID);
			}
			return m_TargetMenPai;
		}
	}

	private Vector3 MainNpcPos
	{
		get
		{
			if (MainNpc != null)
			{
				return MainNpc.savePos;
			}
			return Vector3.zero;
		}
		set
		{
			if (MainNpc != null)
			{
				MainNpc.savePos = value;
			}
		}
	}

	private Vector3 SelfMenPaiPos => SelfMenPai.ShiLiInfo.battlePos;

	private Vector3 TargetMenPaiPos => TargetMenPai.ShiLiInfo.battlePos;

	public MenPaiSoldierTeamInfo()
	{
	}

	public MenPaiSoldierTeamInfo(long mainNpcId, List<long> npcList, int selfMenPaiID, int targetMenPaiId, int money = 0, int food = 0)
	{
		m_MainNpcId = mainNpcId;
		m_NpcList = npcList;
		m_SelfMenPaiID = selfMenPaiID;
		m_TargetMenPaiID = targetMenPaiId;
		m_Money = money;
		m_Food = food;
		ModTeamAttri();
		InitTeamPos();
		CalculateJingJie();
	}

	private void ModTeamAttri()
	{
		SelfMenPai.AttriManager.ModifyAttri(MenPaiAttriType.资金, -m_Money);
		SelfMenPai.AttriManager.ModifyAttri(MenPaiAttriType.药粮, -m_Food);
	}

	private void InitTeamPos()
	{
		MainNpcPos = GetRandomWayPoint(selfMenPai: true, 25, 100);
		SetState(MenPaiSoldierState.待命);
	}

	private void CalculateJingJie()
	{
		TotalJingJie = 0;
		NpcEntity npcEntity = null;
		foreach (long npc in m_NpcList)
		{
			if (WorldManager.Instance.GetEntity(npc) is NpcEntity npcEntity2)
			{
				TotalJingJie += npcEntity2.jingjieGangLevel;
			}
		}
	}

	public void Update()
	{
		if (NeedRemove || m_IsInRealBattle || SoldierState == MenPaiSoldierState.战斗 || TeamManager.Instance.IsInPlayerTeam(MainNpcId))
		{
			return;
		}
		if (SoldierState == MenPaiSoldierState.行军)
		{
			if (TargetMenPai.MainMenPaiId == SelfMenPai.MainMenPaiId)
			{
				SetZhuShouTarget(IsPlayerShiLi ? m_TargetMenPaiID : m_SelfMenPaiID);
			}
			else if (!Singleton<MenPaiWarManager>.Instance.CanTeamJoinWar(this))
			{
				SetZhuShouTarget(m_SelfMenPaiID);
			}
		}
		if (SoldierState == MenPaiSoldierState.支援 && !Singleton<MenPaiWarManager>.Instance.IsMenPaiInWar(m_TargetMenPaiID))
		{
			SetZhuShouTarget(m_SelfMenPaiID);
		}
		if (m_ReachDestination)
		{
			switch (SoldierState)
			{
			case MenPaiSoldierState.移动:
				SetState(MenPaiSoldierState.待命);
				break;
			case MenPaiSoldierState.行军:
			case MenPaiSoldierState.支援:
				Singleton<MenPaiWarManager>.Instance.OnSoldierTeamJoinBattle(this);
				break;
			case MenPaiSoldierState.驻守:
				if (Singleton<MenPaiWarManager>.Instance.IsMenPaiInWar(m_TargetMenPaiID))
				{
					Singleton<MenPaiWarManager>.Instance.OnSoldierTeamJoinBattle(this);
				}
				else
				{
					SelfMenPai.SoldierManager.OnZhuShouMenPai(this);
				}
				break;
			}
		}
		if (SoldierState != MenPaiSoldierState.待命 && SoldierState != MenPaiSoldierState.战斗)
		{
			MoveToTarget();
		}
	}

	public void SetState(MenPaiSoldierState _State)
	{
		m_SoldierState = _State;
		m_ReachDestination = false;
		switch (m_SoldierState)
		{
		case MenPaiSoldierState.战斗:
			MainNpcPos = TargetMenPai.ShiLiInfo.battlePos;
			break;
		case MenPaiSoldierState.待命:
			m_TargetPos = MainNpcPos;
			break;
		}
	}

	public bool IsBattlePrepare()
	{
		if (m_SoldierState != MenPaiSoldierState.战斗 || SelfMenPai.MainMenPaiId != TargetMenPai.MainMenPaiId)
		{
			return false;
		}
		MenPaiWarInfo curWarInfo = Singleton<MenPaiWarManager>.Instance.GetCurWarInfo(m_TargetMenPaiID);
		if (curWarInfo == null)
		{
			return false;
		}
		if (curWarInfo.IsOneOnOne)
		{
			return !curWarInfo.IsInRealBattle;
		}
		return false;
	}

	private void MoveToTarget()
	{
		m_MoveDir = TargetPos - MainNpcPos;
		m_MoveDir.y = 0f;
		MainNpcPos += m_MoveDir.normalized * AppGame.Instance.m_JailFDis * 2f;
		m_MoveDir = TargetPos - MainNpcPos;
		m_MoveDir.y = 0f;
		m_ReachDestination = m_MoveDir.magnitude < 10f;
	}

	public void SetAttackTarget(int menPaiId)
	{
		m_TargetMenPaiID = menPaiId;
		SetState(MenPaiSoldierState.行军);
	}

	public void SetMovePosition(Vector3 targetPos)
	{
		m_TargetPos = targetPos;
		SetState(MenPaiSoldierState.移动);
	}

	public void SetZhuShouTarget(int menPaiId)
	{
		m_TargetMenPaiID = menPaiId;
		SetState(MenPaiSoldierState.驻守);
	}

	public void SetSupportTarget(int menPaiId)
	{
		m_TargetMenPaiID = menPaiId;
		SetState(MenPaiSoldierState.支援);
	}

	public void RevertTeamAttri(bool isZhuShou = false)
	{
		if (isZhuShou)
		{
			TargetMenPai.AttriManager.ModifyAttri(MenPaiAttriType.资金, m_Money);
			TargetMenPai.AttriManager.ModifyAttri(MenPaiAttriType.药粮, m_Food);
		}
		else
		{
			SelfMenPai.AttriManager.ModifyAttri(MenPaiAttriType.资金, m_Money);
			SelfMenPai.AttriManager.ModifyAttri(MenPaiAttriType.药粮, m_Food);
		}
		m_Money = 0;
		m_Food = 0;
	}

	public Vector3 GetRandomWayPoint(bool selfMenPai = true, int minDistance = 0, int maxDistance = 1000)
	{
		SpawnPointPrototype spawnPointPrototype = WorldManager.Instance.RandomMinDistanceSpawnPoint(selfMenPai ? SelfMenPaiPos : TargetMenPaiPos, minDistance, maxDistance);
		if (spawnPointPrototype == null)
		{
			if (!selfMenPai)
			{
				return TargetMenPaiPos;
			}
			return SelfMenPaiPos;
		}
		return spawnPointPrototype.pos;
	}

	public void OnBattleEnd()
	{
		SelfMenPai.OnBattleEnd();
		if (SelfMenPai.IsPlayerShiLi && TargetMenPai.IsPlayerShiLi)
		{
			SelfMenPai.SoldierManager.OnZhuShouMenPai(this);
		}
		else
		{
			OnRemoveTeam();
		}
	}

	public void OnNpcZhuShouTarget(int count)
	{
		NpcEntity npcEntity = null;
		int num = m_NpcList.Count - 1;
		while (num >= 0 && count > 0)
		{
			if (m_NpcList[num] != m_MainNpcId)
			{
				npcEntity = WorldManager.Instance.GetEntity(m_NpcList[num]) as NpcEntity;
				npcEntity.savePos = GetRandomWayPoint(selfMenPai: false);
				Singleton<MenPaiManager>.Instance.NpcJoinShiLi(npcEntity, m_TargetMenPaiID);
				m_NpcList.RemoveAt(num);
				count--;
			}
			num--;
		}
	}

	public void OnRemoveTeam(bool isZhuShou = false)
	{
		RevertTeamAttri(isZhuShou);
		NpcEntity npcEntity = null;
		foreach (long npc in m_NpcList)
		{
			if (WorldManager.Instance.GetEntity(npc) is NpcEntity npcEntity2)
			{
				if (isZhuShou && m_TargetMenPaiID != m_SelfMenPaiID)
				{
					Singleton<MenPaiManager>.Instance.NpcJoinShiLi(npcEntity2, m_TargetMenPaiID);
				}
				npcEntity2.savePos = GetRandomWayPoint(!isZhuShou);
			}
		}
		NeedRemove = true;
	}

	public List<long> GetAllNpc()
	{
		return m_NpcList;
	}

	public bool IsNpcInTeam(long guid)
	{
		return m_NpcList.Contains(guid);
	}

	public void Save(JsonWriterWrap jsonData)
	{
		jsonData.WriteProperty("NeedRemove", NeedRemove);
		jsonData.WriteProperty("m_MainNpcId", m_MainNpcId);
		jsonData.WritePropertyJson("m_NpcList", m_NpcList);
		jsonData.WriteProperty("m_SelfMenPaiID", m_SelfMenPaiID);
		jsonData.WriteProperty("m_TargetMenPaiID", m_TargetMenPaiID);
		jsonData.WriteProperty("m_Money", m_Money);
		jsonData.WriteProperty("m_Food", m_Food);
		jsonData.WriteProperty("m_SoldierState", (int)m_SoldierState);
		jsonData.WriteProperty("m_TargetPos_X", m_TargetPos.x);
		jsonData.WriteProperty("m_TargetPos_Y", m_TargetPos.y);
		jsonData.WriteProperty("m_TargetPos_Z", m_TargetPos.z);
	}

	public void Load(JsonData jsonData)
	{
		NeedRemove = (bool)jsonData["NeedRemove"];
		m_MainNpcId = (long)jsonData["m_MainNpcId"];
		m_NpcList = JsonMapper.ToObject<List<long>>(jsonData["m_NpcList"].ToString());
		m_SelfMenPaiID = (int)jsonData["m_SelfMenPaiID"];
		m_TargetMenPaiID = (int)jsonData["m_TargetMenPaiID"];
		m_Money = (int)jsonData["m_Money"];
		m_Food = (int)jsonData["m_Food"];
		m_SoldierState = (MenPaiSoldierState)(int)jsonData["m_SoldierState"];
		float.TryParse(jsonData["m_TargetPos_X"].ToString(), out var result);
		float.TryParse(jsonData["m_TargetPos_Y"].ToString(), out var result2);
		float.TryParse(jsonData["m_TargetPos_Z"].ToString(), out var result3);
		m_TargetPos = new Vector3(result, result2, result3);
	}
}
