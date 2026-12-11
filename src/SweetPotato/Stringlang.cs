using System.Collections.Generic;

namespace SweetPotato;

public class Stringlang
{
	public static DataStructLoadFunc loadFunc = new DataStructLoadFunc(CreateFromCsvRow, preLoad, postLoad);

	public static Dictionary<long, Stringlang> mTemplateList = new Dictionary<long, Stringlang>();

	private static Dictionary<long, long> mTemplateListRepeat = new Dictionary<long, long>();

	private static Dictionary<string, long> allstrDic = new Dictionary<string, long>();

	private static Dictionary<long, string> mTemplateList_audio = new Dictionary<long, string>();

	public long id;

	public string _str;

	public static DataMgr.ConditionCheck IsModReserve = (long id) => id >= 1300000000;

	public int ModId => DataMgr.GetModId(id);

	private static Stringlang GetInfoById(long id)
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
		int num = 0;
		long result = 0L;
		long.TryParse(array[num++], out result);
		DataMgr.ConditionMakeInt64(modId, ref result, IsModReserve);
		string text = StringPool.InternZero(array[num++]);
		if (!Tools.IsStrAvailable(text))
		{
			num++;
			return;
		}
		string text2 = "";
		if (allstrDic == null)
		{
			Stringlang stringlang = new Stringlang();
			stringlang.id = result;
			stringlang._str = text;
			text2 = StringPool.InternZero(array[num++]);
			mTemplateList[stringlang.id] = stringlang;
		}
		else if (allstrDic.ContainsKey(text))
		{
			text2 = StringPool.InternZero(array[num++]);
			Stringlang stringlang2 = new Stringlang();
			stringlang2.id = result;
			stringlang2._str = text;
			mTemplateList.TryAdd(result, stringlang2);
			mTemplateListRepeat.TryAdd(result, allstrDic[text]);
		}
		else
		{
			Stringlang stringlang3 = new Stringlang();
			stringlang3.id = result;
			stringlang3._str = text;
			text2 = StringPool.InternZero(array[num++]);
			mTemplateList[stringlang3.id] = stringlang3;
			allstrDic.Add(text, stringlang3.id);
		}
		if (Tools.IsStrAvailable(text2))
		{
			mTemplateList_audio.Add(result, text2);
		}
	}

	public static void preLoad(int cnt)
	{
		if (allstrDic == null)
		{
			allstrDic = new Dictionary<string, long>(cnt);
		}
		else
		{
			allstrDic.EnsureCapacity(cnt);
		}
		DataMgr.EnsureCapacityictionary(ref mTemplateList, cnt);
	}

	public static void CreateFromCsvRow(string[] array)
	{
		LoadCSV(0, array);
	}

	public static void postLoad()
	{
		allstrDic = null;
	}

	public static string GetTableName()
	{
		return "stringlang";
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var result);
			if (mTemplateList.TryGetValue(result, out var value))
			{
				value._str = array[num++];
			}
			else
			{
				CreateFromCsvRow(array);
			}
		}
	}

	public static void Clear()
	{
		if (allstrDic != null)
		{
			allstrDic.Clear();
		}
		allstrDic = new Dictionary<string, long>();
	}

	public static string GetAudio(long id)
	{
		string result = "";
		if (mTemplateList_audio.ContainsKey((int)id))
		{
			result = mTemplateList_audio[(int)id];
		}
		return result;
	}

	public static string GetAudio(int id)
	{
		string result = "";
		if (mTemplateList_audio.ContainsKey(id))
		{
			result = mTemplateList_audio[id];
		}
		return result;
	}

	public static string GetStr(long id)
	{
		Stringlang stringlang = null;
		stringlang = ((!mTemplateListRepeat.ContainsKey(id)) ? GetInfoById(id) : GetInfoById(mTemplateListRepeat[id]));
		if (stringlang != null)
		{
			return stringlang._str;
		}
		return "";
	}

	public static void ClearModData()
	{
		List<long> list = new List<long>();
		foreach (KeyValuePair<long, Stringlang> mTemplate in mTemplateList)
		{
			if (mTemplate.Value.ModId != 0)
			{
				list.Add(mTemplate.Key);
			}
		}
		foreach (long item in list)
		{
			mTemplateList.Remove(item);
		}
	}
}
