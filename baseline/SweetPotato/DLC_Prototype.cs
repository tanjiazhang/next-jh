using System.Collections.Generic;

namespace SweetPotato;

public class DLC_Prototype
{
	public int id;

	public int dlctype;

	public string dlcId;

	public string itemids;

	public int unlock;

	public long dlcName;

	public int bothContain;

	public static Dictionary<int, DLC_Prototype> mTemplateList = new Dictionary<int, DLC_Prototype>();

	public static Dictionary<string, List<long>> mTemplateListByDLCId = new Dictionary<string, List<long>>();

	public static Dictionary<string, long> mTemplateListForName = new Dictionary<string, long>();

	public static List<long> bothContainItemList = new List<long>();

	public static List<long> allItems = new List<long>();

	public static string GetTableName()
	{
		return "dlc_prototype";
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length == 0)
		{
			return;
		}
		int num = 0;
		int.TryParse(array[num++], out var result);
		if (mTemplateList.TryGetValue(result, out var value))
		{
			long.TryParse(array[num++], out var result2);
			value.dlcName = result2;
			if (mTemplateListForName.ContainsKey(value.dlcId))
			{
				mTemplateListForName[value.dlcId] = result2;
			}
		}
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array == null)
		{
			return;
		}
		DLC_Prototype dLC_Prototype = new DLC_Prototype();
		int num = 0;
		int.TryParse(array[num++], out dLC_Prototype.id);
		int.TryParse(array[num++], out dLC_Prototype.dlctype);
		dLC_Prototype.dlcId = array[num++];
		dLC_Prototype.itemids = array[num++];
		int.TryParse(array[num++], out dLC_Prototype.unlock);
		if (num < array.Length)
		{
			long.TryParse(array[num++], out dLC_Prototype.dlcName);
		}
		int.TryParse(array[num++], out dLC_Prototype.bothContain);
		mTemplateList[dLC_Prototype.id] = dLC_Prototype;
		if (dLC_Prototype.dlctype == 0)
		{
			return;
		}
		string[] array2 = dLC_Prototype.itemids.Split('&');
		for (int i = 0; i < array2.Length; i++)
		{
			if (!int.TryParse(array2[i].Split('|')[0], out var result))
			{
				continue;
			}
			if (mTemplateListByDLCId.ContainsKey(dLC_Prototype.dlcId))
			{
				if (!mTemplateListByDLCId[dLC_Prototype.dlcId].Contains(result))
				{
					mTemplateListByDLCId[dLC_Prototype.dlcId].Add(result);
				}
			}
			else
			{
				mTemplateListByDLCId.Add(dLC_Prototype.dlcId, new List<long> { result });
			}
			if (dLC_Prototype.bothContain == 1 && !bothContainItemList.Contains(result))
			{
				bothContainItemList.Add(result);
			}
			if (!allItems.Contains(result))
			{
				allItems.Add(result);
			}
		}
		if (!mTemplateListForName.ContainsKey(dLC_Prototype.dlcId))
		{
			mTemplateListForName.Add(dLC_Prototype.dlcId, dLC_Prototype.dlcName);
		}
		else
		{
			mTemplateListForName[dLC_Prototype.dlcId] = dLC_Prototype.dlcName;
		}
	}
}
