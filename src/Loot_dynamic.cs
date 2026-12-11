using System.Collections.Generic;

public class Loot_dynamic
{
	public static Dictionary<uint, Loot_dynamic> mTemplateList = new Dictionary<uint, Loot_dynamic>();

	public uint id;

	public uint type;

	public uint eventId;

	public uint lootGroupId;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			Loot_dynamic loot_dynamic = new Loot_dynamic();
			int num = 0;
			uint.TryParse(array[num++], out loot_dynamic.id);
			uint.TryParse(array[num++], out loot_dynamic.type);
			uint.TryParse(array[num++], out loot_dynamic.eventId);
			uint.TryParse(array[num++], out loot_dynamic.lootGroupId);
			mTemplateList[loot_dynamic.id] = loot_dynamic;
		}
	}

	public static string GetTableName()
	{
		return "loot_dynamic";
	}
}
