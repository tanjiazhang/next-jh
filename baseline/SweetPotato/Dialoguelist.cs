using System;
using System.Collections.Generic;
using LitJson;
using UnityEngine;

namespace SweetPotato;

public class Dialoguelist : UIItemData
{
	public enum ChatType
	{
		talkDown,
		talkCenter,
		talkChoose,
		talkCinematic,
		talkPaoPao,
		talkPaoPao2,
		talkNarrator,
		talkTop,
		talkAuto
	}

	public enum ChatSubType
	{
		talkLeft,
		talkRight
	}

	public enum AuctionDialogueGroup : long
	{
		OPEN = 20001L,
		ITEM_BEGIN,
		NPC_BID,
		NPC_PASS,
		PLAYER_EXPEL,
		BACKDOOR_TALK,
		BACKDOOR_HIGH_PRICE,
		BACKDOOR_REALM_THREATEN,
		BACKDOOR_STATUS_THREATEN,
		BACKDOOR_NEVER_MIND,
		BACKDOOR_SUCCESS,
		ITEM_FINISH,
		ITEM_NEW_BEGIN,
		HALFTIME
	}

	public static DataStructLoadFunc loadFunc = new DataStructLoadFunc(CreateFromCsvRow, preLoad);

	public static Dictionary<long, Dialoguelist> mTemplateList = new Dictionary<long, Dialoguelist>();

	public static Dictionary<long, List<Dialoguelist>> mTemplateListCameraTarget = new Dictionary<long, List<Dialoguelist>>();

	public static Dictionary<long, Dictionary<int, List<Dialoguelist>>> auctionDialogueDict = new Dictionary<long, Dictionary<int, List<Dialoguelist>>>();

	public static int virtualDialogueId = 900000000;

	public long id;

	public long nextid;

	public ChatSubType chatsubtype;

	public long cameratarget;

	public long chatlangid;

	public long nameid;

	public long groupId;

	private DialogueSubData subData;

	public int chatlangid1;

	public byte chattype;

	public int moduleId;

	public int emojiId;

	private string[] scriptParam;

	public string chatString;

	public WeakReference<Item> m_OwnedPlayerItem;

	public static DataMgr.ConditionCheck IsModReserve = (long id) => id >= 1300000000;

	public AnswerConditions[] bubbleCondition
	{
		get
		{
			if (subData == null)
			{
				return null;
			}
			return subData.bubbleCondition;
		}
		set
		{
			if (value != null && value.Length != 0)
			{
				if (subData == null)
				{
					subData = new DialogueSubData();
				}
				subData.bubbleCondition = value;
			}
		}
	}

	public string xiuxianAnimCondition
	{
		get
		{
			if (subData == null)
			{
				return "0";
			}
			return subData.xiuxianAnimCondition;
		}
		set
		{
			if (!string.IsNullOrEmpty(value) && !(value == "0"))
			{
				if (subData == null)
				{
					subData = new DialogueSubData();
				}
				subData.xiuxianAnimCondition = value;
			}
		}
	}

	public string questionFunction1
	{
		get
		{
			if (subData == null)
			{
				return "0";
			}
			return subData.questionFunction1;
		}
		set
		{
			if (!string.IsNullOrEmpty(value) && !(value == "0"))
			{
				if (subData == null)
				{
					subData = new DialogueSubData();
				}
				subData.questionFunction1 = value;
			}
		}
	}

	public AnswerConditions[] questionFunction2
	{
		get
		{
			if (subData == null)
			{
				return null;
			}
			return subData.questionFunction2;
		}
		set
		{
			if (value != null && value.Length != 0)
			{
				if (subData == null)
				{
					subData = new DialogueSubData();
				}
				subData.questionFunction2 = value;
			}
		}
	}

