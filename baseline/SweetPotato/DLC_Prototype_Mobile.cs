using System.Collections.Generic;

namespace SweetPotato;

public class DLC_Prototype_Mobile
{
	public int id;

	public int dlctype;

	public string dlcId;

	public string itemids;

	public int unlock;

	public long dlcName;

	public int bothContain;

	public static Dictionary<int, DLC_Prototype_Mobile> mTemplateList = new Dictionary<int, DLC_Prototype_Mobile>();

	public static Dictionary<string, List<long>> mTemplateListByDLCId = new Dictionary<string, List<long>>();

	public static Dictionary<string, long> mTemplateListForName = new Dictionary<string, long>();

	public static List<string> mDlcNameList = new List<string>();

	public static List<long> bothContainItemList = new List<long>();

	public static List<long> allItems = new List<long>();

	public static string GetTableName()
	{
		return "dlc_prototype_mobile";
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
		DLC_Prototype_Mobile dLC_Prototype_Mobile = new DLC_Prototype_Mobile();
		int num = 0;
		int.TryParse(array[num++], out dLC_Prototype_Mobile.id);
		int.TryParse(array[num++], out dLC_Prototype_Mobile.dlctype);
		dLC_Prototype_Mobile.dlcId = array[num++];
		if (!dLC_Prototype_Mobile.dlcId.Equals("1") && !dLC_Prototype_Mobile.dlcId.Equals("2") && !mDlcNameList.Contains(dLC_Prototype_Mobile.dlcId))
		{
			mDlcNameList.Add(dLC_Prototype_Mobile.dlcId);
		}
		dLC_Prototype_Mobile.itemids = array[num++];
		int.TryParse(array[num++], out dLC_Prototype_Mobile.unlock);
		if (num < array.Length)
		{
			long.TryParse(array[num++], out dLC_Prototype_Mobile.dlcName);
		}
		int.TryParse(array[num++], out dLC_Prototype_Mobile.bothContain);
		mTemplateList[dLC_Prototype_Mobile.id] = dLC_Prototype_Mobile;
		string[] array2 = dLC_Prototype_Mobile.itemids.Split('&');
		for (int i = 0; i < array2.Length; i++)
		{
			if (!int.TryParse(array2[i].Split('|')[0], out var result))
			{
				continue;
			}
			if (mTemplateListByDLCId.ContainsKey(dLC_Prototype_Mobile.dlcId))
			{
				if (!mTemplateListByDLCId[dLC_Prototype_Mobile.dlcId].Contains(result))
				{
					mTemplateListByDLCId[dLC_Prototype_Mobile.dlcId].Add(result);
				}
			}
			else
			{
				mTemplateListByDLCId.Add(dLC_Prototype_Mobile.dlcId, new List<long> { result });
			}
			if (dLC_Prototype_Mobile.bothContain == 1 && !bothContainItemList.Contains(result))
			{
				bothContainItemList.Add(result);
			}
			if (!allItems.Contains(result))
			{
				allItems.Add(result);
			}
		}
		if (!mTemplateListForName.ContainsKey(dLC_Prototype_Mobile.dlcId))
		{
			mTemplateListForName.Add(dLC_Prototype_Mobile.dlcId, dLC_Prototype_Mobile.dlcName);
		}
		else
		{
			mTemplateListForName[dLC_Prototype_Mobile.dlcId] = dLC_Prototype_Mobile.dlcName;
		}
	}
}
