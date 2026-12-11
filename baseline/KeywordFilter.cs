using System.Collections.Generic;
using System.Text;

public class KeywordFilter
{
	public static Dictionary<int, KeywordFilter> mTemplateList = new Dictionary<int, KeywordFilter>();

	public static StringBuilder keywordList = new StringBuilder();

	public static string subKeyword;

	public int id;

	public string keyword;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			keywordList.Append(array[1]);
			keywordList.Append("\n");
		}
	}

	public static string GetTableName()
	{
		return "keywordfilter";
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var result);
			if (mTemplateList.TryGetValue(result, out var value))
			{
				value.keyword = array[num++];
			}
		}
	}

	public static bool CanPass(string raw)
	{
		int num = 0;
		for (int i = 0; i < keywordList.Length; i++)
		{
			if (keywordList[i] != '\n')
			{
				continue;
			}
			if (i - num > 0)
			{
				subKeyword = keywordList.ToString(num, i - num);
				if (raw.Contains(subKeyword))
				{
					return false;
				}
			}
			num = i + 1;
		}
		return true;
	}

	public static bool CanPass(string raw, out string key)
	{
		key = "";
		int num = 0;
		for (int i = 0; i < keywordList.Length; i++)
		{
			if (keywordList[i] != '\n')
			{
				continue;
			}
			if (i - num > 0)
			{
				subKeyword = keywordList.ToString(num, i - num);
				if (raw.Contains(subKeyword))
				{
					key = subKeyword;
					return false;
				}
			}
			num = i + 1;
		}
		return true;
	}
}
