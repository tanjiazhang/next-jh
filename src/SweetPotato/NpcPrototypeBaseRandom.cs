using System.Collections.Generic;
using UnityEngine;

namespace SweetPotato;

public class NpcPrototypeBaseRandom
{
	public static Dictionary<int, Dictionary<int, List<int>>> mTemplateListDir = new Dictionary<int, Dictionary<int, List<int>>>();

	public static string GetTableName()
	{
		return "npc_prototype_baserdm";
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length == 0)
		{
			return;
		}
		new NpcPrototypeBaseRandom();
		int num = 0;
		num++;
		int result = 0;
		int.TryParse(array[num++], out result);
		string text = StringPool.InternZero(array[num++]);
		string text2 = StringPool.InternZero(array[num++]);
		List<int> list = new List<int>();
		if (Tools.IsStrAvailable(text2))
		{
			string[] array2 = text2.Split('|');
			foreach (string s in array2)
			{
				list.Add(int.Parse(s));
			}
		}
		if (!mTemplateListDir.ContainsKey(result))
		{
			mTemplateListDir.Add(result, new Dictionary<int, List<int>>());
		}
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		string[] array3 = text.Split('-');
		if (array3.Length == 1)
		{
			int key = int.Parse(array3[0]);
			if (!mTemplateListDir[result].ContainsKey(key))
			{
				mTemplateListDir[result].Add(key, list);
			}
		}
		else
		{
			if (array3.Length != 2)
			{
				return;
			}
			int num2 = int.Parse(array3[0]);
			int num3 = int.Parse(array3[1]);
			for (int j = num2; j <= num3; j++)
			{
				if (!mTemplateListDir[result].ContainsKey(j))
				{
					mTemplateListDir[result].Add(j, list);
				}
			}
		}
	}

	public static int GetNpcRandomBaseId(int menpai, int jingjie)
	{
		int result = -1;
		if (mTemplateListDir.ContainsKey(menpai) && mTemplateListDir[menpai].ContainsKey(jingjie))
		{
			int index = Random.Range(0, mTemplateListDir[menpai][jingjie].Count);
			result = mTemplateListDir[menpai][jingjie][index];
		}
		else if (Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("npc_prototype_baserdm表中数据不全，menpai:{0},jingjie:{1}随机不到模型", menpai, jingjie);
		}
		return result;
	}
}
