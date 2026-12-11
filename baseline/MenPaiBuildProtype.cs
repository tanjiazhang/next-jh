using System.Collections.Generic;
using SweetPotato;

public class MenPaiBuildProtype
{
	public static Dictionary<int, MenPaiBuildProtype> mTemplateList = new Dictionary<int, MenPaiBuildProtype>();

	public static Dictionary<int, List<MenPaiBuildProtype>> groupDir = new Dictionary<int, List<MenPaiBuildProtype>>();

	public int id;

	public long name;

	public long description;

	public int type;

	public int level;

	public string attri;

	public string build;

	public string work;

	public string item;

	public string use;

	public int anding;

	public int fanrong;

	public int mingsheng;

	public int people;

	public int fabricationLevel;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			MenPaiBuildProtype menPaiBuildProtype = new MenPaiBuildProtype();
			int num = 0;
			int.TryParse(array[num++], out menPaiBuildProtype.id);
			long.TryParse(array[num++], out menPaiBuildProtype.name);
			long.TryParse(array[num++], out menPaiBuildProtype.description);
			int.TryParse(array[num++], out menPaiBuildProtype.type);
			int.TryParse(array[num++], out menPaiBuildProtype.level);
			menPaiBuildProtype.attri = StringPool.InternZero(array[num++]);
			menPaiBuildProtype.build = StringPool.InternZero(array[num++]);
			menPaiBuildProtype.work = StringPool.InternZero(array[num++]);
			menPaiBuildProtype.item = StringPool.InternZero(array[num++]);
			menPaiBuildProtype.use = StringPool.InternZero(array[num++]);
			int.TryParse(array[num++], out menPaiBuildProtype.anding);
			int.TryParse(array[num++], out menPaiBuildProtype.fanrong);
			int.TryParse(array[num++], out menPaiBuildProtype.mingsheng);
			int.TryParse(array[num++], out menPaiBuildProtype.people);
			int.TryParse(array[num++], out menPaiBuildProtype.fabricationLevel);
			mTemplateList.Add(menPaiBuildProtype.id, menPaiBuildProtype);
			if (!groupDir.ContainsKey(menPaiBuildProtype.type))
			{
				groupDir.Add(menPaiBuildProtype.type, new List<MenPaiBuildProtype>());
			}
			groupDir[menPaiBuildProtype.type].Add(menPaiBuildProtype);
		}
	}

	public static List<MenPaiBuildProtype> GetInfoListByType(MenPaiBuildType type)
	{
		groupDir.TryGetValue((int)type, out var value);
		return value;
	}

	public static MenPaiBuildProtype GetInfoByID(int id)
	{
		if (mTemplateList.ContainsKey(id))
		{
			return mTemplateList[id];
		}
		return null;
	}

	public static string GetTableName()
	{
		return "menpaibuild";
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
				long.TryParse(array[num++], out value.description);
			}
		}
	}
}
