using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Excalibur;
using LitJson;
using SweetPotato.laoying;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SweetPotato;

public class PlayerEntity : NpcEntity
{
	[MemoryInclude(false)]
	public PlayerPrototype m_PlayerPrototype;

	public int playerPrototypeGroupId;

	public PlayerQuest m_Quest;

	public Team m_Team;

	public ChuanWenMgr m_ChuanwenMgr;

	public ShopMgr m_ShopMgr;

	[MemoryInclude(false)]
	public RandomEventsStorage m_randomEvents;

	public MailManager m_MailManager;

	public Dictionary<long, int> m_ShowItemTrigger = new Dictionary<long, int>();

	protected List<int> m_CardSkills = new List<int>();

	public Dictionary<int, CustomFaceInfo> m_CurFaceInfoDir = new Dictionary<int, CustomFaceInfo>();

	public Dictionary<int, CustomFaceInfo> m_BaseFaceInfoDir = new Dictionary<int, CustomFaceInfo>();

	public GangType m_gang;

	public string m_GangName = "";

	public float m_GamePlayedSecond;

	public float m_GameRealTime;

	public string m_name;

	public List<int> m_completeCityFunctionIdList = new List<int>();

	public Dictionary<int, bool> m_battleResult = new Dictionary<int, bool>();

	public List<uint> m_GetItemPoolIdList = new List<uint>();

	public Dictionary<long, int> m_itemLootCount = new Dictionary<long, int>();

	public List<long> m_FirstKillLoot = new List<long>();

	public Dictionary<long, int> m_GuaranteeLoot = new Dictionary<long, int>();

	public int[] m_MenPaiHaoGan = new int[75];

	public Stack<long> m_GetItemIdTemp = new Stack<long>(10);

	public List<long> m_WinedNpc = new List<long>();

	public List<long> m_KilledNpc = new List<long>();

	public Dictionary<long, List<long>> m_KilledNpcByWeaponDir = new Dictionary<long, List<long>>();

	public List<long> m_RobKillNpc = new List<long>();

	private List<long> m_FoeKillNpc = new List<long>();

	public Dictionary<long, int> m_KilledSpwanPointNpcCount = new Dictionary<long, int>();

	public Dictionary<long, int> m_KilledSpwanNpcCount = new Dictionary<long, int>();

	public int m_KilledNpcCount;

	public float m_ExitBattleTime;

	public Dictionary<int, int> chacheWinItem = new Dictionary<int, int>();

	public Dictionary<long, float> chacheCaiJi = new Dictionary<long, float>();

	public Dictionary<long, bool> chacheCaiJi1 = new Dictionary<long, bool>();

	public List<int> m_StoredSpell = new List<int>();

	public long heroineId;

	public int gangPowerAddPct;

	public int killRandNpcTime;

	public int fightRandNpcTime;

	public int totalXiuWei;

	public readonly int maxXiuWei = 300000;

	public readonly int maxBattleHp = 1800;

	public int totalBattleHp;

	public readonly int maxBattleMp = 600;

	public int totalBattleMp;

	public bool m_bTelePos;

	public int m_bornPointId;

	public List<string> m_WaitShowCompleteCityFunctionList = new List<string>();

	public List<int> m_ActivedEffectIdList = new List<int>();

	public int m_RankPos;

	public int m_nHuBiao;

	public Dictionary<string, List<int>> m_SceneInteractiveTmpState = new Dictionary<string, List<int>>();

	public Dictionary<string, int> m_SceneInteractiveState = new Dictionary<string, int>();

	public Dictionary<string, List<string>> m_SceneObjectAnimDic = new Dictionary<string, List<string>>();

	public Dictionary<string, List<string>> m_SceneObjectPosDic = new Dictionary<string, List<string>>();

	public Dictionary<string, string> m_SceneInteractiveStatePosStr = new Dictionary<string, string>();

	public List<string> m_NeedHideGameObjects = new List<string>();

	public HashSet<string> m_NeedHideGameObjects2 = new HashSet<string>();

	public Dictionary<long, int> m_PlayerUsedItemCount = new Dictionary<long, int>();

	public Dictionary<string, bool> m_SceneCustomObjStateDic = new Dictionary<string, bool>();

	public Dictionary<int, int> livingAddSkillUseTimes = new Dictionary<int, int>();

	public Dictionary<int, int> livingSkillUseTimes = new Dictionary<int, int>();

	public Dictionary<long, int> livingMakedItems = new Dictionary<long, int>();

	public Dictionary<long, int> livingCreatedShenBinItems = new Dictionary<long, int>();

	public Dictionary<int, int> livingMishu109UseTime = new Dictionary<int, int>();

	public Dictionary<ulong, int> UseModIdKeyPair = new Dictionary<ulong, int>();

	public List<long> m_XianLiaoGuoStringLangIds = new List<long>();

	public List<long> m_NpcAutoChatFinishDialogIds = new List<long>();

	public List<long> m_JaoHuGuoNpcIds = new List<long>();

	public Dictionary<long, int> m_LunDaoWithNpc = new Dictionary<long, int>();

	public Dictionary<long, List<NpcZhengSongItemInfo>> m_NpcZhengSongItems = new Dictionary<long, List<NpcZhengSongItemInfo>>();

	public int m_XiaQiSuccessCount;

	public int m_DiaoYuCount;

	public Dictionary<bool, Dictionary<long, int>> m_CompareRecord = new Dictionary<bool, Dictionary<long, int>>();

	public List<long> m_TeleportNpc = new List<long>();

	public List<int> m_DesdroyedObject = new List<int>();

	public List<long> m_DesdroyedObjectNpcId = new List<long>();

	private float m_RevengeTime;

	public bool Revenging;

	public List<string> m_ShowedOnceAnim = new List<string>();

	public double m_LastGetXiuWeiTime;

	public float m_GetXiuWeiInterval = 360f;

	public Dictionary<int, string> m_ConditionSavedScript = new Dictionary<int, string>();

	public Dictionary<long, int> m_JieMiQuestJinDu = new Dictionary<long, int>();

	public Dictionary<long, List<int>> m_JieMiQuestJinDuSunXu = new Dictionary<long, List<int>>();

	public Dictionary<int, int> m_JieMiQuestJinDuIsSuccess = new Dictionary<int, int>();

	public Dictionary<long, List<int>> m_JieMiQuestClosedIds = new Dictionary<long, List<int>>();

	public Dictionary<long, int> m_JieMiQuestRightCount = new Dictionary<long, int>();

	public List<int> m_MatchStrShowConditionQuestJieMiIds = new List<int>();

	public Dictionary<int, List<int>> m_ErrorSecondQuestJieMiIds = new Dictionary<int, List<int>>();

	public Dictionary<long, Dictionary<int, int>> m_SaveQuestJieMiSelectAnswerId = new Dictionary<long, Dictionary<int, int>>();

	public Dictionary<long, List<int>> m_SaveFinishQuestJieMiId = new Dictionary<long, List<int>>();

	public int m_GameTimeYear;

	public int m_GameTimeMonth;

	public int m_GameTimeDay;

	public int m_GameTimeHour;

	public int m_DaZhaoCiShu;

	public List<int> m_ShowedYingDaoIds = new List<int>();

	public List<long> m_MinedOrCaiJiSpawnPointId = new List<long>();

	public List<long> m_Enemy = new List<long>();

	public List<long> m_TriggerTips = new List<long>();

	public List<int> m_CardSlots = new List<int>();

	public List<long> m_Friend = new List<long>();

	public int m_CardCamp;

	public ItemActionType m_ItemActionType;

	public int m_KetouCount;

	public List<int> m_Yindao = new List<int>();

	public List<long> m_AchievementList = new List<long>();

	public int m_AchievementYouli;

	public List<int> m_RandomnameKeyListMALE = new List<int>();

	public List<int> m_RandomnameKeyListFEMAL = new List<int>();

	public Dictionary<long, int> m_ShopBuyCountDic = new Dictionary<long, int>();

	public Dictionary<long, int> m_CreateItemDic = new Dictionary<long, int>();

	public Action m_QieCuoReward;

	public Action m_QieCuoDefeated;

	public float qinggongCD = 15f;

	public float hpCD = 15f;

	public float mpCD = 15f;

	public float anqiCD = 5f;

	public float qinggongUseCD;

	public float hpUseCD;

	public float mpUseCD;

	public float anqiUseCD;

	public bool m_ShowOrHideButtons;

	public bool m_ShowWuXueButton;

	public Vector3 m_CustomMapMuBiaoPos = Vector3.zero;

	public List<CustomTargetInfoData> m_customTargetInfos = new List<CustomTargetInfoData>();

	public List<string> m_FinishedTimeLienPaths = new List<string>();

	public Dictionary<int, bool> m_MapViewNewFilterToggle = new Dictionary<int, bool>();

	public List<string> m_meigeyueqingzhuangtai = new List<string>();

	private double m_Last10tianzhuangtaiTime = -1.0;

	public List<string> m_meige10tianqingzhuangtai = new List<string>();

	public List<long> m_BuKuaiNpcIds = new List<long>();

	public Dictionary<int, int> m_MenPaiEntrustFinisheCount = new Dictionary<int, int>();

	public Dictionary<int, int> m_MenPaiXuanShangFinisheCount = new Dictionary<int, int>();

	public bool m_IsInBuKuaiZhuiSha;

	public float m_BuKuaiMoneyRate;

	public int m_BuKuaiItemCount;

	public new int modelClothesId = 20000;

	public int m_TotalGetXiuWei;

	public int m_XiuXingAddXiuWei;

	public bool m_HaveMenPaiQuest;

	public bool m_CanContinueWayPointEvent = true;

	public Dictionary<long, int> m_FollowNpcDir = new Dictionary<long, int>();

	public NpcInteract.QieCuo_Type qiecuoFromType;

	public bool m_JailFriendHelp;

	public List<long> m_JoinTeamIdList = new List<long>();

	public bool m_IsGuideToDaZuoPoint;

	public List<long> m_BuildGUidList = new List<long>();

	public Dictionary<int, List<long>> m_BuildPrototypeDir = new Dictionary<int, List<long>>();

	public int beforeShiZhuangId;

	public string xiayunluChenghao;

	public int HitCount;

	public List<long> m_KeyItemList = new List<long>();

	private HashSet<int> m_CanJiaoHuChongWuType;

	public int m_ZhanShenTaFinishRound = -1;

	private static readonly ProfilerMarker m_Quest1 = new ProfilerMarker("m_Quest");

	private static readonly ProfilerMarker m_ChuanwenMgr1 = new ProfilerMarker("m_ChuanwenMgr");

	private static readonly ProfilerMarker m_randomEvents1 = new ProfilerMarker("m_randomEvents");

	private static readonly ProfilerMarker m_MailManager1 = new ProfilerMarker("m_MailManager");

	private static readonly ProfilerMarker other1 = new ProfilerMarker("other");

