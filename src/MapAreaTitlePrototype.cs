using System;
using System.Collections.Generic;
using UnityEngine;

public class MapAreaTitlePrototype
{
	public int id = -1;

	public int level;

	public string point;

	public long name;

	public string iconPath;

	public int shiliid;

	public string mapShiLiPoint;

	public Vector3 pointPos;

	public Vector3 mapPos;

	public static Dictionary<int, MapAreaTitlePrototype> mTemplateList = new Dictionary<int, MapAreaTitlePrototype>();

	public static void CreateFromCsvRow(string[] array)
	{
		if (array == null)
		{
			return;
		}
		try
		{
			MapAreaTitlePrototype mapAreaTitlePrototype = new MapAreaTitlePrototype();
			int num = 0;
			int.TryParse(array[num++], out mapAreaTitlePrototype.id);
			int.TryParse(array[num++], out mapAreaTitlePrototype.level);
			mapAreaTitlePrototype.point = array[num++];
			long.TryParse(array[num++], out mapAreaTitlePrototype.name);
			mapAreaTitlePrototype.iconPath = array[num++];
			int.TryParse(array[num++], out mapAreaTitlePrototype.shiliid);
			mapAreaTitlePrototype.mapShiLiPoint = array[num++];
			mTemplateList[mapAreaTitlePrototype.id] = mapAreaTitlePrototype;
			mapAreaTitlePrototype.pointPos = ParseStrToVector3(mapAreaTitlePrototype.point);
			mapAreaTitlePrototype.mapPos = ParseStrToVector3(mapAreaTitlePrototype.mapShiLiPoint);
		}
		catch (Exception ex)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("CSV Load MapAreaTitlePrototype Error");
			}
			Debug.LogException(ex);
			throw ex;
		}
	}

	private static Vector3 ParseStrToVector3(string str)
	{
		string[] array = str.Split(",");
		if (array.Length < 3)
		{
			return Vector3.zero;
		}
		float x = float.Parse(array[0]);
		float y = float.Parse(array[1]);
		float z = float.Parse(array[2]);
		return new Vector3(x, y, z);
	}

	public static string GetTableName()
	{
		return "map_area_title";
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
}
