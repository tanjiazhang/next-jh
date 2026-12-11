using System.Collections.Generic;
using UnityEngine;

namespace SweetPotato;

public class JingMai_node_pos : UIItemData
{
	public static Dictionary<int, JingMai_node_pos> mTemplateList = new Dictionary<int, JingMai_node_pos>();

	public static Dictionary<int, List<int>> singleJingMaiDic = new Dictionary<int, List<int>>();

	public static Dictionary<Vector2Int, JingMai_node_pos> mTemplateTileList = new Dictionary<Vector2Int, JingMai_node_pos>();

	public static Dictionary<Vector2Int, JingMai_node_pos> m_ZhenShiJiangHuTileList = new Dictionary<Vector2Int, JingMai_node_pos>();

	public int id;

	public Vector3 pos;

	public int tileX;

	public int tileY;

	public int jingmaiType;

	public int nodeType;

	public long desc;

	public Vector2 coordinate;

	public int shapeType;

	public Vector2Int tileCoordinate;

	public static JingMai_node_pos GetInfoById(int id)
	{
		if (mTemplateList.TryGetValue((short)id, out var value))
		{
			return value;
		}
		return null;
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length == 0)
		{
			return;
		}
		JingMai_node_pos jingMai_node_pos = new JingMai_node_pos();
		int num = 0;
		int.TryParse(array[num++], out jingMai_node_pos.id);
		string[] array2 = StringPool.InternZero(array[num++]).Split('|');
		if (array2.Length == 2)
		{
			jingMai_node_pos.pos = new Vector3(float.Parse(array2[0]), float.Parse(array2[1]), 0f);
		}
		int.TryParse(array[num++], out jingMai_node_pos.tileX);
		int.TryParse(array[num++], out jingMai_node_pos.tileY);
		int.TryParse(array[num++], out jingMai_node_pos.jingmaiType);
		int.TryParse(array[num++], out jingMai_node_pos.nodeType);
		long.TryParse(array[num++], out jingMai_node_pos.desc);
		array2 = StringPool.InternZero(array[num++]).Split("|");
		if (array2.Length == 2)
		{
			jingMai_node_pos.coordinate = new Vector2(int.Parse(array2[0]), int.Parse(array2[1]));
		}
		int.TryParse(array[num++], out jingMai_node_pos.shapeType);
		array2 = StringPool.InternZero(array[num++]).Split("|");
		if (array2.Length == 2)
		{
			jingMai_node_pos.tileCoordinate = new Vector2Int(int.Parse(array2[0]), int.Parse(array2[1]));
		}
		mTemplateList[jingMai_node_pos.id] = jingMai_node_pos;
		if (jingMai_node_pos.id == jingMai_node_pos.jingmaiType * 100 + 8)
		{
			singleJingMaiDic.Add(jingMai_node_pos.id, new List<int>());
			for (int i = 0; i < 8; i++)
			{
				singleJingMaiDic[jingMai_node_pos.id].Add(jingMai_node_pos.jingmaiType * 100 + i);
			}
		}
		mTemplateTileList[new Vector2Int(jingMai_node_pos.tileX, jingMai_node_pos.tileY)] = jingMai_node_pos;
		m_ZhenShiJiangHuTileList[jingMai_node_pos.tileCoordinate] = jingMai_node_pos;
	}

	public static string GetTableName()
	{
		return "jingmai_node_pos";
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var result);
			if (mTemplateList.TryGetValue(result, out var value))
			{
				long.TryParse(array[num++], out value.desc);
			}
		}
	}

	public static JingMai_node_pos GetInfoByJingMaiType(int jingmaiType)
	{
		foreach (JingMai_node_pos value in mTemplateList.Values)
		{
			if (value.jingmaiType == jingmaiType)
			{
				return value;
			}
		}
		return null;
	}
}
