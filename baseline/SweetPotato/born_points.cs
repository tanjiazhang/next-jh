using System.Collections.Generic;
using UnityEngine;

namespace SweetPotato;

public class born_points
{
	public enum BornType
	{
		Born,
		ReBorn,
		FirstBorn,
		ImageBorn,
		Random
	}

	public static Dictionary<long, born_points> mTemplateList = new Dictionary<long, born_points>();

	public static Dictionary<int, List<born_points>> MapidToBorn = new Dictionary<int, List<born_points>>();

	public long id;

	public float x;

	public float y;

	public float z;

	public float o;

	public int borntype;

	public int mapId;

	public int faction;

	public long name;

	public static born_points GetInfoById(int id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public static born_points GetHeroBornPoint(int mapId, int borntype)
	{
		foreach (KeyValuePair<long, born_points> mTemplate in mTemplateList)
		{
			if (mTemplate.Value.mapId == mapId && mTemplate.Value.borntype == borntype)
			{
				return mTemplate.Value;
			}
		}
		return null;
	}

	public static List<born_points> GetListByMapId(int mapid)
	{
		if (MapidToBorn.TryGetValue(mapid, out var value))
		{
			return value;
		}
		DebugManager.ExDebugLog("NO informationg By this id");
		return null;
	}

	public static born_points GetMinDisPoint(int mapid, Vector3 pos)
	{
		List<born_points> listByMapId = GetListByMapId(mapid);
		float num = 10000f;
		born_points result = null;
		for (int i = 0; i < listByMapId.Count; i++)
		{
			float magnitude = (new Vector3(listByMapId[i].x, listByMapId[i].y, listByMapId[i].z) - pos).magnitude;
			if (magnitude < num)
			{
				result = listByMapId[i];
				num = magnitude;
			}
		}
		return result;
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			born_points born_points2 = new born_points();
			int num = 0;
			long.TryParse(array[num++], out born_points2.id);
			float.TryParse(array[num++], out born_points2.x);
			float.TryParse(array[num++], out born_points2.y);
			float.TryParse(array[num++], out born_points2.z);
			float.TryParse(array[num++], out born_points2.o);
			int.TryParse(array[num++], out born_points2.borntype);
			int.TryParse(array[num++], out born_points2.mapId);
			int.TryParse(array[num++], out born_points2.faction);
			long.TryParse(array[num++], out born_points2.name);
			mTemplateList[born_points2.id] = born_points2;
			if (!MapidToBorn.ContainsKey(born_points2.mapId))
			{
				MapidToBorn.Add(born_points2.mapId, new List<born_points>());
			}
			MapidToBorn[born_points2.mapId].Add(born_points2);
		}
	}

	public static string GetTableName()
	{
		return "born_points";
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
