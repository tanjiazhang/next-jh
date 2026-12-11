using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using LitJson;
using Unity.Profiling;
using UnityEngine;

namespace SweetPotato;

public class MenPaiEntity
{
	public string _NewName;

	public int m_MenPaiId;

	public MenPai m_MenPaiProptype;

	public Dictionary<int, List<long>> menpaiNpcWorkDir = new Dictionary<int, List<long>>();

	private List<long> menPaiWorkerList = new List<long>();

	private static List<MenPaiWorkType> WORK_SORT_LIST = new List<MenPaiWorkType>
	{
		MenPaiWorkType.掌门,
		MenPaiWorkType.副宗主,
		MenPaiWorkType.左护法,
		MenPaiWorkType.右护法,
		MenPaiWorkType.大长老,
		MenPaiWorkType.二长老,
		MenPaiWorkType.三长老,
		MenPaiWorkType.礼堂堂主,
		MenPaiWorkType.卫堂堂主,
		MenPaiWorkType.财堂堂主,
		MenPaiWorkType.贤堂堂主,
		MenPaiWorkType.坊堂堂主,
		MenPaiWorkType.藏宝阁堂主,
		MenPaiWorkType.亲传弟子,
		MenPaiWorkType.关门弟子,
		MenPaiWorkType.内门弟子,
		MenPaiWorkType.外门弟子,
		MenPaiWorkType.未分配
	};

	private MapAreaShiLiPrototype m_ShiLiInfo;

	private int m_BaseMainMenPaiId;

	private int m_MainMenPaiId;

	private MenPaiEntity m_MainMenPai;

	private MenPaiAttriManager m_AttriManager;

	private MenPaiSoldierManager m_SoldierManager;

	private Dictionary<long, int> m_NpcHaoGan = new Dictionary<long, int>();

	private Dictionary<int, List<long>> m_MenNpcs = new Dictionary<int, List<long>>();

	private Dictionary<long, List<MenPaiGongZiInfo>> m_MenPaiGongZiInfos = new Dictionary<long, List<MenPaiGongZiInfo>>();

	public List<int> m_DiDuiMenPaiIds = new List<int>();

	public List<int> m_HaoYouMenPaiIds = new List<int>();

	public static Dictionary<MenPaiMenType, int> m_HaoGanLimit = new Dictionary<MenPaiMenType, int>
	{
		{
			MenPaiMenType.没加入,
			5
		},
		{
			MenPaiMenType.外门,
			25
		},
		{
			MenPaiMenType.内门,
			50
		},
		{
			MenPaiMenType.关门,
			75
		},
		{
			MenPaiMenType.亲传,
			100
		},
		{
			MenPaiMenType.掌门,
			100
		}
	};

	public bool m_IsInQieCuo;

	public int m_CurrentQueCuoShenFenLevel = 1;

	private List<Item> m_QieCuoRewardItems = new List<Item>();

	private Dictionary<int, long> m_QieCuoMenNpcs = new Dictionary<int, long>();

	private Vector3 m_PlayerEnterQieCuoPos;

	public double m_LastQieCuoTime;

	private long m_QieCuoJiaoHuRenId;

	public bool m_IsInTiaoZhan;

	private Dictionary<int, List<Item>> m_TiaoZhanRewardItemsDic = new Dictionary<int, List<Item>>();

	private Dictionary<int, long> m_TiaoZhanMenNpcs = new Dictionary<int, long>();

	private Vector3 m_PlayerEnterTiaoZhanPos;

	private float m_LastTiaoZhanTime;

	private long m_TiaoZhanJiaoHuRenId;

	private int m_CurrentTiaoZhanRound;

	private int m_WaitTiaoZhanViewState;

	private bool m_IsTiaoZhanGuo;

	private int m_IsTiaoZhanGuoCiShu;

	private MenPaiQuestManager m_QuestManager;

	public Dictionary<int, int> menpaiBuildDir = new Dictionary<int, int>();

	private Dictionary<int, int> _paiBieXuangShangRewards = new Dictionary<int, int>();

	private Dictionary<long, Item> _paiBieXuanShangRewardItems = new Dictionary<long, Item>();

	private double _paiBieXuangShangRewardsInitTime;

	private double _paiBieXuangShangRewardsRefreshTime;

	public MenPaiWarState m_WarState;

	public MenPaiWarEventType m_WarEevnt;

	public int m_CurEventMenPai;

	public float m_WarEventWaitTime;

	public List<long> menpaiEntrustList = new List<long>();

	public int menpaiEntrustNpc;

	public int entrustPingFen;

	public Dictionary<long, BuildEntity> _BuildEntityDir = new Dictionary<long, BuildEntity>();

	public ItemStorage _ItemStorage;

	private static readonly ProfilerMarker sCreateNpc = new ProfilerMarker("MenPaiEntity.CreateNpc");

	private static readonly ProfilerMarker sOnLeaveMenPai = new ProfilerMarker("OnLeaveMenPai");

	private static readonly ProfilerMarker sNpcRemoveMenPai = new ProfilerMarker("NpcRemoveMenPai");

	private static readonly ProfilerMarker sUpdateMenPaiBuild = new ProfilerMarker("MenPaiEntity.UpdateMenPaiBuild");

	public int MenRenCount
	{
		get
		{
			if (!IsPlayerMenPai)
			{
				return menPaiWorkerList.Count;
			}
			return menPaiWorkerList.Count - 1;
		}
	}

	public bool IsPlayerMenPai => WorldManager.Instance.m_PlayerEntity.GetMenPai() == this;

	public bool IsPlayerShiLi
	{
		get
		{
			if (MainMenPaiId != 0)
			{
				return MainMenPaiId == MenPaiWarManager.PLAYER_MENPAI;
			}
			return false;
		}
	}

	public MapAreaShiLiPrototype ShiLiInfo
	{
		get
		{
			if (m_ShiLiInfo == null)
			{
				m_ShiLiInfo = MapAreaShiLiPrototype.GetInfoByID(m_MenPaiId);
			}
			return m_ShiLiInfo;
		}
	}

	public int BaseMainMenPaiId
	{
		get
		{
			if (m_BaseMainMenPaiId == 0)
			{
				if (ShiLiInfo == null)
				{
					m_BaseMainMenPaiId = -1;
				}
				else
				{
					m_BaseMainMenPaiId = ShiLiInfo.menpai;
				}
			}
			return m_BaseMainMenPaiId;
		}
	}

	public int MainMenPaiId
	{
		get
		{
			if (m_MainMenPaiId == 0)
			{
				if (BaseMainMenPaiId < 0)
				{
					return 0;
				}
				m_MainMenPaiId = BaseMainMenPaiId;
			}
			return m_MainMenPaiId;
		}
		set
		{
			m_MainMenPaiId = value;
		}
	}

	public MenPaiEntity MainMenPai
	{
		get
		{
			if (m_BaseMainMenPaiId < 0)
			{
				return null;
			}
			if (m_MainMenPai == null || m_MainMenPai.m_MenPaiId != m_MainMenPaiId)
			{
				m_MainMenPai = Singleton<MenPaiManager>.Instance.GetMenPaiEntity(m_MainMenPaiId);
			}
			return m_MainMenPai;
		}
	}

	public MenPaiAttriManager AttriManager
	{
		get
		{
			if (m_AttriManager == null)
			{
				m_AttriManager = new MenPaiAttriManager(this);
			}
			return m_AttriManager;
		}
	}

	public MenPaiSoldierManager SoldierManager
	{
		get
		{
			if (m_SoldierManager == null)
			{
				m_SoldierManager = new MenPaiSoldierManager(this);
			}
			return m_SoldierManager;
		}
	}

	public bool IsMain => m_MainMenPaiId == m_MenPaiId;

	public bool IsSingle => !Singleton<MenPaiWarManager>.Instance.MainMenPaiHaveOtherMenPai(this);

	public MenPaiQuestManager QuestManager
	{
		get
		{
			if (m_QuestManager == null)
			{
				m_QuestManager = new MenPaiQuestManager(this);
			}
			return m_QuestManager;
		}
	}

	public MenPaiEntity m_CurWarMenPai => Singleton<MenPaiManager>.Instance.GetNpcMenPai(m_CurEventMenPai);

	public MenPaiEntity()
	{
	}

	public MenPaiEntity(int menPaiId)
		: this(menPaiId, null, isNewGame: false)
	{
	}

	public MenPaiEntity(int menPaiId, MenPai menPaiPrototype = null, bool isNewGame = false)
	{
		m_MenPaiId = menPaiId;
		if (menPaiPrototype == null)
		{
			MenPai.mTemplateList.TryGetValue(menPaiId, out menPaiPrototype);
		}
		m_MenPaiProptype = menPaiPrototype;
		InitDiDuiHaoYouMenPaiIds();
		InitPlayerHaoGan(isNewGame);
		MapAreaShiLiPrototype infoByID = MapAreaShiLiPrototype.GetInfoByID(menPaiId);
		if (infoByID != null && MapAreaShiLiPrototype.mTemplateList.ContainsKey(infoByID.menpai))
		{
			m_MainMenPaiId = infoByID.menpai;
		}
	}

	public void SetMenPaiName(string _newName)
	{
		_NewName = _newName;
	}

	public string GetMenPaiName()
	{
		if (Tools.IsStrAvailable(_NewName))
		{
			return _NewName;
		}
		return Stringlang.GetStr(m_MenPaiProptype._name);
	}

	public NpcEntity GetEntrustEntity()
	{
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(menpaiEntrustNpc) as NpcEntity;
		if (menpaiEntrustNpc != 0 && npcEntity != null)
		{
			return npcEntity;
		}
		List<SpawnPointPrototype> list = WorldManager.Instance.RandomMinDistanceSpawnPointList(WorldManager.Instance.m_PlayerEntity.savePos);
		long realPointId = RandomNpcManager.Instance.SingleRefresh(list[UnityEngine.Random.Range(0, list.Count)].id, needUpdateOnce: true, 91467);
		long guid = RandomNpcManager.Instance.GetNpcGuidListFirst(realPointId);
		npcEntity = WorldManager.Instance.GetEntity(guid) as NpcEntity;
		npcEntity.isActive = false;
		return npcEntity;
	}

	public void RefreshEntrust()
	{
		for (int i = 0; i < menpaiEntrustList.Count; i++)
		{
			long id = menpaiEntrustList[i];
			EntrustInfo entrustState = Singleton<EntrustGlobalManager>.Instance.GetEntrustState(id);
			if (entrustState == null)
			{
				continue;
			}
			NpcEntity npcEntity = WorldManager.Instance.GetEntity(entrustState.m_NpcId) as NpcEntity;
			if (entrustState.m_CanFinish)
			{
				if (npcEntity == null)
				{
				}
			}
			else
			{
				npcEntity?.m_EntrustManager.FailEntrust();
			}
			WorldManager.Instance.RemoveEntity(entrustState.m_NpcId);
		}
		menpaiEntrustList.Clear();
		entrustPingFen = 0;
	}

	public void FinishEntrust(int _addValue)
	{
		entrustPingFen += _addValue;
	}

	public void AddEntrust(long id)
	{
		menpaiEntrustList.Add(id);
		menpaiEntrustNpc = 0;
		MenPaiView.Instance?.RefreshEntrustPanel();
	}

	public bool CheckHaveEnturst(int id)
	{
		return menpaiEntrustList.Contains(id);
	}

	public void ResetShiLi()
	{
		Dictionary<int, List<long>> defaultJobDict = Singleton<MenPaiManager>.Instance.GetDefaultJobDict(m_MenPaiId);
		if (defaultJobDict != null)
		{
			foreach (KeyValuePair<int, List<long>> item in defaultJobDict)
			{
				foreach (long item2 in item.Value)
				{
					Singleton<MenPaiManager>.Instance.NpcJoinShiLi(item2, m_MenPaiId);
					AssignNpcJob(item2, (MenPaiWorkType)item.Key);
				}
			}
		}
		AttriManager.ResetAttri();
	}

	public void SetWarEvent(MenPaiEntity menpai, MenPaiWarEventType type)
	{
		switch (type)
		{
		case MenPaiWarEventType.LevelUp:
			m_WarEventWaitTime = UnityEngine.Random.Range(60, 300);
			break;
		case MenPaiWarEventType.War:
			m_WarEventWaitTime = UnityEngine.Random.Range(10, 300);
			break;
		}
		m_WarState = MenPaiWarState.Wait;
		m_WarEevnt = type;
		m_CurEventMenPai = menpai?.m_MenPaiId ?? 0;
	}

