using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using LitJson;
using Unity.Profiling;
using UnityEngine;

namespace SweetPotato;

public class PlayerQuest
{
	private static float realtimeSinceStartup = 0f;

	private static bool m_FreezeTime = false;

	public static double mainQuestTimeSecond = 0.0;

	public static float timemut = 1f;

	public static int m_PlayerDeadTime = 2628000;

	public static int m_LastPlayerDeadTime = 0;

	public static double m_LastPlayerAddDeadTimeTime = 0.0;

	private double m_LastPlayerDeadTimeShowTipTime;

	private float m_LastPlayerDeadTimeShowTipTimeInterval = 360f;

	private float m_UpdateQuestDeadTimer;

	private float m_UpdateQuestDeadInterval = 1f;

	public Dictionary<long, QuestLog>[] m_DicQuest = new Dictionary<long, QuestLog>[7]
	{
		new Dictionary<long, QuestLog>(),
		new Dictionary<long, QuestLog>(),
		new Dictionary<long, QuestLog>(),
		new Dictionary<long, QuestLog>(),
		new Dictionary<long, QuestLog>(),
		new Dictionary<long, QuestLog>(),
		new Dictionary<long, QuestLog>()
	};

	public List<QuestLog> m_QuestFinish = new List<QuestLog>();

	public Dictionary<long, List<long>> m_QuestFail = new Dictionary<long, List<long>>();

	private QUEST_TYPE mbFollowMain;

	private long m_lockMainQuestRootId;

	private long m_lockBranchQuestRootId;

	private Dictionary<long, List<long>> m_CurQuestByWin = new Dictionary<long, List<long>>();

	private Dictionary<long, List<long>> m_CurQuestByKill = new Dictionary<long, List<long>>();

	public Dictionary<long, double> ConditionArchivedTIme = new Dictionary<long, double>();

	public List<long> m_QiyuConditionReadedXiaoxi = new List<long>();

	public List<long> m_QiyuConditionNotifyedXiaoxi = new List<long>();

	private float unfollowtime;

	public bool m_FirstQiYuXiaoXi = true;

	public bool m_FirstJieMiXiaoXi = true;

	public List<long> m_WaitAutoAcceptQuestIds = new List<long>();

	public bool m_WaitAutoSave;

	public float m_LastAutoSaveTime;

	public bool m_CheckAutoSave;

	public float m_WatAutoSaveTimer;

	public float m_CheckAutoSaveTime = 10f;

	public bool m_CantAutoSave;

	private static readonly ProfilerMarker sDispatchQiYuConditionCheck = new ProfilerMarker("DispatchQiYuConditionCheck");

	private HashSet<NewConditionType> newConditionTypes = new HashSet<NewConditionType>();

	private static readonly ProfilerMarker s_RunDispatchQiYuNewCondition = new ProfilerMarker("RunDispatchQiYuNewCondition");

	private static readonly ProfilerMarker sDispatchJieMiConditionCheck = new ProfilerMarker("DispatchJieMiConditionCheck");

	private static readonly ProfilerMarker s_AcceptQuest = new ProfilerMarker("AcceptQuest");

	private List<QuestLog> m_GetDoingMainBranchQuestChache = new List<QuestLog>();

	private float m_GetDoingMainBranchQuestChacheTime;

	private static readonly ProfilerMarker s_FinishQuest = new ProfilerMarker("FinishQuest");

	private static readonly ProfilerMarker s_UpdateQuest = new ProfilerMarker("PlayerUpdateQuest");

	private static readonly ProfilerMarker s_UpdateAutoFinishQuest = new ProfilerMarker("UpdateAutoFinishQuest");

	private static readonly ProfilerMarker s_CheckAutoAcceptQuest = new ProfilerMarker("CheckAutoAcceptQuest");

	private static readonly ProfilerMarker s_CanSaveWin = new ProfilerMarker("CanSaveWin");

	private static readonly ProfilerMarker s_CanSaveKilln = new ProfilerMarker("CanSaveKill");

	private static readonly ProfilerMarker s_SaveBattleQuest = new ProfilerMarker("SaveBattleQuest");

	private static readonly ProfilerMarker s_GetXuanshangJiemiQuestLogs = new ProfilerMarker("GetXuanshangJiemiQuestLogs");

	private static readonly ProfilerMarker s_GetQiyuShowQuestLog = new ProfilerMarker("GetQiyuShowQuestLog");

	private static readonly ProfilerMarker sRefreshAcceptedQuestAttackTarget = new ProfilerMarker("RefreshAcceptedQuestAttackTarget");

	public static bool FreezeTime
	{
		get
		{
			return m_FreezeTime;
		}
		set
		{
			if (m_FreezeTime != value)
			{
				m_FreezeTime = value;
				if (m_FreezeTime)
				{
					realtimeSinceStartup = 0f;
				}
			}
		}
	}

	public Dictionary<long, List<long>> GetQuestByWin => m_CurQuestByWin;

	public Dictionary<long, List<long>> GetQuestByKill => m_CurQuestByKill;

	public QUEST_TYPE FollowMain
	{
		get
		{
			return mbFollowMain;
		}
		set
		{
			mbFollowMain = value;
			MainView mainView = MainUILayer.Instance.GetFormFromStack(FormType.FORM_TYPE_MAINVIEW) as MainView;
			if (mainView != null && !mainView.IsClosed())
			{
				mainView.Dirty(isRightNow: true);
			}
		}
	}

	public long LockMainQuestRootId
	{
		get
		{
			return m_lockMainQuestRootId;
		}
		set
		{
			m_lockMainQuestRootId = value;
		}
	}

	public long LockBranchQuestRootId
	{
		get
		{
			return m_lockBranchQuestRootId;
		}
		set
		{
			m_lockBranchQuestRootId = value;
		}
	}

	public void Init(bool fromNewBorn = true)
	{
		foreach (KeyValuePair<long, QuestPrototype> mTemplate in QuestPrototype.mTemplateList)
		{
			if (mTemplate.Value.questType == QUEST_TYPE.QUEST_TYPE_QIYU && CanAcceptQuest(mTemplate.Key))
			{
				AcceptQuest(mTemplate.Key);
			}
		}
		foreach (KeyValuePair<long, QuestPrototype> mTemplate2 in QuestPrototype.mTemplateList)
		{
			if (mTemplate2.Value.questType == QUEST_TYPE.QUEST_TYPE_XUANSHANGJIEMI && CanAcceptQuest(mTemplate2.Key))
			{
				AcceptQuest(mTemplate2.Key);
			}
		}
		if (fromNewBorn)
		{
			m_PlayerDeadTime = -1;
		}
	}

	public void SetQuestZuiZhongCondId(QuestLog questLog, long condId)
	{
		ClearQuestZuiZhongCondId();
		questLog.m_ZhuiZhongCondId = condId;
	}

	public void ClearQuestZuiZhongCondId()
	{
		Dictionary<long, QuestLog>[] dicQuest = m_DicQuest;
		for (int i = 0; i < dicQuest.Length; i++)
		{
			foreach (KeyValuePair<long, QuestLog> item in dicQuest[i])
			{
				item.Value.m_ZhuiZhongCondId = 0L;
			}
		}
	}

