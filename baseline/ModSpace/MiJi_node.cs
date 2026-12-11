using System;
using System.Collections.Generic;

namespace ModSpace;

public class MiJi_node : UIItemData
{
	public enum PianXiang
	{
		[MyEnum(LocalStringType.modreflect_px_0, 0)]
		None,
		[MyEnum(LocalStringType.modreflect_px_1, 13)]
		PianXiang_13,
		[MyEnum(LocalStringType.modreflect_px_2, 14)]
		PianXiang_14,
		[MyEnum(LocalStringType.modreflect_px_3, 15)]
		PianXiang_15,
		[MyEnum(LocalStringType.modreflect_px_4, 16)]
		PianXiang_16,
		[MyEnum(LocalStringType.modreflect_px_5, 17)]
		PianXiang_17
	}

	public static Dictionary<long, MiJi_node> mTemplateList = new Dictionary<long, MiJi_node>();

	public static Dictionary<long, List<MiJi_node>> mTemplateGroupList = new Dictionary<long, List<MiJi_node>>();

	public long id;

	public long nextid;

	public int type = 5;

	[MyCustom(LocalStringType.modreflect_mijin_buff_name, LocalStringType.None, InputGroupType.SpellEffectGroup, "", false)]
	public long buffId;

	[MyCustom(LocalStringType.modreflect_mijin_val_name, LocalStringType.None, InputGroupType.None, "", false)]
	public BuffInfo tejiValue = new BuffInfo();

	public long groupId;

	public int level = 1;

	public int nameId;

	public int desId;

	public bool mbActive = true;

	[MyCustom(LocalStringType.modreflect_mijin_ganwu_name, LocalStringType.None, InputGroupType.None, "", false)]
	public int needGanWu;

	[MyCustom(LocalStringType.modreflect_mijin_item_name, LocalStringType.None, InputGroupType.None, "", false)]
	public List<ItemIdNumData> needItem = new List<ItemIdNumData>();

	public string strShowCondition;

	public string activeJingJieCondition;

	public string activeJingMaiCondtion;

	public string activeWuZangCondtion;

	public string strActiveCondition;

	[MyCustom(LocalStringType.modreflect_mijin_xilian_name, LocalStringType.None, InputGroupType.None, "", false)]
	public int needGanWuXiLian;

	public string needItemXiLian;

	public string strActiveConditionXiLian;

	public string wordentry;

	[MyCustom(LocalStringType.modreflect_mijin_word_name, LocalStringType.None, InputGroupType.WordEntryGroup, "", false)]
	public long WordEntryGroup;

	public string valueXinfaNode;

	public static int ModReserveId = 0;

	[MyCustom(LocalStringType.modreflect_px_name_name, LocalStringType.None, InputGroupType.None, "", false)]
	public PianXiang controlPianXiang;

	public static bool IsModReserve(long id)
	{
		return id >= 20000000;
	}

	public override long GetId()
	{
		return id;
	}

	public MiJi_node()
	{
		tejiValue = new BuffInfo();
		needItem = new List<ItemIdNumData>();
	}

