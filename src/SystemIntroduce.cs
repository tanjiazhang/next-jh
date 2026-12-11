using System.Collections.Generic;
using SweetPotato;

public class SystemIntroduce
{
	public static Dictionary<int, SystemIntroduce> mTemplateList = new Dictionary<int, SystemIntroduce>();

	public int id;

	public int type;

	public long typedes;

	public long introduce;

	public long description;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			SystemIntroduce systemIntroduce = new SystemIntroduce();
			int.TryParse(array[num++], out systemIntroduce.id);
			int.TryParse(array[num++], out systemIntroduce.type);
			long.TryParse(array[num++], out systemIntroduce.typedes);
			long.TryParse(array[num++], out systemIntroduce.introduce);
			long.TryParse(array[num++], out systemIntroduce.description);
			mTemplateList.Add(systemIntroduce.id, systemIntroduce);
		}
	}

	public static string GetTableName()
	{
		return "system_introduce";
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var result);
			if (mTemplateList.TryGetValue(result, out var value))
			{
				long.TryParse(array[num++], out value.typedes);
				long.TryParse(array[num++], out value.introduce);
				long.TryParse(array[num++], out value.description);
			}
		}
	}

	public static SystemIntroduce GetInfo(int id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		DebugManager.ExDebugLogErrorFormat("system_introduce没找到id为{0}的数据", id);
		return null;
	}

	public static List<UIItemData> GetIntroduceData()
	{
		List<UIItemData> list = new List<UIItemData>();
		foreach (int key in mTemplateList.Keys)
		{
			list.Add(new SystemIntroduceData(key));
		}
		return list;
	}
}
