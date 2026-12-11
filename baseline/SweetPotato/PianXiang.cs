using System.Collections.Generic;

namespace SweetPotato;

public class PianXiang
{
	public static Dictionary<int, PianXiang> mTemplateList = new Dictionary<int, PianXiang>();

	public int id;

	public int attriThreshold;

	public int attriType;

	public int interval;

	public int spell;

	public int infoBuff;

	public static string GetTableName()
	{
		return "pianxiang";
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			PianXiang pianXiang = new PianXiang();
			int num = 0;
			int.TryParse(array[num++], out pianXiang.id);
			int.TryParse(array[num++], out pianXiang.attriThreshold);
			int.TryParse(array[num++], out pianXiang.attriType);
			int.TryParse(array[num++], out pianXiang.interval);
			int.TryParse(array[num++], out pianXiang.spell);
			int.TryParse(array[num++], out pianXiang.infoBuff);
			mTemplateList[pianXiang.id] = pianXiang;
		}
	}

	public static PianXiang GetPianXiang(int id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}
}
