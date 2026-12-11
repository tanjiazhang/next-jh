using System.Collections.Generic;

namespace SweetPotato;

public class ItemMaPrototype
{
	public static Dictionary<int, ItemMaPrototype> mTemplateList = new Dictionary<int, ItemMaPrototype>();

	public static Dictionary<int, List<ItemMaPrototype>> mTemplateListByType = new Dictionary<int, List<ItemMaPrototype>>();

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

	public int shangchengnotshow;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			ItemMaPrototype itemMaPrototype = new ItemMaPrototype();
			int num = 0;
			int.TryParse(array[num++], out itemMaPrototype.id);
			int.TryParse(array[num++], out itemMaPrototype.type);
			int.TryParse(array[num++], out itemMaPrototype.subtype);
			long.TryParse(array[num++], out itemMaPrototype.name);
			long.TryParse(array[num++], out itemMaPrototype.des);
			int.TryParse(array[num++], out itemMaPrototype.level);
			int.TryParse(array[num++], out itemMaPrototype.quality);
			float.TryParse(array[num++], out itemMaPrototype.price);
			itemMaPrototype.unlockcondition = StringPool.InternZero(array[num++]);
			int.TryParse(array[num++], out itemMaPrototype.islock);
			int.TryParse(array[num++], out itemMaPrototype.value1);
			int.TryParse(array[num++], out itemMaPrototype.value2);
			int.TryParse(array[num++], out itemMaPrototype.value3);
			itemMaPrototype.icon = StringPool.InternZero(array[num++]);
			itemMaPrototype.valueStr1 = StringPool.InternZero(array[num++]);
			itemMaPrototype.valueStr2 = StringPool.InternZero(array[num++]);
			itemMaPrototype.valueStr3 = StringPool.InternZero(array[num++]);
			int.TryParse(array[num++], out itemMaPrototype.shangchengnotshow);
			mTemplateList[itemMaPrototype.id] = itemMaPrototype;
			if (!mTemplateListByType.ContainsKey(itemMaPrototype.type))
			{
				mTemplateListByType[itemMaPrototype.type] = new List<ItemMaPrototype>();
			}
			mTemplateListByType[itemMaPrototype.type].Add(itemMaPrototype);
		}
	}

	public static string GetTableName()
	{
		return "item_ma_prototype";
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

	public static ItemMaPrototype GetInfoById(int id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public static List<ItemMaPrototype> GetByType(int type)
	{
		if (mTemplateListByType.TryGetValue(type, out var value))
		{
			return value;
		}
		return new List<ItemMaPrototype>();
	}
}
