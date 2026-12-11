using System.Collections.Generic;

namespace SweetPotato;

public class GirlsGroup
{
	public static Dictionary<int, GirlsGroup> mTemplateList = new Dictionary<int, GirlsGroup>();

	public int id;

	public int sort;

	public int pic;

	public int npctalked;

	public int questcondition;

	public int groupid;

	public int battlecondition;

	public static GirlsGroup GetGameGirlById(int id)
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
			GirlsGroup girlsGroup = new GirlsGroup();
			int num = 0;
			int.TryParse(array[num++], out girlsGroup.id);
			int.TryParse(array[num++], out girlsGroup.pic);
			int.TryParse(array[num++], out girlsGroup.questcondition);
			int.TryParse(array[num++], out girlsGroup.npctalked);
			int.TryParse(array[num++], out girlsGroup.sort);
			int.TryParse(array[num++], out girlsGroup.groupid);
			int.TryParse(array[num++], out girlsGroup.battlecondition);
			mTemplateList[girlsGroup.id] = girlsGroup;
		}
	}

	public static string GetTableName()
	{
		return "girlsgroup";
	}
}
