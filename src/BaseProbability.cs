using System.Collections.Generic;
using System.Linq;
using SweetPotato;
using UnityEngine;

public class BaseProbability
{
	public static Dictionary<int, BaseProbability> mTemplateList = new Dictionary<int, BaseProbability>();

	public int id;

	public Dictionary<int, int> probability;

	public int minValue = 1000;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			BaseProbability baseProbability = new BaseProbability();
			int num = 0;
			int.TryParse(array[num++], out baseProbability.id);
			baseProbability.ParseProbability(array[num++]);
			mTemplateList.Add(baseProbability.id, baseProbability);
		}
	}

	public void ParseProbability(string str)
	{
		if (!Tools.IsStrAvailable(str))
		{
			return;
		}
		probability = new Dictionary<int, int>();
		string[] array = str.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('&');
			if (array2.Length >= 2 && int.TryParse(array2[0], out var result) && int.TryParse(array2[1], out var result2))
			{
				minValue = Mathf.Min(result, minValue);
				probability.Add(result, result2);
			}
		}
	}

	public static string GetTableName()
	{
		return "base_probability";
	}

	public static BaseProbability GetInfo(int id)
	{
		mTemplateList.TryGetValue(id, out var value);
		return value;
	}

	public static int GetMinOrMaxLevelProbabilityByID(int id, bool min = true)
	{
		int result = 0;
		if (mTemplateList.TryGetValue(id, out var value))
		{
			Dictionary<int, int> dictionary = value.probability;
			if (dictionary != null)
			{
				if (!min)
				{
					return dictionary.Keys.Last();
				}
				return dictionary.Keys.First();
			}
		}
		return result;
	}

	public static int GetProbabilityById(int id)
	{
		int result = 0;
		if (mTemplateList.TryGetValue(id, out var value))
		{
			if (value.probability == null)
			{
				return result;
			}
			int num = Tools.RandomOne(value.probability);
			result = ((num != -1) ? num : 0);
		}
		return result;
	}

	public static int GetMinimumValue(int id)
	{
		int result = 1000;
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value.minValue;
		}
		return result;
	}

	public static bool IsInValue(int id, int compareValue)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			if (value.probability == null)
			{
				return false;
			}
			foreach (KeyValuePair<int, int> item in value.probability)
			{
				if (item.Key == compareValue)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static Dictionary<int, int> GetRatioDic(int id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value.probability;
		}
		return null;
	}
}
