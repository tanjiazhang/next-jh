using System.Collections.Generic;

namespace SweetPotato;

public class ShangChengPrototype
{
	public static Dictionary<int, ShangChengPrototype> mTemplateList = new Dictionary<int, ShangChengPrototype>();

	public static Dictionary<int, List<ShangChengPrototype>> mTemplateListByType = new Dictionary<int, List<ShangChengPrototype>>();

	public int id;

	public int type;

	public int subtype;

	public long name;

	public long des;

	public int level;

	public int quality;

	public float price;

	public string unlockcondition;

	public int islock;

	public int value1;

	public int value2;

	public int value3;

	public string icon;

	public string valueStr1;

	public string valueStr2;

	public string valueStr3;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			ShangChengPrototype shangChengPrototype = new ShangChengPrototype();
			int num = 0;
			int.TryParse(array[num++], out shangChengPrototype.id);
			int.TryParse(array[num++], out shangChengPrototype.type);
			int.TryParse(array[num++], out shangChengPrototype.subtype);
			long.TryParse(array[num++], out shangChengPrototype.name);
			long.TryParse(array[num++], out shangChengPrototype.des);
			int.TryParse(array[num++], out shangChengPrototype.level);
			int.TryParse(array[num++], out shangChengPrototype.quality);
			float.TryParse(array[num++], out shangChengPrototype.price);
			shangChengPrototype.unlockcondition = StringPool.InternZero(array[num++]);
			int.TryParse(array[num++], out shangChengPrototype.islock);
			int.TryParse(array[num++], out shangChengPrototype.value1);
			int.TryParse(array[num++], out shangChengPrototype.value2);
			int.TryParse(array[num++], out shangChengPrototype.value3);
			shangChengPrototype.icon = StringPool.InternZero(array[num++]);
			shangChengPrototype.valueStr1 = StringPool.InternZero(array[num++]);
			shangChengPrototype.valueStr2 = StringPool.InternZero(array[num++]);
			shangChengPrototype.valueStr3 = StringPool.InternZero(array[num++]);
			mTemplateList[shangChengPrototype.id] = shangChengPrototype;
			if (!mTemplateListByType.ContainsKey(shangChengPrototype.type))
			{
				mTemplateListByType[shangChengPrototype.type] = new List<ShangChengPrototype>();
			}
			mTemplateListByType[shangChengPrototype.type].Add(shangChengPrototype);
		}
	}

	public static string GetTableName()
	{
		return "shangcheng_prototype";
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
				long.TryParse(array[num++], out value.des);
			}
		}
	}

	public static ShangChengPrototype GetInfoById(int id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public static List<ShangChengPrototype> GetByType(int type)
	{
		if (mTemplateListByType.TryGetValue(type, out var value))
		{
			return value;
		}
		return new List<ShangChengPrototype>();
	}
}
