using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace ModSpace;

public class ConditionPrototype : UIItemData
{
	public class PreShowCondtion
	{
		[MyCustom(LocalStringType.modreflect_cod_pre_id_name, LocalStringType.None, InputGroupType.ConditionGroup, "", false)]
		public long id;
	}

	public static Dictionary<long, ConditionPrototype> mTemplateList = new Dictionary<long, ConditionPrototype>();

	public static Dictionary<long, List<ConditionPrototype>> QuestConditionProtoGroups = new Dictionary<long, List<ConditionPrototype>>();

	[MyCustom(LocalStringType.modreflect_cod_id_name, LocalStringType.None, InputGroupType.None, "", false)]
	public long id;

	[MyBranch("")]
	[MyCustom(LocalStringType.modreflect_cod_type_name, LocalStringType.None, InputGroupType.None, "", false)]
	public conditiontype type;

	public bool necessary = true;

	public string condition;

	[MyCustom(LocalStringType.modreflect_cod_coddata_name, LocalStringType.None, InputGroupType.None, "", false)]
	public ConditionProtoData conditionData;

	public long groupid;

	[MyCustom(LocalStringType.modreflect_cod_des_name, LocalStringType.None, InputGroupType.None, "", false)]
	public string desc;

	[MyCustom(LocalStringType.modreflect_cod_dia_name, LocalStringType.None, InputGroupType.DialogueListGroup, "", false)]
	public long dialogid;

	[MyDataProvider("FilterDataCondition")]
	[MyCustom(LocalStringType.modreflect_cod_last_name, LocalStringType.None, InputGroupType.None, "", false)]
	public List<PreShowCondtion> lastCondIdList = new List<PreShowCondtion>();

	[MyCustom(LocalStringType.modreflect_cod_sc_name, LocalStringType.None, InputGroupType.None, "", false)]
	private long script;

	public int[] uncompletedialog;

	[MyCustom(LocalStringType.modreflect_cod_delitem_name, LocalStringType.None, InputGroupType.None, "", false)]
	public List<ItemIdNumData> deleteItemDic = new List<ItemIdNumData>();

	[MyCustom(LocalStringType.modreflect_cod_additem_name, LocalStringType.None, InputGroupType.None, "", false)]
	public List<ItemIdNumData> addItemDic = new List<ItemIdNumData>();

	[MyCustom(LocalStringType.modreflect_cod_pos_name, LocalStringType.None, InputGroupType.None, "CheckSourcePos", false)]
	public string sourcepos;

	public long lootgroupId;

	public string modattri;

	[MyCustom(LocalStringType.modreflect_cod_att_name, LocalStringType.None, InputGroupType.None, "", false)]
	public AttriMod attris = new AttriMod();

	public int conditionShowAnimId;

	public string desc1;

	public string showCondition;

	public int qiyuForceFinish;

	public int notShowWinOrKillFinishedAnim;

	[MyCustom(LocalStringType.modreflect_cod_pick_name, LocalStringType.None, InputGroupType.None, "", false)]
	public bool autoShiQu;

	[MyCustom(LocalStringType.modreflect_cod_tip_name, LocalStringType.None, InputGroupType.None, "", false)]
	public bool kunnanTiShi;

	public int actionOrder;

	public long conditionscriptid;

	public string[] scriptParam = new string[11];

	public static int ModReserveId = 10200000;

	public ConditionPrototype()
	{
		conditionData = new ConditionProtoData(this);
	}

	public override long GetId()
	{
		return id;
	}

	public override string GetName()
	{
		if (string.IsNullOrEmpty(desc))
		{
			return "目标 " + id;
		}
		return desc;
	}

	public static bool IsModReserve(long id)
	{
		return id >= 10200000;
	}

