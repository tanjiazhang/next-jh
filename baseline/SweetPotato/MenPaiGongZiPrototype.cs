using System.Collections.Generic;

namespace SweetPotato;

public class MenPaiGongZiPrototype
{
	public static Dictionary<int, MenPaiGongZiPrototype> mTemplateList = new Dictionary<int, MenPaiGongZiPrototype>();

	public static Dictionary<int, List<MenPaiGongZiPrototype>> mTemplateListByMenPaiId = new Dictionary<int, List<MenPaiGongZiPrototype>>();

	public int id;

	public int menpaiId;

	public int shenfenLevel;

	public string addItems;

	public int xuanshangEntrustGroupId;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			MenPaiGongZiPrototype menPaiGongZiPrototype = new MenPaiGongZiPrototype();
			int num = 0;
			int.TryParse(array[num++], out menPaiGongZiPrototype.id);
			int.TryParse(array[num++], out menPaiGongZiPrototype.menpaiId);
			int.TryParse(array[num++], out menPaiGongZiPrototype.shenfenLevel);
			menPaiGongZiPrototype.addItems = StringPool.InternZero(array[num++]);
			int.TryParse(array[num++], out menPaiGongZiPrototype.xuanshangEntrustGroupId);
			mTemplateList[menPaiGongZiPrototype.id] = menPaiGongZiPrototype;
			if (!mTemplateListByMenPaiId.ContainsKey(menPaiGongZiPrototype.menpaiId))
			{
				mTemplateListByMenPaiId[menPaiGongZiPrototype.menpaiId] = new List<MenPaiGongZiPrototype>();
			}
			mTemplateListByMenPaiId[menPaiGongZiPrototype.menpaiId].Add(menPaiGongZiPrototype);
		}
	}

	public static string GetTableName()
	{
		return "menpaigongzi";
	}

	public static List<MenPaiGongZiPrototype> GetByMenPaiId(int menPaiId)
	{
		List<MenPaiGongZiPrototype> value = new List<MenPaiGongZiPrototype>();
		mTemplateListByMenPaiId.TryGetValue(menPaiId, out value);
		return value;
	}
}
