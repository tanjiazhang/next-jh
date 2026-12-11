using System.Collections.Generic;

namespace SweetPotato;

public class DemolishObject
{
	public static Dictionary<int, DemolishObject> mTemplateList = new Dictionary<int, DemolishObject>();

	public static Dictionary<string, List<DemolishObject>> mTemplateBlockList = new Dictionary<string, List<DemolishObject>>();

	public int id;

	public string blockId;

	public string name;

	public string param;

	public int lootGroup;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			DemolishObject demolishObject = new DemolishObject();
			int num = 0;
			int.TryParse(array[num++], out demolishObject.id);
			demolishObject.blockId = StringPool.InternZero(array[num++]);
			demolishObject.name = StringPool.InternZero(array[num++]);
			demolishObject.param = StringPool.InternZero(array[num++]);
			int.TryParse(array[num++], out demolishObject.lootGroup);
			mTemplateList[demolishObject.id] = demolishObject;
			if (!mTemplateBlockList.ContainsKey(demolishObject.blockId))
			{
				mTemplateBlockList.Add(demolishObject.blockId, new List<DemolishObject>());
			}
			mTemplateBlockList[demolishObject.blockId].Add(demolishObject);
		}
	}

	public static string GetTableName()
	{
		return "demolishobjectnew";
	}
}
