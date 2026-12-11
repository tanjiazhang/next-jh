using System.Collections.Generic;
using SweetPotato;

public class ItemShenBing : UIItemData
{
	public static Dictionary<int, ItemShenBing> mTemplateList = new Dictionary<int, ItemShenBing>();

	public static Dictionary<long, ItemShenBing> equipIdShenBingDir = new Dictionary<long, ItemShenBing>();

	public static Dictionary<int, Dictionary<int, ItemShenBing>> m_ShenBinDir = new Dictionary<int, Dictionary<int, ItemShenBing>>();

	public int id;

	public int equipId;

	public string showCond;

	public int ownerGuid;

	public int ownerSpawnPointId;

	public int rank;

	public int type;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			ItemShenBing itemShenBing = new ItemShenBing();
			int num = 0;
			int.TryParse(array[num++], out itemShenBing.id);
			int.TryParse(array[num++], out itemShenBing.equipId);
			itemShenBing.showCond = StringPool.InternZero(array[num++]);
			int.TryParse(array[num++], out itemShenBing.ownerGuid);
			int.TryParse(array[num++], out itemShenBing.ownerSpawnPointId);
			int.TryParse(array[num++], out itemShenBing.rank);
			int.TryParse(array[num++], out itemShenBing.type);
			mTemplateList.Add(itemShenBing.equipId, itemShenBing);
			equipIdShenBingDir.Add(itemShenBing.equipId, itemShenBing);
			if (!m_ShenBinDir.ContainsKey(itemShenBing.type))
			{
				m_ShenBinDir.Add(itemShenBing.type, new Dictionary<int, ItemShenBing>());
			}
			m_ShenBinDir[itemShenBing.type].Add(itemShenBing.rank, itemShenBing);
		}
	}

	public static ItemShenBing GetInfo(int itemId)
	{
		ItemShenBing value = null;
		if (mTemplateList.TryGetValue(itemId, out value))
		{
			return value;
		}
		return null;
	}

	public static ItemShenBing GetInfoByEquipId(long equipId)
	{
		ItemShenBing value = null;
		if (equipIdShenBingDir.TryGetValue(equipId, out value))
		{
			return value;
		}
		return null;
	}

	public static string GetTableName()
	{
		return "item_shenbing";
	}
}
