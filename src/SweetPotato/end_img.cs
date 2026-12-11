using System.Collections.Generic;

namespace SweetPotato;

public class end_img : UIItemData
{
	public static Dictionary<int, end_img> mTemplateList = new Dictionary<int, end_img>();

	public int id;

	public int pic;

	public int sort;

	public int x;

	public int y;

	public int groupid;

	public static end_img GetGameGirlById(int id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			end_img end_img2 = new end_img();
			int num = 0;
			int.TryParse(array[num++], out end_img2.id);
			int.TryParse(array[num++], out end_img2.sort);
			int.TryParse(array[num++], out end_img2.x);
			int.TryParse(array[num++], out end_img2.y);
			int.TryParse(array[num++], out end_img2.groupid);
			mTemplateList[end_img2.id] = end_img2;
		}
	}

	public static string GetTableName()
	{
		return "end_img";
	}
}
