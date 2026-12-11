using System.Collections.Generic;

public class AuctionItemPrototype
{
	public static Dictionary<int, AuctionItemPrototype> mTemplateDict = new Dictionary<int, AuctionItemPrototype>();

	public static Dictionary<long, AuctionItemPrototype> itemDict = new Dictionary<long, AuctionItemPrototype>();

	public static Dictionary<int, List<AuctionItemPrototype>> gradeDict = new Dictionary<int, List<AuctionItemPrototype>>();

	public int id;

	public long itemId;

	public int auctionGrade;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			AuctionItemPrototype auctionItemPrototype = new AuctionItemPrototype();
			int num = 0;
			int.TryParse(array[num++], out auctionItemPrototype.id);
			long.TryParse(array[num++], out auctionItemPrototype.itemId);
			int.TryParse(array[num++], out auctionItemPrototype.auctionGrade);
			if (!gradeDict.ContainsKey(auctionItemPrototype.auctionGrade))
			{
				gradeDict[auctionItemPrototype.auctionGrade] = new List<AuctionItemPrototype>();
			}
			gradeDict[auctionItemPrototype.auctionGrade].Add(auctionItemPrototype);
			itemDict[auctionItemPrototype.itemId] = auctionItemPrototype;
			mTemplateDict[auctionItemPrototype.id] = auctionItemPrototype;
		}
	}

	public static string GetTableName()
	{
		return "auction_item";
	}

	public static AuctionItemPrototype GetAuctionItem(int id)
	{
		AuctionItemPrototype value = null;
		if (!mTemplateDict.TryGetValue(id, out value) && Debuger.EnableLog)
		{
			Debuger.LogError($"拍卖表没有配置{id}");
		}
		return value;
	}

	public static AuctionItemPrototype GetAuctionItemByItemId(long itemId)
	{
		AuctionItemPrototype value = null;
		if (!itemDict.TryGetValue(itemId, out value) && Debuger.EnableLog)
		{
			Debuger.LogError($"{itemId}不在拍卖池中");
		}
		return value;
	}

	public static List<long> GetItemIdsByGrade(int auctionGrade)
	{
		List<long> list = new List<long>();
		if (gradeDict.ContainsKey(auctionGrade))
		{
			foreach (AuctionItemPrototype item in gradeDict[auctionGrade])
			{
				list.Add(item.itemId);
			}
		}
		return list;
	}
}
