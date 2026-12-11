using System.Collections.Generic;
using SweetPotato;

public class Anqi_Learn : UIItemData
{
	public int id;

	public int peifangId;

	public int itemId;

	public int lastLearn;

	public int costMoney;

	public string costCailiao;

	public int menpaiId;

	public string costItem;

	public string attribute;

	public int level;

	public int shenfen;

	public static Dictionary<int, Anqi_Learn> mTemplateList = new Dictionary<int, Anqi_Learn>();

	public static Dictionary<int, List<Anqi_Learn>> mTemplateListGroupByLevel = new Dictionary<int, List<Anqi_Learn>>();

	public static string GetTableName()
	{
		return "anqi_learn";
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array != null)
		{
			Anqi_Learn anqi_Learn = new Anqi_Learn();
			int num = 0;
			int.TryParse(array[num++], out anqi_Learn.id);
			int.TryParse(array[num++], out anqi_Learn.peifangId);
			int.TryParse(array[num++], out anqi_Learn.itemId);
			int.TryParse(array[num++], out anqi_Learn.lastLearn);
			int.TryParse(array[num++], out anqi_Learn.costMoney);
			anqi_Learn.costCailiao = array[num++];
			int.TryParse(array[num++], out anqi_Learn.menpaiId);
			anqi_Learn.costItem = array[num++];
			anqi_Learn.attribute = array[num++];
			int.TryParse(array[num++], out anqi_Learn.level);
			int.TryParse(array[num++], out anqi_Learn.shenfen);
			mTemplateList[anqi_Learn.id] = anqi_Learn;
			if (mTemplateListGroupByLevel.ContainsKey(anqi_Learn.level))
			{
				mTemplateListGroupByLevel[anqi_Learn.level].Add(anqi_Learn);
				return;
			}
			mTemplateListGroupByLevel.Add(anqi_Learn.level, new List<Anqi_Learn> { anqi_Learn });
		}
	}

	public static Anqi_Learn GetInfoByPeifang(int peifangId)
	{
		foreach (KeyValuePair<int, Anqi_Learn> mTemplate in mTemplateList)
		{
			if (mTemplate.Value.peifangId == peifangId)
			{
				return mTemplate.Value;
			}
		}
		return null;
	}
}
