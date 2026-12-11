using System.Collections.Generic;

public class MenPaiLivingRatio
{
	public static Dictionary<int, MenPaiLivingRatio> mTemplateList = new Dictionary<int, MenPaiLivingRatio>();

	public int level;

	public int quality1;

	public int quality2;

	public int quality3;

	public int quality4;

	public int quality5;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			MenPaiLivingRatio menPaiLivingRatio = new MenPaiLivingRatio();
			int num = 0;
			int.TryParse(array[num++], out menPaiLivingRatio.level);
			int.TryParse(array[num++], out menPaiLivingRatio.quality1);
			int.TryParse(array[num++], out menPaiLivingRatio.quality2);
			int.TryParse(array[num++], out menPaiLivingRatio.quality3);
			int.TryParse(array[num++], out menPaiLivingRatio.quality4);
			int.TryParse(array[num++], out menPaiLivingRatio.quality5);
			mTemplateList.Add(menPaiLivingRatio.level, menPaiLivingRatio);
		}
	}

	public static MenPaiLivingRatio GetInfoByID(int id)
	{
		if (mTemplateList.ContainsKey(id))
		{
			return mTemplateList[id];
		}
		return null;
	}

	public static string GetTableName()
	{
		return "livingratio";
	}
}
