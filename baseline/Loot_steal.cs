using System.Collections.Generic;

public class Loot_steal
{
	public static Dictionary<uint, Loot_steal> mTemplateList = new Dictionary<uint, Loot_steal>();

	public uint id;

	public uint groupId;

	public uint itemid;

	public uint chance;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			Loot_steal loot_steal = new Loot_steal();
			int num = 0;
			uint.TryParse(array[num++], out loot_steal.id);
			uint.TryParse(array[num++], out loot_steal.groupId);
			uint.TryParse(array[num++], out loot_steal.itemid);
			uint.TryParse(array[num++], out loot_steal.chance);
			mTemplateList[loot_steal.id] = loot_steal;
		}
	}

	public static string GetTableName()
	{
		return "loot_steal";
	}
}
