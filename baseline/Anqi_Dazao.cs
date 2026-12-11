using System.Collections.Generic;

public class Anqi_Dazao
{
	public int id;

	public int itemId;

	public string costItem;

	public int costJingli;

	public int peifangId;

	public static Dictionary<int, Anqi_Dazao> mTemplateList = new Dictionary<int, Anqi_Dazao>();

	public static string GetTableName()
	{
		return "anqi_dazao";
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array != null)
		{
			Anqi_Dazao anqi_Dazao = new Anqi_Dazao();
			int num = 0;
			int.TryParse(array[num++], out anqi_Dazao.id);
			int.TryParse(array[num++], out anqi_Dazao.itemId);
			anqi_Dazao.costItem = array[num++];
			int.TryParse(array[num++], out anqi_Dazao.costJingli);
			int.TryParse(array[num++], out anqi_Dazao.peifangId);
			mTemplateList[anqi_Dazao.id] = anqi_Dazao;
		}
	}

	public static Anqi_Dazao GetInfoByItemId(int itemId)
	{
		foreach (KeyValuePair<int, Anqi_Dazao> mTemplate in mTemplateList)
		{
			if (mTemplate.Value.itemId == itemId)
			{
				return mTemplate.Value;
			}
		}
		return null;
	}
}
