using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Excalibur;
using LitJson;
using UnityEngine;

namespace SweetPotato;

public class EntrustManager
{
	[MemoryInclude(false)]
	public NpcEntity m_UnitEntity;

	public static List<string> m_CanFiniseEntrustKeys = new List<string>();

	public static Dictionary<int, int> m_LifeSkillUseCount = new Dictionary<int, int>();

	public static List<int> m_EntrustFinishAddHaoGan = new List<int> { 5, 7, 9, 11, 13, 16, 20 };

	public static List<int> m_EntrustFinishAddQingFen = new List<int> { 150, 180, 220, 270, 330, 405, 495 };

	public static List<long> m_EntrustWinedNpc = new List<long>();

	public static List<long> m_EntrustKilledNpc = new List<long>();

	private EntrustStateData m_StateData;

	private EntrustTargetData m_TargetData;

	private EntrustItemData m_ItemData;

	private EntrustCombatData m_CombatData;

	private EntrustSkillTaskData m_SkillTaskData;

	private EntrustRewardData m_RewardData;

	private EntrustHistoryData m_HistoryData;

	private EntrustUIData m_UIData;

	public EntrustEventPrototype m_CurrentEntrustEvent;

	private static readonly HashSet<long> s_ForceRefreshGuDingDedup = new HashSet<long>();

	private static Dictionary<int, List<int>> m_HaoGanLevelsDic = new Dictionary<int, List<int>>
	{
		{
			1,
			new List<int> { 1, 2 }
		},
		{
			2,
			new List<int> { 2, 3 }
		},
		{
			3,
			new List<int> { 3, 4 }
		},
		{
			4,
			new List<int> { 4, 5, 6 }
		},
		{
			5,
			new List<int> { 6, 7 }
		}
	};

	private const string NPCID_PATTERN = "\\{NPCID:(\\d+)\\}";

	private bool IsLoadComplete;

	[GameSaveKey("1")]
	public long m_CurrentEntrustEventId
	{
		get
		{
			return m_StateData?.m_CurrentEntrustEventId ?? 0;
		}
		set
		{
			EnsureStateData();
			m_StateData.m_CurrentEntrustEventId = value;
		}
	}

	[GameSaveKey("2")]
	public int m_CurrentEntrustLevel
	{
		get
		{
			return m_StateData?.m_CurrentEntrustLevel ?? 0;
		}
		set
		{
			EnsureStateData();
			m_StateData.m_CurrentEntrustLevel = value;
		}
	}

	[GameSaveKey("3")]
	private List<long> m_FinisedFixedEntrustIds
	{
		get
		{
			EnsureStateData();
			return m_StateData.m_FinisedFixedEntrustIds;
		}
		set
		{
			EnsureStateData();
			m_StateData.m_FinisedFixedEntrustIds = value;
		}
	}

	[GameSaveKey("4")]
	public long m_WaitingAcceptEntrustEventId
	{
		get
		{
			return m_StateData?.m_WaitingAcceptEntrustEventId ?? 0;
		}
		set
		{
			EnsureStateData();
			m_StateData.m_WaitingAcceptEntrustEventId = value;
		}
	}

	[GameSaveKey("5")]
	public double m_LastEntrustRefreshTime
	{
		get
		{
			return m_StateData?.m_LastEntrustRefreshTime ?? 0.0;
		}
		set
		{
			EnsureStateData();
			m_StateData.m_LastEntrustRefreshTime = value;
		}
	}

	public float m_LastUpdateTime
	{
		get
		{
			return m_StateData?.m_LastUpdateTime ?? 0f;
		}
		set
		{
			EnsureStateData();
			m_StateData.m_LastUpdateTime = value;
		}
	}

	public bool m_HavntNpcInteracts
	{
		get
		{
			return m_StateData?.m_HavntNpcInteracts ?? false;
		}
		set
		{
			EnsureStateData();
			m_StateData.m_HavntNpcInteracts = value;
		}
	}

	public bool m_DotWaitTimeRefresh
	{
		get
		{
			return m_StateData?.m_DotWaitTimeRefresh ?? false;
		}
		set
		{
			EnsureStateData();
			m_StateData.m_DotWaitTimeRefresh = value;
		}
	}

	public bool m_DirectChatWeituo
	{
		get
		{
			return m_StateData?.m_DirectChatWeituo ?? false;
		}
		set
		{
			EnsureStateData();
			m_StateData.m_DirectChatWeituo = value;
		}
	}

	public double m_CurrentEntrustAcceptTime
	{
		get
		{
			return m_StateData?.m_CurrentEntrustAcceptTime ?? 0.0;
		}
		set
		{
			EnsureStateData();
			m_StateData.m_CurrentEntrustAcceptTime = value;
		}
	}

	public double m_LastEntrustFinisedTime
	{
		get
		{
			return m_StateData?.m_LastEntrustFinisedTime ?? 0.0;
		}
		set
		{
			EnsureStateData();
			m_StateData.m_LastEntrustFinisedTime = value;
		}
	}

	public bool m_LastCanFinish
	{
		get
		{
			return m_StateData?.m_LastCanFinish ?? false;
		}
		set
		{
			EnsureStateData();
			m_StateData.m_LastCanFinish = value;
		}
	}

	public bool m_dynamicRefreshNpc
	{
		get
		{
			return m_TargetData?.m_dynamicRefreshNpc ?? false;
		}
		set
		{
			EnsureTargetData();
			m_TargetData.m_dynamicRefreshNpc = value;
		}
	}

	public long m_spawnPointId
	{
		get
		{
			return m_TargetData?.m_spawnPointId ?? 0;
		}
		set
		{
			EnsureTargetData();
			m_TargetData.m_spawnPointId = value;
		}
	}

	public long m_WaitEntrustTargetNpcId
	{
		get
		{
			return m_TargetData?.m_WaitEntrustTargetNpcId ?? 0;
		}
		set
		{
			EnsureTargetData();
			m_TargetData.m_WaitEntrustTargetNpcId = value;
		}
	}

	public long m_WaitEntrustTargetItemId
	{
		get
		{
			return m_TargetData?.m_WaitEntrustTargetItemId ?? 0;
		}
		set
		{
			EnsureTargetData();
			m_TargetData.m_WaitEntrustTargetItemId = value;
		}
	}

	public long m_WaitEntrustFromNpcId
	{
		get
		{
			return m_TargetData?.m_WaitEntrustFromNpcId ?? 0;
		}
		set
		{
			EnsureTargetData();
			m_TargetData.m_WaitEntrustFromNpcId = value;
		}
	}

	public int m_WaitEntrustTargetDialogId
	{
		get
		{
			return m_TargetData?.m_WaitEntrustTargetDialogId ?? 0;
		}
		set
		{
			EnsureTargetData();
			m_TargetData.m_WaitEntrustTargetDialogId = value;
		}
	}

	public int m_WaitEntrustDialogId
	{
		get
		{
			return m_TargetData?.m_WaitEntrustDialogId ?? 0;
		}
		set
		{
			EnsureTargetData();
			m_TargetData.m_WaitEntrustDialogId = value;
		}
	}

	public long m_WaitEntrustRandomItemId
	{
		get
		{
			return m_ItemData?.m_WaitEntrustRandomItemId ?? 0;
		}
		set
		{
			EnsureItemData();
			m_ItemData.m_WaitEntrustRandomItemId = value;
		}
	}

	public int m_WaitEntrustRandomItemIdCount
	{
		get
		{
			return m_ItemData?.m_WaitEntrustRandomItemIdCount ?? 0;
		}
		set
		{
			EnsureItemData();
			m_ItemData.m_WaitEntrustRandomItemIdCount = value;
		}
	}

	public long m_WaitEntrustGiveItemId
	{
		get
		{
			return m_ItemData?.m_WaitEntrustGiveItemId ?? 0;
		}
		set
		{
			EnsureItemData();
			m_ItemData.m_WaitEntrustGiveItemId = value;
		}
	}

	public int m_WaitEntrustGiveItemCount
	{
		get
		{
			return m_ItemData?.m_WaitEntrustGiveItemCount ?? 0;
		}
		set
		{
			EnsureItemData();
			m_ItemData.m_WaitEntrustGiveItemCount = value;
		}
	}

	public int m_WaitEntrustGiveItemDialogId
	{
		get
		{
			return m_ItemData?.m_WaitEntrustGiveItemDialogId ?? 0;
		}
		set
		{
			EnsureItemData();
			m_ItemData.m_WaitEntrustGiveItemDialogId = value;
		}
	}

	public Dictionary<long, int> m_GaveItemIdCount
	{
		get
		{
			EnsureItemData();
			return m_ItemData.m_GaveItemIdCount;
		}
		set
		{
			EnsureItemData();
			m_ItemData.m_GaveItemIdCount = value;
		}
	}

	public long m_WaitEntrustRemoveItemId
	{
		get
		{
			return m_ItemData?.m_WaitEntrustRemoveItemId ?? 0;
		}
		set
		{
			EnsureItemData();
			m_ItemData.m_WaitEntrustRemoveItemId = value;
		}
	}

	public int m_WaitEntrustRemoveItemCount
	{
		get
		{
			return m_ItemData?.m_WaitEntrustRemoveItemCount ?? 0;
		}
		set
		{
			EnsureItemData();
			m_ItemData.m_WaitEntrustRemoveItemCount = value;
		}
	}

	public int m_WaitEntrustRemoveItemId_HaveDialogId
	{
		get
		{
			return m_ItemData?.m_WaitEntrustRemoveItemId_HaveDialogId ?? 0;
		}
		set
		{
			EnsureItemData();
			m_ItemData.m_WaitEntrustRemoveItemId_HaveDialogId = value;
		}
	}

	public int m_WaitEntrustRemoveItemId_HaveNotDialogId
	{
		get
		{
			return m_ItemData?.m_WaitEntrustRemoveItemId_HaveNotDialogId ?? 0;
		}
		set
		{
			EnsureItemData();
			m_ItemData.m_WaitEntrustRemoveItemId_HaveNotDialogId = value;
		}
	}

	public long m_WaitPlayerZhiZuoItemId
	{
		get
		{
			return m_ItemData?.m_WaitPlayerZhiZuoItemId ?? 0;
		}
		set
		{
			EnsureItemData();
			m_ItemData.m_WaitPlayerZhiZuoItemId = value;
		}
	}

	public int m_WaitPlayerZhiZuoItemIdCount
	{
		get
		{
			return m_ItemData?.m_WaitPlayerZhiZuoItemIdCount ?? 0;
		}
		set
		{
			EnsureItemData();
			m_ItemData.m_WaitPlayerZhiZuoItemIdCount = value;
		}
	}

	public List<long> m_PlayerZhiZuoItemIds
	{
		get
		{
			EnsureItemData();
			return m_ItemData.m_PlayerZhiZuoItemIds;
		}
		set
		{
			EnsureItemData();
			m_ItemData.m_PlayerZhiZuoItemIds = value;
		}
	}

	public List<long> m_WaitPlayerUseItemIds
	{
		get
		{
			EnsureItemData();
			return m_ItemData.m_WaitPlayerUseItemIds;
		}
		set
		{
			EnsureItemData();
			m_ItemData.m_WaitPlayerUseItemIds = value;
		}
	}

	public Dictionary<int, int> m_WaitPlayerUseItemsCount
	{
		get
		{
			EnsureItemData();
			return m_ItemData.m_WaitPlayerUseItemsCount;
		}
		set
		{
			EnsureItemData();
			m_ItemData.m_WaitPlayerUseItemsCount = value;
		}
	}

	public Dictionary<long, int> m_WaitPlayerUsedItemsCount
	{
		get
		{
			EnsureItemData();
			return m_ItemData.m_WaitPlayerUsedItemsCount;
		}
		set
		{
			EnsureItemData();
			m_ItemData.m_WaitPlayerUsedItemsCount = value;
		}
	}

	public int m_WaitEntrustKillNpcOriginSwapointId
	{
		get
		{
			return m_CombatData?.m_WaitEntrustKillNpcOriginSwapointId ?? 0;
		}
		set
		{
			EnsureCombatData();
			m_CombatData.m_WaitEntrustKillNpcOriginSwapointId = value;
		}
	}

	public long m_WaitEntrustKillNpcSwapointId
	{
		get
		{
			return m_CombatData?.m_WaitEntrustKillNpcSwapointId ?? 0;
		}
		set
		{
			EnsureCombatData();
			m_CombatData.m_WaitEntrustKillNpcSwapointId = value;
		}
	}

	public int m_WaitEntrustKillNpcSwapointIdCount
	{
		get
		{
			return m_CombatData?.m_WaitEntrustKillNpcSwapointIdCount ?? 0;
		}
		set
		{
			EnsureCombatData();
			m_CombatData.m_WaitEntrustKillNpcSwapointIdCount = value;
		}
	}

	public List<long> m_ChatDialogIds
	{
		get
		{
			EnsureHistoryData();
			return m_HistoryData.m_ChatDialogIds;
		}
		set
		{
			EnsureHistoryData();
			m_HistoryData.m_ChatDialogIds = value;
		}
	}

	public List<long> m_GetItemIds
	{
		get
		{
			EnsureHistoryData();
			return m_HistoryData.m_GetItemIds;
		}
		set
		{
			EnsureHistoryData();
			m_HistoryData.m_GetItemIds = value;
		}
	}

	public bool m_RandomQuestResult
	{
		get
		{
			return m_SkillTaskData?.m_RandomQuestResult ?? false;
		}
		set
		{
			EnsureSkillTaskData();
			m_SkillTaskData.m_RandomQuestResult = value;
		}
	}

	public int m_RandomQuestionFailFinishDialog
	{
		get
		{
			return m_SkillTaskData?.m_RandomQuestionFailFinishDialog ?? 0;
		}
		set
		{
			EnsureSkillTaskData();
			m_SkillTaskData.m_RandomQuestionFailFinishDialog = value;
		}
	}

	public Dictionary<long, int> m_ReadedBookCount
	{
		get
		{
			EnsureItemData();
			return m_ItemData.m_ReadedBookCount;
		}
		set
		{
			EnsureItemData();
			m_ItemData.m_ReadedBookCount = value;
		}
	}

	public bool m_QingJiaoSuccess
	{
		get
		{
			return m_CombatData?.m_QingJiaoSuccess ?? false;
		}
		set
		{
			EnsureCombatData();
			m_CombatData.m_QingJiaoSuccess = value;
		}
	}

	public bool m_BiDouSuccess
	{
		get
		{
			return m_CombatData?.m_BiDouSuccess ?? false;
		}
		set
		{
			EnsureCombatData();
			m_CombatData.m_BiDouSuccess = value;
		}
	}

	public bool m_ZhiDianSuccess
	{
		get
		{
			return m_CombatData?.m_ZhiDianSuccess ?? false;
		}
		set
		{
			EnsureCombatData();
			m_CombatData.m_ZhiDianSuccess = value;
		}
	}

	private Dictionary<long, float> m_LoopEventFinishedTime
	{
		get
		{
			EnsureHistoryData();
			return m_HistoryData.m_LoopEventFinishedTime;
		}
		set
		{
			EnsureHistoryData();
			m_HistoryData.m_LoopEventFinishedTime = value;
		}
	}

	public Dictionary<long, float> m_EventFinishedTimeByAreaEvent
	{
		get
		{
			EnsureHistoryData();
			return m_HistoryData.m_EventFinishedTimeByAreaEvent;
		}
		set
		{
			EnsureHistoryData();
			m_HistoryData.m_EventFinishedTimeByAreaEvent = value;
		}
	}

	private Dictionary<long, float> m_BeStealItemAndTime
	{
		get
		{
			EnsureHistoryData();
			return m_HistoryData.m_BeStealItemAndTime;
		}
		set
		{
			EnsureHistoryData();
			m_HistoryData.m_BeStealItemAndTime = value;
		}
	}

	public List<long> m_EntrustKillDiDuiNpc
	{
		get
		{
			EnsureCombatData();
			return m_CombatData.m_EntrustKillDiDuiNpc;
		}
		set
		{
			EnsureCombatData();
			m_CombatData.m_EntrustKillDiDuiNpc = value;
		}
	}

	public List<long> m_EntrustChangedDiDuiNpc
	{
		get
		{
			EnsureCombatData();
			return m_CombatData.m_EntrustChangedDiDuiNpc;
		}
		set
		{
			EnsureCombatData();
			m_CombatData.m_EntrustChangedDiDuiNpc = value;
		}
	}

	public long m_EntrustBeAttackSectNpcId
	{
		get
		{
			return m_CombatData?.m_EntrustBeAttackSectNpcId ?? 0;
		}
		set
		{
			EnsureCombatData();
			m_CombatData.m_EntrustBeAttackSectNpcId = value;
		}
	}

	public int m_WaitLifeSkillUseAttritype
	{
		get
		{
			return m_SkillTaskData?.m_WaitLifeSkillUseAttritype ?? 0;
		}
		set
		{
			EnsureSkillTaskData();
			m_SkillTaskData.m_WaitLifeSkillUseAttritype = value;
		}
	}

	public int m_WaitLifeSkillUseAttritypeCount
	{
		get
		{
			return m_SkillTaskData?.m_WaitLifeSkillUseAttritypeCount ?? 0;
		}
		set
		{
			EnsureSkillTaskData();
			m_SkillTaskData.m_WaitLifeSkillUseAttritypeCount = value;
		}
	}

	public long m_NeedQieCuoNpcId
	{
		get
		{
			return m_CombatData?.m_NeedQieCuoNpcId ?? 0;
		}
		set
		{
			EnsureCombatData();
			m_CombatData.m_NeedQieCuoNpcId = value;
		}
	}

	public bool m_QieCuoFinished
	{
		get
		{
			return m_CombatData?.m_QieCuoFinished ?? false;
		}
		set
		{
			EnsureCombatData();
			m_CombatData.m_QieCuoFinished = value;
		}
	}

	public bool m_QieCuoSuccess
	{
		get
		{
			return m_CombatData?.m_QieCuoSuccess ?? false;
		}
		set
		{
			EnsureCombatData();
			m_CombatData.m_QieCuoSuccess = value;
		}
	}

	public List<Item> m_RewardItems
	{
		get
		{
			EnsureRewardData();
			return m_RewardData.m_RewardItems;
		}
		set
		{
			EnsureRewardData();
			m_RewardData.m_RewardItems = value;
		}
	}

	public Dictionary<int, int> m_RewardAttris
	{
		get
		{
			EnsureRewardData();
			return m_RewardData.m_RewardAttris;
		}
		set
		{
			EnsureRewardData();
			m_RewardData.m_RewardAttris = value;
		}
	}

	public bool ZhuiZong
	{
		get
		{
			return m_UIData?.m_ZhuiZong ?? false;
		}
		set
		{
			EnsureUIData();
			m_UIData.m_ZhuiZong = value;
			if (!m_UIData.m_ZhuiZong)
			{
				m_UIData.m_IsZhiYing = false;
			}
		}
	}

	public bool m_IsZhiYing
	{
		get
		{
			return m_UIData?.m_IsZhiYing ?? false;
		}
		set
		{
			EnsureUIData();
			m_UIData.m_IsZhiYing = value;
		}
	}

	private int m_TeXiaoId
	{
		get
		{
			return m_UIData?.m_TeXiaoId ?? 0;
		}
		set
		{
			EnsureUIData();
			m_UIData.m_TeXiaoId = value;
		}
	}

	public VirtualEvent m_VirtualEvent
	{
		get
		{
			return m_UIData?.m_VirtualEvent;
		}
		set
		{
			EnsureUIData();
			m_UIData.m_VirtualEvent = value;
		}
	}

	private Vector3 m_CachedTargetPos
	{
		get
		{
			return m_TargetData?.m_CachedTargetPos ?? Vector3.zero;
		}
		set
		{
			EnsureTargetData();
			m_TargetData.m_CachedTargetPos = value;
		}
	}

	private float m_CachedTargetPosTime
	{
		get
		{
			return m_TargetData?.m_CachedTargetPosTime ?? 0f;
		}
		set
		{
			EnsureTargetData();
			m_TargetData.m_CachedTargetPosTime = value;
		}
	}

	public int m_FromMenPaiId
	{
		get
		{
			return m_RewardData?.m_FromMenPaiId ?? 0;
		}
		set
		{
			EnsureRewardData();
			m_RewardData.m_FromMenPaiId = value;
		}
	}

	public long m_FromMenPaiNpcId
	{
		get
		{
			return m_RewardData?.m_FromMenPaiNpcId ?? 0;
		}
		set
		{
			EnsureRewardData();
			m_RewardData.m_FromMenPaiNpcId = value;
		}
	}

	public int m_MenPaiEntrustYear
	{
		get
		{
			return m_RewardData?.m_MenPaiEntrustYear ?? 0;
		}
		set
		{
			EnsureRewardData();
			m_RewardData.m_MenPaiEntrustYear = value;
		}
	}

	public int m_MenPaiEntrustMonth
	{
		get
		{
			return m_RewardData?.m_MenPaiEntrustMonth ?? 0;
		}
		set
		{
			EnsureRewardData();
			m_RewardData.m_MenPaiEntrustMonth = value;
		}
	}

	public int m_MenPaiEntrustDay
	{
		get
		{
			return m_RewardData?.m_MenPaiEntrustDay ?? 0;
		}
		set
		{
			EnsureRewardData();
			m_RewardData.m_MenPaiEntrustDay = value;
		}
	}

	public bool HaveEntrust
	{
		get
		{
			if (m_CurrentEntrustEventId > 0)
			{
				return m_CurrentEntrustEvent != null;
			}
			return false;
		}
	}

	private void EnsureStateData()
	{
		if (m_StateData == null)
		{
			m_StateData = new EntrustStateData();
		}
	}

	private void EnsureTargetData()
	{
		if (m_TargetData == null)
		{
			m_TargetData = new EntrustTargetData();
		}
	}

	private void EnsureItemData()
	{
		if (m_ItemData == null)
		{
			m_ItemData = new EntrustItemData();
		}
	}

	private void EnsureCombatData()
	{
		if (m_CombatData == null)
		{
			m_CombatData = new EntrustCombatData();
		}
	}

	private void EnsureSkillTaskData()
	{
		if (m_SkillTaskData == null)
		{
			m_SkillTaskData = new EntrustSkillTaskData();
		}
	}

	private void EnsureRewardData()
	{
		if (m_RewardData == null)
		{
			m_RewardData = new EntrustRewardData();
		}
	}

	private void EnsureHistoryData()
	{
		if (m_HistoryData == null)
		{
			m_HistoryData = new EntrustHistoryData();
		}
	}

	private void EnsureUIData()
	{
		if (m_UIData == null)
		{
			m_UIData = new EntrustUIData();
		}
	}

	public EntrustManager(NpcEntity npcEntity)
	{
		m_UnitEntity = npcEntity;
	}

	public void Init()
	{
	}

	public void ManagerUpdate()
	{
		if (Time.time - m_LastUpdateTime <= 0.25f)
		{
			return;
		}
		m_LastUpdateTime = Time.time;
		if (m_UnitEntity == null)
		{
			return;
		}
		LoadComplete();
		if (m_CurrentEntrustEventId == 0L || m_CurrentEntrustEvent == null)
		{
			EntrustEventPrototype value;
			if (m_WaitingAcceptEntrustEventId == 0L)
			{
				EntrustEventPrototype oneEntrust = GetOneEntrust();
				if (oneEntrust != null)
				{
					m_WaitingAcceptEntrustEventId = oneEntrust.id;
					if (m_UnitEntity != null && m_UnitEntity.m_UnitController != null && m_UnitEntity.m_UnitController.m_UnitHead != null)
					{
						m_UnitEntity.m_UnitController.m_UnitHead.ForceRefreshQuestIcon();
					}
				}
			}
			else if (m_WaitingAcceptEntrustEventId != 0L && EntrustEventPrototype.mTemplateList.TryGetValue(m_WaitingAcceptEntrustEventId, out value) && value.entrustOvertime > 0 && PlayerQuest.mainQuestTimeSecond - m_LastEntrustRefreshTime >= (double)value.entrustOvertime)
			{
				SetCurrentEntrustEvent(0L);
				m_LastEntrustRefreshTime = PlayerQuest.mainQuestTimeSecond;
			}
			return;
		}
		if (m_CurrentEntrustEvent.timeLimit > 0 && PlayerController.Instance?.m_Entity != null)
		{
			_ = PlayerController.Instance.m_Entity;
			if (PlayerQuest.mainQuestTimeSecond - m_CurrentEntrustAcceptTime >= (double)m_CurrentEntrustEvent.timeLimit)
			{
				FailEntrust();
				return;
			}
		}
		if (m_FromMenPaiId > 0)
		{
			PlayerEntity obj = PlayerController.Instance.m_Entity as PlayerEntity;
			int gameTimeYear = obj.m_GameTimeYear;
			int gameTimeMonth = obj.m_GameTimeMonth;
			int gameTimeDay = obj.m_GameTimeDay;
			int num = m_MenPaiEntrustYear;
			int num2 = m_MenPaiEntrustMonth + 1;
			int menPaiEntrustDay = m_MenPaiEntrustDay;
			if (num2 > 12)
			{
				num2 = 1;
				num++;
			}
			if ((gameTimeYear == num && gameTimeMonth >= num2 && gameTimeDay >= menPaiEntrustDay) || (gameTimeYear > num && gameTimeDay >= menPaiEntrustDay))
			{
				FailEntrust();
				return;
			}
		}
		if (m_CurrentEntrustEvent.eventType != 10 || m_CurrentEntrustEvent.eventAcceptAction.targetPos == null)
		{
			return;
		}
		float x = m_CurrentEntrustEvent.eventAcceptAction.targetPos.x;
		float y = m_CurrentEntrustEvent.eventAcceptAction.targetPos.y;
		float z = m_CurrentEntrustEvent.eventAcceptAction.targetPos.z;
		float w = m_CurrentEntrustEvent.eventAcceptAction.targetPos.w;
		int scriptId = m_CurrentEntrustEvent.eventAcceptAction.targetPos.scriptId;
		int dialogId = m_CurrentEntrustEvent.eventAcceptAction.targetPos.dialogId;
		if (Vector3.Distance(PlayerController.Instance.Position, new Vector3(x, y, z)) <= w && !m_CanFiniseEntrustKeys.Contains(m_CurrentEntrustEvent.eventAcceptAction.targetPos.key))
		{
			m_CanFiniseEntrustKeys.Add(m_CurrentEntrustEvent.eventAcceptAction.targetPos.key);
			if (scriptId > 0)
			{
				AutomatScriptManager.Instance.ExeScript((uint)scriptId, m_UnitEntity, AutomatScript.ScriptType.ST_DIALOG);
			}
			if (dialogId > 0)
			{
				NpcChatView npcChatView = MainUILayer.Instance.FindOrElsePushForm("NpcChatView") as NpcChatView;
				npcChatView.SetReplaceParams(m_WaitEntrustTargetNpcId, GetDialogItemId(), GetDialogItemCount());
				SetEntrustChatViewReplaceParam(npcChatView, m_CurrentEntrustEvent);
				npcChatView.ShowNpcTalk(dialogId, m_UnitEntity.guid, showInteract: false, useNpcName: true);
			}
			EffectManager.Instance.RemoveEffect(m_TeXiaoId);
		}
	}

	public void ForceRefreshWaitEntrust()
	{
		m_WaitingAcceptEntrustEventId = 0L;
		EntrustEventPrototype oneEntrust = GetOneEntrust(force: true);
		if (oneEntrust != null)
		{
			m_WaitingAcceptEntrustEventId = oneEntrust.id;
		}
	}

