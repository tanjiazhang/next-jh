using System.Collections.Generic;
using SweetPotato;
using UnityEngine;

public class GuanQiaInfo
{
	public static Dictionary<int, GuanQiaInfo> mTemplateList = new Dictionary<int, GuanQiaInfo>();

	public static Dictionary<int, List<GuanQiaInfo>> m_GroupList = new Dictionary<int, List<GuanQiaInfo>>();

	public int id;

	public int group;

	public long title;

	public string pos;

	public string enemy;

	public int level;

	public int talk;

	public int script;

	public int loot;

	public static string GetTableName()
	{
		return string.Format("{0}{1}", "guanqiainfo", AppGame.Instance.IsXiaNeJianHu ? "_xianejianghu" : (AppGame.Instance.IsZhenShiJiangHu ? "_zhenshijianghu" : (AppGame.Instance.IsDangMoJiangHu ? "_dangmojianghu" : "")));
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var result);
			if (mTemplateList.TryGetValue(result, out var value))
			{
				long.TryParse(array[num++], out var result2);
				value.title = result2;
			}
		}
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			GuanQiaInfo guanQiaInfo = new GuanQiaInfo();
			int num = 0;
			guanQiaInfo.id = int.Parse(array[num++]);
			guanQiaInfo.group = int.Parse(array[num++]);
			long.TryParse(array[num++], out guanQiaInfo.title);
			guanQiaInfo.pos = StringPool.InternZero(array[num++]);
			guanQiaInfo.enemy = StringPool.InternZero(array[num++]);
			guanQiaInfo.level = int.Parse(array[num++]);
			guanQiaInfo.talk = int.Parse(array[num++]);
			guanQiaInfo.script = int.Parse(array[num++]);
			guanQiaInfo.loot = int.Parse(array[num++]);
			mTemplateList.Add(guanQiaInfo.id, guanQiaInfo);
			if (!m_GroupList.ContainsKey(guanQiaInfo.group))
			{
				m_GroupList.Add(guanQiaInfo.group, new List<GuanQiaInfo>());
			}
			m_GroupList[guanQiaInfo.group].Add(guanQiaInfo);
		}
	}

	public static List<GuanQiaInfo> GetInfoListByGroup(int group)
	{
		return m_GroupList[group];
	}

	public static GuanQiaInfo GetInfoById(int id)
	{
		if (mTemplateList.ContainsKey(id))
		{
			return mTemplateList[id];
		}
		return null;
	}

	public Vector3 GetPos()
	{
		Vector3 result = default(Vector3);
		string[] array = pos.Split(",");
		if (array.Length >= 2)
		{
			float.TryParse(array[0].ToString(), out var result2);
			float.TryParse(array[1].ToString(), out var result3);
			float.TryParse(array[2].ToString(), out var result4);
			result.x = result2;
			result.y = result3;
			result.z = result4;
		}
		return result;
	}

	public List<int> GetNpcList()
	{
		string[] array = enemy.Split(",");
		List<int> list = new List<int>();
		for (int i = 0; i < array.Length; i++)
		{
			int.TryParse(array[i], out var result);
			list.Add(result);
		}
		return list;
	}
}
