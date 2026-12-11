using System.Collections.Generic;
using System.Text;

public class LocalTextString
{
	public static readonly string TEMP_LINE = "<TEMP_LINE>";

	public static readonly string TEMP_SPLIT = "<TEMP_SPLIT>";

	public static Dictionary<int, LocalTextString> mTemplateList = new Dictionary<int, LocalTextString>();

	public int id;

	public string key;

	public string content;

	public static bool TryGetInfoByKey(int id, out string content)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			content = value.content;
			return true;
		}
		content = null;
		return false;
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length == 0)
		{
			return;
		}
		LocalTextString localTextString = new LocalTextString();
		int num = 0;
		int.TryParse(array[num++], out localTextString.id);
		localTextString.key = array[num++];
		localTextString.content = FormatStr(array[num++]);
		if (mTemplateList.TryGetValue(localTextString.id, out var value))
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError($"id = {localTextString.id} 与 id = {value.id} key冲突！");
			}
		}
		else
		{
			mTemplateList[localTextString.id] = localTextString;
		}
	}

	private static string FormatStr(string str)
	{
		if (string.IsNullOrEmpty(str))
		{
			return str;
		}
		return new StringBuilder(str).Replace("<color=" + TEMP_SPLIT, "<color=").Replace("<size=" + TEMP_SPLIT, "<size=").Replace("<color=", "<color=#")
			.Replace("<size=", "<size=#")
			.Replace(TEMP_SPLIT, "#")
			.Replace(TEMP_LINE, "\n")
			.ToString();
	}

	public static string GetTableName()
	{
		return "local_text_string";
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var result);
			if (mTemplateList.TryGetValue(result, out var value))
			{
				value.content = FormatStr(array[^2]);
				return;
			}
			value = new LocalTextString();
			value.id = result;
			value.content = FormatStr(array[^2]);
			mTemplateList[value.id] = value;
		}
	}
}
