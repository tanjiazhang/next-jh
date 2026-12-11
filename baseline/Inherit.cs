using System.Collections.Generic;

public class Inherit
{
	public int id;

	public int itemid;

	public int quality;

	public int cost;

	public bool hide;

	public static Dictionary<int, Inherit> mTemplateList = new Dictionary<int, Inherit>();

	public static string GetTableName()
	{
		return "inherit";
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			Inherit inherit = new Inherit();
			int num = 0;
			inherit.id = int.Parse(array[num++]);
			inherit.itemid = int.Parse(array[num++]);
			inherit.quality = int.Parse(array[num++]);
			inherit.cost = int.Parse(array[num++]);
			inherit.hide = int.Parse(array[num++]) != 0;
			mTemplateList[inherit.id] = inherit;
		}
	}
}
