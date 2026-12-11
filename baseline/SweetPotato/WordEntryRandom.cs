using System.Collections.Generic;

namespace SweetPotato;

public class WordEntryRandom
{
	public static Dictionary<int, WordEntryRandom> mTemplateList = new Dictionary<int, WordEntryRandom>();

	public static Dictionary<int, List<WordEntryRandom>> mTemplateListByGroupId = new Dictionary<int, List<WordEntryRandom>>();

	public int id;

	public int groupId;

	public int typeValue;

	public int type;

	public int randomTypeGroupId;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			WordEntryRandom wordEntryRandom = new WordEntryRandom();
			int num = 0;
			int.TryParse(array[num++], out wordEntryRandom.id);
			int.TryParse(array[num++], out wordEntryRandom.groupId);
			int.TryParse(array[num++], out wordEntryRandom.typeValue);
			int.TryParse(array[num++], out wordEntryRandom.type);
			int.TryParse(array[num++], out wordEntryRandom.randomTypeGroupId);
			mTemplateList[wordEntryRandom.id] = wordEntryRandom;
			if (!mTemplateListByGroupId.ContainsKey(wordEntryRandom.groupId))
			{
				mTemplateListByGroupId[wordEntryRandom.groupId] = new List<WordEntryRandom>();
			}
			mTemplateListByGroupId[wordEntryRandom.groupId].Add(wordEntryRandom);
		}
	}

	public static string GetTableName()
	{
		return "wordentryrandom";
	}

	public static WordEntryRandom GetById(int id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public static List<WordEntryRandom> GetByGroupId(int id)
	{
		if (mTemplateListByGroupId.TryGetValue(id, out var value))
		{
			return value;
		}
		return new List<WordEntryRandom>();
	}
}