	public void UpdateWarState()
	{
		OnUpdateSoldier();
		if (m_WarState != MenPaiWarState.Wait)
		{
			return;
		}
		m_WarEventWaitTime -= Singleton<MenPaiWarManager>.Instance.UpdateTimer;
		if (m_WarEventWaitTime <= 0f)
		{
			switch (m_WarEevnt)
			{
			case MenPaiWarEventType.LevelUp:
				OnLevelUpEnd();
				break;
			case MenPaiWarEventType.War:
				OnJoinWar();
				break;
			}
		}
	}

	public void OnUpdateSoldier()
	{
		SoldierManager.Update();
	}

	public void OnLevelUpEnd()
	{
		int num = UnityEngine.Random.Range(3, 9);
		MenPaiAttriType menPaiAttriType = MenPaiAttriType.商业;
		int num2 = 0;
		while (num > 0)
		{
			MenPaiQuestProtype random = MenPaiQuestProtype.GetRandom();
			int[] rewards = random.rewards;
			if (rewards != null && rewards.Length > 1 && random.group != 8 && random.group != 7 && random.group != 9 && rewards[0] == 0)
			{
				menPaiAttriType = (MenPaiAttriType)rewards[1];
				num2 = rewards[2];
				AttriManager.ModifyAttri(menPaiAttriType, num2);
				num--;
			}
		}
		for (int i = 0; i < 3; i++)
		{
			AttriManager.AddShouRu();
		}
		m_WarState = MenPaiWarState.None;
	}

	public void OnJoinWar()
	{
		if (m_WarState != MenPaiWarState.Run)
		{
			if (!SoldierManager.CreateAttckTeam())
			{
				m_WarState = MenPaiWarState.None;
			}
			else
			{
				m_WarState = MenPaiWarState.Run;
			}
		}
	}

	public bool CreateSupportTeam(int menPaiId)
	{
		if (UnityEngine.Random.Range(1, 11) > 4)
		{
			return false;
		}
		return SoldierManager.CreateSupportTeam(menPaiId);
	}

	public void ChangeMainShiLi(int _shili)
	{
		Singleton<MenPaiWarManager>.Instance.ChangeShiLi(this, _shili);
	}

	public List<MenPaiSoldierTeamInfo> GetSoldierTeamByTarget(int menPaiId)
	{
		return SoldierManager.GetTeamByTarget(menPaiId);
	}

	public MenPaiSoldierTeamInfo GetSoldierTeamByMainNpc(long mainNpcId)
	{
		return SoldierManager.GetSoldierTeam(mainNpcId);
	}

	public bool IsMenRenFull()
	{
		return AttriManager.IsMenRenFull();
	}

	public int GetRemainMenRenCount()
	{
		return AttriManager.GetMaxAttri(MenPaiAttriType.门人) - AttriManager.GetCurAttri(MenPaiAttriType.门人);
	}

	public int GetMaxSoldierNumberByNpc(long guid)
	{
		int result = 0;
		switch (GetNpcWorkType(guid))
		{
		case MenPaiWorkType.未分配:
		case MenPaiWorkType.外门弟子:
			result = 1;
			break;
		case MenPaiWorkType.内门弟子:
			result = 2;
			break;
		case MenPaiWorkType.关门弟子:
			result = 3;
			break;
		case MenPaiWorkType.亲传弟子:
			result = 4;
			break;
		case MenPaiWorkType.礼堂堂主:
		case MenPaiWorkType.卫堂堂主:
		case MenPaiWorkType.财堂堂主:
		case MenPaiWorkType.贤堂堂主:
		case MenPaiWorkType.藏宝阁堂主:
		case MenPaiWorkType.坊堂堂主:
			result = 5;
			break;
		case MenPaiWorkType.大长老:
		case MenPaiWorkType.二长老:
		case MenPaiWorkType.三长老:
			result = 6;
			break;
		case MenPaiWorkType.左护法:
		case MenPaiWorkType.右护法:
			result = 7;
			break;
		case MenPaiWorkType.副宗主:
			result = 8;
			break;
		case MenPaiWorkType.掌门:
			result = 9;
			break;
		}
		return result;
	}

	public void OnBattleEnd()
	{
		m_WarState = MenPaiWarState.None;
	}

	public void CreateNpc(int createCount)
	{
		using (sCreateNpc.Auto())
		{
			if (!AttriManager.IsMenRenFull())
			{
				for (int i = 0; i < createCount; i++)
				{
					NpcEntity npcEntity = Singleton<MenPaiWarManager>.Instance.CreateMenPaiNpc(Vector3.zero);
					if (npcEntity != null)
					{
						Singleton<MenPaiManager>.Instance.NpcJoinShiLi(npcEntity, m_MenPaiId);
					}
				}
			}
			m_WarState = MenPaiWarState.None;
		}
	}

	public int GetTotalJingJie()
	{
		int num = 0;
		List<long> allNpc = GetAllNpc();
		NpcEntity npcEntity = null;
		foreach (long item in allNpc)
		{
			if (WorldManager.Instance.GetEntity(item) is NpcEntity npcEntity2)
			{
				num += npcEntity2.jingjieGangLevel;
			}
		}
		return num;
	}

	public MenPaiBuildProtype GetCurBuildInfo(MenPaiBuildType type)
	{
		List<MenPaiBuildProtype> infoListByType = MenPaiBuildProtype.GetInfoListByType(type);
		if (infoListByType == null || infoListByType.Count == 0)
		{
			return null;
		}
		int num = GetBuildLevelByType(type) - 1;
		if (num >= infoListByType.Count)
		{
			num = infoListByType.Count - 1;
		}
		return infoListByType[num];
	}

	public MenPaiBuildProtype GetNextBuildInfo(MenPaiBuildType type)
	{
		List<MenPaiBuildProtype> infoListByType = MenPaiBuildProtype.GetInfoListByType(type);
		if (infoListByType == null || infoListByType.Count == 0)
		{
			return null;
		}
		if (GetBuildLevelByType(type) >= infoListByType.Count)
		{
			return null;
		}
		return infoListByType[GetBuildLevelByType(type)];
	}

	public void CheckChengChiLevelUp()
	{
		if (GetNextBuildInfo(MenPaiBuildType.城池) == null)
		{
			return;
		}
		MenPaiBuildProtype curBuildInfo = GetCurBuildInfo(MenPaiBuildType.城池);
		bool flag = true;
		if (Tools.IsStrAvailable(curBuildInfo.attri))
		{
			string[] array = curBuildInfo.attri.Split(";");
			for (int i = 0; i < array.Length; i++)
			{
				if (!CheckAttri(array[i]))
				{
					flag = false;
				}
			}
		}
		if (flag)
		{
			menpaiBuildDir[7]++;
		}
	}

	private bool CheckAttri(string _String)
	{
		bool result = true;
		string[] array = _String.Split("|");
		int.TryParse(array[0], out var result2);
		int.TryParse(array[1], out var result3);
		if (AttriManager.GetCurAttri((MenPaiAttriType)result2) < result3)
		{
			result = false;
		}
		return result;
	}

	public void UpBuildLevel(MenPaiBuildType type)
	{
		menpaiBuildDir[(int)type]++;
	}

	public int GetBuildLevelByType(MenPaiBuildType type)
	{
		if (!menpaiBuildDir.ContainsKey((int)type))
		{
			menpaiBuildDir.Add((int)type, 1);
		}
		List<MenPaiBuildProtype> infoListByType = MenPaiBuildProtype.GetInfoListByType(type);
		if (infoListByType == null || infoListByType.Count == 0)
		{
			menpaiBuildDir[(int)type] = 1;
		}
		else if (menpaiBuildDir[(int)type] >= infoListByType.Count)
		{
			menpaiBuildDir[(int)type] = infoListByType.Count;
		}
		return menpaiBuildDir[(int)type];
	}

	public List<MenPaiTalent> GetTalentByWorkType(MenPaiTalentTriggerType _type, MenPaiQuestGroupType _groupType)
	{
		long num = 0L;
		switch (_groupType)
		{
		case MenPaiQuestGroupType.礼堂:
			num = GetNpcByWorkType(MenPaiWorkType.礼堂堂主);
			break;
		case MenPaiQuestGroupType.卫堂:
			num = GetNpcByWorkType(MenPaiWorkType.卫堂堂主);
			break;
		case MenPaiQuestGroupType.财堂:
			num = GetNpcByWorkType(MenPaiWorkType.财堂堂主);
			break;
		case MenPaiQuestGroupType.贤堂:
			num = GetNpcByWorkType(MenPaiWorkType.贤堂堂主);
			break;
		case MenPaiQuestGroupType.坊堂:
			num = GetNpcByWorkType(MenPaiWorkType.坊堂堂主);
			break;
		}
		List<MenPaiTalent> list = new List<MenPaiTalent>();
		if (num != 0L && WorldManager.Instance.GetEntity(num) is NpcEntity npcEntity)
		{
			List<MenPaiTalent> npcMenPaiTalents = npcEntity.GetNpcMenPaiTalents();
			for (int i = 0; i < npcMenPaiTalents.Count; i++)
			{
				if (npcMenPaiTalents[i].type == (int)_type)
				{
					list.Add(npcMenPaiTalents[i]);
				}
			}
		}
		return list;
	}

	private long GetNpcByWorkType(MenPaiWorkType type)
	{
		long result = 0L;
		List<long> npcListByWorkType = GetNpcListByWorkType(type);
		if (npcListByWorkType != null && npcListByWorkType.Count > 0)
		{
			result = npcListByWorkType[0];
		}
		return result;
	}

	public bool HaveWorker(long guid)
	{
		return menPaiWorkerList.Contains(guid);
	}

	public List<long> GetAllNpc(bool canUse = true)
	{
		List<long> list = new List<long>();
		foreach (MenPaiWorkType item in WORK_SORT_LIST)
		{
			if (!menpaiNpcWorkDir.ContainsKey((int)item))
			{
				continue;
			}
			foreach (long item2 in menpaiNpcWorkDir[(int)item])
			{
				if (item2 != WorldManager.Instance.m_PlayerEntity.guid && item2 != 0L && (!canUse || (!CheckNpcIsInSoldierTeam(item2) && !CheckNpcIsInQuest(item2))))
				{
					list.Add(item2);
				}
			}
		}
		return list;
	}

	public List<long> GetAllNpcInShiLi(bool containSelf = true, bool canUse = true)
	{
		List<long> list = new List<long>();
		if (containSelf)
		{
			list = GetAllNpc(canUse);
		}
		if (IsMain)
		{
			foreach (MenPaiEntity item in Singleton<MenPaiWarManager>.Instance.GetAllMenPaiInShiLi(m_MenPaiId))
			{
				if (item.m_MenPaiId != m_MenPaiId)
				{
					list.AddRange(item.GetAllNpc(canUse));
				}
			}
		}
		return list;
	}

	public List<long> GetNpcListByWorkType(MenPaiWorkType type)
	{
		if (menpaiNpcWorkDir.ContainsKey((int)type))
		{
			return menpaiNpcWorkDir[(int)type];
		}
		return null;
	}

	public int GetNpcListByWorkTypeCount(MenPaiWorkType type)
	{
		if (menpaiNpcWorkDir.ContainsKey((int)type))
		{
			return menpaiNpcWorkDir[(int)type].Count;
		}
		return 0;
	}

	public bool CheckNpcIsInSoldierTeam(long npcId)
	{
		return SoldierManager.CheckNpcInTeam(npcId);
	}

	public bool CheckNpcIsInQuest(long npcId)
	{
		return QuestManager.IsQuestNpc(npcId);
	}

	public long GetTopWorkNpc()
	{
		List<long> allNpc = GetAllNpc();
		if (allNpc.Count > 0)
		{
			return allNpc[0];
		}
		return 0L;
	}

