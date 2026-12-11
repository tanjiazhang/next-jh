using System.Collections.Generic;
using System.Linq;
using SweetPotato;

public class VersionChange : UIItemData
{
	public static Dictionary<int, Dictionary<int, Dictionary<int, List<long>>>> mTemplateDir = new Dictionary<int, Dictionary<int, Dictionary<int, List<long>>>>();

	public static List<long> deleteNpcProList = new List<long>();

	public static int maxVersionId;

	public int id;

	public int versionId;

	public int changeType;

	public int sheetType;

	public int changeId;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			VersionChange versionChange = new VersionChange();
			int num = 0;
			int.TryParse(array[num++], out versionChange.id);
			int.TryParse(array[num++], out versionChange.versionId);
			int.TryParse(array[num++], out versionChange.changeType);
			int.TryParse(array[num++], out versionChange.sheetType);
			int.TryParse(array[num++], out versionChange.changeId);
			if (!mTemplateDir.ContainsKey(versionChange.versionId))
			{
				mTemplateDir.Add(versionChange.versionId, new Dictionary<int, Dictionary<int, List<long>>>());
			}
			if (!mTemplateDir[versionChange.versionId].ContainsKey(versionChange.changeType))
			{
				mTemplateDir[versionChange.versionId].Add(versionChange.changeType, new Dictionary<int, List<long>>());
			}
			if (!mTemplateDir[versionChange.versionId][versionChange.changeType].ContainsKey(versionChange.sheetType))
			{
				mTemplateDir[versionChange.versionId][versionChange.changeType].Add(versionChange.sheetType, new List<long>());
			}
			mTemplateDir[versionChange.versionId][versionChange.changeType][versionChange.sheetType].Add(versionChange.changeId);
			if (versionChange.versionId > maxVersionId)
			{
				maxVersionId = versionChange.versionId;
			}
		}
	}

	public static void Init()
	{
		mTemplateDir = mTemplateDir.OrderBy((KeyValuePair<int, Dictionary<int, Dictionary<int, List<long>>>> o) => o.Key).ToDictionary((KeyValuePair<int, Dictionary<int, Dictionary<int, List<long>>>> o) => o.Key, (KeyValuePair<int, Dictionary<int, Dictionary<int, List<long>>>> p) => p.Value);
		deleteNpcProList.Clear();
		foreach (KeyValuePair<int, Dictionary<int, Dictionary<int, List<long>>>> item in mTemplateDir)
		{
			if (item.Key <= GameSaving.Instance.saveFileVersion)
			{
				continue;
			}
			foreach (KeyValuePair<int, Dictionary<int, List<long>>> item2 in item.Value)
			{
				if (item2.Key != 2)
				{
					continue;
				}
				foreach (KeyValuePair<int, List<long>> item3 in item2.Value)
				{
					if (item3.Key == 1)
					{
						deleteNpcProList.AddRange(item3.Value);
					}
				}
			}
		}
	}

	public static string GetTableName()
	{
		return "version_change";
	}
}
