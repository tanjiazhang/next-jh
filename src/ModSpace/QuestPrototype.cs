using System;
using System.Collections.Generic;
using UnityEngine;

namespace ModSpace;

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

	public static int ModReserveId = 10000000;

	public static Dictionary<long, QuestPrototype> mTemplateList = new Dictionary<long, QuestPrototype>();

	public static int MAX_QUEST_REWARD_NUM = 4;

	[MyReadOnly]
	[MyCustom(LocalStringType.modreflect_questid_id_name, LocalStringType.None, InputGroupType.None, "", false)]
	public long Id;

	[MyCustom(LocalStringType.modreflect_quest_type_name, LocalStringType.None, InputGroupType.None, "", false)]
	public QUEST_TYPE questType;

	private long questName;

	[Name]
	[MyCustom(LocalStringType.modreflect_quest_name_name, LocalStringType.None, InputGroupType.None, "", false)]
	public string QuestNameStr;

	public int limittime;

	[MyCustom(LocalStringType.modreflect_quest_lim_name, LocalStringType.None, InputGroupType.None, "", false)]
	public int limittime1;

	[MyCustom(LocalStringType.modreflect_quest_preid_name, LocalStringType.None, InputGroupType.QuestionPreGroup, "", false)]
	public long preQuestId;

	[MyCustom(LocalStringType.modreflect_quest_nextid_name, LocalStringType.None, InputGroupType.QuestionNextGroup, "", false)]
	public long next_quest_id;

	public long finish_condition_groupid;

	[MyCustom(LocalStringType.modreflect_quest_reward_name, LocalStringType.None, InputGroupType.LootGroup, "", false)]
	public long rewardid;

	[MyCustom(LocalStringType.modreflect_quest_acs_name, LocalStringType.None, InputGroupType.YedGroup, "", false)]
	public long scriptAccept;

	[MyCustom(LocalStringType.modreflect_quest_coms_name, LocalStringType.None, InputGroupType.YedGroup, "", false)]
	public long scriptComplete;

	[MyCustom(LocalStringType.modreflect_quest_acd_name, LocalStringType.None, InputGroupType.DialogueListGroup, "", false)]
	public long acceptdialogId;

	[MyCustom(LocalStringType.modreflect_quest_comd_name, LocalStringType.None, InputGroupType.DialogueListGroup, "", false)]
	public long completeDialogId;

	[MyCustom(LocalStringType.modreflect_quest_des_name, LocalStringType.None, InputGroupType.DialogueListGroup, "", false)]
	public long questDes;

	public int questRewardType;

	public string strJieMi;

	public int qiyuRegionId;

	public int qiyuRegionStringId;

	public string jiemiDes;

	public string finishAcceptQuestId;

	[MyCustom(LocalStringType.modreflect_quest_save_name, LocalStringType.None, InputGroupType.None, "", false)]
	public bool autoSave;

	public int extParam;

	public int isExportMod;

	public string groupName = "";

	public static bool IsModReserve(long id)
	{
		return id >= 10000000;
	}

	public static void LoadCSV(int modId, string[] array)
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
			num++;
			num++;
			long.TryParse(array[num++], out questPrototype.finish_condition_groupid);
			long.TryParse(array[num++], out questPrototype.rewardid);
			long.TryParse(array[num++], out questPrototype.scriptAccept);
			questPrototype.scriptAccept = 1002L;
			long.TryParse(array[num++], out questPrototype.scriptComplete);
			long.TryParse(array[num++], out questPrototype.acceptdialogId);
			long.TryParse(array[num++], out questPrototype.completeDialogId);
			long.TryParse(array[num++], out questPrototype.questName);
			num++;
			long.TryParse(array[num++], out questPrototype.questDes);
			num++;
			num++;
			int.TryParse(array[num++], out questPrototype.questRewardType);
			questPrototype.strJieMi = array[num++];
			int.TryParse(array[num++], out questPrototype.qiyuRegionId);
			int.TryParse(array[num++], out questPrototype.qiyuRegionStringId);
			questPrototype.jiemiDes = array[num++];
			questPrototype.finishAcceptQuestId = array[num++];
			bool.TryParse(array[num++], out questPrototype.autoSave);
			int.TryParse(array[num++], out questPrototype.extParam);
			if (num < array.Length)
			{
				int.TryParse(array[num++], out questPrototype.isExportMod);
			}
			if (num < array.Length)
			{
				questPrototype.groupName = array[num++];
			}
			if (modId > 0 || questPrototype.isExportMod == 1)
			{
				mTemplateList.Add(questPrototype.Id, questPrototype);
			}
			ModReserveId = Math.Max(ModReserveId, (int)questPrototype.Id);
		}
	}

	public void LoadFinished()
	{
		QuestNameStr = Stringlang.GetStr(questName);
	}

	public override string GetName()
	{
		if (string.IsNullOrEmpty(QuestNameStr))
		{
			QuestNameStr = string.Format(LocalString.modquestname, Id.ToString());
		}
		return QuestNameStr;
	}

	public string GetGroupName()
	{
		if (string.IsNullOrEmpty(groupName))
		{
			groupName = string.Format(LocalString.modquestname, Id.ToString());
		}
		return groupName;
	}

	public override void SetName(string name)
	{
		QuestNameStr = name;
	}

	public void SetGroupName(string name)
	{
		QuestPrototype value = this;
		while (value != null)
		{
			value.groupName = name;
			long key = value.next_quest_id;
			mTemplateList.TryGetValue(key, out value);
		}
	}

	public override long GetId()
	{
		return Id;
	}

	public static void CreateFromCsvRow(string[] array)
	{
		LoadCSV(0, array);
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

	public static string GetTableName()
	{
		return "questprototype";
	}

	public string ToStringDB()
	{
		Stringlang.PushStringLang(QuestNameStr, ref questName);
		return string.Join("#", Id, (int)questType, limittime, limittime1, preQuestId, next_quest_id, 0, "", finish_condition_groupid, rewardid, scriptAccept, scriptComplete, acceptdialogId, completeDialogId, questName, "", questDes, "", "", questRewardType, strJieMi, qiyuRegionId, qiyuRegionStringId, jiemiDes, finishAcceptQuestId, autoSave ? 1 : 0, extParam, isExportMod, groupName);
	}
}