	public void ForceRefreshWaitEntrust(int entrustGroupId)
	{
		m_WaitingAcceptEntrustEventId = 0L;
		EntrustEventPrototype oneEntrust = GetOneEntrust(force: true, entrustGroupId);
		if (oneEntrust != null)
		{
			m_WaitingAcceptEntrustEventId = oneEntrust.id;
		}
	}

	public void ForceSetWaitEntrust(long entrustGroupId)
	{
		List<EntrustEventPrototype> list = new List<EntrustEventPrototype>();
		EntrustPrototype.mTemplateListByGroupId.TryGetValue(entrustGroupId, out var value);
		Dictionary<long, int> dictionary = new Dictionary<long, int>();
		foreach (EntrustPrototype item in value)
		{
			EntrustEventPrototype value2 = null;
			if (EntrustEventPrototype.mTemplateList.TryGetValue(item.eventId, out value2) && !list.Contains(value2))
			{
				list.Add(value2);
				dictionary[item.eventId] = item.weight;
			}
		}
		long waitingAcceptEntrustEventId = Tools.RandomOne(dictionary);
		m_WaitingAcceptEntrustEventId = waitingAcceptEntrustEventId;
	}

	public EntrustEventPrototype GetOneEntrust(bool force = false, int preEntrustGroupId = 0)
	{
		if (m_UnitEntity == null || m_UnitEntity.m_NpcPrototype == null)
		{
			return null;
		}
		if (m_HavntNpcInteracts && !force)
		{
			return null;
		}
		_ = PlayerController.Instance.m_Entity;
		if (!force)
		{
			if (m_LastEntrustFinisedTime > 0.0 && PlayerQuest.mainQuestTimeSecond - m_LastEntrustFinisedTime <= 300.0)
			{
				return null;
			}
			if (!m_DotWaitTimeRefresh && m_LastEntrustRefreshTime > 0.0 && PlayerQuest.mainQuestTimeSecond - m_LastEntrustRefreshTime <= 300.0)
			{
				return null;
			}
		}
		if (m_UnitEntity.IsRandomNpc())
		{
			m_LastEntrustRefreshTime = PlayerQuest.mainQuestTimeSecond;
			List<EntrustEventPrototype> mTemplateList_20WTo30W = EntrustEventPrototype.mTemplateList_20WTo30W;
			if (mTemplateList_20WTo30W.Count <= 0)
			{
				return null;
			}
			if (!MapAreaPrototype.mTemplateLevelGroupIds.ContainsKey(2))
			{
				return null;
			}
			Vector3 pos = m_UnitEntity.savePos;
			if (m_UnitEntity.m_UnitController != null)
			{
				pos = m_UnitEntity.m_UnitController.Position;
			}
			HashSet<int> first = MapAreaPrototype.mTemplateLevelGroupIds[1].ToHashSet();
			HashSet<int> hashSet = MapManager.Instance.GetPosAreaGroupIds(pos).ToHashSet();
			HashSet<int> source = first.Intersect(hashSet).ToHashSet();
			if (first.Intersect(hashSet).Count() == 0)
			{
				return null;
			}
			if (!Singleton<EntrustGlobalManager>.Instance.m_DayAreaEntrustCountDic.ContainsKey(source.First()))
			{
				Singleton<EntrustGlobalManager>.Instance.m_DayAreaEntrustCountDic[source.First()] = 0;
			}
			if (Singleton<EntrustGlobalManager>.Instance.m_DayAreaEntrustCountDic[source.First()] >= 1)
			{
				if (!Singleton<EntrustGlobalManager>.Instance.m_QuYuLastRefreshTime.ContainsKey(2))
				{
					Singleton<EntrustGlobalManager>.Instance.m_QuYuLastRefreshTime[2] = (int)PlayerQuest.mainQuestTimeSecond;
				}
				if (Singleton<EntrustGlobalManager>.Instance.m_QuYuLastRefreshTime.ContainsKey(2) && Tools.GetRemainDayCount((float)(PlayerQuest.mainQuestTimeSecond - (double)Singleton<EntrustGlobalManager>.Instance.m_QuYuLastRefreshTime[2])) >= 10)
				{
					Singleton<EntrustGlobalManager>.Instance.m_QuYuLastRefreshTime[2] = (int)PlayerQuest.mainQuestTimeSecond;
				}
				return null;
			}
			if (Singleton<EntrustGlobalManager>.Instance.m_QuYuLastRefreshTime.ContainsKey(2) && Tools.GetRemainDayCount((float)(PlayerQuest.mainQuestTimeSecond - (double)Singleton<EntrustGlobalManager>.Instance.m_QuYuLastRefreshTime[2])) < 10)
			{
				return null;
			}
			List<EntrustEventPrototype> list = new List<EntrustEventPrototype>();
			foreach (EntrustEventPrototype item in mTemplateList_20WTo30W)
			{
				if (IsInCoolingTime(item) || (item.group > 0 && Singleton<EntrustGlobalManager>.Instance.m_FinishedGroups.Contains(item.group)))
				{
					continue;
				}
				bool flag = true;
				if (item.refreshCondition != null)
				{
					AnswerViewNew.SetCurrentMatchEntity(m_UnitEntity);
					if (!AnswerViewNew.IsMatchMultCondition(item.refreshCondition, null))
					{
						flag = false;
					}
				}
				ConditionPrototype.m_NewCondCheckUnitEntity = m_UnitEntity;
				if (item.m_NewCondCheckType > 0 && !item.IsMatchNewCondition())
				{
					flag = false;
				}
				if (item.sectIds.Count > 0 && !item.sectIds.Contains(m_UnitEntity.sectid))
				{
					flag = false;
				}
				if (item.mapAreaGroupId > 0 && !hashSet.Contains(item.mapAreaGroupId))
				{
					flag = false;
				}
				if (flag)
				{
					list.Add(item);
				}
			}
			if (list.Count > 0)
			{
				EntrustEventPrototype entrustEventPrototype = list[UnityEngine.Random.Range(0, list.Count)];
				Singleton<EntrustGlobalManager>.Instance.m_DayAreaEntrustCountDic[source.First()]++;
				if (Debuger.EnableLog)
				{
					Debuger.LogFormat("RandomNpc :{0} Set WaitAcceptEntrust id:{1}", m_UnitEntity.guid, entrustEventPrototype.id);
				}
				return entrustEventPrototype;
			}
			return null;
		}
		List<NpcInteract> npcInteractsByNpcIdAndType = NpcInteract.GetNpcInteractsByNpcIdAndType(m_UnitEntity.m_NpcPrototype.id, NpcInteract.INTERACT_TYPE.IT_ENTRUST);
		if (npcInteractsByNpcIdAndType == null || npcInteractsByNpcIdAndType.Count <= 0)
		{
			m_HavntNpcInteracts = true;
			return null;
		}
		foreach (NpcInteract item2 in npcInteractsByNpcIdAndType)
		{
			if (item2.param5 == 1)
			{
				m_DotWaitTimeRefresh = true;
			}
		}
		List<EntrustEventPrototype> list2 = new List<EntrustEventPrototype>();
		Dictionary<long, int> dictionary = new Dictionary<long, int>();
		int num = 0;
		if (npcInteractsByNpcIdAndType.Count > 0)
		{
			foreach (NpcInteract item3 in npcInteractsByNpcIdAndType)
			{
				int num2 = item3.param0;
				num = Mathf.Max(num, item3.param2);
				_ = item3.param3;
				if (preEntrustGroupId > 0)
				{
					num2 = preEntrustGroupId;
				}
				RelationShipManager.Instance.GetHaoganValue(m_UnitEntity.m_NpcPrototype.id, PlayerController.Instance.guid);
				List<EntrustPrototype> value = null;
				if (!EntrustPrototype.mTemplateListByGroupId.TryGetValue(num2, out value))
				{
					return null;
				}
				foreach (EntrustPrototype item4 in value)
				{
					EntrustEventPrototype value2 = null;
					if (EntrustEventPrototype.mTemplateList.TryGetValue(item4.eventId, out value2) && !list2.Contains(value2))
					{
						list2.Add(value2);
						dictionary[item4.eventId] = item4.weight;
					}
				}
			}
		}
		if (list2.Count <= 0)
		{
			return null;
		}
		List<EntrustEventPrototype> list3 = list2.Where((EntrustEventPrototype e) => e.isLoop == 0 && !m_FinisedFixedEntrustIds.Contains(e.id) && !Singleton<EntrustGlobalManager>.Instance.m_ClosedEntrustId.Contains(e.id)).Where(delegate(EntrustEventPrototype e)
		{
			bool flag4 = true;
			if (e.refreshCondition != null)
			{
				AnswerViewNew.SetCurrentMatchEntity(m_UnitEntity);
				if (!AnswerViewNew.IsMatchMultCondition(e.refreshCondition, null))
				{
					flag4 = false;
				}
			}
			ConditionPrototype.m_NewCondCheckUnitEntity = m_UnitEntity;
			if (e.m_NewCondCheckType > 0 && !e.IsMatchNewCondition())
			{
				flag4 = false;
			}
			if (e.sectIds.Count > 0 && !e.sectIds.Contains(m_UnitEntity.sectid))
			{
				flag4 = false;
			}
			if (!flag4)
			{
				return false;
			}
			if (e.flag > 0 && 1 << e.flag == 2)
			{
				if (Singleton<EntrustGlobalManager>.Instance.IsEntrustIdAccepted(e.id))
				{
					return false;
				}
				if (Singleton<EntrustGlobalManager>.Instance.IsEntrustIdFinished(e.id))
				{
					return false;
				}
			}
			return (e.group <= 0 || !Singleton<EntrustGlobalManager>.Instance.m_FinishedGroups.Contains(e.group)) ? true : false;
		}).ToList();
		if (list3.Count > 0)
		{
			list3.Sort((EntrustEventPrototype v1, EntrustEventPrototype v2) => (v1.priority < v2.priority) ? 1 : (-1));
			m_LastEntrustRefreshTime = PlayerQuest.mainQuestTimeSecond;
			return list3.FirstOrDefault();
		}
		m_LastEntrustRefreshTime = PlayerQuest.mainQuestTimeSecond;
		if (UnityEngine.Random.Range(0, 10000) >= num)
		{
			return null;
		}
		List<EntrustEventPrototype> list4 = list2.Where((EntrustEventPrototype e) => e.isLoop == 1 && Tools.IsStrAvailable(e.npcCondition)).ToList();
		if (list4.Count > 0)
		{
			List<EntrustEventPrototype> list5 = new List<EntrustEventPrototype>();
			foreach (EntrustEventPrototype item5 in list4)
			{
				if ((item5.group > 0 && Singleton<EntrustGlobalManager>.Instance.m_FinishedGroups.Contains(item5.group)) || IsInCoolingTime(item5) || !CheckNpcCondition(item5.npcCondition))
				{
					continue;
				}
				bool flag2 = true;
				if (item5.refreshCondition != null)
				{
					AnswerViewNew.SetCurrentMatchEntity(m_UnitEntity);
					if (!AnswerViewNew.IsMatchMultCondition(item5.refreshCondition, null))
					{
						flag2 = false;
					}
				}
				ConditionPrototype.m_NewCondCheckUnitEntity = m_UnitEntity;
				if (item5.m_NewCondCheckType > 0 && !item5.IsMatchNewCondition())
				{
					flag2 = false;
				}
				if (item5.sectIds.Count > 0 && !item5.sectIds.Contains(m_UnitEntity.sectid))
				{
					flag2 = false;
				}
				if (flag2)
				{
					list5.Add(item5);
				}
			}
			if (list5.Count > 0)
			{
				Dictionary<long, int> dictionary2 = new Dictionary<long, int>();
				foreach (EntrustEventPrototype item6 in list5)
				{
					int value3 = 0;
					if (dictionary.TryGetValue(item6.id, out value3) && value3 > 0)
					{
						dictionary2[item6.id] = value3;
					}
				}
				if (dictionary2.Count > 0)
				{
					long matchedOneEntrustId = Tools.RandomOne(dictionary2);
					EntrustEventPrototype entrustEventPrototype2 = list5.Where((EntrustEventPrototype e) => e.id == matchedOneEntrustId).FirstOrDefault();
					if (entrustEventPrototype2 != null)
					{
						return entrustEventPrototype2;
					}
				}
			}
		}
		List<EntrustEventPrototype> list6 = list2.Where((EntrustEventPrototype e) => e.isLoop == 1 && !Tools.IsStrAvailable(e.npcCondition) && !Singleton<EntrustGlobalManager>.Instance.m_ClosedEntrustId.Contains(e.id)).ToList();
		if (list6.Count > 0)
		{
			List<EntrustEventPrototype> list7 = new List<EntrustEventPrototype>();
			foreach (EntrustEventPrototype item7 in list6)
			{
				if ((item7.group > 0 && Singleton<EntrustGlobalManager>.Instance.m_FinishedGroups.Contains(item7.group)) || IsInCoolingTime(item7))
				{
					continue;
				}
				bool flag3 = true;
				if (item7.refreshCondition != null)
				{
					AnswerViewNew.SetCurrentMatchEntity(m_UnitEntity);
					if (!AnswerViewNew.IsMatchMultCondition(item7.refreshCondition, null))
					{
						flag3 = false;
					}
				}
				ConditionPrototype.m_NewCondCheckUnitEntity = m_UnitEntity;
				if (item7.m_NewCondCheckType > 0 && !item7.IsMatchNewCondition())
				{
					flag3 = false;
				}
				if (item7.sectIds.Count > 0 && !item7.sectIds.Contains(m_UnitEntity.sectid))
				{
					flag3 = false;
				}
				if (flag3)
				{
					list7.Add(item7);
				}
			}
			if (list7.Count > 0)
			{
				Dictionary<long, int> dictionary3 = new Dictionary<long, int>();
				foreach (EntrustEventPrototype item8 in list7)
				{
					int value4 = 0;
					if (dictionary.TryGetValue(item8.id, out value4) && value4 > 0)
					{
						dictionary3[item8.id] = value4;
					}
				}
				if (dictionary3.Count > 0)
				{
					long matchedOneEntrustId2 = Tools.RandomOne(dictionary3);
					EntrustEventPrototype entrustEventPrototype3 = list7.Where((EntrustEventPrototype e) => e.id == matchedOneEntrustId2).FirstOrDefault();
					if (entrustEventPrototype3 != null)
					{
						return entrustEventPrototype3;
					}
				}
			}
		}
		return null;
	}

	private List<EntrustEventPrototype> GetCurrentNpcEntrusts()
	{
		List<NpcInteract> npcInteractsByNpcIdAndType = NpcInteract.GetNpcInteractsByNpcIdAndType(m_UnitEntity.m_NpcPrototype.id, NpcInteract.INTERACT_TYPE.IT_ENTRUST);
		if (npcInteractsByNpcIdAndType == null || npcInteractsByNpcIdAndType.Count <= 0)
		{
			m_HavntNpcInteracts = true;
			return new List<EntrustEventPrototype>();
		}
		List<EntrustEventPrototype> list = new List<EntrustEventPrototype>();
		int a = 0;
		if (npcInteractsByNpcIdAndType.Count > 0)
		{
			foreach (NpcInteract item in npcInteractsByNpcIdAndType)
			{
				int param = item.param0;
				a = Mathf.Max(a, item.param2);
				int param2 = item.param3;
				int haoganValue = RelationShipManager.Instance.GetHaoganValue(m_UnitEntity.m_NpcPrototype.id, PlayerController.Instance.guid);
				List<EntrustPrototype> value = null;
				if (haoganValue >= 0)
				{
					if (!EntrustPrototype.mTemplateListByGroupId.TryGetValue(param, out value))
					{
						return new List<EntrustEventPrototype>();
					}
				}
				else if (!EntrustPrototype.mTemplateListByGroupId.TryGetValue(param2, out value))
				{
					return new List<EntrustEventPrototype>();
				}
				foreach (EntrustPrototype item2 in value)
				{
					EntrustEventPrototype value2 = null;
					if (EntrustEventPrototype.mTemplateList.TryGetValue(item2.eventId, out value2) && !list.Contains(value2))
					{
						list.Add(value2);
					}
				}
			}
		}
		return list;
	}

	private List<EntrustEventPrototype> GetUnFinshedFixedEntrusts(List<EntrustEventPrototype> entrustEventPrototypes)
	{
		return entrustEventPrototypes.Where((EntrustEventPrototype e) => e.isLoop == 0 && !m_FinisedFixedEntrustIds.Contains(e.id) && !Singleton<EntrustGlobalManager>.Instance.m_ClosedEntrustId.Contains(e.id)).Where(delegate(EntrustEventPrototype e)
		{
			bool flag = true;
			if (e.refreshCondition != null)
			{
				AnswerViewNew.SetCurrentMatchEntity(m_UnitEntity);
				if (!AnswerViewNew.IsMatchMultCondition(e.refreshCondition, null))
				{
					flag = false;
				}
			}
			ConditionPrototype.m_NewCondCheckUnitEntity = m_UnitEntity;
			if (e.m_NewCondCheckType > 0 && !e.IsMatchNewCondition())
			{
				flag = false;
			}
			if (!flag)
			{
				return false;
			}
			if (e.flag > 0 && 1 << e.flag == 2)
			{
				if (Singleton<EntrustGlobalManager>.Instance.IsEntrustIdAccepted(e.id))
				{
					return false;
				}
				if (Singleton<EntrustGlobalManager>.Instance.IsEntrustIdFinished(e.id))
				{
					return false;
				}
			}
			return true;
		}).ToList();
	}

	public void ForceRefreshGuDing()
	{
		if (m_HavntNpcInteracts || (m_CurrentEntrustEventId != 0L && m_CurrentEntrustEvent != null) || m_WaitingAcceptEntrustEventId != 0L)
		{
			return;
		}
		List<NpcInteract> npcInteractsByNpcIdAndType = NpcInteract.GetNpcInteractsByNpcIdAndType(m_UnitEntity.m_NpcPrototype.id, NpcInteract.INTERACT_TYPE.IT_ENTRUST);
		if (npcInteractsByNpcIdAndType == null || npcInteractsByNpcIdAndType.Count == 0)
		{
			m_HavntNpcInteracts = true;
			return;
		}
		NpcInteract npcInteract = npcInteractsByNpcIdAndType[0];
		int param = npcInteract.param0;
		int param2 = npcInteract.param3;
		int haoganValue = RelationShipManager.Instance.GetHaoganValue(m_UnitEntity.m_NpcPrototype.id, PlayerController.Instance.guid);
		if (!EntrustPrototype.mTemplateListByGroupId.TryGetValue((haoganValue >= 0) ? param : param2, out var value) || value == null)
		{
			return;
		}
		EntrustEventPrototype entrustEventPrototype = null;
		int num = int.MinValue;
		ConditionPrototype.m_NewCondCheckUnitEntity = m_UnitEntity;
		foreach (EntrustPrototype item in value)
		{
			if (EntrustEventPrototype.mTemplateList.TryGetValue(item.eventId, out var value2) && s_ForceRefreshGuDingDedup.Add(value2.id) && value2.isLoop == 0 && !m_FinisedFixedEntrustIds.Contains(value2.id) && value2.refreshCondition != null)
			{
				bool flag = true;
				AnswerViewNew.SetCurrentMatchEntity(m_UnitEntity);
				if (!AnswerViewNew.IsMatchMultCondition(value2.refreshCondition, null))
				{
					flag = false;
				}
				if (flag && value2.m_NewCondCheckType > 0 && !value2.IsMatchNewCondition())
				{
					flag = false;
				}
				if (flag && value2.priority > num)
				{
					num = value2.priority;
					entrustEventPrototype = value2;
				}
			}
		}
		s_ForceRefreshGuDingDedup.Clear();
		if (entrustEventPrototype != null)
		{
			m_WaitingAcceptEntrustEventId = entrustEventPrototype.id;
		}
	}

	public long GetDialogItemId()
	{
		if (m_WaitEntrustTargetItemId > 0)
		{
			return m_WaitEntrustTargetItemId;
		}
		if (m_WaitEntrustRandomItemId > 0)
		{
			return m_WaitEntrustRandomItemId;
		}
		return 0L;
	}

	public int GetDialogItemCount()
	{
		if (m_WaitEntrustRandomItemIdCount > 0)
		{
			return m_WaitEntrustRandomItemIdCount;
		}
		if (m_WaitEntrustKillNpcSwapointIdCount > 0)
		{
			return m_WaitEntrustKillNpcSwapointIdCount;
		}
		if (m_WaitEntrustTargetNpcId > 0 && WorldManager.Instance.GetEntity(m_WaitEntrustTargetNpcId) is NpcEntity { m_EntrustManager: not null } npcEntity && m_WaitEntrustTargetItemId > 0 && npcEntity.m_EntrustManager.m_WaitEntrustRemoveItemId == m_WaitEntrustTargetItemId)
		{
			return npcEntity.m_EntrustManager.m_WaitEntrustRemoveItemCount;
		}
		return -1;
	}

	public int GetDialogItemMatchCount()
	{
		if (m_CurrentEntrustEvent == null)
		{
			return -1;
		}
		switch (m_CurrentEntrustEvent.eventType)
		{
		case 7:
		case 36:
		{
			if (m_WaitEntrustKillNpcSwapointId == 0L)
			{
				break;
			}
			List<SpawnPointChild> npcGuidListRef = RandomNpcManager.Instance.GetNpcGuidListRef(m_WaitEntrustKillNpcSwapointId);
			int num = 0;
			for (int i = 0; i < npcGuidListRef?.Count; i++)
			{
				if (!(WorldManager.Instance.GetEntity(npcGuidListRef[i].guid) is NpcEntity npcEntity) || npcEntity.IsDead())
				{
					num++;
				}
			}
			return num;
		}
		case 29:
		{
			if (m_ReadedBookCount.TryGetValue(m_WaitEntrustTargetItemId, out var value2))
			{
				return value2;
			}
			break;
		}
		case 35:
		{
			if (m_WaitPlayerUsedItemsCount.TryGetValue(m_WaitEntrustTargetItemId, out var value))
			{
				return value;
			}
			break;
		}
		}
		return 0;
	}