	public bool CheckNpcJoinWork(long npcId, bool checkTiaoZhan = true)
	{
		if (menPaiWorkerList.Contains(npcId))
		{
			return true;
		}
		if (checkTiaoZhan)
		{
			foreach (KeyValuePair<int, long> tiaoZhanMenNpc in m_TiaoZhanMenNpcs)
			{
				if (tiaoZhanMenNpc.Value == npcId)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool IsTiaoZhanNpc(long npcId)
	{
		foreach (KeyValuePair<int, long> tiaoZhanMenNpc in m_TiaoZhanMenNpcs)
		{
			if (tiaoZhanMenNpc.Value == npcId)
			{
				return true;
			}
		}
		return false;
	}

	public MenPaiWorkType GetNpcWorkType(long npcId)
	{
		foreach (KeyValuePair<int, List<long>> item in menpaiNpcWorkDir)
		{
			for (int i = 0; i < item.Value.Count; i++)
			{
				if (item.Value[i] == npcId)
				{
					return (MenPaiWorkType)item.Key;
				}
			}
		}
		return MenPaiWorkType.未分配;
	}

	public void OnLeaveMenPai(long npcid)
	{
		using (sOnLeaveMenPai.Auto())
		{
			LeaveWork(npcid);
			RemoveQuestByGuid(npcid);
		}
	}

	public void RemoveQuestByGuid(long _guid)
	{
		QuestManager.RemoveQuestByGuid(_guid);
	}

	public void LeaveWork(long npcId)
	{
		MenPaiWorkType npcWorkType = GetNpcWorkType(npcId);
		if (menpaiNpcWorkDir.ContainsKey((int)npcWorkType))
		{
			menpaiNpcWorkDir[(int)npcWorkType].Remove(npcId);
		}
		menPaiWorkerList.Remove(npcId);
	}

	public void AssignNpcJob(long npcId, MenPaiWorkType type = MenPaiWorkType.未分配)
	{
		if (!menpaiNpcWorkDir.ContainsKey((int)type))
		{
			menpaiNpcWorkDir.Add((int)type, new List<long>());
		}
		if (!menPaiWorkerList.Contains(npcId))
		{
			menPaiWorkerList.Add(npcId);
		}
		MenPaiWorkType npcWorkType = GetNpcWorkType(npcId);
		if (npcWorkType != type && menpaiNpcWorkDir.ContainsKey((int)npcWorkType))
		{
			menpaiNpcWorkDir[(int)npcWorkType].Remove(npcId);
		}
		if (IsSingleJob(type))
		{
			if (menpaiNpcWorkDir[(int)type].Count > 0 && menpaiNpcWorkDir[(int)type][0] != npcId)
			{
				AssignNpcJob(menpaiNpcWorkDir[(int)type][0]);
			}
			menpaiNpcWorkDir[(int)type].Add(npcId);
		}
		else if (!menpaiNpcWorkDir[(int)type].Contains(npcId))
		{
			menpaiNpcWorkDir[(int)type].Add(npcId);
		}
	}

	public static bool IsSingleJob(MenPaiWorkType type)
	{
		if (type > MenPaiWorkType.未分配)
		{
			return type < MenPaiWorkType.亲传弟子;
		}
		return false;
	}

	public void InitDiDuiHaoYouMenPaiIds()
	{
		if (m_MenPaiProptype == null)
		{
			return;
		}
		string[] array;
		if (Tools.IsStrAvailable(m_MenPaiProptype.didui))
		{
			array = m_MenPaiProptype.didui.Split("|");
			for (int i = 0; i < array.Length; i++)
			{
				if (int.TryParse(array[i], out var result))
				{
					m_DiDuiMenPaiIds.Add(result);
				}
			}
		}
		if (!Tools.IsStrAvailable(m_MenPaiProptype.haoyou))
		{
			return;
		}
		array = m_MenPaiProptype.haoyou.Split("|");
		for (int i = 0; i < array.Length; i++)
		{
			if (int.TryParse(array[i], out var result2))
			{
				m_HaoYouMenPaiIds.Add(result2);
			}
		}
	}

	public void InitPlayerHaoGan(bool isNewGame)
	{
		if (m_MenPaiProptype != null)
		{
			m_NpcHaoGan[1L] = m_MenPaiProptype.haogandu;
		}
	}

	public void InitPlayerHaoGanByTalent()
	{
		if (m_MenPaiProptype != null && WorldManager.Instance != null && WorldManager.Instance.m_PlayerEntity != null && WorldManager.Instance.m_PlayerEntity.GetNpcTalents() != null && WorldManager.Instance.m_PlayerEntity.GetNpcTalents().Contains(20520))
		{
			m_NpcHaoGan[1L] -= 30;
		}
	}

	public void NpcAddMenPai(long guid, int menId)
	{
		if (!m_MenNpcs.TryGetValue(menId, out var value))
		{
			value = new List<long>();
			m_MenNpcs[menId] = value;
		}
		if (!value.Contains(guid))
		{
			value.Add(guid);
		}
	}

	public void NpcRemoveMenPai(long guid)
	{
		using (sNpcRemoveMenPai.Auto())
		{
			foreach (KeyValuePair<int, List<long>> menNpc in m_MenNpcs)
			{
				if (menNpc.Value.Contains(guid))
				{
					menNpc.Value.Remove(guid);
					break;
				}
			}
		}
	}

	public int GetMenPaiHaoGan(long guid)
	{
		m_NpcHaoGan.TryGetValue(guid, out var value);
		return value;
	}

	public int ModMenPaiHaoGan(long guid, int addValue)
	{
		if (m_NpcHaoGan.TryGetValue(guid, out var value))
		{
			m_NpcHaoGan[guid] = value + addValue;
		}
		else
		{
			m_NpcHaoGan[guid] = addValue;
			value = addValue;
		}
		m_NpcHaoGan[guid] = Math.Clamp(m_NpcHaoGan[guid], -100, 100);
		return value;
	}

	public void ResetMenPaiHaoGan(long guid)
	{
		if (m_NpcHaoGan.TryGetValue(guid, out var _))
		{
			m_NpcHaoGan[guid] = 0;
		}
	}

	public MenPaiMenType GetNpcMenPaiMenType(long guid)
	{
		foreach (KeyValuePair<int, List<long>> menNpc in m_MenNpcs)
		{
			if (menNpc.Value.Contains(guid))
			{
				return (MenPaiMenType)menNpc.Key;
			}
		}
		return MenPaiMenType.没加入;
	}

	public void NpcExitMen(long guid, MenPaiMenType menPaiMenType)
	{
		if (m_MenNpcs.TryGetValue((int)menPaiMenType, out var value))
		{
			value.Remove(guid);
		}
	}

	public void NpcEnterMen(long guid, MenPaiMenType menPaiMenType)
	{
		if (!m_MenNpcs.TryGetValue((int)menPaiMenType, out var value))
		{
			m_MenNpcs[(int)menPaiMenType] = new List<long>();
			value = m_MenNpcs[(int)menPaiMenType];
		}
		if (!value.Contains(guid))
		{
			value.Add(guid);
		}
	}

	public void CreateQieCuoRandomNpc(bool buchong = false)
	{
		List<MenPaiZhongMenDaBiPrototype> byMenPaiId = MenPaiZhongMenDaBiPrototype.GetByMenPaiId(m_MenPaiId);
		int i;
		for (i = 1; i <= 4; i++)
		{
			if (buchong && m_QieCuoMenNpcs.ContainsKey(m_CurrentQueCuoShenFenLevel))
			{
				long guid = m_QieCuoMenNpcs[m_CurrentQueCuoShenFenLevel];
				if (WorldManager.Instance.GetEntity(guid) is NpcEntity)
				{
					continue;
				}
			}
			MenPaiZhongMenDaBiPrototype menPaiZhongMenDaBiPrototype = byMenPaiId.Where((MenPaiZhongMenDaBiPrototype e) => e.shenfenLevel == i).FirstOrDefault();
			if (menPaiZhongMenDaBiPrototype != null)
			{
				int[] targetNpcTemplateIds = menPaiZhongMenDaBiPrototype.targetNpcTemplateIds;
				int npcProtoId = targetNpcTemplateIds[UnityEngine.Random.Range(0, targetNpcTemplateIds.Length)];
				int num = RandomNpcManager.Instance.SingleRefreshByCostomNpcId(menPaiZhongMenDaBiPrototype.targetPosSpawnPointId, npcProtoId);
				long num2 = RandomNpcManager.Instance.GetNpcGuidListFirst(num);
				NpcEntity npcEntity = WorldManager.Instance.GetEntity(num2) as NpcEntity;
				npcEntity.savePos = Vector3.zero;
				npcEntity.isActive = false;
				npcEntity.m_bNeedSave = false;
				npcEntity.sectid = -1;
				Singleton<MenPaiManager>.Instance.NpcJoinMenPai(npcEntity.guid, m_MenPaiId, i);
				npcEntity.sectid = (short)m_MenPaiId;
				if (npcEntity.m_UnitController != null)
				{
					npcEntity.m_UnitController.SetPosition(Vector3.zero);
				}
				m_QieCuoMenNpcs[i] = num2;
			}
		}
	}

	public bool IsCreatedQieCuoRandomNpc()
	{
		if (m_QieCuoMenNpcs.Count > 0)
		{
			return true;
		}
		return false;
	}

	public long GetCurrentQieCuoNpcId()
	{
		if (m_QieCuoMenNpcs.Count > 0)
		{
			long guid = m_QieCuoMenNpcs[m_CurrentQueCuoShenFenLevel];
			if (!(WorldManager.Instance.GetEntity(guid) is NpcEntity))
			{
				CreateQieCuoRandomNpc(buchong: true);
			}
			return m_QieCuoMenNpcs[m_CurrentQueCuoShenFenLevel];
		}
		return -1L;
	}

	public bool IsCanQieCuo()
	{
		if (m_LastQieCuoTime == 0.0)
		{
			return true;
		}
		if (Tools.GetRemainDayCount(PlayerQuest.mainQuestTimeSecond - m_LastQieCuoTime) >= 30)
		{
			return true;
		}
		return false;
	}

	public void MenPaiQieCuoGenerateRewardItems()
	{
		if (m_QieCuoRewardItems.Count > 0)
		{
			return;
		}
		int rewardShenFenLevel = Mathf.Clamp(m_CurrentQueCuoShenFenLevel - 1, 1, 4);
		string[] array = (from e in MenPaiZhongMenDaBiPrototype.GetByMenPaiId(m_MenPaiId)
			where e.shenfenLevel == rewardShenFenLevel
			select e).FirstOrDefault().reward1.Split(";");
		for (int num = 0; num < array.Length; num++)
		{
			string[] array2 = array[num].Split("|");
			if (array2.Length < 2 || !int.TryParse(array2[0], out var result) || !int.TryParse(array2[1], out var result2))
			{
				continue;
			}
			List<ShopProto> byGroupId = ShopProto.GetByGroupId(result);
			List<ShopProto> list = new List<ShopProto>();
			foreach (ShopProto item3 in byGroupId)
			{
				ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(item3.itemid);
				if (itemPrototype != null && (itemPrototype.type != 0 || itemPrototype.subType != 1) && (itemPrototype.type != 4 || itemPrototype.subType != 15) && (itemPrototype.type != 4 || itemPrototype.subType != 21) && (itemPrototype.type != 3 || itemPrototype.subType != 16) && item3.level == rewardShenFenLevel)
				{
					list.Add(item3);
				}
			}
			if (list.Count > 0)
			{
				for (int num2 = 0; num2 < result2; num2++)
				{
					ShopProto shopProto = list[UnityEngine.Random.Range(0, list.Count)];
					Item item = new Item(shopProto.itemid, 0, Mathf.CeilToInt((float)shopProto.itemcount / 2f));
					m_QieCuoRewardItems.Add(item);
				}
			}
		}
		Item item2 = new Item(m_MenPaiProptype.menpaidaibiItemId, 0, m_CurrentQueCuoShenFenLevel * 5);
		m_QieCuoRewardItems.Add(item2);
	}

	private void MenPaiQieCuoGetRewardItems()
	{
		PlayerEntity playerEntity = WorldManager.Instance.m_PlayerEntity;
		foreach (Item qieCuoRewardItem in m_QieCuoRewardItems)
		{
			playerEntity.m_itemStorage.CreateAndAddByItemId(qieCuoRewardItem.m_pProtoId, qieCuoRewardItem.GetOverlap()).CreateData(qieCuoRewardItem);
		}
	}

	public List<Item> GetQieCuoRewardItemList()
	{
		return m_QieCuoRewardItems;
	}

	public void StartQieCuo(long qieCuoJiaoHuRenId)
	{
		AppGame.Instance.StartCoroutine(StartQieCuoIE(qieCuoJiaoHuRenId));
	}

	private IEnumerator StartQieCuoIE(long qieCuoJiaoHuRenId)
	{
		int uistate = 0;
		ZhongMenDaBiView obj = MainUILayer.Instance.FindOrElsePushForm("ZhongMenDaBiView") as ZhongMenDaBiView;
		obj.ResetUIQieCuoUI(this);
		obj.m_JiXu = delegate
		{
			uistate = 1;
		};
		obj.m_TaoPao = delegate
		{
			uistate = 2;
		};
		while (uistate != 1)
		{
			if (uistate == 2)
			{
				yield break;
			}
			yield return null;
		}
		BlackScreenView blackScreenView = HintUILayer.Instance.FindOrElsePushForm("BlackScreenView") as BlackScreenView;
		blackScreenView.ShowBlackScreen();
		PlayerController.Instance.m_AllowPlayerAction = false;
		while (blackScreenView.m_IsInShowBlackScreen)
		{
			yield return null;
		}
		MenPaiZhongMenDaBiManager.ShowHideBattleWall(show: true);
		m_PlayerEnterQieCuoPos = PlayerController.Instance.Position;
		MenPaiZhongMenDaBiPrototype menPaiZhongMenDaBiPrototype = MenPaiZhongMenDaBiPrototype.GetByMenPaiId(m_MenPaiId).FirstOrDefault();
		int playerPosSpawnPointId = menPaiZhongMenDaBiPrototype.playerPosSpawnPointId;
		int targetPosSpawnPointId = menPaiZhongMenDaBiPrototype.targetPosSpawnPointId;
		SpawnPointPrototype infoById = SpawnPointPrototype.GetInfoById(playerPosSpawnPointId);
		SpawnPointPrototype infoById2 = SpawnPointPrototype.GetInfoById(targetPosSpawnPointId);
		Vector3 pos = new Vector3(infoById.x, infoById.y, infoById.z);
		Vector3 targetPos = new Vector3(infoById2.x, infoById2.y, infoById2.z);
		PlayerEntity playerEntity = WorldManager.Instance.m_PlayerEntity;
		long guid = m_QieCuoMenNpcs[m_CurrentQueCuoShenFenLevel];
		NpcEntity targetEntity = WorldManager.Instance.GetEntity(guid) as NpcEntity;
		targetEntity.isActive = true;
		targetEntity.savePos = targetPos;
		PlayerController.Instance.m_PlayerStateComponent.EnterState(PlayerStateComponent.MoveState.MS_IDLE);
		yield return TeleportSafePos(pos);
		PlayerController.Instance.FaceTarget(targetPos);
		PlayerController.Instance.m_AllowPlayerAction = true;
		NpcController targetNpcController;
		while (true)
		{
			if (targetEntity.m_UnitController != null)
			{
				targetNpcController = targetEntity.m_UnitController as NpcController;
				if (targetNpcController != null && targetNpcController.m_LoadBodyComplete)
				{
					break;
				}
			}
			yield return null;
		}
		targetNpcController.FaceToHero(isImmil: true);
		targetNpcController.SetPosition(targetPos);
		if (WorldManager.Instance.m_PlayerVMFreeCamera != null && WorldManager.Instance.m_PlayerVMFreeCamera.m_Enable)
		{
			WorldManager.Instance.m_PlayerVMFreeCamera.SetCameraLookTarget(targetPos, 1f);
		}
		else if (CameraControllerNew.Instance != null && CameraControllerNew.Instance.enabled)
		{
			CameraControllerNew.Instance.SetCameraLookTarget(targetPos, 1f);
		}
		blackScreenView.HideBlackScreen();
		while (blackScreenView.m_IsInHideBlackScreen)
		{
			yield return null;
		}
		yield return new WaitForSeconds(1f);
		MenPaiZhongMenDaBiManager.NpcTalk(targetNpcController, RandomTalk.RANDOMTALKTYPE.RT_MenPaiCanQieCuo, -1, delegate
		{
			PlayerController.Instance.m_AllowPlayerAction = false;
			PlayerController.Instance.m_AnimationComponent.PlayQueueAnim("shaoxiang", "idle");
			targetEntity.m_UnitController.m_AnimationComponent.PlayQueueAnim("shaoxiang", "idle");
			CommonTipView.Instance.Counter(delegate
			{
				targetEntity.SetCanBeWin();
				PlayerController.Instance.m_AllowPlayerAction = true;
				playerEntity.m_CanDead = false;
			});
		});
		m_QieCuoJiaoHuRenId = qieCuoJiaoHuRenId;
		m_IsInQieCuo = true;
	}

	public void FinishQieCuo(bool success)
	{
		if (MainViewSettings.X_Instance != null)
		{
			MainViewSettings.X_Instance.canQuickSave = false;
		}
		AppGame.Instance.StartCoroutine(FinishQieCuoIE(success));
	}

	public IEnumerator TeleportSafePos(Vector3 pos)
	{
		PlayerController.Instance.SetPosition(pos, findFhy: false);
		MySceneManager.Instance.StopUnloadAssets();
		MySceneManager.Instance.Update();
		while (MySceneManager.Instance.IsLoading())
		{
			yield return null;
		}
		PlayerController.Instance.SetPosition(pos, findFhy: false);
		WorldManager.Instance.UnloadUnusedAssets();
	}

	private IEnumerator FinishQieCuoIE(bool success)
	{
		yield return new WaitForSeconds(2f);
		BlackScreenView blackScreenView = HintUILayer.Instance.FindOrElsePushForm("BlackScreenView") as BlackScreenView;
		blackScreenView.ShowBlackScreen();
		while (blackScreenView.m_IsInShowBlackScreen)
		{
			yield return null;
		}
		MenPaiZhongMenDaBiManager.ShowHideBattleWall(show: false);
		WorldManager.Instance.ShowHideOtherNpc(show: true);
		long guid = m_QieCuoMenNpcs[m_CurrentQueCuoShenFenLevel];
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(guid) as NpcEntity;
		npcEntity.isActive = false;
		npcEntity.savePos = Vector3.zero;
		if (npcEntity.m_UnitController != null)
		{
			npcEntity.m_UnitController.SetPosition(Vector3.zero);
		}
		yield return null;
		if (m_PlayerEnterQieCuoPos != Vector3.zero)
		{
			yield return TeleportSafePos(m_PlayerEnterQieCuoPos);
		}
		yield return null;
		NpcEntity qiecuojiaohurenEntity = WorldManager.Instance.GetEntity(m_QieCuoJiaoHuRenId) as NpcEntity;
		NpcController qiecuojiaohurenController;
		do
		{
			yield return null;
			qiecuojiaohurenController = qiecuojiaohurenEntity.m_UnitController as NpcController;
		}
		while (!(qiecuojiaohurenController != null) || !qiecuojiaohurenController.m_LoadBodyComplete);
		yield return null;
		blackScreenView.HideBlackScreen();
		while (blackScreenView.m_IsInHideBlackScreen)
		{
			yield return null;
		}
		if (m_CurrentQueCuoShenFenLevel >= 4)
		{
			m_LastQieCuoTime = PlayerQuest.mainQuestTimeSecond;
		}
		if (success)
		{
			m_CurrentQueCuoShenFenLevel = Mathf.Clamp(m_CurrentQueCuoShenFenLevel + 1, 1, 4);
			MenPaiQieCuoGetRewardItems();
			m_QieCuoRewardItems.Clear();
			Singleton<MenPaiManager>.Instance.NpcAddMenPaiHaoGan(WorldManager.Instance.m_PlayerEntity.guid, m_MenPaiId, 1);
			MenPaiZhongMenDaBiManager.NpcTalk(qiecuojiaohurenController, RandomTalk.RANDOMTALKTYPE.RT_MenPaiQieCuoSuccess, -1);
		}
		else
		{
			MenPaiZhongMenDaBiManager.NpcTalk(qiecuojiaohurenController, RandomTalk.RANDOMTALKTYPE.RT_MenPaiQieCuoFail, -1);
		}
		m_QieCuoJiaoHuRenId = 0L;
		m_IsInQieCuo = false;
		if (MainViewSettings.X_Instance != null)
		{
			MainViewSettings.X_Instance.canQuickSave = true;
		}
	}

	private void SetCurrentQieCuoNpcCantAttack()
	{
		long currentQieCuoNpcId = GetCurrentQieCuoNpcId();
		(WorldManager.Instance.GetEntity(currentQieCuoNpcId) as NpcEntity).SetNpcCantBeAttack();
	}

	public void CreateTiaoZhanRandomNpc()
	{
		if (m_TiaoZhanMenNpcs.Count > 0)
		{
			return;
		}
		_ = m_IsTiaoZhanGuo;
		List<MenPaiZhongMenDaBiPrototype> byMenPaiId = MenPaiZhongMenDaBiPrototype.GetByMenPaiId(m_MenPaiId);
		int i;
		for (i = 1; i <= 4; i++)
		{
			MenPaiZhongMenDaBiPrototype menPaiZhongMenDaBiPrototype = byMenPaiId.Where((MenPaiZhongMenDaBiPrototype e) => e.shenfenLevel == i).FirstOrDefault();
			if (menPaiZhongMenDaBiPrototype == null)
			{
				continue;
			}
			int[] targetNpcTemplateIds = menPaiZhongMenDaBiPrototype.targetNpcTemplateIds;
			int npcProtoId = targetNpcTemplateIds[UnityEngine.Random.Range(0, targetNpcTemplateIds.Length)];
			int num = RandomNpcManager.Instance.SingleRefreshByCostomNpcId(menPaiZhongMenDaBiPrototype.targetPosSpawnPointId, npcProtoId, notCreateRelationShip: true, guanqia: false, notAddMenPai: true);
			long num2 = RandomNpcManager.Instance.GetNpcGuidListFirst(num);
			NpcEntity npcEntity = WorldManager.Instance.GetEntity(num2) as NpcEntity;
			npcEntity.savePos = Vector3.zero;
			npcEntity.isActive = false;
			npcEntity.m_bNeedSave = false;
			npcEntity.sectid = -1;
			MenPaiEntity npcMenPai = Singleton<MenPaiManager>.Instance.GetNpcMenPai(npcEntity.guid);
			if (npcMenPai != null && npcMenPai.m_MenPaiId != 0)
			{
				Singleton<MenPaiManager>.Instance.NpcLeaveMenPai(npcEntity.guid, npcMenPai.m_MenPaiId);
			}
			Singleton<MenPaiManager>.Instance.NpcJoinMenPai(npcEntity.guid, m_MenPaiId, i);
			npcEntity.sectid = (short)m_MenPaiId;
			if (npcEntity.m_UnitController != null)
			{
				npcEntity.m_UnitController.SetPosition(Vector3.zero);
			}
			foreach (AttriType value in Enum.GetValues(typeof(AttriType)))
			{
				switch (value)
				{
				case AttriType.HpMax:
				case AttriType.MpMax:
				case AttriType.FieldHp:
				case AttriType.FieldMp:
				case AttriType.Yin:
				case AttriType.Yang:
				case AttriType.Gang:
				case AttriType.Rou:
				case AttriType.Du:
				case AttriType.Dodge:
					continue;
				}
				if ((value < AttriType.FuQi || value > AttriType.HaoShuang) && (value < AttriType.DaoFa || value > AttriType.DaoDe))
				{
					int attriResult = npcEntity.m_AttriManager.GetAttriResult(value, reCal: false);
					if (attriResult > 0)
					{
						npcEntity.m_AttriManager.ModAttri(ATTRI_SOURCE_TYPE.NST_BASE, value, Mathf.RoundToInt((float)attriResult * (1f + 0.2f * (float)m_IsTiaoZhanGuoCiShu)));
					}
				}
			}
			npcEntity.m_AttriManager.SetDirty();
			npcEntity.m_AttriManager.RecoverHpMp();
			m_TiaoZhanMenNpcs[i] = num2;
		}
	}

	public void MenPaiTiaoZhanGenerateRewardItems()
	{
		if (m_TiaoZhanRewardItemsDic.Count > 0)
		{
			return;
		}
		int i = 1;
		if (m_IsTiaoZhanGuo)
		{
			i = 4;
		}
		for (; i <= 4; i++)
		{
			int rewardShenFenLevel = i;
			string[] array = (from e in MenPaiZhongMenDaBiPrototype.GetByMenPaiId(m_MenPaiId)
				where e.shenfenLevel == rewardShenFenLevel
				select e).FirstOrDefault().reward1.Split(";");
			for (int num = 0; num < array.Length; num++)
			{
				string[] array2 = array[num].Split("|");
				if (array2.Length < 2 || !int.TryParse(array2[0], out var result) || !int.TryParse(array2[1], out var result2))
				{
					continue;
				}
				List<ShopProto> byGroupId = ShopProto.GetByGroupId(result);
				List<ShopProto> list = new List<ShopProto>();
				foreach (ShopProto item2 in byGroupId)
				{
					ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(item2.itemid);
					if (itemPrototype != null && (itemPrototype.type != 0 || itemPrototype.subType != 1) && (itemPrototype.type != 4 || itemPrototype.subType != 15) && (itemPrototype.type != 4 || itemPrototype.subType != 21) && (itemPrototype.type != 3 || itemPrototype.subType != 16) && item2.level == rewardShenFenLevel)
					{
						list.Add(item2);
					}
				}
				if (list.Count <= 0)
				{
					continue;
				}
				for (int num2 = 0; num2 < result2; num2++)
				{
					ShopProto shopProto = list[UnityEngine.Random.Range(0, list.Count)];
					Item item = new Item(shopProto.itemid, 0, Mathf.CeilToInt((float)shopProto.itemcount / 2f));
					if (!m_TiaoZhanRewardItemsDic.ContainsKey(rewardShenFenLevel))
					{
						m_TiaoZhanRewardItemsDic[rewardShenFenLevel] = new List<Item>();
					}
					m_TiaoZhanRewardItemsDic[rewardShenFenLevel].Add(item);
				}
			}
		}
	}

	public List<Item> GetTiaoZhanRewardItemList()
	{
		if (m_TiaoZhanRewardItemsDic.ContainsKey(m_CurrentTiaoZhanRound))
		{
			return m_TiaoZhanRewardItemsDic[m_CurrentTiaoZhanRound];
		}
		MenPaiTiaoZhanGenerateRewardItems();
		if (m_TiaoZhanRewardItemsDic.ContainsKey(m_CurrentTiaoZhanRound))
		{
			return m_TiaoZhanRewardItemsDic[m_CurrentTiaoZhanRound];
		}
		return new List<Item>();
	}

	private void MenPaiTiaoZhanSuccessGetRewardItems()
	{
		PlayerEntity playerEntity = WorldManager.Instance.m_PlayerEntity;
		foreach (KeyValuePair<int, List<Item>> item in m_TiaoZhanRewardItemsDic)
		{
			foreach (Item item2 in item.Value)
			{
				playerEntity.m_itemStorage.CreateAndAddByItemId(item2.m_pProtoId, item2.GetOverlap()).CreateData(item2);
			}
		}
	}

	private void MenPaiTiaoZhanFailedGetRewardItems()
	{
		PlayerEntity playerEntity = WorldManager.Instance.m_PlayerEntity;
		for (int i = 1; i < m_CurrentTiaoZhanRound; i++)
		{
			if (!m_TiaoZhanRewardItemsDic.ContainsKey(i))
			{
				continue;
			}
			foreach (Item item in m_TiaoZhanRewardItemsDic[i])
			{
				playerEntity.m_itemStorage.CreateAndAddByItemId(item.m_pProtoId, item.GetOverlap()).CreateData(item);
			}
		}
	}

	public void StartTiaoZhan(long jiaoHuRenId)
	{
		m_TiaoZhanJiaoHuRenId = jiaoHuRenId;
		m_PlayerEnterTiaoZhanPos = PlayerController.Instance.Position;
		m_CurrentTiaoZhanRound = 0;
		if (m_IsTiaoZhanGuo)
		{
			m_CurrentTiaoZhanRound = 3;
		}
		m_IsInTiaoZhan = true;
		CreateTiaoZhanRandomNpc();
		MenPaiTiaoZhanGenerateRewardItems();
		AppGame.Instance.StartCoroutine(StartTiaoZhanIE());
	}

	private IEnumerator StartTiaoZhanIE()
	{
		yield return null;
		NextTiaoZhanRound();
	}

	public void NextTiaoZhanRound()
	{
		AppGame.Instance.StartCoroutine(NextTiaoZhanRoundIE());
	}

	private IEnumerator NextTiaoZhanRoundIE()
	{
		m_CurrentTiaoZhanRound++;
		long guid = m_TiaoZhanMenNpcs[m_CurrentTiaoZhanRound];
		NpcEntity targetEntity = WorldManager.Instance.GetEntity(guid) as NpcEntity;
		m_WaitTiaoZhanViewState = 0;
		ZhongMenDaBiView obj = MainUILayer.Instance.FindOrElsePushForm("ZhongMenDaBiView") as ZhongMenDaBiView;
		obj.ResetUIQieCuoUI(this, isTiaoZhan: true);
		obj.m_JiXu = delegate
		{
			m_WaitTiaoZhanViewState = 1;
		};
		obj.m_TaoPao = delegate
		{
			m_WaitTiaoZhanViewState = 2;
		};
		while (m_WaitTiaoZhanViewState == 0)
		{
			yield return null;
		}
		if (m_WaitTiaoZhanViewState == 2)
		{
			HideCurrentTiaoZhanNpc();
			FinishTiaoZhan(success: false, force: true);
			yield break;
		}
		BlackScreenView blackScreenView = HintUILayer.Instance.FindOrElsePushForm("BlackScreenView") as BlackScreenView;
		blackScreenView.ShowBlackScreen();
		PlayerController.Instance.m_AllowPlayerAction = false;
		while (blackScreenView.m_IsInShowBlackScreen)
		{
			yield return null;
		}
		HideCurrentTiaoZhanNpc();
		MenPaiZhongMenDaBiManager.ShowHideBattleWall(show: true);
		MenPaiZhongMenDaBiPrototype menPaiZhongMenDaBiPrototype = MenPaiZhongMenDaBiPrototype.GetByMenPaiId(m_MenPaiId).FirstOrDefault();
		int playerPosSpawnPointId = menPaiZhongMenDaBiPrototype.playerPosSpawnPointId;
		int targetPosSpawnPointId = menPaiZhongMenDaBiPrototype.targetPosSpawnPointId;
		SpawnPointPrototype infoById = SpawnPointPrototype.GetInfoById(playerPosSpawnPointId);
		SpawnPointPrototype infoById2 = SpawnPointPrototype.GetInfoById(targetPosSpawnPointId);
		Vector3 pos = new Vector3(infoById.x, infoById.y, infoById.z);
		Vector3 targetPos = new Vector3(infoById2.x, infoById2.y, infoById2.z);
		PlayerEntity playerEntity = WorldManager.Instance.m_PlayerEntity;
		NpcController targetNpcController = null;
		PlayerController.Instance.m_PlayerStateComponent.EnterState(PlayerStateComponent.MoveState.MS_IDLE);
		yield return TeleportSafePos(pos);
		PlayerController.Instance.FaceTarget(targetPos);
		PlayerController.Instance.m_AllowPlayerAction = true;
		targetEntity.isActive = true;
		targetEntity.savePos = targetPos;
		WorldManager.Instance.CreateObject(targetEntity);
		while (true)
		{
			if (targetEntity.m_UnitController != null)
			{
				targetNpcController = targetEntity.m_UnitController as NpcController;
				if (targetNpcController != null && targetNpcController.m_LoadBodyComplete)
				{
					break;
				}
			}
			yield return null;
		}
		targetNpcController.FaceToHero(isImmil: true);
		targetNpcController.SetPosition(targetPos);
		if (WorldManager.Instance.m_PlayerVMFreeCamera != null && WorldManager.Instance.m_PlayerVMFreeCamera.m_Enable)
		{
			WorldManager.Instance.m_PlayerVMFreeCamera.SetCameraLookTarget(targetPos, 1f);
		}
		else if (CameraControllerNew.Instance != null && CameraControllerNew.Instance.enabled)
		{
			CameraControllerNew.Instance.SetCameraLookTarget(targetPos, 1f);
		}
		blackScreenView.HideBlackScreen();
		while (blackScreenView.m_IsInHideBlackScreen)
		{
			yield return null;
		}
		yield return new WaitForSeconds(1f);
		MenPaiZhongMenDaBiManager.NpcTalk(targetNpcController, RandomTalk.RANDOMTALKTYPE.RT_MenPaiCanTiaoZhan, -1, delegate
		{
			PlayerController.Instance.m_AllowPlayerAction = false;
			PlayerController.Instance.m_AnimationComponent.PlayQueueAnim("shaoxiang", "idle");
			targetNpcController.m_AnimationComponent.PlayQueueAnim("shaoxiang", "idle");
			CommonTipView.Instance.Counter(delegate
			{
				targetEntity.SetCanBeWin();
				PlayerController.Instance.m_AllowPlayerAction = true;
				playerEntity.m_CanDead = false;
			});
		});
		yield return null;
	}

	public void FinishTiaoZhan(bool success, bool force = false)
	{
		if (MainViewSettings.X_Instance != null)
		{
			MainViewSettings.X_Instance.canQuickSave = false;
		}
		AppGame.Instance.StartCoroutine(FinishTiaoZhanIE(success, force));
	}

	private IEnumerator FinishTiaoZhanIE(bool success, bool force = false)
	{
		if (!force)
		{
			yield return new WaitForSeconds(2f);
		}
		m_IsInTiaoZhan = false;
		BlackScreenView blackScreenView = null;
		if (m_CurrentTiaoZhanRound > 1)
		{
			blackScreenView = HintUILayer.Instance.FindOrElsePushForm("BlackScreenView") as BlackScreenView;
			blackScreenView.ShowBlackScreen();
			while (blackScreenView.m_IsInShowBlackScreen)
			{
				yield return null;
			}
		}
		HideCurrentTiaoZhanNpc();
		MenPaiZhongMenDaBiManager.ShowHideBattleWall(show: false);
		WorldManager.Instance.ShowHideOtherNpc(show: true);
		yield return null;
		if (m_PlayerEnterTiaoZhanPos != Vector3.zero)
		{
			yield return TeleportSafePos(m_PlayerEnterTiaoZhanPos);
		}
		yield return null;
		NpcEntity qiecuojiaohurenEntity = WorldManager.Instance.GetEntity(m_TiaoZhanJiaoHuRenId) as NpcEntity;
		NpcController qiecuojiaohurenController;
		do
		{
			yield return null;
			qiecuojiaohurenController = qiecuojiaohurenEntity.m_UnitController as NpcController;
		}
		while (!(qiecuojiaohurenController != null) || !qiecuojiaohurenController.m_LoadBodyComplete);
		yield return null;
		if (blackScreenView != null)
		{
			blackScreenView.HideBlackScreen();
			while (blackScreenView.m_IsInHideBlackScreen)
			{
				yield return null;
			}
		}
		if (success)
		{
			MenPaiZhongMenDaBiManager.NpcTalk(qiecuojiaohurenController, RandomTalk.RANDOMTALKTYPE.RT_MenPaiTiaoZhanSuccess, -1);
			MenPaiTiaoZhanSuccessGetRewardItems();
			foreach (KeyValuePair<int, long> tiaoZhanMenNpc in m_TiaoZhanMenNpcs)
			{
				long value = tiaoZhanMenNpc.Value;
				Singleton<MenPaiManager>.Instance.NpcLeaveMenPai(value, m_MenPaiId);
			}
			m_TiaoZhanMenNpcs.Clear();
			m_TiaoZhanRewardItemsDic.Clear();
			m_IsTiaoZhanGuo = true;
			m_IsTiaoZhanGuoCiShu++;
		}
		else
		{
			if (!force)
			{
				MenPaiZhongMenDaBiManager.NpcTalk(qiecuojiaohurenController, RandomTalk.RANDOMTALKTYPE.RT_MenPaiTiaoZhanFail, -1);
			}
			MenPaiTiaoZhanFailedGetRewardItems();
			foreach (KeyValuePair<int, long> tiaoZhanMenNpc2 in m_TiaoZhanMenNpcs)
			{
				long value2 = tiaoZhanMenNpc2.Value;
				Singleton<MenPaiManager>.Instance.NpcLeaveMenPai(value2, m_MenPaiId);
			}
			m_TiaoZhanMenNpcs.Clear();
			m_TiaoZhanRewardItemsDic.Clear();
		}
		yield return null;
		if (MainViewSettings.X_Instance != null)
		{
			MainViewSettings.X_Instance.canQuickSave = true;
		}
	}

	private void HideCurrentTiaoZhanNpc()
	{
		foreach (KeyValuePair<int, long> tiaoZhanMenNpc in m_TiaoZhanMenNpcs)
		{
			long value = tiaoZhanMenNpc.Value;
			NpcEntity npcEntity = WorldManager.Instance.GetEntity(value) as NpcEntity;
			npcEntity.isActive = false;
			npcEntity.savePos = Vector3.zero;
			if (npcEntity.m_UnitController != null)
			{
				npcEntity.m_UnitController.SetPosition(Vector3.zero);
			}
		}
	}

	private void SetCurrentTiaoZhanNpcCantAttack()
	{
		long guid = m_TiaoZhanMenNpcs[m_CurrentTiaoZhanRound];
		(WorldManager.Instance.GetEntity(guid) as NpcEntity).SetNpcCantBeAttack();
	}

	public long GetCurrentTiaoZhanNpc()
	{
		return m_TiaoZhanMenNpcs[m_CurrentTiaoZhanRound];
	}

	public MenPaiGetGongZiResult IsNpcCanGetCurMonthGongZi(long npcGuid)
	{
		MenPaiGetGongZiResult result = MenPaiGetGongZiResult.CanGet;
		if (m_MenPaiGongZiInfos.TryGetValue(npcGuid, out var value))
		{
			PlayerEntity playerEntity = WorldManager.Instance.m_PlayerEntity;
			int gameTimeYear = playerEntity.m_GameTimeYear;
			int gameTimeMonth = playerEntity.m_GameTimeMonth;
			MenPaiGongZiInfo menPaiGongZiInfo = value.LastOrDefault();
			if (menPaiGongZiInfo.year == gameTimeYear && menPaiGongZiInfo.month == gameTimeMonth && menPaiGongZiInfo.isGet)
			{
				return MenPaiGetGongZiResult.Geted;
			}
			if (menPaiGongZiInfo.year <= gameTimeYear && menPaiGongZiInfo.month <= gameTimeMonth && !menPaiGongZiInfo.isEntrustFinished)
			{
				return MenPaiGetGongZiResult.NotFinishEntrust;
			}
			if (menPaiGongZiInfo.year <= gameTimeYear && menPaiGongZiInfo.month <= gameTimeMonth && menPaiGongZiInfo.isEntrustFailed)
			{
				return MenPaiGetGongZiResult.FailedEntrust;
			}
		}
		return result;
	}

	public MenPaiGetGongZiResult NpcGetCurMonthGongZi(long npcGuid, long entrustNpcId)
	{
		if (!WorldManager.Instance.IsPlayer(npcGuid))
		{
			return MenPaiGetGongZiResult.CantGet;
		}
		MenPaiGetGongZiResult menPaiGetGongZiResult = IsNpcCanGetCurMonthGongZi(npcGuid);
		if (menPaiGetGongZiResult != MenPaiGetGongZiResult.CanGet)
		{
			return menPaiGetGongZiResult;
		}
		PlayerEntity playerEntity = WorldManager.Instance.m_PlayerEntity;
		int gameTimeYear = playerEntity.m_GameTimeYear;
		int gameTimeMonth = playerEntity.m_GameTimeMonth;
		int gameTimeDay = playerEntity.m_GameTimeDay;
		MenPaiGongZiInfo menPaiGongZiInfo = null;
		if (m_MenPaiGongZiInfos.TryGetValue(npcGuid, out var value))
		{
			foreach (MenPaiGongZiInfo item in value)
			{
				if (item.year == gameTimeYear && item.month == gameTimeMonth && !item.isGet)
				{
					menPaiGongZiInfo = item;
					break;
				}
			}
		}
		else
		{
			value = new List<MenPaiGongZiInfo>();
			m_MenPaiGongZiInfos[npcGuid] = value;
		}
		if (menPaiGongZiInfo != null)
		{
			menPaiGongZiInfo.day = gameTimeDay;
			menPaiGongZiInfo.isGet = true;
		}
		else
		{
			MenPaiGongZiInfo menPaiGongZiInfo2 = new MenPaiGongZiInfo();
			menPaiGongZiInfo2.year = gameTimeYear;
			menPaiGongZiInfo2.month = gameTimeMonth;
			menPaiGongZiInfo2.day = gameTimeDay;
			menPaiGongZiInfo2.isGet = true;
			value.Add(menPaiGongZiInfo2);
		}
		MenPaiMenType menPaiMenType = GetNpcMenPaiMenType(npcGuid);
		MenPaiGongZiPrototype menPaiGongZiPrototype = (from e in MenPaiGongZiPrototype.GetByMenPaiId(m_MenPaiId)
			where e.shenfenLevel == (int)menPaiMenType
			select e).FirstOrDefault();
		if (menPaiGongZiPrototype != null)
		{
			string[] array = menPaiGongZiPrototype.addItems.Split(";");
			for (int num = 0; num < array.Length; num++)
			{
				string[] array2 = array[num].Split("|");
				if (array2.Length >= 3 && int.TryParse(array2[0], out var result) && int.TryParse(array2[1], out var result2) && int.TryParse(array2[2], out var result3))
				{
					if (result2 != 0)
					{
						WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(result2, result3);
					}
					else if (result != 0)
					{
						LootMgr.Instance.LootItemsByGroupId(result, 10000f, isFromCaiJi: false, 0, result3);
					}
				}
			}
			if (menPaiGongZiPrototype.xuanshangEntrustGroupId > 0)
			{
				AcceptGongZiQuest(npcGuid, entrustNpcId);
			}
		}
		else if (Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("门派id:{} shenfenLevel:{},没有配置 MenPaiGongZiPrototype", m_MenPaiId, (int)menPaiMenType);
		}
		return menPaiGetGongZiResult;
	}

	public void AcceptGongZiQuest(long npcGuid, long entrustNpcId)
	{
		PlayerEntity playerEntity = WorldManager.Instance.m_PlayerEntity;
		int gameTimeYear = playerEntity.m_GameTimeYear;
		int gameTimeMonth = playerEntity.m_GameTimeMonth;
		int gameTimeDay = playerEntity.m_GameTimeDay;
		MenPaiMenType menPaiMenType = GetNpcMenPaiMenType(npcGuid);
		MenPaiGongZiPrototype menPaiGongZiPrototype = (from e in MenPaiGongZiPrototype.GetByMenPaiId(m_MenPaiId)
			where e.shenfenLevel == (int)menPaiMenType
			select e).FirstOrDefault();
		if (menPaiGongZiPrototype != null)
		{
			NpcEntity obj = WorldManager.Instance.GetEntity(entrustNpcId) as NpcEntity;
			obj.m_EntrustManager.m_FromMenPaiId = m_MenPaiId;
			obj.m_EntrustManager.m_FromMenPaiNpcId = npcGuid;
			obj.m_EntrustManager.m_MenPaiEntrustYear = gameTimeYear;
			obj.m_EntrustManager.m_MenPaiEntrustMonth = gameTimeMonth;
			obj.m_EntrustManager.m_MenPaiEntrustDay = gameTimeDay;
			obj.m_EntrustManager.ForceSetWaitEntrust(menPaiGongZiPrototype.xuanshangEntrustGroupId);
			obj.m_EntrustManager.OnNpcChatEntrust(null, skipMaxLimit: true);
		}
	}

	public void ClearNpcGongZiInfo(long npcGuid)
	{
		m_MenPaiGongZiInfos.Remove(npcGuid);
	}

	public void OnEntrustFailed(EntrustManager entrustManager)
	{
		if (entrustManager.m_FromMenPaiId != 0 && entrustManager.m_FromMenPaiId == m_MenPaiId && m_MenPaiGongZiInfos.TryGetValue(entrustManager.m_FromMenPaiNpcId, out var value))
		{
			MenPaiGongZiInfo menPaiGongZiInfo = value.LastOrDefault();
			if (menPaiGongZiInfo != null)
			{
				menPaiGongZiInfo.isEntrustFinished = true;
				menPaiGongZiInfo.isEntrustFailed = true;
				(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).PopTiShiMsg(string.Format(LocalString.menpaifenglu, m_MenPaiProptype.name));
				HintUILayer.Instance.PopGetItemMsg(string.Format(LocalString.menpaifenglu, m_MenPaiProptype.name));
				Singleton<MenPaiManager>.Instance.NpcAddMenPaiHaoGan(entrustManager.m_FromMenPaiNpcId, m_MenPaiId, UnityEngine.Random.Range(-5, -1));
			}
		}
	}

	public void OnEntrustFinished(EntrustManager entrustManager)
	{
		if (entrustManager.m_FromMenPaiId != 0 && entrustManager.m_FromMenPaiId == m_MenPaiId && m_MenPaiGongZiInfos.TryGetValue(entrustManager.m_FromMenPaiNpcId, out var value))
		{
			MenPaiGongZiInfo menPaiGongZiInfo = value.LastOrDefault();
			if (menPaiGongZiInfo != null)
			{
				menPaiGongZiInfo.isEntrustFinished = true;
				menPaiGongZiInfo.isEntrustFailed = false;
				(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).PopTiShiMsg(string.Format(LocalString.menpaifenglu2, m_MenPaiProptype.name));
				HintUILayer.Instance.PopGetItemMsg(string.Format(LocalString.menpaifenglu2, m_MenPaiProptype.name));
				Singleton<MenPaiManager>.Instance.NpcAddMenPaiHaoGan(entrustManager.m_FromMenPaiNpcId, m_MenPaiId, 1);
			}
		}
	}

	public void OnNpcWin(UnitController attacker, UnitController unitController)
	{
		if (m_IsInQieCuo && attacker != null && unitController != null)
		{
			long num = m_QieCuoMenNpcs[m_CurrentQueCuoShenFenLevel];
			if (WorldManager.Instance.IsPlayer(attacker.guid) && unitController.guid == num)
			{
				SetCurrentQieCuoNpcCantAttack();
				MenPaiZhongMenDaBiManager.NpcTalk(unitController as NpcController, RandomTalk.RANDOMTALKTYPE.RT_MenPaiZhongMenDaBi_DuiHua, 5001500, delegate
				{
					FinishQieCuo(success: true);
				});
			}
			else if (WorldManager.Instance.IsPlayer(unitController.guid) && attacker.guid == num)
			{
				SetCurrentQieCuoNpcCantAttack();
				MenPaiZhongMenDaBiManager.NpcTalk(attacker as NpcController, RandomTalk.RANDOMTALKTYPE.RT_MenPaiZhongMenDaBi_DuiHua, 5001600, delegate
				{
					FinishQieCuo(success: false);
				});
			}
		}
		if (!m_IsInTiaoZhan || !(attacker != null) || !(unitController != null) || !m_TiaoZhanMenNpcs.ContainsKey(m_CurrentTiaoZhanRound))
		{
			return;
		}
		long num2 = m_TiaoZhanMenNpcs[m_CurrentTiaoZhanRound];
		if (WorldManager.Instance.IsPlayer(attacker.guid) && unitController.guid == num2)
		{
			SetCurrentTiaoZhanNpcCantAttack();
			MenPaiZhongMenDaBiManager.NpcTalk(unitController as NpcController, RandomTalk.RANDOMTALKTYPE.RT_MenPaiZhongMenDaBi_DuiHua, 5001500, delegate
			{
				if (m_CurrentTiaoZhanRound >= 4)
				{
					FinishTiaoZhan(success: true);
				}
				else
				{
					NextTiaoZhanRound();
				}
			});
		}
		else if (WorldManager.Instance.IsPlayer(unitController.guid) && attacker.guid == num2)
		{
			SetCurrentTiaoZhanNpcCantAttack();
			MenPaiZhongMenDaBiManager.NpcTalk(attacker as NpcController, RandomTalk.RANDOMTALKTYPE.RT_MenPaiZhongMenDaBi_DuiHua, 5001500, delegate
			{
				FinishTiaoZhan(success: false);
			});
		}
	}

	public void OnMenPaiWarStop()
	{
		SoldierManager.ClearSoldierTeam(isWarStop: true);
		AttriManager.ClearAttri();
		QuestManager.RemoveWarQuest();
		menpaiNpcWorkDir.Clear();
		menpaiBuildDir.Clear();
		NpcEntity npcEntity = null;
		while (menPaiWorkerList.Count > 0)
		{
			npcEntity = WorldManager.Instance.GetEntity(menPaiWorkerList[0]) as NpcEntity;
			menPaiWorkerList.RemoveAt(0);
			if (npcEntity.IsRandomNpc())
			{
				WorldManager.Instance.RemoveEntity(npcEntity.guid, force: true);
			}
			Singleton<MenPaiManager>.Instance.NpcLeaveMenPai(npcEntity.guid, m_MenPaiId);
		}
		MainMenPaiId = BaseMainMenPaiId;
	}

	public Dictionary<long, Item> GetPaiBieXuanShangRewards()
	{
		if (_paiBieXuangShangRewardsInitTime == 0.0 || PlayerQuest.mainQuestTimeSecond - _paiBieXuangShangRewardsInitTime >= GetPaiBieXuanShangRewardsRefreshTime())
		{
			RefreshPaiBieXuanShangRewards();
		}
		return _paiBieXuanShangRewardItems;
	}

	private void RefreshPaiBieXuanShangRewards()
	{
		_paiBieXuanShangRewardItems.Clear();
		if (!MenPaiShopTable.MMenPaiShopDic.TryGetValue(m_MenPaiId, out var value))
		{
			return;
		}
		int num = 0;
		foreach (KeyValuePair<int, MenPaiShopTable> item in value.OrderBy((KeyValuePair<int, MenPaiShopTable> pair) => pair.Key).ToDictionary((KeyValuePair<int, MenPaiShopTable> pair) => pair.Key, (KeyValuePair<int, MenPaiShopTable> pair) => pair.Value))
		{
			int num2 = 0;
			List<ShopProto> byGroupId = ShopProto.GetByGroupId(item.Value.shopId);
			if (byGroupId.Count > 0)
			{
				while (num2 < 5)
				{
					num2++;
					ShopProto shopProto = byGroupId[UnityEngine.Random.Range(0, byGroupId.Count)];
					if (!_paiBieXuanShangRewardItems.ContainsKey(shopProto.id))
					{
						Item value2 = Singleton<ShopStoreSystem>.Instance.CreateItemByShopPrototype(shopProto);
						_paiBieXuanShangRewardItems.Add(shopProto.id, value2);
						break;
					}
				}
			}
			if (byGroupId.Count == 0 || num2 >= 5)
			{
				_paiBieXuanShangRewardItems.Add(--num, null);
			}
		}
		_paiBieXuangShangRewardsInitTime = PlayerQuest.mainQuestTimeSecond;
	}

	private double GetPaiBieXuanShangRewardsRefreshTime()
	{
		if (_paiBieXuangShangRewardsRefreshTime <= 0.0 && MenPaiShopTable.MMenPaiShopDic.TryGetValue(m_MenPaiId, out var value) && value.Count > 0)
		{
			List<ShopProto> byGroupId = ShopProto.GetByGroupId(value.First().Value.shopId);
			if (byGroupId.Count > 0)
			{
				_paiBieXuangShangRewardsRefreshTime = byGroupId[0].refreshtime;
			}
		}
		return _paiBieXuangShangRewardsRefreshTime;
	}

	public void ChangePaiBieXuanShangReward(long shopId, int count)
	{
		if (_paiBieXuanShangRewardItems.TryGetValue(shopId, out var value))
		{
			int b = value.GetOverlap() + count;
			b = Mathf.Max(0, b);
			value.SetOverlap(b);
		}
	}

	public int GetPaiBieXuanShangRewardCount(long shopId)
	{
		if (_paiBieXuanShangRewardItems.TryGetValue(shopId, out var value))
		{
			return value.GetOverlap();
		}
		return 0;
	}

	public float GetPaiBieXuanShangRewardsRefreshRemainTime()
	{
		float num = (float)GetPaiBieXuanShangRewardsRefreshTime();
		float num2 = (float)(PlayerQuest.mainQuestTimeSecond - _paiBieXuangShangRewardsInitTime);
		return Mathf.Max(num - num2, 0f);
	}

	public void UpdateMenPaiBuild()
	{
		using (sUpdateMenPaiBuild.Auto())
		{
			foreach (KeyValuePair<long, BuildEntity> item in _BuildEntityDir)
			{
				BuildEntity value = item.Value;
				BuildPrototype buildPrototype = value.GetBuildPrototype();
				value.ModMenPaiAttri();
				if (buildPrototype.parentType != 0)
				{
					List<BuildEntity> buildsByData = GetBuildsByData(buildPrototype);
					for (int i = 0; i < buildsByData.Count; i++)
					{
						buildsByData[i].ModMenPaiAttri(buildPrototype.misvalue3);
					}
				}
			}
		}
	}

	public List<BuildEntity> GetBuildsByData(BuildPrototype _data)
	{
		List<BuildEntity> list = new List<BuildEntity>();
		foreach (KeyValuePair<long, BuildEntity> item in _BuildEntityDir)
		{
			if (item.Value.GetBuildPrototype().type == _data.parentType)
			{
				list.Add(item.Value);
			}
		}
		return list;
	}

	public void AddBuildEntity(BuildEntity _build)
	{
		BuildPrototype buildPrototype = _build.GetBuildPrototype();
		if (buildPrototype.type == -1)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogFormat(LocalString.basebuild);
			}
		}
		else if ((buildPrototype.Hide() || WorldManager.Instance.m_PlayerEntity.m_BuildGUidList.Contains(_build.guid)) && !_BuildEntityDir.ContainsKey(_build.guid))
		{
			_BuildEntityDir[_build.guid] = _build;
		}
	}

	public void RemoveBuildEntity(BuildEntity build)
	{
		if (build.GetBuildPrototype().type != -1 && _BuildEntityDir.ContainsKey(build.guid))
		{
			_BuildEntityDir.Remove(build.guid);
		}
	}

	public void ClearBuildEntity()
	{
		List<long> list = new List<long>();
		foreach (KeyValuePair<long, BuildEntity> item in _BuildEntityDir)
		{
			if (!item.Value.GetBuildPrototype().Hide())
			{
				list.Add(item.Key);
			}
		}
		foreach (long item2 in list)
		{
			_BuildEntityDir.Remove(item2);
		}
	}

	public List<BuildEntity> GetBuildEntityByType(BuildType _type)
	{
		List<BuildEntity> list = new List<BuildEntity>();
		foreach (KeyValuePair<long, BuildEntity> item in _BuildEntityDir)
		{
			if (item.Value.GetBuildPrototype().type == (int)_type)
			{
				list.Add(item.Value);
			}
		}
		return list;
	}

	public void BuildOutput()
	{
	}

	public void Save(JsonWriterWrap baseData)
	{
		baseData.WriteProperty("m_MenPaiId", m_MenPaiId);
		if (m_NpcHaoGan.Count > 0)
		{
			baseData.WritePropertyJson("m_NpcHaoGan", m_NpcHaoGan);
		}
		baseData.WriteProperty("m_MainMenPaiId", m_MainMenPaiId);
		if (Tools.IsStrAvailable(_NewName))
		{
			baseData.WriteProperty("_NewName", _NewName);
		}
		if (m_MenNpcs.Count > 0)
		{
			baseData.WritePropertyJson("m_MenNpcsKeys", m_MenNpcs.Keys.ToList());
			foreach (KeyValuePair<int, List<long>> menNpc in m_MenNpcs)
			{
				int key = menNpc.Key;
				List<long> value = menNpc.Value;
				string name = $"m_MenNpcsKeys_{key}";
				baseData.WritePropertyJson(name, value);
			}
		}
		if (m_DiDuiMenPaiIds.Count > 0)
		{
			baseData.WritePropertyJson("m_DiDuiMenPaiIds", m_DiDuiMenPaiIds);
		}
		if (m_HaoYouMenPaiIds.Count > 0)
		{
			baseData.WritePropertyJson("m_HaoYouMenPaiIds", m_HaoYouMenPaiIds);
		}
		if (m_MenPaiGongZiInfos.Count > 0)
		{
			baseData.WritePropertyJson("m_MenPaiGongZiInfosKeys", m_MenPaiGongZiInfos.Keys.ToList());
			foreach (KeyValuePair<long, List<MenPaiGongZiInfo>> menPaiGongZiInfo in m_MenPaiGongZiInfos)
			{
				long key2 = menPaiGongZiInfo.Key;
				List<MenPaiGongZiInfo> value2 = menPaiGongZiInfo.Value;
				string name2 = $"m_MenPaiGongZiInfosKeys_{key2}";
				baseData.WritePropertyJson(name2, value2);
			}
		}
		if (m_QieCuoMenNpcs.Count > 0)
		{
			baseData.WritePropertyJson("m_QieCuoMenNpcs", m_QieCuoMenNpcs);
		}
		baseData.WriteProperty("m_CurrentQueCuoShenFenLevel", m_CurrentQueCuoShenFenLevel);
		baseData.WriteProperty("m_IsInQieCuo", m_IsInQieCuo);
		if (m_QieCuoRewardItems.Count > 0)
		{
			baseData.WriteProperty("m_QieCuoRewardItems_Count", m_QieCuoRewardItems.Count);
			for (int i = 0; i < m_QieCuoRewardItems.Count; i++)
			{
				JsonWriterWrap jsonWriterWrap = baseData.NewJsonData("m_QieCuoRewardItems_" + i);
				jsonWriterWrap.WriteObjectStart();
				m_QieCuoRewardItems[i].Save(jsonWriterWrap);
				jsonWriterWrap.WriteEndObject();
			}
		}
		baseData.WriteProperty("m_LastQieCuoTime", m_LastQieCuoTime.ToString());
		baseData.WriteProperty("m_QieCuoJiaoHuRenId", m_QieCuoJiaoHuRenId);
		baseData.WriteProperty("m_IsTiaoZhanGuo", m_IsTiaoZhanGuo);
		baseData.WriteProperty("m_IsTiaoZhanGuoCiShu", m_IsTiaoZhanGuoCiShu);
		if (menpaiEntrustList.Count > 0)
		{
			baseData.WritePropertyJson("menpaiEntrustList", menpaiEntrustList);
		}
		baseData.WriteProperty("entrustPingFen", entrustPingFen);
		baseData.WriteProperty("menpaiEntrustNpc", menpaiEntrustNpc);
		baseData.WriteProperty("m_CurEventMenPai", m_CurEventMenPai);
		baseData.WriteProperty("m_WarState", (int)m_WarState);
		baseData.WriteProperty("m_WarEevnt", (int)m_WarEevnt);
		baseData.WriteProperty("m_WarEventWaitTime", (int)m_WarEventWaitTime);
		if (m_QuestManager != null)
		{
			QuestManager.Save(baseData);
		}
		if (m_AttriManager != null)
		{
			AttriManager.Save(baseData);
		}
		if (m_SoldierManager != null)
		{
			SoldierManager.Save(baseData);
		}
		if (menpaiNpcWorkDir.Count > 0)
		{
			baseData.WritePropertyJson("menpaiNpcWorkDir_Keys", menpaiNpcWorkDir.Keys.ToList());
			foreach (KeyValuePair<int, List<long>> item in menpaiNpcWorkDir)
			{
				string name3 = $"menpaiNpcWorkDir_{item.Key}";
				baseData.WritePropertyJson(name3, item.Value);
			}
		}
		if (menpaiBuildDir.Count > 0)
		{
			baseData.WritePropertyJson("menpaiBuildDir", menpaiBuildDir);
		}
		if (_paiBieXuanShangRewardItems.Count > 0)
		{
			JsonWriterWrap jsonWriterWrap2 = baseData.NewJsonData("paiBieXuanShangRewardItems");
			jsonWriterWrap2.WriteObjectStart();
			int num = 0;
			List<long> list = new List<long>();
			foreach (KeyValuePair<long, Item> paiBieXuanShangRewardItem in _paiBieXuanShangRewardItems)
			{
				if (paiBieXuanShangRewardItem.Key > 0 && paiBieXuanShangRewardItem.Value.GetItemPro() != null)
				{
					num++;
					JsonWriterWrap jsonWriterWrap3 = jsonWriterWrap2.NewJsonData(paiBieXuanShangRewardItem.Key.ToString());
					jsonWriterWrap3.WriteObjectStart();
					paiBieXuanShangRewardItem.Value.Save(jsonWriterWrap3);
					jsonWriterWrap3.WriteEndObject();
					list.Add(paiBieXuanShangRewardItem.Key);
				}
			}
			jsonWriterWrap2.WritePropertyJson("keys", list);
			jsonWriterWrap2.WriteProperty("count", num);
			jsonWriterWrap2.WriteEndObject();
		}
		if (_paiBieXuangShangRewardsInitTime > 0.0)
		{
			baseData.WriteProperty("paiBieXuanShangRewardsInitTime", _paiBieXuangShangRewardsInitTime);
		}
	}

	public void Load(JsonData baseData)
	{
		m_NpcHaoGan.Clear();
		m_MenNpcs.Clear();
		menpaiNpcWorkDir.Clear();
		menpaiBuildDir.Clear();
		_BuildEntityDir.Clear();
		if (baseData.ContainsKey("m_MenPaiId"))
		{
			m_MenPaiId = (int)baseData["m_MenPaiId"];
			m_MenPaiProptype = MenPai.GetInfoById(m_MenPaiId);
			InitDiDuiHaoYouMenPaiIds();
			InitPlayerHaoGan(isNewGame: false);
		}
		if (baseData.ContainsKey("m_MainMenPaiId"))
		{
			m_MainMenPaiId = (int)baseData["m_MainMenPaiId"];
			if (m_MenPaiId != 0 && m_MainMenPaiId == 0 && BaseMainMenPaiId > 0)
			{
				m_MainMenPaiId = BaseMainMenPaiId;
			}
		}
		else if (m_MenPaiId != 0)
		{
			MapAreaShiLiPrototype infoByID = MapAreaShiLiPrototype.GetInfoByID(m_MenPaiId);
			if (infoByID != null && MapAreaShiLiPrototype.mTemplateList.ContainsKey(infoByID.menpai))
			{
				m_MainMenPaiId = infoByID.menpai;
			}
		}
		if (baseData.ContainsKey("_NewName"))
		{
			_NewName = baseData["_NewName"].ToString();
		}
		if (baseData.ContainsKey("m_NpcHaoGan"))
		{
			m_NpcHaoGan = JsonMapper.ToObject<Dictionary<long, int>>(baseData["m_NpcHaoGan"].ToString());
		}
		m_NpcHaoGan = m_NpcHaoGan.ToDictionary((KeyValuePair<long, int> kvp) => kvp.Key, (KeyValuePair<long, int> kvp) => Math.Clamp(kvp.Value, -100, 100));
		if (baseData.ContainsKey("m_MenNpcsKeys"))
		{
			foreach (int item2 in JsonMapper.ToObject<List<int>>(baseData["m_MenNpcsKeys"].ToString()))
			{
				string text = $"m_MenNpcsKeys_{item2}";
				if (baseData.ContainsKey(text))
				{
					List<long> value = JsonMapper.ToObject<List<long>>(baseData[text].ToString());
					m_MenNpcs[item2] = value;
				}
			}
		}
		if (baseData.ContainsKey("menpaiEntrustList"))
		{
			menpaiEntrustList = JsonMapper.ToObject<List<long>>(baseData["menpaiEntrustList"].ToString());
		}
		if (baseData.ContainsKey("menpaiEntrustNpc"))
		{
			menpaiEntrustNpc = (int)baseData["menpaiEntrustNpc"];
		}
		if (baseData.ContainsKey("entrustPingFen"))
		{
			entrustPingFen = (int)baseData["entrustPingFen"];
		}
		if (baseData.ContainsKey("m_DiDuiMenPaiIds"))
		{
			m_DiDuiMenPaiIds = JsonMapper.ToObject<List<int>>(baseData["m_DiDuiMenPaiIds"].ToString());
		}
		if (baseData.ContainsKey("m_HaoYouMenPaiIds"))
		{
			m_HaoYouMenPaiIds = JsonMapper.ToObject<List<int>>(baseData["m_HaoYouMenPaiIds"].ToString());
		}
		if (baseData.ContainsKey("m_MenPaiGongZiInfosKeys"))
		{
			foreach (int item3 in JsonMapper.ToObject<List<int>>(baseData["m_MenPaiGongZiInfosKeys"].ToString()))
			{
				string text2 = $"m_MenPaiGongZiInfosKeys_{item3}";
				if (baseData.ContainsKey(text2))
				{
					List<MenPaiGongZiInfo> value2 = JsonMapper.ToObject<List<MenPaiGongZiInfo>>(baseData[text2].ToString());
					m_MenPaiGongZiInfos[item3] = value2;
				}
			}
		}
		if (baseData.ContainsKey("m_QieCuoMenNpcs"))
		{
			m_QieCuoMenNpcs = JsonMapper.ToObject<Dictionary<int, long>>(baseData["m_QieCuoMenNpcs"].ToString());
		}
		if (baseData.ContainsKey("m_CurrentQueCuoShenFenLevel"))
		{
			m_CurrentQueCuoShenFenLevel = (int)baseData["m_CurrentQueCuoShenFenLevel"];
		}
		if (baseData.ContainsKey("m_IsInQieCuo"))
		{
			m_IsInQieCuo = (bool)baseData["m_IsInQieCuo"];
		}
		if (baseData.ContainsKey("m_QieCuoRewardItems_Count"))
		{
			int num = (int)baseData["m_QieCuoRewardItems_Count"];
			for (int num2 = 0; num2 < num; num2++)
			{
				string text3 = "m_QieCuoRewardItems_" + num2;
				if (baseData.ContainsKey(text3))
				{
					Item item = new Item();
					item.Load(baseData[text3]);
					if (item.GetItemPro() != null)
					{
						m_QieCuoRewardItems.Add(item);
					}
				}
			}
		}
		if (baseData.ContainsKey("m_LastQieCuoTime"))
		{
			m_LastQieCuoTime = double.Parse(baseData["m_LastQieCuoTime"].ToString());
		}
		if (baseData.ContainsKey("m_QieCuoJiaoHuRenId"))
		{
			m_QieCuoJiaoHuRenId = (int)baseData["m_QieCuoJiaoHuRenId"];
		}
		if (baseData.ContainsKey("m_IsTiaoZhanGuo"))
		{
			m_IsTiaoZhanGuo = (bool)baseData["m_IsTiaoZhanGuo"];
		}
		if (baseData.ContainsKey("m_IsTiaoZhanGuoCiShu"))
		{
			m_IsTiaoZhanGuoCiShu = (int)baseData["m_IsTiaoZhanGuoCiShu"];
		}
		if (baseData.ContainsKey("m_CurEventMenPai"))
		{
			m_CurEventMenPai = (int)baseData["m_CurEventMenPai"];
		}
		if (baseData.ContainsKey("m_WarState"))
		{
			m_WarState = (MenPaiWarState)(int)baseData["m_WarState"];
		}
		if (baseData.ContainsKey("m_WarEevnt"))
		{
			m_WarEevnt = (MenPaiWarEventType)(int)baseData["m_WarEevnt"];
		}
		if (baseData.ContainsKey("m_WarEventWaitTime"))
		{
			int.TryParse(baseData["m_WarEventWaitTime"].ToString(), out var result);
			m_WarEventWaitTime = result;
		}
		if (baseData.ContainsKey("m_QuestManager"))
		{
			QuestManager.Load(baseData);
		}
		if (baseData.ContainsKey("m_AttriManager"))
		{
			AttriManager.Load(baseData);
		}
		if (baseData.ContainsKey("m_SoldierManager"))
		{
			SoldierManager.Load(baseData);
		}
		try
		{
			if (baseData.ContainsKey("menpaiNpcWorkDir_Keys"))
			{
				List<int> list = JsonMapper.ToObject<List<int>>(baseData["menpaiNpcWorkDir_Keys"].ToString());
				List<long> allPlayerTeam = TeamManager.Instance.GetAllPlayerTeam();
				for (int num3 = 0; num3 < list.Count; num3++)
				{
					string prop_name = $"menpaiNpcWorkDir_{list[num3]}";
					List<long> list2 = JsonMapper.ToObject<List<long>>(baseData[prop_name].ToString());
					for (int num4 = list2.Count - 1; num4 >= 0; num4--)
					{
						long num5 = list2[num4];
						if (num5 != 1)
						{
							if (WorldManager.Instance.FindEntityInDir(num5) == null)
							{
								list2.Remove(num5);
								if (Debuger.EnableLog)
								{
									Debuger.LogFormat($"移除了门人,id:{num5} 原因:该角色已死亡");
								}
							}
							else if (allPlayerTeam != null && allPlayerTeam.Contains(num5))
							{
								list2.Remove(num5);
								if (Debuger.EnableLog)
								{
									Debuger.LogFormat($"移除了门人,id:{num5} 原因:为主角队友");
								}
							}
						}
					}
					menPaiWorkerList.AddRange(list2);
					menpaiNpcWorkDir.Add(list[num3], list2);
				}
			}
		}
		catch (Exception)
		{
		}
		if (baseData.ContainsKey("menpaiBuildDir"))
		{
			menpaiBuildDir = JsonMapper.ToObject<Dictionary<int, int>>(baseData["menpaiBuildDir"].ToString());
		}
		if (baseData.ContainsKey("paiBieXuanShangRewardItems"))
		{
			int capacity = 0;
			if (baseData["paiBieXuanShangRewardItems"].ContainsKey("count"))
			{
				capacity = (int)baseData["paiBieXuanShangRewardItems"]["count"];
			}
			_paiBieXuanShangRewardItems = new Dictionary<long, Item>(capacity);
			if (baseData["paiBieXuanShangRewardItems"].ContainsKey("keys"))
			{
				List<int> list3 = JsonMapper.ToObject<List<int>>(baseData["paiBieXuanShangRewardItems"]["keys"].ToString());
				for (int num6 = 0; num6 < list3.Count; num6++)
				{
					_paiBieXuanShangRewardItems[list3[num6]] = new Item();
					_paiBieXuanShangRewardItems[list3[num6]].Load(baseData["paiBieXuanShangRewardItems"][list3[num6].ToString()]);
					if (_paiBieXuanShangRewardItems[list3[num6]].GetItemPro() == null)
					{
						_paiBieXuanShangRewardItems[list3[num6]] = null;
					}
				}
			}
		}
		if (baseData.ContainsKey("paiBieXuanShangRewardsInitTime"))
		{
			_paiBieXuangShangRewardsInitTime = double.Parse(baseData["paiBieXuanShangRewardsInitTime"].ToString());
		}
	}

	public void CheckMainMenPai()
	{
		if (BaseMainMenPaiId < 0 || IsMain)
		{
			return;
		}
		MenPaiEntity mainMenPai = MainMenPai;
		List<MenPaiEntity> list = new List<MenPaiEntity>();
		list.Add(this);
		bool flag = false;
		bool flag2 = false;
		while (mainMenPai.BaseMainMenPaiId >= 0)
		{
			if (list.Contains(mainMenPai))
			{
				flag2 = true;
				break;
			}
			list.Add(mainMenPai);
			if (!flag)
			{
				flag = mainMenPai.IsPlayerMenPai;
			}
			if (mainMenPai.IsMain)
			{
				break;
			}
			mainMenPai = mainMenPai.MainMenPai;
		}
		int num = list[list.Count - 1].m_MenPaiId;
		if (flag)
		{
			num = MenPaiWarManager.PLAYER_MENPAI;
		}
		else if (flag2)
		{
			foreach (MenPaiEntity item in list)
			{
				if (item.m_MenPaiId < num)
				{
					num = item.m_MenPaiId;
				}
			}
		}
		foreach (MenPaiEntity item2 in list)
		{
			item2.MainMenPaiId = num;
		}
	}

	public void CheckNpcWorkDict()
	{
		menPaiWorkerList.Clear();
		List<long> list = new List<long>();
		Dictionary<int, List<long>> dictionary = new Dictionary<int, List<long>>();
		foreach (KeyValuePair<int, List<long>> item in menpaiNpcWorkDir)
		{
			foreach (long item2 in item.Value)
			{
				if (list.Contains(item2))
				{
					if (!dictionary.ContainsKey(item.Key))
					{
						dictionary[item.Key] = new List<long>();
					}
					dictionary[item.Key].Add(item2);
				}
				else
				{
					list.Add(item2);
				}
			}
		}
		foreach (KeyValuePair<int, List<long>> item3 in dictionary)
		{
			foreach (long item4 in item3.Value)
			{
				menpaiNpcWorkDir[item3.Key].Remove(item4);
			}
		}
		MenPaiEntity menPaiEntity = null;
		foreach (long item5 in list)
		{
			if (item5 == 1)
			{
				continue;
			}
			if (!(WorldManager.Instance.GetEntity(item5) is NpcEntity))
			{
				LeaveWork(item5);
				continue;
			}
			if (TeamManager.Instance.IsInPlayerTeam(item5))
			{
				LeaveWork(item5);
				continue;
			}
			menPaiEntity = Singleton<MenPaiManager>.Instance.GetNpcMenPai(item5);
			if (menPaiEntity == null || menPaiEntity.BaseMainMenPaiId < 0)
			{
				LeaveWork(item5);
			}
			else if (menPaiEntity.m_MenPaiId != m_MenPaiId)
			{
				menPaiEntity.AssignNpcJob(item5);
				LeaveWork(item5);
			}
			else
			{
				menPaiWorkerList.Add(item5);
			}
		}
		List<int> list2 = new List<int>();
		List<long> list3 = new List<long>();
		foreach (KeyValuePair<int, List<long>> item6 in menpaiNpcWorkDir)
		{
			if (!IsSingleJob((MenPaiWorkType)item6.Key))
			{
				continue;
			}
			if (item6.Value == null || item6.Value.Count == 0)
			{
				list2.Add(item6.Key);
			}
			else if (item6.Value.Count > 1)
			{
				for (int i = 1; i < item6.Value.Count; i++)
				{
					list3.Add(item6.Value[i]);
				}
			}
		}
		foreach (int item7 in list2)
		{
			menpaiNpcWorkDir.Remove(item7);
		}
		foreach (long item8 in list3)
		{
			AssignNpcJob(item8);
		}
		PlayerEntity playerEntity = WorldManager.Instance.m_PlayerEntity;
		if (playerEntity.GetMenPai() == this && playerEntity.IsMenPaiZhangMen())
		{
			AssignNpcJob(playerEntity.guid, MenPaiWorkType.掌门);
		}
	}

	public void CheckQuestAndEntrust()
	{
		if (Singleton<MenPaiWarManager>.Instance.WarBegin)
		{
			QuestManager.CheckQuest();
			NpcEntity npcEntity = null;
			{
				foreach (long menPaiWorker in menPaiWorkerList)
				{
					if (menPaiWorker != 1)
					{
						npcEntity = WorldManager.Instance.GetEntity(menPaiWorker) as NpcEntity;
						if (npcEntity.IsEntrustTarget)
						{
							npcEntity.RemoveEntrust();
						}
						if (Singleton<XuanShangManager>.Instance.CheckNpcIsXuanShangQuestTarget(npcEntity, out var quest))
						{
							quest.DoFail();
						}
					}
				}
				return;
			}
		}
		QuestManager.RemoveWarQuest();
	}

	public void HideOldMenRen()
	{
		NpcEntity npcEntity = null;
		foreach (long menPaiWorker in menPaiWorkerList)
		{
			if (menPaiWorker != 1)
			{
				npcEntity = WorldManager.Instance.GetEntity(menPaiWorker) as NpcEntity;
				if (Singleton<JailManager>.Instance.IsJailedNpc(npcEntity.guid, out var jailId))
				{
					Singleton<JailManager>.Instance.LeaveJail(jailId, npcEntity.guid);
				}
				npcEntity.isActive = false;
			}
		}
	}
}
