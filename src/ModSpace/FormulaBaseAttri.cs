using System;
using System.Collections.Generic;

namespace ModSpace;

public class FormulaBaseAttri : UIItemData
{
	public static Dictionary<long, FormulaBaseAttri> mTemplateList = new Dictionary<long, FormulaBaseAttri>();

	public static Dictionary<long, List<FormulaBaseAttri>> mTemplateGroupList = new Dictionary<long, List<FormulaBaseAttri>>();

	public long id;

	public long groupId;

	public int randomType;

	public AttriType attriType;

	[MyCustom(LocalStringType.modreflect_fba_min_name, LocalStringType.modreflect_fba_min_des, InputGroupType.None, "", false)]
	public int minRandom;

	[MyCustom(LocalStringType.modreflect_fba_max_name, LocalStringType.modreflect_fba_max_des, InputGroupType.None, "", false)]
	public int maxRandom;

	public short chance;

	public int rate;

	public static int ModReserveId = 5000000;

	public static bool IsModReserve(long id)
	{
		return id >= 5000000;
	}

	public string ToStringDB()
	{
		return string.Join("#", id, groupId, randomType, (int)attriType, minRandom, maxRandom, chance, rate) + "#";
	}

	public override long GetId()
	{
		return id;
	}

	public static void LoadCSV(int modId, string[] array)
	{
		if (array.Length != 0)
		{
			FormulaBaseAttri formulaBaseAttri = new FormulaBaseAttri();
			int num = 0;
			long.TryParse(array[num++], out formulaBaseAttri.id);
			long.TryParse(array[num++], out formulaBaseAttri.groupId);
			int.TryParse(array[num++], out formulaBaseAttri.randomType);
			Enum.TryParse<AttriType>(array[num++], out formulaBaseAttri.attriType);
			int.TryParse(array[num++], out formulaBaseAttri.minRandom);
			int.TryParse(array[num++], out formulaBaseAttri.maxRandom);
			short.TryParse(array[num++], out formulaBaseAttri.chance);
			int.TryParse(array[num++], out formulaBaseAttri.rate);
			mTemplateList.Add(formulaBaseAttri.id, formulaBaseAttri);
			ModReserveId = Math.Max(ModReserveId, (int)formulaBaseAttri.id);
			AddGroupProto(formulaBaseAttri);
		}
	}

	private static int AddGroupProto(FormulaBaseAttri entry)
	{
		if (!mTemplateGroupList.TryGetValue(entry.groupId, out var value))
		{
			value = new List<FormulaBaseAttri>();
			mTemplateGroupList.Add(entry.groupId, value);
		}
		value.Add(entry);
		return value.Count;
	}

	public static void CreateFromCsvRow(string[] array)
	{
		LoadCSV(0, array);
	}

	public static string GetTableName()
	{
		return "formula_baseattri";
	}

	public static void ClearData()
	{
		ModReserveId = 5000000;
		mTemplateList.Clear();
		mTemplateGroupList.Clear();
	}

	public static void CreateFormulaBaseAttriByItemProto(ItemPrototype itemProto)
	{
		int num = (int)((int)itemProto._levelPro * 10 + itemProto._quality);
		foreach (KeyValuePair<AttriType, FormulaBaseAttri> attribute in itemProto.attributes)
		{
			attribute.Value.attriType = attribute.Key;
			attribute.Value.rate = num;
			attribute.Value.groupId = itemProto.itemId;
			attribute.Value.id = ++ModReserveId;
			mTemplateList.Add(attribute.Value.id, attribute.Value);
			AddGroupProto(attribute.Value);
		}
	}
}