	public int scriptId
	{
		get
		{
			if (subData == null)
			{
				return 0;
			}
			return subData.scriptId;
		}
		set
		{
			if (value != 0)
			{
				if (subData == null)
				{
					subData = new DialogueSubData();
				}
				subData.scriptId = value;
			}
		}
	}

	public int conditionscriptId
	{
		get
		{
			if (subData == null)
			{
				return 0;
			}
			return subData.conditionscriptId;
		}
		set
		{
			if (value != 0)
			{
				if (subData == null)
				{
					subData = new DialogueSubData();
				}
				subData.conditionscriptId = value;
			}
		}
	}

	public long npcId
	{
		get
		{
			if (subData == null)
			{
				return 0L;
			}
			return subData.npcId;
		}
		set
		{
			if (value != 0L)
			{
				if (subData == null)
				{
					subData = new DialogueSubData();
				}
				subData.npcId = value;
			}
		}
	}

	public int ModId => DataMgr.GetModId(id);

	public static void ClearDynamicItem()
	{
		for (int i = 0; i < 100; i++)
		{
			mTemplateList.Remove(i);
		}
	}

	public static void Save(JsonWriterWrap data)
	{
		data.WriteProperty("virtualDialogueId", virtualDialogueId);
	}

	public static void Load(JsonData data)
	{
		if (data.Keys.Contains("virtualDialogueId"))
		{
			virtualDialogueId = int.Parse(data["virtualDialogueId"].ToString());
		}
	}

	public static void ClearData()
	{
		ClearDynamicItem();
		List<long> list = new List<long>();
		foreach (KeyValuePair<long, Dialoguelist> mTemplate in mTemplateList)
		{
			if (IsVirtualDialogue(mTemplate.Key))
			{
				list.Add(mTemplate.Key);
			}
		}
		foreach (long item in list)
		{
			mTemplateList.Remove(item);
		}
	}

	public static void ClearModData()
	{
		DataMgr.ForeachClearDictionary(mTemplateList);
	}

	public static Dialoguelist GetInfoById(long id)
	{
		if (id <= 0)
		{
			return null;
		}
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		if (id < 900000000 && Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("Dialoguelist==null,id:{0}", id);
		}
		return null;
	}

	public static bool IsVirtualDialogue(long id)
	{
		if (id >= 900000000)
		{
			return DataMgr.GetModId(id) == 0;
		}
		return false;
	}

	public static bool IsModGroupReserve(long groupId)
	{
		return groupId >= 13000000;
	}

