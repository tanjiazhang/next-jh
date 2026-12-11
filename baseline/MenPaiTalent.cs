using System.Collections.Generic;
using SweetPotato;

public class MenPaiTalent
{
	public static Dictionary<int, MenPaiTalent> mTemplateList = new Dictionary<int, MenPaiTalent>();

	public int id;

	public long name;

	public long des;

	public int quality;

	public int type;

	public string value;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			MenPaiTalent menPaiTalent = new MenPaiTalent();
			int num = 0;
			int.TryParse(array[num++], out menPaiTalent.id);
			long.TryParse(array[num++], out menPaiTalent.name);
			long.TryParse(array[num++], out menPaiTalent.des);
			int.TryParse(array[num++], out menPaiTalent.quality);
			int.TryParse(array[num++], out menPaiTalent.type);
			menPaiTalent.value = StringPool.InternZero(array[num++]);
			mTemplateList.Add(menPaiTalent.id, menPaiTalent);
		}
	}

	public static MenPaiTalent GetInfoByID(int id)
	{
		if (mTemplateList.ContainsKey(id))
		{
			return mTemplateList[id];
		}
		return null;
	}

	public static string GetTableName()
	{
		return "menpaitalent";
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var result);
			if (mTemplateList.TryGetValue(result, out var menPaiTalent))
			{
				long.TryParse(array[num++], out menPaiTalent.name);
				long.TryParse(array[num++], out menPaiTalent.des);
			}
		}
	}
}
