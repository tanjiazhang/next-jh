using System.Collections.Generic;
using SweetPotato;

public class LoadingItemProto
{
	public static Dictionary<int, LoadingItemProto> mTemplateList = new Dictionary<int, LoadingItemProto>();

	public int id;

	public string picture;

	public long name;

	public long des;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			LoadingItemProto loadingItemProto = new LoadingItemProto();
			int num = 0;
			int.TryParse(array[num++], out loadingItemProto.id);
			loadingItemProto.picture = StringPool.InternZero(array[num++]);
			long.TryParse(array[num++], out loadingItemProto.name);
			long.TryParse(array[num++], out loadingItemProto.des);
			mTemplateList.Add(loadingItemProto.id, loadingItemProto);
		}
	}

	public static string GetTableName()
	{
		return "loadingpicture";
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
				value.name = result2;
				long.TryParse(array[num++], out var result3);
				value.des = result3;
			}
		}
	}
}
