using System;
using System.Collections.Generic;

namespace ModSpace;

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

	public static Dictionary<long, Dialoguelist> mTemplateList = new Dictionary<long, Dialoguelist>();

	public static Dictionary<long, List<Dialoguelist>> mTemplateGroupList = new Dictionary<long, List<Dialoguelist>>();

	public static int ModReserveId = 350000000;

	public static int MaxGroupId = 3500000;

	[MyReadOnly]
	[MyCustom(LocalStringType.modreflect_dia_id_name, LocalStringType.None, InputGroupType.None, "", false)]
	public long id;

	[MyDataProvider("NextDialogList")]
	[MyCustom(LocalStringType.modreflect_dia_nextid_name, LocalStringType.None, InputGroupType.DialogueListGroup, "", false)]
	public long nextid;

	public byte chattype;

	public ChatSubType chatsubtype;

	[MyCustom(LocalStringType.modreflect_dia_npcid_name, LocalStringType.modreflect_dia_npcid_des, InputGroupType.NpcGroup, "", false)]
	public long chatNpcId;

	public long cameratarget;

	[Name]
	[MyStrInput]
	[MyCustom(LocalStringType.modreflect_dia_chatstring_name, LocalStringType.None, InputGroupType.None, "", false)]
	public string chatString;

	public long chatlangid;

	public int chatlangid1;

	public int nameid;

	public int groupId;

	public string bubbleCondition;

	public string xiuxianAnimCondition;

	public string questionFunction1;

	public string questionFunction2;

	public int moduleId;

	public int emojiId;

	public int scriptId;

	public int conditionscriptId;

	public long characterId;

	public string[] scriptParam = new string[11];

	public static bool IsModReserve(long id)
	{
		return id >= 1300000000;
	}

	public static Dialoguelist CreatePrototype(int groupId)
	{
		List<Dialoguelist> value = null;
		if (mTemplateGroupList.TryGetValue(groupId, out value))
		{
			Dialoguelist dialoguelist = new Dialoguelist();
			value.Add(dialoguelist);
			dialoguelist.groupId = groupId;
			dialoguelist.id = dialoguelist.groupId * 100 + value.Count;
			dialoguelist.chatString = LocalString.modinputtalkcontent;
			mTemplateList.Add(dialoguelist.id, dialoguelist);
			return dialoguelist;
		}
		return null;
	}

	public static void CreateDialogueListGroup()
	{
		Dialoguelist dialoguelist = new Dialoguelist();
		dialoguelist.groupId = ++MaxGroupId;
		dialoguelist.id = dialoguelist.groupId * 100 + 1;
		dialoguelist.chatString = LocalString.modinputtalkcontent;
		List<Dialoguelist> list = new List<Dialoguelist>();
		list.Add(dialoguelist);
		mTemplateGroupList.Add(dialoguelist.groupId, list);
		mTemplateList.Add(dialoguelist.id, dialoguelist);
	}

	public override long GetId()
	{
		return id;
	}

	public override string GetName()
	{
		if (string.IsNullOrEmpty(chatString))
		{
			chatString = "....";
		}
		return chatString;
	}

	public override void SetName(string name)
	{
		chatString = name;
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

	public void LoadFinished()
	{
		chatString = Stringlang.GetStr(chatlangid);
	}

	public static void LoadCSV(int modId, string[] array)
	{
		if (array.Length != 0)
		{
			Dialoguelist dialoguelist = new Dialoguelist();
			int num = 0;
			long.TryParse(array[num++], out dialoguelist.id);
			long.TryParse(array[num++], out dialoguelist.nextid);
			byte.TryParse(array[num++], out dialoguelist.chattype);
			Enum.TryParse<ChatSubType>(array[num++], out dialoguelist.chatsubtype);
			long.TryParse(array[num++], out dialoguelist.cameratarget);
			long.TryParse(array[num++], out dialoguelist.chatlangid);
			int.TryParse(array[num++], out dialoguelist.chatlangid1);
			int.TryParse(array[num++], out dialoguelist.nameid);
			int.TryParse(array[num++], out dialoguelist.groupId);
			dialoguelist.bubbleCondition = array[num++];
			dialoguelist.xiuxianAnimCondition = array[num++];
			dialoguelist.questionFunction1 = array[num++];
			dialoguelist.questionFunction2 = array[num++];
			int.TryParse(array[num++], out dialoguelist.moduleId);
			int.TryParse(array[num++], out dialoguelist.scriptId);
			int.TryParse(array[num++], out dialoguelist.emojiId);
			int.TryParse(array[num++], out dialoguelist.conditionscriptId);
			for (int i = 0; i < 11; i++)
			{
				dialoguelist.scriptParam[i] = array[num++];
			}
			long.TryParse(array[num++], out dialoguelist.chatNpcId);
			mTemplateList[dialoguelist.id] = dialoguelist;
			List<Dialoguelist> value = null;
			if (!mTemplateGroupList.TryGetValue(dialoguelist.groupId, out value))
			{
				value = new List<Dialoguelist>();
				mTemplateGroupList.Add(dialoguelist.groupId, value);
			}
			value.Add(dialoguelist);
		}
	}

	public static void LoadFinishedTemplate()
	{
		MaxGroupId = ModReserveId / 100;
	}

	public static void CreateFromCsvRow(string[] array)
	{
		LoadCSV(0, array);
	}

	public string ToStringDB()
	{
		chatlangid = id;
		Stringlang.PushStringLangDialogList(chatString, chatlangid);
		return string.Join("#", id, nextid, chattype, (chatNpcId != 0L) ? 1 : 0, cameratarget, chatlangid, chatlangid1, nameid, groupId, bubbleCondition, xiuxianAnimCondition, questionFunction1, questionFunction2, moduleId, scriptId, emojiId, conditionscriptId, scriptParam[0], scriptParam[1], scriptParam[2], scriptParam[3], scriptParam[4], scriptParam[5], scriptParam[6], scriptParam[7], scriptParam[8], scriptParam[9], scriptParam[10], chatNpcId) + "#";
	}

	public List<UIItemData> NextDialogList(object target)
	{
		List<UIItemData> list = new List<UIItemData>();
		foreach (KeyValuePair<long, Dialoguelist> mTemplate in mTemplateList)
		{
			if (mTemplate.Value.groupId == groupId && mTemplate.Value.id != id)
			{
				list.Add(mTemplate.Value);
			}
		}
		return list;
	}

	public static string GetTableName()
	{
		return "dialoguelist";
	}
}
