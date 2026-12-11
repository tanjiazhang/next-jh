using System.Collections.Generic;
using UnityEngine;

namespace SweetPotato;

public class JingJie_node_pos : UIItemData
{
	public static Dictionary<int, JingJie_node_pos> mTemplateList = new Dictionary<int, JingJie_node_pos>();

	public int id;

	public Vector3 pos;

	public int scale;

	public string strlinepos;

	public Vector3 linepos;

	public static JingJie_node_pos GetInfoById(int id)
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
			JingJie_node_pos jingJie_node_pos = new JingJie_node_pos();
			int num = 0;
			int.TryParse(array[num++], out jingJie_node_pos.id);
			string[] array2 = StringPool.InternZero(array[num++]).Split('|');
			if (array2.Length == 2)
			{
				jingJie_node_pos.pos = new Vector3(float.Parse(array2[0]), float.Parse(array2[1]), 0f);
			}
			int.TryParse(array[num++], out jingJie_node_pos.scale);
			jingJie_node_pos.strlinepos = StringPool.InternZero(array[num++]);
			array2 = jingJie_node_pos.strlinepos.Split('|');
			if (array2.Length == 2)
			{
				jingJie_node_pos.linepos = new Vector3(float.Parse(array2[0]), float.Parse(array2[1]), 0f);
			}
			mTemplateList[jingJie_node_pos.id] = jingJie_node_pos;
		}
	}

	public static string GetTableName()
	{
		return "jingjie_node_pos";
	}
}
