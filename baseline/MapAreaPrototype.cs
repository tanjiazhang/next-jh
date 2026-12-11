using System;
using System.Collections.Generic;
using UnityEngine;

public class MapAreaPrototype
{
	public int id = -1;

	public int groupId;

	public int level;

	public string point;

	public long name;

	public int nameStringlangId;

	public long des;

	public int desStringlangId;

	public int notShow;

	public string areaMusic;

	public Vector3 pointPos;

	public static Dictionary<int, MapAreaPrototype> mTemplateList = new Dictionary<int, MapAreaPrototype>();

	public static Dictionary<int, List<MapAreaPrototype>> mTemplateListByGroupId = new Dictionary<int, List<MapAreaPrototype>>();

	public static Dictionary<int, List<int>> mTemplateLevelGroupIds = new Dictionary<int, List<int>>();

	public static void CreateFromCsvRow(string[] array)
	{
		if (array == null)
		{
			return;
		}
		try
		{
			MapAreaPrototype mapAreaPrototype = new MapAreaPrototype();
			int num = 0;
			int.TryParse(array[num++], out mapAreaPrototype.id);
			int.TryParse(array[num++], out mapAreaPrototype.groupId);
			int.TryParse(array[num++], out mapAreaPrototype.level);
			mapAreaPrototype.point = array[num++];
			long.TryParse(array[num++], out mapAreaPrototype.name);
			int.TryParse(array[num++], out mapAreaPrototype.nameStringlangId);
			long.TryParse(array[num++], out mapAreaPrototype.des);
			int.TryParse(array[num++], out mapAreaPrototype.desStringlangId);
			int.TryParse(array[num++], out mapAreaPrototype.notShow);
			mapAreaPrototype.areaMusic = array[num++];
			mTemplateList[mapAreaPrototype.id] = mapAreaPrototype;
			if (!mTemplateListByGroupId.ContainsKey(mapAreaPrototype.groupId))
			{
				mTemplateListByGroupId[mapAreaPrototype.groupId] = new List<MapAreaPrototype>();
			}
			mTemplateListByGroupId[mapAreaPrototype.groupId].Add(mapAreaPrototype);
			string[] array2 = mapAreaPrototype.point.Split(",");
			float x = float.Parse(array2[0]);
			float y = float.Parse(array2[1]);
			float z = float.Parse(array2[2]);
			mapAreaPrototype.pointPos = new Vector3(x, y, z);
			if (!mTemplateLevelGroupIds.ContainsKey(mapAreaPrototype.level))
			{
				mTemplateLevelGroupIds[mapAreaPrototype.level] = new List<int>();
			}
			if (!mTemplateLevelGroupIds[mapAreaPrototype.level].Contains(mapAreaPrototype.groupId))
			{
				mTemplateLevelGroupIds[mapAreaPrototype.level].Add(mapAreaPrototype.groupId);
			}
		}
		catch (Exception ex)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("CSV Load MapAreaPrototype Error");
			}
			Debug.LogException(ex);
			throw ex;
		}
	}

	public static string GetTableName()
	{
		return "map_area";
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
				long.TryParse(array[num++], out value.des);
			}
		}
	}
}
