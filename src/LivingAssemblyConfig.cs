using System;
using System.Collections.Generic;
using SweetPotato;

public class LivingAssemblyConfig
{
	public static Dictionary<int, AssemblyData> mTemplateList = new Dictionary<int, AssemblyData>();

	public static Dictionary<long, AssemblyData> mTemplateList_Recipeid = new Dictionary<long, AssemblyData>();

	public static List<AssemblyData> lst_WashData = new List<AssemblyData>();

	public static List<AssemblyData> lst_IntensifyData = new List<AssemblyData>();

	public static void CreateFromCsvRow(string[] array)
	{
		if (array == null)
		{
			return;
		}
		AssemblyData assemblyData = new AssemblyData();
		int num = 0;
		int.TryParse(array[num++], out assemblyData.id);
		int.TryParse(array[num++], out assemblyData.itemId);
		Enum.TryParse<LivingType>(array[num++], out assemblyData.skillType);
		assemblyData.group = array[num++];
		int.TryParse(array[num++], out assemblyData.successRate);
		int.TryParse(array[num++], out assemblyData.recipeId);
		int.TryParse(array[num++], out assemblyData.money);
		int.TryParse(array[num++], out assemblyData.time);
		int.TryParse(array[num++], out assemblyData.vigor);
		int.TryParse(array[num++], out var result);
		int.TryParse(array[num++], out var result2);
		if (result > 0 && result2 > 0)
		{
			if (!assemblyData.elements.ContainsKey(result))
			{
				assemblyData.elements.Add(result, result2);
			}
			else
			{
				DebugManager.ExDebugLogErrorFormat("living_assemblyskill, {0}合成材料{1}配置重复", assemblyData.id, result);
			}
		}
		result = (result2 = 0);
		int.TryParse(array[num++], out result);
		int.TryParse(array[num++], out result2);
		if (result > 0 && result2 > 0)
		{
			if (!assemblyData.elements.ContainsKey(result))
			{
				assemblyData.elements.Add(result, result2);
			}
			else
			{
				DebugManager.ExDebugLogErrorFormat("living_assemblyskill, {0}合成材料{1}配置重复", assemblyData.id, result);
			}
		}
		result = (result2 = 0);
		int.TryParse(array[num++], out result);
		int.TryParse(array[num++], out result2);
		if (result > 0 && result2 > 0)
		{
			if (!assemblyData.elements.ContainsKey(result))
			{
				assemblyData.elements.Add(result, result2);
			}
			else
			{
				DebugManager.ExDebugLogErrorFormat("living_assemblyskill, {0}合成材料{1}配置重复", assemblyData.id, result);
			}
		}
		result = (result2 = 0);
		int.TryParse(array[num++], out result);
		int.TryParse(array[num++], out result2);
		if (result > 0 && result2 > 0)
		{
			if (!assemblyData.elements.ContainsKey(result))
			{
				assemblyData.elements.Add(result, result2);
			}
			else
			{
				DebugManager.ExDebugLogErrorFormat("living_assemblyskill, {0}合成材料{1}配置重复", assemblyData.id, result);
			}
		}
		result = (result2 = 0);
		int.TryParse(array[num++], out result);
		int.TryParse(array[num++], out result2);
		assemblyData.request = result;
		if (result > 0 && result2 > 0)
		{
			if (!assemblyData.elements.ContainsKey(result))
			{
				assemblyData.elements.Add(result, result2);
			}
			else
			{
				DebugManager.ExDebugLogErrorFormat("living_assemblyskill, {0}合成材料{1}配置重复", assemblyData.id, result);
			}
		}
		mTemplateList.Add(assemblyData.id, assemblyData);
		mTemplateList_Recipeid[assemblyData.recipeId] = assemblyData;
		if (assemblyData.skillType == LivingType.L_WASH)
		{
			lst_WashData.Add(assemblyData);
		}
		if (assemblyData.skillType == LivingType.L_INTENSIFY)
		{
			lst_IntensifyData.Add(assemblyData);
		}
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
				assemblyData.mainMaterial.Add(int.Parse(array4[0]), int.Parse(array4[1]));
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
		assemblyData.isshenbin = (sbyte)((array[num++] == LocalString.Shenbing) ? 1 : 0);
		assemblyData.menpai = array[num++];
	}

	public static bool IsWashData(long itemid)
	{
		return lst_WashData.Find((AssemblyData value) => value.itemId == itemid) != null;
	}

	public static List<int> GetGroups(LivingType type)
	{
		List<int> list = new List<int>();
		list.Add(0);
		Dictionary<int, AssemblyData>.Enumerator enumerator = mTemplateList.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.Value.skillType != type)
			{
				continue;
			}
			AssemblyData value = enumerator.Current.Value;
			if (string.IsNullOrEmpty(value.group) || value.group.Equals("0"))
			{
				continue;
			}
			string[] array = value.group.Split('&');
			for (int i = 0; i < array.Length; i++)
			{
				int item = int.Parse(array[i]);
				if (!list.Contains(item))
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	public static AssemblyData GetRecipeidData(int id)
	{
		if (mTemplateList_Recipeid.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public static AssemblyData GetSingleData(int id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public static AssemblyData GetWashSingle(long itemid, LivingType skilltype)
	{
		List<AssemblyData> list = new List<AssemblyData>();
		switch (skilltype)
		{
		case LivingType.L_WASH:
			list = lst_WashData;
			break;
		case LivingType.L_INTENSIFY:
			list = lst_IntensifyData;
			break;
		}
		int num = 0;
		int num2 = lst_WashData.Count - 1;
		while (num <= num2)
		{
			if (list[num].itemId == itemid && list[num].skillType == skilltype)
			{
				return list[num];
			}
			if (list[num2].itemId == itemid && list[num2].skillType == skilltype)
			{
				return list[num2];
			}
			num++;
			num2--;
		}
		return null;
	}

	public static AssemblyData GetIntensifySingle(long itemid)
	{
		int num = 0;
		int num2 = lst_IntensifyData.Count - 1;
		while (num <= num2)
		{
			if (lst_IntensifyData[num].itemId == itemid)
			{
				return lst_IntensifyData[num];
			}
			if (lst_IntensifyData[num2].itemId == itemid)
			{
				return lst_IntensifyData[num2];
			}
			num++;
			num2--;
		}
		return null;
	}

	public static string GetTableName()
	{
		return "living_assemblyskill" + (AppGame.Instance.IsZhenShiJiangHu ? "_zhenshijianghu" : "");
	}
}
