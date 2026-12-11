using System.Collections.Generic;
using SweetPotato;

public class Horoscope
{
	public enum HoroscopeType
	{
		TIANDI = 1,
		YUE,
		TIAN,
		SHICHEN,
		FENSHU,
		Count
	}

	public static Dictionary<int, Horoscope> mTemplateList = new Dictionary<int, Horoscope>();

	public int id;

	public long Name;

	public int type;

	public int value;

	public int weight;

	public string des;

	public string result;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			Horoscope horoscope = new Horoscope();
			int.TryParse(array[num++], out horoscope.id);
			long.TryParse(array[num++], out horoscope.Name);
			int.TryParse(array[num++], out horoscope.type);
			int.TryParse(array[num++], out horoscope.value);
			int.TryParse(array[num++], out horoscope.weight);
			horoscope.des = array[num++];
			horoscope.result = array[num++];
			mTemplateList.Add(horoscope.id, horoscope);
		}
	}

	public static string GetTableName()
	{
		return "horoscope";
	}

	public static Horoscope GetInfo(int type, int value)
	{
		foreach (Horoscope value2 in mTemplateList.Values)
		{
			if (value2.type == type && value2.value == value)
			{
				return value2;
			}
		}
		return null;
	}

	public static Horoscope GetPoint(int type, int weight)
	{
		foreach (Horoscope value in mTemplateList.Values)
		{
			if (value.type == type && value.weight == weight)
			{
				return value;
			}
		}
		return null;
	}

	public static Horoscope GetInfo(int type, string value)
	{
		foreach (Horoscope value2 in mTemplateList.Values)
		{
			if (value2.type == type && Stringlang.GetStr(value2.Name).Equals(value))
			{
				return value2;
			}
		}
		return null;
	}

	public static int GetMaxWeight()
	{
		int num = 0;
		foreach (Horoscope value in mTemplateList.Values)
		{
			if (value.type == 5)
			{
				num += value.weight;
			}
		}
		return num;
	}
}
