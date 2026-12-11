using System.Collections.Generic;

namespace SweetPotato;

public class MapInfo
{
	public enum EMAPTYPE
	{
		MAP_TYPE_INVAILD,
		MAP_TYPE_WORLD,
		MAP_TYPE_CITY,
		MAP_TYPE_LOGIN,
		MAP_TYPE_INNER
	}

	public static Dictionary<int, MapInfo> mTemplateList = new Dictionary<int, MapInfo>();

	public int id;

	public long name;

	public int nameid;

	public int type;

	public int SceneNameid;

	public string BGM;

	public string backgroundPic;

	public uint postScript;

	public string[] randomBattleInfo = new string[5];

	public int mainId;

	public static MapInfo GetInfoById(int id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			MapInfo mapInfo = new MapInfo();
			int num = 0;
			int.TryParse(array[num++], out mapInfo.id);
			long.TryParse(array[num++], out mapInfo.name);
			int.TryParse(array[num++], out mapInfo.nameid);
			int.TryParse(array[num++], out mapInfo.type);
			int.TryParse(array[num++], out mapInfo.SceneNameid);
			mapInfo.BGM = StringPool.InternZero(array[num++]);
			mapInfo.backgroundPic = StringPool.InternZero(array[num++]);
			uint.TryParse(array[num++], out mapInfo.postScript);
			for (int i = 0; i < mapInfo.randomBattleInfo.Length; i++)
			{
				mapInfo.randomBattleInfo[i] = StringPool.InternZero(array[num++]);
			}
			int.TryParse(array[num++], out mapInfo.mainId);
			mTemplateList[mapInfo.id] = mapInfo;
		}
	}

	public static string GetTableName()
	{
		return "mapinfo";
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
