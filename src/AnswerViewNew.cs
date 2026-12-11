using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AnswerViewNew : Form
{
	public enum AnswerViewTabType
	{
		AVTT_OLD,
		AVTT_NEW,
		AVTT_EXTRA
	}

	public enum AnswerActiveType
	{
		Type_None,
		Type_Task,
		Type_ChuanWen,
		Type_Attri
	}

	public enum ExtraConditonType
	{
		ECT_None = -1,
		ECT_Chat = 0,
		ECT_Task = 1,
		ECT_ChuanWen = 2,
		ECT_Item = 3,
		ECT_Taolu = 4,
		ECT_Talent = 5,
		ECT_Xinfa = 6,
		ECT_GoodWill = 7,
		ECT_ShengWang = 8,
		ECT_Money = 9,
		ECT_PkSuccessCount = 10,
		ECT_ChatSocial = 11,
		ECT_TeamMember = 12,
		ECT_MenPaiHaogan = 13,
		ECT_TeamFightPower = 14,
		ECT_BattleWinorNot = 15,
		ECT_TalentGraph = 16,
		ECT_NPCLEVEL = 17,
		ECT_NPCATTRI = 18,
		ECT_GangMember = 19,
		ECT_NpcFunction = 20,
		ECT_NoItem = 21,
		ECT_GamePlusTime = 22,
		ECT_NpcHasItem = 23,
		ECT_AutoChat = 24,
		ECT_MEAASGE = 25,
		ECT_SceneInteract = 26,
		ECT_ISBEATSOMENPC = 27,
		ECT_UsedItemCount = 28,
		ECT_IsInBottleneck = 29,
		ECT_IsBubbleChatHappened = 30,
		ECT_IsBubbleChatComplete = 31,
		ECT_EntrustChuanhua = 32,
		ECT_EntrustFinisedQuestJiemi = 33,
		ECT_EntrustCanFiniseEntrustKeys = 34,
		ECT_EntrustChuandiWuping = 35,
		ECT_EntrustChuandiWupingRandom = 36,
		ECT_EntrustPlayerHasItem = 37,
		ECT_EntrustFinishRandomQuestion = 38,
		ECT_EntrustUseLiveSkillTime = 39,
		ECT_EntrustNpcHaveItemOrLootGroup = 40,
		ECT_EntrustKillAllSwapPointNpc = 41,
		ECT_EntrustKillNpc = 42,
		ECT_PlayerWeaponType = 43,
		ECT_PlayerJingxi = 44,
		ECT_EntrastPlayerHasEntrstItem = 45,
		ECT_ScriptFinised = 46,
		ECT_FieldEvent_KillNpc = 47,
		ECT_FieldEvent_WinNpc = 48,
		ECT_FieldEvent_NpcWeiTuoFinished = 49,
		ECT_PlayerZaiShuShang = 50,
		ECT_PlayerToTargetHorizontalDistance = 51,
		ECT_NpcIsAnim = 52,
		ECT_JingYuZhuEventIsRuning = 53,
		ECT_JingYuZhuEventCanRefresh = 54,
		ECT_EntrustCheckKillDiDuiNpcCountEnouph = 55,
		ECT_GameObjectVisible = 56,
		ECT_HasXianLiaoGuoStringLangId = 57,
		ECT_CheckPlayerToSpawnPointNpcDis = 58,
		ECT_CheckSpawnPointNpcAnim = 59,
		ECT_NpcJiaoHuGuo = 60,
		ECT_NPCTeleport = 61,
		ECT_FirstQiYuXiaoXiGet = 62,
		ECT_FirstXianShuoXiaoXiGet = 63,
		ECT_CheckPlayerEquipItem = 64,
		ECT_HasUnitInSight = 65,
		ECT_CheckUnitJingJie = 66,
		ECT_CheckPlayerMakeItem = 67,
		ECT_FriendshipValue = 68,
		ECT_EmotionValue = 69,
		ECT_IsNpcAutoChatFinished = 70,
		ECT_Social = 71,
		ECT_MailFinish = 72,
		ECT_DemolishObject = 73,
		ETC_JingMaiNode = 74,
		ECT_Attri = 75,
		ECT_PlayerAttackCount = 76,
		ECT_LootItemNpcType = 77,
		ECT_IsHour = 78,
		ECT_IsAcceptOrFinishEntrustXuanShang = 79,
		ECT_IsHaveStunt = 80,
		ECT_CurNpcTalkID = 81,
		ECT_SpawnPointCount = 82,
		ECT_KillNpcCount = 83,
		ECT_UnitAddBuff = 84,
		ECT_JingJieNode = 85,
		ECT_ISCHONGWU = 86,
		ECT_IsHaveCurrentChongWuBuff = 87,
		ECT_IsXunHua = 88,
		ECT_IsUnLockStunt = 89,
		ECT_IsCaijiSpawnpointid = 90,
		ECT_YouLi = 92,
		ECT_PlayerCastSpellPianXiang = 93,
		ECT_PlayerHaveMiji = 94,
		ECT_PlayerShopBuyCount = 95,
		ECT_PlayerCreateItemInfo = 96,
		ECT_CheckLifeUseCount = 97,
		ECT_CheckPlayerZhenLiLeft = 98,
		ECT_CheckPlayerRank = 99,
		ECT_IsTimeLineFinished = 100,
		ECT_ChekPlayerYouLiLevel = 101,
		ECT_IsPlayerJoinedCurrentNpcMenPai = 102,
		ECT_CheckPlayerMenPaiHaoGan = 103,
		ECT_IsPlayerMenPaiMenType = 104,
		ECT_ChcekCurDateByDay = 105,
		ECT_CheckPlayerToCurrentJiaoHuNpcMenPaiHaoGan = 106,
		ECT_ChcekCurDateByMonth = 107,
		ECT_MenPaiCanQieCuo = 108,
		ECT_MenPaiWeiTuoShuLiangCheck = 109,
		ECT_CheckPlayerZhenLiTotal = 110,
		ECT_CheckGameDiff = 111,
		ECT_WordEntryIdCount = 112,
		ECT_IsNpcWaitEntrustId = 113,
		ECT_CheckHaveMenPaiQuest = 114,
		ECT_CheckNpcCurMenPai = 115,
		ECT_CheckDiffComplete = 116,
		ECT_CheckCurTalkNpcISBeat = 117,
		ECT_CheckNpcISBeatByWeapon = 118,
		ECT_CheckNpcBeatCountByWeapon = 119,
		ECT_CheckMenPaiAttri = 120,
		ECT_CheckMenPaiSoldierLock = 121,
		ECT_CheckMenPaiBuildLevel = 122,
		ECT_CheckPlayerHaveMenPaiById = 123,
		ECT_CheckChild = 124,
		ECT_ShenBingCount = 125,
		ECT_MIJICount = 126,
		ECT_CoinCount = 127,
		ECT_MenPaiShenfenLevel = 128,
		ECT_IsMainMenPai = 129,
		ECT_CheckGlobalChuanWen = 130,
		ECT_HasZhanShenTaRecord = 131,
		ECT_IsMenPaiWorker = 132
	}

	public enum HappenType
	{
		HT_Pending,
		HT_Happened,
		HT_Doing,
		HT_NotFinish,
		HT_HasAccepted,
		HT_CanFinish,
		HT_Failed,
		HT_HasAcceptAndDoing,
		HT_HasNotAcceppt
	}

	public enum SocialType
	{
		ST_TalkDialog,
		ST_HaoGan,
		ST_QingFen
	}

	public enum SceneGameType
	{
		SGT_FOXIANG = 1
	}

	public struct MatchResult
	{
		public ExtraConditonType extraConditonType;

		public bool result;

		public List<string> conditionParams;
	}

	public static int m_answerSelectId;

	public static int m_extraSelectId;

	public TextMeshProUGUI txtQuest;

	public TextMeshProUGUI txtname;

	public Transform _dialoguePart;

	public RawImage _image;

	public Transform _rightPart;

	private Vector2 origPosRightPart;

	private UIItemGrid gridAnswer;

	private List<UIItemData> itemDataListAnswer = new List<UIItemData>();

	private UIItemGrid gridExtra;

	private List<UIItemData> itemDataListExtra = new List<UIItemData>();

	private int roleModelId;

	private Vector2 rightPartAnchOrigPos;

	private Vector2 extraAnchOrigPos;

	public static UnitEntity m_CurrentEntity;

	public static int checkNPCATTRIAddValue = 0;

	public static float checkNPCATTRIReduceRate = 0f;

	public static bool isDialogueClosed = true;

	private Coroutine isDialogueClosed_coroutine;

	public long m_FromScriptNpc;

	private static NpcEntity m_Entity
	{
		get
		{
			if (LearnViewNew.Instance != null && LearnViewNew.Instance.isShowNpc)
			{
				return LearnViewNew.Instance.npcEntity;
			}
			return WorldManager.Instance.m_PlayerEntity;
		}
	}

	public static void ClearStaticData()
	{
		m_answerSelectId = -1;
		m_extraSelectId = -1;
		m_CurrentEntity = null;
		checkNPCATTRIAddValue = 0;
		checkNPCATTRIReduceRate = 0f;
	}

	protected override void Awake()
	{
		base.Awake();
		gridAnswer = _rightPart.Find("answerGrid").GetComponent<UIItemGrid>();
		gridExtra = _rightPart.Find("extraGrid").GetComponent<UIItemGrid>();
		rightPartAnchOrigPos = _rightPart.GetComponent<RectTransform>().anchoredPosition;
		extraAnchOrigPos = gridExtra.GetComponent<RectTransform>().anchoredPosition;
		ResetData();
	}

	private void ResetData()
	{
		m_answerSelectId = -1;
		m_extraSelectId = -1;
		itemDataListAnswer = new List<UIItemData>();
		itemDataListExtra = new List<UIItemData>();
		_rightPart.GetComponent<RectTransform>().anchoredPosition = rightPartAnchOrigPos;
		gridExtra.GetComponent<RectTransform>().anchoredPosition = extraAnchOrigPos;
		checkNPCATTRIAddValue = 0;
		checkNPCATTRIReduceRate = 0f;
	}

	public static void SetCurrentMatchEntity(UnitEntity currentCheckEntity = null)
	{
		m_CurrentEntity = currentCheckEntity;
	}

	public static bool IsMatchMultCondition(string str, int modid)
	{
		if (Tools.IsStrAvailable(str))
		{
			string[] array = str.Split('+');
			for (int i = 0; i < array.Length; i++)
			{
				if (!IsMatchAnswerExtraConditions(array[i], modid))
				{
					return false;
				}
			}
		}
		return true;
	}

	public static bool IsMatchMultCondition(AnswerConditions[] conds, List<MatchResult> matchResults)
	{
		if (conds == null)
		{
			return true;
		}
		for (int i = 0; i < conds.Length; i++)
		{
			if (!IsMatchAnswerExtraConditions(conds[i], matchResults))
			{
				return false;
			}
		}
		return true;
	}

	public static bool IsMatchMultCondition(string str, List<MatchResult> matchResults)
	{
		string[] array = str.Split('+');
		for (int i = 0; i < array.Length; i++)
		{
			if (!IsMatchAnswerExtraConditions(array[i], 0, matchResults))
			{
				return false;
			}
		}
		return true;
	}

	public void StartView()
	{
		WorldManager.Instance.ShowMapAndTouch(mbShow: false);
		m_answerSelectId = -1;
		m_extraSelectId = -1;
		itemDataListAnswer.Clear();
		itemDataListExtra.Clear();
		ShowObj(_dialoguePart, isShow: false);
		ShowObj(_rightPart, isShow: false);
		ShowObj(gridAnswer.transform, isShow: false);
		ShowObj(gridExtra.transform, isShow: false);
	}

	public void InitAnswerOld(int index, long chatStrId, long guid, int type, int subId, bool interactable = true)
	{
		AppGame.Instance.DisableEscOnChat = true;
		gridAnswer.gameObject.SetActive(value: true);
		WorldManager.Instance.ShowMapAndTouch(mbShow: false);
		if (!WorldManager.Instance.IsPlayer(guid))
		{
			return;
		}
		AnswerItemData answerItemData = new AnswerItemData();
		answerItemData.configIndex = index;
		answerItemData.strChat = DataManager.ParseString(null, chatStrId);
		answerItemData.subId = subId;
		answerItemData.mbAnswerExtra = false;
		answerItemData.mbInteractable = interactable;
		switch ((AnswerActiveType)type)
		{
		case AnswerActiveType.Type_Task:
			if (!WorldManager.Instance.m_PlayerEntity.m_Quest.IsQuestFinished(subId))
			{
				answerItemData.mbInteractable = false;
			}
			break;
		}
		itemDataListAnswer.Add(answerItemData);
		gridAnswer.DataProvider = itemDataListAnswer;
		if ((bool)m_SelectablePanel && itemDataListAnswer.Count > 0)
		{
			gridAnswer.SelectItemSlot(0);
			m_SelectablePanel.ReCalcSelectables();
			m_SelectablePanel.CurrentSelection(null);
			m_SelectablePanel.FirstSelectable = gridAnswer.SelectItem.gameObject.GetComponent<Selectable>();
			m_SelectablePanel.OnFocus();
		}
	}

	public void InitAnswerNew(int index, long chatStrId, long guid, int type, string strConditions = null)
	{
		AppGame.Instance.DisableEscOnChat = true;
		gridAnswer.gameObject.SetActive(value: true);
		WorldManager.Instance.ShowMapAndTouch(mbShow: false);
		if (!WorldManager.Instance.IsPlayer(guid))
		{
			return;
		}
		bool mbInteractable = false;
		switch (type)
		{
		case 0:
			mbInteractable = true;
			break;
		case 1:
			if (strConditions == null)
			{
				DebugManager.ExDebugLogError("config is wrong");
			}
			else if (IsMatchAnswerExtraConditions(strConditions, 0))
			{
				mbInteractable = true;
			}
			break;
		}
		AnswerItemData answerItemData = new AnswerItemData();
		answerItemData.configIndex = index;
		answerItemData.strChat = DataManager.ParseString(null, chatStrId);
		answerItemData.subId = -1;
		answerItemData.mbAnswerExtra = false;
		answerItemData.mbInteractable = mbInteractable;
		itemDataListAnswer.Add(answerItemData);
		gridAnswer.DataProvider = itemDataListAnswer;
	}

	public void InitAnswerExtra(int index, int chatStrId, int guid, int type, string strConditions = null)
	{
		if (!WorldManager.Instance.IsPlayer(guid))
		{
			return;
		}
		bool flag = false;
		switch (type)
		{
		case 0:
			flag = true;
			break;
		case 1:
			if (strConditions == null)
			{
				DebugManager.ExDebugLogError("config is wrong");
			}
			else if (IsMatchAnswerExtraConditions(strConditions, 0))
			{
				flag = true;
			}
			break;
		}
		if (flag)
		{
			gridExtra.gameObject.SetActive(value: true);
			WorldManager.Instance.ShowMapAndTouch(mbShow: false);
			AnswerItemData answerItemData = new AnswerItemData();
			answerItemData.configIndex = index;
			answerItemData.strChat = DataManager.ParseString(null, chatStrId);
			answerItemData.subId = -1;
			answerItemData.mbAnswerExtra = true;
			answerItemData.mbInteractable = true;
			itemDataListExtra.Add(answerItemData);
			gridExtra.DataProvider = itemDataListExtra;
			if (gridAnswer.gameObject.activeSelf)
			{
				int childCount = gridAnswer.transform.childCount;
				Vector2 sizeDelta = gridAnswer.m_template.GetComponent<RectTransform>().sizeDelta;
				float y = gridAnswer.GetComponent<GridLayoutGroup>().spacing.y;
				float num = (sizeDelta.y + y) * (float)(++childCount);
				gridExtra.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 700f - num);
			}
		}
	}

	private static int MatchCount(AnswerCondition[] conditions, List<MatchResult> matchResults, bool isAllCheck = true)
	{
		int num = 0;
		foreach (AnswerCondition answerCondition in conditions)
		{
			bool flag = false;
			bool nor = answerCondition.nor;
			ExtraConditonType conditionType = answerCondition.conditionType;
			switch (conditionType)
			{
			case ExtraConditonType.ECT_Chat:
				flag = CheckConditionChat(answerCondition);
				break;
			case ExtraConditonType.ECT_AutoChat:
				flag = CheckAutoConditionChat(answerCondition);
				break;
			case ExtraConditonType.ECT_Task:
				flag = CheckConditionTask(answerCondition);
				break;
			case ExtraConditonType.ECT_ChuanWen:
				flag = CheckConditionChuanWen(answerCondition);
				break;
			case ExtraConditonType.ECT_Item:
				flag = CheckConditionItem(answerCondition);
				break;
			case ExtraConditonType.ECT_Taolu:
				flag = CheckConditionTaolu(answerCondition);
				break;
			case ExtraConditonType.ECT_Talent:
				flag = CheckConditionTalent(answerCondition);
				break;
			case ExtraConditonType.ECT_Xinfa:
				flag = CheckConditionXinfa(answerCondition);
				break;
			case ExtraConditonType.ECT_GoodWill:
				flag = CheckConditionGoodWill(answerCondition);
				break;
			case ExtraConditonType.ECT_ShengWang:
				flag = CheckConditionShengWang(answerCondition);
				break;
			case ExtraConditonType.ECT_Money:
				flag = CheckConditionMoney(answerCondition);
				break;
			case ExtraConditonType.ECT_PkSuccessCount:
				flag = CheckConditionPkSuccessCount(answerCondition);
				break;
			case ExtraConditonType.ECT_ChatSocial:
				flag = CheckConditionChatSocial(answerCondition);
				break;
			case ExtraConditonType.ECT_TeamMember:
				flag = CheckConditionTeamMemBer(answerCondition);
				break;
			case ExtraConditonType.ECT_MenPaiHaogan:
				flag = CheckConditionMenPaiHaogan(answerCondition);
				break;
			case ExtraConditonType.ECT_TeamFightPower:
				flag = CheckConditionTeamFightPower(answerCondition);
				break;
			case ExtraConditonType.ECT_BattleWinorNot:
				flag = CheckConditionBattleWinorNot(answerCondition);
				break;
			case ExtraConditonType.ECT_TalentGraph:
				flag = CheckConditionTalentGraph(answerCondition);
				break;
			case ExtraConditonType.ECT_NPCLEVEL:
				flag = CheckConditionNpcLevel(answerCondition);
				break;
			case ExtraConditonType.ECT_NPCATTRI:
				flag = CheckConditionNpcAttri(answerCondition);
				checkNPCATTRIAddValue = 0;
				break;
			case ExtraConditonType.ECT_GangMember:
				flag = CheckConditionGangMember(answerCondition);
				break;
			case ExtraConditonType.ECT_NpcFunction:
				flag = CheckConditionNpcFunctionComplete(answerCondition);
				break;
			case ExtraConditonType.ECT_NoItem:
				flag = CheckConditionNoItem(answerCondition);
				break;
			case ExtraConditonType.ECT_GamePlusTime:
				flag = CheckGamePlusTime(answerCondition);
				break;
			case ExtraConditonType.ECT_NpcHasItem:
				flag = CheckNpcHasItem(answerCondition);
				break;
			case ExtraConditonType.ECT_MEAASGE:
				flag = CheckMassage(answerCondition);
				break;
			case ExtraConditonType.ECT_SceneInteract:
				flag = CheckSceneInteract(answerCondition);
				break;
			case ExtraConditonType.ECT_ISBEATSOMENPC:
				flag = CheckBeatNpc(answerCondition);
				break;
			case ExtraConditonType.ECT_UsedItemCount:
				flag = CheckUsedItemCount(answerCondition);
				break;
			case ExtraConditonType.ECT_IsInBottleneck:
				flag = CheckIsInBottleneck(answerCondition);
				break;
			case ExtraConditonType.ECT_IsBubbleChatHappened:
				flag = CheckIsBubbleChatHappened(answerCondition);
				break;
			case ExtraConditonType.ECT_IsBubbleChatComplete:
				flag = CheckIsBubbleChatComplete(answerCondition);
				break;
			case ExtraConditonType.ECT_EntrustChuanhua:
				flag = CheckEntrustChuanhua(answerCondition);
				break;
			case ExtraConditonType.ECT_EntrustFinisedQuestJiemi:
				flag = CheckFinisedQuestJiemi(answerCondition);
				break;
			case ExtraConditonType.ECT_EntrustCanFiniseEntrustKeys:
				flag = EntrustCanFiniseEntrustKeys(answerCondition);
				break;
			case ExtraConditonType.ECT_EntrustChuandiWuping:
				flag = CheckEntrustChuandiWuping(answerCondition);
				break;
			case ExtraConditonType.ECT_EntrustChuandiWupingRandom:
				flag = CheckEntrustChuandiWupingRandom(answerCondition);
				break;
			case ExtraConditonType.ECT_EntrustPlayerHasItem:
				flag = CheckEntrustPlayerHasItem(answerCondition);
				break;
			case ExtraConditonType.ECT_EntrustFinishRandomQuestion:
				flag = CheckEntrustFinishRandomQuestion(answerCondition);
				break;
			case ExtraConditonType.ECT_EntrustUseLiveSkillTime:
				flag = CheckEntrustUseLiveSkillTime(answerCondition);
				break;
			case ExtraConditonType.ECT_EntrustNpcHaveItemOrLootGroup:
				flag = CheckEntrustNpcHaveItemOrLootGroup(answerCondition);
				break;
			case ExtraConditonType.ECT_EntrustKillAllSwapPointNpc:
				flag = CheckEntrustKillAllSwapPointNpc(answerCondition);
				break;
			case ExtraConditonType.ECT_EntrustKillNpc:
				flag = CheckEntrustKillNpc(answerCondition);
				break;
			case ExtraConditonType.ECT_PlayerWeaponType:
				flag = CheckPlayerWeaponType(answerCondition);
				break;
			case ExtraConditonType.ECT_PlayerJingxi:
				flag = CheckPlayerJingxi(answerCondition);
				break;
			case ExtraConditonType.ECT_EntrastPlayerHasEntrstItem:
				flag = EntrastPlayerHasEntrstItem(answerCondition);
				break;
			case ExtraConditonType.ECT_ScriptFinised:
				flag = ScriptFinised(answerCondition);
				break;
			case ExtraConditonType.ECT_FieldEvent_KillNpc:
				flag = FieldEvent_KillNpc(answerCondition);
				break;
			case ExtraConditonType.ECT_FieldEvent_WinNpc:
				flag = FieldEvent_WinNpc(answerCondition);
				break;
			case ExtraConditonType.ECT_FieldEvent_NpcWeiTuoFinished:
				flag = FieldEvent_NpcWeiTuoFinished(answerCondition);
				break;
			case ExtraConditonType.ECT_PlayerZaiShuShang:
				flag = PlayerZaiShuShang(answerCondition);
				break;
			case ExtraConditonType.ECT_PlayerToTargetHorizontalDistance:
				flag = PlayerToTargetHorizontalDistance(answerCondition);
				break;
			case ExtraConditonType.ECT_NpcIsAnim:
				flag = NpcIsAnim(answerCondition);
				break;
			case ExtraConditonType.ECT_JingYuZhuEventIsRuning:
				flag = JingYuZhuEventIsRuning(answerCondition);
				break;
			case ExtraConditonType.ECT_JingYuZhuEventCanRefresh:
				flag = JingYuZhuEventCanRefresh(answerCondition);
				break;
			case ExtraConditonType.ECT_EntrustCheckKillDiDuiNpcCountEnouph:
				flag = EntrustCheckKillDiDuiNpcCountEnouph(answerCondition);
				break;
			case ExtraConditonType.ECT_GameObjectVisible:
				flag = GameObjectVisibleMatch(answerCondition);
				break;
			case ExtraConditonType.ECT_HasXianLiaoGuoStringLangId:
				flag = HasXianLiaoGuoStringLangId(answerCondition);
				break;
			case ExtraConditonType.ECT_CheckPlayerToSpawnPointNpcDis:
				flag = CheckPlayerToSpawnPointNpcDis(answerCondition);
				break;
			case ExtraConditonType.ECT_CheckSpawnPointNpcAnim:
				flag = CheckSpawnPointNpcAnim(answerCondition);
				break;
			case ExtraConditonType.ECT_NpcJiaoHuGuo:
				flag = NpcJiaoHuGuo(answerCondition);
				break;
			case ExtraConditonType.ECT_NPCTeleport:
				flag = NpcReachTeleport(answerCondition);
				break;
			case ExtraConditonType.ECT_FirstQiYuXiaoXiGet:
				flag = FirstQiYuXiaoXiGet(answerCondition);
				break;
			case ExtraConditonType.ECT_FirstXianShuoXiaoXiGet:
				flag = FirstXianShuoXiaoXiGet(answerCondition);
				break;
			case ExtraConditonType.ECT_CheckPlayerEquipItem:
				flag = CheckPlayerEquipItem(answerCondition);
				break;
			case ExtraConditonType.ECT_HasUnitInSight:
				flag = HasUnitInSight(answerCondition);
				break;
			case ExtraConditonType.ECT_CheckUnitJingJie:
				flag = CheckUnitJingJie(answerCondition);
				break;
			case ExtraConditonType.ECT_CheckPlayerMakeItem:
				flag = CheckPlayerMakeItem(answerCondition);
				break;
			case ExtraConditonType.ECT_FriendshipValue:
				flag = CheckFriendshipValue(answerCondition);
				break;
			case ExtraConditonType.ECT_EmotionValue:
				flag = CheckEmotionValue(answerCondition);
				break;
			case ExtraConditonType.ECT_IsNpcAutoChatFinished:
				flag = IsNpcAutoChatFinished(answerCondition);
				break;
			case ExtraConditonType.ECT_Social:
				flag = CheckConditionSocial(answerCondition);
				break;
			case ExtraConditonType.ECT_MailFinish:
				flag = CheckConditionMail(answerCondition);
				break;
			case ExtraConditonType.ECT_DemolishObject:
				flag = CheckDemolishObject(answerCondition);
				break;
			case ExtraConditonType.ETC_JingMaiNode:
				flag = CheckConditionJingMaiNode(answerCondition);
				break;
			case ExtraConditonType.ECT_Attri:
				flag = CheckConditionAttri(answerCondition);
				break;
			case ExtraConditonType.ECT_WordEntryIdCount:
				flag = CheckWordEntryIdCount(answerCondition);
				break;
			case ExtraConditonType.ECT_PlayerAttackCount:
				flag = CheckPlayerAttackCount(answerCondition);
				break;
			case ExtraConditonType.ECT_LootItemNpcType:
				flag = CheckLootItemNpcType(answerCondition);
				break;
			case ExtraConditonType.ECT_IsHour:
				flag = CheckECT_IsHour(answerCondition);
				break;
			case ExtraConditonType.ECT_IsAcceptOrFinishEntrustXuanShang:
				flag = CheckECT_IsAcceptOrFinishEntrustXuanShang(answerCondition);
				break;
			case ExtraConditonType.ECT_IsHaveStunt:
				flag = CheckECT_IsHaveStunt(answerCondition);
				break;
			case ExtraConditonType.ECT_CurNpcTalkID:
				flag = ChekECT_IsCurNpcTalkID(answerCondition);
				break;
			case ExtraConditonType.ECT_SpawnPointCount:
				flag = CheckSpawnPointCount(answerCondition);
				break;
			case ExtraConditonType.ECT_KillNpcCount:
				flag = CheckKillNpcCount(answerCondition);
				break;
			case ExtraConditonType.ECT_UnitAddBuff:
				flag = CheckUnitAddBuff(answerCondition);
				break;
			case ExtraConditonType.ECT_JingJieNode:
				flag = CheckConditionJingJieNode(answerCondition);
				break;
			case ExtraConditonType.ECT_ISCHONGWU:
				flag = CheckISCHONGWU(answerCondition);
				break;
			case ExtraConditonType.ECT_IsHaveCurrentChongWuBuff:
				flag = CheckIsHaveCurrentChongWuBuff(answerCondition);
				break;
			case ExtraConditonType.ECT_IsXunHua:
				flag = CheckIsXunHua(answerCondition);
				break;
			case ExtraConditonType.ECT_IsUnLockStunt:
				flag = CheckECT_IsHaveStunt(answerCondition);
				break;
			case ExtraConditonType.ECT_IsCaijiSpawnpointid:
				flag = CheckIsCaijiSpawnpointid(answerCondition);
				break;
			case ExtraConditonType.ECT_YouLi:
				flag = CheckYouLi(answerCondition);
				break;
			case ExtraConditonType.ECT_PlayerCastSpellPianXiang:
				flag = PlayerCastSpellPianXiang(answerCondition);
				break;
			case ExtraConditonType.ECT_PlayerHaveMiji:
				flag = CheckHaveMiji(answerCondition);
				break;
			case ExtraConditonType.ECT_PlayerShopBuyCount:
				flag = CheckShopBuyCount(answerCondition);
				break;
			case ExtraConditonType.ECT_PlayerCreateItemInfo:
				flag = CheckCreateItemInfo(answerCondition);
				break;
			case ExtraConditonType.ECT_CheckLifeUseCount:
				flag = CheckLifeUseCount(answerCondition);
				break;
			case ExtraConditonType.ECT_CheckPlayerZhenLiLeft:
				flag = CheckPlayerZhenLiLeft(answerCondition);
				break;
			case ExtraConditonType.ECT_CheckPlayerZhenLiTotal:
				flag = CheckPlayerZhenLiTotal(answerCondition);
				break;
			case ExtraConditonType.ECT_CheckPlayerRank:
				flag = CheckPlayerRank(answerCondition);
				break;
			case ExtraConditonType.ECT_IsTimeLineFinished:
				flag = IsTimeLineFinished(answerCondition);
				break;
			case ExtraConditonType.ECT_ChekPlayerYouLiLevel:
				flag = CheckYouLiLevel(answerCondition);
				break;
			case ExtraConditonType.ECT_IsPlayerJoinedCurrentNpcMenPai:
				flag = IsNpcJoinedCurrentNpcMenPai(answerCondition);
				break;
			case ExtraConditonType.ECT_CheckPlayerMenPaiHaoGan:
				flag = CheckPlayerMenPaiHaoGan(answerCondition);
				break;
			case ExtraConditonType.ECT_IsPlayerMenPaiMenType:
				flag = IsPlayerMenPaiMenType(answerCondition);
				break;
			case ExtraConditonType.ECT_ChcekCurDateByDay:
				flag = ChcekCurDateByDay(answerCondition);
				break;
			case ExtraConditonType.ECT_CheckPlayerToCurrentJiaoHuNpcMenPaiHaoGan:
				flag = CheckPlayerToCurrentJiaoHuNpcMenPaiHaoGan(answerCondition);
				break;
			case ExtraConditonType.ECT_ChcekCurDateByMonth:
				flag = ChcekCurDateByMonth(answerCondition);
				break;
			case ExtraConditonType.ECT_MenPaiCanQieCuo:
				flag = MenPaiCanQieCuo(answerCondition);
				break;
			case ExtraConditonType.ECT_MenPaiWeiTuoShuLiangCheck:
				flag = MenPaiWeiTuoShuLiangCheck(answerCondition);
				break;
			case ExtraConditonType.ECT_CheckGameDiff:
				flag = CheckGameDiff(answerCondition);
				break;
			case ExtraConditonType.ECT_IsNpcWaitEntrustId:
				flag = CheckIsNpcWaitEntrustId(answerCondition);
				break;
			case ExtraConditonType.ECT_CheckHaveMenPaiQuest:
				flag = CheckHaveMenPaiQuest(answerCondition);
				break;
			case ExtraConditonType.ECT_CheckDiffComplete:
				flag = CheckIsDiffComplete(answerCondition);
				break;
			case ExtraConditonType.ECT_CheckNpcCurMenPai:
				flag = CheckCurNpcHaveMenPai(answerCondition);
				break;
			case ExtraConditonType.ECT_CheckCurTalkNpcISBeat:
				flag = CheckCurTalkNpcISBeat(answerCondition);
				break;
			case ExtraConditonType.ECT_CheckNpcISBeatByWeapon:
				flag = CheckNpcISBeatByWeapon(answerCondition);
				break;
			case ExtraConditonType.ECT_CheckNpcBeatCountByWeapon:
				flag = CheckNpcBeatCountByWeapon(answerCondition);
				break;
			case ExtraConditonType.ECT_CheckMenPaiAttri:
				flag = CheckMenPaiAttri(answerCondition);
				break;
			case ExtraConditonType.ECT_CheckMenPaiSoldierLock:
				flag = CheckMenPaiSoldierLock(answerCondition);
				break;
			case ExtraConditonType.ECT_CheckMenPaiBuildLevel:
				flag = CheckMenPaiBuildLevel(answerCondition);
				break;
			case ExtraConditonType.ECT_CheckPlayerHaveMenPaiById:
				flag = CheckPlayerHaveMenPaiById(answerCondition);
				break;
			case ExtraConditonType.ECT_CheckChild:
				flag = CheckChild(answerCondition);
				break;
			case ExtraConditonType.ECT_ShenBingCount:
				flag = CheckShenBingCount(answerCondition);
				break;
			case ExtraConditonType.ECT_MIJICount:
				flag = CheckMijiCount(answerCondition);
				break;
			case ExtraConditonType.ECT_CoinCount:
				flag = CheckCoinCount(answerCondition);
				break;
			case ExtraConditonType.ECT_MenPaiShenfenLevel:
				flag = CheckMenpaiShenfenLevel(answerCondition);
				break;
			case ExtraConditonType.ECT_IsMainMenPai:
				flag = CheckIsMainMenPai(answerCondition);
				break;
			case ExtraConditonType.ECT_CheckGlobalChuanWen:
				flag = CheckGlobalChuanWen(answerCondition);
				break;
			case ExtraConditonType.ECT_HasZhanShenTaRecord:
				flag = WorldManager.Instance.m_PlayerEntity.m_ZhanShenTaFinishRound > 0;
				break;
			case ExtraConditonType.ECT_IsMenPaiWorker:
				flag = CheckIsMenPaiWorker(answerCondition);
				break;
			}
			if (nor)
			{
				flag = !flag;
			}
			if (flag)
			{
				num++;
			}
			if (matchResults == null && flag && !isAllCheck)
			{
				return num;
			}
			matchResults?.Add(new MatchResult
			{
				result = flag,
				extraConditonType = conditionType,
				conditionParams = new List<string>()
			});
		}
		return num;
	}

	private static bool CheckIsDiffComplete(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		if (conditionValue == 1 && GameSaving.Instance.m_Diff1Complete)
		{
			return true;
		}
		if (conditionValue == 2 && GameSaving.Instance.m_Diff2Complete)
		{
			return true;
		}
		if (conditionValue == 3 && GameSaving.Instance.m_Diff3Complete)
		{
			return true;
		}
		if (conditionValue == 4 && GameSaving.Instance.m_Diff4Complete)
		{
			return true;
		}
		if (conditionValue == 5 && GameSaving.Instance.m_Diff5Complete)
		{
			return true;
		}
		return false;
	}

	private static bool CheckIsNpcWaitEntrustId(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		if (m_CurrentEntity != null && m_CurrentEntity is NpcEntity { m_EntrustManager: not null } npcEntity)
		{
			return npcEntity.m_EntrustManager.m_WaitingAcceptEntrustEventId == conditionValue;
		}
		return false;
	}

	private static bool CheckCurNpcHaveMenPai(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		MenPaiEntity npcMenPai = Singleton<MenPaiManager>.Instance.GetNpcMenPai(conditionValue);
		if (npcMenPai == null || npcMenPai.m_MenPaiId == 0)
		{
			return false;
		}
		return true;
	}

	private static bool CheckCurTalkNpcISBeat(AnswerCondition conditonDetail)
	{
		long curNpcTalkID = PlayerController.Instance.m_PlayerEntity.m_curNpcTalkID;
		if (curNpcTalkID == 0L)
		{
			return false;
		}
		return WorldManager.Instance.m_PlayerEntity.m_WinedNpc.Contains(curNpcTalkID);
	}

	private static bool CheckNpcISBeatByWeapon(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		int conditionValue2 = conditonDetail.conditionValue2;
		if (conditionValue == 0)
		{
			return false;
		}
		WorldManager.Instance.m_PlayerEntity.m_KilledNpcByWeaponDir.TryGetValue(conditionValue2, out var value);
		if (value == null || value.Count == 0)
		{
			return false;
		}
		if (value.Contains(conditionValue))
		{
			return true;
		}
		return false;
	}

	private static bool CheckMenPaiAttri(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		int conditionValue2 = conditonDetail.conditionValue2;
		if (MenPaiView.Instance.GetCurAttri((MenPaiAttriType)conditionValue) >= conditionValue2)
		{
			return true;
		}
		return false;
	}

	private static bool CheckMenPaiSoldierLock(AnswerCondition conditonDetail)
	{
		return MenPaiSoldier.IsActiveNode(conditonDetail.conditionValue1);
	}

	private static bool CheckMenPaiBuildLevel(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		int conditionValue2 = conditonDetail.conditionValue2;
		if (MenPaiView.MenPaiEntity.GetBuildLevelByType((MenPaiBuildType)conditionValue) >= conditionValue2)
		{
			return true;
		}
		return false;
	}

	private static bool CheckPlayerHaveMenPaiById(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		if (Singleton<MenPaiManager>.Instance.GetMenPaiEntity(conditionValue).MainMenPai == WorldManager.Instance.m_PlayerEntity.GetMenPai().MainMenPai)
		{
			return true;
		}
		return false;
	}

	private static bool CheckChild(AnswerCondition conditonDetail)
	{
		if (m_CurrentEntity != null && m_CurrentEntity is NpcEntity npcEntity && npcEntity.IsChild())
		{
			return true;
		}
		return false;
	}

	private static void CountShenBing(Item item, ref int shengbingCount)
	{
		if (ItemShenBing.equipIdShenBingDir.ContainsKey(item.GetItemPro().itemId))
		{
			shengbingCount++;
		}
	}

	private static bool CheckShenBingCount(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		string str = conditonDetail.str1;
		int shengbingCount = 0;
		WorldManager.Instance.m_PlayerEntity.m_itemStorage.EquipItemIteratorFunc(delegate(Item item)
		{
			CountShenBing(item, ref shengbingCount);
		});
		return str switch
		{
			"==" => shengbingCount == conditionValue, 
			">" => shengbingCount > conditionValue, 
			"<" => shengbingCount < conditionValue, 
			_ => false, 
		};
	}

	private static void CountMiji(Item item, int quality, string opt2, ref int mijiCount)
	{
		if (item != null)
		{
			bool flag = false;
			switch (opt2)
			{
			case "==":
				flag = item.m_Quality == quality;
				break;
			case ">":
				flag = item.m_Quality > quality;
				break;
			case "<":
				flag = item.m_Quality < quality;
				break;
			}
			if (flag)
			{
				mijiCount += item.GetOverlap();
			}
		}
	}

	private static bool CheckMijiCount(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		int quality = conditonDetail.conditionValue2;
		string str = conditonDetail.str1;
		string opt2 = conditonDetail.str2;
		int mijiCount = 0;
		WorldManager.Instance.m_PlayerEntity.m_itemStorage.ItemIteratorFunc(4, 15, getEquiped: false, delegate(Item item)
		{
			CountMiji(item, quality, opt2, ref mijiCount);
		});
		return str switch
		{
			"==" => mijiCount == conditionValue, 
			">" => mijiCount > conditionValue, 
			"<" => mijiCount < conditionValue, 
			_ => false, 
		};
	}

	private static bool CheckCoinCount(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		string str = conditonDetail.str1;
		int attriResult = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Money);
		return str switch
		{
			"==" => attriResult == conditionValue, 
			">" => attriResult > conditionValue, 
			"<" => attriResult < conditionValue, 
			_ => false, 
		};
	}

	private static bool CheckIsMainMenPai(AnswerCondition conditionDetail)
	{
		MenPaiEntity menPaiEntity = Singleton<MenPaiManager>.Instance.GetMenPaiEntity(conditionDetail.conditionValue1);
		if (menPaiEntity != null && menPaiEntity.m_MenPaiId > 0)
		{
			return menPaiEntity.IsMain;
		}
		return false;
	}

	private static bool CheckMenpaiShenfenLevel(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		MenPaiEntity npcMenPai = Singleton<MenPaiManager>.Instance.GetNpcMenPai(PlayerController.Instance.m_Entity);
		if (npcMenPai == null)
		{
			return false;
		}
		return (int)npcMenPai.GetNpcMenPaiMenType(PlayerController.Instance.guid) > conditionValue;
	}

	private static bool CheckNpcBeatCountByWeapon(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		int conditionValue2 = conditonDetail.conditionValue2;
		WorldManager.Instance.m_PlayerEntity.m_KilledNpcByWeaponDir.TryGetValue(conditionValue, out var value);
		if (value == null || value.Count == 0)
		{
			return false;
		}
		if (value.Count >= conditionValue2)
		{
			return true;
		}
		return false;
	}

	private static bool CheckHaveMenPaiQuest(AnswerCondition conditonDetail)
	{
		return PlayerController.Instance.m_PlayerEntity.m_HaveMenPaiQuest;
	}

	private static bool MenPaiWeiTuoShuLiangCheck(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		int value = 0;
		WorldManager.Instance.m_PlayerEntity.m_MenPaiXuanShangFinisheCount.TryGetValue(conditionValue, out value);
		string str = conditonDetail.str1;
		int conditionValue2 = conditonDetail.conditionValue2;
		return str switch
		{
			"==" => value == conditionValue2, 
			">" => value > conditionValue2, 
			"<" => value < conditionValue2, 
			">=" => value >= conditionValue2, 
			"<=" => value <= conditionValue2, 
			_ => false, 
		};
	}

	private static bool CheckGameDiff(AnswerCondition conditonDetail)
	{
		string str = conditonDetail.str1;
		int gAME_DIFF = (int)AppGame.Instance.m_GAME_DIFF;
		int conditionValue = conditonDetail.conditionValue1;
		return str switch
		{
			"==" => gAME_DIFF == conditionValue, 
			">" => gAME_DIFF > conditionValue, 
			"<" => gAME_DIFF < conditionValue, 
			">=" => gAME_DIFF >= conditionValue, 
			"<=" => gAME_DIFF <= conditionValue, 
			_ => false, 
		};
	}

	private static bool MenPaiCanQieCuo(AnswerCondition conditonDetail)
	{
		if (m_CurrentEntity == null)
		{
			return false;
		}
		if (Singleton<MenPaiManager>.Instance.GetNpcMenPai(m_CurrentEntity as NpcEntity).IsCanQieCuo())
		{
			return true;
		}
		return false;
	}

	private static bool ChcekCurDateByMonth(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		int conditionValue2 = conditonDetail.conditionValue2;
		int num = Tools.GetGameTimeMonth(PlayerQuest.mainQuestTimeSecond) + 1;
		if (conditionValue <= num && num <= conditionValue2)
		{
			return true;
		}
		return false;
	}

	private static bool CheckPlayerToCurrentJiaoHuNpcMenPaiHaoGan(AnswerCondition conditonDetail)
	{
		if (m_CurrentEntity == null)
		{
			return false;
		}
		MenPaiEntity npcMenPai = Singleton<MenPaiManager>.Instance.GetNpcMenPai(m_CurrentEntity as NpcEntity);
		if (npcMenPai == null)
		{
			return false;
		}
		int menPaiHaoGan = npcMenPai.GetMenPaiHaoGan(WorldManager.Instance.m_PlayerEntity.guid);
		int conditionValue = conditonDetail.conditionValue1;
		return conditonDetail.str1 switch
		{
			"==" => menPaiHaoGan == conditionValue, 
			">" => menPaiHaoGan > conditionValue, 
			"<" => menPaiHaoGan < conditionValue, 
			">=" => menPaiHaoGan >= conditionValue, 
			"<=" => menPaiHaoGan <= conditionValue, 
			_ => false, 
		};
	}

	private static bool IsPlayerMenPaiMenType(AnswerCondition conditonDetail)
	{
		MenPaiEntity npcMenPai = Singleton<MenPaiManager>.Instance.GetNpcMenPai(WorldManager.Instance.m_PlayerEntity);
		if (npcMenPai == null)
		{
			return false;
		}
		MenPaiMenType npcMenPaiMenType = npcMenPai.GetNpcMenPaiMenType(WorldManager.Instance.m_PlayerEntity.guid);
		int conditionValue = conditonDetail.conditionValue1;
		if (npcMenPaiMenType == (MenPaiMenType)conditionValue)
		{
			return true;
		}
		return false;
	}

	private static bool ChcekCurDateByDay(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		int conditionValue2 = conditonDetail.conditionValue2;
		int gameTimeDay = Tools.GetGameTimeDay(PlayerQuest.mainQuestTimeSecond);
		if (conditionValue <= gameTimeDay && gameTimeDay <= conditionValue2)
		{
			return true;
		}
		return false;
	}

	private static bool CheckPlayerMenPaiHaoGan(AnswerCondition conditonDetail)
	{
		MenPaiEntity npcMenPai = Singleton<MenPaiManager>.Instance.GetNpcMenPai(WorldManager.Instance.m_PlayerEntity);
		if (npcMenPai == null)
		{
			return false;
		}
		int menPaiHaoGan = npcMenPai.GetMenPaiHaoGan(WorldManager.Instance.m_PlayerEntity.guid);
		int conditionValue = conditonDetail.conditionValue1;
		return conditonDetail.str1 switch
		{
			"==" => menPaiHaoGan == conditionValue, 
			">" => menPaiHaoGan > conditionValue, 
			"<" => menPaiHaoGan < conditionValue, 
			">=" => menPaiHaoGan >= conditionValue, 
			"<=" => menPaiHaoGan <= conditionValue, 
			_ => false, 
		};
	}

	public static bool IsNpcJoinedCurrentNpcMenPai(AnswerCondition conditonDetail)
	{
		MenPaiEntity npcMenPai = Singleton<MenPaiManager>.Instance.GetNpcMenPai(WorldManager.Instance.m_PlayerEntity);
		if (npcMenPai == null)
		{
			return false;
		}
		if (m_CurrentEntity != null && m_CurrentEntity is NpcEntity npcEntity)
		{
			int num = -1;
			num = Singleton<MenPaiManager>.Instance.GetNpcMenPai(npcEntity)?.m_MenPaiId ?? npcEntity.sectid;
			MenPai infoById = MenPai.GetInfoById(num);
			if (infoById != null && npcMenPai.m_MenPaiId == infoById.sectid)
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsTimeLineFinished(AnswerCondition conditonDetail)
	{
		string str = conditonDetail.str1;
		bool? flag = WorldManager.Instance?.m_PlayerEntity?.m_FinishedTimeLienPaths?.Contains(str);
		if (flag.HasValue && flag.Value)
		{
			return true;
		}
		return false;
	}

	public static bool PlayerCastSpellPianXiang(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		return WorldManager.Instance.m_PlayerEntity.m_LastSpellPianXiang == conditionValue;
	}

	public static bool CheckYouLi(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		return WorldManager.Instance.m_PlayerEntity.m_AchievementYouli >= conditionValue;
	}

	public static bool CheckShopBuyCount(AnswerCondition conditonDetail)
	{
		bool flag = false;
		int conditionValue = conditonDetail.conditionValue1;
		int conditionValue2 = conditonDetail.conditionValue2;
		if (!WorldManager.Instance.m_PlayerEntity.m_ShopBuyCountDic.ContainsKey(conditionValue))
		{
			return false;
		}
		return WorldManager.Instance.m_PlayerEntity.m_ShopBuyCountDic[conditionValue] >= conditionValue2;
	}

	public static bool CheckLifeUseCount(AnswerCondition conditonDetail)
	{
		bool result = false;
		int conditionValue = conditonDetail.conditionValue1;
		int conditionValue2 = conditonDetail.conditionValue2;
		if (WorldManager.Instance.m_PlayerEntity.livingAddSkillUseTimes.ContainsKey(conditionValue) && WorldManager.Instance.m_PlayerEntity.livingAddSkillUseTimes[conditionValue] >= conditionValue2)
		{
			result = true;
		}
		return result;
	}

	public static bool CheckCreateItemInfo(AnswerCondition conditonDetail)
	{
		bool flag = false;
		int conditionValue = conditonDetail.conditionValue1;
		int conditionValue2 = conditonDetail.conditionValue2;
		if (WorldManager.Instance.m_PlayerEntity.m_CreateItemDic.ContainsKey(conditionValue))
		{
			return WorldManager.Instance.m_PlayerEntity.m_CreateItemDic[conditionValue] >= conditionValue2;
		}
		return WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(conditionValue) >= conditionValue2;
	}

	public static bool CheckHaveMiji(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		return WorldManager.Instance.m_PlayerEntity.m_SpellManager.IsLearntSpell(conditionValue);
	}

	public static bool CheckIsCaijiSpawnpointid(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		int conditionValue2 = conditonDetail.conditionValue2;
		if (WorldManager.Instance.m_PlayerEntity.m_MinedOrCaiJiSpawnPointId.Contains(conditionValue) && 1 == conditionValue2)
		{
			return true;
		}
		if (!WorldManager.Instance.m_PlayerEntity.m_MinedOrCaiJiSpawnPointId.Contains(conditionValue) && 1 != conditionValue2)
		{
			return true;
		}
		return false;
	}

	public static bool CheckIsXunHua(AnswerCondition conditonDetail)
	{
		if (m_CurrentEntity != null && m_CurrentEntity is NpcEntity npcEntity && npcEntity.IsChongWu() && WorldManager.Instance.m_PlayerEntity.m_Team.IsFollowPlayer(npcEntity.guid))
		{
			return true;
		}
		return false;
	}

	public static bool CheckIsHaveCurrentChongWuBuff(AnswerCondition conditonDetail)
	{
		if (m_CurrentEntity != null && m_CurrentEntity is NpcEntity npcEntity && npcEntity.IsChongWu())
		{
			HashSet<int> canJiaoHuChongWuGuid = WorldManager.Instance.m_PlayerEntity.GetCanJiaoHuChongWuGuid();
			if (canJiaoHuChongWuGuid == null)
			{
				return false;
			}
			if (canJiaoHuChongWuGuid.Contains(npcEntity.m_NpcChongWuPrototype.chongWuSubType))
			{
				return true;
			}
		}
		return false;
	}

	public static bool CheckISCHONGWU(AnswerCondition conditonDetail)
	{
		if (m_CurrentEntity != null && m_CurrentEntity is NpcEntity npcEntity && npcEntity.IsChongWu())
		{
			return true;
		}
		return false;
	}

	public static bool CheckUnitAddBuff(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		int conditionValue2 = conditonDetail.conditionValue2;
		UnitEntity entity = WorldManager.Instance.GetEntity(conditionValue);
		if (entity == null)
		{
			return false;
		}
		if (entity.m_Controller != null && entity.m_Controller as UnitController != null && (entity.m_Controller as UnitController).HasSpellAuraById(conditionValue2))
		{
			return true;
		}
		return false;
	}

	public static bool CheckKillNpcCount(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		if (WorldManager.Instance.m_PlayerEntity.m_KilledNpcCount >= conditionValue)
		{
			return true;
		}
		return false;
	}

	public static bool CheckSpawnPointCount(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		int conditionValue2 = conditonDetail.conditionValue2;
		if (WorldManager.Instance.m_PlayerEntity.m_KilledSpwanNpcCount.TryGetValue(conditionValue, out var value) && value >= conditionValue2)
		{
			return true;
		}
		return false;
	}

	public static bool ChekECT_IsCurNpcTalkID(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		if (conditionValue == 0)
		{
			return false;
		}
		return WorldManager.Instance.m_PlayerEntity.m_curNpcTalkID == conditionValue;
	}

	private static bool CheckECT_IsHaveStunt(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		return WorldManager.Instance.m_PlayerEntity.m_StuntManager.HaveStunt(conditionValue);
	}

	private static bool CheckECT_IsAcceptOrFinishEntrustXuanShang(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		int conditionValue2 = conditonDetail.conditionValue2;
		int conditionValue3 = conditonDetail.conditionValue3;
		bool flag = conditonDetail.conditionValue4 == 1;
		switch (conditionValue)
		{
		case 0:
			switch (conditionValue3)
			{
			case 0:
				if (Singleton<EntrustGlobalManager>.Instance.IsEntrustIdAccepted(conditionValue2) == flag)
				{
					return true;
				}
				return false;
			case 1:
				if ((Singleton<EntrustGlobalManager>.Instance.IsEntrustIdFinished(conditionValue2) || Singleton<EntrustGlobalManager>.Instance.IsEntrustIdClosed(conditionValue2)) == flag)
				{
					return true;
				}
				return false;
			}
			break;
		case 1:
			switch (conditionValue3)
			{
			case 0:
				if (Singleton<XuanShangManager>.Instance.IsAccepted(conditionValue2) == flag)
				{
					return true;
				}
				return false;
			case 1:
				if (Singleton<XuanShangManager>.Instance.IsFinished(conditionValue2) == flag)
				{
					return true;
				}
				return false;
			}
			break;
		}
		return false;
	}

	private static bool CheckECT_IsHour(AnswerCondition conditonDetail)
	{
		return conditonDetail.conditionValue1 == WorldManager.Instance.m_PlayerEntity.m_GameTimeHour;
	}

	private static bool CheckLootItemNpcType(AnswerCondition conditonDetail)
	{
		if (m_CurrentEntity != null && m_CurrentEntity is NpcEntity { m_NpcPrototype: not null } npcEntity)
		{
			int conditionValue = conditonDetail.conditionValue1;
			if ((npcEntity.m_NpcPrototype.npcAttribute & conditionValue) != 0)
			{
				return true;
			}
		}
		return false;
	}

	private static bool CheckPlayerAttackCount(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		return WorldManager.Instance.m_PlayerEntity.m_AttackCount >= conditionValue;
	}

	private static bool CheckDemolishObject(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		if (WorldManager.Instance.m_PlayerEntity.m_DesdroyedObject.Contains(conditionValue))
		{
			return true;
		}
		return false;
	}

	private static bool CheckConditionJingMaiNode(AnswerCondition condtionDetail)
	{
		int conditionValue = condtionDetail.conditionValue1;
		if (m_Entity.m_JingMaiGraphMgr.IsNodeActive(conditionValue))
		{
			return true;
		}
		return false;
	}

	private static bool CheckConditionJingJieNode(AnswerCondition condtionDetail)
	{
		int conditionValue = condtionDetail.conditionValue1;
		if (WorldManager.Instance.m_PlayerEntity.m_JingJieGraphMgr.IsNodeActive(conditionValue))
		{
			return true;
		}
		return false;
	}

	private static bool CheckConditionAttri(AnswerCondition condtionDetail)
	{
		AttriType conditionValue = (AttriType)condtionDetail.conditionValue1;
		int conditionValue2 = condtionDetail.conditionValue2;
		switch (condtionDetail.conditionValue3)
		{
		case 0:
			if (WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(conditionValue) < conditionValue2)
			{
				return true;
			}
			break;
		case 1:
			if (WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(conditionValue) >= conditionValue2)
			{
				return true;
			}
			break;
		}
		return false;
	}

	private static bool CheckWordEntryIdCount(AnswerCondition condtionDetail)
	{
		int conditionValue = condtionDetail.conditionValue1;
		int conditionValue2 = condtionDetail.conditionValue2;
		switch (condtionDetail.conditionValue3)
		{
		case 0:
			if (WorldManager.Instance.m_PlayerEntity.m_WordEntryManager.GetWordEntryIdCount(conditionValue) < conditionValue2)
			{
				return true;
			}
			break;
		case 1:
			if (WorldManager.Instance.m_PlayerEntity.m_WordEntryManager.GetWordEntryIdCount(conditionValue) >= conditionValue2)
			{
				return true;
			}
			break;
		}
		return false;
	}

	private static bool IsNpcAutoChatFinished(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		return WorldManager.Instance.m_PlayerEntity.m_NpcAutoChatFinishDialogIds.Contains(conditionValue);
	}

	private static bool CheckConditionMail(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		int conditionValue2 = conditonDetail.conditionValue2;
		if (conditonDetail.conditionValue3 == 1)
		{
			return WorldManager.Instance.m_PlayerEntity.m_MailManager.IsNpcMailfish(conditionValue, conditionValue2);
		}
		return !WorldManager.Instance.m_PlayerEntity.m_MailManager.IsNpcMailfish(conditionValue, conditionValue2);
	}

	private static bool CheckPlayerMakeItem(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		if (WorldManager.Instance.m_PlayerEntity.livingMakedItems.TryGetValue(conditionValue, out var value) && value > 0)
		{
			return true;
		}
		return false;
	}

	public static bool CheckPlayerCreatedShenBinItem(string[] conditonDetail)
	{
		if (conditonDetail.Length < 2)
		{
			return false;
		}
		int num = int.Parse(conditonDetail[1]);
		if (WorldManager.Instance.m_PlayerEntity.livingCreatedShenBinItems.TryGetValue(num, out var value) && value > 0)
		{
			return true;
		}
		return false;
	}

	private static bool CheckUnitJingJie(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		string str = conditonDetail.str1;
		int conditionValue2 = conditonDetail.conditionValue2;
		if (!(WorldManager.Instance.GetEntity(conditionValue) is NpcEntity npcEntity))
		{
			return false;
		}
		int jingjieGangLevel = npcEntity.jingjieGangLevel;
		return str switch
		{
			"==" => jingjieGangLevel == conditionValue2, 
			">" => jingjieGangLevel > conditionValue2, 
			"<" => jingjieGangLevel < conditionValue2, 
			">=" => jingjieGangLevel >= conditionValue2, 
			"<=" => jingjieGangLevel <= conditionValue2, 
			_ => false, 
		};
	}

	private static bool CheckPlayerZhenLiLeft(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		string str = conditonDetail.str1;
		int conditionValue2 = conditonDetail.conditionValue2;
		if (!(WorldManager.Instance.GetEntity(conditionValue) is NpcEntity))
		{
			return false;
		}
		int equipedZhenLiValue = WorldManager.Instance.m_PlayerEntity.m_GuanTongManager.GetEquipedZhenLiValue();
		return str switch
		{
			"==" => equipedZhenLiValue == conditionValue2, 
			">" => equipedZhenLiValue > conditionValue2, 
			"<" => equipedZhenLiValue < conditionValue2, 
			">=" => equipedZhenLiValue >= conditionValue2, 
			"<=" => equipedZhenLiValue <= conditionValue2, 
			_ => false, 
		};
	}

	private static bool CheckPlayerZhenLiTotal(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		string str = conditonDetail.str1;
		int conditionValue2 = conditonDetail.conditionValue2;
		if (!(WorldManager.Instance.GetEntity(conditionValue) is NpcEntity))
		{
			return false;
		}
		int totalZhenLiValue = WorldManager.Instance.m_PlayerEntity.m_GuanTongManager.GetTotalZhenLiValue();
		return str switch
		{
			"==" => totalZhenLiValue == conditionValue2, 
			">" => totalZhenLiValue > conditionValue2, 
			"<" => totalZhenLiValue < conditionValue2, 
			">=" => totalZhenLiValue >= conditionValue2, 
			"<=" => totalZhenLiValue <= conditionValue2, 
			_ => false, 
		};
	}

	private static bool CheckPlayerRank(AnswerCondition conditonDetail)
	{
		string str = conditonDetail.str1;
		int conditionValue = conditonDetail.conditionValue1;
		int forcePlayerRank = Singleton<XiaYunLuManager>.Instance.m_ForcePlayerRank;
		return str switch
		{
			"==" => forcePlayerRank == conditionValue, 
			">" => forcePlayerRank > conditionValue, 
			"<" => forcePlayerRank < conditionValue, 
			">=" => forcePlayerRank >= conditionValue, 
			"<=" => forcePlayerRank <= conditionValue, 
			_ => false, 
		};
	}

	private static bool CheckYouLiLevel(AnswerCondition conditonDetail)
	{
		string str = conditonDetail.str1;
		int conditionValue = conditonDetail.conditionValue1;
		float num = (float)WorldManager.Instance.m_PlayerEntity.m_AchievementYouli / (float)AchievementView.allYouLi;
		return str switch
		{
			"==" => num == (float)conditionValue / 100f, 
			">" => num > (float)conditionValue / 100f, 
			"<" => num < (float)conditionValue / 100f, 
			">=" => num >= (float)conditionValue / 100f, 
			"<=" => num <= (float)conditionValue / 100f, 
			_ => false, 
		};
	}

	private static bool HasUnitInSight(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		int conditionValue2 = conditonDetail.conditionValue2;
		UnitController unit = WorldManager.Instance.GetUnit(conditionValue);
		UnitController unit2 = WorldManager.Instance.GetUnit(conditionValue2);
		if (unit == null || unit2 == null)
		{
			return false;
		}
		if (unit.IsUnitInSight(unit2))
		{
			return true;
		}
		return false;
	}

	private static void CheckPlayerEquipItemFunc(Item item, int itemId, ref int shengbingCount)
	{
		if (item.Proto_NOS().itemId == itemId)
		{
			shengbingCount++;
		}
	}

	private static bool CheckPlayerEquipItem(AnswerCondition conditonDetail)
	{
		int itemId = conditonDetail.conditionValue1;
		int nCount = 0;
		WorldManager.Instance.m_PlayerEntity.m_itemStorage.EquipItemIteratorFunc(delegate(Item item)
		{
			CheckPlayerEquipItemFunc(item, itemId, ref nCount);
		});
		if (nCount > 0)
		{
			return true;
		}
		return false;
	}

	private static bool FirstXianShuoXiaoXiGet(AnswerCondition conditonDetail)
	{
		foreach (UIItemData item in WorldManager.Instance.m_PlayerEntity.m_Quest.GetDoingQuest())
		{
			if (item != null && (item as QuestLog).m_ShowedXuanshangJieMi.Count > 0)
			{
				return true;
			}
		}
		foreach (QuestLog item2 in WorldManager.Instance.m_PlayerEntity.m_Quest.m_QuestFinish)
		{
			if (item2 != null && item2.m_ShowedXuanshangJieMi.Count > 0)
			{
				return true;
			}
		}
		return false;
	}

	private static bool FirstQiYuXiaoXiGet(AnswerCondition conditonDetail)
	{
		return WorldManager.Instance.m_PlayerEntity.m_Quest.m_QiyuConditionNotifyedXiaoxi.Count > 0;
	}

	private static bool NpcJiaoHuGuo(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		bool flag = false;
		if (conditonDetail.conditionValue3 == 3 && conditonDetail.conditionValue2 == 1)
		{
			flag = true;
		}
		if (WorldManager.Instance.m_PlayerEntity.m_JaoHuGuoNpcIds.Contains(conditionValue))
		{
			if (flag)
			{
				WorldManager.Instance.m_PlayerEntity.m_JaoHuGuoNpcIds.Remove(conditionValue);
			}
			return true;
		}
		if (flag)
		{
			WorldManager.Instance.m_PlayerEntity.m_JaoHuGuoNpcIds.Remove(conditionValue);
		}
		return false;
	}

	private static bool CheckSpawnPointNpcAnim(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		int conditionValue2 = conditonDetail.conditionValue2;
		string str = conditonDetail.str1;
		RefreshManager.Instance.m_SpawnPointEntityDir.TryGetValue(conditionValue, out var value);
		if (value == null)
		{
			RandomNpcManager.Instance.m_SpawnPointEntityDir.TryGetValue(conditionValue, out value);
		}
		if (value == null)
		{
			return false;
		}
		if (conditionValue2 > 0)
		{
			if (value.m_SpawnPointChildList.Count > conditionValue2 - 1)
			{
				SpawnPointChild spawnPointChild = value.m_SpawnPointChildList[conditionValue2 - 1];
				if (WorldManager.Instance.GetEntity(spawnPointChild.guid) is NpcEntity npcEntity && npcEntity.m_UnitController != null && npcEntity.m_UnitController.m_AnimationComponent != null)
				{
					return npcEntity.m_UnitController.m_AnimationComponent.m_curAnimString.Contains(str);
				}
			}
			return false;
		}
		bool flag = false;
		foreach (SpawnPointChild spawnPointChild2 in value.m_SpawnPointChildList)
		{
			if (WorldManager.Instance.GetEntity(spawnPointChild2.guid) is NpcEntity npcEntity2)
			{
				if (npcEntity2 != null && npcEntity2.m_UnitController != null && npcEntity2.m_UnitController.m_AnimationComponent != null)
				{
					flag = npcEntity2.m_UnitController.m_AnimationComponent.m_curAnimString.Contains(str);
				}
				if (flag)
				{
					return flag;
				}
			}
		}
		return flag;
	}

	private static bool CheckPlayerToSpawnPointNpcDis(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		int conditionValue2 = conditonDetail.conditionValue2;
		string str = conditonDetail.str1;
		float conditionValuefloat = conditonDetail.conditionValuefloat1;
		RefreshManager.Instance.m_SpawnPointEntityDir.TryGetValue(conditionValue, out var value);
		if (value == null)
		{
			RandomNpcManager.Instance.m_SpawnPointEntityDir.TryGetValue(conditionValue, out value);
		}
		if (value == null)
		{
			return false;
		}
		Vector3 position = WorldManager.Instance.m_PlayerEntity.m_Controller.Position;
		if (conditionValue2 > 0)
		{
			if (value.m_SpawnPointChildList.Count > conditionValue2 - 1)
			{
				SpawnPointChild spawnPointChild = value.m_SpawnPointChildList[conditionValue2 - 1];
				if (WorldManager.Instance.GetEntity(spawnPointChild.guid) is NpcEntity { savePos: var b } npcEntity)
				{
					if (npcEntity.m_UnitController != null)
					{
						b = npcEntity.m_UnitController.Position;
					}
					switch (str)
					{
					case "==":
						return Vector3.Distance(position, b) == conditionValuefloat;
					case ">":
						return Vector3.Distance(position, b) == conditionValuefloat;
					case "<":
						return Vector3.Distance(position, b) == conditionValuefloat;
					case ">=":
						return Vector3.Distance(position, b) == conditionValuefloat;
					case "<=":
						return Vector3.Distance(position, b) == conditionValuefloat;
					}
				}
			}
			return false;
		}
		bool flag = false;
		foreach (SpawnPointChild spawnPointChild2 in value.m_SpawnPointChildList)
		{
			if (WorldManager.Instance.GetEntity(spawnPointChild2.guid) is NpcEntity { savePos: var b2 } npcEntity2)
			{
				if (npcEntity2.m_UnitController != null)
				{
					b2 = npcEntity2.m_UnitController.Position;
				}
				switch (str)
				{
				case "==":
					flag = Vector3.Distance(position, b2) == conditionValuefloat;
					break;
				case ">":
					flag = Vector3.Distance(position, b2) == conditionValuefloat;
					break;
				case "<":
					flag = Vector3.Distance(position, b2) == conditionValuefloat;
					break;
				case ">=":
					flag = Vector3.Distance(position, b2) == conditionValuefloat;
					break;
				case "<=":
					flag = Vector3.Distance(position, b2) == conditionValuefloat;
					break;
				}
				if (flag)
				{
					return flag;
				}
			}
		}
		return flag;
	}

	private static bool HasXianLiaoGuoStringLangId(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		if (WorldManager.Instance.m_PlayerEntity.m_XianLiaoGuoStringLangIds.Contains(conditionValue))
		{
			return true;
		}
		return false;
	}

	private static bool EntrustCheckKillDiDuiNpcCountEnouph(AnswerCondition conditonDetail)
	{
		if (m_CurrentEntity == null || !(m_CurrentEntity is NpcEntity))
		{
			return false;
		}
		if ((m_CurrentEntity as NpcEntity).m_EntrustManager.CheckKillDiDuiNpcCountEnouph())
		{
			return true;
		}
		return false;
	}

	private static bool JingYuZhuEventCanRefresh(AnswerCondition conditonDetail)
	{
		if (!Singleton<BuYeJingManager>.Instance.m_IsJingYuZhuEventRuning && (Singleton<BuYeJingManager>.Instance.m_JingYuZhuRefreshTime == 0.0 || (Singleton<BuYeJingManager>.Instance.m_JingYuZhuRefreshTime > 0.0 && PlayerQuest.mainQuestTimeSecond - Singleton<BuYeJingManager>.Instance.m_JingYuZhuRefreshTime > (double)Singleton<BuYeJingManager>.Instance.m_JingYuZhuRefreshInterval)))
		{
			return true;
		}
		return false;
	}

	private static bool JingYuZhuEventIsRuning(AnswerCondition conditonDetail)
	{
		if (Singleton<BuYeJingManager>.Instance.m_IsJingYuZhuEventRuning)
		{
			return true;
		}
		return false;
	}

	private static bool NpcIsAnim(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		string str = conditonDetail.str1;
		NpcController npcController = WorldManager.Instance.GetUnit(conditionValue) as NpcController;
		if (npcController != null)
		{
			return npcController.m_AnimationComponent.m_curAnimString.Contains(str);
		}
		return false;
	}

	private static bool PlayerToTargetHorizontalDistance(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		float conditionValuefloat = conditonDetail.conditionValuefloat1;
		Vector3 unitPosition = WorldManager.Instance.GetUnitPosition(conditionValue);
		unitPosition.y = 0f;
		Vector3 position = PlayerController.Instance.Position;
		position.y = 0f;
		return Vector3.Distance(unitPosition, position) < conditionValuefloat;
	}

	private static bool PlayerZaiShuShang(AnswerCondition conditonDetail)
	{
		float conditionValuefloat = conditonDetail.conditionValuefloat1;
		if (PlayerController.Instance == null || PlayerController.Instance.m_PlayerStateComponent == null)
		{
			return false;
		}
		if (PlayerController.Instance.m_PlayerStateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_AIR_TREE_IDLE)
		{
			return Time.time - PlayerController.Instance.m_PlayerStateComponent.m_LastMoveStateEnterTime >= conditionValuefloat;
		}
		return false;
	}

	private static bool FieldEvent_NpcWeiTuoFinished(AnswerCondition conditonDetail)
	{
		if (m_CurrentEntity == null)
		{
			return false;
		}
		int conditionValue = conditonDetail.conditionValue1;
		long key = 0L;
		foreach (KeyValuePair<long, MapAreaEvent> mapAreaEvent in Singleton<MapAreaEventManager>.Instance.m_MapAreaEvents)
		{
			if (mapAreaEvent.Value.m_ScriptEntity == m_CurrentEntity)
			{
				key = mapAreaEvent.Key;
				break;
			}
		}
		if (Singleton<MapAreaEventManager>.Instance.m_MapAreaEvents.ContainsKey(key) && Singleton<MapAreaEventManager>.Instance.m_MapAreaEvents[key].m_RandomSwapPointNpcGuids.Count > 0)
		{
			int num = Singleton<MapAreaEventManager>.Instance.m_MapAreaEvents[key].m_RandomSwapPointNpcGuids.First();
			if (WorldManager.Instance.GetEntity(num) is NpcEntity { m_EntrustManager: not null } npcEntity && npcEntity.m_EntrustManager.m_EventFinishedTimeByAreaEvent.ContainsKey(conditionValue))
			{
				return true;
			}
		}
		return false;
	}

	private static bool FieldEvent_WinNpc(AnswerCondition conditonDetail)
	{
		if (m_CurrentEntity == null)
		{
			return false;
		}
		long key = 0L;
		foreach (KeyValuePair<long, MapAreaEvent> mapAreaEvent in Singleton<MapAreaEventManager>.Instance.m_MapAreaEvents)
		{
			if (mapAreaEvent.Value.m_ScriptEntity == m_CurrentEntity)
			{
				key = mapAreaEvent.Key;
				break;
			}
		}
		if (Singleton<MapAreaEventManager>.Instance.m_MapAreaEvents.ContainsKey(key))
		{
			bool result = true;
			foreach (int randomSwapPointNpcGuid in Singleton<MapAreaEventManager>.Instance.m_MapAreaEvents[key].m_RandomSwapPointNpcGuids)
			{
				if (!WorldManager.Instance.m_PlayerEntity.m_WinedNpc.Contains(randomSwapPointNpcGuid))
				{
					result = false;
					break;
				}
			}
			return result;
		}
		return false;
	}

	private static bool FieldEvent_KillNpc(AnswerCondition conditonDetail)
	{
		if (m_CurrentEntity == null)
		{
			return false;
		}
		long key = 0L;
		foreach (KeyValuePair<long, MapAreaEvent> mapAreaEvent in Singleton<MapAreaEventManager>.Instance.m_MapAreaEvents)
		{
			if (mapAreaEvent.Value.m_ScriptEntity == m_CurrentEntity)
			{
				key = mapAreaEvent.Key;
				break;
			}
		}
		if (Singleton<MapAreaEventManager>.Instance.m_MapAreaEvents.ContainsKey(key))
		{
			bool result = true;
			foreach (int randomSwapPointNpcGuid in Singleton<MapAreaEventManager>.Instance.m_MapAreaEvents[key].m_RandomSwapPointNpcGuids)
			{
				if (!WorldManager.Instance.m_PlayerEntity.m_KilledNpc.Contains(randomSwapPointNpcGuid))
				{
					result = false;
					break;
				}
			}
			return result;
		}
		return false;
	}

	private static bool ScriptFinised(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		if (!AutomatScriptManager.Instance.IsExeScript(conditionValue, AutomatScriptManager.Instance.SceneEntity))
		{
			return true;
		}
		return false;
	}

	private static bool EntrastPlayerHasEntrstItem(AnswerCondition conditonDetail)
	{
		if (m_CurrentEntity == null || !(m_CurrentEntity is NpcEntity))
		{
			return false;
		}
		int conditionValue = conditonDetail.conditionValue1;
		long waitEntrustRandomItemId = (m_CurrentEntity as NpcEntity).m_EntrustManager.m_WaitEntrustRandomItemId;
		if (WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(waitEntrustRandomItemId) >= conditionValue)
		{
			return true;
		}
		return false;
	}

	private static bool CheckPlayerJingxi(AnswerCondition conditonDetail)
	{
		return PlayerController.Instance.m_PlayerStateComponent.IsMoving;
	}

	private static bool CheckPlayerWeaponType(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		Item item = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItem(0);
		if (LearnViewNew.Instance.isShowNpc)
		{
			item = LearnViewNew.Instance.npcEntity.m_itemStorage.GetItem(0);
		}
		if (item == null)
		{
			if (conditionValue == 3)
			{
				return true;
			}
		}
		else if (item.GetEquip() != null && item.GetEquip().subTypeId == conditionValue)
		{
			return true;
		}
		return false;
	}

	private static bool CheckEntrustKillNpc(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		if (EntrustManager.m_EntrustKilledNpc.Contains(conditionValue))
		{
			return true;
		}
		return false;
	}

	private static bool CheckEntrustKillAllSwapPointNpc(AnswerCondition conditonDetail)
	{
		if (m_CurrentEntity == null || !(m_CurrentEntity is NpcEntity))
		{
			return false;
		}
		NpcEntity npcEntity = m_CurrentEntity as NpcEntity;
		if (npcEntity.m_EntrustManager.m_WaitEntrustKillNpcSwapointId <= 0)
		{
			return false;
		}
		List<SpawnPointChild> npcGuidListRef = RandomNpcManager.Instance.GetNpcGuidListRef(npcEntity.m_EntrustManager.m_WaitEntrustKillNpcSwapointId);
		if (npcGuidListRef == null)
		{
			return false;
		}
		bool result = true;
		foreach (SpawnPointChild item in npcGuidListRef)
		{
			UnitEntity entity = WorldManager.Instance.GetEntity(item.guid);
			if (entity != null && entity is NpcEntity && !(entity as NpcEntity).IsDead())
			{
				result = false;
				break;
			}
		}
		return result;
	}

	private static bool CheckEntrustNpcHaveItemOrLootGroup(AnswerCondition conditonDetail)
	{
		if (m_CurrentEntity == null || !(m_CurrentEntity is NpcEntity))
		{
			return false;
		}
		NpcEntity npcEntity = m_CurrentEntity as NpcEntity;
		int conditionValue = conditonDetail.conditionValue1;
		ushort num = (ushort)conditonDetail.conditionValue2;
		switch (conditionValue)
		{
		case 0:
			return npcEntity.m_itemStorage.GetItemCount(num) > 0;
		case 1:
		{
			List<Loot_items> value = null;
			if (!Loot_items.mTemplateGroupList.TryGetValue(num, out value))
			{
				return false;
			}
			foreach (Loot_items item in value)
			{
				if (npcEntity.m_itemStorage.GetItemCount(item.lootItemid) > 0)
				{
					return true;
				}
			}
			break;
		}
		}
		return false;
	}

	private static bool CheckEntrustUseLiveSkillTime(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		int conditionValue2 = conditonDetail.conditionValue2;
		if (EntrustManager.m_LifeSkillUseCount.ContainsKey(conditionValue) && EntrustManager.m_LifeSkillUseCount[conditionValue] >= conditionValue2)
		{
			return true;
		}
		return false;
	}

	private static bool CheckEntrustFinishRandomQuestion(AnswerCondition conditonDetail)
	{
		_ = conditonDetail.conditionValue1;
		_ = conditonDetail.conditionValue2;
		string str = conditonDetail.str1;
		if (EntrustManager.m_CanFiniseEntrustKeys.Contains(str))
		{
			return true;
		}
		return false;
	}

	private static bool CheckEntrustPlayerHasItem(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		int conditionValue2 = conditonDetail.conditionValue2;
		if (WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(conditionValue) >= conditionValue2)
		{
			return true;
		}
		return false;
	}

	private static bool CheckEntrustChuandiWupingRandom(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		int conditionValue2 = conditonDetail.conditionValue2;
		if (!(WorldManager.Instance.GetEntity(conditionValue) is NpcEntity npcEntity))
		{
			return false;
		}
		foreach (KeyValuePair<long, Loot_items> mTemplate in Loot_items.mTemplateList)
		{
			Loot_items value = mTemplate.Value;
			if (value.groupId == conditionValue2 && npcEntity.m_EntrustManager.m_GetItemIds.Contains(value.lootItemid))
			{
				return true;
			}
		}
		return false;
	}

	private static bool CheckEntrustChuandiWuping(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		int conditionValue2 = conditonDetail.conditionValue2;
		if (!(WorldManager.Instance.GetEntity(conditionValue) is NpcEntity npcEntity))
		{
			return false;
		}
		if (npcEntity.m_EntrustManager.m_GetItemIds.Contains(conditionValue2))
		{
			return true;
		}
		return false;
	}

	private static bool EntrustCanFiniseEntrustKeys(AnswerCondition conditonDetail)
	{
		string str = conditonDetail.str1;
		if (EntrustManager.m_CanFiniseEntrustKeys.Contains(str))
		{
			return true;
		}
		return false;
	}

	private static bool CheckFinisedQuestJiemi(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		_ = WorldManager.Instance.m_PlayerEntity;
		QuestJieMi infoById = QuestJieMi.GetInfoById(conditionValue);
		if (infoById == null)
		{
			return true;
		}
		if (QuestJieMi.CheckStrShowCondition(infoById.Id))
		{
			return true;
		}
		return false;
	}

	private static bool CheckEntrustChuanhua(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		int conditionValue2 = conditonDetail.conditionValue2;
		switch (conditionValue)
		{
		case 0:
		{
			int conditionValue3 = conditonDetail.conditionValue3;
			if (!(WorldManager.Instance.GetEntity(conditionValue3) is NpcEntity npcEntity2))
			{
				return false;
			}
			if (npcEntity2.m_EntrustManager.m_ChatDialogIds.Contains(conditionValue2))
			{
				return true;
			}
			break;
		}
		case 1:
		case 2:
		{
			if (m_CurrentEntity == null || !(m_CurrentEntity is NpcEntity))
			{
				return false;
			}
			long waitEntrustTargetNpcId = (m_CurrentEntity as NpcEntity).m_EntrustManager.m_WaitEntrustTargetNpcId;
			if (WorldManager.Instance.GetEntity(waitEntrustTargetNpcId) is NpcEntity npcEntity && npcEntity.m_EntrustManager.m_ChatDialogIds.Contains(conditionValue2))
			{
				return true;
			}
			break;
		}
		}
		return false;
	}

	private static bool CheckIsBubbleChatHappened(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		bool flag = conditonDetail.conditionValue2 == 1;
		if (!Dialoguelist.mTemplateList.ContainsKey(conditionValue))
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("id " + conditionValue + " Dialoguelist 不存在");
			}
			return false;
		}
		long groupId = Dialoguelist.mTemplateList[conditionValue].groupId;
		if (flag == Singleton<NpcBubbleChatRegulator>.Instance.ChatHasHappened(groupId))
		{
			return true;
		}
		return false;
	}

	private static bool CheckIsBubbleChatComplete(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		bool flag = conditonDetail.conditionValue2 == 1;
		if (!Dialoguelist.mTemplateList.ContainsKey(conditionValue))
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("id " + conditionValue + " Dialoguelist 不存在");
			}
			return false;
		}
		long groupId = Dialoguelist.mTemplateList[conditionValue].groupId;
		if (flag == Singleton<NpcBubbleChatRegulator>.Instance.ChatHasHappened(groupId))
		{
			return true;
		}
		return false;
	}

	private static bool CheckIsInBottleneck(AnswerCondition condtionDetail)
	{
		int conditionValue = condtionDetail.conditionValue1;
		int attriResult = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult((AttriType)conditionValue);
		int[] lVL_GRADE = Tools.LVL_GRADE;
		for (int i = 0; i < lVL_GRADE.Length; i++)
		{
			if (lVL_GRADE[i] == attriResult)
			{
				return true;
			}
		}
		return false;
	}

	private static bool CheckUsedItemCount(AnswerCondition condtionDetail)
	{
		int conditionValue = condtionDetail.conditionValue1;
		string str = condtionDetail.str1;
		int conditionValue2 = condtionDetail.conditionValue2;
		int value = 0;
		if (LearnViewNew.Instance != null && LearnViewNew.Instance.isShowNpc && LearnViewNew.Instance.npcEntity != null)
		{
			LearnViewNew.Instance.npcEntity.GetNpcUsedItemCount()?.TryGetValue(conditionValue, out value);
		}
		else
		{
			WorldManager.Instance.m_PlayerEntity.m_PlayerUsedItemCount.TryGetValue(conditionValue, out value);
		}
		return str switch
		{
			"==" => value == conditionValue2, 
			">" => value > conditionValue2, 
			"<" => value < conditionValue2, 
			">=" => value >= conditionValue2, 
			"<=" => value <= conditionValue2, 
			_ => false, 
		};
	}

	private static bool CheckMassage(AnswerCondition condtionDetail)
	{
		return false;
	}

	private static bool CheckConditionNpcAttri(AnswerCondition condtionDetail)
	{
		long guid = condtionDetail.conditionValue1;
		int conditionValue = condtionDetail.conditionValue2;
		int conditionValue2 = condtionDetail.conditionValue3;
		conditionValue2 += Mathf.RoundToInt(1f * (float)conditionValue2 * (float)checkNPCATTRIAddValue / 100f);
		conditionValue2 -= Mathf.RoundToInt(checkNPCATTRIReduceRate * (float)conditionValue2);
		string str = condtionDetail.str1;
		if (LearnViewNew.Instance != null && LearnViewNew.Instance.isShowNpc)
		{
			guid = LearnViewNew.Instance.npcEntity.guid;
		}
		if (!(WorldManager.Instance.GetEntity(guid) is NpcEntity npcEntity))
		{
			return false;
		}
		int attriResult = npcEntity.m_AttriManager.GetAttriResult((AttriType)conditionValue);
		return str switch
		{
			"==" => attriResult == conditionValue2, 
			">" => attriResult > conditionValue2, 
			"<" => attriResult < conditionValue2, 
			">=" => attriResult >= conditionValue2, 
			"<=" => attriResult <= conditionValue2, 
			_ => false, 
		};
	}

	private static bool CheckConditionNpcLevel(AnswerCondition condtionDetail)
	{
		int conditionValue = condtionDetail.conditionValue1;
		int conditionValue2 = condtionDetail.conditionValue2;
		if (!WorldManager.Instance.m_PlayerEntity.m_Team.GetPlayers().Contains(conditionValue))
		{
			return false;
		}
		if (!(WorldManager.Instance.GetEntity(conditionValue) is NpcEntity npcEntity))
		{
			return false;
		}
		if (npcEntity.m_AttriManager.GetAttriResult(AttriType.Level) > conditionValue2)
		{
			return true;
		}
		return false;
	}

	private static bool CheckConditionNpcFunctionComplete(AnswerCondition condtionDetail)
	{
		int conditionValue = condtionDetail.conditionValue1;
		switch (condtionDetail.conditionValue2)
		{
		case 0:
			if (!WorldManager.Instance.m_PlayerEntity.m_completeCityFunctionIdList.Contains(conditionValue))
			{
				return true;
			}
			break;
		case 1:
			if (WorldManager.Instance.m_PlayerEntity.m_completeCityFunctionIdList.Contains(conditionValue))
			{
				return true;
			}
			break;
		}
		return false;
	}

	private static bool CheckConditionGangMember(AnswerCondition condtionDetail)
	{
		int conditionValue = condtionDetail.conditionValue1;
		int conditionValue2 = condtionDetail.conditionValue2;
		int conditionValue3 = condtionDetail.conditionValue3;
		if (conditionValue2 < 0 || conditionValue2 >= 75)
		{
			return false;
		}
		switch (conditionValue3)
		{
		case 0:
			if (!GangMgr.Instance.IsGangMember(conditionValue, (GangType)conditionValue2))
			{
				return true;
			}
			break;
		case 1:
			if (GangMgr.Instance.IsGangMember(conditionValue, (GangType)conditionValue2))
			{
				return true;
			}
			break;
		}
		return false;
	}

	private static bool CheckConditionBattleWinorNot(AnswerCondition condtionDetail)
	{
		int conditionValue = condtionDetail.conditionValue1;
		int conditionValue2 = condtionDetail.conditionValue2;
		if (WorldManager.Instance.m_PlayerEntity.m_battleResult.ContainsKey(conditionValue))
		{
			switch (conditionValue2)
			{
			case 0:
				if (!WorldManager.Instance.m_PlayerEntity.m_battleResult[conditionValue])
				{
					return true;
				}
				break;
			case 1:
				if (WorldManager.Instance.m_PlayerEntity.m_battleResult[conditionValue])
				{
					return true;
				}
				break;
			}
		}
		else
		{
			switch (conditionValue2)
			{
			case 0:
				return true;
			case 1:
				return false;
			}
		}
		return false;
	}

	private static bool IsMatchAnswerExtraConditionsAll(AnswerCondition[] conditions, List<MatchResult> matchResults)
	{
		if (conditions.Length == MatchCount(conditions, matchResults))
		{
			return true;
		}
		return false;
	}

	private static bool IsMatchAnswerExtraConditionsOne(AnswerCondition[] conditions, List<MatchResult> matchResults, int matchCount = 1)
	{
		if (MatchCount(conditions, matchResults) >= matchCount)
		{
			return true;
		}
		return false;
	}

	public static bool IsMatchAnswerExtraConditions(string strConditions, int modId, List<MatchResult> matchResults = null)
	{
		AnswerConditions answerConditions = AnswerManager.ParseAnswers(strConditions, modId);
		if (answerConditions == null)
		{
			return false;
		}
		if (answerConditions.answerType == 0)
		{
			return IsMatchAnswerExtraConditionsAll(answerConditions.answerValue, matchResults);
		}
		return IsMatchAnswerExtraConditionsOne(answerConditions.answerValue, matchResults);
	}

	public static bool IsMatchAnswerExtraConditions(AnswerConditions conds, List<MatchResult> matchResults = null)
	{
		if (conds == null)
		{
			return false;
		}
		if (conds.answerType == 0)
		{
			return IsMatchAnswerExtraConditionsAll(conds.answerValue, matchResults);
		}
		return IsMatchAnswerExtraConditionsOne(conds.answerValue, matchResults, conds.answerType);
	}

	private static bool CheckConditionChat(AnswerCondition condtionDetail)
	{
		int conditionValue = condtionDetail.conditionValue1;
		switch ((HappenType)condtionDetail.conditionValue2)
		{
		case HappenType.HT_Pending:
			if (!WorldManager.Instance.m_PlayerEntity.m_SocialManager.m_talkedUnitId.Contains(conditionValue))
			{
				return true;
			}
			break;
		case HappenType.HT_Doing:
			DebugManager.ExDebugLogError("config is wrong");
			break;
		case HappenType.HT_Happened:
			if (WorldManager.Instance.m_PlayerEntity.m_SocialManager.m_talkedUnitId.Contains(conditionValue))
			{
				return true;
			}
			break;
		}
		return false;
	}

	private static bool CheckAutoConditionChat(AnswerCondition condtionDetail)
	{
		int conditionValue = condtionDetail.conditionValue1;
		switch ((HappenType)condtionDetail.conditionValue2)
		{
		case HappenType.HT_Pending:
			if (!WorldManager.Instance.m_PlayerEntity.m_SocialManager.IsPlayerAutoTalked(conditionValue))
			{
				return true;
			}
			break;
		case HappenType.HT_Doing:
			DebugManager.ExDebugLogError("config is wrong");
			break;
		case HappenType.HT_Happened:
			if (WorldManager.Instance.m_PlayerEntity.m_SocialManager.IsPlayerAutoTalked(conditionValue))
			{
				return true;
			}
			break;
		}
		return false;
	}

	private static bool CheckConditionChatSocial(AnswerCondition condtionDetail)
	{
		return false;
	}

	private static bool CheckConditionTeamMemBer(AnswerCondition condtionDetail)
	{
		int conditionValue = condtionDetail.conditionValue1;
		switch (condtionDetail.conditionValue2)
		{
		case 0:
			if (!WorldManager.Instance.m_PlayerEntity.m_Team.GetPlayers().Contains(conditionValue))
			{
				return true;
			}
			break;
		case 1:
			if (WorldManager.Instance.m_PlayerEntity.m_Team.GetPlayers().Contains(conditionValue))
			{
				return true;
			}
			break;
		}
		return false;
	}

	private static bool CheckConditionMenPaiHaogan(AnswerCondition condtionDetail)
	{
		int conditionValue = condtionDetail.conditionValue1;
		int conditionValue2 = condtionDetail.conditionValue2;
		int conditionValue3 = condtionDetail.conditionValue3;
		if (conditionValue < 0 || conditionValue >= 75)
		{
			return false;
		}
		switch (conditionValue3)
		{
		case 1:
			if (Singleton<SectSystem>.Instance.GetSectHaoganToPlayer(conditionValue) >= conditionValue2)
			{
				return true;
			}
			break;
		case 0:
			if (Singleton<SectSystem>.Instance.GetSectHaoganToPlayer(conditionValue) < conditionValue2)
			{
				return true;
			}
			break;
		}
		return false;
	}

	private static bool CheckConditionTask(AnswerCondition condtionDetail)
	{
		int conditionValue = condtionDetail.conditionValue1;
		switch ((HappenType)condtionDetail.conditionValue2)
		{
		case HappenType.HT_Pending:
			if (!WorldManager.Instance.m_PlayerEntity.m_Quest.IsQuestDoing(conditionValue) && !WorldManager.Instance.m_PlayerEntity.m_Quest.IsQuestFailed(conditionValue) && !WorldManager.Instance.m_PlayerEntity.m_Quest.IsQuestFinished(conditionValue))
			{
				return true;
			}
			break;
		case HappenType.HT_Doing:
			if (WorldManager.Instance.m_PlayerEntity.m_Quest.IsQuestDoing(conditionValue) || WorldManager.Instance.m_PlayerEntity.m_Quest.IsQuestFailed(conditionValue))
			{
				return true;
			}
			break;
		case HappenType.HT_Happened:
			if (WorldManager.Instance.m_PlayerEntity.m_Quest.IsQuestFinished(conditionValue))
			{
				return true;
			}
			break;
		case HappenType.HT_NotFinish:
			if (!WorldManager.Instance.m_PlayerEntity.m_Quest.IsQuestFinished(conditionValue))
			{
				return true;
			}
			break;
		case HappenType.HT_HasAccepted:
			if (WorldManager.Instance.m_PlayerEntity.m_Quest.IsQuestDoing(conditionValue) || WorldManager.Instance.m_PlayerEntity.m_Quest.IsQuestFailed(conditionValue) || WorldManager.Instance.m_PlayerEntity.m_Quest.IsQuestFinished(conditionValue))
			{
				return true;
			}
			break;
		case HappenType.HT_CanFinish:
			if (WorldManager.Instance.m_PlayerEntity.m_Quest.CanFinishQuest(conditionValue))
			{
				return true;
			}
			break;
		case HappenType.HT_HasNotAcceppt:
			if (!WorldManager.Instance.m_PlayerEntity.m_Quest.IsQuestDoing(conditionValue) & !WorldManager.Instance.m_PlayerEntity.m_Quest.IsQuestFailed(conditionValue) & !WorldManager.Instance.m_PlayerEntity.m_Quest.IsQuestFinished(conditionValue))
			{
				return true;
			}
			break;
		case HappenType.HT_Failed:
			if (WorldManager.Instance.m_PlayerEntity.m_Quest.IsQuestFailed(conditionValue))
			{
				return true;
			}
			break;
		case HappenType.HT_HasAcceptAndDoing:
			if (WorldManager.Instance.m_PlayerEntity.m_Quest.IsQuestDoing(conditionValue))
			{
				return true;
			}
			break;
		}
		return false;
	}

	private static bool CheckConditionChuanWen(AnswerCondition condtionDetail)
	{
		_ = condtionDetail.conditionValue1;
		switch ((HappenType)condtionDetail.conditionValue2)
		{
		case HappenType.HT_Doing:
			DebugManager.ExDebugLogError("config is wrong");
			break;
		}
		return false;
	}

	private static bool CheckConditionItem(AnswerCondition condtionDetail)
	{
		int conditionValue = condtionDetail.conditionValue1;
		int conditionValue2 = condtionDetail.conditionValue2;
		if (WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(conditionValue) >= conditionValue2)
		{
			return true;
		}
		return false;
	}

	private static bool CheckGamePlusTime(AnswerCondition condtionDetail)
	{
		int conditionValue = condtionDetail.conditionValue1;
		if (GameSaving.Instance.GetGamePlusTime() >= conditionValue)
		{
			return true;
		}
		int num = AchieveManager.Instance.achieve_progress.Count;
		if (AchieveManager.Instance.achieve_progress.Contains(1))
		{
			num--;
		}
		if (num >= conditionValue)
		{
			return true;
		}
		return false;
	}

	private static bool CheckNpcHasItem(AnswerCondition condtionDetail)
	{
		_ = condtionDetail.conditionValue1;
		int conditionValue = condtionDetail.conditionValue2;
		foreach (KeyValuePair<long, LocatableController> item in WorldManager.Instance.m_Dir)
		{
			NpcController npcController = item.Value as NpcController;
			if (npcController != null && npcController.m_Entity.m_itemStorage.GetItemCount(conditionValue) > 0)
			{
				return true;
			}
		}
		return false;
	}

	private static bool CheckConditionNoItem(AnswerCondition condtionDetail)
	{
		int conditionValue = condtionDetail.conditionValue1;
		if (WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(conditionValue) == 0)
		{
			return true;
		}
		return false;
	}

	private static bool CheckConditionTaolu(AnswerCondition condtionDetail)
	{
		return false;
	}

	private static bool CheckConditionTalent(AnswerCondition condtionDetail)
	{
		int conditionValue = condtionDetail.conditionValue1;
		int conditionValue2 = condtionDetail.conditionValue2;
		if (WorldManager.Instance.GetEntity(conditionValue) is NpcEntity npcEntity && npcEntity.GetNpcTalents() != null && npcEntity.GetNpcTalents().Contains(conditionValue2))
		{
			return true;
		}
		return false;
	}

	private static bool CheckConditionXinfa(AnswerCondition condtionDetail)
	{
		return false;
	}

	private static bool CheckConditionTalentGraph(AnswerCondition condtionDetail)
	{
		return false;
	}

	private static bool CheckConditionGoodWill(AnswerCondition condtionDetail)
	{
		return false;
	}

	private static bool CheckConditionShengWang(AnswerCondition condtionDetail)
	{
		return false;
	}

	private static bool CheckConditionTeamFightPower(AnswerCondition condtionDetail)
	{
		int conditionValue = condtionDetail.conditionValue1;
		if (WorldManager.Instance.m_PlayerEntity.m_Team == null)
		{
			return false;
		}
		int teamFightPower = WorldManager.Instance.m_PlayerEntity.m_Team.GetTeamFightPower();
		if (condtionDetail.conditionValue3 == 2)
		{
			if (teamFightPower >= conditionValue)
			{
				return true;
			}
		}
		else if (condtionDetail.conditionValue3 == 3)
		{
			switch (condtionDetail.conditionValue2)
			{
			case 0:
				if (teamFightPower < conditionValue)
				{
					return true;
				}
				break;
			case 1:
				if (teamFightPower >= conditionValue)
				{
					return true;
				}
				break;
			}
		}
		return false;
	}

	private static bool CheckConditionMoney(AnswerCondition condtionDetail)
	{
		return false;
	}

	private static bool CheckConditionPkSuccessCount(AnswerCondition condtionDetail)
	{
		return false;
	}

	public static bool CheckSceneInteract(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		string key = string.Empty;
		int conditionValue2 = conditonDetail.conditionValue2;
		int conditionValue3 = conditonDetail.conditionValue3;
		if (conditionValue == 1)
		{
			key = "16_foxiang1";
		}
		if (conditonDetail.str1 != null)
		{
			key = conditonDetail.str1;
		}
		Dictionary<string, int> sceneInteractiveState = WorldManager.Instance.m_PlayerEntity.m_SceneInteractiveState;
		if (!sceneInteractiveState.ContainsKey(key))
		{
			return false;
		}
		int num = sceneInteractiveState[key];
		bool result = false;
		switch (conditionValue3)
		{
		case 0:
			return true;
		case 1:
			result = conditionValue2 < num;
			break;
		case 2:
			result = conditionValue2 == num;
			break;
		case 3:
			result = conditionValue2 > num;
			break;
		}
		return result;
	}

	public static bool CheckFriendshipValue(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		return RelationShipManager.Instance.GetHaoganValue(WorldManager.Instance.m_PlayerEntity.guid, RoleInteract.Instance ? RoleInteract.Instance.guid : 0) >= conditionValue;
	}

	public static bool CheckEmotionValue(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		if (conditonDetail.conditionValue2 == 0)
		{
			return RelationShipManager.Instance.GetQingFenValue(RoleInteract.Instance ? RoleInteract.Instance.guid : 0) >= conditionValue;
		}
		return RelationShipManager.Instance.GetQingFenRecordValue(RoleInteract.Instance ? RoleInteract.Instance.guid : 0) >= conditionValue;
	}

	public static bool CheckBeatNpc(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		return conditonDetail.conditionValue2 switch
		{
			0 => WorldManager.Instance.m_PlayerEntity.m_KilledNpc.Contains(conditionValue), 
			1 => WorldManager.Instance.m_PlayerEntity.m_WinedNpc.Contains(conditionValue), 
			_ => false, 
		};
	}

	private static bool CheckConditionSocial(AnswerCondition condtionDetail)
	{
		int conditionValue = condtionDetail.conditionValue1;
		int conditionValue2 = condtionDetail.conditionValue2;
		int conditionValue3 = condtionDetail.conditionValue3;
		switch ((SocialType)conditionValue)
		{
		case SocialType.ST_TalkDialog:
			if (WorldManager.Instance.m_PlayerEntity.m_SocialManager.m_talkedUnitId.Contains(conditionValue2) || WorldManager.Instance.m_PlayerEntity.m_SocialManager.IsPlayerAutoTalked(conditionValue2))
			{
				return true;
			}
			break;
		case SocialType.ST_HaoGan:
		{
			int num3 = conditionValue2;
			int num4 = conditionValue3;
			if (RelationShipManager.Instance.GetHaoganValue(WorldManager.Instance.m_PlayerEntity.guid, num3) >= num4)
			{
				return true;
			}
			break;
		}
		case SocialType.ST_QingFen:
		{
			int num = conditionValue2;
			int num2 = conditionValue3;
			if (RelationShipManager.Instance.GetQingFenValue(num) >= num2)
			{
				return true;
			}
			break;
		}
		}
		return false;
	}

	public static bool CheckIsMenPaiWorker(AnswerCondition conditonDetail)
	{
		if (m_CurrentEntity != null && m_CurrentEntity is NpcEntity)
		{
			MenPaiEntity npcMenPai = Singleton<MenPaiManager>.Instance.GetNpcMenPai(m_CurrentEntity.guid);
			if (npcMenPai == null || npcMenPai.m_MenPaiId == 0 || npcMenPai.BaseMainMenPaiId == -1)
			{
				return false;
			}
			return npcMenPai.HaveWorker(m_CurrentEntity.guid);
		}
		return false;
	}

	public static bool GameObjectVisibleMatch(AnswerCondition conditonDetail)
	{
		if (conditonDetail.conditionValue1 == 0)
		{
			return false;
		}
		return true;
	}

	public static bool NpcReachTeleport(AnswerCondition conditonDetail)
	{
		int conditionValue = conditonDetail.conditionValue1;
		return WorldManager.Instance.m_PlayerEntity.IsReachedTeleport(conditionValue);
	}

	private static bool CheckGlobalChuanWen(AnswerCondition conditionDetail)
	{
		Tools.GetGameTimeDate(PlayerQuest.mainQuestTimeSecond, out var year, out var month, out var day);
		double mainQuestTimeByDate = Tools.GetMainQuestTimeByDate(year, conditionDetail.conditionValue1, conditionDetail.conditionValue2);
		if (month < conditionDetail.conditionValue1 || (conditionDetail.conditionValue1 == month && day < conditionDetail.conditionValue2))
		{
			mainQuestTimeByDate = Tools.GetMainQuestTimeByDate(year - 1, conditionDetail.conditionValue1, conditionDetail.conditionValue2);
		}
		if (mainQuestTimeByDate == 0.0)
		{
			return false;
		}
		if (PlayerQuest.mainQuestTimeSecond < mainQuestTimeByDate)
		{
			return false;
		}
		if (PlayerQuest.mainQuestTimeSecond > mainQuestTimeByDate + (double)((float)conditionDetail.conditionValue3 * Tools.mDay / 24f))
		{
			return false;
		}
		return true;
	}

	public void PopAnswer()
	{
		WorldManager.Instance.ShowMapAndTouch(mbShow: false);
		ShowObj(_rightPart, isShow: true);
		isDialogueClosed = false;
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_ANSWER_NEW;
	}

	protected override void OnOpen()
	{
		ResetData();
		base.OnOpen();
		WorldManager.Instance.ShowMapAndTouch(mbShow: false);
		base.transform.SetAsLastSibling();
	}

	public void OnClickAnswer(int configIndex)
	{
		AppGame.Instance.DisableEscOnChat = false;
		m_answerSelectId = configIndex;
		MPEventManager.Instance.AddNewEventImmediately(MPETypes.AnswerIndexSelect);
		OnClickClose();
		if (RandomEventsStorage.isTrigger)
		{
			RandomEventsStorage.DispatchOnAcceptRandomEvent(m_answerSelectId == 0);
		}
	}

	public void OnClickAnswerExtra(int configIndex)
	{
		AppGame.Instance.DisableEscOnChat = false;
		m_extraSelectId = configIndex;
		OnClickClose();
	}

	private void OnClickClose()
	{
		WorldManager.Instance.ShowMapAndTouch(mbShow: true);
		Form.SafeClose(FormType.FORM_TYPE_ANSWER_NEW);
		if (Singleton<NpcInteractionSystem>.Instance.InteractNPC != null)
		{
			Singleton<NpcInteractionSystem>.Instance.InteractNPC.LeaveChat();
		}
	}

	private IEnumerator WaitSetDialogueFinishAction()
	{
		for (int i = 0; i < 5; i++)
		{
			yield return null;
		}
		isDialogueClosed = true;
		isDialogueClosed_coroutine = null;
	}

	protected override void OnClose()
	{
		base.OnClose();
		if (isDialogueClosed_coroutine != null)
		{
			AppGame.Instance.StopCoroutine(isDialogueClosed_coroutine);
			isDialogueClosed_coroutine = null;
		}
		isDialogueClosed_coroutine = AppGame.Instance.StartCoroutine(WaitSetDialogueFinishAction());
		if (m_FromScriptNpc != 0L)
		{
			NpcController npc = WorldManager.Instance.GetNpc(m_FromScriptNpc);
			m_FromScriptNpc = 0L;
			if (npc != null)
			{
				npc.LeaveChat();
			}
		}
	}
}
