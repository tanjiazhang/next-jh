using System;
using System.Collections.Generic;
using System.Linq;
using SweetPotato;
using Unity.Profiling;
using UnityEngine;

public class QuestPrototype : UIItemData
{
	public class QuestCondition : UIItemData
	{
		public int condition_type;

		public int condition_id;

		public int condition_num;

		public long txtid;

		public int index;

		public int questId;
	}

	public class QuestState
	{
		public int id;

		public bool state;
	}

	public static Dictionary<QuestConKey, List<QuestPrototype>> condTriggerList = new Dictionary<QuestConKey, List<QuestPrototype>>();

	public static Dictionary<long, QuestPrototype> mTemplateList = new Dictionary<long, QuestPrototype>();

	public static int MAX_QUEST_REWARD_NUM = 4;

	public long Id;

	public QUEST_TYPE questType;

	public int limittime;

	public int limittime1;

	public long preQuestId;

	public long next_quest_id;

	public long root_quest_id;

	public long finish_condition_groupid;

	public long rewardid;

	public long scriptAccept;

	public long scriptComplete;

	public long acceptdialogId;

	public long completeDialogId;

	private long questName;

	public long questDes;

	public int questRewardType;

	public string strJieMi;

	public int qiyuRegionId;

	public int qiyuRegionStringId;

	public long jiemiDes;

	public string finishAcceptQuestId;

	public bool autoSave;

	public int extParam;

	public static DataMgr.ConditionCheck IsModReserve = (long id) => id >= 10000000;

	public int m_AllJieMiShowCondType;

	public Dictionary<int, List<NewCondDef>> m_JieMiShowConditionDic = new Dictionary<int, List<NewCondDef>>();

	private static readonly ProfilerMarker sParseXuanShangJieMiShowConds = new ProfilerMarker("ParseXuanShangJieMiShowConds");

	public bool hasInit;

	public int ModId => DataMgr.GetModId(Id);

	public static void LoadCSV(int modid, string[] array)
	{
		if (array.Length != 0)
		{
			QuestPrototype questPrototype = new QuestPrototype();
			int num = 0;
			long.TryParse(array[num++], out questPrototype.Id);
			Enum.TryParse<QUEST_TYPE>(array[num++], out questPrototype.questType);
			int.TryParse(array[num++], out questPrototype.limittime);
			int.TryParse(array[num++], out questPrototype.limittime1);
			long.TryParse(array[num++], out questPrototype.preQuestId);
			long.TryParse(array[num++], out questPrototype.next_quest_id);
			DataMgr.ConditionMakeInt64(modid, ref questPrototype.preQuestId, IsModReserve);
			DataMgr.ConditionMakeInt64(modid, ref questPrototype.next_quest_id, IsModReserve);
			num++;
			num++;
			long.TryParse(array[num++], out questPrototype.finish_condition_groupid);
			long.TryParse(array[num++], out questPrototype.rewardid);
			DataMgr.ConditionMakeInt64(modid, ref questPrototype.rewardid, Loot_items.IsModReserve);
			long.TryParse(array[num++], out questPrototype.scriptAccept);
			long.TryParse(array[num++], out questPrototype.scriptComplete);
			DataMgr.ConditionMakeInt64(modid, ref questPrototype.scriptAccept, ClientScriptsDef.IsModReserve);
			DataMgr.ConditionMakeInt64(modid, ref questPrototype.scriptComplete, ClientScriptsDef.IsModReserve);
			long.TryParse(array[num++], out questPrototype.acceptdialogId);
			long.TryParse(array[num++], out questPrototype.completeDialogId);
			DataMgr.ConditionMakeInt64(modid, ref questPrototype.completeDialogId, Dialoguelist.IsModReserve);
			long.TryParse(array[num++], out questPrototype.questName);
			num++;
			long.TryParse(array[num++], out questPrototype.questDes);
			num++;
			num++;
			DataMgr.ConditionMakeInt64(modid, ref questPrototype.questName, Stringlang.IsModReserve);
			DataMgr.ConditionMakeInt64(modid, ref questPrototype.questDes, Stringlang.IsModReserve);
			int.TryParse(array[num++], out questPrototype.questRewardType);
			questPrototype.strJieMi = StringPool.InternZero(array[num++]);
			int.TryParse(array[num++], out questPrototype.qiyuRegionId);
			int.TryParse(array[num++], out questPrototype.qiyuRegionStringId);
			long.TryParse(array[num++], out questPrototype.jiemiDes);
			questPrototype.finishAcceptQuestId = StringPool.InternZero(array[num++]);
			int result = 0;
			int.TryParse(array[num++], out result);
			questPrototype.autoSave = result == 1;
			if (num < array.Length)
			{
				int.TryParse(array[num++], out questPrototype.extParam);
			}
			num++;
			num++;
			DataMgr.MakeInt64(modid, ref questPrototype.Id);
			mTemplateList.Add(questPrototype.Id, questPrototype);
			if (questPrototype.finish_condition_groupid != 0L)
			{
				DataMgr.MakeInt64(modid, ref questPrototype.finish_condition_groupid);
			}
		}
	}