	public static void LoadCSV(int modId, string[] array)
	{
		if (array.Length == 0)
		{
			return;
		}
		Dialoguelist dialoguelist = new Dialoguelist();
		int num = 0;
		long.TryParse(array[num++], out dialoguelist.id);
		if (modId == 0 && dialoguelist.id >= virtualDialogueId && Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("Dialoguelist.id:{0}数字太大了，请修改序列号规划", dialoguelist.id);
		}
		long.TryParse(array[num++], out dialoguelist.nextid);
		byte.TryParse(array[num++], out dialoguelist.chattype);
		Enum.TryParse<ChatSubType>(array[num++], out dialoguelist.chatsubtype);
		long.TryParse(array[num++], out dialoguelist.cameratarget);
		long.TryParse(array[num++], out dialoguelist.chatlangid);
		DataMgr.ConditionMakeInt64(modId, ref dialoguelist.chatlangid, Stringlang.IsModReserve);
		int.TryParse(array[num++], out dialoguelist.chatlangid1);
		long.TryParse(array[num++], out dialoguelist.nameid);
		DataMgr.ConditionMakeInt64(modId, ref dialoguelist.nameid, Stringlang.IsModReserve);
		long.TryParse(array[num++], out dialoguelist.groupId);
		DataMgr.ConditionMakeInt64(modId, ref dialoguelist.groupId, IsModGroupReserve);
		dialoguelist.bubbleCondition = GameManualData.ParseCondition(array[num++]);
		dialoguelist.xiuxianAnimCondition = StringPool.InternZero(array[num++]);
		dialoguelist.questionFunction1 = StringPool.InternZero(array[num++]);
		dialoguelist.questionFunction2 = GameManualData.ParseCondition(array[num++]);
		int.TryParse(array[num++], out dialoguelist.moduleId);
		int result = 0;
		int.TryParse(array[num++], out result);
		dialoguelist.scriptId = result;
		int.TryParse(array[num++], out dialoguelist.emojiId);
		int result2 = 0;
		int.TryParse(array[num++], out result2);
		dialoguelist.conditionscriptId = result2;
		for (int i = 0; i < 11; i++)
		{
			string text = StringPool.InternZero(array[num++]);
			if (!(text == "0"))
			{
				if (dialoguelist.scriptParam == null)
				{
					dialoguelist.scriptParam = new string[11];
				}
				dialoguelist.scriptParam[i] = text;
			}
		}
		long result3 = 0L;
		long.TryParse(array[num++], out result3);
		DataMgr.ConditionMakeInt64(modId, ref result3, NpcPrototype.IsModReserve);
		dialoguelist.npcId = result3;
		DataMgr.ConditionMakeInt64(modId, ref dialoguelist.id, IsModReserve);
		DataMgr.ConditionMakeInt64(modId, ref dialoguelist.nextid, IsModReserve);
		mTemplateList[dialoguelist.id] = dialoguelist;
		if (dialoguelist.cameratarget != 0L)
		{
			if (!mTemplateListCameraTarget.ContainsKey(dialoguelist.cameratarget))
			{
				mTemplateListCameraTarget[dialoguelist.cameratarget] = new List<Dialoguelist>();
			}
			mTemplateListCameraTarget[dialoguelist.cameratarget].Add(dialoguelist);
		}
		if (IsAuctionGroup(dialoguelist.groupId))
		{
			if (!auctionDialogueDict.ContainsKey(dialoguelist.groupId))
			{
				auctionDialogueDict[dialoguelist.groupId] = new Dictionary<int, List<Dialoguelist>>();
			}
			if (!auctionDialogueDict[dialoguelist.groupId].ContainsKey(dialoguelist.moduleId))
			{
				auctionDialogueDict[dialoguelist.groupId][dialoguelist.moduleId] = new List<Dialoguelist>();
			}
			auctionDialogueDict[dialoguelist.groupId][dialoguelist.moduleId].Add(dialoguelist);
		}
	}

	private static bool IsAuctionGroup(long groupId)
	{
		try
		{
			object value = Enum.ToObject(typeof(AuctionDialogueGroup), groupId);
			return Enum.IsDefined(typeof(AuctionDialogueGroup), value);
		}
		catch
		{
			return false;
		}
	}

	public static Dialoguelist GetAuctionDialogue(AuctionDialogueGroup group, int modelId = 0)
	{
		Dialoguelist dialoguelist = null;
		if (auctionDialogueDict.TryGetValue((long)group, out var value))
		{
			List<Dialoguelist> list = new List<Dialoguelist>();
			if (value.TryGetValue(0, out var value2))
			{
				list.AddRange(value2);
			}
			if (modelId != 0 && value.TryGetValue(modelId, out var value3))
			{
				list.AddRange(value3);
			}
			dialoguelist = ((list.Count > 0) ? list[UnityEngine.Random.Range(0, list.Count)] : null);
		}
		if (dialoguelist == null && Debuger.EnableLog)
		{
			Debuger.LogError($"Acution Error: can not get dialogue by groupid {(long)group} and moduleid {modelId}");
		}
		return dialoguelist;
	}

	public static void preLoad(int allCnt)
	{
		DataMgr.EnsureCapacityictionary(ref mTemplateList, allCnt);
	}

	public static void CreateFromCsvRow(string[] array)
	{
		LoadCSV(0, array);
	}