	private static readonly ProfilerMarker timer1 = new ProfilerMarker("timer");

	public bool RevengeState
	{
		get
		{
			if (m_GamePlayedSecond > m_RevengeTime)
			{
				return RobCount() > 0;
			}
			return false;
		}
	}

	public void SetCanJiaoHuChongWuType(int type)
	{
		if (m_CanJiaoHuChongWuType == null)
		{
			m_CanJiaoHuChongWuType = new HashSet<int>();
		}
		m_CanJiaoHuChongWuType.Add(type);
	}

	public void RemoveCanJiaoHuChongWuGuid(int type)
	{
		m_CanJiaoHuChongWuType?.Remove(type);
	}

	public HashSet<int> GetCanJiaoHuChongWuGuid()
	{
		return m_CanJiaoHuChongWuType;
	}

	public bool AddCardSkills(int id)
	{
		if (m_CardSkills == null)
		{
			m_CardSkills = new List<int>();
		}
		if (!m_CardSkills.Contains(id))
		{
			m_CardSkills.Add(id);
			return true;
		}
		return false;
	}

	public List<int> GetCardSkills()
	{
		return m_CardSkills;
	}

	public PlayerEntity()
	{
		m_Quest = new PlayerQuest();
		m_ChuanwenMgr = new ChuanWenMgr();
		m_ShopMgr = new ShopMgr();
		m_MailManager = new MailManager();
		gangPowerAddPct = 0;
		m_randomEvents = new RandomEventsStorage();
		base.m_TeamId = TeamManager.PLAYER_TEAM_ID;
		base.m_InitComponent = true;
		m_TalentList = new List<int>();
	}

	public void SetShiZhuangByAutomat(long id)
	{
		Item item = m_itemStorage.GetItem(11);
		if (id == 0L)
		{
			Item firstItem = m_itemStorage.GetFirstItem(beforeShiZhuangId);
			if (firstItem != null)
			{
				m_itemStorage.EquipItem(firstItem, bOn: true, 11, mbRemove: false, 0L);
			}
			else if (item != null)
			{
				m_itemStorage.EquipItem(item, bOn: false, -1, mbRemove: false, 0L);
			}
			beforeShiZhuangId = 0;
		}
		else
		{
			if (item != null)
			{
				beforeShiZhuangId = int.Parse(item.GetItemPro().miscvalue1);
			}
			else
			{
				beforeShiZhuangId = -1;
			}
			Item firstItem2 = m_itemStorage.GetFirstItem(id);
			m_itemStorage.EquipItem(firstItem2, bOn: true, 11, mbRemove: false, 0L);
		}
	}

	public new MenPaiEntity GetMenPai()
	{
		return base.GetMenPai();
	}

	public void LoadFaceJson()
	{
		CustomFaceInfo playerBaseFace = AppGame.Instance.GetPlayerBaseFace();
		if (playerBaseFace != null)
		{
			PlayerController.Instance.m_PlayerEntity.SetCurFaceInfo(playerBaseFace);
			PlayerController.Instance.SetFaceInfo();
		}
	}

	public void SetCurFaceInfo(CustomFaceInfo info)
	{
		if (info.hairId == 0)
		{
			Debuger.LogError("hair==0!");
		}
		if (!m_CurFaceInfoDir.ContainsKey(modelClothesId))
		{
			m_CurFaceInfoDir.Add(modelClothesId, info);
		}
		m_CurFaceInfoDir[modelClothesId] = info;
	}

	public CustomFaceInfo GetCurFaceInfo()
	{
		if (!m_CurFaceInfoDir.TryGetValue(modelClothesId, out var value))
		{
			value = new CustomFaceInfo();
			if (IsFemale())
			{
				value.Face = 1;
				value.TattooMap = 8;
			}
			m_CurFaceInfoDir.Add(modelClothesId, value);
		}
		return value;
	}

	public CustomFaceInfo GetBaseFaceInfo()
	{
		if (m_BaseFaceInfoDir.ContainsKey(modelClothesId))
		{
			return m_BaseFaceInfoDir[modelClothesId];
		}
		CustomFaceInfo customFaceInfo = PlayerController.Instance.SaveCurFaceInfo();
		m_BaseFaceInfoDir.Add(modelClothesId, customFaceInfo);
		return customFaceInfo;
	}

	public void InitFromPlayerPrototype(PlayerPrototype playerProto)
	{
		base.isActive = true;
		m_PlayerPrototype = playerProto;
		if (playerPrototypeGroupId != 0)
		{
			m_PlayerPrototype = PlayerPrototype.GetPlayerInfoByGroupId(playerPrototypeGroupId);
		}
		guid = 1L;
		m_EntityType = EntityType.P_PLAYER;
		m_Team = new Team(guid);
		base.mbSaveMapPos = true;
		titleId = playerProto.titleId;
		modelClothesId = playerProto.clothesId;
		m_AttriManager.ModAttriField(AttriType.Level, playerProto.initLevel);
		m_AttriManager.ModAttriField(AttriType.DaoDe, 100);
		m_TotalGetXiuWei = 0;
		foreach (KeyValuePair<int, LianZhao_node> mTemplate in LianZhao_node.mTemplateList)
		{
			if (LianZhao_node.IsOrignalForceActiveNode(mTemplate.Key))
			{
				WorldManager.Instance.m_PlayerEntity.m_LianZhaoGraphMgr.UpGradeNode(mTemplate.Value.groupId);
			}
		}
		InitPlayerEquip();
		InitPlayerQuest();
		if (WorldManager.Instance.m_PlayerEntity.m_RandomnameKeyListMALE.Count == 0)
		{
			RandomNameNew.RefreshUesd(NpcProBaseType.NPBT_MALE);
		}
		if (WorldManager.Instance.m_PlayerEntity.m_RandomnameKeyListFEMAL.Count == 0)
		{
			RandomNameNew.RefreshUesd(NpcProBaseType.NPBT_FEMAL);
		}
	}

	public override bool IsFemale()
	{
		return Tools.HasAttribute(m_PlayerPrototype.sex, 8);
	}

	public void AddSceneTmpState(string key, int state)
	{
		if (!m_SceneInteractiveTmpState.ContainsKey(key))
		{
			m_SceneInteractiveTmpState.Add(key, new List<int>());
			m_SceneInteractiveTmpState[key].Add(state);
		}
		else
		{
			m_SceneInteractiveTmpState[key].Add(state);
		}
	}

	public bool CheckTmpState(string key, string condition)
	{
		string[] array = condition.Split('|');
		if (!m_SceneInteractiveTmpState.ContainsKey(key))
		{
			return false;
		}
		if (m_SceneInteractiveTmpState[key].Count < array.Length)
		{
			return false;
		}
		for (int i = 0; i < array.Length; i++)
		{
			int num = m_SceneInteractiveTmpState[key][m_SceneInteractiveTmpState[key].Count - 1 - i];
			int num2 = int.Parse(array[array.Length - 1 - i]);
			if (num != num2)
			{
				return false;
			}
		}
		return true;
	}

	public void ClearSceneTmpState()
	{
		m_SceneInteractiveTmpState?.Clear();
	}

	public void ChangeSceneState(string keyName, int state)
	{
		if (m_SceneInteractiveState.ContainsKey(keyName))
		{
			m_SceneInteractiveState[keyName] = state;
		}
		else
		{
			m_SceneInteractiveState.Add(keyName, state);
		}
	}

	public void AddSceneState(string key, int state)
	{
		if (!m_SceneInteractiveState.ContainsKey(key))
		{
			m_SceneInteractiveState.Add(key, state);
		}
	}

	public void AddCompleteCityFunction(int id)
	{
		m_completeCityFunctionIdList.Add(id);
	}

	public new bool HasReadJISHUSHU(Item item)
	{
		ItemPrototype itemPrototype = item.Proto_NOS();
		if (itemPrototype.type != 4 && itemPrototype.subType != 8)
		{
			return false;
		}
		if (m_PlayerUsedItemCount.ContainsKey(item.m_pProtoId))
		{
			Tools.ShowItemUsedPop(LocalString.read);
			return true;
		}
		return false;
	}

	public void ChangeBaseXiuXinAttValues(AttriType numericType, int changeValue, bool bshow = false)
	{
		if (numericType >= AttriType.ATT_COUNT)
		{
			DebugManager.ExDebugLogError("fightAttriType " + numericType);
		}
		else
		{
			m_AttriManager.ModAttriField(numericType, changeValue);
		}
	}

	public void ChangeBaseExAttValues(AttriType numericType, int changeValue, bool bshow = false)
	{
		if (numericType >= AttriType.ATT_COUNT)
		{
			DebugManager.ExDebugLogError("fightAttriType " + numericType);
		}
		else
		{
			m_AttriManager.ModAttriField(numericType, changeValue);
		}
	}

