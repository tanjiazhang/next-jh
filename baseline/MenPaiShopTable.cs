using System;
using System.Collections.Generic;

public class MenPaiShopTable : IEquatable<MenPaiShopTable>
{
	public int id;

	public int menPaiId;

	public int duiHuanZuId;

	public int shopId;

	public static Dictionary<int, Dictionary<int, MenPaiShopTable>> MMenPaiShopDic = new Dictionary<int, Dictionary<int, MenPaiShopTable>>();

	public static string GetTableName()
	{
		return "menpaishop";
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as MenPaiShopTable);
	}

	public bool Equals(MenPaiShopTable other)
	{
		if (other != null)
		{
			return id == other.id;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(id);
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			MenPaiShopTable menPaiShopTable = new MenPaiShopTable();
			int num = 0;
			int.TryParse(array[num++], out menPaiShopTable.id);
			int.TryParse(array[num++], out menPaiShopTable.menPaiId);
			int.TryParse(array[num++], out menPaiShopTable.duiHuanZuId);
			int.TryParse(array[num++], out menPaiShopTable.shopId);
			if (!MMenPaiShopDic.TryGetValue(menPaiShopTable.menPaiId, out var value))
			{
				value = new Dictionary<int, MenPaiShopTable>();
				MMenPaiShopDic[menPaiShopTable.menPaiId] = value;
			}
			value[menPaiShopTable.duiHuanZuId] = menPaiShopTable;
		}
	}
}
