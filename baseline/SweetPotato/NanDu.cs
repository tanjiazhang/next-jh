using System.Collections.Generic;

namespace SweetPotato;

public class NanDu : UIItemData
{
	public static Dictionary<int, NanDu> mTemplateList = new Dictionary<int, NanDu>();

	public int id;

	public int descId;

	public int tipId;

	public string detailIdStr;

	public AnswerConditions[] condition;

	public static NanDu GetInfoById(int id)
	{
		if (mTemplateList.TryGetValue((short)id, out var value))
		{
			return value;
		}
		return null;
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			NanDu nanDu = new NanDu();
			int num = 0;
			int.TryParse(array[num++], out nanDu.id);
			num++;
			int.TryParse(array[num++], out nanDu.descId);
			int.TryParse(array[num++], out nanDu.tipId);
			nanDu.detailIdStr = StringPool.InternZero(array[num++]);
			nanDu.condition = GameManualData.ParseCondition(array[num++]);
			mTemplateList[nanDu.id] = nanDu;
		}
	}

	public static string GetTableName()
	{
		return "nandu";
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var _);
			num++;
		}
	}
}
