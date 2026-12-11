using System;
using System.Collections.Generic;
using UnityEngine;

public class MapAreaShiLiPrototype
{
	public int id = -1;

	public long name;

	public int menpai;

	public string color;

	private string battlePosStr;

	public Vector3 battlePos;

	public int openLevel;

	public bool canBeZhangMen;

	public static Dictionary<long, MapAreaShiLiPrototype> mTemplateList = new Dictionary<long, MapAreaShiLiPrototype>();

	public static void CreateFromCsvRow(string[] array)
	{
		if (array == null)
		{
			return;
		}
		try
		{
			MapAreaShiLiPrototype mapAreaShiLiPrototype = new MapAreaShiLiPrototype();
			int num = 0;
			int.TryParse(array[num++], out mapAreaShiLiPrototype.id);
			long.TryParse(array[num++], out mapAreaShiLiPrototype.name);
			int.TryParse(array[num++], out mapAreaShiLiPrototype.menpai);
			mapAreaShiLiPrototype.color = array[num++];
			mapAreaShiLiPrototype.battlePosStr = array[num++];
			Vector3 vector = Vector3.one * -1f;
			string[] array2 = mapAreaShiLiPrototype.battlePosStr.Split(",");
			if (array2.Length >= 3)
			{
				float.TryParse(array2[0], out var result);
				float.TryParse(array2[1], out var result2);
				float.TryParse(array2[2], out var result3);
				vector = new Vector3(result, result2, result3);
			}
			mapAreaShiLiPrototype.battlePos = vector;
			int.TryParse(array[num++], out mapAreaShiLiPrototype.openLevel);
			mapAreaShiLiPrototype.canBeZhangMen = array[num++].Equals("1");
			mTemplateList[mapAreaShiLiPrototype.id] = mapAreaShiLiPrototype;
		}
		catch (Exception ex)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("CSV Load MapAreaShiLiPrototype Error");
			}
			Debug.LogException(ex);
			throw ex;
		}
	}

	public static string GetTableName()
	{
		return "map_area_shili";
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

	public static MapAreaShiLiPrototype GetInfoByID(int _id)
	{
		mTemplateList.TryGetValue(_id, out var value);
		return value;
	}

	public static string GetColor(int id)
	{
		string result = string.Empty;
		mTemplateList.TryGetValue(id, out var value);
		if (value != null)
		{
			result = "#" + value.color;
		}
		return result;
	}

	public static Vector3 GetBattlePos(long id)
	{
		Vector3 vector = Vector3.one * -1f;
		mTemplateList.TryGetValue(id, out var value);
		if (value == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError($"势力表中没有配置Id为{id}的势力信息");
			}
			return vector;
		}
		if (value != null && value.battlePos != Vector3.one * -1f)
		{
			vector = value.battlePos;
		}
		if (vector == Vector3.one * -1f)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError($"势力Id为{id}的势力没有配置battlepos数据");
			}
			return vector;
		}
		return vector;
	}

	public static bool IsAreaOpen(int id)
	{
		mTemplateList.TryGetValue(id, out var value);
		if (value == null)
		{
			return false;
		}
		return value.openLevel > 0;
	}
}
