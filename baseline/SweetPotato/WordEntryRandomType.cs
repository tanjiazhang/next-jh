using System.Collections.Generic;

namespace SweetPotato;

public class WordEntryRandomType
{
	public static Dictionary<int, WordEntryRandomType> mTemplateList = new Dictionary<int, WordEntryRandomType>();

	public static Dictionary<int, List<WordEntryRandomType>> mTemplateListByGroupId = new Dictionary<int, List<WordEntryRandomType>>();

	public int id;

	public int groupId;

	public int wordFunctionType;

	public int min;

	public int max;

	public int param0;

	public int param1;

	public int param2;

	public int param3;

	public string paramstr;

	public long name;

	public int isPct;

	public int descId;

	public int quality;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			WordEntryRandomType wordEntryRandomType = new WordEntryRandomType();
			int num = 0;
			int.TryParse(array[num++], out wordEntryRandomType.id);
			int.TryParse(array[num++], out wordEntryRandomType.groupId);
			int.TryParse(array[num++], out wordEntryRandomType.wordFunctionType);
			int.TryParse(array[num++], out wordEntryRandomType.min);
			int.TryParse(array[num++], out wordEntryRandomType.max);
			int.TryParse(array[num++], out wordEntryRandomType.param0);
			int.TryParse(array[num++], out wordEntryRandomType.param1);
			int.TryParse(array[num++], out wordEntryRandomType.param2);
			int.TryParse(array[num++], out wordEntryRandomType.param3);
			wordEntryRandomType.paramstr = StringPool.InternZero(array[num++]);
			long.TryParse(array[num++], out wordEntryRandomType.name);
			int.TryParse(array[num++], out wordEntryRandomType.isPct);
			int.TryParse(array[num++], out wordEntryRandomType.descId);
			int.TryParse(array[num++], out wordEntryRandomType.quality);
			mTemplateList[wordEntryRandomType.id] = wordEntryRandomType;
			if (!mTemplateListByGroupId.ContainsKey(wordEntryRandomType.groupId))
			{
				mTemplateListByGroupId[wordEntryRandomType.groupId] = new List<WordEntryRandomType>();
			}
			mTemplateListByGroupId[wordEntryRandomType.groupId].Add(wordEntryRandomType);
		}
	}

	public static string GetTableName()
	{
		return "wordentryrandomtype";
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var result);
			if (mTemplateList.TryGetValue(result, out var value))
			{
				long.TryParse(array[num++], out value.name);
			}
		}
	}

	public static WordEntryRandomType GetById(int id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public static List<WordEntryRandomType> GetByGroupId(int id)
	{
		if (mTemplateListByGroupId.TryGetValue(id, out var value))
		{
			return value;
		}
		return new List<WordEntryRandomType>();
	}
}
