using System.Collections.Generic;

public class DaTingItems
{
	public static Dictionary<int, DaTingItems> mTemplateList = new Dictionary<int, DaTingItems>();

	public int id;

	public int itemId;

	private int costMoney;

	public int npcId;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			DaTingItems daTingItems = new DaTingItems();
			int num = 0;
			int.TryParse(array[num++], out daTingItems.id);
			int.TryParse(array[num++], out daTingItems.itemId);
			int.TryParse(array[num++], out daTingItems.costMoney);
			int.TryParse(array[num++], out daTingItems.npcId);
			mTemplateList[daTingItems.id] = daTingItems;
		}
	}

	public static string GetTableName()
	{
		return "dating_items";
	}

	public static DaTingItems GetById(int id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public static int GetCostMoney(int id)
	{
		int result = 0;
		DaTingItems byId = GetById(id);
		if (byId != null)
		{
			ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(byId.itemId);
			if (itemPrototype != null)
			{
				float gouMaiFactor = ItemPrototype.GetGouMaiFactor(byId.itemId);
				float daTingFactor = ItemPrototype.GetDaTingFactor(byId.itemId);
				result = (int)((float)(int)((float)(itemPrototype.cost * 2) + (float)itemPrototype.cost * gouMaiFactor) * daTingFactor);
			}
		}
		return result;
	}
}