	public void Update()
	{
		using (m_Quest1.Auto())
		{
			if (m_Quest != null)
			{
				m_Quest.UpdateQuest();
			}
		}
		using (m_ChuanwenMgr1.Auto())
		{
			if (m_ChuanwenMgr != null)
			{
				m_ChuanwenMgr.ManagerUpdate();
			}
		}
		using (m_randomEvents1.Auto())
		{
			if (m_randomEvents != null)
			{
				m_randomEvents.Update();
			}
		}
		using (m_MailManager1.Auto())
		{
			if (m_MailManager != null)
			{
				m_MailManager.ManagerUpdate();
			}
		}
		using (other1.Auto())
		{
			if (m_WaitShowCompleteCityFunctionList.Count > 0 && WorldManager.Instance.m_CurMapinfo.type == 1)
			{
				HintUILayer.Instance.PopMsgBox(m_WaitShowCompleteCityFunctionList[0], bquest: true);
				m_WaitShowCompleteCityFunctionList.RemoveAt(0);
			}
			m_QingGongGraphMgr?.ManagerUpdate();
		}
		if (m_SpellManager != null)
		{
			m_SpellManager.ManagerUpdate();
		}
		if (hpUseCD > 0f)
		{
			hpUseCD -= Time.unscaledDeltaTime;
		}
		if (mpUseCD > 0f)
		{
			mpUseCD -= Time.unscaledDeltaTime;
		}
		if (qinggongUseCD > 0f)
		{
			qinggongUseCD -= Time.unscaledDeltaTime;
		}
		if (anqiUseCD > 0f)
		{
			anqiUseCD -= Time.unscaledDeltaTime;
		}
		using (timer1.Auto())
		{
			double mainQuestTimeSecond = PlayerQuest.mainQuestTimeSecond;
			int gameTimeYear = Tools.GetGameTimeYear(mainQuestTimeSecond);
			int gameTimeMonth = Tools.GetGameTimeMonth(mainQuestTimeSecond);
			int gameTimeDay = Tools.GetGameTimeDay(mainQuestTimeSecond);
			int gameTimeHour = Tools.GetGameTimeHour(mainQuestTimeSecond);
			if (mainQuestTimeSecond - m_Last10tianzhuangtaiTime >= (double)(Tools.mDay / Tools.mMin * 10f) || ((gameTimeDay == 0 || gameTimeDay == 10 || gameTimeDay == 20) && mainQuestTimeSecond - m_Last10tianzhuangtaiTime >= (double)(Tools.mDay / Tools.mMin * 1f)))
			{
				m_meige10tianqingzhuangtai.Clear();
				m_Last10tianzhuangtaiTime = mainQuestTimeSecond;
			}
			if (m_GameTimeMonth != gameTimeMonth)
			{
				m_meigeyueqingzhuangtai.Clear();
			}
			if (AppGame.Instance.UseNewAuctionHouse && Singleton<BuYeJingManager>.Instance.m_PaiMaiHangDoing)
			{
				Singleton<BuYeJingManager>.Instance.PaiMaiHangFinish();
			}
			if (m_GameTimeYear != gameTimeYear || m_GameTimeMonth != gameTimeMonth || m_GameTimeDay != gameTimeDay)
			{
				m_GameTimeYear = gameTimeYear;
				m_GameTimeMonth = gameTimeMonth;
				m_GameTimeDay = gameTimeDay;
				Singleton<EntrustGlobalManager>.Instance.EnterNewDay();
				Singleton<BuYeJingManager>.Instance.EnterNewDay(m_GameTimeYear, m_GameTimeMonth, m_GameTimeDay);
				if (Debuger.EnableLog)
				{
					Debuger.LogFormat("游戏进入了新的一天 年:{0} 月:{1} 日:{2}", m_GameTimeYear, m_GameTimeMonth, m_GameTimeDay);
				}
				RelationShipManager.Instance.SendMailHandle();
			}
			if (m_GameTimeHour == gameTimeHour)
			{
				return;
			}
			m_GameTimeHour = gameTimeHour;
			Singleton<XiaYunLuManager>.Instance.EnterNewHour(m_GameTimeYear, m_GameTimeMonth, m_GameTimeDay, m_GameTimeHour);
			Singleton<BuYeJingManager>.Instance.EnterNewHour(m_GameTimeYear, m_GameTimeMonth, m_GameTimeDay);
			foreach (LaoYing laoYing in WorldManager.Instance.m_LaoYings)
			{
				if (laoYing != null && laoYing.gameObject != null)
				{
					laoYing.EnterNewHour(m_GameTimeYear, m_GameTimeMonth, m_GameTimeDay, m_GameTimeHour);
				}
			}
			if (Debuger.EnableLog)
			{
				Debuger.LogFormat("游戏进入了新的时辰 {0}", m_GameTimeHour);
			}
		}
	}

	~PlayerEntity()
	{
		if (Debuger.EnableLog)
		{
			Debuger.Log("PlayerEntity Destroy");
		}
	}

	public void OnDestroy()
	{
		m_ChuanwenMgr.Clear();
		if (m_randomEvents != null)
		{
			m_randomEvents.OnDestroy();
		}
		RevertScene(SceneManager.GetActiveScene());
	}

	public void RevertScene(Scene scene)
	{
		if (m_NeedHideGameObjects2.Count == 0)
		{
			return;
		}
		GameObject[] rootGameObjects = scene.GetRootGameObjects();
		foreach (GameObject gameObject in rootGameObjects)
		{
			if (m_NeedHideGameObjects2.Count > 0 && m_NeedHideGameObjects2.Contains(gameObject.name))
			{
				gameObject.SetActive(value: true);
			}
		}
	}