	public bool AcceptEntrust(long entrustEventPrototypeId, Action acceptAction = null, Action cancleAction = null)
	{
		EntrustEventPrototype entrustEventPrototype = EntrustEventPrototype.mTemplateList[entrustEventPrototypeId];
		if (!DoEventAcceptPreAction(entrustEventPrototype))
		{
			return false;
		}
		m_RewardItems.Clear();
		m_RewardAttris.Clear();
		GenerateRewardItems(entrustEventPrototype);
		GenerateRewardItems2(entrustEventPrototype);
		if (entrustEventPrototype.eventAcceptDialog > 0)
		{
			SetCurrentNpcAiScriptRun(run: false);
			NpcChatView npcChatView = MainUILayer.Instance.FindOrElsePushForm("NpcChatView") as NpcChatView;
			npcChatView.SetReplaceParams(m_WaitEntrustTargetNpcId, GetDialogItemId(), GetDialogItemCount());
			SetEntrustChatViewReplaceParam(npcChatView, entrustEventPrototype);
			npcChatView.ShowNpcTalk(entrustEventPrototype.eventAcceptDialog, m_UnitEntity.guid, showInteract: false, useNpcName: true);
			npcChatView.OnDialogClose = delegate
			{
				SetCurrentNpcAiScriptRun(run: false);
				QuestAcceptView obj2 = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_QUEST_ACCEPT_VIEW, "QuestAcceptView") as QuestAcceptView;
				EntrustInfo entrustInfo2 = Singleton<EntrustGlobalManager>.Instance.EntrstManagerToEntrustInfo(this);
				entrustInfo2.m_EntrustId = entrustEventPrototype.id;
				entrustInfo2.m_NpcId = m_UnitEntity.guid;
				entrustInfo2.m_NpcName = m_UnitEntity.GetNpcName();
				bool onlyAcceptBtn2 = false;
				if (m_FromMenPaiId > 0)
				{
					onlyAcceptBtn2 = true;
				}
				obj2.OnQuestLogSelect(new QuestViewWTXSListAdapterModle
				{
					m_EntrustInfo = entrustInfo2
				}, delegate
				{
					DoAcceptEntrustAction(entrustEventPrototype);
					(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).PopTiShiMsg(string.Format(LocalString.accepttask, m_UnitEntity.GetNpcName()));
					HintUILayer.Instance.PopGetItemMsg(string.Format(LocalString.accepttask, m_UnitEntity.GetNpcName()));
					NpcChatView obj3 = MainUILayer.Instance.FindOrElsePushForm("NpcChatView") as NpcChatView;
					obj3.ShowNpcTalk(190000 + UnityEngine.Random.Range(0, 5), m_UnitEntity.guid, showInteract: false, useNpcName: true);
					obj3.OnDialogClose = delegate
					{
						SetCurrentNpcAiScriptRun(run: true);
					};
					if (MenPaiEntrustPrototype.CheckMenPaiEntrust(entrustEventPrototype.id))
					{
						MenPaiView.MenPaiEntity.AddEntrust(entrustEventPrototype.id);
					}
					acceptAction?.Invoke();
				}, delegate
				{
					NpcChatView obj3 = MainUILayer.Instance.FindOrElsePushForm("NpcChatView") as NpcChatView;
					obj3.ShowNpcTalk(190005 + UnityEngine.Random.Range(0, 5), m_UnitEntity.guid, showInteract: false, useNpcName: true);
					obj3.OnDialogClose = delegate
					{
						SetCurrentNpcAiScriptRun(run: true);
					};
					cancleAction?.Invoke();
				}, onlyAcceptBtn2);
			};
		}
		else
		{
			SetCurrentNpcAiScriptRun(run: false);
			QuestAcceptView obj = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_QUEST_ACCEPT_VIEW, "QuestAcceptView") as QuestAcceptView;
			EntrustInfo entrustInfo = Singleton<EntrustGlobalManager>.Instance.EntrstManagerToEntrustInfo(this);
			entrustInfo.m_EntrustId = entrustEventPrototype.id;
			entrustInfo.m_NpcId = m_UnitEntity.guid;
			entrustInfo.m_NpcName = m_UnitEntity.GetNpcName();
			bool onlyAcceptBtn = false;
			if (m_FromMenPaiId > 0)
			{
				onlyAcceptBtn = true;
			}
			obj.OnQuestLogSelect(new QuestViewWTXSListAdapterModle
			{
				m_EntrustInfo = entrustInfo
			}, delegate
			{
				DoAcceptEntrustAction(entrustEventPrototype);
				(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).PopTiShiMsg(string.Format(LocalString.accepttask, m_UnitEntity.GetNpcName()));
				HintUILayer.Instance.PopGetItemMsg(string.Format(LocalString.accepttask, m_UnitEntity.GetNpcName()));
				NpcChatView obj2 = MainUILayer.Instance.FindOrElsePushForm("NpcChatView") as NpcChatView;
				obj2.ShowNpcTalk(190000 + UnityEngine.Random.Range(0, 5), m_UnitEntity.guid, showInteract: false, useNpcName: true);
				obj2.OnDialogClose = delegate
				{
					SetCurrentNpcAiScriptRun(run: true);
				};
				if (MenPaiEntrustPrototype.CheckMenPaiEntrust(entrustEventPrototype.id))
				{
					MenPaiView.MenPaiEntity.AddEntrust(entrustEventPrototype.id);
				}
			}, delegate
			{
				NpcChatView obj2 = MainUILayer.Instance.FindOrElsePushForm("NpcChatView") as NpcChatView;
				obj2.ShowNpcTalk(190005 + UnityEngine.Random.Range(0, 5), m_UnitEntity.guid, showInteract: false, useNpcName: true);
				obj2.OnDialogClose = delegate
				{
					SetCurrentNpcAiScriptRun(run: true);
				};
			}, onlyAcceptBtn);
		}
		return true;
	}

	private bool DoEventAcceptPreAction(EntrustEventPrototype entrustEventPrototype)
	{
		m_WaitEntrustTargetNpcId = 0L;
		m_dynamicRefreshNpc = false;
		m_spawnPointId = 0L;
		m_WaitEntrustTargetItemId = 0L;
		m_WaitEntrustRandomItemId = 0L;
		m_EntrustBeAttackSectNpcId = 0L;
		m_EntrustKillDiDuiNpc.Clear();
		m_EntrustChangedDiDuiNpc.Clear();
		m_WaitEntrustTargetDialogId = 0;
		m_WaitPlayerZhiZuoItemId = 0L;
		m_CurrentEntrustLevel = GenerateEntrustLevel();
		switch ((EntrustEventPrototype.EntrustEventType)entrustEventPrototype.eventType)
		{
		case EntrustEventPrototype.EntrustEventType.EET_ChuanhuaZhiding:
		case EntrustEventPrototype.EntrustEventType.EET_ChuanhuaChoudi:
		case EntrustEventPrototype.EntrustEventType.EET_ChuanhuaJieyuan:
		{
			int[] paramIntArr5 = entrustEventPrototype.eventAcceptAction.paramIntArr;
			int num17 = paramIntArr5[0];
			int waitEntrustDialogId = paramIntArr5[1];
			switch (num17)
			{
			case 0:
			{
				long num18 = paramIntArr5[2];
				if (WorldManager.Instance.GetEntity(num18) is NpcEntity npcEntity9)
				{
					m_WaitEntrustTargetNpcId = num18;
					npcEntity9.m_EntrustManager.m_WaitEntrustDialogId = waitEntrustDialogId;
				}
				break;
			}
			case 1:
			{
				long bestWorstNpcOfDestinatedGUID2 = RelationShipManager.Instance.GetBestWorstNpcOfDestinatedGUID(PlayerController.Instance.guid, best: true);
				if (!(WorldManager.Instance.GetEntity(bestWorstNpcOfDestinatedGUID2) is NpcEntity npcEntity8))
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogErrorFormat("找不到好感度最高的npc npcId:{0}", bestWorstNpcOfDestinatedGUID2);
					}
					return false;
				}
				m_WaitEntrustTargetNpcId = bestWorstNpcOfDestinatedGUID2;
				npcEntity8.m_EntrustManager.m_WaitEntrustDialogId = waitEntrustDialogId;
				break;
			}
			case 2:
			{
				long bestWorstNpcOfDestinatedGUID = RelationShipManager.Instance.GetBestWorstNpcOfDestinatedGUID(PlayerController.Instance.guid, best: false);
				if (!(WorldManager.Instance.GetEntity(bestWorstNpcOfDestinatedGUID) is NpcEntity npcEntity7))
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogErrorFormat("找不到好感度最低的npc npcId:{0}", bestWorstNpcOfDestinatedGUID);
					}
					return false;
				}
				m_WaitEntrustTargetNpcId = bestWorstNpcOfDestinatedGUID;
				npcEntity7.m_EntrustManager.m_WaitEntrustDialogId = waitEntrustDialogId;
				break;
			}
			}
			break;
		}
		case EntrustEventPrototype.EntrustEventType.EET_ChuandiWuping:
		{
			int[] paramIntArr10 = entrustEventPrototype.eventAcceptAction.paramIntArr;
			int num36 = paramIntArr10[0];
			int num37 = paramIntArr10[1];
			int num38 = paramIntArr10[2];
			int waitEntrustRemoveItemId_HaveDialogId3 = paramIntArr10[3];
			int waitEntrustRemoveItemId_HaveNotDialogId3 = paramIntArr10[4];
			if (!(WorldManager.Instance.GetEntity(num36) is NpcEntity npcEntity18))
			{
				return false;
			}
			if (PlayerController.Instance.m_Entity.m_itemStorage.CheckCanCreateAndAddByItemId(num37, num38))
			{
				PlayerController.Instance.m_Entity.m_itemStorage.CreateAndAddByItemId(num37, num38);
				m_WaitEntrustTargetNpcId = num36;
				m_WaitEntrustTargetItemId = num37;
				npcEntity18.m_EntrustManager.m_WaitEntrustRemoveItemId = num37;
				npcEntity18.m_EntrustManager.m_WaitEntrustRemoveItemCount = num38;
				npcEntity18.m_EntrustManager.m_WaitEntrustRemoveItemId_HaveDialogId = waitEntrustRemoveItemId_HaveDialogId3;
				npcEntity18.m_EntrustManager.m_WaitEntrustRemoveItemId_HaveNotDialogId = waitEntrustRemoveItemId_HaveNotDialogId3;
				break;
			}
			if (Debuger.EnableLog)
			{
				Debuger.LogError("EET_ChuandiWuping背包已满");
			}
			return false;
		}
		case EntrustEventPrototype.EntrustEventType.EET_ChuandiWupingShuiji:
		{
			int[] paramIntArr8 = entrustEventPrototype.eventAcceptAction.paramIntArr;
			int num33 = paramIntArr8[0];
			int lootGroupId2 = paramIntArr8[1];
			int num34 = paramIntArr8[2];
			int waitEntrustRemoveItemId_HaveDialogId2 = paramIntArr8[3];
			int waitEntrustRemoveItemId_HaveNotDialogId2 = paramIntArr8[4];
			if (!(WorldManager.Instance.GetEntity(num33) is NpcEntity npcEntity17))
			{
				break;
			}
			Loot_items oneItemByGroupId2 = LootMgr.Instance.GetOneItemByGroupId(lootGroupId2);
			int num35 = 10000;
			while (oneItemByGroupId2 == null && num35-- > 0)
			{
				oneItemByGroupId2 = LootMgr.Instance.GetOneItemByGroupId(lootGroupId2);
			}
			if (oneItemByGroupId2 == null)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError(lootGroupId2 + " 没有获取到随机物品，请检查loot配置表");
				}
				return false;
			}
			if (PlayerController.Instance.m_Entity.m_itemStorage.CheckCanCreateAndAddByItemId(oneItemByGroupId2.lootItemid, num34))
			{
				PlayerController.Instance.m_Entity.m_itemStorage.CreateAndAddByItemId(oneItemByGroupId2.lootItemid, num34);
				m_WaitEntrustTargetNpcId = num33;
				m_WaitEntrustTargetItemId = oneItemByGroupId2.lootItemid;
				npcEntity17.m_EntrustManager.m_WaitEntrustRemoveItemId = oneItemByGroupId2.lootItemid;
				npcEntity17.m_EntrustManager.m_WaitEntrustRemoveItemCount = num34;
				npcEntity17.m_EntrustManager.m_WaitEntrustRemoveItemId_HaveDialogId = waitEntrustRemoveItemId_HaveDialogId2;
				npcEntity17.m_EntrustManager.m_WaitEntrustRemoveItemId_HaveNotDialogId = waitEntrustRemoveItemId_HaveNotDialogId2;
				break;
			}
			if (Debuger.EnableLog)
			{
				Debuger.LogError("EET_ChuandiWupingShuiji背包已满");
			}
			return false;
		}
		case EntrustEventPrototype.EntrustEventType.EET_HaveFixedItem:
		{
			int[] paramIntArr9 = entrustEventPrototype.eventAcceptAction.paramIntArr;
			m_WaitEntrustRandomItemId = paramIntArr9[0];
			break;
		}
		case EntrustEventPrototype.EntrustEventType.EET_HaveRandomItem:
		{
			List<long> npcLikeItemid = Gift.GetNpcLikeItemid(m_UnitEntity.m_NpcPrototype.id);
			if (npcLikeItemid.Count <= 0)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("npc {0} 没有喜欢的物品,请查看配置", npcLikeItemid);
				}
				return false;
			}
			long waitEntrustRandomItemId = npcLikeItemid[UnityEngine.Random.Range(0, npcLikeItemid.Count)];
			m_WaitEntrustRandomItemId = waitEntrustRandomItemId;
			break;
		}
		case EntrustEventPrototype.EntrustEventType.EET_HaveLootItemGroupItem:
		{
			int lootGroupId = entrustEventPrototype.eventAcceptAction.paramIntArr[0];
			Loot_items oneItemByGroupId = LootMgr.Instance.GetOneItemByGroupId(lootGroupId);
			m_WaitEntrustRandomItemId = oneItemByGroupId.lootItemid;
			break;
		}
		case EntrustEventPrototype.EntrustEventType.EET_KillDiDuiShiLi2:
		{
			List<long> sectMember = Singleton<SectSystem>.Instance.GetSectMember(Singleton<SectSystem>.Instance.GetEntitySectID(m_UnitEntity.guid));
			sectMember = (from e in sectMember
				select WorldManager.Instance.GetEntity(e) as NpcEntity into e
				where e?.IsRandomNpc() ?? false
				select e.guid).ToList();
			if (sectMember.Count <= 0)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("NPC:{0} 的势力没有npc", m_UnitEntity.guid);
				}
				return false;
			}
			m_EntrustBeAttackSectNpcId = sectMember[UnityEngine.Random.Range(0, sectMember.Count)];
			List<long> enemySectMember = Singleton<SectSystem>.Instance.GetEnemySectMember(m_UnitEntity.guid);
			enemySectMember = (from e in enemySectMember
				select WorldManager.Instance.GetEntity(e) as NpcEntity into e
				where e?.IsRandomNpc() ?? false
				select e.guid).ToList();
			if (enemySectMember.Count <= 0)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("NPC:{0} 没有敌对npc");
				}
				return false;
			}
			long num32 = enemySectMember[UnityEngine.Random.Range(0, enemySectMember.Count)];
			if (Debuger.EnableLog)
			{
				Debuger.LogFormat("委托击败npcId :{0}", num32);
			}
			m_EntrustKillDiDuiNpc.Clear();
			m_EntrustChangedDiDuiNpc.Clear();
			m_EntrustChangedDiDuiNpc.Add(num32);
			if (WorldManager.Instance.GetEntity(num32) is NpcEntity npcEntity16)
			{
				npcEntity16.SetCanBeWin();
			}
			MPEventManager instance = MPEventManager.Instance;
			instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
			MPEventManager instance2 = MPEventManager.Instance;
			instance2.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance2.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
			break;
		}
		case EntrustEventPrototype.EntrustEventType.EET_ChuanHuaSuiJiNPCByLevel:
		{
			if (entrustEventPrototype.eventAcceptAction.paramIntArr == null)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("委托:{0} 配置有问题 ", entrustEventPrototype.id);
				}
				return false;
			}
			int[] paramIntArr7 = entrustEventPrototype.eventAcceptAction.paramIntArr;
			int num28 = paramIntArr7[0];
			long num29 = 0L;
			if (paramIntArr7.Length >= 2)
			{
				int num30 = paramIntArr7[1];
				if (WorldManager.Instance.GetEntity(num30) is NpcEntity npcEntity14)
				{
					num29 = npcEntity14.guid;
				}
			}
			NpcEntity npcEntity15 = null;
			if (num29 == 0L)
			{
				List<SpawnPointPrototype> entrustRandomNpcSpawnPointPrototypes5 = GetEntrustRandomNpcSpawnPointPrototypes(entrustEventPrototype);
				if (entrustRandomNpcSpawnPointPrototypes5.Count <= 0)
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogErrorFormat("委托：{0} 随机生成npc失败", entrustEventPrototype.id);
					}
					return false;
				}
				long num31 = RandomNpcManager.Instance.SingleRefresh(entrustRandomNpcSpawnPointPrototypes5[UnityEngine.Random.Range(0, entrustRandomNpcSpawnPointPrototypes5.Count)].id, needUpdateOnce: true);
				long guid7 = RandomNpcManager.Instance.GetNpcGuidListFirst(num31);
				npcEntity15 = WorldManager.Instance.GetEntity(guid7) as NpcEntity;
				if (npcEntity15 == null)
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogErrorFormat("委托：{0} 随机生成npc失败", entrustEventPrototype.id);
					}
					return false;
				}
				m_spawnPointId = num31;
				m_dynamicRefreshNpc = true;
			}
			else
			{
				npcEntity15 = WorldManager.Instance.GetEntity(num29) as NpcEntity;
			}
			m_WaitEntrustTargetNpcId = npcEntity15.guid;
			m_WaitEntrustTargetDialogId = num28;
			npcEntity15.m_EntrustManager.m_WaitEntrustDialogId = num28;
			npcEntity15.m_EntrustManager.m_WaitEntrustFromNpcId = m_UnitEntity.guid;
			break;
		}
		case EntrustEventPrototype.EntrustEventType.EET_HaveRandomItemByLevel:
		{
			int[] paramIntArr = entrustEventPrototype.eventAcceptAction.paramIntArr;
			if (paramIntArr.Length < 3)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("委托：{0} 配置错误", entrustEventPrototype.id);
				}
				return false;
			}
			int num = paramIntArr[0];
			int num2 = paramIntArr[1];
			int num3 = paramIntArr[2];
			m_WaitEntrustTargetNpcId = m_UnitEntity.guid;
			if (num3 > 0)
			{
				m_WaitEntrustRandomItemId = num3;
				m_WaitEntrustRandomItemIdCount = num2;
				break;
			}
			List<Loot_items> infoByGroupID = Loot_items.GetInfoByGroupID(num);
			infoByGroupID = GetEntrustLevelLootItems(infoByGroupID, m_CurrentEntrustLevel);
			if ((num3 == 0 && infoByGroupID.Count <= 0) || num2 <= 0)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("委托：{0} 配置错误 没有找到可用的道具", entrustEventPrototype.id);
				}
				return false;
			}
			Loot_items loot_items = infoByGroupID[UnityEngine.Random.Range(0, infoByGroupID.Count)];
			m_WaitEntrustRandomItemId = loot_items.lootItemid;
			m_WaitEntrustRandomItemIdCount = num2;
			break;
		}
		case EntrustEventPrototype.EntrustEventType.EET_ChuandiWupingByLevel:
		{
			int[] paramIntArr11 = entrustEventPrototype.eventAcceptAction.paramIntArr;
			if (paramIntArr11.Length < 5)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("委托：{0} 配置错误", entrustEventPrototype.id);
				}
				return false;
			}
			_ = paramIntArr11[0];
			int waitEntrustRandomItemIdCount2 = paramIntArr11[1];
			int waitEntrustRemoveItemId_HaveDialogId4 = paramIntArr11[2];
			int waitEntrustRemoveItemId_HaveNotDialogId4 = 0;
			long num39 = 0L;
			if (paramIntArr11.Length >= 4)
			{
				int num40 = paramIntArr11[3];
				if (WorldManager.Instance.GetEntity(num40) is NpcEntity npcEntity19)
				{
					num39 = npcEntity19.guid;
				}
			}
			NpcEntity npcEntity20 = null;
			if (num39 == 0L)
			{
				List<SpawnPointPrototype> entrustRandomNpcSpawnPointPrototypes6 = GetEntrustRandomNpcSpawnPointPrototypes(entrustEventPrototype);
				if (entrustRandomNpcSpawnPointPrototypes6.Count <= 0)
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogErrorFormat("委托：{0} 随机生成npc失败", entrustEventPrototype.id);
					}
					return false;
				}
				long num41 = RandomNpcManager.Instance.SingleRefresh(entrustRandomNpcSpawnPointPrototypes6[UnityEngine.Random.Range(0, entrustRandomNpcSpawnPointPrototypes6.Count)].id, needUpdateOnce: true);
				long guid8 = RandomNpcManager.Instance.GetNpcGuidListFirst(num41);
				npcEntity20 = WorldManager.Instance.GetEntity(guid8) as NpcEntity;
				if (npcEntity20 == null)
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogErrorFormat("委托：{0} 随机生成npc失败", entrustEventPrototype.id);
					}
					return false;
				}
				m_spawnPointId = num41;
				m_dynamicRefreshNpc = true;
			}
			else
			{
				npcEntity20 = WorldManager.Instance.GetEntity(num39) as NpcEntity;
			}
			int num42 = paramIntArr11[0];
			int num43 = paramIntArr11[1];
			int num44 = paramIntArr11[4];
			if (num44 > 0)
			{
				m_WaitEntrustTargetNpcId = npcEntity20.guid;
				m_WaitEntrustTargetItemId = num44;
				m_WaitEntrustRandomItemIdCount = waitEntrustRandomItemIdCount2;
				npcEntity20.m_EntrustManager.m_WaitEntrustFromNpcId = m_UnitEntity.guid;
				npcEntity20.m_EntrustManager.m_WaitEntrustRemoveItemId = num44;
				npcEntity20.m_EntrustManager.m_WaitEntrustRemoveItemCount = num43;
				npcEntity20.m_EntrustManager.m_WaitEntrustRemoveItemId_HaveDialogId = waitEntrustRemoveItemId_HaveDialogId4;
				npcEntity20.m_EntrustManager.m_WaitEntrustRemoveItemId_HaveNotDialogId = waitEntrustRemoveItemId_HaveNotDialogId4;
				break;
			}
			List<Loot_items> infoByGroupID5 = Loot_items.GetInfoByGroupID(num42);
			infoByGroupID5 = GetEntrustLevelLootItems(infoByGroupID5, m_CurrentEntrustLevel);
			if (infoByGroupID5.Count <= 0 || num43 <= 0)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("委托：{0} 配置错误 没有找到可用的道具", entrustEventPrototype.id);
				}
				return false;
			}
			Loot_items loot_items2 = infoByGroupID5[UnityEngine.Random.Range(0, infoByGroupID5.Count)];
			m_WaitEntrustTargetNpcId = npcEntity20.guid;
			m_WaitEntrustTargetItemId = loot_items2.lootItemid;
			m_WaitEntrustRandomItemIdCount = waitEntrustRandomItemIdCount2;
			npcEntity20.m_EntrustManager.m_WaitEntrustFromNpcId = m_UnitEntity.guid;
			npcEntity20.m_EntrustManager.m_WaitEntrustRemoveItemId = loot_items2.lootItemid;
			npcEntity20.m_EntrustManager.m_WaitEntrustRemoveItemCount = num43;
			npcEntity20.m_EntrustManager.m_WaitEntrustRemoveItemId_HaveDialogId = waitEntrustRemoveItemId_HaveDialogId4;
			npcEntity20.m_EntrustManager.m_WaitEntrustRemoveItemId_HaveNotDialogId = waitEntrustRemoveItemId_HaveNotDialogId4;
			break;
		}
		case EntrustEventPrototype.EntrustEventType.EET_JiShaRandomNpcByLevel:
		{
			long num7 = 0L;
			if (!string.IsNullOrEmpty(entrustEventPrototype.eventAcceptAction.paramStr) && int.TryParse(entrustEventPrototype.eventAcceptAction.paramStr, out var result3) && WorldManager.Instance.GetEntity(result3) is NpcEntity npcEntity)
			{
				num7 = npcEntity.guid;
			}
			NpcEntity npcEntity2 = null;
			if (num7 > 0)
			{
				npcEntity2 = WorldManager.Instance.GetEntity(num7) as NpcEntity;
			}
			else
			{
				sbyte b = (sbyte)(m_CurrentEntrustLevel * 2 - 1);
				if (b <= 0)
				{
					b = 0;
				}
				if (b >= 13)
				{
					b = 13;
				}
				List<SpawnPointPrototype> entrustRandomNpcSpawnPointPrototypes = GetEntrustRandomNpcSpawnPointPrototypes(entrustEventPrototype);
				if (entrustRandomNpcSpawnPointPrototypes.Count <= 0)
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogErrorFormat("委托：{0} 随机生成npc失败", entrustEventPrototype.id);
					}
					return false;
				}
				int result4 = 0;
				if (!string.IsNullOrEmpty(entrustEventPrototype.eventAcceptAction.paramStr))
				{
					string[] array4 = entrustEventPrototype.eventAcceptAction.paramStr.Split("&");
					if (array4.Length >= 2)
					{
						int.TryParse(array4[1], out result4);
					}
				}
				SpawnPointPrototype spawnPointPrototype = entrustRandomNpcSpawnPointPrototypes[UnityEngine.Random.Range(0, entrustRandomNpcSpawnPointPrototypes.Count)];
				long num8 = RandomNpcManager.Instance.SingleRefresh(spawnPointPrototype.id, needUpdateOnce: true, result4);
				long guid = RandomNpcManager.Instance.GetNpcGuidListFirst(num8);
				npcEntity2 = WorldManager.Instance.GetEntity(guid) as NpcEntity;
				if (npcEntity2 == null)
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogErrorFormat("委托：{0} 随机生成npc失败", entrustEventPrototype.id);
					}
					return false;
				}
				m_spawnPointId = num8;
				m_dynamicRefreshNpc = true;
				if (result4 == 0 && b > npcEntity2.jingjieGangLevel)
				{
					npcEntity2.InitRandomNpc(b);
					npcEntity2.m_JingJieGraphMgr.ActiveByGangLevel();
				}
			}
			npcEntity2.m_MastCanJueDou = true;
			m_WaitEntrustTargetNpcId = npcEntity2.guid;
			long guid2 = npcEntity2.guid;
			while (m_EntrustKilledNpc.Contains(guid2))
			{
				m_EntrustKilledNpc.Remove(guid2);
			}
			break;
		}
		case EntrustEventPrototype.EntrustEventType.EET_QieCuoRandomNpcByLevel:
		{
			long num25 = 0L;
			int result5 = 0;
			if (!string.IsNullOrEmpty(entrustEventPrototype.eventAcceptAction.paramStr))
			{
				string text = entrustEventPrototype.eventAcceptAction.paramStr;
				if (entrustEventPrototype.eventAcceptAction.paramStr.Contains("&"))
				{
					string[] array5 = entrustEventPrototype.eventAcceptAction.paramStr.Split("&");
					text = array5[0];
					if (array5.Length >= 2)
					{
						int.TryParse(array5[1], out result5);
					}
				}
				string[] array6 = text.Split("|");
				int.Parse(array6[0]);
				switch (int.Parse(array6[1]))
				{
				case 0:
					num25 = m_UnitEntity.guid;
					break;
				case 2:
				{
					if (array6.Length >= 2 && int.TryParse(array6[2], out var result6) && WorldManager.Instance.GetEntity(result6) is NpcEntity npcEntity12)
					{
						num25 = npcEntity12.guid;
					}
					break;
				}
				}
			}
			NpcEntity npcEntity13 = null;
			if (num25 > 0)
			{
				npcEntity13 = WorldManager.Instance.GetEntity(num25) as NpcEntity;
			}
			else
			{
				int num26 = m_CurrentEntrustLevel * 2 - 1;
				if (num26 <= 0)
				{
					num26 = 0;
				}
				if (num26 >= 13)
				{
					num26 = 13;
				}
				List<SpawnPointPrototype> entrustRandomNpcSpawnPointPrototypes4 = GetEntrustRandomNpcSpawnPointPrototypes(entrustEventPrototype);
				if (entrustRandomNpcSpawnPointPrototypes4.Count <= 0)
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogErrorFormat("委托：{0} 随机生成npc失败", entrustEventPrototype.id);
					}
					return false;
				}
				SpawnPointPrototype spawnPointPrototype2 = entrustRandomNpcSpawnPointPrototypes4[UnityEngine.Random.Range(0, entrustRandomNpcSpawnPointPrototypes4.Count)];
				long num27 = RandomNpcManager.Instance.SingleRefresh(spawnPointPrototype2.id, needUpdateOnce: true, result5);
				long guid5 = RandomNpcManager.Instance.GetNpcGuidListFirst(num27);
				npcEntity13 = WorldManager.Instance.GetEntity(guid5) as NpcEntity;
				if (npcEntity13 == null)
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogErrorFormat("委托：{0} 随机生成npc失败", entrustEventPrototype.id);
					}
					return false;
				}
				m_spawnPointId = num27;
				m_dynamicRefreshNpc = true;
				if (result5 == 0 && num26 > npcEntity13.jingjieGangLevel)
				{
					npcEntity13.InitRandomNpc((sbyte)num26);
					npcEntity13.m_JingJieGraphMgr.ActiveByGangLevel();
				}
			}
			m_WaitEntrustTargetNpcId = npcEntity13.guid;
			npcEntity13.m_MastCanQieCuo = true;
			long guid6 = npcEntity13.guid;
			while (m_EntrustWinedNpc.Contains(guid6))
			{
				m_EntrustWinedNpc.Remove(guid6);
			}
			break;
		}
		case EntrustEventPrototype.EntrustEventType.EET_ReadRandomBookByLevel:
		{
			m_ReadedBookCount.Clear();
			int[] paramIntArr2 = entrustEventPrototype.eventAcceptAction.paramIntArr;
			if (paramIntArr2.Length < 2)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("委托：{0} 配置错误", entrustEventPrototype.id);
				}
				return false;
			}
			int num4 = paramIntArr2[0];
			int num5 = paramIntArr2[1];
			long num6 = 0L;
			if (paramIntArr2.Length >= 3)
			{
				num6 = paramIntArr2[2];
			}
			if (num6 == 0L)
			{
				List<Loot_items> infoByGroupID2 = Loot_items.GetInfoByGroupID(num4);
				infoByGroupID2 = GetEntrustLevelLootItems(infoByGroupID2, m_CurrentEntrustLevel);
				if (infoByGroupID2.Count <= 0 || num5 <= 0)
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogErrorFormat("委托：{0} 配置错误 没有找到可用的道具", entrustEventPrototype.id);
					}
					return false;
				}
				num6 = infoByGroupID2[UnityEngine.Random.Range(0, infoByGroupID2.Count)].lootItemid;
			}
			m_ReadedBookCount[num6] = 0;
			m_WaitEntrustTargetItemId = num6;
			m_WaitEntrustRandomItemIdCount = num5;
			if (PlayerController.Instance.m_PlayerEntity.m_PlayerUsedItemCount.ContainsKey(num6))
			{
				m_ReadedBookCount[num6] = PlayerController.Instance.m_PlayerEntity.m_PlayerUsedItemCount[num6];
			}
			break;
		}
		case EntrustEventPrototype.EntrustEventType.EET_QingJiaoByLevel:
		case EntrustEventPrototype.EntrustEventType.EET_BiDouByLevel:
		case EntrustEventPrototype.EntrustEventType.EET_ZhiDianByLevel:
		{
			int num9 = 0;
			long num10 = 0L;
			if (entrustEventPrototype.eventAcceptAction.paramIntArr != null && entrustEventPrototype.eventAcceptAction.paramIntArr.Length != 0)
			{
				int[] paramIntArr3 = entrustEventPrototype.eventAcceptAction.paramIntArr;
				switch (paramIntArr3[0])
				{
				case 0:
					num10 = m_UnitEntity.guid;
					break;
				case 2:
					if (paramIntArr3.Length >= 2)
					{
						num10 = paramIntArr3[1];
					}
					break;
				}
			}
			if (num10 == 0L)
			{
				List<SpawnPointPrototype> entrustRandomNpcSpawnPointPrototypes2 = GetEntrustRandomNpcSpawnPointPrototypes(entrustEventPrototype);
				if (entrustRandomNpcSpawnPointPrototypes2.Count <= 0)
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogErrorFormat("委托：{0} 随机生成npc失败", entrustEventPrototype.id);
					}
					return false;
				}
				long num11 = RandomNpcManager.Instance.SingleRefresh(entrustRandomNpcSpawnPointPrototypes2[UnityEngine.Random.Range(0, entrustRandomNpcSpawnPointPrototypes2.Count)].id, needUpdateOnce: true);
				long guid3 = RandomNpcManager.Instance.GetNpcGuidListFirst(num11);
				if (!(WorldManager.Instance.GetEntity(guid3) is NpcEntity npcEntity3))
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogErrorFormat("委托：{0} 随机生成npc失败", entrustEventPrototype.id);
					}
					return false;
				}
				m_spawnPointId = num11;
				m_dynamicRefreshNpc = true;
				num10 = npcEntity3.guid;
			}
			if (!(WorldManager.Instance.GetEntity(num10) is NpcEntity npcEntity4))
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("委托：{0} npc:{1}不存在", entrustEventPrototype.id, num10);
				}
				return false;
			}
			if (entrustEventPrototype.eventType == 30)
			{
				npcEntity4.m_ForceQingJiao = true;
				m_QingJiaoSuccess = false;
			}
			else if (entrustEventPrototype.eventType == 31)
			{
				npcEntity4.m_ForceBiDou = true;
				m_BiDouSuccess = false;
			}
			else if (entrustEventPrototype.eventType == 32)
			{
				npcEntity4.m_ForceZhiDian = true;
				m_ZhiDianSuccess = false;
			}
			m_WaitEntrustTargetNpcId = npcEntity4.guid;
			break;
		}
		case EntrustEventPrototype.EntrustEventType.EET_NaQuWuPingByLevel:
		{
			int[] paramIntArr6 = entrustEventPrototype.eventAcceptAction.paramIntArr;
			if (paramIntArr6.Length < 5)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("委托：{0} 配置错误", entrustEventPrototype.id);
				}
				return false;
			}
			_ = paramIntArr6[0];
			int waitEntrustRandomItemIdCount = paramIntArr6[1];
			int waitEntrustGiveItemDialogId = paramIntArr6[2];
			long num19 = 0L;
			if (paramIntArr6.Length >= 4)
			{
				int num20 = paramIntArr6[3];
				if (WorldManager.Instance.GetEntity(num20) is NpcEntity npcEntity10)
				{
					num19 = npcEntity10.guid;
				}
			}
			NpcEntity npcEntity11 = null;
			if (num19 == 0L)
			{
				List<SpawnPointPrototype> entrustRandomNpcSpawnPointPrototypes3 = GetEntrustRandomNpcSpawnPointPrototypes(entrustEventPrototype);
				if (entrustRandomNpcSpawnPointPrototypes3.Count <= 0)
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogErrorFormat("委托：{0} 随机生成npc失败", entrustEventPrototype.id);
					}
					return false;
				}
				long num21 = RandomNpcManager.Instance.SingleRefresh(entrustRandomNpcSpawnPointPrototypes3[UnityEngine.Random.Range(0, entrustRandomNpcSpawnPointPrototypes3.Count)].id, needUpdateOnce: true);
				long guid4 = RandomNpcManager.Instance.GetNpcGuidListFirst(num21);
				npcEntity11 = WorldManager.Instance.GetEntity(guid4) as NpcEntity;
				if (npcEntity11 == null)
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogErrorFormat("委托：{0} 随机生成npc失败", entrustEventPrototype.id);
					}
					return false;
				}
				m_spawnPointId = num21;
				m_dynamicRefreshNpc = true;
			}
			else
			{
				npcEntity11 = WorldManager.Instance.GetEntity(num19) as NpcEntity;
			}
			int num22 = paramIntArr6[0];
			int num23 = paramIntArr6[1];
			long num24 = paramIntArr6[4];
			if (num24 > 0)
			{
				m_WaitEntrustTargetNpcId = npcEntity11.guid;
				m_WaitEntrustTargetItemId = num24;
				m_WaitEntrustRandomItemIdCount = waitEntrustRandomItemIdCount;
				npcEntity11.m_EntrustManager.m_WaitEntrustFromNpcId = m_UnitEntity.guid;
				npcEntity11.m_EntrustManager.m_WaitEntrustGiveItemId = num24;
				npcEntity11.m_EntrustManager.m_WaitEntrustGiveItemCount = num23;
				npcEntity11.m_EntrustManager.m_WaitEntrustGiveItemDialogId = waitEntrustGiveItemDialogId;
				npcEntity11.m_itemStorage.CreateAndAddByItemId(num24, num23);
				break;
			}
			List<Loot_items> infoByGroupID4 = Loot_items.GetInfoByGroupID(num22);
			infoByGroupID4 = GetEntrustLevelLootItems(infoByGroupID4, m_CurrentEntrustLevel);
			if (infoByGroupID4.Count <= 0 || num23 <= 0)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("委托：{0} 配置错误 没有找到可用的道具", entrustEventPrototype.id);
				}
				return false;
			}
			num24 = infoByGroupID4[UnityEngine.Random.Range(0, infoByGroupID4.Count)].lootItemid;
			m_WaitEntrustTargetNpcId = npcEntity11.guid;
			m_WaitEntrustTargetItemId = num24;
			m_WaitEntrustRandomItemIdCount = waitEntrustRandomItemIdCount;
			npcEntity11.m_EntrustManager.m_WaitEntrustFromNpcId = m_UnitEntity.guid;
			npcEntity11.m_EntrustManager.m_WaitEntrustGiveItemId = num24;
			npcEntity11.m_EntrustManager.m_WaitEntrustGiveItemCount = num23;
			npcEntity11.m_EntrustManager.m_WaitEntrustGiveItemDialogId = waitEntrustGiveItemDialogId;
			npcEntity11.m_itemStorage.CreateAndAddByItemId(num24, num23);
			break;
		}
		case EntrustEventPrototype.EntrustEventType.EET_ZhiZuoItemToNpc:
		{
			int[] paramIntArr4 = entrustEventPrototype.eventAcceptAction.paramIntArr;
			if (paramIntArr4.Length < 5)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("委托：{0} 配置错误", entrustEventPrototype.id);
				}
				return false;
			}
			_ = paramIntArr4[0];
			_ = paramIntArr4[1];
			int waitEntrustRemoveItemId_HaveDialogId = paramIntArr4[2];
			int waitEntrustRemoveItemId_HaveNotDialogId = 0;
			long num12 = 0L;
			num12 = m_UnitEntity.guid;
			if (paramIntArr4.Length >= 4)
			{
				int num13 = paramIntArr4[3];
				if (WorldManager.Instance.GetEntity(num13) is NpcEntity npcEntity5)
				{
					num12 = npcEntity5.guid;
				}
			}
			if (!(WorldManager.Instance.GetEntity(num12) is NpcEntity npcEntity6))
			{
				return false;
			}
			int num14 = paramIntArr4[0];
			int num15 = paramIntArr4[1];
			long num16 = 0L;
			if (paramIntArr4.Length >= 5)
			{
				num16 = paramIntArr4[4];
			}
			if (num16 > 0)
			{
				m_WaitEntrustTargetItemId = num16;
				m_WaitEntrustTargetNpcId = npcEntity6.guid;
				m_WaitPlayerZhiZuoItemId = num16;
				npcEntity6.m_EntrustManager.m_WaitEntrustFromNpcId = m_UnitEntity.guid;
				npcEntity6.m_EntrustManager.m_WaitEntrustRemoveItemId = num16;
				npcEntity6.m_EntrustManager.m_WaitEntrustRemoveItemCount = num15;
				npcEntity6.m_EntrustManager.m_WaitEntrustRemoveItemId_HaveDialogId = waitEntrustRemoveItemId_HaveDialogId;
				npcEntity6.m_EntrustManager.m_WaitEntrustRemoveItemId_HaveNotDialogId = waitEntrustRemoveItemId_HaveNotDialogId;
				break;
			}
			List<Loot_items> infoByGroupID3 = Loot_items.GetInfoByGroupID(num14);
			infoByGroupID3 = GetEntrustLevelLootItems(infoByGroupID3, m_CurrentEntrustLevel);
			if (infoByGroupID3.Count <= 0 || num15 <= 0)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("委托：{0} 配置错误 没有找到可用的道具", entrustEventPrototype.id);
				}
				return false;
			}
			num16 = infoByGroupID3[UnityEngine.Random.Range(0, infoByGroupID3.Count)].lootItemid;
			m_WaitEntrustTargetNpcId = npcEntity6.guid;
			m_WaitEntrustTargetItemId = num16;
			m_WaitPlayerZhiZuoItemId = num16;
			npcEntity6.m_EntrustManager.m_WaitEntrustFromNpcId = m_UnitEntity.guid;
			npcEntity6.m_EntrustManager.m_WaitEntrustFromNpcId = m_UnitEntity.guid;
			npcEntity6.m_EntrustManager.m_WaitEntrustRemoveItemId = num16;
			npcEntity6.m_EntrustManager.m_WaitEntrustRemoveItemCount = num15;
			npcEntity6.m_EntrustManager.m_WaitEntrustRemoveItemId_HaveDialogId = waitEntrustRemoveItemId_HaveDialogId;
			npcEntity6.m_EntrustManager.m_WaitEntrustRemoveItemId_HaveNotDialogId = waitEntrustRemoveItemId_HaveNotDialogId;
			break;
		}
		case EntrustEventPrototype.EntrustEventType.EET_UseItems:
		{
			string[] array = entrustEventPrototype.eventAcceptAction.paramStr.Split("&");
			if (array.Length == 0)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("委托：{0} 配置错误", entrustEventPrototype.id);
				}
				return false;
			}
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				string[] array3 = array2[i].Split("|");
				if (array3.Length < 2 || !int.TryParse(array3[0], out var result) || !int.TryParse(array3[1], out var result2))
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogErrorFormat("委托：{0} 配置错误", entrustEventPrototype.id);
					}
					m_WaitPlayerUseItemIds.Clear();
					m_WaitPlayerUseItemsCount.Clear();
					m_WaitPlayerUsedItemsCount.Clear();
					return false;
				}
				m_WaitPlayerUseItemIds.Add(result);
				m_WaitPlayerUseItemsCount[result] = result2;
			}
			m_WaitEntrustTargetNpcId = m_UnitEntity.guid;
			m_WaitEntrustTargetItemId = m_WaitPlayerUseItemIds.FirstOrDefault();
			m_WaitEntrustRandomItemIdCount = m_WaitPlayerUseItemsCount.FirstOrDefault().Value;
			break;
		}
		}
		return true;
	}

	private void DoAcceptEntrustAction(EntrustEventPrototype entrustEventPrototype)
	{
		ZhuiZong = true;
		if (Tools.IsStrAvailable(entrustEventPrototype.acceptAddItems))
		{
			AddItems(entrustEventPrototype.acceptAddItems);
		}
		if (entrustEventPrototype.acceptScript > 0)
		{
			AutomatScriptManager.Instance.ExeScript((uint)entrustEventPrototype.acceptScript, m_UnitEntity, AutomatScript.ScriptType.ST_DIALOG);
		}
		DoEventAcceptAction(entrustEventPrototype);
		SetCurrentEntrustEvent(entrustEventPrototype.id);
		Singleton<EntrustGlobalManager>.Instance.AddEntrust(this);
		Singleton<EntrustGlobalManager>.Instance.AcceptEntrust(this);
		DoFlagAction(entrustEventPrototype);
	}

	private void DoEventAcceptAction(EntrustEventPrototype entrustEventPrototype)
	{
		switch ((EntrustEventPrototype.EntrustEventType)entrustEventPrototype.eventType)
		{
		case EntrustEventPrototype.EntrustEventType.EET_Qingjiao:
		case EntrustEventPrototype.EntrustEventType.EET_Qingjiao2:
		{
			int[] paramIntArr = entrustEventPrototype.eventAcceptAction.paramIntArr;
			int num = (m_WaitEntrustKillNpcOriginSwapointId = paramIntArr[UnityEngine.Random.Range(0, paramIntArr.Length)]);
			m_WaitEntrustKillNpcSwapointId = RandomNpcManager.Instance.SingleRefresh(num, needUpdateOnce: true);
			List<SpawnPointChild> npcGuidListRef = RandomNpcManager.Instance.GetNpcGuidListRef(m_WaitEntrustKillNpcSwapointId);
			m_WaitEntrustKillNpcSwapointIdCount = npcGuidListRef?.Count ?? 0;
			if (m_WaitEntrustKillNpcSwapointId == -1 && Debuger.EnableLog)
			{
				Debuger.LogError("生成目标失败 " + m_WaitEntrustKillNpcSwapointId);
			}
			if (npcGuidListRef == null)
			{
				break;
			}
			{
				foreach (SpawnPointChild item in npcGuidListRef)
				{
					if (WorldManager.Instance.GetEntity(item.guid) is NpcEntity npcEntity && WorldManager.Instance.m_PlayerEntity != null)
					{
						if (entrustEventPrototype.eventType == 36)
						{
							npcEntity.InitRandomNpc(WorldManager.Instance.m_PlayerEntity.jingjieGangLevel);
							npcEntity.m_JingJieGraphMgr.ActiveByGangLevel();
						}
						npcEntity.m_NeedSave = true;
					}
				}
				break;
			}
		}
		case EntrustEventPrototype.EntrustEventType.EET_Battle:
		{
			int num6 = entrustEventPrototype.eventAcceptAction.paramIntArr[0];
			while (m_EntrustKilledNpc.Contains(num6))
			{
				m_EntrustKilledNpc.Remove(num6);
			}
			break;
		}
		case EntrustEventPrototype.EntrustEventType.EET_Qiecuo:
		{
			m_NeedQieCuoNpcId = m_UnitEntity.guid;
			m_QieCuoSuccess = false;
			m_QieCuoFinished = false;
			MPEventManager instance3 = MPEventManager.Instance;
			instance3.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance3.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
			MPEventManager instance4 = MPEventManager.Instance;
			instance4.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance4.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
			break;
		}
		case EntrustEventPrototype.EntrustEventType.EET_Gotopos:
			if (entrustEventPrototype.eventAcceptAction.targetPos != null)
			{
				string key = entrustEventPrototype.eventAcceptAction.targetPos.key;
				m_CanFiniseEntrustKeys.Remove(key);
				float x = entrustEventPrototype.eventAcceptAction.targetPos.x;
				float y = entrustEventPrototype.eventAcceptAction.targetPos.y;
				float z = entrustEventPrototype.eventAcceptAction.targetPos.z;
				GameObject target = new GameObject();
				m_TeXiaoId = (int)EffectManager.Instance.PlayEffect(null, "sfx_tongyong_lizi", target, follow: true);
				EffectManager.Instance.GetEffectProxy(m_TeXiaoId).gameObject.transform.position = new Vector3(x, y, z);
			}
			break;
		case EntrustEventPrototype.EntrustEventType.EET_UseLiveSkillTime:
		{
			int[] paramIntArr3 = entrustEventPrototype.eventAcceptAction.paramIntArr;
			int num5 = paramIntArr3[0];
			int waitLifeSkillUseAttritypeCount = paramIntArr3[1];
			if (!m_LifeSkillUseCount.ContainsKey(num5))
			{
				m_LifeSkillUseCount[num5] = 0;
			}
			m_WaitLifeSkillUseAttritype = num5;
			m_WaitLifeSkillUseAttritypeCount = waitLifeSkillUseAttritypeCount;
			break;
		}
		case EntrustEventPrototype.EntrustEventType.EET_RandomQuestion:
		{
			int[] paramIntArr2 = entrustEventPrototype.eventAcceptAction.paramIntArr;
			int groupid = paramIntArr2[0];
			int attritype = paramIntArr2[1];
			int failFinishDialog = paramIntArr2[2];
			string key2 = "randomQuestionGroupId-" + groupid + "-" + attritype;
			m_CanFiniseEntrustKeys.Remove(key2);
			Singleton<ArtistrySystem>.Instance.OpenArtistryPreach((AttriType)attritype, groupid, delegate(bool result)
			{
				m_RandomQuestResult = result;
				m_CanFiniseEntrustKeys.Add(key2);
				m_RandomQuestionFailFinishDialog = failFinishDialog;
			});
			break;
		}
		case EntrustEventPrototype.EntrustEventType.EET_KillDiDuiShiLi:
		{
			string[] array = entrustEventPrototype.eventAcceptAction.paramStr.Split("|");
			int num3 = int.Parse(array[0]);
			int num4 = int.Parse(array[1]);
			List<long> list = new List<long>();
			switch (num3)
			{
			case 0:
			{
				if (!MenPai.mTemplateList.TryGetValue(m_UnitEntity.sectid, out var value))
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogWarningFormat("npcid：{0} sectid：{1} 获取不到门派", m_UnitEntity.protoGuid, m_UnitEntity.sectid);
					}
					break;
				}
				if (string.IsNullOrEmpty(value.didui))
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogWarningFormat("sectid：{0} 该门派没有敌对势力", m_UnitEntity.sectid);
					}
					break;
				}
				list = Singleton<SectSystem>.Instance.GetEnemySectMember(m_UnitEntity.guid);
				goto default;
			}
			case 1:
				foreach (int item2 in (from e in array[2].Split('&')
					select int.Parse(e)).ToList())
				{
					_ = item2;
					foreach (long item3 in Singleton<SectSystem>.Instance.GetSectMember(Singleton<SectSystem>.Instance.GetEntitySectID(m_UnitEntity.guid)))
					{
						if (!list.Contains(item3))
						{
							list.Add(item3);
						}
					}
				}
				goto default;
			default:
			{
				foreach (long item4 in list)
				{
					if (WorldManager.Instance.GetEntity(item4) is NpcEntity npcEntity2)
					{
						npcEntity2.SetCanBeWin();
					}
				}
				if (list.Count < num4 && Debuger.EnableLog)
				{
					Debuger.LogWarningFormat("sectid：{0} 该门派敌对势力npc不够 {1} 个，目前只有 {2} 个", m_UnitEntity.sectid, num4, list.Count);
				}
				m_EntrustKillDiDuiNpc.Clear();
				m_EntrustChangedDiDuiNpc.Clear();
				m_EntrustChangedDiDuiNpc.AddRange(list);
				MPEventManager instance = MPEventManager.Instance;
				instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
				MPEventManager instance2 = MPEventManager.Instance;
				instance2.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance2.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
				break;
			}
			}
			break;
		}
		case EntrustEventPrototype.EntrustEventType.EET_ChuandiWupingByLevel:
			if (m_WaitEntrustTargetItemId > 0 && m_WaitEntrustRandomItemIdCount > 0)
			{
				PlayerController.Instance.m_Entity.m_itemStorage.CreateAndAddByItemId(m_WaitEntrustTargetItemId, m_WaitEntrustRandomItemIdCount);
			}
			break;
		case EntrustEventPrototype.EntrustEventType.None:
		case EntrustEventPrototype.EntrustEventType.EET_ChuanhuaZhiding:
		case EntrustEventPrototype.EntrustEventType.EET_ChuanhuaChoudi:
		case EntrustEventPrototype.EntrustEventType.EET_ChuanhuaJieyuan:
		case EntrustEventPrototype.EntrustEventType.EET_ChuandiWuping:
		case EntrustEventPrototype.EntrustEventType.EET_ChuandiWupingShuiji:
		case EntrustEventPrototype.EntrustEventType.EET_Diaochashijian:
		case EntrustEventPrototype.EntrustEventType.EET_HaveFixedItem:
		case EntrustEventPrototype.EntrustEventType.EET_HaveRandomItem:
		case EntrustEventPrototype.EntrustEventType.EET_ReadBook:
		case EntrustEventPrototype.EntrustEventType.EET_XianruPingjin:
		case EntrustEventPrototype.EntrustEventType.EET_Shoushang:
		case EntrustEventPrototype.EntrustEventType.EET_Wupingzhaoqie:
		case EntrustEventPrototype.EntrustEventType.EET_ZhaodaoZuisha:
		case EntrustEventPrototype.EntrustEventType.EET_WuxueJingjieTisheng:
		case EntrustEventPrototype.EntrustEventType.EET_HaveLootItemGroupItem:
		case EntrustEventPrototype.EntrustEventType.EET_KillDiDuiShiLi2:
		case EntrustEventPrototype.EntrustEventType.EET_ChuanHuaSuiJiNPCByLevel:
		case EntrustEventPrototype.EntrustEventType.EET_HaveRandomItemByLevel:
		case EntrustEventPrototype.EntrustEventType.EET_JiShaRandomNpcByLevel:
		case EntrustEventPrototype.EntrustEventType.EET_QieCuoRandomNpcByLevel:
		case EntrustEventPrototype.EntrustEventType.EET_ReadRandomBookByLevel:
		case EntrustEventPrototype.EntrustEventType.EET_QingJiaoByLevel:
		case EntrustEventPrototype.EntrustEventType.EET_BiDouByLevel:
		case EntrustEventPrototype.EntrustEventType.EET_ZhiDianByLevel:
		case EntrustEventPrototype.EntrustEventType.EET_NaQuWuPingByLevel:
		case EntrustEventPrototype.EntrustEventType.EET_ZhiZuoItemToNpc:
		case EntrustEventPrototype.EntrustEventType.EET_UseItems:
		case EntrustEventPrototype.EntrustEventType.EET_COUNT:
			break;
		}
	}

	private void GenerateRewardItems(EntrustEventPrototype entrustEventPrototype)
	{
		string[] array;
		if (!string.IsNullOrEmpty(entrustEventPrototype.finishAddItems))
		{
			array = entrustEventPrototype.finishAddItems.Split("&");
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split("|");
				if (array2.Length != 2)
				{
					continue;
				}
				int num = int.Parse(array2[0]);
				int num2 = int.Parse(array2[1]);
				if (num2 > 0)
				{
					ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(num);
					if (itemPrototype != null)
					{
						Item item = new Item();
						item.Create(itemPrototype);
						item.SetOverlap(num2);
						m_RewardItems.Add(item);
					}
				}
				else
				{
					_ = 0;
				}
			}
		}
		if (entrustEventPrototype.rewardId > 0)
		{
			foreach (Loot_items item3 in LootMgr.Instance.GetLootItemListByGroupId(entrustEventPrototype.rewardId))
			{
				sbyte loottype = item3.loottype;
				if (loottype == 0)
				{
					int num3 = UnityEngine.Random.Range(item3.countMin, item3.countMax + 1);
					if (num3 > 0)
					{
						ItemPrototype itemPrototype2 = ItemPrototype.GetItemPrototype(item3.lootItemid);
						if (itemPrototype2 != null)
						{
							Item item2 = new Item();
							item2.Create(itemPrototype2);
							item2.SetOverlap(num3);
							m_RewardItems.Add(item2);
						}
					}
				}
				else
				{
					if (!m_RewardAttris.ContainsKey(loottype))
					{
						m_RewardAttris[loottype] = 0;
					}
					int num4 = UnityEngine.Random.Range(item3.countMin, item3.countMax + 1);
					m_RewardAttris[loottype] += num4;
				}
			}
		}
		if (!Tools.IsStrAvailable(entrustEventPrototype.finishAddAttri))
		{
			return;
		}
		array = entrustEventPrototype.finishAddAttri.Split("&");
		for (int i = 0; i < array.Length; i++)
		{
			string[] array3 = array[i].Split("|");
			if (array3.Length >= 2 && int.TryParse(array3[0], out var result) && int.TryParse(array3[1], out var result2))
			{
				if (!m_RewardAttris.ContainsKey(result))
				{
					m_RewardAttris[result] = 0;
				}
				m_RewardAttris[result] += result2;
			}
		}
	}

	private void GenerateRewardItems2(EntrustEventPrototype entrustEventPrototype)
	{
		if (m_CurrentEntrustLevel <= 0 || string.IsNullOrEmpty(entrustEventPrototype.rewardId2))
		{
			return;
		}
		string[] array = entrustEventPrototype.rewardId2.Split("&");
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split("|");
			if (array2.Length < 2)
			{
				continue;
			}
			int num = int.Parse(array2[0]);
			int num2 = int.Parse(array2[1]);
			List<Loot_items> infoByGroupID = Loot_items.GetInfoByGroupID(num);
			int currentEntrustLevel = m_CurrentEntrustLevel;
			float num3 = 0.2f;
			int attriResult = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.BuYeJingPoint);
			float stuntEffectValue = WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.WeiTuoXuanShangGaoJiItem, attriResult);
			if (UnityEngine.Random.Range(0f, 1f) < num3 + stuntEffectValue)
			{
				_ = WorldManager.Instance.m_PlayerEntity.jingjieGangLevel;
				currentEntrustLevel++;
				if (currentEntrustLevel > 7)
				{
					currentEntrustLevel = m_CurrentEntrustLevel;
				}
			}
			infoByGroupID = GetEntrustLevelLootItems(infoByGroupID, m_CurrentEntrustLevel);
			if (infoByGroupID.Count <= 0 || num2 <= 0)
			{
				continue;
			}
			for (int j = 0; j < num2; j++)
			{
				if (infoByGroupID.Count <= 0)
				{
					continue;
				}
				Loot_items loot_items = infoByGroupID[UnityEngine.Random.Range(0, infoByGroupID.Count)];
				infoByGroupID.Remove(loot_items);
				sbyte loottype = loot_items.loottype;
				if (loottype == 0)
				{
					int num4 = UnityEngine.Random.Range(loot_items.countMin, loot_items.countMax + 1);
					if (num4 > 0)
					{
						ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(loot_items.lootItemid);
						if (itemPrototype != null)
						{
							Item item = new Item();
							item.Create(itemPrototype);
							item.SetOverlap(num4);
							m_RewardItems.Add(item);
						}
					}
				}
				else
				{
					if (!m_RewardAttris.ContainsKey(loottype))
					{
						m_RewardAttris[loottype] = 0;
					}
					int num5 = UnityEngine.Random.Range(loot_items.countMin, loot_items.countMax + 1);
					m_RewardAttris[loottype] += num5;
				}
			}
		}
	}

	private int GenerateEntrustLevel()
	{
		int num = WorldManager.Instance.m_PlayerEntity.jingjieGangLevel;
		if (UnityEngine.Random.Range(0f, 1f) >= 0.8f)
		{
			num++;
		}
		if (num >= 13)
		{
			num = 13;
		}
		int num2 = num / 2 + 1;
		int playerToNpcHaoGanLevel = GetPlayerToNpcHaoGanLevel();
		if (!m_HaoGanLevelsDic[playerToNpcHaoGanLevel].Contains(num2))
		{
			num2--;
			if (num2 <= 1)
			{
				num2 = 1;
			}
		}
		return num2;
	}

	private int GetPlayerToNpcHaoGanLevel()
	{
		int haoganValue = RelationShipManager.Instance.GetHaoganValue(PlayerController.Instance.guid, m_UnitEntity.guid);
		int result = 5;
		if (haoganValue < 100)
		{
			result = 5;
		}
		if (haoganValue < 75)
		{
			result = 4;
		}
		if (haoganValue < 50)
		{
			result = 3;
		}
		if (haoganValue < 25)
		{
			result = 2;
		}
		if (haoganValue == 0)
		{
			result = 1;
		}
		if (haoganValue < 0)
		{
			result = 2;
		}
		if (haoganValue < -25)
		{
			result = 3;
		}
		if (haoganValue < -50)
		{
			result = 4;
		}
		if (haoganValue < -75)
		{
			result = 5;
		}
		return result;
	}

	public static List<Loot_items> GetEntrustLevelLootItems(List<Loot_items> lootItemsList, int entrustLevel)
	{
		List<Loot_items> list = new List<Loot_items>();
		list = lootItemsList.Where(delegate(Loot_items e)
		{
			if (e.loottype == 2)
			{
				return true;
			}
			ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(e.lootItemid);
			return (itemPrototype != null && (BaseProbability.IsInValue(itemPrototype.levelPro, entrustLevel) || e.lootlevel == entrustLevel)) ? true : false;
		}).ToList();
		if (list.Count <= 0)
		{
			for (int num = entrustLevel; num >= 0; num--)
			{
				int level = num;
				list = lootItemsList.Where(delegate(Loot_items e)
				{
					ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(e.lootItemid);
					return (itemPrototype != null && (BaseProbability.IsInValue(itemPrototype.levelPro, level) || e.lootlevel == level)) ? true : false;
				}).ToList();
				if (list.Count > 0)
				{
					return list;
				}
			}
			for (int num2 = entrustLevel; num2 <= 10; num2++)
			{
				int level2 = num2;
				list = lootItemsList.Where(delegate(Loot_items e)
				{
					ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(e.lootItemid);
					return (itemPrototype != null && (BaseProbability.IsInValue(itemPrototype.levelPro, level2) || e.lootlevel == level2)) ? true : false;
				}).ToList();
				if (list.Count > 0)
				{
					return list;
				}
			}
		}
		return list;
	}

	public void ForceFinishEntrustDoNothing()
	{
		EntrustEventPrototype entrustEventPrototype = EntrustEventPrototype.mTemplateList[m_CurrentEntrustEventId];
		SetCurrentEntrustEvent(0L);
		try
		{
			WorldManager.Instance.m_PlayerEntity.m_StuntManager.OnEntrustFinish();
			DoFlagAction(entrustEventPrototype);
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public void FinishEntrust(long entrustEventPrototypeId)
	{
		EntrustEventPrototype entrustEventPrototype = EntrustEventPrototype.mTemplateList[entrustEventPrototypeId];
		m_LastEntrustFinisedTime = PlayerQuest.mainQuestTimeSecond;
		if (entrustEventPrototype.isLoop == 1)
		{
			m_LoopEventFinishedTime[entrustEventPrototype.id] = float.Parse(m_LastEntrustFinisedTime.ToString("F1"));
		}
		if (m_CurrentEntrustEvent != null && m_CurrentEntrustEvent.eventFinishDialog > 0)
		{
			DoFinisedEntrustDialog(entrustEventPrototype);
		}
		else
		{
			DoFinisedEntrustAction(entrustEventPrototype);
		}
	}

	private void DoFinisedEntrustDialog(EntrustEventPrototype entrustEventPrototype)
	{
		int num = m_CurrentEntrustEvent.eventFinishDialog;
		if (entrustEventPrototype.eventType == 15 && m_RandomQuestionFailFinishDialog > 0 && !m_RandomQuestResult)
		{
			num = m_RandomQuestionFailFinishDialog;
		}
		SetCurrentNpcAiScriptRun(run: false);
		NpcChatView npcChatView = MainUILayer.Instance.FindOrElsePushForm("NpcChatView") as NpcChatView;
		npcChatView.SetReplaceParams(m_WaitEntrustTargetNpcId, GetDialogItemId(), GetDialogItemCount());
		SetEntrustChatViewReplaceParam(npcChatView, entrustEventPrototype);
		npcChatView.ShowNpcTalk(num, m_UnitEntity.guid, showInteract: false, useNpcName: true);
		npcChatView.OnDialogClose = delegate
		{
			DoFinisedEntrustAction(entrustEventPrototype);
			SetCurrentNpcAiScriptRun(run: true);
		};
	}

	private void DoFinisedEntrustAction(EntrustEventPrototype entrustEventPrototype)
	{
		if (Tools.IsStrAvailable(entrustEventPrototype.finishAddItems))
		{
			AddItems(entrustEventPrototype.finishAddItems, isfinished: true);
		}
		if (entrustEventPrototype.rewardId > 0 || !string.IsNullOrEmpty(entrustEventPrototype.rewardId2) || m_RewardAttris.Count > 0 || m_RewardItems.Count > 0)
		{
			DoEntrustReward(entrustEventPrototype);
		}
		if (entrustEventPrototype.finishScript > 0)
		{
			AutomatScriptManager.Instance.ExeScript((uint)entrustEventPrototype.finishScript, m_UnitEntity, AutomatScript.ScriptType.ST_DIALOG);
		}
		int num = m_CurrentEntrustLevel - 1;
		if (num < 0)
		{
			num = 0;
		}
		else if (num >= m_EntrustFinishAddQingFen.Count)
		{
			num = m_EntrustFinishAddQingFen.Count - 1;
		}
		int num2 = m_EntrustFinishAddHaoGan[num];
		num2 += (int)WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.WeiTuoHaoGanZengJia, num2);
		RelationShipManager.Instance.ModifyHaoganValue(WorldManager.Instance.m_PlayerEntity.guid, m_UnitEntity.guid, num2);
		RelationShipManager.Instance.ModifyQingFenValue(m_UnitEntity.guid, m_EntrustFinishAddQingFen[num]);
		if (m_CurrentEntrustEvent.flag > 0 && 1 << m_CurrentEntrustEvent.flag == 4)
		{
			int pingJingAttritype = m_UnitEntity.GetPingJingAttritype();
			if (pingJingAttritype != -1)
			{
				m_UnitEntity.TuPoPingJing(pingJingAttritype);
			}
		}
		if (m_CurrentEntrustEvent.flag > 0 && 1 << m_CurrentEntrustEvent.flag == 8)
		{
			try
			{
				Singleton<MenPaiManager>.Instance.NpcMenPaiShenFenLevelUp(WorldManager.Instance.m_PlayerEntity.guid);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		}
		Singleton<EntrustGlobalManager>.Instance.RemoveEntrust(this);
		Singleton<EntrustGlobalManager>.Instance.FinishEntrust(this);
		DoEventFinisedAction(entrustEventPrototype);
		if (entrustEventPrototype.isLoop == 0)
		{
			m_FinisedFixedEntrustIds.Add(m_CurrentEntrustEventId);
		}
		m_EventFinishedTimeByAreaEvent[entrustEventPrototype.id] = float.Parse(PlayerQuest.mainQuestTimeSecond.ToString("F1"));
		SetCurrentEntrustEvent(0L);
		CommonTipView obj = HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView;
		obj.PopTiShiMsg(string.Format(LocalString.completetask, m_UnitEntity.GetNpcName()));
		HintUILayer.Instance.PopGetItemMsg(string.Format(LocalString.completetask, m_UnitEntity.GetNpcName()));
		obj.ShowQuestTip(0, string.Format(LocalString.weituo, m_UnitEntity.GetNpcName()));
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.DaoDe, 5);
		try
		{
			WorldManager.Instance.m_PlayerEntity.m_StuntManager.OnEntrustFinish();
			if (m_VirtualEvent != null)
			{
				Singleton<VirtualEventManager>.Instance.FinishVirtualEvent(m_VirtualEvent, mbFinishByTime: false);
				m_VirtualEvent = null;
			}
			DoFlagAction(entrustEventPrototype);
		}
		catch (Exception exception2)
		{
			Debug.LogException(exception2);
		}
		try
		{
			CheckGuDingAndRefreshEntrust();
		}
		catch (Exception exception3)
		{
			Debug.LogException(exception3);
		}
		MenPaiView.Instance?.RefreshEntrustPanel();
	}

	private void DoEntrustReward(EntrustEventPrototype entrustEventPrototype)
	{
		bool flag = false;
		if (entrustEventPrototype.eventType == 15)
		{
			if (m_RandomQuestResult)
			{
				flag = true;
			}
		}
		else
		{
			flag = true;
		}
		if (!flag)
		{
			return;
		}
		foreach (KeyValuePair<int, int> rewardAttri in m_RewardAttris)
		{
			int key = rewardAttri.Key;
			int value = rewardAttri.Value;
			if (value != 0)
			{
				WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField((AttriType)key, value);
			}
		}
		foreach (Item rewardItem in m_RewardItems)
		{
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(rewardItem.m_pProtoId, rewardItem.GetOverlap(), mbPopMsgBox: true, rewardItem.weaponWeiLi, rewardItem.m_Quality);
		}
	}

	private void DoEventFinisedAction(EntrustEventPrototype entrustEventPrototype)
	{
		switch ((EntrustEventPrototype.EntrustEventType)entrustEventPrototype.eventType)
		{
		case EntrustEventPrototype.EntrustEventType.EET_ChuanhuaZhiding:
		case EntrustEventPrototype.EntrustEventType.EET_ChuanhuaChoudi:
		case EntrustEventPrototype.EntrustEventType.EET_ChuanhuaJieyuan:
		{
			int[] paramIntArr = entrustEventPrototype.eventAcceptAction.paramIntArr;
			int num = paramIntArr[0];
			_ = paramIntArr[1];
			switch (num)
			{
			case 0:
				_ = paramIntArr[2];
				if (WorldManager.Instance.GetEntity(m_WaitEntrustTargetNpcId) is NpcEntity npcEntity3)
				{
					npcEntity3.m_EntrustManager.m_ChatDialogIds.Clear();
					if (m_dynamicRefreshNpc)
					{
						WorldManager.Instance.RemoveEntity(m_WaitEntrustTargetNpcId);
						RandomNpcManager.Instance.RemoveSpawnPointEntityOnEmpty(m_spawnPointId);
						m_dynamicRefreshNpc = false;
					}
					m_WaitEntrustTargetNpcId = 0L;
				}
				break;
			case 1:
			case 2:
				(WorldManager.Instance.GetEntity(m_WaitEntrustTargetNpcId) as NpcEntity).m_EntrustManager.m_ChatDialogIds.Clear();
				m_WaitEntrustTargetNpcId = 0L;
				break;
			}
			break;
		}
		case EntrustEventPrototype.EntrustEventType.EET_ChuandiWuping:
		case EntrustEventPrototype.EntrustEventType.EET_ChuandiWupingShuiji:
		case EntrustEventPrototype.EntrustEventType.EET_ChuandiWupingByLevel:
		{
			NpcEntity npcEntity9 = WorldManager.Instance.GetEntity(m_WaitEntrustTargetNpcId) as NpcEntity;
			m_GetItemIds.Clear();
			m_WaitEntrustTargetNpcId = 0L;
			m_WaitEntrustTargetItemId = 0L;
			m_WaitEntrustRandomItemIdCount = 0;
			if (npcEntity9 != null)
			{
				npcEntity9.m_EntrustManager.m_WaitEntrustFromNpcId = 0L;
				npcEntity9.m_EntrustManager.m_WaitEntrustRemoveItemId = 0L;
				npcEntity9.m_EntrustManager.m_WaitEntrustRemoveItemCount = 0;
				npcEntity9.m_EntrustManager.m_WaitEntrustRemoveItemId_HaveDialogId = 0;
				npcEntity9.m_EntrustManager.m_WaitEntrustRemoveItemId_HaveNotDialogId = 0;
				if (m_dynamicRefreshNpc)
				{
					WorldManager.Instance.RemoveEntity(npcEntity9.guid);
					RandomNpcManager.Instance.RemoveSpawnPointEntityOnEmpty(m_spawnPointId);
					m_dynamicRefreshNpc = false;
				}
			}
			break;
		}
		case EntrustEventPrototype.EntrustEventType.EET_Qingjiao:
		case EntrustEventPrototype.EntrustEventType.EET_Qingjiao2:
			RandomNpcManager.Instance.RemoveSpawnPointEntity(m_WaitEntrustKillNpcSwapointId);
			m_WaitEntrustKillNpcOriginSwapointId = 0;
			m_WaitEntrustKillNpcSwapointId = 0L;
			m_WaitEntrustKillNpcSwapointIdCount = 0;
			break;
		case EntrustEventPrototype.EntrustEventType.EET_Battle:
		{
			int num5 = entrustEventPrototype.eventAcceptAction.paramIntArr[0];
			while (m_EntrustKilledNpc.Contains(num5))
			{
				m_EntrustKilledNpc.Remove(num5);
			}
			break;
		}
		case EntrustEventPrototype.EntrustEventType.EET_Qiecuo:
		{
			m_NeedQieCuoNpcId = 0L;
			m_QieCuoSuccess = false;
			m_QieCuoFinished = false;
			MPEventManager instance2 = MPEventManager.Instance;
			instance2.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance2.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
			break;
		}
		case EntrustEventPrototype.EntrustEventType.EET_Gotopos:
			if (m_CurrentEntrustEvent.eventAcceptAction.targetPos != null)
			{
				if (m_CanFiniseEntrustKeys.Contains(m_CurrentEntrustEvent.eventAcceptAction.targetPos.key))
				{
					m_CanFiniseEntrustKeys.Remove(m_CurrentEntrustEvent.eventAcceptAction.targetPos.key);
				}
				if (m_TeXiaoId > 0)
				{
					EffectManager.Instance.RemoveEffect(m_TeXiaoId);
					m_TeXiaoId = 0;
				}
			}
			break;
		case EntrustEventPrototype.EntrustEventType.EET_UseLiveSkillTime:
		{
			int[] paramIntArr4 = entrustEventPrototype.eventAcceptAction.paramIntArr;
			int num6 = paramIntArr4[0];
			_ = paramIntArr4[1];
			if (m_LifeSkillUseCount.ContainsKey(num6) && !Singleton<EntrustGlobalManager>.Instance.CheckSameTypeEntrust(num6))
			{
				m_LifeSkillUseCount.Remove(num6);
			}
			m_WaitLifeSkillUseAttritype = 0;
			m_WaitLifeSkillUseAttritypeCount = 0;
			break;
		}
		case EntrustEventPrototype.EntrustEventType.EET_HaveFixedItem:
		{
			int amount2 = entrustEventPrototype.eventAcceptAction.paramIntArr[1];
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(m_WaitEntrustRandomItemId, amount2);
			m_WaitEntrustRandomItemId = 0L;
			break;
		}
		case EntrustEventPrototype.EntrustEventType.EET_HaveRandomItem:
		{
			int amount3 = entrustEventPrototype.eventAcceptAction.paramIntArr[0];
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(m_WaitEntrustRandomItemId, amount3);
			m_WaitEntrustRandomItemId = 0L;
			break;
		}
		case EntrustEventPrototype.EntrustEventType.EET_RandomQuestion:
		{
			int[] paramIntArr3 = entrustEventPrototype.eventAcceptAction.paramIntArr;
			int num3 = paramIntArr3[0];
			int num4 = paramIntArr3[1];
			string item = "randomQuestionGroupId-" + num3 + "-" + num4;
			m_RandomQuestResult = false;
			m_RandomQuestionFailFinishDialog = 0;
			if (m_CanFiniseEntrustKeys.Contains(item))
			{
				m_CanFiniseEntrustKeys.Remove(item);
			}
			break;
		}
		case EntrustEventPrototype.EntrustEventType.EET_Shoushang:
		{
			int[] paramIntArr2 = entrustEventPrototype.eventAcceptAction.paramIntArr;
			int num2 = paramIntArr2[0];
			int amount = paramIntArr2[1];
			if (m_UnitEntity.m_itemStorage.CheckCanCreateAndAddByItemId(num2, amount))
			{
				m_UnitEntity.m_itemStorage.CreateAndAddByItemId(num2, amount);
			}
			break;
		}
		case EntrustEventPrototype.EntrustEventType.EET_KillDiDuiShiLi:
		{
			MPEventManager instance3 = MPEventManager.Instance;
			instance3.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance3.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
			foreach (long item2 in m_EntrustChangedDiDuiNpc)
			{
				if (WorldManager.Instance.GetEntity(item2) is NpcEntity npcEntity5)
				{
					npcEntity5.SetNpcCantBeAttack();
				}
			}
			m_EntrustChangedDiDuiNpc.Clear();
			break;
		}
		case EntrustEventPrototype.EntrustEventType.EET_KillDiDuiShiLi2:
		{
			MPEventManager instance = MPEventManager.Instance;
			instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
			foreach (long item3 in m_EntrustChangedDiDuiNpc)
			{
				if (WorldManager.Instance.GetEntity(item3) is NpcEntity npcEntity2)
				{
					npcEntity2.SetNpcCantBeAttack();
				}
			}
			m_EntrustChangedDiDuiNpc.Clear();
			break;
		}
		case EntrustEventPrototype.EntrustEventType.EET_ChuanHuaSuiJiNPCByLevel:
		{
			NpcEntity npcEntity8 = WorldManager.Instance.GetEntity(m_WaitEntrustTargetNpcId) as NpcEntity;
			m_ChatDialogIds.Clear();
			m_WaitEntrustTargetNpcId = 0L;
			m_WaitEntrustTargetDialogId = 0;
			if (npcEntity8 != null)
			{
				npcEntity8.m_EntrustManager.m_WaitEntrustDialogId = 0;
				npcEntity8.m_EntrustManager.m_WaitEntrustFromNpcId = 0L;
				if (m_dynamicRefreshNpc)
				{
					WorldManager.Instance.RemoveEntity(npcEntity8.guid);
					RandomNpcManager.Instance.RemoveSpawnPointEntityOnEmpty(m_spawnPointId);
					m_dynamicRefreshNpc = false;
				}
			}
			break;
		}
		case EntrustEventPrototype.EntrustEventType.EET_HaveRandomItemByLevel:
		{
			int amount4 = entrustEventPrototype.eventAcceptAction.paramIntArr[1];
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(m_WaitEntrustRandomItemId, amount4);
			m_WaitEntrustRandomItemId = 0L;
			m_WaitEntrustRandomItemIdCount = 0;
			break;
		}
		case EntrustEventPrototype.EntrustEventType.EET_JiShaRandomNpcByLevel:
			if (WorldManager.Instance.GetEntity(m_WaitEntrustTargetNpcId) is NpcEntity npcEntity7)
			{
				npcEntity7.m_MastCanJueDou = false;
				if (m_dynamicRefreshNpc)
				{
					WorldManager.Instance.RemoveEntity(npcEntity7.guid);
					RandomNpcManager.Instance.RemoveSpawnPointEntityOnEmpty(m_spawnPointId);
					m_dynamicRefreshNpc = false;
				}
			}
			while (m_EntrustKilledNpc.Contains(m_WaitEntrustTargetNpcId))
			{
				m_EntrustKilledNpc.Remove(m_WaitEntrustTargetNpcId);
			}
			break;
		case EntrustEventPrototype.EntrustEventType.EET_QieCuoRandomNpcByLevel:
			if (WorldManager.Instance.GetEntity(m_WaitEntrustTargetNpcId) is NpcEntity npcEntity6)
			{
				npcEntity6.m_MastCanQieCuo = false;
				if (m_dynamicRefreshNpc)
				{
					WorldManager.Instance.RemoveEntity(npcEntity6.guid);
					RandomNpcManager.Instance.RemoveSpawnPointEntityOnEmpty(m_spawnPointId);
					m_dynamicRefreshNpc = false;
				}
			}
			while (m_EntrustWinedNpc.Contains(m_WaitEntrustTargetNpcId))
			{
				m_EntrustWinedNpc.Remove(m_WaitEntrustTargetNpcId);
			}
			break;
		case EntrustEventPrototype.EntrustEventType.EET_ReadRandomBookByLevel:
			m_ReadedBookCount.Clear();
			m_WaitEntrustTargetItemId = 0L;
			m_WaitEntrustRandomItemIdCount = 0;
			break;
		case EntrustEventPrototype.EntrustEventType.EET_NaQuWuPingByLevel:
			if (WorldManager.Instance.GetEntity(m_WaitEntrustTargetNpcId) is NpcEntity npcEntity4)
			{
				npcEntity4.m_EntrustManager.m_WaitEntrustFromNpcId = 0L;
				npcEntity4.m_EntrustManager.m_WaitEntrustGiveItemId = 0L;
				npcEntity4.m_EntrustManager.m_WaitEntrustGiveItemCount = 0;
				npcEntity4.m_EntrustManager.m_WaitEntrustGiveItemDialogId = 0;
				if (m_dynamicRefreshNpc)
				{
					WorldManager.Instance.RemoveEntity(npcEntity4.guid);
					RandomNpcManager.Instance.RemoveSpawnPointEntityOnEmpty(m_spawnPointId);
					m_dynamicRefreshNpc = false;
				}
			}
			m_WaitEntrustTargetNpcId = 0L;
			m_WaitEntrustTargetItemId = 0L;
			m_WaitEntrustRandomItemIdCount = 0;
			m_GaveItemIdCount.Clear();
			break;
		case EntrustEventPrototype.EntrustEventType.EET_ZhiZuoItemToNpc:
			if (WorldManager.Instance.GetEntity(m_WaitEntrustTargetNpcId) is NpcEntity npcEntity)
			{
				npcEntity.m_EntrustManager.m_WaitEntrustFromNpcId = 0L;
				npcEntity.m_EntrustManager.m_WaitEntrustRemoveItemId = 0L;
				npcEntity.m_EntrustManager.m_WaitEntrustRemoveItemCount = 0;
				npcEntity.m_EntrustManager.m_WaitEntrustRemoveItemId_HaveDialogId = 0;
				npcEntity.m_EntrustManager.m_WaitEntrustRemoveItemId_HaveNotDialogId = 0;
				if (m_dynamicRefreshNpc)
				{
					WorldManager.Instance.RemoveEntity(npcEntity.guid);
					RandomNpcManager.Instance.RemoveSpawnPointEntityOnEmpty(m_spawnPointId);
					m_dynamicRefreshNpc = false;
				}
			}
			m_WaitEntrustTargetNpcId = 0L;
			m_WaitEntrustTargetItemId = 0L;
			m_WaitPlayerZhiZuoItemId = 0L;
			m_PlayerZhiZuoItemIds.Clear();
			break;
		case EntrustEventPrototype.EntrustEventType.EET_UseItems:
			m_WaitPlayerUseItemIds.Clear();
			m_WaitPlayerUseItemsCount.Clear();
			m_WaitPlayerUsedItemsCount.Clear();
			m_WaitEntrustTargetNpcId = 0L;
			m_WaitEntrustTargetItemId = 0L;
			m_WaitEntrustRandomItemIdCount = 0;
			break;
		case EntrustEventPrototype.EntrustEventType.None:
		case EntrustEventPrototype.EntrustEventType.EET_Diaochashijian:
		case EntrustEventPrototype.EntrustEventType.EET_ReadBook:
		case EntrustEventPrototype.EntrustEventType.EET_XianruPingjin:
		case EntrustEventPrototype.EntrustEventType.EET_Wupingzhaoqie:
		case EntrustEventPrototype.EntrustEventType.EET_ZhaodaoZuisha:
		case EntrustEventPrototype.EntrustEventType.EET_WuxueJingjieTisheng:
		case EntrustEventPrototype.EntrustEventType.EET_HaveLootItemGroupItem:
		case EntrustEventPrototype.EntrustEventType.EET_QingJiaoByLevel:
		case EntrustEventPrototype.EntrustEventType.EET_BiDouByLevel:
		case EntrustEventPrototype.EntrustEventType.EET_ZhiDianByLevel:
		case EntrustEventPrototype.EntrustEventType.EET_COUNT:
			break;
		}
	}

	private void DoFlagAction(EntrustEventPrototype entrustEventPrototype)
	{
		if (entrustEventPrototype == null || entrustEventPrototype.flag <= 0)
		{
			return;
		}
		int flag = entrustEventPrototype.flag;
		if (1 << flag != 2)
		{
			return;
		}
		foreach (UnitEntity value in WorldManager.Instance.GetEntityDir().Values)
		{
			if (value is NpcEntity { m_EntrustManager: not null } npcEntity && npcEntity.m_EntrustManager.m_WaitingAcceptEntrustEventId > 0 && npcEntity.m_EntrustManager.m_WaitingAcceptEntrustEventId == entrustEventPrototype.id)
			{
				npcEntity.m_EntrustManager.ForceRefreshWaitEntrust();
			}
		}
	}

	private void CheckGuDingAndRefreshEntrust()
	{
		List<EntrustEventPrototype> currentNpcEntrusts = GetCurrentNpcEntrusts();
		if (currentNpcEntrusts != null && GetUnFinshedFixedEntrusts(currentNpcEntrusts).Count > 0)
		{
			ForceRefreshWaitEntrust();
		}
	}

	private void AddItems(string addExpression, bool isfinished = false)
	{
		string[] array = addExpression.Split("&");
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split("|");
			if (array2.Length != 2)
			{
				continue;
			}
			int num = int.Parse(array2[0]);
			int num2 = int.Parse(array2[1]);
			if (num2 > 0)
			{
				if (!isfinished)
				{
					PlayerController.Instance.m_Entity.m_itemStorage.CreateAndAddByItemId(num, Mathf.Abs(num2));
				}
			}
			else if (num2 < 0)
			{
				PlayerController.Instance.m_Entity.m_itemStorage.RemoveItem(num, Mathf.Abs(num2));
			}
		}
	}

	private bool IsInCoolingTime(EntrustEventPrototype entrustEventPrototype)
	{
		if (!m_LoopEventFinishedTime.ContainsKey(entrustEventPrototype.id))
		{
			return false;
		}
		float num = m_LoopEventFinishedTime[entrustEventPrototype.id];
		_ = PlayerController.Instance.m_Entity;
		if (PlayerQuest.mainQuestTimeSecond - (double)num >= (double)entrustEventPrototype.loopTime)
		{
			return false;
		}
		return true;
	}

	public void FailEntrust()
	{
		Singleton<EntrustGlobalManager>.Instance.FailEntrust(this);
		Singleton<EntrustGlobalManager>.Instance.RemoveEntrust(this);
		EntrustEventPrototype currentEntrustEvent = m_CurrentEntrustEvent;
		SetCurrentEntrustEvent(0L);
		(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).PopTiShiMsg(string.Format(LocalString.taskfail, m_UnitEntity.GetNpcName()));
		HintUILayer.Instance.PopGetItemMsg(string.Format(LocalString.taskfail, m_UnitEntity.GetNpcName()));
		DoFlagAction(currentEntrustEvent);
		if (m_dynamicRefreshNpc)
		{
			WorldManager.Instance.RemoveEntity(m_WaitEntrustTargetNpcId);
			RandomNpcManager.Instance.RemoveSpawnPointEntityOnEmpty(m_spawnPointId);
			m_WaitEntrustTargetNpcId = 0L;
			m_spawnPointId = 0L;
			m_dynamicRefreshNpc = false;
		}
	}

	public bool CanFinishEntrust(long entrustEventPrototypeId)
	{
		if (entrustEventPrototypeId == 0L)
		{
			m_LastCanFinish = false;
			return false;
		}
		if (!EntrustEventPrototype.mTemplateList.TryGetValue(entrustEventPrototypeId, out var value))
		{
			m_LastCanFinish = false;
			return false;
		}
		bool flag = true;
		bool flag2 = true;
		AnswerViewNew.SetCurrentMatchEntity(m_UnitEntity);
		if (value.finishCondition != null && !AnswerViewNew.IsMatchMultCondition(value.finishCondition, null))
		{
			flag = false;
		}
		switch ((EntrustEventPrototype.EntrustEventType)value.eventType)
		{
		case EntrustEventPrototype.EntrustEventType.EET_Qingjiao:
		case EntrustEventPrototype.EntrustEventType.EET_Qingjiao2:
		{
			flag2 = false;
			if (m_WaitEntrustKillNpcSwapointId == 0L)
			{
				break;
			}
			List<SpawnPointChild> npcGuidListRef = RandomNpcManager.Instance.GetNpcGuidListRef(m_WaitEntrustKillNpcSwapointId);
			bool flag3 = true;
			if (npcGuidListRef != null)
			{
				foreach (SpawnPointChild item in npcGuidListRef)
				{
					UnitEntity entity = WorldManager.Instance.GetEntity(item.guid);
					if (entity != null && entity is NpcEntity && !(entity as NpcEntity).IsDead())
					{
						flag3 = false;
						break;
					}
				}
			}
			flag2 = flag3;
			break;
		}
		case EntrustEventPrototype.EntrustEventType.EET_Qiecuo:
			if (value.eventAcceptAction.paramIntArr[0] == 1 != m_QieCuoSuccess)
			{
				flag2 = false;
			}
			if (m_NeedQieCuoNpcId > 0 && !m_QieCuoFinished)
			{
				flag2 = false;
			}
			break;
		case EntrustEventPrototype.EntrustEventType.EET_UseLiveSkillTime:
		{
			flag2 = false;
			int[] paramIntArr = value.eventAcceptAction.paramIntArr;
			int key2 = paramIntArr[0];
			int num4 = paramIntArr[1];
			if (m_LifeSkillUseCount.ContainsKey(key2) && m_LifeSkillUseCount[key2] >= num4)
			{
				flag2 = true;
			}
			break;
		}
		case EntrustEventPrototype.EntrustEventType.EET_ChuanHuaSuiJiNPCByLevel:
			if (m_WaitEntrustTargetNpcId > 0 && !m_ChatDialogIds.Contains(m_WaitEntrustTargetDialogId))
			{
				flag2 = false;
			}
			break;
		case EntrustEventPrototype.EntrustEventType.EET_HaveRandomItemByLevel:
			if (m_WaitEntrustRandomItemId > 0)
			{
				int num2 = value.eventAcceptAction.paramIntArr[1];
				if (WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(m_WaitEntrustRandomItemId) < num2)
				{
					flag2 = false;
				}
			}
			break;
		case EntrustEventPrototype.EntrustEventType.EET_ChuandiWupingByLevel:
			flag2 = (m_GetItemIds.Contains(m_WaitEntrustTargetItemId) ? true : false);
			break;
		case EntrustEventPrototype.EntrustEventType.EET_JiShaRandomNpcByLevel:
			if (m_WaitEntrustTargetNpcId > 0 && !m_EntrustKilledNpc.Contains(m_WaitEntrustTargetNpcId))
			{
				flag2 = false;
			}
			break;
		case EntrustEventPrototype.EntrustEventType.EET_QieCuoRandomNpcByLevel:
			if (m_WaitEntrustTargetNpcId > 0 && !m_EntrustWinedNpc.Contains(m_WaitEntrustTargetNpcId))
			{
				flag2 = false;
			}
			break;
		case EntrustEventPrototype.EntrustEventType.EET_ReadRandomBookByLevel:
		{
			int num5 = m_CurrentEntrustEvent.eventAcceptAction.paramIntArr[1];
			flag2 = true;
			foreach (KeyValuePair<long, int> item2 in m_ReadedBookCount)
			{
				if (item2.Value < num5)
				{
					flag2 = false;
				}
			}
			break;
		}
		case EntrustEventPrototype.EntrustEventType.EET_QingJiaoByLevel:
			flag2 = m_QingJiaoSuccess;
			break;
		case EntrustEventPrototype.EntrustEventType.EET_BiDouByLevel:
			flag2 = m_BiDouSuccess;
			break;
		case EntrustEventPrototype.EntrustEventType.EET_ZhiDianByLevel:
			flag2 = m_ZhiDianSuccess;
			break;
		case EntrustEventPrototype.EntrustEventType.EET_NaQuWuPingByLevel:
			if (m_WaitEntrustTargetItemId > 0)
			{
				int num3 = value.eventAcceptAction.paramIntArr[1];
				if (WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(m_WaitEntrustTargetItemId) < num3)
				{
					flag2 = false;
				}
				m_GaveItemIdCount.TryGetValue(m_WaitEntrustTargetItemId, out var value3);
				if (value3 < num3)
				{
					flag2 = false;
				}
			}
			break;
		case EntrustEventPrototype.EntrustEventType.EET_ZhiZuoItemToNpc:
			if (m_WaitEntrustTargetItemId > 0)
			{
				int num = value.eventAcceptAction.paramIntArr[1];
				if (WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(m_WaitEntrustTargetItemId) < num)
				{
					flag2 = false;
				}
				if (!m_PlayerZhiZuoItemIds.Contains(m_WaitEntrustTargetItemId))
				{
					flag2 = false;
				}
			}
			break;
		case EntrustEventPrototype.EntrustEventType.EET_UseItems:
			foreach (KeyValuePair<int, int> item3 in m_WaitPlayerUseItemsCount)
			{
				int key = item3.Key;
				int value2 = item3.Value;
				if (!m_WaitPlayerUsedItemsCount.ContainsKey(key) || m_WaitPlayerUsedItemsCount[key] < value2)
				{
					flag2 = false;
					break;
				}
			}
			break;
		}
		bool flag4 = flag && flag2;
		if (!m_LastCanFinish && flag4)
		{
			MainView.instance?.RefreshQuest();
		}
		m_LastCanFinish = flag4;
		MainView.instance?.m_MapPart?.SetQuestCanFinish(this, flag4);
		return flag4;
	}

	public void OnNpcChatEntrust(NpcInteract interact = null, bool skipMaxLimit = false)
	{
		if (m_CurrentEntrustEventId != 0L && m_CurrentEntrustEvent != null)
		{
			List<EntrustPrototype> value;
			if (CanFinishEntrust(m_CurrentEntrustEventId))
			{
				FinishEntrust(m_CurrentEntrustEventId);
			}
			else if (interact != null && interact.param4 > 0 && EntrustPrototype.mTemplateListByGroupId.TryGetValue(interact.param0, out value) && !value.Select((EntrustPrototype e) => e.id).Contains(m_CurrentEntrustEventId))
			{
				SetCurrentNpcAiScriptRun(run: false);
				NpcChatView obj = MainUILayer.Instance.FindOrElsePushForm("NpcChatView") as NpcChatView;
				obj.ShowNpcTalk(interact.param4, m_UnitEntity.guid, showInteract: false, useNpcName: true);
				obj.OnDialogClose = delegate
				{
					SetCurrentNpcAiScriptRun(run: true);
				};
			}
			else if (m_CurrentEntrustEvent.eventUnfinishDialog > 0)
			{
				SetCurrentNpcAiScriptRun(run: false);
				NpcChatView npcChatView = MainUILayer.Instance.FindOrElsePushForm("NpcChatView") as NpcChatView;
				npcChatView.SetReplaceParams(m_WaitEntrustTargetNpcId, GetDialogItemId(), GetDialogItemCount());
				SetEntrustChatViewReplaceParam(npcChatView, m_CurrentEntrustEvent);
				npcChatView.ShowNpcTalk(m_CurrentEntrustEvent.eventUnfinishDialog, m_UnitEntity.guid, showInteract: false, useNpcName: true);
				npcChatView.OnDialogClose = delegate
				{
					SetCurrentNpcAiScriptRun(run: true);
				};
			}
			return;
		}
		if (!skipMaxLimit && Singleton<EntrustGlobalManager>.Instance.IsMaxAcceptEntrustCount())
		{
			SetCurrentNpcAiScriptRun(run: false);
			NpcChatView obj2 = MainUILayer.Instance.FindOrElsePushForm("NpcChatView") as NpcChatView;
			obj2.ShowNpcTalk(958523L, m_UnitEntity.guid, showInteract: false, useNpcName: true);
			obj2.OnDialogClose = delegate
			{
				SetCurrentNpcAiScriptRun(run: true);
			};
			return;
		}
		EntrustEventPrototype value2 = null;
		if (m_WaitingAcceptEntrustEventId > 0)
		{
			EntrustEventPrototype.mTemplateList.TryGetValue(m_WaitingAcceptEntrustEventId, out value2);
		}
		if (value2 == null)
		{
			List<NpcInteract> npcInteractsByNpcIdAndType = NpcInteract.GetNpcInteractsByNpcIdAndType(m_UnitEntity.m_NpcPrototype.id, NpcInteract.INTERACT_TYPE.IT_ENTRUST);
			if (npcInteractsByNpcIdAndType == null || npcInteractsByNpcIdAndType.Count <= 0)
			{
				SetCurrentNpcAiScriptRun(run: false);
				NpcChatView obj3 = MainUILayer.Instance.FindOrElsePushForm("NpcChatView") as NpcChatView;
				obj3.ShowNpcTalk(5300000L, m_UnitEntity.guid, showInteract: false, useNpcName: true);
				obj3.OnDialogClose = delegate
				{
					SetCurrentNpcAiScriptRun(run: true);
				};
				return;
			}
			NpcInteract npcInteract = npcInteractsByNpcIdAndType.FirstOrDefault();
			if (npcInteract != null && npcInteract.param1 > 0)
			{
				SetCurrentNpcAiScriptRun(run: false);
				NpcChatView obj4 = MainUILayer.Instance.FindOrElsePushForm("NpcChatView") as NpcChatView;
				obj4.SetReplaceParams(m_WaitEntrustTargetNpcId, GetDialogItemId(), GetDialogItemCount());
				obj4.ShowNpcTalk(npcInteract.param1, npcInteract.npcId, showInteract: false, useNpcName: true);
				obj4.OnDialogClose = delegate
				{
					SetCurrentNpcAiScriptRun(run: true);
				};
			}
		}
		else
		{
			if (AcceptEntrust(value2.id))
			{
				return;
			}
			List<NpcInteract> npcInteractsByNpcIdAndType2 = NpcInteract.GetNpcInteractsByNpcIdAndType(m_UnitEntity.m_NpcPrototype.id, NpcInteract.INTERACT_TYPE.IT_ENTRUST);
			if (npcInteractsByNpcIdAndType2 == null || npcInteractsByNpcIdAndType2.Count <= 0)
			{
				SetCurrentNpcAiScriptRun(run: false);
				NpcChatView obj5 = MainUILayer.Instance.FindOrElsePushForm("NpcChatView") as NpcChatView;
				obj5.ShowNpcTalk(5300000L, m_UnitEntity.guid, showInteract: false, useNpcName: true);
				obj5.OnDialogClose = delegate
				{
					SetCurrentNpcAiScriptRun(run: true);
				};
				return;
			}
			NpcInteract npcInteract2 = npcInteractsByNpcIdAndType2.FirstOrDefault();
			if (npcInteract2 != null && npcInteract2.param1 > 0)
			{
				SetCurrentNpcAiScriptRun(run: false);
				NpcChatView obj6 = MainUILayer.Instance.FindOrElsePushForm("NpcChatView") as NpcChatView;
				obj6.SetReplaceParams(m_WaitEntrustTargetNpcId, GetDialogItemId(), GetDialogItemCount());
				obj6.ShowNpcTalk(npcInteract2.param1, npcInteract2.npcId, showInteract: false, useNpcName: true);
				obj6.OnDialogClose = delegate
				{
					SetCurrentNpcAiScriptRun(run: true);
				};
			}
		}
	}

	public bool DoEntrustTargetActionCheck()
	{
		if (m_WaitEntrustDialogId != 0 && WorldManager.Instance.GetEntity(m_WaitEntrustFromNpcId) is NpcEntity npcEntity && !npcEntity.m_EntrustManager.m_ChatDialogIds.Contains(m_WaitEntrustDialogId))
		{
			SetCurrentNpcAiScriptRun(run: false);
			NpcChatView npcChatView = MainUILayer.Instance.FindOrElsePushForm("NpcChatView") as NpcChatView;
			npcChatView.SetReplaceParams(m_UnitEntity.guid, m_WaitEntrustRemoveItemId);
			if (WorldManager.Instance.GetEntity(m_WaitEntrustFromNpcId) is NpcEntity npcEntity2)
			{
				string value = DataManager.UnderLine(DataManager.Color(DataManager.LinkNpc(npcEntity2.GetNpcName(), npcEntity2.guid.ToString()), "f46e34"));
				npcChatView.SetCustomReplaceParam("A", value);
			}
			npcChatView.ShowNpcTalk(m_WaitEntrustDialogId, m_UnitEntity.guid, showInteract: false, useNpcName: true);
			npcChatView.OnDialogClose = delegate
			{
				SetCurrentNpcAiScriptRun(run: true);
			};
			npcEntity.m_EntrustManager.m_ChatDialogIds.Add(m_WaitEntrustDialogId);
			m_WaitEntrustDialogId = 0;
			Singleton<EntrustGlobalManager>.Instance.NotifyUI();
			return true;
		}
		if (m_WaitEntrustRemoveItemId != 0L)
		{
			bool flag = true;
			NpcEntity npcEntity3 = WorldManager.Instance.GetEntity(m_WaitEntrustFromNpcId) as NpcEntity;
			if (npcEntity3 != null && npcEntity3.m_EntrustManager != null)
			{
				long waitPlayerZhiZuoItemId = npcEntity3.m_EntrustManager.m_WaitPlayerZhiZuoItemId;
				if (waitPlayerZhiZuoItemId > 0 && !npcEntity3.m_EntrustManager.m_PlayerZhiZuoItemIds.Contains(waitPlayerZhiZuoItemId))
				{
					flag = false;
				}
			}
			PlayerEntity playerEntity = PlayerController.Instance.m_Entity as PlayerEntity;
			if (playerEntity.m_itemStorage.GetItemCount(m_WaitEntrustRemoveItemId, IncEqu: false) < m_WaitEntrustRemoveItemCount || !flag)
			{
				if (m_WaitEntrustRemoveItemId_HaveNotDialogId != 0)
				{
					SetCurrentNpcAiScriptRun(run: false);
					NpcChatView npcChatView2 = MainUILayer.Instance.FindOrElsePushForm("NpcChatView") as NpcChatView;
					npcChatView2.SetReplaceParams(m_UnitEntity.guid, m_WaitEntrustRemoveItemId);
					if (WorldManager.Instance.GetEntity(m_WaitEntrustFromNpcId) is NpcEntity npcEntity4)
					{
						string value2 = DataManager.UnderLine(DataManager.Color(DataManager.LinkNpc(npcEntity4.GetNpcName(), npcEntity4.guid.ToString()), "f46e34"));
						npcChatView2.SetCustomReplaceParam("A", value2);
					}
					npcChatView2.ShowNpcTalk(m_WaitEntrustRemoveItemId_HaveNotDialogId, m_UnitEntity.guid, showInteract: false, useNpcName: true);
					npcChatView2.OnDialogClose = delegate
					{
						SetCurrentNpcAiScriptRun(run: true);
					};
					Singleton<EntrustGlobalManager>.Instance.NotifyUI();
					return true;
				}
				Singleton<EntrustGlobalManager>.Instance.NotifyUI();
				return false;
			}
			long remiveItemId = m_WaitEntrustRemoveItemId;
			int count = m_WaitEntrustRemoveItemCount;
			if (m_WaitEntrustRemoveItemId_HaveDialogId != 0)
			{
				SetCurrentNpcAiScriptRun(run: false);
				NpcChatView npcChatView3 = MainUILayer.Instance.FindOrElsePushForm("NpcChatView") as NpcChatView;
				npcChatView3.SetReplaceParams(m_UnitEntity.guid, m_WaitEntrustRemoveItemId);
				if (WorldManager.Instance.GetEntity(m_WaitEntrustFromNpcId) is NpcEntity npcEntity5)
				{
					string value3 = DataManager.UnderLine(DataManager.Color(DataManager.LinkNpc(npcEntity5.GetNpcName(), npcEntity5.guid.ToString()), "f46e34"));
					npcChatView3.SetCustomReplaceParam("A", value3);
				}
				npcChatView3.ShowNpcTalk(m_WaitEntrustRemoveItemId_HaveDialogId, m_UnitEntity.guid, showInteract: false, useNpcName: true);
				npcChatView3.OnDialogClose = delegate
				{
					playerEntity.m_itemStorage.RemoveItem(remiveItemId, count);
					SetCurrentNpcAiScriptRun(run: true);
				};
			}
			else
			{
				playerEntity.m_itemStorage.RemoveItem(remiveItemId, count);
			}
			npcEntity3?.m_EntrustManager.m_GetItemIds.Add(m_WaitEntrustRemoveItemId);
			m_WaitEntrustRemoveItemId = 0L;
			m_WaitEntrustRemoveItemCount = 0;
			m_WaitEntrustRemoveItemId_HaveDialogId = 0;
			m_WaitEntrustRemoveItemId_HaveNotDialogId = 0;
			Singleton<EntrustGlobalManager>.Instance.NotifyUI();
			return true;
		}
		if (m_WaitEntrustGiveItemId != 0L)
		{
			NpcEntity npcEntity6 = WorldManager.Instance.GetEntity(m_WaitEntrustFromNpcId) as NpcEntity;
			if (npcEntity6.m_EntrustManager.m_GaveItemIdCount.TryGetValue(m_WaitEntrustGiveItemId, out var value4) && value4 >= m_WaitEntrustGiveItemCount)
			{
				return false;
			}
			PlayerEntity playerEntity2 = PlayerController.Instance.m_Entity as PlayerEntity;
			_ = m_UnitEntity;
			int giveItemCount = m_WaitEntrustGiveItemCount;
			if (m_WaitEntrustGiveItemDialogId != 0)
			{
				SetCurrentNpcAiScriptRun(run: false);
				NpcChatView obj = MainUILayer.Instance.FindOrElsePushForm("NpcChatView") as NpcChatView;
				obj.SetReplaceParams(m_UnitEntity.guid, m_WaitEntrustGiveItemId);
				obj.ShowNpcTalk(m_WaitEntrustGiveItemDialogId, m_UnitEntity.guid, showInteract: false, useNpcName: true);
				obj.OnDialogClose = delegate
				{
					playerEntity2.m_itemStorage.CreateAndAddByItemId(m_WaitEntrustGiveItemId, giveItemCount);
					SetCurrentNpcAiScriptRun(run: true);
				};
			}
			else
			{
				playerEntity2.m_itemStorage.CreateAndAddByItemId(m_WaitEntrustGiveItemId, giveItemCount);
				if (npcEntity6 != null && !npcEntity6.m_EntrustManager.m_GetItemIds.Contains(m_WaitEntrustGiveItemId))
				{
					npcEntity6.m_EntrustManager.m_GetItemIds.Add(m_WaitEntrustGiveItemId);
				}
			}
			if (npcEntity6 != null)
			{
				if (!npcEntity6.m_EntrustManager.m_GaveItemIdCount.ContainsKey(m_WaitEntrustGiveItemId))
				{
					npcEntity6.m_EntrustManager.m_GaveItemIdCount[m_WaitEntrustGiveItemId] = 0;
				}
				npcEntity6.m_EntrustManager.m_GaveItemIdCount[m_WaitEntrustGiveItemId] += giveItemCount;
			}
			Singleton<EntrustGlobalManager>.Instance.NotifyUI();
			return true;
		}
		return false;
	}

	private void SetEntrustChatViewReplaceParam(NpcChatView npcChatView, EntrustEventPrototype entrustEventPrototype)
	{
		npcChatView.ClearCustomReplaceParam();
		if (entrustEventPrototype != null && entrustEventPrototype.eventType == 23)
		{
			npcChatView.ClearCustomReplaceParam();
			NpcEntity npcEntity = WorldManager.Instance.GetEntity(m_EntrustBeAttackSectNpcId) as NpcEntity;
			npcChatView.SetCustomReplaceParam("A", npcEntity.GetNpcName());
			long guid = m_EntrustChangedDiDuiNpc.FirstOrDefault();
			NpcEntity npcEntity2 = WorldManager.Instance.GetEntity(guid) as NpcEntity;
			string entitySectName = Singleton<SectSystem>.Instance.GetEntitySectName(npcEntity2.guid);
			npcChatView.SetCustomReplaceParam("B", entitySectName);
			npcChatView.SetCustomReplaceParam("C", npcEntity2.GetNpcName());
			string posAreaName = MapManager.Instance.GetPosAreaName(npcEntity2._savePos);
			npcChatView.SetCustomReplaceParam("D", posAreaName);
			npcChatView.SetCustomReplaceParam("E", $"{npcEntity2._savePos.x},{npcEntity2._savePos.y},{npcEntity2._savePos.z}");
		}
	}

	private void SetCurrentEntrustEvent(long entrustEventPrototypeId)
	{
		if (entrustEventPrototypeId == 0L)
		{
			m_CurrentEntrustAcceptTime = 0.0;
			m_CurrentEntrustEventId = 0L;
			m_CurrentEntrustEvent = null;
			m_WaitingAcceptEntrustEventId = 0L;
			m_CurrentEntrustLevel = 0;
		}
		else
		{
			EntrustEventPrototype entrustEventPrototype = EntrustEventPrototype.mTemplateList[entrustEventPrototypeId];
			m_CurrentEntrustAcceptTime = PlayerQuest.mainQuestTimeSecond;
			m_CurrentEntrustEventId = entrustEventPrototype.id;
			m_CurrentEntrustEvent = entrustEventPrototype;
			m_WaitingAcceptEntrustEventId = 0L;
		}
	}

	private bool CheckNpcCondition(string npcCondition)
	{
		if (string.IsNullOrEmpty(npcCondition))
		{
			return true;
		}
		bool result = true;
		string[] array = npcCondition.Split("|");
		switch (int.Parse(array[0]))
		{
		case 0:
		{
			int attritype = int.Parse(array[1]);
			int attriResult = m_UnitEntity.m_AttriManager.GetAttriResult((AttriType)attritype);
			int skillLevel = Tools.GetSkillLevel(attriResult);
			if (skillLevel == 4)
			{
				result = false;
			}
			else if (Tools.LVL_GRADE[skillLevel] - attriResult != 0)
			{
				result = false;
			}
			break;
		}
		case 1:
		{
			int num = int.Parse(array[1]);
			int num2 = int.Parse(array[2]);
			string text = array[3];
			int num3 = int.Parse(array[4]);
			float num4 = m_UnitEntity.m_AttriManager.GetAttriResult((AttriType)num);
			if (num3 == 1)
			{
				if (num == 2)
				{
					num4 = 100f * num4 / (float)m_UnitEntity.m_AttriManager.GetAttriResult(AttriType.HpMax);
				}
				if (num == 3)
				{
					num4 = 100f * num4 / (float)m_UnitEntity.m_AttriManager.GetAttriResult(AttriType.MpMax);
				}
			}
			switch (text)
			{
			case "==":
				return num4 == (float)num2;
			case ">":
				return num4 > (float)num2;
			case "<":
				return num4 < (float)num2;
			case ">=":
				return num4 >= (float)num2;
			case "<=":
				return num4 <= (float)num2;
			}
			break;
		}
		case 2:
			result = false;
			if (2 == m_UnitEntity.jingjieGangLevel || 5 == m_UnitEntity.jingjieGangLevel || 8 == m_UnitEntity.jingjieGangLevel)
			{
				result = true;
			}
			break;
		}
		return result;
	}

	public void AddStealItem(long itemId)
	{
		m_BeStealItemAndTime[itemId] = float.Parse(PlayerQuest.mainQuestTimeSecond.ToString("F1"));
	}

	public bool CheckKillDiDuiNpcCountEnouph()
	{
		if (m_CurrentEntrustEvent == null || string.IsNullOrEmpty(m_CurrentEntrustEvent.eventAcceptAction.paramStr))
		{
			return false;
		}
		int num = 0;
		string[] array = m_CurrentEntrustEvent.eventAcceptAction.paramStr.Split("|");
		int num2 = int.Parse(array[0]);
		int num3 = int.Parse(array[1]);
		switch (num2)
		{
		case 0:
		{
			if (!MenPai.mTemplateList.TryGetValue(m_UnitEntity.sectid, out var value2))
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogWarningFormat("npcid：{0} sectid：{1} 获取不到门派", m_UnitEntity.protoGuid, m_UnitEntity.sectid);
				}
				return false;
			}
			if (string.IsNullOrEmpty(value2.didui))
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogWarningFormat("sectid：{0} 该门派没有敌对势力", m_UnitEntity.sectid);
				}
				return false;
			}
			List<int> list2 = (from e in value2.didui.Split("|")
				select int.Parse(e)).ToList();
			foreach (long item in m_EntrustKillDiDuiNpc)
			{
				NpcPrototype value3 = null;
				if (NpcPrototype.mTemplateList.TryGetValue(item, out value3) && WorldManager.Instance.GetEntity(item) is NpcEntity npcEntity2 && list2.Contains(npcEntity2.sectid))
				{
					num++;
				}
			}
			break;
		}
		case 1:
		{
			List<int> list = (from e in array[2].Split('&')
				select int.Parse(e)).ToList();
			foreach (long item2 in m_EntrustKillDiDuiNpc)
			{
				NpcPrototype value = null;
				if (NpcPrototype.mTemplateList.TryGetValue(item2, out value) && WorldManager.Instance.GetEntity(item2) is NpcEntity npcEntity && list.Contains(npcEntity.sectid))
				{
					num++;
				}
			}
			break;
		}
		}
		if (num >= num3)
		{
			return true;
		}
		return false;
	}

	public bool CheckTargetNpcDead(UnitController attacker, UnitController unitController, UnitEntity unitEntity = null)
	{
		bool result = false;
		long num = -1L;
		if (unitController != null)
		{
			num = unitController.guid;
		}
		if (unitEntity != null)
		{
			num = unitEntity.guid;
		}
		if (m_CurrentEntrustEvent == null)
		{
			return false;
		}
		switch ((EntrustEventPrototype.EntrustEventType)m_CurrentEntrustEvent.eventType)
		{
		case EntrustEventPrototype.EntrustEventType.EET_ChuandiWupingByLevel:
			if (!CanFinishEntrust(m_CurrentEntrustEventId) && m_WaitEntrustTargetNpcId > 0 && m_WaitEntrustTargetNpcId == num && !m_GetItemIds.Contains(m_WaitEntrustTargetItemId))
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("Npc:{0} 的委托目标Npc:{1} 已经死亡，委托任务:{2}自动失败结束", m_UnitEntity.guid, m_WaitEntrustTargetNpcId, m_CurrentEntrustEventId);
				}
				FailEntrust();
				result = true;
			}
			break;
		case EntrustEventPrototype.EntrustEventType.EET_ChuanHuaSuiJiNPCByLevel:
			if (!CanFinishEntrust(m_CurrentEntrustEventId) && m_WaitEntrustTargetNpcId > 0 && m_WaitEntrustTargetNpcId == num && !m_ChatDialogIds.Contains(m_WaitEntrustTargetDialogId))
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("Npc:{0} 的委托目标Npc:{1} 已经死亡，委托任务:{2}自动失败结束", m_UnitEntity.guid, m_WaitEntrustTargetNpcId, m_CurrentEntrustEventId);
				}
				FailEntrust();
				result = true;
			}
			break;
		case EntrustEventPrototype.EntrustEventType.EET_JiShaRandomNpcByLevel:
			if (!CanFinishEntrust(m_CurrentEntrustEventId) && m_WaitEntrustTargetNpcId > 0 && m_WaitEntrustTargetNpcId == num)
			{
				m_EntrustKilledNpc.Add(num);
				result = true;
			}
			break;
		case EntrustEventPrototype.EntrustEventType.EET_QieCuoRandomNpcByLevel:
		case EntrustEventPrototype.EntrustEventType.EET_QingJiaoByLevel:
		case EntrustEventPrototype.EntrustEventType.EET_BiDouByLevel:
		case EntrustEventPrototype.EntrustEventType.EET_ZhiDianByLevel:
		case EntrustEventPrototype.EntrustEventType.EET_NaQuWuPingByLevel:
		case EntrustEventPrototype.EntrustEventType.EET_ZhiZuoItemToNpc:
			if (!CanFinishEntrust(m_CurrentEntrustEventId) && m_WaitEntrustTargetNpcId > 0 && m_WaitEntrustTargetNpcId == num)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("Npc:{0} 的委托目标Npc:{1} 已经死亡，委托任务:{2}自动失败结束", m_UnitEntity.guid, m_WaitEntrustTargetNpcId, m_CurrentEntrustEventId);
				}
				FailEntrust();
				result = true;
			}
			break;
		}
		if (m_CurrentEntrustEvent != null && num == m_UnitEntity.guid)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("Npc:{0} 已经死亡 委托 失败结束 ", m_UnitEntity.guid);
			}
			FailEntrust();
			result = true;
		}
		return result;
	}

	public void CheckTargetNpcWin(UnitController attacker, UnitController unitController)
	{
		long guid = unitController.guid;
		if (m_CurrentEntrustEvent != null && m_CurrentEntrustEvent.eventType == 28 && m_WaitEntrustTargetNpcId > 0 && m_WaitEntrustTargetNpcId == guid)
		{
			m_EntrustWinedNpc.Add(guid);
		}
	}

	public void CheckItemUsed(Item item)
	{
		if (m_CurrentEntrustEvent == null || m_CurrentEntrustEvent.eventType != 35)
		{
			return;
		}
		long pProtoId = item.m_pProtoId;
		if (m_WaitPlayerUseItemIds.Contains(pProtoId))
		{
			if (!m_WaitPlayerUsedItemsCount.ContainsKey(pProtoId))
			{
				m_WaitPlayerUsedItemsCount[pProtoId] = 0;
			}
			m_WaitPlayerUsedItemsCount[pProtoId]++;
		}
	}

	public void CheckBookUsed(Item item)
	{
		if (m_CurrentEntrustEvent != null && m_CurrentEntrustEvent.eventType == 29 && m_ReadedBookCount.ContainsKey(item.m_pProtoId))
		{
			m_ReadedBookCount[item.m_pProtoId]++;
		}
	}

	public void CheckZhiDianFinished(long guid, bool success)
	{
		if (m_CurrentEntrustEvent != null && m_CurrentEntrustEvent.eventType == 32 && m_WaitEntrustTargetNpcId == guid && success)
		{
			m_ZhiDianSuccess = success;
		}
	}

	public void CheckBiDouFinished(long guid, bool success)
	{
		if (m_CurrentEntrustEvent != null && m_CurrentEntrustEvent.eventType == 31 && m_WaitEntrustTargetNpcId == guid && success)
		{
			m_BiDouSuccess = success;
		}
	}

	public void CheckQingJiaoFinished(long guid, bool success)
	{
		if (m_CurrentEntrustEvent != null && m_CurrentEntrustEvent.eventType == 30 && m_WaitEntrustTargetNpcId == guid && success)
		{
			m_QingJiaoSuccess = success;
		}
	}

	public void CheckPlayerZhiZuoItem(Item item)
	{
		if (m_CurrentEntrustEvent != null && m_CurrentEntrustEvent.eventType == 34 && m_WaitPlayerZhiZuoItemId == item.m_pProtoId && !m_PlayerZhiZuoItemIds.Contains(item.m_pProtoId))
		{
			m_PlayerZhiZuoItemIds.Add(item.m_pProtoId);
		}
	}

	public void CheckPlayerZhengSongItem(long npcid, int itemid)
	{
	}

	public void SetCurrentNpcAiScriptRun(bool run)
	{
		NpcController npcController = m_UnitEntity.m_UnitController as NpcController;
		if (npcController != null && npcController.m_AutomatAIScript != null && npcController.m_AutomatAIScript.m_nScriptID > 0)
		{
			npcController.m_AutomatAIScript.m_bUpdateable = run;
			if (run)
			{
				npcController.m_MoveComponent.Resume();
			}
			else
			{
				npcController.m_MoveComponent.Pause();
			}
			NpcFaceToHero();
		}
		if (npcController != null)
		{
			if (!run)
			{
				npcController.EnterChat();
			}
			else
			{
				npcController.LeaveChat();
			}
		}
	}

	public void NpcFaceToHero()
	{
		NpcController npcController = m_UnitEntity.m_UnitController as NpcController;
		if (npcController != null)
		{
			npcController.FaceToHero(isImmil: true);
		}
	}

	private List<SpawnPointPrototype> GetEntrustRandomNpcSpawnPointPrototypes(EntrustEventPrototype entrustEventPrototype)
	{
		int maxDistance = 2000;
		if (entrustEventPrototype.createRandomNpcRange > 0)
		{
			maxDistance = entrustEventPrototype.createRandomNpcRange;
		}
		return WorldManager.Instance.RandomMinDistanceSpawnPointList(m_UnitEntity.savePos, 200, maxDistance);
	}

	public bool GetZhiYingTargetPos(out Vector3 targetPos, bool fromCache = false, CheckNpcIsTargetPo checkNpcIsTargetPo = null)
	{
		if (m_CachedTargetPos != Vector3.zero && fromCache && Time.time - m_CachedTargetPosTime <= 1f && checkNpcIsTargetPo == null)
		{
			targetPos = m_CachedTargetPos;
			return true;
		}
		targetPos = Vector3.zero;
		if (m_CurrentEntrustEventId > 0 && m_CurrentEntrustEvent != null)
		{
			switch ((EntrustEventPrototype.EntrustEventType)m_CurrentEntrustEvent.eventType)
			{
			case EntrustEventPrototype.EntrustEventType.EET_Qingjiao:
			case EntrustEventPrototype.EntrustEventType.EET_Qingjiao2:
			{
				if (CanFinishEntrust(m_CurrentEntrustEventId) && m_UnitEntity != null)
				{
					targetPos = m_UnitEntity.savePos;
					if (m_UnitEntity.m_UnitController != null)
					{
						targetPos = m_UnitEntity.m_UnitController.Position;
					}
					break;
				}
				List<SpawnPointChild> npcGuidListRef = RandomNpcManager.Instance.GetNpcGuidListRef(m_WaitEntrustKillNpcSwapointId);
				for (int i = 0; i < npcGuidListRef?.Count; i++)
				{
					if (WorldManager.Instance.GetEntity(npcGuidListRef[i].guid) is NpcEntity npcEntity10)
					{
						if (npcEntity10.m_UnitController != null)
						{
							targetPos = npcEntity10.m_UnitController.Position;
						}
						else
						{
							targetPos = npcEntity10.savePos;
						}
						break;
					}
				}
				break;
			}
			case EntrustEventPrototype.EntrustEventType.EET_Gotopos:
				if (CanFinishEntrust(m_CurrentEntrustEventId) && m_UnitEntity != null)
				{
					targetPos = m_UnitEntity.savePos;
					if (m_UnitEntity.m_UnitController != null)
					{
						targetPos = m_UnitEntity.m_UnitController.Position;
					}
				}
				else if (m_CurrentEntrustEvent.eventAcceptAction.targetPos != null)
				{
					float x = m_CurrentEntrustEvent.eventAcceptAction.targetPos.x;
					float y = m_CurrentEntrustEvent.eventAcceptAction.targetPos.y;
					float z = m_CurrentEntrustEvent.eventAcceptAction.targetPos.z;
					targetPos = new Vector3(x, y, z);
				}
				break;
			case EntrustEventPrototype.EntrustEventType.EET_UseLiveSkillTime:
				if (m_UnitEntity != null)
				{
					targetPos = m_UnitEntity.savePos;
					if (m_UnitEntity.m_UnitController != null)
					{
						targetPos = m_UnitEntity.m_UnitController.Position;
					}
				}
				break;
			case EntrustEventPrototype.EntrustEventType.EET_ChuanHuaSuiJiNPCByLevel:
				if (m_WaitEntrustTargetNpcId <= 0)
				{
					break;
				}
				if (CanFinishEntrust(m_CurrentEntrustEventId) && m_UnitEntity != null)
				{
					targetPos = m_UnitEntity.savePos;
					if (m_UnitEntity.m_UnitController != null)
					{
						targetPos = m_UnitEntity.m_UnitController.Position;
					}
				}
				else if (WorldManager.Instance.GetEntity(m_WaitEntrustTargetNpcId) is NpcEntity npcEntity5)
				{
					targetPos = npcEntity5.savePos;
					if (npcEntity5.m_UnitController != null)
					{
						targetPos = npcEntity5.m_UnitController.Position;
					}
					if (checkNpcIsTargetPo != null && checkNpcIsTargetPo.npcEntity == npcEntity5)
					{
						checkNpcIsTargetPo.isTarget = true;
					}
				}
				break;
			case EntrustEventPrototype.EntrustEventType.EET_HaveRandomItemByLevel:
				if (m_UnitEntity != null)
				{
					targetPos = m_UnitEntity.savePos;
					if (m_UnitEntity.m_UnitController != null)
					{
						targetPos = m_UnitEntity.m_UnitController.Position;
					}
				}
				break;
			case EntrustEventPrototype.EntrustEventType.EET_ChuandiWupingByLevel:
				if (m_WaitEntrustTargetNpcId <= 0)
				{
					break;
				}
				if (CanFinishEntrust(m_CurrentEntrustEventId) && m_UnitEntity != null)
				{
					targetPos = m_UnitEntity.savePos;
					if (m_UnitEntity.m_UnitController != null)
					{
						targetPos = m_UnitEntity.m_UnitController.Position;
					}
				}
				else if (WorldManager.Instance.GetEntity(m_WaitEntrustTargetNpcId) is NpcEntity npcEntity9)
				{
					targetPos = npcEntity9.savePos;
					if (npcEntity9.m_UnitController != null)
					{
						targetPos = npcEntity9.m_UnitController.Position;
					}
					if (checkNpcIsTargetPo != null && checkNpcIsTargetPo.npcEntity == npcEntity9)
					{
						checkNpcIsTargetPo.isTarget = true;
					}
				}
				break;
			case EntrustEventPrototype.EntrustEventType.EET_JiShaRandomNpcByLevel:
				if (m_WaitEntrustTargetNpcId <= 0)
				{
					break;
				}
				if (CanFinishEntrust(m_CurrentEntrustEventId) && m_UnitEntity != null)
				{
					targetPos = m_UnitEntity.savePos;
					if (m_UnitEntity.m_UnitController != null)
					{
						targetPos = m_UnitEntity.m_UnitController.Position;
					}
				}
				else if (WorldManager.Instance.GetEntity(m_WaitEntrustTargetNpcId) is NpcEntity npcEntity3)
				{
					targetPos = npcEntity3.savePos;
					if (npcEntity3.m_UnitController != null)
					{
						targetPos = npcEntity3.m_UnitController.Position;
					}
					if (checkNpcIsTargetPo != null && checkNpcIsTargetPo.npcEntity == npcEntity3)
					{
						checkNpcIsTargetPo.isTarget = true;
					}
				}
				break;
			case EntrustEventPrototype.EntrustEventType.EET_QieCuoRandomNpcByLevel:
				if (m_WaitEntrustTargetNpcId <= 0)
				{
					break;
				}
				if (CanFinishEntrust(m_CurrentEntrustEventId) && m_UnitEntity != null)
				{
					targetPos = m_UnitEntity.savePos;
					if (m_UnitEntity.m_UnitController != null)
					{
						targetPos = m_UnitEntity.m_UnitController.Position;
					}
				}
				else if (WorldManager.Instance.GetEntity(m_WaitEntrustTargetNpcId) is NpcEntity npcEntity)
				{
					targetPos = npcEntity.savePos;
					if (npcEntity.m_UnitController != null)
					{
						targetPos = npcEntity.m_UnitController.Position;
					}
					if (checkNpcIsTargetPo != null && checkNpcIsTargetPo.npcEntity == npcEntity)
					{
						checkNpcIsTargetPo.isTarget = true;
					}
				}
				break;
			case EntrustEventPrototype.EntrustEventType.EET_ReadRandomBookByLevel:
				if (m_UnitEntity != null)
				{
					targetPos = m_UnitEntity.savePos;
					if (m_UnitEntity.m_UnitController != null)
					{
						targetPos = m_UnitEntity.m_UnitController.Position;
					}
				}
				break;
			case EntrustEventPrototype.EntrustEventType.EET_QingJiaoByLevel:
				if (m_WaitEntrustTargetNpcId <= 0)
				{
					break;
				}
				if (CanFinishEntrust(m_CurrentEntrustEventId) && m_UnitEntity != null)
				{
					targetPos = m_UnitEntity.savePos;
					if (m_UnitEntity.m_UnitController != null)
					{
						targetPos = m_UnitEntity.m_UnitController.Position;
					}
				}
				else if (WorldManager.Instance.GetEntity(m_WaitEntrustTargetNpcId) is NpcEntity npcEntity7)
				{
					targetPos = npcEntity7.savePos;
					if (npcEntity7.m_UnitController != null)
					{
						targetPos = npcEntity7.m_UnitController.Position;
					}
					if (checkNpcIsTargetPo != null && checkNpcIsTargetPo.npcEntity == npcEntity7)
					{
						checkNpcIsTargetPo.isTarget = true;
					}
				}
				break;
			case EntrustEventPrototype.EntrustEventType.EET_BiDouByLevel:
				if (m_WaitEntrustTargetNpcId <= 0)
				{
					break;
				}
				if (CanFinishEntrust(m_CurrentEntrustEventId) && m_UnitEntity != null)
				{
					targetPos = m_UnitEntity.savePos;
					if (m_UnitEntity.m_UnitController != null)
					{
						targetPos = m_UnitEntity.m_UnitController.Position;
					}
				}
				else if (WorldManager.Instance.GetEntity(m_WaitEntrustTargetNpcId) is NpcEntity npcEntity4)
				{
					targetPos = npcEntity4.savePos;
					if (npcEntity4.m_UnitController != null)
					{
						targetPos = npcEntity4.m_UnitController.Position;
					}
					if (checkNpcIsTargetPo != null && checkNpcIsTargetPo.npcEntity == npcEntity4)
					{
						checkNpcIsTargetPo.isTarget = true;
					}
				}
				break;
			case EntrustEventPrototype.EntrustEventType.EET_ZhiDianByLevel:
				if (m_WaitEntrustTargetNpcId <= 0)
				{
					break;
				}
				if (CanFinishEntrust(m_CurrentEntrustEventId) && m_UnitEntity != null)
				{
					targetPos = m_UnitEntity.savePos;
					if (m_UnitEntity.m_UnitController != null)
					{
						targetPos = m_UnitEntity.m_UnitController.Position;
					}
				}
				else if (WorldManager.Instance.GetEntity(m_WaitEntrustTargetNpcId) is NpcEntity npcEntity6)
				{
					targetPos = npcEntity6.savePos;
					if (npcEntity6.m_UnitController != null)
					{
						targetPos = npcEntity6.m_UnitController.Position;
					}
					if (checkNpcIsTargetPo != null && checkNpcIsTargetPo.npcEntity == npcEntity6)
					{
						checkNpcIsTargetPo.isTarget = true;
					}
				}
				break;
			case EntrustEventPrototype.EntrustEventType.EET_NaQuWuPingByLevel:
				if (m_WaitEntrustTargetNpcId <= 0)
				{
					break;
				}
				if (CanFinishEntrust(m_CurrentEntrustEventId) && m_UnitEntity != null)
				{
					targetPos = m_UnitEntity.savePos;
					if (m_UnitEntity.m_UnitController != null)
					{
						targetPos = m_UnitEntity.m_UnitController.Position;
					}
				}
				else if (WorldManager.Instance.GetEntity(m_WaitEntrustTargetNpcId) is NpcEntity npcEntity8)
				{
					targetPos = npcEntity8.savePos;
					if (npcEntity8.m_UnitController != null)
					{
						targetPos = npcEntity8.m_UnitController.Position;
					}
					if (checkNpcIsTargetPo != null && checkNpcIsTargetPo.npcEntity == npcEntity8)
					{
						checkNpcIsTargetPo.isTarget = true;
					}
				}
				break;
			case EntrustEventPrototype.EntrustEventType.EET_ZhiZuoItemToNpc:
				if (m_WaitEntrustTargetNpcId > 0 && WorldManager.Instance.GetEntity(m_WaitEntrustTargetNpcId) is NpcEntity npcEntity2)
				{
					targetPos = npcEntity2.savePos;
					if (npcEntity2.m_UnitController != null)
					{
						targetPos = npcEntity2.m_UnitController.Position;
					}
					if (checkNpcIsTargetPo != null && checkNpcIsTargetPo.npcEntity == npcEntity2)
					{
						checkNpcIsTargetPo.isTarget = true;
					}
				}
				break;
			case EntrustEventPrototype.EntrustEventType.EET_UseItems:
				if (CanFinishEntrust(m_CurrentEntrustEventId) && m_UnitEntity != null)
				{
					targetPos = m_UnitEntity.savePos;
					if (m_UnitEntity.m_UnitController != null)
					{
						targetPos = m_UnitEntity.m_UnitController.Position;
					}
				}
				break;
			}
		}
		if (targetPos != Vector3.zero)
		{
			m_CachedTargetPos = targetPos;
			m_CachedTargetPosTime = Time.time;
			return true;
		}
		return false;
	}

	public static string GetMuBiaoDes(EntrustInfo entrustInfo)
	{
		EntrustEventPrototype infoById = EntrustEventPrototype.GetInfoById(entrustInfo.m_EntrustId);
		string str = Stringlang.GetStr(infoById.mubiaoDes);
		string str2 = Stringlang.GetStr(infoById.mubiaoDesCanfinish);
		if (!string.IsNullOrEmpty(str) || !string.IsNullOrEmpty(str2))
		{
			if (entrustInfo.m_WaitEntrustTargetItemId > 0 && ItemPrototype.mTemplateList.TryGetValue(entrustInfo.m_WaitEntrustTargetItemId, out var value))
			{
				DataManager.m_ReplaceIStr = DataManager.UnderLine(DataManager.Color(DataManager.LinkItem(Stringlang.GetStr(value.nameId), value.itemId.ToString()), "f46e34"));
			}
			if (entrustInfo.m_WaitEntrustTargetNpcId > 0)
			{
				if (WorldManager.Instance.GetEntity(entrustInfo.m_WaitEntrustTargetNpcId) is NpcEntity npcEntity && !string.IsNullOrEmpty(npcEntity.GetNpcName()))
				{
					DataManager.m_ReplaceEStr = DataManager.UnderLine(DataManager.Color(DataManager.LinkNpc(npcEntity.GetNpcName(), npcEntity.guid.ToString()), "f46e34"));
				}
			}
			else if (WorldManager.Instance.GetEntity(entrustInfo.m_NpcId) is NpcEntity npcEntity2 && !string.IsNullOrEmpty(npcEntity2.GetNpcName()))
			{
				DataManager.m_ReplaceEStr = DataManager.UnderLine(DataManager.Color(DataManager.LinkNpc(npcEntity2.GetNpcName(), npcEntity2.guid.ToString()), "f46e34"));
			}
			if (WorldManager.Instance.GetEntity(entrustInfo.m_NpcId, mbFromUI: true) is NpcEntity npcEntity3)
			{
				DataManager.m_ReplaceAStr = DataManager.UnderLine(DataManager.Color(DataManager.LinkNpc(npcEntity3.GetNpcName(), npcEntity3.guid.ToString()), "f46e34"));
				if (npcEntity3.IsDead() && Debuger.EnableLog)
				{
					Debuger.LogError($"id为{entrustInfo.m_NpcId}的npc死亡！");
				}
			}
			else if (Debuger.EnableLog)
			{
				Debuger.LogError($"id为{entrustInfo.m_NpcId}的npc不存在！");
			}
			if (entrustInfo.m_WaitEntrustTargetItemCount > 0)
			{
				DataManager.m_ReplaceNStr = entrustInfo.m_WaitEntrustTargetItemCount.ToString();
			}
			string text = "";
			text = ((!entrustInfo.m_CanFinish) ? str : str2);
			if (text.Contains("｛"))
			{
				text = text.Replace("｛", "{");
			}
			if (text.Contains("｝"))
			{
				text = text.Replace("｝", "}");
			}
			text = DataManager.ParseString(null, text);
			DataManager.m_ReplaceIStr = "";
			DataManager.m_ReplaceEStr = "";
			DataManager.m_ReplaceAStr = "";
			DataManager.m_ReplaceNStr = "";
			Match match = Regex.Match(text, "\\{NPCID:(\\d+)\\}");
			if (match.Success && match.Groups.Count >= 2 && int.TryParse(match.Groups[1].Value, out var result))
			{
				if (WorldManager.Instance.GetEntity(result, mbFromUI: true) is NpcEntity npcEntity4)
				{
					string newValue = DataManager.UnderLine(DataManager.Color(DataManager.LinkNpc(npcEntity4.GetNpcName(), npcEntity4.guid.ToString()), "f46e34"));
					text = text.Replace(match.Groups[0].Value, newValue);
					if (npcEntity4.IsDead() && Debuger.EnableLog)
					{
						Debuger.LogError($"id为{result}的npc死亡！");
					}
				}
				else if (Debuger.EnableLog)
				{
					Debuger.LogError($"id为{result}的npc不存在！");
				}
			}
			if (text.Contains("｛"))
			{
				text = text.Replace("｛", "{");
			}
			if (text.Contains("｝"))
			{
				text = text.Replace("｝", "}");
			}
			if (text.Contains("{WaitEntrustTargetItemCount}"))
			{
				text = text.Replace("{WaitEntrustTargetItemCount}", entrustInfo.m_WaitEntrustTargetItemCount.ToString());
			}
			if (text.Contains("{HaveWaitEntrustTargetItemCount}") && WorldManager.Instance != null && WorldManager.Instance.m_PlayerEntity != null)
			{
				text = text.Replace("{HaveWaitEntrustTargetItemCount}", WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(entrustInfo.m_WaitEntrustTargetItemId).ToString());
			}
			if (text.Contains("{WaitEntrustTargetNpcId:0:1}"))
			{
				NpcEntity npcEntity5 = WorldManager.Instance.GetEntity(entrustInfo.m_WaitEntrustTargetNpcId) as NpcEntity;
				string newValue2 = "0";
				if (npcEntity5 == null || npcEntity5.IsDead())
				{
					newValue2 = "1";
				}
				text = text.Replace("{WaitEntrustTargetNpcId:0:1}", newValue2);
			}
			if (text.Contains("{WaitLifeSkillUseAttritypeName}"))
			{
				string newValue3 = "";
				if (entrustInfo.m_WaitLifeSkillUseAttritype < LocalStringArray.m_AttrName.Length)
				{
					newValue3 = LocalStringArray.m_AttrName[entrustInfo.m_WaitLifeSkillUseAttritype];
				}
				text = text.Replace("{WaitLifeSkillUseAttritypeName}", newValue3);
			}
			if (text.Contains("{HaveWaitLifeSkillUseAttritypeCount}"))
			{
				string newValue4 = "0";
				if (m_LifeSkillUseCount.TryGetValue(entrustInfo.m_WaitLifeSkillUseAttritype, out var value2))
				{
					newValue4 = value2.ToString();
				}
				text = text.Replace("{HaveWaitLifeSkillUseAttritypeCount}", newValue4);
			}
			while (text.Contains("{WaitLifeSkillUseAttritypeCount}"))
			{
				string newValue5 = entrustInfo.m_WaitLifeSkillUseAttritypeCount.ToString();
				text = text.Replace("{WaitLifeSkillUseAttritypeCount}", newValue5);
			}
			if (text.Contains("{WaitEntrustTargetItemMatchCount}"))
			{
				string newValue6 = entrustInfo.m_WaitEntrustTargetItemMatchCount.ToString();
				text = text.Replace("{WaitEntrustTargetItemMatchCount}", newValue6);
			}
			if (text.Contains("{WaitEntrustKillNpcSwapointIdCount}"))
			{
				string newValue7 = entrustInfo.m_WaitEntrustKillNpcSwapointIdCount.ToString();
				text = text.Replace("{WaitEntrustKillNpcSwapointIdCount}", newValue7);
			}
			if (text.Contains("{IsCanFinish:0:1}"))
			{
				text = text.Replace("{IsCanFinish:0:1}", (entrustInfo.m_CanFinish ? 1 : 0).ToString());
			}
			if (text.Contains("{m_WaitEntrustKillNpcOriginSwapointId}"))
			{
				string newValue8 = "";
				if (entrustInfo.m_EntrustManager != null && entrustInfo.m_EntrustManager.m_WaitEntrustKillNpcOriginSwapointId != 0)
				{
					SpawnPointPrototype infoById2 = SpawnPointPrototype.GetInfoById(entrustInfo.m_EntrustManager.m_WaitEntrustKillNpcOriginSwapointId);
					if (infoById2 != null)
					{
						newValue8 = $"({(int)infoById2.x},{(int)infoById2.z})";
					}
				}
				text = text.Replace("{m_WaitEntrustKillNpcOriginSwapointId}", newValue8);
			}
			if (text.Contains("{GetZhiYingTargetPos}"))
			{
				string newValue9 = "";
				if (entrustInfo.m_EntrustManager != null && entrustInfo.m_EntrustManager.GetZhiYingTargetPos(out var targetPos, fromCache: true))
				{
					newValue9 = $"{(int)targetPos.x},{(int)targetPos.z}";
				}
				text = text.Replace("{GetZhiYingTargetPos}", newValue9);
			}
			return text;
		}
		return "";
	}

	private bool OnEvent(MPEventArgs args)
	{
		switch (args.Type)
		{
		case MPETypes.WINED_NPC:
		case MPETypes.KILLED_NPC:
			if (args.Params.Count > 0 && args.Params[0] is NpcController)
			{
				NpcController npcController = args.Params[0] as NpcController;
				if (m_CurrentEntrustEvent != null && m_CurrentEntrustEvent.eventType == 22)
				{
					m_EntrustKillDiDuiNpc.Add(npcController.m_Entity.m_NpcPrototype.id);
				}
			}
			break;
		case MPETypes.COMPARE_NPC:
			if (args.Params.Count >= 2 && args.Params[0] is bool && args.Params[1] is NpcEntity)
			{
				bool qieCuoSuccess = (bool)args.Params[0];
				NpcEntity npcEntity = args.Params[1] as NpcEntity;
				if (m_CurrentEntrustEvent != null && m_CurrentEntrustEvent.eventType == 9 && m_NeedQieCuoNpcId == npcEntity.guid)
				{
					m_QieCuoSuccess = qieCuoSuccess;
					m_QieCuoFinished = true;
				}
			}
			break;
		}
		return true;
	}

	public void CheckGroup()
	{
		if (m_WaitingAcceptEntrustEventId > 0)
		{
			EntrustEventPrototype infoById = EntrustEventPrototype.GetInfoById(m_WaitingAcceptEntrustEventId);
			if (infoById.group > 0 && Singleton<EntrustGlobalManager>.Instance.m_FinishedGroups.Contains(infoById.group))
			{
				m_WaitingAcceptEntrustEventId = 0L;
			}
		}
	}

	public void Save(JsonWriterWrap entityData)
	{
		JsonWriterWrap jsonWriterWrap = entityData.NewJsonData("entrustData");
		jsonWriterWrap.WriteObjectStart();
		jsonWriterWrap.WriteProperty("x", "x");
		if (m_CurrentEntrustEventId != 0L)
		{
			jsonWriterWrap.WriteProperty(Tools.GetGameSaveKey(this, "m_CurrentEntrustEventId"), m_CurrentEntrustEventId);
		}
		if (m_CurrentEntrustLevel != 0)
		{
			jsonWriterWrap.WriteProperty(Tools.GetGameSaveKey(this, "m_CurrentEntrustLevel"), m_CurrentEntrustLevel);
		}
		if (m_FinisedFixedEntrustIds.Count > 0)
		{
			jsonWriterWrap.WritePropertyJson(Tools.GetGameSaveKey(this, "m_FinisedFixedEntrustIds"), m_FinisedFixedEntrustIds);
		}
		if (m_LoopEventFinishedTime.Count > 0)
		{
			jsonWriterWrap.WritePropertyJson("m_LoopEventFinishedTime", m_LoopEventFinishedTime);
		}
		if (m_EventFinishedTimeByAreaEvent.Count > 0)
		{
			jsonWriterWrap.WritePropertyJson("m_EventFinishedTimeByAreaEvent", m_EventFinishedTimeByAreaEvent);
		}
		if (m_CurrentEntrustAcceptTime != 0.0)
		{
			jsonWriterWrap.WriteProperty("m_CurrentEntrustAcceptTime", m_CurrentEntrustAcceptTime.ToString("F1"));
		}
		if (m_ChatDialogIds.Count > 0)
		{
			jsonWriterWrap.WritePropertyJson("m_ChatDialogIds", m_ChatDialogIds);
		}
		if (m_GetItemIds.Count > 0)
		{
			jsonWriterWrap.WritePropertyJson("m_GetItemIds", m_GetItemIds);
		}
		if (m_WaitEntrustTargetNpcId != 0L)
		{
			jsonWriterWrap.WriteProperty("m_WaitEntrustTargetNpcId", m_WaitEntrustTargetNpcId);
			if (m_dynamicRefreshNpc)
			{
				jsonWriterWrap.WriteProperty("m_dynamicRefreshNpc", m_dynamicRefreshNpc);
				jsonWriterWrap.WriteProperty("m_spawnPointId", m_spawnPointId);
			}
		}
		if (m_WaitEntrustTargetItemId != 0L)
		{
			jsonWriterWrap.WriteProperty("m_WaitEntrustTargetItmeId", m_WaitEntrustTargetItemId);
		}
		if (m_WaitEntrustFromNpcId != 0L)
		{
			jsonWriterWrap.WriteProperty("m_WaitEntrustFromNpcId", m_WaitEntrustFromNpcId);
		}
		if (m_WaitEntrustTargetDialogId != 0)
		{
			jsonWriterWrap.WriteProperty("m_WaitEntrustTargetDialogId", m_WaitEntrustTargetDialogId);
		}
		if (m_WaitEntrustDialogId != 0)
		{
			jsonWriterWrap.WriteProperty("m_WaitEntrustDialog", m_WaitEntrustDialogId);
		}
		if (m_WaitEntrustRandomItemId != 0L)
		{
			jsonWriterWrap.WriteProperty("m_WaitEntrustRandomItemId", m_WaitEntrustRandomItemId);
		}
		if (m_WaitEntrustRandomItemIdCount != 0)
		{
			jsonWriterWrap.WriteProperty("m_WaitEntrustRandomItemIdCount", m_WaitEntrustRandomItemIdCount);
		}
		if (m_WaitEntrustGiveItemId != 0L)
		{
			jsonWriterWrap.WriteProperty("m_WaitEntrustGiveItemId", m_WaitEntrustGiveItemId);
		}
		if (m_WaitEntrustGiveItemCount != 0)
		{
			jsonWriterWrap.WriteProperty("m_WaitEntrustGiveItemCount", m_WaitEntrustGiveItemCount);
		}
		if (m_WaitEntrustGiveItemDialogId != 0)
		{
			jsonWriterWrap.WriteProperty("m_WaitEntrustGiveItemDialogId", m_WaitEntrustGiveItemDialogId);
		}
		if (m_GaveItemIdCount.Count > 0)
		{
			jsonWriterWrap.WritePropertyJson("m_GaveItemIdCount", m_GaveItemIdCount);
		}
		if (m_WaitEntrustRemoveItemId != 0L)
		{
			jsonWriterWrap.WriteProperty("m_WaitEntrustRemoveItemId", m_WaitEntrustRemoveItemId);
		}
		if (m_WaitEntrustRemoveItemCount != 0)
		{
			jsonWriterWrap.WriteProperty("m_WaitEntrustRemoveItemCount", m_WaitEntrustRemoveItemCount);
		}
		if (m_WaitEntrustRemoveItemId_HaveDialogId != 0)
		{
			jsonWriterWrap.WriteProperty("m_WaitEntrustRemoveItemId_HaveDialogId", m_WaitEntrustRemoveItemId_HaveDialogId);
		}
		if (m_WaitEntrustRemoveItemId_HaveNotDialogId != 0)
		{
			jsonWriterWrap.WriteProperty("m_WaitEntrustRemoveItemId_HaveNotDialogId", m_WaitEntrustRemoveItemId_HaveNotDialogId);
		}
		if (m_WaitPlayerZhiZuoItemId != 0L)
		{
			jsonWriterWrap.WriteProperty("m_WaitPlayerZhiZuoItemId", m_WaitPlayerZhiZuoItemId);
		}
		if (m_PlayerZhiZuoItemIds.Count > 0)
		{
			jsonWriterWrap.WritePropertyJson("m_PlayerZhiZuoItemIds", m_PlayerZhiZuoItemIds);
		}
		if (m_WaitPlayerUseItemIds.Count > 0)
		{
			jsonWriterWrap.WritePropertyJson("m_WaitPlayerUseItemIds", m_WaitPlayerUseItemIds);
		}
		if (m_WaitPlayerUseItemsCount.Count > 0)
		{
			jsonWriterWrap.WritePropertyJson("m_WaitPlayerUseItemsCount", m_WaitPlayerUseItemsCount);
		}
		if (m_WaitPlayerUsedItemsCount.Count > 0)
		{
			jsonWriterWrap.WritePropertyJson("m_WaitPlayerUsedItemsCount", m_WaitPlayerUsedItemsCount);
		}
		if (m_RandomQuestResult)
		{
			jsonWriterWrap.WriteProperty("m_RandomQuestResult", m_RandomQuestResult);
		}
		if (m_ReadedBookCount.Count > 0)
		{
			jsonWriterWrap.WritePropertyJson("m_ReadedBookCount", m_ReadedBookCount);
		}
		if (m_QingJiaoSuccess)
		{
			jsonWriterWrap.WriteProperty("m_QingJiaoSuccess", m_QingJiaoSuccess);
		}
		if (m_BiDouSuccess)
		{
			jsonWriterWrap.WriteProperty("m_BiDouSuccess", m_BiDouSuccess);
		}
		if (m_ZhiDianSuccess)
		{
			jsonWriterWrap.WriteProperty("m_ZhiDianSuccess", m_ZhiDianSuccess);
		}
		if (m_LastEntrustRefreshTime != 0.0)
		{
			jsonWriterWrap.WriteProperty(Tools.GetGameSaveKey(this, "m_LastEntrustRefreshTime"), m_LastEntrustRefreshTime.ToString("F1"));
		}
		if (m_LastEntrustFinisedTime != 0.0)
		{
			jsonWriterWrap.WriteProperty("m_LastEntrustFinisedTime", m_LastEntrustFinisedTime.ToString("F1"));
		}
		if (m_WaitingAcceptEntrustEventId != 0L)
		{
			jsonWriterWrap.WriteProperty(Tools.GetGameSaveKey(this, "m_WaitingAcceptEntrustEventId"), m_WaitingAcceptEntrustEventId);
		}
		if (m_WaitEntrustKillNpcOriginSwapointId != 0)
		{
			jsonWriterWrap.WriteProperty("m_WaitEntrustKillNpcOriginSwapointId", m_WaitEntrustKillNpcOriginSwapointId);
		}
		if (m_WaitEntrustKillNpcSwapointId != 0L)
		{
			jsonWriterWrap.WriteProperty("m_WaitEntrustKillNpcSwapointId", m_WaitEntrustKillNpcSwapointId);
		}
		if (m_WaitEntrustKillNpcSwapointIdCount != 0)
		{
			jsonWriterWrap.WriteProperty("m_WaitEntrustKillNpcSwapointIdCount", m_WaitEntrustKillNpcSwapointIdCount);
		}
		if (m_BeStealItemAndTime.Count > 0)
		{
			jsonWriterWrap.WritePropertyJson("m_BeStealItemAndTime", m_BeStealItemAndTime);
		}
		if (m_DirectChatWeituo)
		{
			jsonWriterWrap.WriteProperty("m_DirectChatWeituo", m_DirectChatWeituo);
		}
		if (m_EntrustKillDiDuiNpc.Count > 0)
		{
			jsonWriterWrap.WritePropertyJson("m_EntrustKillDiDuiNpc", m_EntrustKillDiDuiNpc);
		}
		if (m_EntrustChangedDiDuiNpc.Count > 0)
		{
			jsonWriterWrap.WritePropertyJson("m_EntrustChangedDiDuiNpc", m_EntrustChangedDiDuiNpc);
		}
		if (m_NeedQieCuoNpcId != 0L)
		{
			jsonWriterWrap.WriteProperty("m_NeedQieCuoNpcId", m_NeedQieCuoNpcId);
		}
		if (m_QieCuoFinished)
		{
			jsonWriterWrap.WriteProperty("m_QieCuoFinished", m_QieCuoFinished);
		}
		if (m_QieCuoSuccess)
		{
			jsonWriterWrap.WriteProperty("m_QieCuoSuccess", m_QieCuoSuccess);
		}
		if (m_EntrustBeAttackSectNpcId != 0L)
		{
			jsonWriterWrap.WriteProperty("m_EntrustBeAttackSectNpcId", m_EntrustBeAttackSectNpcId);
		}
		if (m_WaitLifeSkillUseAttritype != 0)
		{
			jsonWriterWrap.WriteProperty("m_WaitLifeSkillUseAttritype", m_WaitLifeSkillUseAttritype);
		}
		if (m_WaitLifeSkillUseAttritypeCount != 0)
		{
			jsonWriterWrap.WriteProperty("m_WaitLifeSkillUseAttritypeCount", m_WaitLifeSkillUseAttritypeCount);
		}
		if (m_RewardItems.Count > 0)
		{
			jsonWriterWrap.WriteProperty("m_RewardItems_Count", m_RewardItems.Count);
			for (int i = 0; i < m_RewardItems.Count; i++)
			{
				JsonWriterWrap jsonWriterWrap2 = jsonWriterWrap.NewJsonData("m_RewardItems_" + i);
				jsonWriterWrap2.WriteObjectStart();
				m_RewardItems[i].Save(jsonWriterWrap2);
				jsonWriterWrap2.WriteEndObject();
			}
		}
		if (m_RewardAttris.Count > 0)
		{
			jsonWriterWrap.WritePropertyJson("m_RewardAttris", m_RewardAttris);
		}
		if (ZhuiZong)
		{
			jsonWriterWrap.WriteProperty("m_ZuiZhong", ZhuiZong);
		}
		if (m_FromMenPaiId > 0)
		{
			jsonWriterWrap.WriteProperty("m_FromMenPaiId", m_FromMenPaiId);
		}
		if (m_FromMenPaiNpcId > 0)
		{
			jsonWriterWrap.WriteProperty("m_FromMenPaiNpcId", m_FromMenPaiNpcId);
		}
		if (m_MenPaiEntrustYear > 0)
		{
			jsonWriterWrap.WriteProperty("m_MenPaiEntrustYear", m_MenPaiEntrustYear);
		}
		if (m_MenPaiEntrustMonth > 0)
		{
			jsonWriterWrap.WriteProperty("m_MenPaiEntrustMonth", m_MenPaiEntrustMonth);
		}
		if (m_MenPaiEntrustDay > 0)
		{
			jsonWriterWrap.WriteProperty("m_MenPaiEntrustDay", m_MenPaiEntrustDay);
		}
		if (m_IsZhiYing)
		{
			jsonWriterWrap.WriteProperty("m_IsZhiYing", m_IsZhiYing);
		}
		jsonWriterWrap.WriteEndObject();
		if (m_VirtualEvent != null)
		{
			JsonWriterWrap jsonWriterWrap3 = entityData.NewJsonData("m_VirtualEvent");
			jsonWriterWrap3.WriteObjectStart();
			m_VirtualEvent.Save(jsonWriterWrap3);
			jsonWriterWrap3.WriteEndObject();
		}
	}

	public void Load(JsonData entityData)
	{
		IsLoadComplete = false;
		if (entityData.ContainsKey("entrustData"))
		{
			JsonData jsonData = entityData["entrustData"];
			if (jsonData.ContainsKey(Tools.GetGameSaveKey(this, "m_CurrentEntrustEventId")))
			{
				m_CurrentEntrustEventId = (int)jsonData[Tools.GetGameSaveKey(this, "m_CurrentEntrustEventId")];
				EntrustEventPrototype.mTemplateList.TryGetValue(m_CurrentEntrustEventId, out m_CurrentEntrustEvent);
			}
			if (jsonData.ContainsKey(Tools.GetGameSaveKey(this, "m_CurrentEntrustLevel")))
			{
				m_CurrentEntrustLevel = (int)jsonData[Tools.GetGameSaveKey(this, "m_CurrentEntrustLevel")];
			}
			if (jsonData.ContainsKey(Tools.GetGameSaveKey(this, "m_FinisedFixedEntrustIds")))
			{
				m_FinisedFixedEntrustIds = JsonMapper.ToObject<List<long>>(jsonData[Tools.GetGameSaveKey(this, "m_FinisedFixedEntrustIds")].ToString());
			}
			if (jsonData.ContainsKey("m_LoopEventFinishedTime"))
			{
				m_LoopEventFinishedTime = JsonMapper.ToObject<Dictionary<long, float>>(jsonData["m_LoopEventFinishedTime"].ToString());
			}
			if (jsonData.ContainsKey("m_EventFinishedTimeByAreaEvent"))
			{
				m_EventFinishedTimeByAreaEvent = JsonMapper.ToObject<Dictionary<long, float>>(jsonData["m_EventFinishedTimeByAreaEvent"].ToString());
			}
			if (jsonData.ContainsKey("m_CurrentEntrustAcceptTime"))
			{
				m_CurrentEntrustAcceptTime = double.Parse(jsonData["m_CurrentEntrustAcceptTime"].ToString());
			}
			if (jsonData.ContainsKey("m_ChatDialogIds"))
			{
				m_ChatDialogIds = JsonMapper.ToObject<List<long>>(jsonData["m_ChatDialogIds"].ToString());
			}
			if (jsonData.ContainsKey("m_GetItemIds"))
			{
				m_GetItemIds = JsonMapper.ToObject<List<long>>(jsonData["m_GetItemIds"].ToString());
			}
			if (jsonData.ContainsKey("m_WaitEntrustTargetNpcId"))
			{
				m_WaitEntrustTargetNpcId = (int)jsonData["m_WaitEntrustTargetNpcId"];
				if (jsonData.ContainsKey("m_dynamicRefreshNpc"))
				{
					m_dynamicRefreshNpc = (bool)jsonData["m_dynamicRefreshNpc"];
					if (jsonData.ContainsKey("m_spawnPointId"))
					{
						m_spawnPointId = (int)jsonData["m_spawnPointId"];
					}
				}
			}
			if (jsonData.ContainsKey("m_WaitEntrustTargetItmeId"))
			{
				m_WaitEntrustTargetItemId = (int)jsonData["m_WaitEntrustTargetItmeId"];
			}
			if (jsonData.ContainsKey("m_WaitEntrustFromNpcId"))
			{
				m_WaitEntrustFromNpcId = (int)jsonData["m_WaitEntrustFromNpcId"];
			}
			if (jsonData.ContainsKey("m_WaitEntrustTargetDialogId"))
			{
				m_WaitEntrustTargetDialogId = (int)jsonData["m_WaitEntrustTargetDialogId"];
			}
			if (jsonData.ContainsKey("m_WaitEntrustGiveItemId"))
			{
				m_WaitEntrustGiveItemId = (int)jsonData["m_WaitEntrustGiveItemId"];
			}
			if (jsonData.ContainsKey("m_WaitEntrustGiveItemCount"))
			{
				m_WaitEntrustGiveItemCount = (int)jsonData["m_WaitEntrustGiveItemCount"];
			}
			if (jsonData.ContainsKey("m_WaitEntrustGiveItemDialogId"))
			{
				m_WaitEntrustGiveItemDialogId = (int)jsonData["m_WaitEntrustGiveItemDialogId"];
			}
			if (jsonData.ContainsKey("m_GaveItemIdCount"))
			{
				m_GaveItemIdCount = JsonMapper.ToObject<Dictionary<long, int>>(jsonData["m_GaveItemIdCount"].ToString());
			}
			if (jsonData.ContainsKey("m_WaitEntrustDialog"))
			{
				m_WaitEntrustDialogId = (int)jsonData["m_WaitEntrustDialog"];
			}
			if (jsonData.ContainsKey("m_WaitEntrustRandomItemId"))
			{
				m_WaitEntrustRandomItemId = (int)jsonData["m_WaitEntrustRandomItemId"];
			}
			if (jsonData.ContainsKey("m_WaitEntrustRandomItemIdCount"))
			{
				m_WaitEntrustRandomItemIdCount = (int)jsonData["m_WaitEntrustRandomItemIdCount"];
			}
			if (jsonData.ContainsKey("m_WaitEntrustRemoveItemId"))
			{
				m_WaitEntrustRemoveItemId = (int)jsonData["m_WaitEntrustRemoveItemId"];
			}
			if (jsonData.ContainsKey("m_WaitEntrustRemoveItemCount"))
			{
				m_WaitEntrustRemoveItemCount = (int)jsonData["m_WaitEntrustRemoveItemCount"];
			}
			if (jsonData.ContainsKey("m_WaitEntrustRemoveItemId_HaveDialogId"))
			{
				m_WaitEntrustRemoveItemId_HaveDialogId = (int)jsonData["m_WaitEntrustRemoveItemId_HaveDialogId"];
			}
			if (jsonData.ContainsKey("m_WaitEntrustRemoveItemId_HaveNotDialogId"))
			{
				m_WaitEntrustRemoveItemId_HaveNotDialogId = (int)jsonData["m_WaitEntrustRemoveItemId_HaveNotDialogId"];
			}
			if (jsonData.ContainsKey("m_WaitPlayerZhiZuoItemId"))
			{
				m_WaitPlayerZhiZuoItemId = (int)jsonData["m_WaitPlayerZhiZuoItemId"];
			}
			if (jsonData.ContainsKey("m_PlayerZhiZuoItemIds"))
			{
				m_PlayerZhiZuoItemIds = JsonMapper.ToObject<List<long>>(jsonData["m_PlayerZhiZuoItemIds"].ToString());
			}
			if (jsonData.ContainsKey("m_WaitPlayerUseItemIds"))
			{
				m_WaitPlayerUseItemIds = JsonMapper.ToObject<List<long>>(jsonData["m_WaitPlayerUseItemIds"].ToString());
			}
			if (jsonData.ContainsKey("m_WaitPlayerUseItemsCount"))
			{
				m_WaitPlayerUseItemsCount = JsonMapper.ToObject<Dictionary<int, int>>(jsonData["m_WaitPlayerUseItemsCount"].ToString());
			}
			if (jsonData.ContainsKey("m_WaitPlayerUsedItemsCount"))
			{
				m_WaitPlayerUsedItemsCount = JsonMapper.ToObject<Dictionary<long, int>>(jsonData["m_WaitPlayerUsedItemsCount"].ToString());
			}
			if (jsonData.ContainsKey("m_RandomQuestResult"))
			{
				m_RandomQuestResult = (bool)jsonData["m_RandomQuestResult"];
			}
			if (jsonData.ContainsKey("m_ReadedBookCount"))
			{
				m_ReadedBookCount = JsonMapper.ToObject<Dictionary<long, int>>(jsonData["m_ReadedBookCount"].ToString());
			}
			if (jsonData.ContainsKey("m_QingJiaoSuccess"))
			{
				m_QingJiaoSuccess = (bool)jsonData["m_QingJiaoSuccess"];
			}
			if (jsonData.ContainsKey("m_BiDouSuccess"))
			{
				m_BiDouSuccess = (bool)jsonData["m_BiDouSuccess"];
			}
			if (jsonData.ContainsKey("m_ZhiDianSuccess"))
			{
				m_ZhiDianSuccess = (bool)jsonData["m_ZhiDianSuccess"];
			}
			if (jsonData.ContainsKey(Tools.GetGameSaveKey(this, "m_LastEntrustRefreshTime")))
			{
				m_LastEntrustRefreshTime = double.Parse(jsonData[Tools.GetGameSaveKey(this, "m_LastEntrustRefreshTime")].ToString());
			}
			if (jsonData.ContainsKey("m_LastEntrustFinisedTime"))
			{
				m_LastEntrustFinisedTime = double.Parse(jsonData["m_LastEntrustFinisedTime"].ToString());
			}
			if (jsonData.ContainsKey(Tools.GetGameSaveKey(this, "m_WaitingAcceptEntrustEventId")))
			{
				m_WaitingAcceptEntrustEventId = (int)jsonData[Tools.GetGameSaveKey(this, "m_WaitingAcceptEntrustEventId")];
			}
			if (jsonData.ContainsKey("m_WaitEntrustKillNpcOriginSwapointId"))
			{
				m_WaitEntrustKillNpcOriginSwapointId = (int)jsonData["m_WaitEntrustKillNpcOriginSwapointId"];
			}
			if (jsonData.ContainsKey("m_WaitEntrustKillNpcSwapointId"))
			{
				m_WaitEntrustKillNpcSwapointId = (int)jsonData["m_WaitEntrustKillNpcSwapointId"];
			}
			if (jsonData.ContainsKey("m_WaitEntrustKillNpcSwapointIdCount"))
			{
				m_WaitEntrustKillNpcSwapointIdCount = (int)jsonData["m_WaitEntrustKillNpcSwapointIdCount"];
			}
			if (jsonData.ContainsKey("m_BeStealItemAndTime"))
			{
				m_BeStealItemAndTime = JsonMapper.ToObject<Dictionary<long, float>>(jsonData["m_BeStealItemAndTime"].ToString());
			}
			if (jsonData.ContainsKey("m_DirectChatWeituo"))
			{
				m_DirectChatWeituo = (bool)jsonData["m_DirectChatWeituo"];
			}
			if (jsonData.ContainsKey("m_EntrustKillDiDuiNpc"))
			{
				m_EntrustKillDiDuiNpc = JsonMapper.ToObject<List<long>>(jsonData["m_EntrustKillDiDuiNpc"].ToString());
			}
			if (jsonData.ContainsKey("m_EntrustChangedDiDuiNpc"))
			{
				m_EntrustChangedDiDuiNpc = JsonMapper.ToObject<List<long>>(jsonData["m_EntrustChangedDiDuiNpc"].ToString());
			}
			if (jsonData.ContainsKey("m_NeedQieCuoNpcId"))
			{
				m_NeedQieCuoNpcId = (int)jsonData["m_NeedQieCuoNpcId"];
			}
			if (jsonData.ContainsKey("m_QieCuoFinished"))
			{
				m_QieCuoFinished = (bool)jsonData["m_QieCuoFinished"];
			}
			if (jsonData.ContainsKey("m_QieCuoSuccess"))
			{
				m_QieCuoSuccess = (bool)jsonData["m_QieCuoSuccess"];
			}
			if (jsonData.ContainsKey("m_EntrustBeAttackSectNpcId"))
			{
				m_EntrustBeAttackSectNpcId = (int)jsonData["m_EntrustBeAttackSectNpcId"];
			}
			if (jsonData.ContainsKey("m_WaitLifeSkillUseAttritype"))
			{
				m_WaitLifeSkillUseAttritype = (int)jsonData["m_WaitLifeSkillUseAttritype"];
			}
			if (jsonData.ContainsKey("m_WaitLifeSkillUseAttritypeCount"))
			{
				m_WaitLifeSkillUseAttritypeCount = (int)jsonData["m_WaitLifeSkillUseAttritypeCount"];
			}
			if (jsonData.ContainsKey("m_RewardItems_Count"))
			{
				int num = (int)jsonData["m_RewardItems_Count"];
				for (int i = 0; i < num; i++)
				{
					if (jsonData.ContainsKey("m_RewardItems_" + i))
					{
						Item item = new Item();
						item.Load(jsonData["m_RewardItems_" + i]);
						if (item.GetItemPro() != null)
						{
							m_RewardItems.Add(item);
						}
					}
				}
			}
			if (jsonData.ContainsKey("m_RewardAttris"))
			{
				m_RewardAttris = JsonMapper.ToObject<Dictionary<int, int>>(jsonData["m_RewardAttris"].ToString());
			}
			if (jsonData.ContainsKey("m_ZuiZhong"))
			{
				ZhuiZong = (bool)jsonData["m_ZuiZhong"];
			}
			if (jsonData.ContainsKey("m_FromMenPaiId"))
			{
				m_FromMenPaiId = (int)jsonData["m_FromMenPaiId"];
			}
			if (jsonData.ContainsKey("m_FromMenPaiNpcId"))
			{
				m_FromMenPaiNpcId = (int)jsonData["m_FromMenPaiNpcId"];
			}
			if (jsonData.ContainsKey("m_MenPaiEntrustYear"))
			{
				m_MenPaiEntrustYear = (int)jsonData["m_MenPaiEntrustYear"];
			}
			if (jsonData.ContainsKey("m_MenPaiEntrustMonth"))
			{
				m_MenPaiEntrustMonth = (int)jsonData["m_MenPaiEntrustMonth"];
			}
			if (jsonData.ContainsKey("m_MenPaiEntrustDay"))
			{
				m_MenPaiEntrustDay = (int)jsonData["m_MenPaiEntrustDay"];
			}
			if (jsonData.ContainsKey("m_VirtualEvent"))
			{
				m_VirtualEvent = new VirtualEvent();
				m_VirtualEvent.Load(jsonData["m_VirtualEvent"]);
			}
			if (jsonData.ContainsKey("m_IsZhiYing"))
			{
				m_IsZhiYing = (bool)jsonData["m_IsZhiYing"];
			}
		}
		if (m_CurrentEntrustEventId > 0 && m_CurrentEntrustEvent != null)
		{
			Singleton<EntrustGlobalManager>.Instance.AddEntrustFromThread(this);
		}
	}

	public void LoadComplete()
	{
		if (IsLoadComplete)
		{
			return;
		}
		IsLoadComplete = true;
		if (m_CurrentEntrustEventId > 0 && m_CurrentEntrustEvent != null)
		{
			switch (m_CurrentEntrustEvent.eventType)
			{
			case 9:
			{
				MPEventManager instance3 = MPEventManager.Instance;
				instance3.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance3.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
				MPEventManager instance4 = MPEventManager.Instance;
				instance4.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance4.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
				break;
			}
			case 10:
				if (m_CurrentEntrustEvent.eventAcceptAction.targetPos != null && m_TeXiaoId == 0)
				{
					float x = m_CurrentEntrustEvent.eventAcceptAction.targetPos.x;
					float y = m_CurrentEntrustEvent.eventAcceptAction.targetPos.y;
					float z = m_CurrentEntrustEvent.eventAcceptAction.targetPos.z;
					GameObject target = new GameObject();
					m_TeXiaoId = (int)EffectManager.Instance.PlayEffect(null, "sfx_tongyong_lizi", target, follow: true);
					EffectManager.Instance.GetEffectProxy(m_TeXiaoId).gameObject.transform.position = new Vector3(x, y, z);
				}
				break;
			case 22:
			{
				MPEventManager instance = MPEventManager.Instance;
				instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
				MPEventManager instance2 = MPEventManager.Instance;
				instance2.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance2.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
				break;
			}
			}
		}
		if (m_CurrentEntrustEventId > 0 && m_CurrentEntrustEvent == null)
		{
			m_CurrentEntrustEventId = 0L;
		}
		if (m_WaitingAcceptEntrustEventId > 0 && EntrustEventPrototype.GetInfoById(m_WaitingAcceptEntrustEventId) == null)
		{
			m_WaitingAcceptEntrustEventId = 0L;
		}
	}
}
