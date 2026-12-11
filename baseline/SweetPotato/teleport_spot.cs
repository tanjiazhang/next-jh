using System.Collections.Generic;

namespace SweetPotato;

public class teleport_spot
{
	public static Dictionary<long, teleport_spot> mTemplateList = new Dictionary<long, teleport_spot>();

	public static Dictionary<int, List<teleport_spot>> MapidToTeleport = new Dictionary<int, List<teleport_spot>>();

	public long id;

	public int mapId;

	public string name;

	public float x;

	public float y;

	public float z;

	public int targetmapid;

	public int targetbornid;

	public int levelmin;

	public int levelmax;

	public int itemid;

	public int itemcout;

	public int displayerid;

	public int isactive;

	public int scriptid;

	public static teleport_spot GetInfoById(long id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public static List<teleport_spot> GetListByMapId(int mapid)
	{
		if (MapidToTeleport.TryGetValue(mapid, out var value))
		{
			return value;
		}
		DebugManager.ExDebugLog("NO informationg By this id");
		return null;
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			teleport_spot teleport_spot2 = new teleport_spot();
			int num = 0;
			long.TryParse(array[num++], out teleport_spot2.id);
			int.TryParse(array[num++], out teleport_spot2.mapId);
			teleport_spot2.name = StringPool.InternZero(array[num++]);
			float.TryParse(array[num++], out teleport_spot2.x);
			float.TryParse(array[num++], out teleport_spot2.y);
			float.TryParse(array[num++], out teleport_spot2.z);
			int.TryParse(array[num++], out teleport_spot2.targetmapid);
			int.TryParse(array[num++], out teleport_spot2.targetbornid);
			int.TryParse(array[num++], out teleport_spot2.levelmin);
			int.TryParse(array[num++], out teleport_spot2.levelmax);
			int.TryParse(array[num++], out teleport_spot2.itemid);
			int.TryParse(array[num++], out teleport_spot2.itemcout);
			int.TryParse(array[num++], out teleport_spot2.displayerid);
			int.TryParse(array[num++], out teleport_spot2.isactive);
			int.TryParse(array[num++], out teleport_spot2.scriptid);
			mTemplateList[teleport_spot2.id] = teleport_spot2;
			if (!MapidToTeleport.ContainsKey(teleport_spot2.mapId))
			{
				MapidToTeleport.Add(teleport_spot2.mapId, new List<teleport_spot>());
			}
			MapidToTeleport[teleport_spot2.mapId].Add(teleport_spot2);
		}
	}

	public static string GetTableName()
	{
		return "teleport_spot";
	}

	public static teleport_spot GetTeleportSpot(int curMapId, int targetMapId)
	{
		foreach (KeyValuePair<long, teleport_spot> mTemplate in mTemplateList)
		{
			if (mTemplate.Value.isactive == 1 && mTemplate.Value.mapId == curMapId && mTemplate.Value.targetmapid == targetMapId)
			{
				return mTemplate.Value;
			}
		}
		return null;
	}
}