	public static MiJi_node GetInfoById(int id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public static void LoadCSV(int modId, string[] array)
	{
		if (array.Length == 0)
		{
			return;
		}
		MiJi_node miJi_node = new MiJi_node();
		int num = 0;
		long.TryParse(array[num++], out miJi_node.id);
		long.TryParse(array[num++], out miJi_node.nextid);
		int.TryParse(array[num++], out miJi_node.type);
		long.TryParse(array[num++], out miJi_node.buffId);
		string text = array[num++];
		if (!string.IsNullOrEmpty(text))
		{
			miJi_node.tejiValue.FromStringDB(text);
		}
		long.TryParse(array[num++], out miJi_node.groupId);
		int.TryParse(array[num++], out miJi_node.level);
		int.TryParse(array[num++], out miJi_node.nameId);
		int.TryParse(array[num++], out miJi_node.desId);
		int result = 0;
		int.TryParse(array[num++], out result);
		miJi_node.mbActive = ((result != 0) ? true : false);
		int.TryParse(array[num++], out miJi_node.needGanWu);
		text = array[num++];
		if (Tools.IsStrAvailable(text))
		{
			string[] array2 = text.Split('&');
			for (int i = 0; i < array2.Length; i++)
			{
				string[] array3 = array2[i].Split('|');
				if (array3.Length == 2)
				{
					ItemIdNumData itemIdNumData = new ItemIdNumData();
					itemIdNumData.itemId = int.Parse(array3[0]);
					itemIdNumData.count = int.Parse(array3[1]);
					miJi_node.needItem.Add(itemIdNumData);
				}
			}
		}
		miJi_node.strShowCondition = array[num++];
		miJi_node.activeJingJieCondition = array[num++];
		miJi_node.activeJingMaiCondtion = array[num++];
		miJi_node.activeWuZangCondtion = array[num++];
		miJi_node.strActiveCondition = array[num++];
		int.TryParse(array[num++], out miJi_node.needGanWuXiLian);
		miJi_node.needItemXiLian = array[num++];
		miJi_node.strActiveConditionXiLian = array[num++];
		miJi_node.wordentry = array[num++];
		miJi_node.valueXinfaNode = array[num++];
		text = array[num++];
		if (!string.IsNullOrEmpty(text))
		{
			int[] array4 = Tools.SplitToIntArray(text, '|', needCheckEmpty: false);
			miJi_node.controlPianXiang = (PianXiang)array4[0];
		}
		mTemplateList[miJi_node.id] = miJi_node;
		AddGroupProto(miJi_node);
		ModReserveId = Math.Max(ModReserveId, (int)miJi_node.id);
	}

	public static void CreateFromCsvRow(string[] array)
	{
		LoadCSV(0, array);
	}

	public static string GetTableName()
	{
		return "miji_node";
	}

	private static int AddGroupProto(MiJi_node entry)
	{
		if (!mTemplateGroupList.TryGetValue(entry.groupId, out var value))
		{
			value = new List<MiJi_node>();
			mTemplateGroupList.Add(entry.groupId, value);
		}
		value.Add(entry);
		return value.Count;
	}

	public string ToStringDB()
	{
		string text = "";
		List<string> list = new List<string>();
		foreach (ItemIdNumData item in needItem)
		{
			list.Add(item.ToStringDB());
		}
		if (list.Count > 0)
		{
			text = string.Join("&", list.ToArray());
		}
		wordentry = $"{WordEntryGroup}&&8400&8400&8400";
		int num = (mbActive ? 1 : 0);
		return string.Join("#", id, nextid, type, buffId, tejiValue.ToStringDB(), groupId, level, nameId, desId, num, needGanWu, text, strShowCondition, activeJingJieCondition, activeJingMaiCondtion, activeWuZangCondtion, strActiveCondition, needGanWuXiLian, needItemXiLian, strActiveConditionXiLian, wordentry, valueXinfaNode, (int)controlPianXiang) + "#";
	}

	public static void CreateItem(MiJiPage mijiPage)
	{
		for (int i = 0; i < mijiPage.miJi_Nodes.Count; i++)
		{
			mijiPage.miJi_Nodes[i].groupId = mijiPage.misvalue * 10 + i;
			mijiPage.miJi_Nodes[i].nameId = 6000000 + i;
		}
		foreach (MiJi_node miJi_Node in mijiPage.miJi_Nodes)
		{
			miJi_Node.id = ++ModReserveId;
			AddGroupProto(miJi_Node);
			mTemplateList.Add(miJi_Node.id, miJi_Node);
		}
	}

	public static void CreateData()
	{
		ModReserveId = 20000000;
		mTemplateList.Clear();
		mTemplateGroupList.Clear();
	}
}
