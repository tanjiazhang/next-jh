using System;
using System.Collections.Generic;

namespace ModSpace;

public class AssemblyData : UIItemData
{
	public class ItemAndCount
	{
		[MyCustom(LocalStringType.modreflect_iac_id_name, LocalStringType.None, InputGroupType.ItemGroup, "", false)]
		public long ItemId;

		[MyCustom(LocalStringType.modreflect_iac_count_name, LocalStringType.None, InputGroupType.ItemGroup, "", false)]
		public long Count;
	}

	public static Dictionary<long, AssemblyData> mTemplateList = new Dictionary<long, AssemblyData>();

	public long id;

	[MyCustom(LocalStringType.modreflect_asdata_type_name, LocalStringType.None, InputGroupType.None, "", false)]
	public LivingType skillType;

	[MyDataProvider("FilterAssemblyData")]
	[MyCustom(LocalStringType.modreflect_asdata_item_name, LocalStringType.None, InputGroupType.ItemGroup, "", false)]
	public long itemId;

	public string group;

	public int successRate;

	public int recipeId;

	[MyCustom(LocalStringType.modreflect_asdata_money_name, LocalStringType.None, InputGroupType.None, "", false)]
	public int money;

	public int time;

	[MyCustom(LocalStringType.modreflect_asdata_vig_name, LocalStringType.None, InputGroupType.None, "", false)]
	public int vigor;

	public Dictionary<long, int> elements = new Dictionary<long, int>();

	public string specialItem;

	public int mainMatchCount;

	public Dictionary<long, int> fixedMaterial = new Dictionary<long, int>();

	[MyCustom(LocalStringType.modreflect_asdata_mat_name, LocalStringType.None, InputGroupType.None, "", false)]
	public List<ItemAndCount> mainMaterial = new List<ItemAndCount>();

	public int request;

	public int isshenbin;

	public string menpai;

	public List<UIItemData> FilterAssemblyData(object target)
	{
		List<UIItemData> list = new List<UIItemData>();
		foreach (KeyValuePair<long, ItemPrototype> mTemplate in ItemPrototype.mTemplateList)
		{
			if (skillType == LivingType.L_ELIXIR && mTemplate.Value.type == ItemPrototype._CLASS.C_USEABLE && mTemplate.Value.subType == 5)
			{
				list.Add(mTemplate.Value);
			}
			else if (skillType == LivingType.L_SMELT && mTemplate.Value.type == ItemPrototype._CLASS.C_EQUIP && mTemplate.Value.subType == 1)
			{
				list.Add(mTemplate.Value);
			}
			else if (skillType == LivingType.L_DAB && mTemplate.Value.type == ItemPrototype._CLASS.C_EQUIP && mTemplate.Value.subType >= 5 && mTemplate.Value.subType <= 8)
			{
				list.Add(mTemplate.Value);
			}
			else if (skillType == LivingType.L_SEW && mTemplate.Value.type == ItemPrototype._CLASS.C_EQUIP && mTemplate.Value.subType >= 2 && mTemplate.Value.subType <= 4)
			{
				list.Add(mTemplate.Value);
			}
			else if (skillType == LivingType.L_WINE && mTemplate.Value.type == ItemPrototype._CLASS.C_USEABLE && mTemplate.Value.subType == 6)
			{
				list.Add(mTemplate.Value);
			}
			else if (skillType == LivingType.L_COOK && mTemplate.Value.type == ItemPrototype._CLASS.C_USEABLE && mTemplate.Value.subType == 4)
			{
				list.Add(mTemplate.Value);
			}
		}
		return list;
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array == null)
		{
			return;
		}
		AssemblyData assemblyData = new AssemblyData();
		int num = 0;
		long.TryParse(array[num++], out assemblyData.id);
		long.TryParse(array[num++], out assemblyData.itemId);
		Enum.TryParse<LivingType>(array[num++], out assemblyData.skillType);
		assemblyData.group = array[num++];
		int.TryParse(array[num++], out assemblyData.successRate);
		int.TryParse(array[num++], out assemblyData.recipeId);
		int.TryParse(array[num++], out assemblyData.money);
		int.TryParse(array[num++], out assemblyData.time);
		int.TryParse(array[num++], out assemblyData.vigor);
		int.TryParse(array[num++], out var result);
		int.TryParse(array[num++], out var result2);
		if (result > 0 && result2 > 0 && !assemblyData.elements.ContainsKey(result))
		{
			assemblyData.elements.Add(result, result2);
		}
		result = (result2 = 0);
		int.TryParse(array[num++], out result);
		int.TryParse(array[num++], out result2);
		if (result > 0 && result2 > 0 && !assemblyData.elements.ContainsKey(result))
		{
			assemblyData.elements.Add(result, result2);
		}
		result = (result2 = 0);
		int.TryParse(array[num++], out result);
		int.TryParse(array[num++], out result2);
		if (result > 0 && result2 > 0 && !assemblyData.elements.ContainsKey(result))
		{
			assemblyData.elements.Add(result, result2);
		}
		result = (result2 = 0);
		int.TryParse(array[num++], out result);
		int.TryParse(array[num++], out result2);
		if (result > 0 && result2 > 0 && !assemblyData.elements.ContainsKey(result))
		{
			assemblyData.elements.Add(result, result2);
		}
		result = (result2 = 0);
		int.TryParse(array[num++], out result);
		int.TryParse(array[num++], out result2);
		assemblyData.request = result;
		if (result > 0 && result2 > 0 && !assemblyData.elements.ContainsKey(result))
		{
			assemblyData.elements.Add(result, result2);
		}
		mTemplateList.Add(assemblyData.id, assemblyData);
		assemblyData.specialItem = array[num++];
		string text = array[num++];
		if (Tools.IsStrAvailable(text))
		{
			string[] array2 = text.Split('+');
			int.TryParse(array2[0], out assemblyData.mainMatchCount);
			string[] array3 = array2[1].Split('|');
			if (assemblyData.mainMatchCount >= array3.Length)
			{
				assemblyData.mainMatchCount = (short)array3.Length;
			}
			for (int i = 0; i < array3.Length; i++)
			{
				string[] array4 = array3[i].Split('&');
				ItemAndCount itemAndCount = new ItemAndCount();
				itemAndCount.ItemId = int.Parse(array4[0]);
				itemAndCount.Count = int.Parse(array4[1]);
				assemblyData.mainMaterial.Add(itemAndCount);
			}
		}
		text = array[num++];
		if (Tools.IsStrAvailable(text))
		{
			string[] array5 = text.Split('|');
			for (int j = 0; j < array5.Length; j++)
			{
				string[] array6 = array5[j].Split('&');
				assemblyData.fixedMaterial.Add(int.Parse(array6[0]), int.Parse(array6[1]));
			}
		}
		assemblyData.isshenbin = ((array[num++] == "神兵") ? ((sbyte)1) : ((sbyte)0));
		assemblyData.menpai = array[num++];
	}

	public static string GetTableName()
	{
		return "living_assemblyskill";
	}
}
