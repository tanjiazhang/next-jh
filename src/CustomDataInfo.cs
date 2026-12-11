using System.Collections.Generic;

public class CustomDataInfo
{
	public int id;

	public long key;

	public string value;

	public static Dictionary<int, CustomDataInfo> m_TemplateDict = new Dictionary<int, CustomDataInfo>();

	public static void CreateFromCsvRow(string[] array)
	{
		if (array != null)
		{
			CustomDataInfo customDataInfo = new CustomDataInfo();
			int num = 0;
			int.TryParse(array[num++], out customDataInfo.id);
			long.TryParse(array[num++], out customDataInfo.key);
			num++;
			customDataInfo.value = array[num++];
			m_TemplateDict[customDataInfo.id] = customDataInfo;
		}
	}

	public static CustomDataInfo GetDataInfo(int id)
	{
		if (m_TemplateDict.TryGetValue(id, out var result))
		{
			return result;
		}
		return null;
	}

	public static string GetValue(int id)
	{
		CustomDataInfo dataInfo = GetDataInfo(id);
		if (dataInfo.value.Equals(string.Empty))
		{
			return string.Empty;
		}
		return dataInfo.value;
	}

	public static string GetTableName()
	{
		return "custom_data";
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var result);
			if (m_TemplateDict.TryGetValue(result, out var customDataInfo))
			{
				long.TryParse(array[num++], out customDataInfo.key);
				num++;
			}
		}
	}
}