	public string GetScriptParam(string id)
	{
		if (scriptParam == null)
		{
			return "0";
		}
		switch (id)
		{
		case "_1":
			if (scriptParam[0] != null)
			{
				return scriptParam[0];
			}
			return "0";
		case "_2":
			if (scriptParam[1] != null)
			{
				return scriptParam[1];
			}
			return "0";
		case "_3":
			if (scriptParam[2] != null)
			{
				return scriptParam[2];
			}
			return "0";
		case "_4":
			if (scriptParam[3] != null)
			{
				return scriptParam[3];
			}
			return "0";
		case "_5":
			if (scriptParam[4] != null)
			{
				return scriptParam[4];
			}
			return "0";
		case "_6":
			if (scriptParam[5] != null)
			{
				return scriptParam[5];
			}
			return "0";
		case "_7":
			if (scriptParam[6] != null)
			{
				return scriptParam[6];
			}
			return "0";
		case "_8":
			if (scriptParam[7] != null)
			{
				return scriptParam[7];
			}
			return "0";
		case "_9":
			if (scriptParam[8] != null)
			{
				return scriptParam[8];
			}
			return "0";
		case "_10":
			if (scriptParam[9] != null)
			{
				return scriptParam[9];
			}
			return "0";
		case "_11":
			if (scriptParam[10] != null)
			{
				return scriptParam[10];
			}
			return "0";
		default:
			return "";
		}
	}

	public static string GetTableName()
	{
		return string.Format("{0}{1}", "dialoguelist", AppGame.Instance.IsDangMoJiangHu ? "_dangmojianghu" : "");
	}

	public static AnswerConditions[] GetBubbleCondition2(Dialoguelist info)
	{
		if (info != null && info.chattype == 4)
		{
			return info.questionFunction2;
		}
		return null;
	}

	public static void CheckConfigError(Dialoguelist _DataInfo)
	{
		int num = _DataInfo.scriptId;
		if (num != 0 && !ClientScriptsDef.mTemplateList.TryGetValue((uint)num, out var _))
		{
			DebugManager.ExDebugLogErrorFormat("Dialoguelist对话id:{0}结束后脚本:{1}不存在", _DataInfo.id, num);
			Tools.WriteIntoTxt($"Dialoguelist对话id:{_DataInfo.id}结束后脚本:{num}不存在", "DialoguelistError");
		}
	}

	public static Dialoguelist GetFirstDialoguelist(Dialoguelist dialoguelist, List<Dialoguelist> serchList)
	{
		if (dialoguelist == null || serchList == null || serchList.Count == 0)
		{
			return dialoguelist;
		}
		Dialoguelist dialoguelist2 = dialoguelist;
		int num = 0;
		int num2 = serchList.Count + 2;
		while (num++ < num2)
		{
			Dialoguelist dialoguelist3 = null;
			for (int i = 0; i < serchList.Count; i++)
			{
				Dialoguelist dialoguelist4 = serchList[i];
				if (dialoguelist4.nextid == dialoguelist2.id)
				{
					dialoguelist3 = dialoguelist4;
					break;
				}
			}
			if (dialoguelist3 == null)
			{
				return dialoguelist2;
			}
			dialoguelist2 = dialoguelist3;
		}
		return dialoguelist2;
	}

	public static int GetQuestTrigerByIndex(Dialoguelist info, int index)
	{
		int result = 0;
		if (index == 0 && info != null && !string.IsNullOrEmpty(info.questionFunction1))
		{
			int.TryParse(info.questionFunction1, out result);
		}
		return result;
	}

	public static AnswerConditions[] GetTalkAutoDisableCondition(Dialoguelist info)
	{
		if (info != null && info.chattype == 8)
		{
			return info.questionFunction2;
		}
		return null;
	}

	public static string GetTalkAutoCondition(Dialoguelist info)
	{
		string result = "";
		if (info != null && info.chattype == 8)
		{
			result = info.questionFunction1;
		}
		return result;
	}
}
