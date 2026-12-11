using System.Collections.Generic;

public class LoadingTips
{
	public static Dictionary<int, LoadingTips> mTemplateList = new Dictionary<int, LoadingTips>();

	public int id;

	public int rate;

	public long des;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			LoadingTips loadingTips = new LoadingTips();
			int num = 0;
			int.TryParse(array[num++], out loadingTips.id);
			int.TryParse(array[num++], out loadingTips.rate);
			long.TryParse(array[num++], out loadingTips.des);
			mTemplateList.Add(loadingTips.id, loadingTips);
		}
	}

	public static string GetTableName()
	{
		return "loadingtips";
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var result);
			if (mTemplateList.TryGetValue(result, out var value))
			{
				long.TryParse(array[num++], out var result2);
				value.des = result2;
			}
		}
	}
}