	public List<UIItemData> FilterDataCondition(object target)
	{
		List<UIItemData> list = new List<UIItemData>();
		if (QuestConditionProtoGroups.TryGetValue(groupid, out var value))
		{
			foreach (ConditionPrototype item in value)
			{
				if (item.id != id)
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	public static void CreateConditonPrototype(long QuestProtoId)
	{
		ConditionPrototype conditionPrototype = new ConditionPrototype();
		conditionPrototype.groupid = QuestProtoId;
		conditionPrototype.id = ++ModReserveId;
		if (!QuestConditionProtoGroups.TryGetValue(QuestProtoId, out var value))
		{
			value = new List<ConditionPrototype>();
			QuestConditionProtoGroups.Add(QuestProtoId, value);
		}
		value.Add(conditionPrototype);
		mTemplateList.Add(conditionPrototype.id, conditionPrototype);
	}

	public static void LoadCSV(int modId, string[] array)
	{
		if (array.Length == 0)
		{
			return;
		}
		ConditionPrototype conditionPrototype = new ConditionPrototype();
		int num = 0;
		long.TryParse(array[num++], out conditionPrototype.id);
		Enum.TryParse<conditiontype>(array[num++], out conditionPrototype.type);
		int result = 0;
		int.TryParse(array[num++], out result);
		conditionPrototype.necessary = result == 1;
		conditionPrototype.condition = array[num++];
		long.TryParse(array[num++], out conditionPrototype.groupid);
		if (modId == 0)
		{
			num++;
		}
		conditionPrototype.desc = array[num++];
		long.TryParse(array[num++], out conditionPrototype.dialogid);
		string[] array2 = array[num++].Split('|');
		foreach (string s in array2)
		{
			int result2 = 0;
			if (int.TryParse(s, out result2) && result2 != 0)
			{
				PreShowCondtion item = new PreShowCondtion();
				conditionPrototype.lastCondIdList.Add(item);
			}
		}
		long.TryParse(array[num++], out conditionPrototype.script);
		conditionPrototype.uncompletedialog = Tools.SplitToIntArray(array[num++], '|');
		string text = array[num++];
		if (Tools.IsStrAvailable(text))
		{
			Dictionary<long, int> dictionary = new Dictionary<long, int>();
			array2 = text.Split('&');
			for (int i = 0; i < array2.Length; i++)
			{
				string[] array3 = array2[i].Split('|');
				if (array3.Length == 2)
				{
					long key = long.Parse(array3[0]);
					int value = int.Parse(array3[1]);
					if (!dictionary.ContainsKey(key))
					{
						dictionary.Add(key, value);
					}
				}
				else if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("条件完成扣除的物品字符串配置格式错误,ConditionPrototype.Id:{0}", conditionPrototype.id);
				}
			}
			foreach (KeyValuePair<long, int> item2 in dictionary)
			{
				ItemIdNumData itemIdNumData = new ItemIdNumData();
				itemIdNumData.itemId = item2.Key;
				itemIdNumData.count = item2.Value;
				conditionPrototype.deleteItemDic.Add(itemIdNumData);
			}
		}
		conditionPrototype.sourcepos = array[num++];
		string text2 = array[num++];
		if (Tools.IsStrAvailable(text2))
		{
			Dictionary<long, int> dictionary2 = new Dictionary<long, int>();
			array2 = text2.Split('&');
			for (int i = 0; i < array2.Length; i++)
			{
				string[] array4 = array2[i].Split('|');
				if (array4.Length == 2)
				{
					int num2 = int.Parse(array4[0]);
					int value2 = int.Parse(array4[1]);
					if (!dictionary2.ContainsKey(num2))
					{
						dictionary2.Add(num2, value2);
					}
				}
				else if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("条件完成添加的物品字符串配置格式错误,ConditionPrototype.Id:{0}", conditionPrototype.id);
				}
			}
			foreach (KeyValuePair<long, int> item3 in dictionary2)
			{
				ItemIdNumData itemIdNumData2 = new ItemIdNumData();
				itemIdNumData2.itemId = item3.Key;
				itemIdNumData2.count = item3.Value;
				conditionPrototype.addItemDic.Add(itemIdNumData2);
			}
		}
		long.TryParse(array[num++], out conditionPrototype.lootgroupId);
		conditionPrototype.modattri = array[num++];
		int.TryParse(array[num++], out conditionPrototype.conditionShowAnimId);
		conditionPrototype.desc1 = array[num++];
		conditionPrototype.showCondition = array[num++];
		int.TryParse(array[num++], out conditionPrototype.qiyuForceFinish);
		int.TryParse(array[num++], out conditionPrototype.notShowWinOrKillFinishedAnim);
		bool.TryParse(array[num++], out conditionPrototype.autoShiQu);
		bool.TryParse(array[num++], out conditionPrototype.kunnanTiShi);
		int.TryParse(array[num++], out conditionPrototype.actionOrder);
		long.TryParse(array[num++], out conditionPrototype.conditionscriptid);
		for (int j = 0; j < 11; j++)
		{
			conditionPrototype.scriptParam[j] = array[num++];
		}
		mTemplateList.Add(conditionPrototype.id, conditionPrototype);
		if (!QuestConditionProtoGroups.ContainsKey(conditionPrototype.groupid))
		{
			QuestConditionProtoGroups.Add(conditionPrototype.groupid, new List<ConditionPrototype>());
		}
		QuestConditionProtoGroups[conditionPrototype.groupid].Add(conditionPrototype);
		conditionPrototype.ParseCondition();
		conditionPrototype.ParseModAttri();
		ModReserveId = Math.Max(ModReserveId, (int)conditionPrototype.id);
	}

	public bool CheckSourcePos(FieldInfo info)
	{
		_ = Vector3.zero;
		switch (type)
		{
		case conditiontype.talkedtonpc:
		case conditiontype.hasitem:
		case conditiontype.finishedquest:
		case conditiontype.useitem:
		case conditiontype.learnskill:
		case conditiontype.qiyuCondition:
			return true;
		default:
			return false;
		}
	}

	public bool ConditionShowCheck(FieldInfo info)
	{
		if (ConditionHelper.CheckDir.TryGetValue(type, out var value) && value == info.Name)
		{
			return true;
		}
		return false;
	}

	private List<UIItemData> FilterData(List<UIItemData> list)
	{
		return list;
	}

	public void ParseModAttri()
	{
		if (!string.IsNullOrEmpty(modattri))
		{
			string s = modattri.Split("|")[0];
			string s2 = modattri.Split("|")[1];
			attris.attri = (AttriType)int.Parse(s);
			attris.value = int.Parse(s2);
		}
	}

	public void ParseCondition()
	{
		conditionData = new ConditionProtoData(this);
		conditionData.FormString(condition);
	}

	public static void CreateFromCsvRow(string[] array)
	{
		LoadCSV(0, array);
	}

	public string ToStringDB()
	{
		necessary = true;
		string text = "";
		if (lastCondIdList.Count != 0)
		{
			List<long> list = new List<long>();
			for (int i = 0; i < lastCondIdList.Count; i++)
			{
				list.Add(lastCondIdList[i].id);
			}
			text = string.Join("|", list);
		}
		else
		{
			text = "";
		}
		string text2 = "";
		if (deleteItemDic.Count != 0)
		{
			List<long> list2 = new List<long>();
			List<long> list3 = new List<long>();
			for (int j = 0; j < deleteItemDic.Count; j++)
			{
				list2.Add(deleteItemDic[j].itemId);
				list3.Add(deleteItemDic[j].count);
			}
			string.Join("&", list2.Zip(list3, (long a, long b) => $"{a}|{b}"));
		}
		else
		{
			text2 = "";
		}
		string text3 = "";
		if (addItemDic.Count != 0)
		{
			List<long> list4 = new List<long>();
			List<long> list5 = new List<long>();
			for (int num = 0; num < deleteItemDic.Count; num++)
			{
				list4.Add(deleteItemDic[num].itemId);
				list5.Add(deleteItemDic[num].count);
			}
			string.Join("&", list4.Zip(list5, (long a, long b) => $"{a}|{b}"));
		}
		else
		{
			text3 = "";
		}
		condition = conditionData.ConditionToStringDB();
		if (attris.value != 0)
		{
			modattri = string.Join("|", (long)attris.attri, attris.value);
		}
		else
		{
			modattri = "";
		}
		string text4 = scriptParam[0];
		for (int num2 = 1; num2 < scriptParam.Length; num2++)
		{
			text4 = text4 + "#" + scriptParam[num2];
		}
		return string.Join("#", id, (int)type, necessary ? 1 : 0, condition, groupid, desc, dialogid, text, script, uncompletedialog, text2, sourcepos, text3, lootgroupId, modattri, conditionShowAnimId, desc1, showCondition, qiyuForceFinish, notShowWinOrKillFinishedAnim, autoShiQu ? 1 : 0, kunnanTiShi ? 1 : 0, actionOrder, conditionscriptid, text4) + "#";
	}

	public static ConditionPrototype GetInfoById(long id)
	{
		ConditionPrototype value = null;
		mTemplateList.TryGetValue(id, out value);
		return value;
	}

	public static List<ConditionPrototype> GetInfoListByGroup(long groupId)
	{
		if (QuestConditionProtoGroups.TryGetValue(groupId, out var value))
		{
			return value;
		}
		return new List<ConditionPrototype>();
	}

	public static string GetTableName()
	{
		return "condition_group";
	}
}
