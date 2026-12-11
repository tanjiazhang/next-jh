using System.Collections.Generic;
using Excalibur;
using LitJson;

namespace SweetPotato;

public class WordEntryType
{
	public enum PARTTYPE
	{
		PT_NONE,
		PT_WUQI,
		PT_FANGJU,
		PT_PEISHI
	}

	public static Dictionary<int, WordEntryType> mTemplateList = new Dictionary<int, WordEntryType>();

	public int wordtype;

	public long wname;

	public int wordfunction;

	public int param0;

	public int param1;

	public long param2;

	public int param3;

	public string paramstr;

	public int isPCT;

	public int title;

	public int limitCount;

	public int partType;

	private int[] paramInts;

	public int[] GetParamInts()
	{
		if (paramInts == null && paramstr != "")
		{
			paramInts = Tools.SplitToIntArray(paramstr, '|');
		}
		return paramInts;
	}

	public static string GetTableName()
	{
		return "wordentrytype";
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var result);
			if (mTemplateList.TryGetValue(result, out var value))
			{
				long.TryParse(array[num++], out value.wname);
			}
		}
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			WordEntryType wordEntryType = new WordEntryType();
			int num = 0;
			int.TryParse(array[num++], out wordEntryType.wordtype);
			long.TryParse(array[num++], out wordEntryType.wname);
			int.TryParse(array[num++], out wordEntryType.wordfunction);
			int.TryParse(array[num++], out wordEntryType.param0);
			int.TryParse(array[num++], out wordEntryType.param1);
			long.TryParse(array[num++], out wordEntryType.param2);
			int.TryParse(array[num++], out wordEntryType.param3);
			wordEntryType.paramstr = StringPool.InternZero(array[num++]);
			int.TryParse(array[num++], out wordEntryType.isPCT);
			int.TryParse(array[num++], out wordEntryType.title);
			int.TryParse(array[num++], out wordEntryType.limitCount);
			int.TryParse(array[num++], out wordEntryType.partType);
			mTemplateList[wordEntryType.wordtype] = wordEntryType;
		}
	}

	public static WordEntryType GetWordEntryType(int wordtype)
	{
		if (mTemplateList.ContainsKey(wordtype))
		{
			return mTemplateList[wordtype];
		}
		if (Singleton<WordEntryGlobalManager>.Instance != null)
		{
			WordEntryType wordEntryType = Singleton<WordEntryGlobalManager>.Instance.GetWordEntryType((ulong)wordtype);
			if (wordEntryType != null)
			{
				return wordEntryType;
			}
		}
		return null;
	}

	public static WordEntryType GetWordEntryTypeFromWordId(long wordid)
	{
		WordEntry wordEntry = WordEntry.GetWordEntry(wordid);
		if (wordEntry != null)
		{
			return GetWordEntryType(wordEntry.worldType);
		}
		return null;
	}

	public static string GetWordEntryTypeName(int wordtype)
	{
		WordEntryType wordEntryType = GetWordEntryType(wordtype);
		if (wordEntryType != null)
		{
			return Stringlang.GetStr(wordEntryType.wname);
		}
		return "";
	}

	public void Save(JsonWriterWrap jsonData)
	{
		jsonData.WriteProperty("wordtype", wordtype);
		jsonData.WriteProperty("wname", wname);
		jsonData.WriteProperty("wordfunction", wordfunction);
		jsonData.WriteProperty("param0", param0);
		jsonData.WriteProperty("param1", param1);
		jsonData.WriteProperty("param2", param2);
		jsonData.WriteProperty("param3", param3);
		jsonData.WriteProperty("paramstr", paramstr);
		jsonData.WriteProperty("isPCT", isPCT);
		jsonData.WriteProperty("title", title);
	}

	public void Load(JsonData jsonData)
	{
		if (jsonData.ContainsKey("wordtype"))
		{
			wordtype = (int)jsonData["wordtype"];
		}
		if (jsonData.ContainsKey("wname") && jsonData["wname"] != null)
		{
			long.TryParse(jsonData["wname"].ToString(), out wname);
		}
		if (jsonData.ContainsKey("wordfunction"))
		{
			wordfunction = (int)jsonData["wordfunction"];
		}
		if (jsonData.ContainsKey("param0"))
		{
			param0 = (int)jsonData["param0"];
		}
		if (jsonData.ContainsKey("param1"))
		{
			param1 = (int)jsonData["param1"];
		}
		if (jsonData.ContainsKey("param2"))
		{
			param2 = (int)jsonData["param2"];
		}
		if (jsonData.ContainsKey("param3"))
		{
			param3 = (int)jsonData["param3"];
		}
		if (jsonData.ContainsKey("paramstr") && jsonData["paramstr"] != null)
		{
			paramstr = jsonData["paramstr"].ToString();
		}
		if (jsonData.ContainsKey("isPCT"))
		{
			isPCT = (int)jsonData["isPCT"];
		}
		if (jsonData.ContainsKey("title"))
		{
			title = (int)jsonData["title"];
		}
	}
}
