using System.Collections.Generic;

namespace ModSpace;

public class WordEntryType : UIItemData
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

	public string wname;

	public int wordfunction;

	public int param0;

	public int param1;

	public int param2;

	public int param3;

	public string paramstr;

	public int isPCT;

	public int title;

	public int limitCount;

	public int partType;

	public int desId;

	public int isExportMod;

	public static string GetTableName()
	{
		return "wordentrytype";
	}

	public static void LoadCSV(int modId, string[] array)
	{
		if (array.Length != 0)
		{
			WordEntryType wordEntryType = new WordEntryType();
			int num = 0;
			int.TryParse(array[num++], out wordEntryType.wordtype);
			wordEntryType.wname = array[num++];
			int.TryParse(array[num++], out wordEntryType.wordfunction);
			int.TryParse(array[num++], out wordEntryType.param0);
			int.TryParse(array[num++], out wordEntryType.param1);
			int.TryParse(array[num++], out wordEntryType.param2);
			int.TryParse(array[num++], out wordEntryType.param3);
			wordEntryType.paramstr = array[num++];
			int.TryParse(array[num++], out wordEntryType.isPCT);
			int.TryParse(array[num++], out wordEntryType.title);
			int.TryParse(array[num++], out wordEntryType.limitCount);
			int.TryParse(array[num++], out wordEntryType.partType);
			int.TryParse(array[num++], out wordEntryType.desId);
			int.TryParse(array[num++], out wordEntryType.isExportMod);
			if (modId > 0 || wordEntryType.isExportMod == 1)
			{
				mTemplateList[wordEntryType.wordtype] = wordEntryType;
			}
		}
	}

	public static void CreateFromCsvRow(string[] array)
	{
		LoadCSV(0, array);
	}

	public static WordEntryType GetWordEntryType(int wordtype)
	{
		if (mTemplateList.ContainsKey(wordtype))
		{
			return mTemplateList[wordtype];
		}
		return null;
	}

	public override long GetId()
	{
		return wordtype;
	}

	public override string GetName()
	{
		return wname;
	}

	public static WordEntryType GetWordEntryTypeFromWordId(int wordid)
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
			return wordEntryType.wname;
		}
		return "";
	}
}
