using System.Collections.Generic;

namespace SweetPotato;

public class WordEntryTitle
{
	public int id;

	public long name;

	public int quelity;

	public int type;

	public int level;

	public static Dictionary<int, WordEntryTitle> mTemplateList = new Dictionary<int, WordEntryTitle>();

	public static string GetTableName()
	{
		return "wordentrytitle";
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

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			WordEntryTitle wordEntryTitle = new WordEntryTitle();
			int num = 0;
			int.TryParse(array[num++], out wordEntryTitle.id);
			long.TryParse(array[num++], out wordEntryTitle.name);
			int.TryParse(array[num++], out wordEntryTitle.quelity);
			int.TryParse(array[num++], out wordEntryTitle.type);
			int.TryParse(array[num++], out wordEntryTitle.level);
			mTemplateList[wordEntryTitle.id] = wordEntryTitle;
		}
	}
}
