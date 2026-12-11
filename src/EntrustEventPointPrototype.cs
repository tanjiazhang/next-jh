using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EntrustEventPointPrototype
{
	public enum EntrustEventPointType
	{
		EEPT_BUYEJING_JINGYUZHU = 233,
		EEPT_BUYEJING_JINGYUZHU_NEW
	}

	public long id;

	public int mapId;

	public float x;

	public float y;

	public float z;

	public string type;

	public static Dictionary<long, EntrustEventPointPrototype> mTemplateList = new Dictionary<long, EntrustEventPointPrototype>();

	public static Dictionary<int, List<EntrustEventPointPrototype>> mTemplateListByType = new Dictionary<int, List<EntrustEventPointPrototype>>();

	public static void CreateFromCsvRow(string[] array)
	{
		if (array == null)
		{
			return;
		}
		EntrustEventPointPrototype entrustEventPointPrototype = new EntrustEventPointPrototype();
		int num = 0;
		long.TryParse(array[num++], out entrustEventPointPrototype.id);
		int.TryParse(array[num++], out entrustEventPointPrototype.mapId);
		float.TryParse(array[num++], out entrustEventPointPrototype.x);
		float.TryParse(array[num++], out entrustEventPointPrototype.y);
		float.TryParse(array[num++], out entrustEventPointPrototype.z);
		entrustEventPointPrototype.type = array[num++];
		mTemplateList[entrustEventPointPrototype.id] = entrustEventPointPrototype;
		if (string.IsNullOrEmpty(entrustEventPointPrototype.type))
		{
			return;
		}
		foreach (int item in (from e in entrustEventPointPrototype.type.Split("|").ToList()
			select int.Parse(e)).ToList())
		{
			if (!mTemplateListByType.ContainsKey(item))
			{
				mTemplateListByType[item] = new List<EntrustEventPointPrototype>();
			}
			mTemplateListByType[item].Add(entrustEventPointPrototype);
		}
	}

	public static string GetTableName()
	{
		return "entrust_event_point_prototype";
	}

	public Vector3 GetPos()
	{
		return new Vector3(x, y, z);
	}
}