	private void InitPlayerEquip()
	{
		if (!Tools.IsStrAvailable(m_PlayerPrototype.initEquip))
		{
			return;
		}
		string[] array = m_PlayerPrototype.initEquip.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			int num = int.Parse(array[i]);
			Item item = m_itemStorage.CreateAndAddByItemId(num, 1, mbPopMsgBox: false);
			if (item != null)
			{
				ItemEquip equip = item.GetEquip();
				if (equip != null)
				{
					m_itemStorage.EquipItem(item, bOn: true, (int)m_itemStorage.GetEquipSlotByPart((ItemEquip.EQUIP_PART)equip.partTypeId), mbRemove: false, 0L);
				}
			}
		}
	}

	private void InitPlayerQuest()
	{
		m_Quest.Init();
	}

	public bool CanItemLoot(long _itemId)
	{
		if (!m_itemLootCount.ContainsKey(_itemId))
		{
			return true;
		}
		Loot_items infoById = Loot_items.GetInfoById(_itemId);
		if (infoById == null)
		{
			return false;
		}
		if (m_itemLootCount[_itemId] >= infoById.maxLootCount)
		{
			return false;
		}
		return true;
	}

	public void AddItemLootCount(int _itemId)
	{
		Loot_items infoById = Loot_items.GetInfoById(_itemId);
		if (infoById != null && infoById.maxLootCount != 0)
		{
			if (!m_itemLootCount.ContainsKey(_itemId))
			{
				m_itemLootCount.Add(_itemId, 0);
			}
			m_itemLootCount[_itemId]++;
		}
	}

	public bool ShouldGuaranteeLoot(Loot_items loot_Items)
	{
		long id = loot_Items.id;
		if (m_GuaranteeLoot.ContainsKey(id))
		{
			m_GuaranteeLoot[id]++;
		}
		else
		{
			m_GuaranteeLoot.Add(id, 1);
		}
		int num = (int)((float)(10000 / loot_Items.chance) * 1.5f);
		if (m_GuaranteeLoot[id] > num)
		{
			m_GuaranteeLoot[id] = 0;
			return true;
		}
		return false;
	}

	public void AddSkillProficiency(bool success, AttriType attriType)
	{
		LivingAssemblyskillGrouthDefine byAttriType = LivingAssemblyskillGrouthDefine.GetByAttriType(attriType);
		if (byAttriType == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("LivingAssemblyskillGrouth 没有配置 属性 {0} {1} 的成长，使用默认值", "AttriType", (int)attriType);
			}
			if (success)
			{
				WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriPoint(attriType, LivingSystem.POINT_SUC);
			}
			else
			{
				WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriPoint(attriType, LivingSystem.POINT_LOST);
			}
			return;
		}
		PlayerEntity playerEntity = WorldManager.Instance.m_PlayerEntity;
		if (!playerEntity.livingSkillUseTimes.ContainsKey((int)attriType))
		{
			playerEntity.livingSkillUseTimes[(int)attriType] = 0;
		}
		playerEntity.livingSkillUseTimes[(int)attriType]++;
		if (!playerEntity.livingAddSkillUseTimes.ContainsKey((int)attriType))
		{
			playerEntity.livingAddSkillUseTimes[(int)attriType] = 0;
		}
		playerEntity.livingAddSkillUseTimes[(int)attriType]++;
		if (EntrustManager.m_LifeSkillUseCount.ContainsKey((int)attriType))
		{
			EntrustManager.m_LifeSkillUseCount[(int)attriType]++;
		}
		if (playerEntity.livingSkillUseTimes[(int)attriType] >= byAttriType.skillUseNum)
		{
			int attriResult = playerEntity.m_AttriManager.GetAttriResult(attriType);
			int num = attriResult + byAttriType.skillPoint;
			int skillLevel = Tools.GetSkillLevel(attriResult);
			WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntLevel(attriType);
			if (num <= Tools.LVL_GRADE[skillLevel])
			{
				int skillPoint = byAttriType.skillPoint;
				skillPoint += (int)m_StuntManager.GetStuntEffectValue(StuntCustomType.GetShuXingTiSheng, skillPoint);
				WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriPoint(attriType, skillPoint);
				WorldManager.Instance.m_PlayerEntity.livingSkillUseTimes[(int)attriType] = 0;
			}
			else
			{
				int num2 = Tools.LVL_GRADE[skillLevel] - attriResult;
				if (false && num2 == 0 && attriResult < Tools.LVL_GRADE[Tools.LVL_GRADE.Length - 1])
				{
					Tools.ShowItemUsedPop(string.Format(LocalString.pinjing2, LocalStringArray.m_AttrName[(int)attriType]));
				}
				else
				{
					WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriPoint(attriType, num2);
					WorldManager.Instance.m_PlayerEntity.livingSkillUseTimes[(int)attriType] = 0;
				}
			}
		}
		if (string.IsNullOrEmpty(byAttriType.addSkillGrouth))
		{
			return;
		}
		string[] array = byAttriType.addSkillGrouth.Split("&");
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split("|");
			if (array2.Length < 3)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("LivingAssemblyskillGrouth id:{0} 技能附加成长，配置错误", byAttriType.id);
				}
				continue;
			}
			int num3 = int.Parse(array2[0]);
			int num4 = int.Parse(array2[1]);
			int num5 = int.Parse(array2[2]);
			if (playerEntity.livingAddSkillUseTimes[(int)attriType] < num4)
			{
				continue;
			}
			int attriResult2 = playerEntity.m_AttriManager.GetAttriResult((AttriType)num3);
			int num6 = attriResult2 + num5;
			int skillLevel2 = Tools.GetSkillLevel(attriResult2);
			if (num6 <= Tools.LVL_GRADE[skillLevel2])
			{
				WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriPoint((AttriType)num3, byAttriType.skillPoint);
				WorldManager.Instance.m_PlayerEntity.livingAddSkillUseTimes[(int)attriType] = 0;
			}
			else
			{
				int num7 = Tools.LVL_GRADE[skillLevel2] - attriResult2;
				if (false && num7 == 0 && attriResult2 < Tools.LVL_GRADE[Tools.LVL_GRADE.Length - 1])
				{
					Tools.ShowItemUsedPop(string.Format(LocalString.pinjing2, LocalStringArray.m_AttrName[(int)attriType]));
				}
				else
				{
					WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriPoint((AttriType)num3, num7);
					WorldManager.Instance.m_PlayerEntity.livingAddSkillUseTimes[(int)attriType] = 0;
				}
			}
			playerEntity.livingAddSkillUseTimes[(int)attriType] = 0;
		}
	}

	public bool IsReachProficiency(AttriType attri)
	{
		int attriResult = m_AttriManager.GetAttriResult(attri);
		int[] lVL_GRADE = Tools.LVL_GRADE;
		for (int i = 0; i < lVL_GRADE.Length; i++)
		{
			if (attriResult == lVL_GRADE[i])
			{
				return true;
			}
		}
		return false;
	}

	public override void SetCanBeKill()
	{
		base.m_CanDead = true;
		if (base.isPlayerTemplate)
		{
			base.SetCanBeKill();
		}
	}

	public override void SetCanBeWin()
	{
		base.m_CanDead = false;
	}

	public void AddRobAndFoe(NpcEntity entity)
	{
		if (entity == null || !entity.IsRandomNpc() || entity.m_NpcPrototype == null)
		{
			return;
		}
		NpcPrototype.NPC_SUB_TYPE npcSubType = entity.m_NpcPrototype.NpcSubType;
		if (npcSubType != NpcPrototype.NPC_SUB_TYPE.NST_RANDOM_GUDING && npcSubType != NpcPrototype.NPC_SUB_TYPE.NST_RANDOM_ORDER_FIGHT && npcSubType != NpcPrototype.NPC_SUB_TYPE.NST_RANDOM_GUDING_NOGROW)
		{
			if (m_RobKillNpc.Count <= 0)
			{
				RefreshRevengeTime();
			}
			if (entity.m_RobbedByPlayer && !m_RobKillNpc.Contains(guid))
			{
				m_RobKillNpc.Add(entity.guid);
				DebugManager.ExDebugLogWarningFormat("主角抢夺击败了npc: {0}", entity.GetNpcName());
			}
			else if (entity.m_Revenge && !m_FoeKillNpc.Contains(guid) && RelationShipManager.Instance.GetHaoganValue(guid, entity.guid) <= RelationShipManager.FOR_VALUE)
			{
				m_FoeKillNpc.Add(entity.guid);
				DebugManager.ExDebugLogWarningFormat("主角击败了来报仇的npc: {0}", entity.GetNpcName());
			}
		}
	}

	public void RefreshRevengeTime()
	{
		m_RevengeTime = m_GamePlayedSecond + UnityEngine.Random.Range(Tools.mMin * 24f, Tools.mMin * 48f);
	}

	public int RobAndFoeCount()
	{
		return m_RobKillNpc.Count + m_FoeKillNpc.Count;
	}

	public int RobCount()
	{
		return m_RobKillNpc.Count;
	}

	public int FoeCount()
	{
		return m_FoeKillNpc.Count;
	}

	public void AddCompareRecord(bool victory, long guid)
	{
		if (!m_CompareRecord.ContainsKey(victory))
		{
			m_CompareRecord.Add(victory, new Dictionary<long, int>());
		}
		if (!m_CompareRecord[victory].ContainsKey(guid))
		{
			m_CompareRecord[victory].Add(guid, 0);
		}
		Dictionary<long, int> dictionary = m_CompareRecord[victory];
		int value = dictionary[guid] + 1;
		dictionary[guid] = value;
		MPEventArgs e = new MPEventArgs(MPETypes.COMPARE_NPC);
		e.Params.Add(victory);
		e.Params.Add(WorldManager.Instance.GetEntity(guid) as NpcEntity);
		MPEventManager.Instance.AddNewEvent(e);
	}

	public void AddTeleportNpc(long guid)
	{
		if (!m_TeleportNpc.Contains(guid))
		{
			m_TeleportNpc.Add(guid);
		}
	}

	public Dictionary<int, List<long>> GetBuildDir()
	{
		if (m_BuildPrototypeDir.Count == 0)
		{
			for (int i = 0; i < m_BuildGUidList.Count; i++)
			{
				int id = (WorldManager.Instance.GetEntity(m_BuildGUidList[i]) as BuildEntity).GetBuildPrototype().id;
				if (!m_BuildPrototypeDir.ContainsKey(id))
				{
					m_BuildPrototypeDir.Add(id, new List<long>());
				}
				m_BuildPrototypeDir[id].Add(m_BuildGUidList[i]);
			}
		}
		return m_BuildPrototypeDir;
	}

	public void AddBuildEntity(BuildEntity buildEntity)
	{
		long item = buildEntity.guid;
		int id = buildEntity.GetBuildPrototype().id;
		if (!m_BuildGUidList.Contains(item))
		{
			m_BuildGUidList.Add(item);
			if (!m_BuildPrototypeDir.ContainsKey(id))
			{
				m_BuildPrototypeDir.Add(id, new List<long>());
			}
			m_BuildPrototypeDir[id].Add(item);
		}
	}

	public void RemoveBuild(BuildEntity entity)
	{
		m_BuildGUidList.Remove(entity.guid);
		if (m_BuildPrototypeDir.TryGetValue(entity.infoId, out var value))
		{
			value.Remove(guid);
		}
		WorldManager.Instance.RemoveBuild(entity);
	}

	public void RemoveAllBuildEntity()
	{
		BuildEntity buildEntity = null;
		foreach (long buildGUid in m_BuildGUidList)
		{
			if (WorldManager.Instance.GetEntity(buildGUid) is BuildEntity buildEntity2)
			{
				WorldManager.Instance.RemoveBuild(buildEntity2);
			}
		}
		m_BuildGUidList.Clear();
		m_BuildPrototypeDir.Clear();
	}

	public bool IsReachedTeleport(long guid)
	{
		return m_TeleportNpc.Contains(guid);
	}

	public void AddJiShaGanWu(UnitController unitController)
	{
		if (!(unitController is NpcController))
		{
			return;
		}
		NpcEntity npcEntity = (unitController as NpcController).m_NpcEntity;
		if (npcEntity.m_AttriManager != null)
		{
			int attriResult = npcEntity.m_AttriManager.GetAttriResult(AttriType.HpMax);
			float num = 1f;
			if (npcEntity.IsRandomNpc())
			{
				num = 2f;
			}
			else if ((npcEntity.m_NpcPrototype.npcAttribute & 0x10) != 0)
			{
				num = 2f;
			}
			else if ((npcEntity.m_NpcPrototype.npcAttribute & 0x40) != 0)
			{
				num = 1.5f;
			}
			float num2 = Mathf.Pow((float)m_AttriManager.GetAttriResult(AttriType.WuXing) / 100f, 1.01f);
			float num3 = 0f;
			float zhanLi = GetZhanLi();
			float zhanLi2 = npcEntity.GetZhanLi();
			num3 = (zhanLi - zhanLi2) / zhanLi;
			num3 = ((num3 <= 0f) ? 1f : ((num3 <= 0.1f) ? 1f : ((num3 <= 0.2f) ? 0.9f : ((num3 <= 0.3f) ? 0.8f : ((num3 <= 0.4f) ? 0.7f : ((num3 <= 0.5f) ? 0.6f : ((num3 <= 0.6f) ? 0.5f : ((num3 <= 0.7f) ? 0.4f : ((num3 <= 0.8f) ? 0.3f : ((num3 <= 0.9f) ? 0.2f : ((!(num3 <= 1f)) ? 0.1f : 0.1f)))))))))));
			int num4 = Mathf.RoundToInt((float)attriResult * num / 20f * num2 * num3);
			if (num4 > 0)
			{
				num4 = Mathf.Min(num4, 500000);
				m_AttriManager.ModAttriField(AttriType.GanWu, num4);
			}
		}
	}

	public bool IsMenPaiZhangMen()
	{
		MenPaiEntity npcMenPai = Singleton<MenPaiManager>.Instance.GetNpcMenPai(this);
		if (npcMenPai == null)
		{
			return false;
		}
		if (npcMenPai.GetNpcMenPaiMenType(guid) == MenPaiMenType.掌门)
		{
			return true;
		}
		return false;
	}

	public new bool IsChongWu()
	{
		return m_NpcChongWuPrototype != null;
	}

	public void LoadForHSLJ(JsonData data)
	{
		if (data.ContainsKey("isActive"))
		{
			base.isActive = (bool)data["isActive"];
		}
		InitManager();
		m_AttriManager.Load(data);
		m_itemStorage.Load(data);
		InitLoad();
		List<Task> list = new List<Task>();
		Task item = Task.Run(delegate
		{
			m_JingMaiGraphMgr.Load(data);
		});
		list.Add(item);
		Task item2 = Task.Run(delegate
		{
			m_JingMaiEditManager.Load(data);
		});
		list.Add(item2);
		Task item3 = Task.Run(delegate
		{
			m_GuanTongManager.Load(data);
		});
		list.Add(item3);
		Task item4 = Task.Run(delegate
		{
			m_JingJieGraphMgr.Load(data);
		});
		list.Add(item4);
		Task item5 = Task.Run(delegate
		{
			m_MiJiMgr.Load(data);
		});
		list.Add(item5);
		Task item6 = Task.Run(delegate
		{
			m_SpellManager.Load(data);
		});
		list.Add(item6);
		Task item7 = Task.Run(delegate
		{
			m_QingGongGraphMgr.Load(data);
		});
		list.Add(item7);
		m_StuntManager.Load(data);
		m_EntityType = EntityType.P_PLAYER;
		m_name = data["name"].ToString();
		m_FollowNpcDir.Clear();
		if (data.ContainsKey("jingjieGangLevel"))
		{
			jingjieGangLevel = sbyte.Parse(data["jingjieGangLevel"].ToString());
			if (m_JingJieGraphMgr.m_DirActiveNode.Count < WorldManager.Instance.m_PlayerEntity.jingjieGangLevel)
			{
				m_JingJieGraphMgr.ActiveByGangLevel(WorldManager.Instance.m_PlayerEntity.jingjieGangLevel);
				jingjieGangLevel = sbyte.Parse(data["jingjieGangLevel"].ToString());
			}
			jingjieGangLevel = (sbyte)Math.Clamp((int)jingjieGangLevel, 0, 13); // 还原补丁：补回丢失的类型转换，消除 netstandard2.1 Math.Clamp 重载二义性
		}
		Task.WaitAll(list.ToArray());
		m_GuanTongManager.CheckYunGongXinFa();
		if (data.ContainsKey("m_CurFaceInfoDir"))
		{
			m_CurFaceInfoDir.Clear();
			int num = int.Parse(data["m_CurFaceInfoDir"].ToString());
			for (int num2 = 0; num2 < num && data.ContainsKey($"m_CurFaceInfoDir{num2}"); num2++)
			{
				int num3 = (int)data[$"m_CurFaceInfoDir{num2}"];
				CustomFaceInfo customFaceInfo = new CustomFaceInfo();
				customFaceInfo.Load(data[$"m_CurFaceInfoDir{num3}"]);
				m_CurFaceInfoDir.Add(num3, customFaceInfo);
			}
		}
		if (data.ContainsKey("playerPrototypeGroupId"))
		{
			playerPrototypeGroupId = (int)data["playerPrototypeGroupId"];
			m_PlayerPrototype = PlayerPrototype.GetPlayerInfoByGroupId(playerPrototypeGroupId);
		}
		if (data.ContainsKey("talents"))
		{
			m_TalentList = JsonMapper.ToObject<List<int>>(data["talents"].ToString());
		}
		if (data.ContainsKey("m_TotalGetXiuWei"))
		{
			m_TotalGetXiuWei = (int)data["m_TotalGetXiuWei"];
		}
		if (m_SpellManager != null)
		{
			m_NpcFight = NpcFight.GetNpcFight(1085L);
		}
	}

	public override void Load(JsonData data)
	{
		LoadUnitEntity(data);
		base.m_InitComponent = true;
		if (data.ContainsKey("m_PlayerUsedItemCount"))
		{
			m_PlayerUsedItemCount = JsonMapper.ToObject<Dictionary<long, int>>(data["m_PlayerUsedItemCount"].ToString());
		}
		if (data.ContainsKey("m_CreateItemDic"))
		{
			m_CreateItemDic = JsonMapper.ToObject<Dictionary<long, int>>(data["m_CreateItemDic"].ToString());
		}
		m_AttriManager.Load(data);
		m_itemStorage.Load(data);
		m_SocialManager.Load(data);
		List<Task> list = new List<Task>();
		Task item = Task.Run(delegate
		{
			m_JingMaiGraphMgr.Load(data);
		});
		list.Add(item);
		Task item2 = Task.Run(delegate
		{
			m_JingMaiEditManager.Load(data);
		});
		list.Add(item2);
		Task item3 = Task.Run(delegate
		{
			m_GuanTongManager.Load(data);
		});
		list.Add(item3);
		Task item4 = Task.Run(delegate
		{
			m_JingJieGraphMgr.Load(data);
		});
		list.Add(item4);
		Task item5 = Task.Run(delegate
		{
			m_MiJiMgr.Load(data);
		});
		list.Add(item5);
		Task item6 = Task.Run(delegate
		{
			m_SpellManager.Load(data);
		});
		list.Add(item6);
		Task item7 = Task.Run(delegate
		{
			m_LianZhaoGraphMgr.Load(data);
		});
		list.Add(item7);
		Task item8 = Task.Run(delegate
		{
			m_QingGongGraphMgr.Load(data);
		});
		list.Add(item8);
		Task.WaitAll(list.ToArray());
		m_StuntManager.Load(data);
		m_EntityType = EntityType.P_PLAYER;
		m_name = data["name"].ToString();
		m_GamePlayedSecond = float.Parse(data["m_GamePlayedSecond"].ToString());
		m_FollowNpcDir.Clear();
		if (data.ContainsKey("jingjieGangLevel"))
		{
			jingjieGangLevel = sbyte.Parse(data["jingjieGangLevel"].ToString());
			if (m_JingJieGraphMgr.m_DirActiveNode.Count < jingjieGangLevel)
			{
				m_JingJieGraphMgr.ActiveByGangLevel(jingjieGangLevel);
				jingjieGangLevel = sbyte.Parse(data["jingjieGangLevel"].ToString());
			}
			jingjieGangLevel = (sbyte)Math.Clamp((int)jingjieGangLevel, 0, 13); // 还原补丁：补回丢失的类型转换，消除 netstandard2.1 Math.Clamp 重载二义性
		}
		if (data.ContainsKey("m_CurFaceInfoDir"))
		{
			m_CurFaceInfoDir.Clear();
			int num = int.Parse(data["m_CurFaceInfoDir"].ToString());
			for (int num2 = 0; num2 < num && data.ContainsKey($"m_CurFaceInfoDir{num2}"); num2++)
			{
				int num3 = (int)data[$"m_CurFaceInfoDir{num2}"];
				CustomFaceInfo customFaceInfo = new CustomFaceInfo();
				customFaceInfo.Load(data[$"m_CurFaceInfoDir{num3}"]);
				if (m_PlayerPrototype.sex == 8 && customFaceInfo.Face == 8 && customFaceInfo.TattooMap == 1)
				{
					customFaceInfo.Face = 1;
					customFaceInfo.TattooMap = 8;
				}
				m_CurFaceInfoDir.Add(num3, customFaceInfo);
			}
		}
		Task item9 = Task.Run(delegate
		{
			m_Quest.Load(data);
		});
		list.Add(item9);
		Task item10 = Task.Run(delegate
		{
			m_ChuanwenMgr.Load(data);
		});
		list.Add(item10);
		Task item11 = Task.Run(delegate
		{
			m_randomEvents.Load(data);
		});
		list.Add(item11);
		Task item12 = Task.Run(delegate
		{
			m_MailManager.Load(data);
		});
		list.Add(item12);
		Task item13 = Task.Run(delegate
		{
			m_Team.Load(data);
		});
		list.Add(item13);
		Task.WaitAll(list.ToArray());
		m_GuanTongManager.CheckYunGongXinFa();
		if (data.ContainsKey("learnedpeifang"))
		{
			m_Recipes = JsonMapper.ToObject<List<long>>(data["learnedpeifang"].ToString());
		}
		if (data.ContainsKey("playerPrototypeGroupId"))
		{
			playerPrototypeGroupId = (int)data["playerPrototypeGroupId"];
			m_PlayerPrototype = PlayerPrototype.GetPlayerInfoByGroupId(playerPrototypeGroupId);
		}
		if (data.ContainsKey("itemLootCount"))
		{
			m_itemLootCount = JsonMapper.ToObject<Dictionary<long, int>>(data["itemLootCount"].ToString());
		}
		if (data.ContainsKey("FirstKillLoot"))
		{
			m_FirstKillLoot = JsonMapper.ToObject<List<long>>(data["FirstKillLoot"].ToString());
		}
		if (data.ContainsKey("NeedHideGameObjects"))
		{
			m_NeedHideGameObjects = JsonMapper.ToObject<List<string>>(data["NeedHideGameObjects"].ToString());
		}
		if (data.ContainsKey("m_NeedHideGameObjects2"))
		{
			m_NeedHideGameObjects2 = JsonMapper.ToObject<List<string>>(data["m_NeedHideGameObjects2"].ToString()).ToHashSet();
		}
		if (data.ContainsKey("m_KilledNpcByWeapon"))
		{
			m_KilledNpcByWeaponDir = JsonMapper.ToObject<Dictionary<long, List<long>>>(data["m_KilledNpcByWeapon"].ToString());
		}
		if (data.ContainsKey("SceneInteractState"))
		{
			m_SceneInteractiveState.Clear();
			int num4 = int.Parse(data["SceneInteractState"].ToString());
			for (int num5 = 0; num5 < num4; num5++)
			{
				string text = data[$"SceneInteractState{num5}"].ToString();
				int value = int.Parse(data["SceneInteractState" + text].ToString());
				m_SceneInteractiveState.Add(text, value);
			}
		}
		if (data.ContainsKey("livingAddSkillUseTimes"))
		{
			livingAddSkillUseTimes = JsonMapper.ToObject<Dictionary<int, int>>(data["livingAddSkillUseTimes"].ToString());
		}
		if (data.ContainsKey("livingSkillUseTimes"))
		{
			livingSkillUseTimes = JsonMapper.ToObject<Dictionary<int, int>>(data["livingSkillUseTimes"].ToString());
		}
		if (data.ContainsKey("livingMakedItems"))
		{
			livingMakedItems = JsonMapper.ToObject<Dictionary<long, int>>(data["livingMakedItems"].ToString());
		}
		if (data.ContainsKey("livingCreatedShenBinItems"))
		{
			livingCreatedShenBinItems = JsonMapper.ToObject<Dictionary<long, int>>(data["livingCreatedShenBinItems"].ToString());
		}
		if (data.ContainsKey("livingMishu109UseTime"))
		{
			livingMishu109UseTime = JsonMapper.ToObject<Dictionary<int, int>>(data["livingMishu109UseTime"].ToString());
		}
		GameSaving.Instance.ModIdMax = 1;
		if (data.ContainsKey("m_SceneObjectAnimDic"))
		{
			m_SceneObjectAnimDic = JsonMapper.ToObject<Dictionary<string, List<string>>>(data["m_SceneObjectAnimDic"].ToString());
		}
		if (data.ContainsKey("m_SceneObjectPosDic"))
		{
			m_SceneObjectPosDic = JsonMapper.ToObject<Dictionary<string, List<string>>>(data["m_SceneObjectPosDic"].ToString());
		}
		if (data.ContainsKey("SceneInteractiveStateStr"))
		{
			m_SceneInteractiveStatePosStr = JsonMapper.ToObject<Dictionary<string, string>>(data["SceneInteractiveStateStr"].ToString());
		}
		if (data.ContainsKey("m_SceneCustomObjStateDic"))
		{
			m_SceneCustomObjStateDic = JsonMapper.ToObject<Dictionary<string, bool>>(data["m_SceneCustomObjStateDic"].ToString());
		}
		if (data.ContainsKey("talents"))
		{
			m_TalentList = JsonMapper.ToObject<List<int>>(data["talents"].ToString());
		}
		PlayerPrototype playerInfoByGroupId = PlayerPrototype.GetPlayerInfoByGroupId(playerPrototypeGroupId);
		if (!m_TalentList.Contains(playerInfoByGroupId.talentIdXianTian))
		{
			m_TalentList.Add(playerInfoByGroupId.talentIdXianTian);
		}
		if (data.ContainsKey("learnedpeifang"))
		{
			m_Recipes = JsonMapper.ToObject<List<long>>(data["learnedpeifang"].ToString());
		}
		if (data.ContainsKey("m_XianLiaoGuoStringLangIds"))
		{
			m_XianLiaoGuoStringLangIds = JsonMapper.ToObject<List<long>>(data["m_XianLiaoGuoStringLangIds"].ToString());
		}
		if (data.ContainsKey("m_RobKillNpc"))
		{
			m_RobKillNpc = JsonMapper.ToObject<List<long>>(data["m_RobKillNpc"].ToString());
		}
		if (data.ContainsKey("m_FoeKillNpc"))
		{
			m_FoeKillNpc = JsonMapper.ToObject<List<long>>(data["m_FoeKillNpc"].ToString());
		}
		if (data.ContainsKey("m_RevengeTime"))
		{
			float.TryParse(data["m_RevengeTime"].ToString(), out m_RevengeTime);
		}
		if (data.ContainsKey("m_JaoHuGuoNpcIds"))
		{
			m_JaoHuGuoNpcIds = JsonMapper.ToObject<List<long>>(data["m_JaoHuGuoNpcIds"].ToString());
		}
		if (data.ContainsKey("m_CompareRecord"))
		{
			m_CompareRecord = JsonMapper.ToObject<Dictionary<bool, Dictionary<long, int>>>(data["m_CompareRecord"].ToString());
		}
		if (data.ContainsKey("m_TeleportNpc"))
		{
			m_TeleportNpc = JsonMapper.ToObject<List<long>>(data["m_TeleportNpc"].ToString());
		}
		if (data.ContainsKey("m_DesdroyedObject"))
		{
			m_DesdroyedObject = JsonMapper.ToObject<List<int>>(data["m_DesdroyedObject"].ToString());
		}
		if (data.ContainsKey("m_DesdroyedObjectNpcId"))
		{
			m_DesdroyedObjectNpcId = JsonMapper.ToObject<List<long>>(data["m_DesdroyedObjectNpcId"].ToString());
		}
		if (data.ContainsKey("m_NpcAutoChatFinishDialogIds"))
		{
			m_NpcAutoChatFinishDialogIds = JsonMapper.ToObject<List<long>>(data["m_NpcAutoChatFinishDialogIds"].ToString());
		}
		if (data.ContainsKey("m_ShowedOnceAnim"))
		{
			m_ShowedOnceAnim = JsonMapper.ToObject<List<string>>(data["m_ShowedOnceAnim"].ToString());
		}
		if (data.ContainsKey("m_LastGetXiuWeiTime"))
		{
			m_LastGetXiuWeiTime = double.Parse(data["m_LastGetXiuWeiTime"].ToString());
		}
		if (data.ContainsKey("m_StoredSpell"))
		{
			m_StoredSpell = JsonMapper.ToObject<List<int>>(data["m_StoredSpell"].ToString());
		}
		if (data.ContainsKey("m_ConditionSavedScript"))
		{
			m_ConditionSavedScript = JsonMapper.ToObject<Dictionary<int, string>>(data["m_ConditionSavedScript"].ToString());
		}
		if (data.ContainsKey("m_JieMiQuestJinDu"))
		{
			m_JieMiQuestJinDu = JsonMapper.ToObject<Dictionary<long, int>>(data["m_JieMiQuestJinDu"].ToString());
		}
		if (data.ContainsKey("m_JieMiQuestJinDuSunXu"))
		{
			m_JieMiQuestJinDuSunXu = JsonMapper.ToObject<Dictionary<long, List<int>>>(data["m_JieMiQuestJinDuSunXu"].ToString());
		}
		if (data.ContainsKey("m_JieMiQuestJinDuIsSuccess"))
		{
			m_JieMiQuestJinDuIsSuccess = JsonMapper.ToObject<Dictionary<int, int>>(data["m_JieMiQuestJinDuIsSuccess"].ToString());
		}
		if (data.ContainsKey("m_JieMiQuestClosedIds"))
		{
			m_JieMiQuestClosedIds = JsonMapper.ToObject<Dictionary<long, List<int>>>(data["m_JieMiQuestClosedIds"].ToString());
		}
		if (data.ContainsKey("m_JieMiQuestRightCount"))
		{
			m_JieMiQuestRightCount = JsonMapper.ToObject<Dictionary<long, int>>(data["m_JieMiQuestRightCount"].ToString());
		}
		if (data.ContainsKey("m_MatchStrShowConditionQuestJieMiIds"))
		{
			m_MatchStrShowConditionQuestJieMiIds = JsonMapper.ToObject<List<int>>(data["m_MatchStrShowConditionQuestJieMiIds"].ToString());
		}
		if (data.ContainsKey("m_ErrorSecondQuestJieMiIds"))
		{
			m_ErrorSecondQuestJieMiIds = JsonMapper.ToObject<Dictionary<int, List<int>>>(data["m_ErrorSecondQuestJieMiIds"].ToString());
		}
		if (data.ContainsKey("m_SaveQuestJieMiSelectAnswerId"))
		{
			m_SaveQuestJieMiSelectAnswerId = JsonMapper.ToObject<Dictionary<long, Dictionary<int, int>>>(data["m_SaveQuestJieMiSelectAnswerId"].ToString());
		}
		if (data.ContainsKey("m_SaveFinishQuestJieMiId"))
		{
			m_SaveFinishQuestJieMiId = JsonMapper.ToObject<Dictionary<long, List<int>>>(data["m_SaveFinishQuestJieMiId"].ToString());
		}
		if (data.ContainsKey("m_Mystiques"))
		{
			m_Mystiques = JsonMapper.ToObject<List<int>>(data["m_Mystiques"].ToString());
		}
		if (data.ContainsKey("m_MystiqueUsePoint"))
		{
			m_MystiqueUsePoint = JsonMapper.ToObject<Dictionary<long, int>>(data["m_MystiqueUsePoint"].ToString());
		}
		if (data.ContainsKey("m_GameTimeYear"))
		{
			m_GameTimeYear = (int)data["m_GameTimeYear"];
		}
		if (data.ContainsKey("m_GameTimeMonth"))
		{
			m_GameTimeMonth = (int)data["m_GameTimeMonth"];
		}
		if (data.ContainsKey("m_GameTimeDay"))
		{
			m_GameTimeDay = (int)data["m_GameTimeDay"];
		}
		if (data.ContainsKey("m_DaZhaoCiShu"))
		{
			m_DaZhaoCiShu = (int)data["m_DaZhaoCiShu"];
		}
		if (data.ContainsKey("m_LunDaoWithNpc"))
		{
			m_LunDaoWithNpc = JsonMapper.ToObject<Dictionary<long, int>>(data["m_LunDaoWithNpc"].ToString());
		}
		if (data.ContainsKey("m_NpcZhengSongItems"))
		{
			m_NpcZhengSongItems = JsonMapper.ToObject<Dictionary<long, List<NpcZhengSongItemInfo>>>(data["m_NpcZhengSongItems"].ToString());
		}
		if (data.ContainsKey("m_DiaoYuCount"))
		{
			m_DiaoYuCount = (int)data["m_DiaoYuCount"];
		}
		if (data.ContainsKey("m_XiaQiSuccessCount"))
		{
			m_XiaQiSuccessCount = (int)data["m_XiaQiSuccessCount"];
		}
		if (data.ContainsKey("m_KilledSpwanNpcCount"))
		{
			m_KilledSpwanNpcCount = JsonMapper.ToObject<Dictionary<long, int>>(data["m_KilledSpwanNpcCount"].ToString());
		}
		if (data.ContainsKey("m_KilledNpcCount"))
		{
			m_KilledNpcCount = (int)data["m_KilledNpcCount"];
		}
		if (data.ContainsKey("m_CardSlots"))
		{
			m_CardSlots = JsonMapper.ToObject<List<int>>(data["m_CardSlots"].ToString());
		}
		if (data.ContainsKey("m_Friend"))
		{
			m_Friend = JsonMapper.ToObject<List<long>>(data["m_Friend"].ToString());
		}
		if (data.ContainsKey("m_ShopBuyCount"))
		{
			m_ShopBuyCountDic = JsonMapper.ToObject<Dictionary<long, int>>(data["m_ShopBuyCount"].ToString());
		}
		if (data.ContainsKey("m_AchievementList"))
		{
			m_AchievementList = JsonMapper.ToObject<List<long>>(data["m_AchievementList"].ToString());
		}
		if (data.ContainsKey("m_AchievementYouli"))
		{
			m_AchievementYouli = (int)data["m_AchievementYouli"];
		}
		if (data.ContainsKey("m_CardSkills"))
		{
			m_CardSkills = JsonMapper.ToObject<List<int>>(data["m_CardSkills"].ToString());
		}
		if (data.ContainsKey("m_MenPaiTalentList"))
		{
			m_MenPaiTalentList = JsonMapper.ToObject<List<int>>(data["m_MenPaiTalentList"].ToString());
		}
		if (data.ContainsKey("m_ShowItemTrigger"))
		{
			m_ShowItemTrigger = JsonMapper.ToObject<Dictionary<long, int>>(data["m_ShowItemTrigger"].ToString());
		}
		if (data.ContainsKey("m_ShowedYingDaoIds"))
		{
			m_ShowedYingDaoIds = JsonMapper.ToObject<List<int>>(data["m_ShowedYingDaoIds"].ToString());
		}
		if (data.ContainsKey("m_Enemy"))
		{
			m_Enemy = JsonMapper.ToObject<List<long>>(data["m_Enemy"].ToString());
		}
		if (data.ContainsKey("m_TriggerTips"))
		{
			m_TriggerTips = JsonMapper.ToObject<List<long>>(data["m_TriggerTips"].ToString());
		}
		if (data.ContainsKey("m_ShowOrHideButtons"))
		{
			m_ShowOrHideButtons = (bool)data["m_ShowOrHideButtons"];
		}
		if (data.ContainsKey("m_haveMale"))
		{
			base.m_haveMale = (bool)data["m_haveMale"];
		}
		base.m_lockHp = false;
		if (data.ContainsKey("m_CardCamp"))
		{
			m_CardCamp = (int)data["m_CardCamp"];
		}
		if (data.ContainsKey("m_WinedNpc"))
		{
			m_WinedNpc = JsonMapper.ToObject<List<long>>(data["m_WinedNpc"].ToString());
		}
		if (data.ContainsKey("m_KilledNpc"))
		{
			m_KilledNpc = JsonMapper.ToObject<List<long>>(data["m_KilledNpc"].ToString());
		}
		if (data.ContainsKey("m_KetouCount"))
		{
			m_KetouCount = (int)data["m_KetouCount"];
		}
		m_Yindao.Clear();
		if (data.ContainsKey("m_Yindao"))
		{
			m_Yindao = JsonMapper.ToObject<List<int>>(data["m_Yindao"].ToString());
		}
		if (data.ContainsKey("m_CustomMapMuBiaoPos"))
		{
			m_CustomMapMuBiaoPos = Tools.StringToVector3(data["m_CustomMapMuBiaoPos"].ToString());
		}
		if (data.ContainsKey("m_CustomMapMuBiaoPosDic") && Debuger.EnableLog)
		{
			Debuger.LogError(data["m_CustomMapMuBiaoPosDic"].ToString());
		}
		if (data.ContainsKey("m_CustomTragetInfos"))
		{
			List<CustomTargetInfo> list2 = JsonMapper.ToObject<List<CustomTargetInfo>>(data["m_CustomTragetInfos"].ToString());
			m_customTargetInfos.Clear();
			foreach (CustomTargetInfo item14 in list2)
			{
				m_customTargetInfos.Add(new CustomTargetInfoData
				{
					data = item14
				});
			}
		}
		if (data.ContainsKey("m_MinedOrCaiJiSpawnPointId"))
		{
			m_MinedOrCaiJiSpawnPointId = JsonMapper.ToObject<List<long>>(data["m_MinedOrCaiJiSpawnPointId"].ToString());
		}
		if (data.ContainsKey("m_ShowWuXueButton"))
		{
			m_ShowWuXueButton = (bool)data["m_ShowWuXueButton"];
		}
		if (data.ContainsKey("m_RandomnameKeyListMALE"))
		{
			m_RandomnameKeyListMALE = JsonMapper.ToObject<List<int>>(data["m_RandomnameKeyListMALE"].ToString());
		}
		if (data.ContainsKey("m_RandomnameKeyListFEMAL"))
		{
			m_RandomnameKeyListFEMAL = JsonMapper.ToObject<List<int>>(data["m_RandomnameKeyListFEMAL"].ToString());
		}
		if (data.ContainsKey("m_FinishedTimeLienPaths"))
		{
			m_FinishedTimeLienPaths = JsonMapper.ToObject<List<string>>(data["m_FinishedTimeLienPaths"].ToString());
		}
		if (data.ContainsKey("m_MapViewNewFilterToggle"))
		{
			m_MapViewNewFilterToggle = JsonMapper.ToObject<Dictionary<int, bool>>(data["m_MapViewNewFilterToggle"].ToString());
		}
		if (data.ContainsKey("m_meigeyueqingzhuangtai"))
		{
			m_meigeyueqingzhuangtai = JsonMapper.ToObject<List<string>>(data["m_meigeyueqingzhuangtai"].ToString());
		}
		if (data.ContainsKey("m_meige10tianqingzhuangtai"))
		{
			m_meige10tianqingzhuangtai = JsonMapper.ToObject<List<string>>(data["m_meige10tianqingzhuangtai"].ToString());
		}
		if (data.ContainsKey("m_Last10tianzhuangtaiTime"))
		{
			m_Last10tianzhuangtaiTime = double.Parse(data["m_Last10tianzhuangtaiTime"].ToString());
		}
		if (data.ContainsKey("m_BuKuaiNpcIds"))
		{
			m_BuKuaiNpcIds = JsonMapper.ToObject<List<long>>(data["m_BuKuaiNpcIds"].ToString());
		}
		if (data.ContainsKey("m_MenPaiEntrustFinisheCount"))
		{
			m_MenPaiEntrustFinisheCount = JsonMapper.ToObject<Dictionary<int, int>>(data["m_MenPaiEntrustFinisheCount"].ToString());
		}
		if (data.ContainsKey("m_MenPaiXuanShangFinisheCount"))
		{
			m_MenPaiXuanShangFinisheCount = JsonMapper.ToObject<Dictionary<int, int>>(data["m_MenPaiXuanShangFinisheCount"].ToString());
		}
		if (data.ContainsKey("m_IsInBuKuaiZhuiSha"))
		{
			m_IsInBuKuaiZhuiSha = (bool)data["m_IsInBuKuaiZhuiSha"];
		}
		if (data.ContainsKey("titleId"))
		{
			titleId = (int)data["titleId"];
		}
		if (data.ContainsKey("m_TotalGetXiuWei"))
		{
			m_TotalGetXiuWei = (int)data["m_TotalGetXiuWei"];
		}
		if (data.ContainsKey("m_HaveMenPaiQuest"))
		{
			m_HaveMenPaiQuest = (bool)data["m_HaveMenPaiQuest"];
		}
		if (data.ContainsKey("m_JoinTeamIdList"))
		{
			m_JoinTeamIdList = JsonMapper.ToObject<List<long>>(data["m_JoinTeamIdList"].ToString());
		}
		if (data.ContainsKey("m_IsGuideToDaZuoPoint"))
		{
			m_IsGuideToDaZuoPoint = (bool)data["m_IsGuideToDaZuoPoint"];
		}
		if (data.ContainsKey("m_BuildGUidList"))
		{
			m_BuildGUidList = JsonMapper.ToObject<List<long>>(data["m_BuildGUidList"].ToString());
		}
		if (data.ContainsKey("beforeShiZhuangId"))
		{
			beforeShiZhuangId = (int)data["beforeShiZhuangId"];
		}
		if (data.ContainsKey("xiayunluChenghao"))
		{
			xiayunluChenghao = data["xiayunluChenghao"].ToString();
		}
		m_KeyItemList.Clear();
		if (data.ContainsKey("m_KeyItemList"))
		{
			m_KeyItemList = JsonMapper.ToObject<List<long>>(data["m_KeyItemList"].ToString());
		}
		if (data.ContainsKey("m_ZhanShenTaFinishRound"))
		{
			m_ZhanShenTaFinishRound = (int)data["m_ZhanShenTaFinishRound"];
		}
		m_BuildPrototypeDir.Clear();
		RemoveExtraDLCItem();
		m_itemStorage.GetActiveItem();
	}

	private void RemoveExtraDLCItem()
	{
		List<long> list = new List<long>();
		if (AppGame.Instance.m_MobileTest)
		{
			foreach (KeyValuePair<string, List<long>> item2 in DLC_Prototype.mTemplateListByDLCId)
			{
				if (item2.Key.Equals("2"))
				{
					continue;
				}
				foreach (long item3 in item2.Value)
				{
					if (!UploadFile.IsItemActive(item3))
					{
						list.Add(item3);
					}
				}
			}
		}
		else
		{
			foreach (KeyValuePair<string, List<long>> item4 in DLC_Prototype_Mobile.mTemplateListByDLCId)
			{
				if (item4.Key.Equals("2"))
				{
					continue;
				}
				foreach (long item5 in item4.Value)
				{
					if (!UploadFile.IsItemActive(item5))
					{
						list.Add(item5);
					}
				}
			}
		}
		int num = 0;
		List<Item> equipedItemList = m_itemStorage.GetEquipedItemList();
		foreach (long item6 in list)
		{
			num = m_itemStorage.GetItemCount(item6);
			if (num <= 0)
			{
				continue;
			}
			foreach (Item item7 in equipedItemList)
			{
				if (item7.GetItemPro() != null && item7.GetItemPro().itemId == item6)
				{
					m_itemStorage.EquipItem(item7, bOn: false, -1, mbRemove: false, 0L);
					equipedItemList = m_itemStorage.GetEquipedItemList();
					break;
				}
			}
			m_itemStorage.RemoveItem(item6, num, mbPopMsgBox: false);
		}
		for (int i = m_itemStorage.SubSlotBagBegin; i < m_itemStorage.SubSlotBagEnd; i++)
		{
			Item item = m_itemStorage.GetItem(i);
			if (item != null && item.GetItemPro() != null)
			{
				bool flag = item.GetItemPro().type == 6 && (item.GetItemPro().subType == 1 || item.GetItemPro().subType == 6);
				if (((item.GetItemPro().type == 1 && (item.GetItemPro().subType == 9 || item.GetItemPro().subType == 10 || item.GetItemPro().subType == 11)) || flag) && (item.GetItemPro().miscvalue4 == "1" || flag) && AppGame.Instance.m_CheckDlc && !UploadFile.IsItemActive(item.GetItemPro().itemId))
				{
					m_itemStorage.RemoveItem(item.GetItemPro().itemId, 1, mbPopMsgBox: false);
				}
			}
		}
	}

	public void SaveForHSLJ(JsonData data)
	{
		base.m_bInitLoad = true;
		if (!data.ContainsKey(guid.ToString()))
		{
			data[guid.ToString()] = new JsonData();
		}
		JsonData jsonData = data[guid.ToString()];
		jsonData["isActive"] = base.isActive;
		JsonWriterWrap jsonWriterWrap = new JsonWriterWrap();
		jsonWriterWrap.jsonData = jsonData;
		m_AttriManager.Save(jsonWriterWrap);
		m_itemStorage.Save(jsonWriterWrap);
		m_JingMaiGraphMgr.Save(jsonWriterWrap);
		m_JingMaiEditManager.Save(jsonWriterWrap);
		m_GuanTongManager.Save(jsonWriterWrap);
		m_JingJieGraphMgr.Save(jsonWriterWrap);
		m_MiJiMgr.Save(jsonWriterWrap);
		m_SpellManager.Save(jsonWriterWrap);
		jsonData["playerPrototypeGroupId"] = playerPrototypeGroupId;
		jsonData["name"] = m_name;
		if (jingjieGangLevel != 0)
		{
			jsonData["jingjieGangLevel"] = jingjieGangLevel;
		}
		jsonData["talents"] = JsonMapper.ToJson(m_TalentList);
	}

	public void LoadUseModId(JsonData data)
	{
		UseModIdKeyPair.Clear();
		Singleton<DataMgr>.Instance.ClearModDB();
		if (!data.ContainsKey("UseModIdKeyPair"))
		{
			return;
		}
		UseModIdKeyPair = JsonMapper.ToObject<Dictionary<ulong, int>>(data["UseModIdKeyPair"].ToString());
		foreach (KeyValuePair<ulong, int> item in UseModIdKeyPair)
		{
			GameSaving.Instance.ModIdMax = Math.Max(item.Value, GameSaving.Instance.ModIdMax);
		}
	}

	public override bool IsNeedSave()
	{
		return true;
	}

	public override void Save(JsonWriterWrap subData)
	{
		SaveUnitEntity(subData);
		foreach (GameSaving.ModID useModel in GameSaving.Instance.useModels)
		{
			if (!UseModIdKeyPair.ContainsKey(useModel.platformModId))
			{
				UseModIdKeyPair.Add(useModel.platformModId, useModel.modId);
			}
			GameSaving.Instance.ModIdMax = Math.Max(useModel.modId, GameSaving.Instance.ModIdMax);
		}
		m_AttriManager.Save(subData);
		m_itemStorage.Save(subData);
		m_SocialManager.Save(subData);
		m_JingMaiGraphMgr.Save(subData);
		m_JingMaiEditManager.Save(subData);
		m_GuanTongManager.Save(subData);
		m_JingJieGraphMgr.Save(subData);
		m_MiJiMgr.Save(subData);
		m_SpellManager.Save(subData);
		m_LianZhaoGraphMgr.Save(subData);
		m_QingGongGraphMgr.Save(subData);
		m_StuntManager.Save(subData);
		subData.WriteProperty("playerPrototypeGroupId", playerPrototypeGroupId);
		subData.WriteProperty("name", m_name);
		subData.WriteProperty("m_GamePlayedSecond", m_GamePlayedSecond);
		if (jingjieGangLevel != 0)
		{
			subData.WriteProperty("jingjieGangLevel", jingjieGangLevel);
		}
		if (GetCurFaceInfo() != null)
		{
			GetCurFaceInfo().Save(subData);
		}
		subData.WriteProperty("m_CurFaceInfoDir", m_CurFaceInfoDir.Count);
		int num = 0;
		foreach (KeyValuePair<int, CustomFaceInfo> item in m_CurFaceInfoDir)
		{
			JsonWriterWrap jsonWriterWrap = subData.NewJsonData($"m_CurFaceInfoDir{item.Key}");
			jsonWriterWrap.WriteObjectStart();
			item.Value.Save(jsonWriterWrap);
			jsonWriterWrap.WriteEndObject();
			subData.WriteProperty($"m_CurFaceInfoDir{num++}", item.Key);
		}
		m_Quest.Save(subData);
		m_ChuanwenMgr.Save(subData);
		m_randomEvents.Save(subData);
		m_MailManager.Save(subData);
		m_Team.Save(subData);
		List<long> recipes = m_Recipes;
		if (recipes != null && recipes.Count > 0)
		{
			subData.WritePropertyJson("learnedpeifang", m_Recipes);
		}
		subData.WriteProperty("SceneInteractState", m_SceneInteractiveState.Count);
		num = 0;
		foreach (KeyValuePair<string, int> item2 in m_SceneInteractiveState)
		{
			subData.WriteProperty($"SceneInteractState{num++}", item2.Key);
			subData.WriteProperty("SceneInteractState" + item2.Key, item2.Value.ToString());
		}
		subData.WritePropertyJson("itemLootCount", m_itemLootCount);
		subData.WritePropertyJson("FirstKillLoot", m_FirstKillLoot);
		subData.WritePropertyJson("NeedHideGameObjects", m_NeedHideGameObjects);
		subData.WritePropertyJson("m_NeedHideGameObjects2", m_NeedHideGameObjects2.ToList());
		subData.WritePropertyJson("livingAddSkillUseTimes", livingAddSkillUseTimes);
		subData.WritePropertyJson("livingSkillUseTimes", livingSkillUseTimes);
		subData.WritePropertyJson("livingMakedItems", livingMakedItems);
		subData.WritePropertyJson("livingCreatedShenBinItems", livingCreatedShenBinItems);
		subData.WritePropertyJson("livingMishu109UseTime", livingMishu109UseTime);
		subData.WritePropertyJson("UseModIdKeyPair", UseModIdKeyPair);
		subData.WritePropertyJson("m_SceneObjectAnimDic", m_SceneObjectAnimDic);
		subData.WritePropertyJson("m_SceneObjectPosDic", m_SceneObjectPosDic);
		subData.WritePropertyJson("SceneInteractiveStateStr", m_SceneInteractiveStatePosStr);
		subData.WritePropertyJson("m_PlayerUsedItemCount", m_PlayerUsedItemCount);
		subData.WritePropertyJson("m_SceneCustomObjStateDic", m_SceneCustomObjStateDic);
		subData.WritePropertyJson("talents", m_TalentList);
		List<long> recipes2 = m_Recipes;
		if (recipes2 != null && recipes2.Count > 0)
		{
			subData.WritePropertyJson("learnedpeifang", m_Recipes);
		}
		subData.WritePropertyJson("m_XianLiaoGuoStringLangIds", m_XianLiaoGuoStringLangIds);
		subData.WritePropertyJson("m_RobKillNpc", m_RobKillNpc);
		subData.WritePropertyJson("m_FoeKillNpc", m_FoeKillNpc);
		subData.WriteProperty("m_RevengeTime", m_RevengeTime.ToString());
		subData.WritePropertyJson("m_JaoHuGuoNpcIds", m_JaoHuGuoNpcIds);
		subData.WritePropertyJson("m_CompareRecord", m_CompareRecord);
		subData.WritePropertyJson("m_TeleportNpc", m_TeleportNpc);
		subData.WritePropertyJson("m_DesdroyedObject", m_DesdroyedObject);
		subData.WritePropertyJson("m_DesdroyedObjectNpcId", m_DesdroyedObjectNpcId);
		subData.WritePropertyJson("m_KilledNpcByWeapon", m_KilledNpcByWeaponDir);
		subData.WritePropertyJson("m_NpcAutoChatFinishDialogIds", m_NpcAutoChatFinishDialogIds);
		subData.WritePropertyJson("m_ShowedOnceAnim", m_ShowedOnceAnim);
		subData.WriteProperty("m_LastGetXiuWeiTime", m_LastGetXiuWeiTime);
		subData.WritePropertyJson("m_StoredSpell", m_StoredSpell);
		subData.WritePropertyJson("m_JieMiQuestJinDu", m_JieMiQuestJinDu);
		subData.WritePropertyJson("m_JieMiQuestJinDuSunXu", m_JieMiQuestJinDuSunXu);
		subData.WritePropertyJson("m_JieMiQuestJinDuIsSuccess", m_JieMiQuestJinDuIsSuccess);
		subData.WritePropertyJson("m_JieMiQuestClosedIds", m_JieMiQuestClosedIds);
		subData.WritePropertyJson("m_JieMiQuestRightCount", m_JieMiQuestRightCount);
		subData.WritePropertyJson("m_MatchStrShowConditionQuestJieMiIds", m_MatchStrShowConditionQuestJieMiIds);
		subData.WritePropertyJson("m_ErrorSecondQuestJieMiIds", m_ErrorSecondQuestJieMiIds);
		subData.WritePropertyJson("m_SaveQuestJieMiSelectAnswerId", m_SaveQuestJieMiSelectAnswerId);
		subData.WritePropertyJson("m_SaveFinishQuestJieMiId", m_SaveFinishQuestJieMiId);
		subData.WritePropertyJson("m_CardSlots", m_CardSlots);
		subData.WritePropertyJson("m_Friend", m_Friend);
		subData.WritePropertyJson("m_ShopBuyCount", m_ShopBuyCountDic);
		subData.WritePropertyJson("m_CreateItemDic", m_CreateItemDic);
		subData.WritePropertyJson("m_AchievementList", m_AchievementList);
		subData.WriteProperty("m_AchievementYouli", m_AchievementYouli);
		List<int> cardSkills = m_CardSkills;
		if (cardSkills != null && cardSkills.Count > 0)
		{
			subData.WritePropertyJson("m_CardSkills", m_CardSkills);
		}
		List<int> menPaiTalentList = m_MenPaiTalentList;
		if (menPaiTalentList != null && menPaiTalentList.Count > 0)
		{
			subData.WritePropertyJson("m_MenPaiTalentList", m_MenPaiTalentList);
		}
		Dictionary<long, int> showItemTrigger = m_ShowItemTrigger;
		if (showItemTrigger != null && showItemTrigger.Count > 0)
		{
			subData.WritePropertyJson("m_ShowItemTrigger", m_ShowItemTrigger);
		}
		subData.WriteProperty("m_haveMale", base.m_haveMale);
		subData.WritePropertyJson("m_Yindao", m_Yindao);
		subData.WritePropertyJson("m_RandomnameKeyListMALE", m_RandomnameKeyListMALE);
		subData.WritePropertyJson("m_RandomnameKeyListFEMAL", m_RandomnameKeyListFEMAL);
		foreach (int item3 in m_ConditionSavedScript.Keys.ToList())
		{
			int id = item3;
			AutomatScript script = AutomatScriptManager.Instance.GetScript((uint)id, this);
			if (script == null)
			{
				m_NeedSaveScript[item3] = "";
			}
			else
			{
				m_NeedSaveScript[item3] = script.GetCurrentStateName();
			}
		}
		subData.WritePropertyJson("m_ConditionSavedScript", m_ConditionSavedScript);
		List<int> mystiques = m_Mystiques;
		if (mystiques != null && mystiques.Count > 0)
		{
			subData.WritePropertyJson("m_Mystiques", m_Mystiques);
		}
		Dictionary<long, int> mystiqueUsePoint = m_MystiqueUsePoint;
		if (mystiqueUsePoint != null && mystiqueUsePoint.Count > 0)
		{
			subData.WritePropertyJson("m_MystiqueUsePoint", m_MystiqueUsePoint);
		}
		subData.WriteProperty("m_GameTimeYear", m_GameTimeYear);
		subData.WriteProperty("m_GameTimeMonth", m_GameTimeMonth);
		subData.WriteProperty("m_GameTimeDay", m_GameTimeDay);
		subData.WriteProperty("m_DaZhaoCiShu", m_DaZhaoCiShu);
		subData.WritePropertyJson("m_LunDaoWithNpc", m_LunDaoWithNpc);
		subData.WritePropertyJson("m_NpcZhengSongItems", m_NpcZhengSongItems);
		subData.WriteProperty("m_XiaQiSuccessCount", m_XiaQiSuccessCount);
		subData.WriteProperty("m_DiaoYuCount", m_DiaoYuCount);
		subData.WritePropertyJson("m_KilledSpwanNpcCount", m_KilledSpwanNpcCount);
		subData.WriteProperty("m_KilledNpcCount", m_KilledNpcCount);
		subData.WritePropertyJson("m_ShowedYingDaoIds", m_ShowedYingDaoIds);
		subData.WritePropertyJson("m_Enemy", m_Enemy);
		subData.WriteProperty("m_ShowOrHideButtons", m_ShowOrHideButtons);
		subData.WritePropertyJson("m_TriggerTips", m_TriggerTips);
		subData.WriteProperty("m_lockHp", base.m_lockHp);
		subData.WriteProperty("m_CardCamp", m_CardCamp);
		subData.WritePropertyJson("m_WinedNpc", m_WinedNpc);
		subData.WritePropertyJson("m_KilledNpc", m_KilledNpc);
		subData.WriteProperty("m_KetouCount", m_KetouCount);
		subData.WriteProperty("m_CustomMapMuBiaoPos", m_CustomMapMuBiaoPos.ToString());
		List<CustomTargetInfo> list = new List<CustomTargetInfo>();
		foreach (CustomTargetInfoData customTargetInfo in m_customTargetInfos)
		{
			list.Add(customTargetInfo.data);
		}
		subData.WritePropertyJson("m_CustomTragetInfos", list);
		subData.WritePropertyJson("m_MinedOrCaiJiSpawnPointId", m_MinedOrCaiJiSpawnPointId);
		subData.WriteProperty("m_ShowWuXueButton", m_ShowWuXueButton);
		subData.WritePropertyJson("m_FinishedTimeLienPaths", m_FinishedTimeLienPaths);
		subData.WritePropertyJson("m_MapViewNewFilterToggle", m_MapViewNewFilterToggle);
		subData.WritePropertyJson("m_meigeyueqingzhuangtai", m_meigeyueqingzhuangtai);
		subData.WritePropertyJson("m_meige10tianqingzhuangtai", m_meige10tianqingzhuangtai);
		subData.WriteProperty("m_Last10tianzhuangtaiTime", m_Last10tianzhuangtaiTime.ToString());
		subData.WritePropertyJson("m_BuKuaiNpcIds", m_BuKuaiNpcIds);
		subData.WritePropertyJson("m_MenPaiEntrustFinisheCount", m_MenPaiEntrustFinisheCount);
		subData.WritePropertyJson("m_MenPaiXuanShangFinisheCount", m_MenPaiXuanShangFinisheCount);
		subData.WriteProperty("m_IsInBuKuaiZhuiSha", m_IsInBuKuaiZhuiSha);
		subData.WriteProperty("titleId", titleId);
		subData.WriteProperty("m_TotalGetXiuWei", m_TotalGetXiuWei);
		subData.WritePropertyJson("m_JoinTeamIdList", m_JoinTeamIdList);
		subData.WritePropertyJson("m_BuildGUidList", m_BuildGUidList);
		subData.WriteProperty("m_IsGuideToDaZuoPoint", m_IsGuideToDaZuoPoint);
		subData.WriteProperty("beforeShiZhuangId", beforeShiZhuangId);
		if (!string.IsNullOrEmpty(xiayunluChenghao))
		{
			subData.WriteProperty("xiayunluChenghao", xiayunluChenghao);
		}
		if (m_KeyItemList.Count > 0)
		{
			subData.WritePropertyJson("m_KeyItemList", m_KeyItemList);
		}
		subData.WriteProperty("m_ZhanShenTaFinishRound", m_ZhanShenTaFinishRound);
	}
}