	public string GetJieMiDes()
	{
		return Stringlang.GetStr(jiemiDes);
	}

	private NewConditionType GetJieMiConditionType(int originType)
	{
		switch ((ConditionCheck.ExtraConditonType)originType)
		{
		case ConditionCheck.ExtraConditonType.ETC_Item:
			return NewConditionType.Item;
		case ConditionCheck.ExtraConditonType.ECT_Social:
			return NewConditionType.AutoChat2;
		case ConditionCheck.ExtraConditonType.ETC_Item_Geted:
			return NewConditionType.Item;
		case ConditionCheck.ExtraConditonType.ECT_Bubble:
			return NewConditionType.IsBubbleChatHappened;
		default:
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("不支持的jiemi condition type {0} 请联系程序", originType);
			}
			return NewConditionType.None;
		}
	}

	private void ParseXuanShangJieMiShowConds()
	{
		using (sParseXuanShangJieMiShowConds.Auto())
		{
			if (!Tools.IsStrAvailable(strJieMi))
			{
				return;
			}
			List<QuestJieMi> list = new List<QuestJieMi>();
			string[] array = strJieMi.Split('&');
			if (array.Length == 2)
			{
				string[] array2 = array[1].Split('|');
				for (int i = 0; i < array2.Length; i++)
				{
					QuestJieMi infoById = QuestJieMi.GetInfoById(int.Parse(array2[i]));
					if (infoById != null)
					{
						list.Add(infoById);
					}
				}
			}
			List<int> list2 = new List<int>();
			foreach (QuestJieMi item in list)
			{
				if (!Tools.IsStrAvailable(item.strShowCondition))
				{
					continue;
				}
				string[] array3 = item.strShowCondition.Split("&");
				if (array3.Length < 2)
				{
					continue;
				}
				string[] array2 = array3[1].Split(";");
				for (int i = 0; i < array2.Length; i++)
				{
					string text = array2[i];
					NewCondDef newCondDef = new NewCondDef();
					newCondDef.m_Negation = text.EndsWith("!");
					if (newCondDef.m_Negation)
					{
						text = text.Substring(0, text.Length - 1);
					}
					string[] array4 = text.Split("|");
					if (array4.Length != 0)
					{
						newCondDef.m_NewConditionType = GetJieMiConditionType(int.Parse(array4[0]));
						List<string> param = array4.ToList();
						newCondDef.ParseParam(param);
						newCondDef.ModId = ModId;
						if (!list2.Contains((int)newCondDef.m_NewConditionType))
						{
							list2.Add((int)newCondDef.m_NewConditionType);
						}
						if (!m_JieMiShowConditionDic.ContainsKey(item.Id))
						{
							m_JieMiShowConditionDic[item.Id] = new List<NewCondDef>();
						}
						m_JieMiShowConditionDic[item.Id].Add(newCondDef);
					}
				}
			}
			m_AllJieMiShowCondType = list2.Sum();
		}
	}

	public static List<QuestPrototype> findCondByKey(QuestConKey key)
	{
		if (condTriggerList.ContainsKey(key))
		{
			return condTriggerList[key];
		}
		return null;
	}

	public void RegisterTrigger()
	{
		if (finish_condition_groupid != 0L)
		{
			List<ConditionPrototype> infoListByGroup = ConditionPrototype.GetInfoListByGroup(finish_condition_groupid);
			if (infoListByGroup != null)
			{
				foreach (ConditionPrototype item in infoListByGroup)
				{
					RegisterTrigger(item);
				}
			}
		}
		foreach (KeyValuePair<int, List<NewCondDef>> item2 in m_JieMiShowConditionDic)
		{
			foreach (NewCondDef item3 in item2.Value)
			{
				RegisterCondDef(item3);
			}
		}
	}

	public void RegisterCondDef(NewCondDef cond)
	{
		QuestConKey key = new QuestConKey
		{
			condtyp = conditiontype.none
		};
		if (cond.m_NewConditionType == NewConditionType.IsBeatSomeNPC)
		{
			if (cond.param1 == 1)
			{
				key.condtyp = conditiontype.win;
			}
			else
			{
				key.condtyp = conditiontype.kill;
			}
			key.condValue = cond.param0;
		}
		else if (cond.m_NewConditionType == NewConditionType.KillNpcCount)
		{
			key.condtyp = conditiontype.kill;
			key.condValue = cond.param0;
		}
		else if (cond.m_NewConditionType == NewConditionType.NpcJiaoHuGuo)
		{
			key.condtyp = conditiontype.npcJiaoHuGuo;
			key.condValue = cond.param0;
		}
		else if (cond.m_NewConditionType == NewConditionType.IsBubbleChatHappened)
		{
			key.condtyp = conditiontype.IsBubbleChatHappened;
			key.condValue = cond.param0;
			long id = cond.param0;
			DataMgr.ConditionMakeInt64(cond.ModId, ref id, Dialoguelist.IsModReserve);
			Dialoguelist value = null;
			Dialoguelist.mTemplateList.TryGetValue(id, out value);
			if (value != null)
			{
				key.condValue = value.groupId;
			}
		}
		else if (cond.m_NewConditionType == NewConditionType.IsNpcAutoChatFinished)
		{
			key.condtyp = conditiontype.IsNpcAutoChatFinished;
			key.condValue = cond.param0;
		}
		else if (cond.m_NewConditionType == NewConditionType.AutoChat)
		{
			key.condtyp = conditiontype.AutoChat;
			key.condValue = cond.param0;
		}
		else if (cond.m_NewConditionType == NewConditionType.AutoChat2)
		{
			key.condtyp = conditiontype.AutoChat2;
			key.condValue = cond.param1;
		}
		else if (cond.m_NewConditionType == NewConditionType.Item)
		{
			key.condtyp = conditiontype.hasitem;
			key.condValue = cond.param0;
		}
		if (key.condtyp != conditiontype.none)
		{
			if (!condTriggerList.ContainsKey(key))
			{
				condTriggerList.Add(key, new List<QuestPrototype>());
			}
			condTriggerList[key].Add(this);
		}
	}

	public void RegisterTrigger(ConditionPrototype condProto)
	{
		if (condProto.type == conditiontype.win || condProto.type == conditiontype.kill)
		{
			foreach (long npcId in condProto.conditionData.npcIdsData.npcIds)
			{
				QuestConKey key = new QuestConKey
				{
					condtyp = condProto.type,
					condValue = npcId
				};
				if (!condTriggerList.ContainsKey(key))
				{
					condTriggerList.Add(key, new List<QuestPrototype>());
				}
				condTriggerList[key].Add(this);
			}
		}
		foreach (NewCondDef newCondition in condProto.m_NewConditions)
		{
			RegisterCondDef(newCondition);
		}
	}

	public static void CreateFromCsvRow(string[] array)
	{
		LoadCSV(0, array);
	}

	public static void ClearModData()
	{
		DataMgr.ForeachClearDictionary(mTemplateList);
	}

	public static bool OnLoadFinish()
	{
		condTriggerList.Clear();
		foreach (KeyValuePair<long, QuestPrototype> mTemplate in mTemplateList)
		{
			mTemplate.Value.root_quest_id = getQuestRoot(mTemplate.Key)?.Id ?? 0;
			mTemplate.Value.ParseXuanShangJieMiShowConds();
			mTemplate.Value.RegisterTrigger();
		}
		return true;
	}

	public static QuestPrototype GetInfoById(long questId)
	{
		QuestPrototype result = null;
		if (mTemplateList.ContainsKey(questId))
		{
			result = mTemplateList[questId];
		}
		else if (questId != 0 && questId != 1)
		{
			Debug.LogException(new Exception($"questId:{questId}，配置表中没有配置这个任务id"));
		}
		return result;
	}

	public static QuestPrototype GetQuestRoot(long id)
	{
		QuestPrototype infoById = GetInfoById(id);
		if (infoById == null)
		{
			return null;
		}
		if (infoById.root_quest_id != 0L)
		{
			infoById = GetInfoById(infoById.root_quest_id);
		}
		return infoById;
	}

	private static QuestPrototype getQuestRoot(long id)
	{
		QuestPrototype infoById = GetInfoById(id);
		if (infoById == null)
		{
			return null;
		}
		while (infoById != null && infoById.preQuestId != 0L)
		{
			infoById = GetInfoById(infoById.preQuestId);
		}
		return infoById;
	}

	public static int GetQuestFinishTime(long id)
	{
		int num = 0;
		QuestPrototype infoById = GetInfoById(id);
		if (infoById == null)
		{
			return num;
		}
		QuestPrototype questPrototype = infoById;
		do
		{
			num += questPrototype.limittime;
			questPrototype = GetInfoById(questPrototype.preQuestId);
		}
		while (questPrototype != null && questPrototype.preQuestId > 0);
		return num;
	}

	public static string GetNameStr(QuestPrototype info)
	{
		if (info == null)
		{
			return null;
		}
		return Stringlang.GetStr(info.questName);
	}

	public static string GetDescStr(QuestPrototype info)
	{
		if (info == null)
		{
			return null;
		}
		return Stringlang.GetStr(info.questDes);
	}

	public static string GetTableName()
	{
		return string.Format("{0}{1}", "questprototype", AppGame.Instance.IsDangMoJiangHu ? "_dangmojianghu" : "");
	}

	public static void CheckQuestError()
	{
		foreach (KeyValuePair<long, QuestPrototype> mTemplate in mTemplateList)
		{
			if (mTemplate.Value != null && mTemplate.Value.next_quest_id != 0L && !mTemplateList.ContainsKey(mTemplate.Value.next_quest_id))
			{
				DebugManager.ExDebugLogErrorFormat("任务:{0}的下一个任务:{1}没有配置在表中", mTemplate.Key, mTemplate.Value.next_quest_id);
			}
		}
	}
}