	public QuestLog GetQuestZuiZhongCondIdQuestLog()
	{
		Dictionary<long, QuestLog>[] dicQuest = m_DicQuest;
		for (int i = 0; i < dicQuest.Length; i++)
		{
			foreach (KeyValuePair<long, QuestLog> item in dicQuest[i])
			{
				if (item.Value.m_ZhuiZhongCondId > 0)
				{
					return item.Value;
				}
			}
		}
		return null;
	}

	public void AddDispatchQiYuNewCondition(NewConditionType newConditionType)
	{
		newConditionTypes.Add(newConditionType);
	}

	public void RunDispatchQiYuNewCondition()
	{
		using (s_RunDispatchQiYuNewCondition.Auto())
		{
			if (newConditionTypes.Count <= 0)
			{
				return;
			}
			foreach (NewConditionType newConditionType in newConditionTypes)
			{
				DispatchQiYuConditionCheck(newConditionType);
			}
			newConditionTypes.Clear();
		}
	}

	public void DispatchJieMiByTrigger(conditiontype typ, long condKey, NewConditionType newConditionType)
	{
		List<QuestPrototype> list = QuestPrototype.findCondByKey(new QuestConKey
		{
			condtyp = typ,
			condValue = condKey
		});
		if (list == null)
		{
			return;
		}
		foreach (QuestPrototype item in list)
		{
			QuestLog doingQuestLogById = GetDoingQuestLogById(item.Id);
			if (doingQuestLogById == null || doingQuestLogById.m_questPro.questType != QUEST_TYPE.QUEST_TYPE_XUANSHANGJIEMI)
			{
				continue;
			}
			QuestLog questLog = doingQuestLogById;
			if (questLog == null || questLog.m_questPro == null)
			{
				continue;
			}
			if (questLog.IsJieMiCondNeedCheck(newConditionType))
			{
				try
				{
					ConditionPrototype.UpdateNotShowConditionGroupState(questLog.m_questPro.finish_condition_groupid);
					questLog.CheckJieMiCond();
				}
				catch (Exception message)
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogError(message);
					}
				}
			}
			if (!questLog.IsJieMiShowCondNeedCheck(newConditionType))
			{
				continue;
			}
			try
			{
				questLog.CheckJieMiShowCond();
			}
			catch (Exception message2)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError(message2);
				}
			}
		}
	}

	public void DispatchQiyuByTrigger(conditiontype typ, long condKey)
	{
		List<QuestPrototype> list = QuestPrototype.findCondByKey(new QuestConKey
		{
			condtyp = typ,
			condValue = condKey
		});
		if (list == null)
		{
			return;
		}
		List<QuestLog> list2 = null;
		foreach (QuestPrototype item in list)
		{
			QuestLog doingQuestLogById = GetDoingQuestLogById(item.Id);
			if (doingQuestLogById == null || doingQuestLogById.m_questPro.questType != QUEST_TYPE.QUEST_TYPE_QIYU)
			{
				continue;
			}
			QuestLog questLog = doingQuestLogById;
			if (questLog == null || questLog.m_questPro == null)
			{
				continue;
			}
			try
			{
				ConditionPrototype.UpdateNotShowConditionGroupState(questLog.m_questPro.finish_condition_groupid);
				questLog.CheckQiYuCond();
				if (CanFinishQuest(questLog.m_questPro.Id))
				{
					if (list2 == null)
					{
						list2 = new List<QuestLog>();
					}
					list2.Add(questLog);
				}
			}
			catch (Exception message)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError(message);
				}
			}
		}
		if (list2 == null)
		{
			return;
		}
		foreach (QuestLog item2 in list2)
		{
			FinishQuest(item2.m_questPro.Id);
		}
	}

	public void DispatchQiYuConditionCheck(NewConditionType newConditionType, List<object> customParams = null)
	{
		using (sDispatchQiYuConditionCheck.Auto())
		{
			Dictionary<long, QuestLog> obj = m_DicQuest[3];
			List<QuestLog> list = null;
			foreach (KeyValuePair<long, QuestLog> item in obj)
			{
				QuestLog value = item.Value;
				if (value == null || value.m_questPro == null || !value.IsQiYuCondNeedCheck(newConditionType))
				{
					continue;
				}
				try
				{
					ConditionPrototype.UpdateNotShowConditionGroupState(value.m_questPro.finish_condition_groupid);
					value.CheckQiYuCond();
					if (CanFinishQuest(value.m_questPro.Id))
					{
						if (list == null)
						{
							list = new List<QuestLog>();
						}
						list.Add(value);
					}
				}
				catch (Exception message)
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogError(message);
					}
				}
			}
			if (list == null)
			{
				return;
			}
			foreach (QuestLog item2 in list)
			{
				FinishQuest(item2.m_questPro.Id);
			}
		}
	}

	public void DispatchJieMiConditionCheck(NewConditionType newConditionType, List<object> customParams = null)
	{
		using (sDispatchJieMiConditionCheck.Auto())
		{
			foreach (KeyValuePair<long, QuestLog> item in m_DicQuest[4])
			{
				QuestLog value = item.Value;
				if (value == null || value.m_questPro == null)
				{
					continue;
				}
				if (value.IsJieMiCondNeedCheck(newConditionType))
				{
					try
					{
						ConditionPrototype.UpdateNotShowConditionGroupState(value.m_questPro.finish_condition_groupid);
						value.CheckJieMiCond();
					}
					catch (Exception message)
					{
						if (Debuger.EnableLog)
						{
							Debuger.LogError(message);
						}
					}
				}
				if (!value.IsJieMiShowCondNeedCheck(newConditionType))
				{
					continue;
				}
				try
				{
					value.CheckJieMiShowCond();
				}
				catch (Exception message2)
				{
					if (Debuger.EnableLog)
					{
						Debuger.LogError(message2);
					}
				}
			}
		}
	}

	public bool CanAcceptQuest(long questId)
	{
		QuestPrototype infoById = QuestPrototype.GetInfoById(questId);
		if (infoById == null)
		{
			return false;
		}
		if (infoById.questType == QUEST_TYPE.QUEST_TYPE_MENPAI)
		{
			if (infoById.extParam != 0)
			{
				return Singleton<MenPaiManager>.Instance.IsMainMenPai(infoById.extParam);
			}
			return true;
		}
		if (IsQuestFinished(infoById.Id))
		{
			return false;
		}
		if (IsQuestFailed(infoById.Id))
		{
			return false;
		}
		if (IsQuestDoing(infoById.Id))
		{
			return false;
		}
		ConditionPrototype.UpdateConditionGroupState(0L);
		return ConditionPrototype.IsGroupAchieved(0L);
	}

	public bool AcceptQuest(long questId)
	{
		using (s_AcceptQuest.Auto())
		{
			if (!CanAcceptQuest(questId))
			{
				return false;
			}
			QuestPrototype infoById = QuestPrototype.GetInfoById(questId);
			QuestPrototype questRoot = QuestPrototype.GetQuestRoot(infoById.Id);
			QuestLog questLog = new QuestLog(infoById);
			m_DicQuest[(int)infoById.questType][questRoot.Id] = questLog;
			switch (infoById.questType)
			{
			case QUEST_TYPE.QUEST_TYPE_MAIN:
				LockMainQuestRootId = QuestPrototype.GetQuestRoot(questId).Id;
				questLog.XianShiZhuiZhong = true;
				questLog.m_XianShiZhuiZhongTime = mainQuestTimeSecond;
				if (WorldManager.Instance.m_PlayerEntity.m_Quest.GetQuestZuiZhongCondIdQuestLog() == null)
				{
					ConditionPrototype firstUnAchievedConditon2 = questLog.GetFirstUnAchievedConditon();
					if (firstUnAchievedConditon2 != null)
					{
						FollowMain = infoById.questType;
						SetQuestZuiZhongCondId(questLog, firstUnAchievedConditon2.id);
					}
				}
				break;
			case QUEST_TYPE.QUEST_TYPE_BRANCH:
			case QUEST_TYPE.QUEST_TYPE_MENPAI:
			case QUEST_TYPE.QUEST_TYPE_GUSHI:
				LockBranchQuestRootId = QuestPrototype.GetQuestRoot(questId).Id;
				questLog.XianShiZhuiZhong = true;
				questLog.m_XianShiZhuiZhongTime = mainQuestTimeSecond;
				if (WorldManager.Instance.m_PlayerEntity.m_Quest.GetQuestZuiZhongCondIdQuestLog() == null)
				{
					ConditionPrototype firstUnAchievedConditon = questLog.GetFirstUnAchievedConditon();
					if (firstUnAchievedConditon != null)
					{
						FollowMain = infoById.questType;
						SetQuestZuiZhongCondId(questLog, firstUnAchievedConditon.id);
					}
				}
				break;
			}
			m_DicQuest[(int)infoById.questType][questRoot.Id].OnAccept();
			return true;
		}
	}

	private void ClearMeiPaiQuestData(QuestPrototype questPro)
	{
		foreach (QuestLog item in m_QuestFinish)
		{
			if (item.m_questPro.Id == questPro.Id)
			{
				m_QuestFinish.Remove(item);
				break;
			}
		}
		ConditionPrototype.ClearMeiPaiQuestData(questPro.finish_condition_groupid);
	}

	public QuestLog GetDoingQuestLogById(long id)
	{
		QuestLog value = null;
		QuestPrototype infoById = QuestPrototype.GetInfoById(id);
		if (infoById == null)
		{
			return value;
		}
		QuestPrototype questRoot = QuestPrototype.GetQuestRoot(infoById.Id);
		if (questRoot == null)
		{
			return value;
		}
		if (m_DicQuest[(int)infoById.questType].TryGetValue(questRoot.Id, out value))
		{
			_ = value.m_questPro.Id;
			return value;
		}
		return value;
	}

	public QuestLog GetDoingQuestLogByRootId(long rootId)
	{
		QuestLog value = null;
		QuestPrototype infoById = QuestPrototype.GetInfoById(rootId);
		if (infoById == null)
		{
			return value;
		}
		m_DicQuest[(int)infoById.questType].TryGetValue(rootId, out value);
		return value;
	}

	public List<UIItemData> GetDoingQuest(bool skipQiyuAndJieMi = false)
	{
		List<UIItemData> list = new List<UIItemData>();
		for (QUEST_TYPE qUEST_TYPE = QUEST_TYPE.QUEST_TYPE_MAIN; qUEST_TYPE < QUEST_TYPE.QUEST_TYPE_COUNT; qUEST_TYPE++)
		{
			if (!skipQiyuAndJieMi || (qUEST_TYPE != QUEST_TYPE.QUEST_TYPE_QIYU && qUEST_TYPE != QUEST_TYPE.QUEST_TYPE_XUANSHANGJIEMI))
			{
				list.AddRange(m_DicQuest[(int)qUEST_TYPE].Values);
			}
		}
		return list;
	}

	public List<QuestLog> GetDoingMainBranchQuest(bool getFromChache = false)
	{
		if (getFromChache && Time.time - m_GetDoingMainBranchQuestChacheTime <= 1f)
		{
			return m_GetDoingMainBranchQuestChache;
		}
		m_GetDoingMainBranchQuestChache.Clear();
		m_GetDoingMainBranchQuestChacheTime = Time.time;
		List<QuestLog> getDoingMainBranchQuestChache = m_GetDoingMainBranchQuestChache;
		for (QUEST_TYPE qUEST_TYPE = QUEST_TYPE.QUEST_TYPE_MAIN; qUEST_TYPE < QUEST_TYPE.QUEST_TYPE_COUNT; qUEST_TYPE++)
		{
			if (qUEST_TYPE != QUEST_TYPE.QUEST_TYPE_MAIN && qUEST_TYPE != QUEST_TYPE.QUEST_TYPE_BRANCH)
			{
				continue;
			}
			foreach (QuestLog value in m_DicQuest[(int)qUEST_TYPE].Values)
			{
				if (value != null)
				{
					getDoingMainBranchQuestChache.Add(value);
				}
			}
		}
		return getDoingMainBranchQuestChache;
	}

	public List<UIItemData> GetDoingQuestByType(QUEST_TYPE type)
	{
		List<UIItemData> list = new List<UIItemData>();
		foreach (KeyValuePair<long, QuestLog> item in m_DicQuest[(int)type])
		{
			QuestPrototype questPrototype = QuestPrototype.mTemplateList[item.Value.m_questPro.Id];
			if (questPrototype != null)
			{
				list.Add(questPrototype);
			}
		}
		return list;
	}

	public List<UIItemData> GetDoingQuestLogByType(QUEST_TYPE type)
	{
		List<UIItemData> list = new List<UIItemData>();
		foreach (KeyValuePair<long, QuestLog> item in m_DicQuest[(int)type])
		{
			list.Add(item.Value);
		}
		return list;
	}

	public bool IsQuestDoing(long questId)
	{
		QuestPrototype questRoot = QuestPrototype.GetQuestRoot(questId);
		if (questRoot == null)
		{
			return false;
		}
		if (questRoot.questType >= QUEST_TYPE.QUEST_TYPE_COUNT)
		{
			return false;
		}
		foreach (KeyValuePair<long, QuestLog> item in m_DicQuest[(int)questRoot.questType])
		{
			if (item.Value.m_questPro.Id == questId)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsQuestDoing2(long questId)
	{
		QuestPrototype questRoot = QuestPrototype.GetQuestRoot(questId);
		if (questRoot == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError($"questid {questId} root is null");
			}
			return false;
		}
		for (QUEST_TYPE qUEST_TYPE = QUEST_TYPE.QUEST_TYPE_MAIN; qUEST_TYPE < QUEST_TYPE.QUEST_TYPE_COUNT; qUEST_TYPE++)
		{
			if (m_DicQuest[(int)qUEST_TYPE].ContainsKey(questRoot.Id))
			{
				if (questRoot.Id == questId)
				{
					return true;
				}
				foreach (KeyValuePair<long, QuestLog> item in m_DicQuest[(int)qUEST_TYPE])
				{
					if (item.Value.m_questPro.Id == questId)
					{
						return true;
					}
				}
				continue;
			}
			foreach (KeyValuePair<long, QuestLog> item2 in m_DicQuest[(int)qUEST_TYPE])
			{
				if (item2.Value.m_questPro.Id == questId)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool IsQuestFinished(long questId)
	{
		QuestPrototype infoById = QuestPrototype.GetInfoById(questId);
		if (infoById == null)
		{
			return false;
		}
		foreach (QuestLog item in m_QuestFinish)
		{
			if (item != null && item.m_questPro != null && item.m_questPro.Id == infoById.Id)
			{
				return true;
			}
		}
		return false;
	}

	public bool CanFinishQuest(long questId, bool isForceFinish = false)
	{
		if (isForceFinish)
		{
			return true;
		}
		if (!IsQuestDoing2(questId))
		{
			return false;
		}
		QuestPrototype infoById = QuestPrototype.GetInfoById(questId);
		if (infoById.questType == QUEST_TYPE.QUEST_TYPE_JIEMI)
		{
			return false;
		}
		if (infoById.questType == QUEST_TYPE.QUEST_TYPE_XUANSHANGJIEMI)
		{
			return false;
		}
		if (infoById.questType == QUEST_TYPE.QUEST_TYPE_QIYU)
		{
			return ConditionPrototype.IsQiYuGroupAchieved(infoById.finish_condition_groupid);
		}
		return ConditionPrototype.IsGroupAchieved(infoById.finish_condition_groupid);
	}

	public void FinishQuest(long questId, bool isForceFinish = false, bool isForceFinishAllCondition = false)
	{
		using (s_FinishQuest.Auto())
		{
			QuestPrototype infoById = QuestPrototype.GetInfoById(questId);
			if (infoById == null || IsQuestFinished(questId) || !CanFinishQuest(questId, isForceFinish))
			{
				return;
			}
			try
			{
				QuestLog questLog = GetDoingQuestLogById(questId);
				if (questLog == null)
				{
					questLog = new QuestLog(infoById);
				}
				if (isForceFinishAllCondition)
				{
					foreach (ConditionPrototype finishGroupCondition in questLog.GetFinishGroupConditions())
					{
						if (!finishGroupCondition.IsAchieved())
						{
							finishGroupCondition.ForceAchieve();
						}
					}
				}
				QuestPrototype questRoot = QuestPrototype.GetQuestRoot(questId);
				if (m_DicQuest[(int)questRoot.questType].ContainsKey(questRoot.Id))
				{
					m_DicQuest[(int)questRoot.questType].Remove(questRoot.Id);
				}
				MainView.instance?.m_MapPart?.RemoveQuestLog(questLog);
				m_QuestFinish.Add(questLog);
				questLog.OnFinish();
				WorldManager.Instance.m_PlayerEntity.m_MailManager.OnTrigger(AnswerViewNew.ExtraConditonType.ECT_Task);
				if (infoById.questType == QUEST_TYPE.QUEST_TYPE_MAIN)
				{
					if (LockMainQuestRootId == questRoot.Id)
					{
						LockMainQuestRootId = 0L;
					}
				}
				else if (LockBranchQuestRootId == questRoot.Id)
				{
					LockBranchQuestRootId = 0L;
					List<QuestPrototype> list = new List<QuestPrototype>();
					foreach (UIItemData item in WorldManager.Instance.m_PlayerEntity.m_Quest.GetDoingQuestByType(QUEST_TYPE.QUEST_TYPE_BRANCH))
					{
						list.Add(item as QuestPrototype);
					}
					if (list.Count != 0)
					{
						LockBranchQuestRootId = QuestPrototype.GetQuestRoot(list[0].Id).Id;
					}
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
			List<long> list2 = new List<long>();
			if (infoById.next_quest_id != 0L)
			{
				list2.Add(infoById.next_quest_id);
			}
			if (!string.IsNullOrEmpty(infoById.finishAcceptQuestId))
			{
				string[] array = infoById.finishAcceptQuestId.Split("|");
				for (int i = 0; i < array.Length; i++)
				{
					if (int.TryParse(array[i], out var result))
					{
						list2.Add(result);
					}
				}
			}
			bool flag = false;
			foreach (long item2 in list2)
			{
				QuestPrototype infoById2 = QuestPrototype.GetInfoById(item2);
				if (infoById2 != null && infoById2.autoSave)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				m_WaitAutoAcceptQuestIds.AddRange(list2);
				AppGame.Instance.StartCoroutine(StartAutoSave());
			}
			else
			{
				m_WaitAutoAcceptQuestIds.AddRange(list2);
				foreach (long waitAutoAcceptQuestId in m_WaitAutoAcceptQuestIds)
				{
					AcceptQuest(waitAutoAcceptQuestId);
				}
				m_WaitAutoAcceptQuestIds.Clear();
			}
			if (m_WaitAutoAcceptQuestIds.Count <= 0 && m_DicQuest[0].Count <= 0)
			{
				m_PlayerDeadTime = -1;
			}
		}
	}

	public IEnumerator StartAutoSave(bool force = false)
	{
		while (m_CantAutoSave)
		{
			yield return null;
		}
		if ((GameSaving.Instance.m_AutoSave != 0 || force) && !Singleton<GuanQiaManager>.Instance.IsRunning)
		{
			m_WaitAutoSave = true;
			PlayerController.Instance.m_AllowPlayerAction = false;
			BlackScreenView blackScreenView = HintUILayer.Instance.FindOrElsePushForm("BlackScreenView") as BlackScreenView;
			blackScreenView.ShowBlackScreen("", 0f, showAutoSaveText: true);
			while (!blackScreenView.IsShowAutoSaveFinished())
			{
				yield return null;
			}
			yield return null;
			yield return null;
			yield return null;
			AppGame.Instance.SaveDataAuto(force);
			yield return null;
			yield return null;
			yield return null;
			while (!GameSaving.Instance.IsAutoSlotSaveDone)
			{
				yield return null;
			}
			blackScreenView.HideAutoSaveGb();
			while (!blackScreenView.IsHideAutoSaveFinished())
			{
				yield return null;
			}
			PlayerController.Instance.m_AllowPlayerAction = true;
			blackScreenView.OnClickClose();
			m_WaitAutoSave = false;
		}
	}

	public List<UIItemData> GetFinishQuest()
	{
		List<UIItemData> list = new List<UIItemData>();
		foreach (QuestLog item in m_QuestFinish)
		{
			QuestPrototype questPro = item.m_questPro;
			if (questPro != null)
			{
				list.Add(questPro);
			}
		}
		return list;
	}

	public List<UIItemData> GetFinishQuestByType(QUEST_TYPE type)
	{
		List<UIItemData> list = new List<UIItemData>();
		foreach (QuestLog item in m_QuestFinish)
		{
			if (!QuestPrototype.mTemplateList.ContainsKey(item.m_questPro.Id))
			{
				DebugManager.ExDebugLogErrorFormat("任务id：{0}不在任务列表中", item);
			}
			else if (item.m_questPro.questType == type)
			{
				QuestPrototype questPro = item.m_questPro;
				if (questPro != null)
				{
					list.Add(questPro);
				}
			}
		}
		return list;
	}

	public List<QuestLog> GetFinishQuestLogByType(QUEST_TYPE type)
	{
		List<QuestLog> list = new List<QuestLog>();
		foreach (QuestLog item in m_QuestFinish)
		{
			if (!QuestPrototype.mTemplateList.ContainsKey(item.m_questPro.Id))
			{
				DebugManager.ExDebugLogErrorFormat("任务id：{0}不在任务列表中", item);
			}
			else if (item.m_questPro.questType == type && item.m_questPro != null)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public bool IsQuestFailed(long questId)
	{
		QuestPrototype infoById = QuestPrototype.GetInfoById(questId);
		if (infoById == null)
		{
			return false;
		}
		QuestPrototype questRoot = QuestPrototype.GetQuestRoot(infoById.Id);
		if (questRoot == null)
		{
			return false;
		}
		if (m_QuestFail.ContainsKey(questRoot.Id))
		{
			return m_QuestFail[questRoot.Id].Contains(infoById.Id);
		}
		return false;
	}

	public List<UIItemData> GetFailQuestByType(QUEST_TYPE type)
	{
		List<UIItemData> list = new List<UIItemData>();
		foreach (KeyValuePair<long, List<long>> item in m_QuestFail)
		{
			if (QuestPrototype.mTemplateList[item.Key].questType != type)
			{
				continue;
			}
			foreach (long item2 in item.Value)
			{
				QuestPrototype questPrototype = QuestPrototype.mTemplateList[item2];
				if (questPrototype != null)
				{
					list.Add(questPrototype);
				}
			}
		}
		return list;
	}

	public void ForgetAllMenPaiQuest(int menpaiId)
	{
		foreach (KeyValuePair<long, QuestPrototype> mTemplate in QuestPrototype.mTemplateList)
		{
			if (mTemplate.Value.extParam == menpaiId)
			{
				ForgetMenPaiQuest(mTemplate.Value);
			}
		}
		MainView.instance?.RefreshQuest();
	}

	public void ForgetMenPaiQuest(QuestPrototype questProto)
	{
		DebugManager.ExDebugLogFormat("遗忘任务id：{0}", questProto.Id);
		if (m_QuestFail.ContainsKey(questProto.Id))
		{
			m_QuestFail.Remove(questProto.Id);
		}
		for (int i = 0; i < m_QuestFinish.Count; i++)
		{
			if (m_QuestFinish[i].m_questPro.Id == questProto.Id)
			{
				m_QuestFinish.RemoveAt(i);
				break;
			}
		}
		if (m_DicQuest[5].ContainsKey(questProto.Id))
		{
			m_DicQuest[5].Remove(questProto.Id);
		}
		if (questProto.questType != QUEST_TYPE.QUEST_TYPE_MENPAI)
		{
			return;
		}
		ClearMeiPaiQuestData(questProto);
		while (questProto != null && questProto.next_quest_id != 0L)
		{
			questProto = QuestPrototype.GetInfoById(questProto.preQuestId);
			if (questProto != null)
			{
				ClearMeiPaiQuestData(questProto);
				continue;
			}
			break;
		}
	}

	public void FailQuest(long id)
	{
		DebugManager.ExDebugLogFormat("任务失败，id：{0}", id);
		QuestPrototype questRoot = QuestPrototype.GetQuestRoot(id);
		if (!m_QuestFail.ContainsKey(questRoot.Id))
		{
			List<long> value = new List<long>();
			m_QuestFail.Add(questRoot.Id, value);
		}
		m_QuestFail[questRoot.Id].Add(id);
		QuestLog doingQuestLogById = GetDoingQuestLogById(id);
		if (doingQuestLogById != null)
		{
			m_DicQuest[(int)questRoot.questType].Remove(questRoot.Id);
			MainView.instance?.m_MapPart?.RemoveQuestLog(doingQuestLogById);
			doingQuestLogById.OnFail();
		}
	}

	public bool GetFinishConditonTarget(long npcId)
	{
		bool flag = false;
		foreach (UIItemData item in GetDoingQuest(skipQiyuAndJieMi: true))
		{
			if (!(item is QuestLog questLog))
			{
				continue;
			}
			List<ConditionPrototype> infoListByGroup = ConditionPrototype.GetInfoListByGroup(questLog.m_questPro.finish_condition_groupid);
			if (infoListByGroup != null)
			{
				foreach (ConditionPrototype condition in infoListByGroup)
				{
					if (condition.type != conditiontype.talktonpc || condition.IsAchieved() || !condition.IsActive() || !condition.IsCanShow() || condition.conditionData.npcIdData.npcId != npcId)
					{
						continue;
					}
					if (condition.kunnanTiShi)
					{
						MessageBox.Instance.ShowWeiXian(null, delegate
						{
							condition.OnAchieved();
						});
					}
					else
					{
						condition.OnAchieved();
					}
					flag = true;
					break;
				}
			}
			if (flag)
			{
				break;
			}
		}
		return flag;
	}

	public void UpdateQuest()
	{
		using (s_UpdateQuest.Auto())
		{
			if (!FreezeTime)
			{
				if (realtimeSinceStartup == 0f)
				{
					realtimeSinceStartup = Time.realtimeSinceStartup;
				}
				mainQuestTimeSecond += (Time.realtimeSinceStartup - realtimeSinceStartup) * timemut;
				realtimeSinceStartup = Time.realtimeSinceStartup;
			}
			try
			{
				UpdateQuestDeadTime();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
			try
			{
				CheckAutoAcceptQuest();
			}
			catch (Exception exception2)
			{
				Debug.LogException(exception2);
			}
			try
			{
				UpdateAutoFinishQuest();
			}
			catch (Exception exception3)
			{
				Debug.LogException(exception3);
			}
			try
			{
				RunDispatchQiYuNewCondition();
			}
			catch (Exception exception4)
			{
				Debug.LogException(exception4);
			}
			try
			{
				if (m_LastAutoSaveTime == 0f)
				{
					m_LastAutoSaveTime = Time.realtimeSinceStartup;
				}
				float num = 900f;
				if (!(Time.realtimeSinceStartup - m_LastAutoSaveTime >= num) || PlayerController.Instance == null || FormManager.Instance == null || WorldManager.Instance.m_bEnterEditMode || WorldManager.Instance.m_bLoadingSceneMain || WorldManager.Instance.m_bLoadingScene || MySceneManager.Instance.IsLoading() || WorldManager.Instance.m_IsInJuQing || Tools.HasOtherViewOpen() || FormManager.Instance.GetForm(FormType.FORM_TYPE_INSTANTIATEVIEW) != null || FormManager.Instance.GetForm(FormType.FORM_TYPE_LOGIN_NEW) != null || FormManager.Instance.GetForm(FormType.FORM_TYPE_LOGIN) != null || FormManager.Instance.GetForm(FormType.FORM_TYPE_MAINVIEW) == null)
				{
					return;
				}
				bool flag = true;
				if (PlayerController.Instance.m_IsInCombat || PlayerController.Instance.m_IsInSightCombat)
				{
					flag = false;
				}
				if (PlayerController.Instance.isEnterHSLJ)
				{
					flag = false;
				}
				if (m_CantAutoSave)
				{
					return;
				}
				if (flag)
				{
					if (m_CheckAutoSave)
					{
						m_WatAutoSaveTimer += Time.deltaTime;
						if (m_WatAutoSaveTimer >= m_CheckAutoSaveTime)
						{
							m_WatAutoSaveTimer = 0f;
							m_CheckAutoSave = false;
							m_LastAutoSaveTime = Time.realtimeSinceStartup;
							AppGame.Instance.StartCoroutine(StartAutoSave());
						}
					}
					else
					{
						m_LastAutoSaveTime = Time.realtimeSinceStartup;
						AppGame.Instance.StartCoroutine(StartAutoSave());
					}
				}
				else
				{
					m_CheckAutoSave = true;
					m_WatAutoSaveTimer = 0f;
				}
			}
			catch (Exception exception5)
			{
				Debug.LogException(exception5);
			}
		}
	}

	public void UpdateQuestDeadTime()
	{
		m_UpdateQuestDeadTimer -= Time.deltaTime;
		if (!(m_UpdateQuestDeadTimer <= 0f) || m_PlayerDeadTime == -1)
		{
			return;
		}
		m_UpdateQuestDeadTimer = m_UpdateQuestDeadInterval;
		if (mainQuestTimeSecond > (double)m_PlayerDeadTime)
		{
			SetDeadTimeBuff(isAdd: true);
			if (mainQuestTimeSecond - m_LastPlayerDeadTimeShowTipTime >= (double)m_LastPlayerDeadTimeShowTipTimeInterval && !WorldManager.Instance.m_IsInJuQing)
			{
				m_LastPlayerDeadTimeShowTipTime = mainQuestTimeSecond;
			}
		}
		else
		{
			SetDeadTimeBuff(isAdd: false);
		}
		if (mainQuestTimeSecond - (double)m_PlayerDeadTime >= 5040.0)
		{
			m_PlayerDeadTime = (int)mainQuestTimeSecond - 5040;
		}
	}

	public void SetDeadTimeBuff(bool isAdd)
	{
		int num = 0;
		switch (AppGame.Instance.m_GAME_DIFF)
		{
		case GameSaving.GAME_DIFF.GD_JIANGHUXIAOZU:
			num = 9930;
			break;
		case GameSaving.GAME_DIFF.GD_WULINXINXIU:
			num = 9990;
			break;
		case GameSaving.GAME_DIFF.GD_WUDAOZONGSHI:
			num = 9940;
			break;
		case GameSaving.GAME_DIFF.GD_GAISHIBAZHU:
			num = 9950;
			break;
		case GameSaving.GAME_DIFF.GD_DUBUTIANXIA:
			num = 9960;
			break;
		}
		if (isAdd)
		{
			if (!PlayerController.Instance.HasSpellAuraById(num))
			{
				PlayerController.Instance.CastEffect(num, null, 0L);
			}
		}
		else if (PlayerController.Instance.HasSpellAuraById(num))
		{
			PlayerController.Instance.RemoveSpellAuraBySpellEffectId(num);
		}
	}

	private void UpdateAutoFinishQuest()
	{
		using (s_UpdateAutoFinishQuest.Auto())
		{
			if (MainUILayer.Instance.IsTopmostFormByName("NpcChatView"))
			{
				return;
			}
			for (QUEST_TYPE qUEST_TYPE = QUEST_TYPE.QUEST_TYPE_MAIN; qUEST_TYPE < QUEST_TYPE.QUEST_TYPE_COUNT; qUEST_TYPE++)
			{
				if (qUEST_TYPE != QUEST_TYPE.QUEST_TYPE_QIYU && qUEST_TYPE != QUEST_TYPE.QUEST_TYPE_XUANSHANGJIEMI)
				{
					UpdateAutoFinishQuest(qUEST_TYPE);
				}
			}
		}
	}

	private void UpdateAutoFinishQuest(QUEST_TYPE i)
	{
		foreach (QuestLog value in m_DicQuest[(int)i].Values)
		{
			if (value == null || value.m_questPro == null)
			{
				continue;
			}
			ConditionPrototype.UpdateConditionGroupState(value.m_questPro.finish_condition_groupid);
			ConditionPrototype.UpdateNotShowConditionGroupState(value.m_questPro.finish_condition_groupid);
			if (CanFinishQuest(value.m_questPro.Id))
			{
				FinishQuest(value.m_questPro.Id);
				break;
			}
			if (IsQuestFailed(value.m_questPro.Id) || value.m_questPro.limittime <= 0)
			{
				continue;
			}
			if (!AppGame.Instance.skipQuestTimeCheck && i == QUEST_TYPE.QUEST_TYPE_BRANCH && mainQuestTimeSecond >= (double)value.m_questPro.limittime)
			{
				WorldManager.Instance.m_PlayerEntity.m_Quest.FailQuest(value.m_questPro.Id);
				break;
			}
			List<ConditionPrototype> infoListByGroup = ConditionPrototype.GetInfoListByGroup(value.m_questPro.finish_condition_groupid);
			if (infoListByGroup == null)
			{
				continue;
			}
			foreach (ConditionPrototype item in infoListByGroup)
			{
				if (item.IsCanShow() && !item.IsAchievedIngoreScript() && UpdateCanFailQuest(item, value))
				{
					return;
				}
			}
		}
	}

	private void CheckAutoAcceptQuest()
	{
		using (s_CheckAutoAcceptQuest.Auto())
		{
			if (m_WaitAutoAcceptQuestIds.Count <= 0 || Tools.HasOtherViewOpen() || WorldManager.Instance.m_IsInJuQing || m_WaitAutoSave || (MySceneManager.Instance.IsLoading() && LoadingView.Instance != null))
			{
				return;
			}
			for (int num = m_WaitAutoAcceptQuestIds.Count - 1; num >= 0; num--)
			{
				long questId = m_WaitAutoAcceptQuestIds[num];
				if (AcceptQuest(questId))
				{
					m_WaitAutoAcceptQuestIds.RemoveAt(num);
				}
			}
			for (int num2 = m_WaitAutoAcceptQuestIds.Count - 1; num2 >= 0; num2--)
			{
				QuestPrototype infoById = QuestPrototype.GetInfoById(m_WaitAutoAcceptQuestIds[num2]);
				if (infoById != null && IsQuestDoing(infoById.Id))
				{
					m_WaitAutoAcceptQuestIds.RemoveAt(num2);
				}
			}
		}
	}

	private bool UpdateCanFailQuest(ConditionPrototype condition, QuestLog temp)
	{
		if (condition.type == conditiontype.follow)
		{
			if (condition.CheckAchievedState())
			{
				unfollowtime = 0f;
			}
			else
			{
				unfollowtime += Time.deltaTime;
			}
			if (unfollowtime > 3f)
			{
				WorldManager.Instance.m_PlayerEntity.m_Quest.FailQuest(temp.m_questPro.Id);
				return true;
			}
		}
		return false;
	}

	public bool CanSaveWin(long targetID, out long conditionID)
	{
		return CanSaveCondition(targetID, conditiontype.win, out conditionID);
	}

	public bool CanSaveCondition(long targetID, conditiontype type, out long conditionID)
	{
		using (s_CanSaveKilln.Auto())
		{
			List<QuestPrototype> list = QuestPrototype.findCondByKey(new QuestConKey
			{
				condtyp = type,
				condValue = targetID
			});
			if (list != null)
			{
				foreach (QuestPrototype item in list)
				{
					if (!IsQuestDoing(item.Id) || !ConditionPrototype.QuestConditionProtoGroups.ContainsKey(item.finish_condition_groupid))
					{
						continue;
					}
					foreach (ConditionPrototype item2 in ConditionPrototype.QuestConditionProtoGroups[item.finish_condition_groupid])
					{
						if (!item2.IsAchieved() && item2.type == type && item2.conditionData.npcIdsData.npcIds.Contains(targetID))
						{
							conditionID = item2.id;
							return true;
						}
					}
				}
			}
		}
		conditionID = 0L;
		return false;
	}

	public bool CanSaveKill(long targetID, out long conditionID)
	{
		return CanSaveCondition(targetID, conditiontype.kill, out conditionID);
	}

	public void SaveBattleQuest(long targetID, long attackID)
	{
		using (s_SaveBattleQuest.Auto())
		{
			long conditionID = 0L;
			if (CanSaveWin(targetID, out conditionID))
			{
				if (!m_CurQuestByWin.ContainsKey(conditionID))
				{
					m_CurQuestByWin.Add(conditionID, new List<long>());
				}
				m_CurQuestByWin[conditionID].Add(targetID);
			}
			long conditionID2 = 0L;
			if (CanSaveKill(targetID, out conditionID2))
			{
				if (!m_CurQuestByKill.ContainsKey(conditionID2))
				{
					m_CurQuestByKill.Add(conditionID2, new List<long>());
				}
				m_CurQuestByKill[conditionID2].Add(targetID);
			}
		}
	}

	public bool IsQiYuConditionFinished(long conditionId)
	{
		if (ConditionPrototype.mTemplateList.TryGetValue(conditionId, out var value) && (value.IsAchieved() || ConditionArchivedTIme.ContainsKey(conditionId)))
		{
			return true;
		}
		return false;
	}

	public List<QuestLog> GetXuanshangJiemiQuestLogs()
	{
		using (s_GetXuanshangJiemiQuestLogs.Auto())
		{
			List<QuestLog> list = (from e in (from e in WorldManager.Instance.m_PlayerEntity.m_Quest.m_DicQuest[4].Select((KeyValuePair<long, QuestLog> e) => e.Value).ToList()
					where e.CheckHaveOneJiemiItemCanShow(showHuoQuXianShuo: false)
					select e).ToList()
				where e.m_questPro != null
				select e).ToList();
			list.AddRange(WorldManager.Instance.m_PlayerEntity.m_Quest.m_QuestFinish.Where((QuestLog e) => e.m_questPro != null && e.m_questPro.questType == QUEST_TYPE.QUEST_TYPE_XUANSHANGJIEMI).ToList());
			return list;
		}
	}

	public List<QuestLog> GetQiyuShowQuestLog()
	{
		using (s_GetQiyuShowQuestLog.Auto())
		{
			List<QuestLog> list = m_DicQuest[3].Select((KeyValuePair<long, QuestLog> e) => e.Value).ToList();
			List<QuestLog> collection = m_QuestFinish.Where((QuestLog e) => e.m_questPro != null && e.m_questPro.questType == QUEST_TYPE.QUEST_TYPE_QIYU).ToList();
			list.AddRange(collection);
			List<QuestLog> list2 = list.Where((QuestLog e) => e.m_questPro != null).ToList();
			List<QuestLog> list3 = new List<QuestLog>();
			foreach (QuestLog item in list2)
			{
				foreach (ConditionPrototype finishGroupCondition in item.GetFinishGroupConditions())
				{
					if (IsQiYuConditionFinished(finishGroupCondition.id))
					{
						list3.Add(item);
						break;
					}
				}
			}
			return list3;
		}
	}

	public List<QuestLog> GetQuestLogByType(bool all, QUEST_TYPE questType)
	{
		List<QuestLog> list = new List<QuestLog>();
		if (all)
		{
			Dictionary<long, QuestLog>[] dicQuest = m_DicQuest;
			foreach (Dictionary<long, QuestLog> source in dicQuest)
			{
				list.AddRange(source.Select((KeyValuePair<long, QuestLog> e) => e.Value).ToList());
			}
			list.AddRange(m_QuestFinish);
		}
		else
		{
			list.AddRange(m_DicQuest[(int)questType].Select((KeyValuePair<long, QuestLog> e) => e.Value).ToList());
			list.AddRange(m_QuestFinish.Where((QuestLog e) => e.m_questPro.questType == questType).ToList());
		}
		return list.Where((QuestLog questLog) => (questLog == null || questLog.m_questPro == null || (questLog.m_questPro.questType != QUEST_TYPE.QUEST_TYPE_QIYU && questLog.m_questPro.questType != QUEST_TYPE.QUEST_TYPE_XUANSHANGJIEMI)) ? true : false).ToList();
	}

	public List<QuestLog> GetDoingZuiZhong()
	{
		List<QuestLog> list = (from e in GetQuestLogByType(all: true, QUEST_TYPE.QUEST_TYPE_MAIN)
			where e != null && e.m_questPro != null && e.m_finishTimeSecond <= 0.0 && e.XianShiZhuiZhong
			select e).ToList();
		list.Sort((QuestLog v1, QuestLog v2) => (!(v1.m_XianShiZhuiZhongTime > v2.m_XianShiZhuiZhongTime)) ? 1 : (-1));
		return list;
	}

	public bool CheckCurrentConditionIsFinishMainOrSubQuest(long npcid)
	{
		for (int i = 0; i < m_DicQuest.Length; i++)
		{
			Dictionary<long, QuestLog> dictionary = m_DicQuest[i];
			if (i != 0 && i != 1)
			{
				continue;
			}
			foreach (KeyValuePair<long, QuestLog> item in dictionary)
			{
				foreach (ConditionPrototype finishGroupCondition in item.Value.GetFinishGroupConditions())
				{
					if (!finishGroupCondition.IsAchieved() && finishGroupCondition.type == conditiontype.talktonpc && finishGroupCondition.conditionData.npcIdData.npcId == npcid)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public void RefreshAcceptedQuestAttackTarget()
	{
		using (sRefreshAcceptedQuestAttackTarget.Auto())
		{
			Dictionary<long, QuestLog>[] dicQuest = m_DicQuest;
			foreach (Dictionary<long, QuestLog> dictionary in dicQuest)
			{
				if (dictionary == null)
				{
					continue;
				}
				foreach (QuestLog value in dictionary.Values)
				{
					if (!ConditionPrototype.QuestConditionProtoGroups.ContainsKey(value.m_questPro.finish_condition_groupid))
					{
						continue;
					}
					bool flag = false;
					foreach (ConditionPrototype item in ConditionPrototype.QuestConditionProtoGroups[value.m_questPro.finish_condition_groupid])
					{
						if (!item.IsAchieved() && (item.type == conditiontype.win || item.type == conditiontype.kill))
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						value.RefreshAttackTarget();
					}
				}
			}
		}
	}

	public void Load(JsonData data)
	{
		m_QuestFail.Clear();
		if (data.ContainsKey("m_QuestFail"))
		{
			m_QuestFail = JsonMapper.ToObject<Dictionary<long, List<long>>>(data["m_QuestFail"].ToString());
		}
		m_QuestFinish.Clear();
		int num = (int)data["m_QuestFinish"]["count"];
		for (int i = 0; i < num; i++)
		{
			QuestLog questLog = new QuestLog();
			questLog.Load(data["m_QuestFinish"][i.ToString()]);
			if (questLog.m_questPro != null)
			{
				m_QuestFinish.Add(questLog);
			}
		}
		int num2 = (int)data["m_DicQuest"]["count"];
		for (int j = 0; j < num2; j++)
		{
			m_DicQuest[j].Clear();
		}
		for (int k = 0; k < num2; k++)
		{
			if (!data["m_DicQuest"].Keys.Contains(k.ToString()))
			{
				continue;
			}
			foreach (string key in data["m_DicQuest"][k.ToString()].Keys)
			{
				if (key == "keys")
				{
					continue;
				}
				int num3 = int.Parse(key);
				QuestLog questLog2 = new QuestLog();
				questLog2.Load(data["m_DicQuest"][k.ToString()][key]);
				if (questLog2.m_questPro != null)
				{
					QUEST_TYPE questType = questLog2.m_questPro.questType;
					if (questType != QUEST_TYPE.QUEST_TYPE_MAIN || !IsQuestFinished(questLog2.m_questPro.Id))
					{
						if (!m_DicQuest[(int)questType].ContainsKey(num3))
						{
							m_DicQuest[(int)questType].Add(num3, questLog2);
						}
						else if (Debuger.EnableLog)
						{
							Debuger.LogErrorFormat("m_DicQuest[i]已经存在相同的key,i:{0},key:{1}", k, num3);
						}
					}
				}
				else if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("questLog.Load id:{0} 配置不存在", key);
				}
			}
		}
		LockMainQuestRootId = (int)data["LockMainQuestRootId"];
		LockBranchQuestRootId = (int)data["LockBranchQuestRootId"];
		if (data.ContainsKey("FollowMain_"))
		{
			FollowMain = (QUEST_TYPE)(int)data["FollowMain_"];
		}
		mainQuestTimeSecond = double.Parse(data["mainQuestTimeSecond"].ToString());
		if (data.ContainsKey("m_ConditionArchivedTIme"))
		{
			ConditionArchivedTIme = JsonMapper.ToObject<Dictionary<long, double>>(data["m_ConditionArchivedTIme"].ToString());
		}
		if (data.ContainsKey("m_QiyuReadedXiaoxi"))
		{
			m_QiyuConditionReadedXiaoxi = JsonMapper.ToObject<List<long>>(data["m_QiyuReadedXiaoxi"].ToString());
		}
		if (data.ContainsKey("m_QiyuConditionNotifyedXiaoxi"))
		{
			m_QiyuConditionNotifyedXiaoxi = JsonMapper.ToObject<List<long>>(data["m_QiyuConditionNotifyedXiaoxi"].ToString());
			foreach (long item in m_QiyuConditionReadedXiaoxi)
			{
				if (!m_QiyuConditionNotifyedXiaoxi.Contains(item))
				{
					m_QiyuConditionNotifyedXiaoxi.Add(item);
				}
			}
		}
		if (data.ContainsKey("m_CurQuestByWin"))
		{
			m_CurQuestByWin = JsonMapper.ToObject<Dictionary<long, List<long>>>(data["m_CurQuestByWin"].ToString());
		}
		if (data.ContainsKey("m_CurQuestByKill"))
		{
			m_CurQuestByKill = JsonMapper.ToObject<Dictionary<long, List<long>>>(data["m_CurQuestByKill"].ToString());
		}
		if (data.ContainsKey("m_FirstQiYuXiaoXi"))
		{
			m_FirstQiYuXiaoXi = (bool)data["m_FirstQiYuXiaoXi"];
		}
		if (data.ContainsKey("m_FirstJieMiXiaoXi"))
		{
			m_FirstJieMiXiaoXi = (bool)data["m_FirstJieMiXiaoXi"];
		}
		if (data.ContainsKey("m_PlayerDeadTime"))
		{
			m_PlayerDeadTime = (int)data["m_PlayerDeadTime"];
		}
		else
		{
			m_PlayerDeadTime = -1;
		}
		if (data.ContainsKey("m_LastPlayerAddDeadTimeTime"))
		{
			m_LastPlayerAddDeadTimeTime = double.Parse(data["m_LastPlayerAddDeadTimeTime"].ToString());
		}
		if (data.ContainsKey("m_LastPlayerDeadTime"))
		{
			m_LastPlayerDeadTime = (int)data["m_LastPlayerDeadTime"];
		}
		if (data.ContainsKey("m_LastPlayerDeadTimeShowTipTime"))
		{
			m_LastPlayerDeadTimeShowTipTime = double.Parse(data["m_LastPlayerDeadTimeShowTipTime"].ToString());
		}
		if (data.ContainsKey("m_WaitAutoAcceptQuestIds"))
		{
			m_WaitAutoAcceptQuestIds = JsonMapper.ToObject<List<long>>(data["m_WaitAutoAcceptQuestIds"].ToString());
		}
		Init(fromNewBorn: false);
	}

	public void Save(JsonWriterWrap data)
	{
		if (m_QuestFail.Count > 0)
		{
			data.WritePropertyJson("m_QuestFail", m_QuestFail);
		}
		JsonWriterWrap jsonWriterWrap = data.NewJsonData("m_QuestFinish");
		jsonWriterWrap.WriteObjectStart();
		jsonWriterWrap.WriteProperty("count", m_QuestFinish.Count);
		for (int i = 0; i < m_QuestFinish.Count; i++)
		{
			JsonWriterWrap jsonWriterWrap2 = jsonWriterWrap.NewJsonData(i.ToString());
			jsonWriterWrap2.WriteObjectStart();
			m_QuestFinish[i].Save(jsonWriterWrap2);
			jsonWriterWrap2.WriteEndObject();
		}
		jsonWriterWrap.WriteEndObject();
		JsonWriterWrap jsonWriterWrap3 = data.NewJsonData("m_DicQuest");
		jsonWriterWrap3.WriteObjectStart();
		jsonWriterWrap3.WriteProperty("count", m_DicQuest.Length);
		for (int j = 0; j < m_DicQuest.Length; j++)
		{
			if (m_DicQuest[j].Count < 0)
			{
				continue;
			}
			JsonWriterWrap jsonWriterWrap4 = jsonWriterWrap3.NewJsonData(j.ToString());
			jsonWriterWrap4.WriteObjectStart();
			foreach (KeyValuePair<long, QuestLog> item in m_DicQuest[j])
			{
				JsonWriterWrap jsonWriterWrap5 = jsonWriterWrap4.NewJsonData(item.Key.ToString());
				jsonWriterWrap5.WriteObjectStart();
				item.Value.Save(jsonWriterWrap5);
				jsonWriterWrap5.WriteEndObject();
			}
			jsonWriterWrap4.WriteEndObject();
		}
		jsonWriterWrap3.WriteEndObject();
		data.WriteProperty("LockMainQuestRootId", LockMainQuestRootId);
		data.WriteProperty("LockBranchQuestRootId", LockBranchQuestRootId);
		data.WriteProperty("FollowMain_", (int)FollowMain);
		data.WriteProperty("mainQuestTimeSecond", mainQuestTimeSecond);
		data.WritePropertyJson("m_ConditionArchivedTIme", ConditionArchivedTIme);
		data.WritePropertyJson("m_QiyuReadedXiaoxi", m_QiyuConditionReadedXiaoxi);
		data.WritePropertyJson("m_QiyuConditionNotifyedXiaoxi", m_QiyuConditionNotifyedXiaoxi);
		data.WritePropertyJson("m_CurQuestByWin", m_CurQuestByWin);
		data.WritePropertyJson("m_CurQuestByKill", m_CurQuestByKill);
		data.WriteProperty("m_FirstQiYuXiaoXi", m_FirstQiYuXiaoXi);
		data.WriteProperty("m_FirstJieMiXiaoXi", m_FirstJieMiXiaoXi);
		data.WriteProperty("m_PlayerDeadTime", m_PlayerDeadTime);
		data.WriteProperty("m_LastPlayerAddDeadTimeTime", m_LastPlayerAddDeadTimeTime);
		data.WriteProperty("m_LastPlayerDeadTime", m_LastPlayerDeadTime);
		data.WriteProperty("m_LastPlayerDeadTimeShowTipTime", m_LastPlayerDeadTimeShowTipTime);
		data.WritePropertyJson("m_WaitAutoAcceptQuestIds", m_WaitAutoAcceptQuestIds);
	}
}
