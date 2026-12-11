using System;
using System.Collections.Generic;

namespace ModSpace;

public class Stringlang : UIItemData
{
	public static Dictionary<long, Stringlang> mTemplateList = new Dictionary<long, Stringlang>();

	private static Dictionary<long, long> mTemplateListRepeat = new Dictionary<long, long>();

	private static Dictionary<string, long> allstrDic = new Dictionary<string, long>();

	private static Dictionary<long, string> mTemplateList_audio = new Dictionary<long, string>();

	public long id;

	public string _str;

	public static int ModReserveId = 0;

	public static bool IsModReserve(long id)
	{
		return id >= 1300000000;
	}

	public override string GetName()
	{
		return _str;
	}

	public override long GetId()
	{
		return id;
	}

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
		if (array.Length != 0)
		{
			int num = 0;
			long result = 0L;
			long.TryParse(array[num++], out result);
			string text = array[num++];
			if (allstrDic.ContainsKey(text))
			{
				_ = array[num++];
				mTemplateListRepeat.Add(result, allstrDic[text]);
			}
			else
			{
				Stringlang stringlang = new Stringlang();
				stringlang.id = result;
				stringlang._str = text;
				_ = array[num++];
				mTemplateList[stringlang.id] = stringlang;
				allstrDic.Add(text, stringlang.id);
			}
			ModReserveId = Math.Max(ModReserveId, (int)result);
		}
	}

	public static void CreateFromCsvRow(string[] array)
	{
		LoadCSV(0, array);
	}

	public static string GetTableName()
	{
		return "stringlang";
	}

	public static void Clear()
	{
		if (allstrDic != null)
		{
			allstrDic.Clear();
		}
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
		stringlang = ((!mTemplateListRepeat.ContainsKey((int)id)) ? GetInfoById((int)id) : GetInfoById(mTemplateListRepeat[(int)id]));
		if (stringlang != null)
		{
			return stringlang._str;
		}
		return "";
	}

	public string ToStringDB()
	{
		return string.Join("#", id, _str, "") + "#";
	}

	public static Stringlang CreateStringlang()
	{
		return new Stringlang
		{
			id = ++ModReserveId
		};
	}

	public static void PushStringLangDialogList(string strValue, long id)
	{
		Stringlang stringlang = new Stringlang();
		stringlang.id = id;
		stringlang._str = strValue;
		ModReserveId = Math.Max((int)stringlang.id, ModReserveId);
		mTemplateList.Add(stringlang.id, stringlang);
	}

	public static void PushStringLang(string strValue, ref long id)
	{
		if (string.IsNullOrEmpty(strValue))
		{
			id = 0L;
		}
		else
		{
			if (GetStr(id) == strValue)
			{
				return;
			}
			foreach (KeyValuePair<long, Stringlang> mTemplate in mTemplateList)
			{
				if (mTemplate.Value._str == strValue)
				{
					id = mTemplate.Value.id;
					return;
				}
			}
			Stringlang stringlang = CreateStringlang();
			stringlang._str = strValue;
			mTemplateList.Add(stringlang.id, stringlang);
			id = stringlang.id;
		}
	}

	public static void ClearData()
	{
		ModReserveId = 1300000000;
		List<long> list = new List<long>();
		foreach (KeyValuePair<long, Stringlang> mTemplate in mTemplateList)
		{
			if (IsModReserve(mTemplate.Key))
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
