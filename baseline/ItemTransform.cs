using System.Collections.Generic;

public class ItemTransform
{
	public int id;

	public long itemid;

	public bool isdlc;

	public long condition;

	public string unlockcondition;

	public int piece;

	public int hideOnMobile;

	public static Dictionary<long, ItemTransform> mTemplateList = new Dictionary<long, ItemTransform>();

	public static Dictionary<int, ItemTransform> List = new Dictionary<int, ItemTransform>();

	public static string GetTableName()
	{
		return "item_transform";
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var result);
			if (List.TryGetValue(result, out var value))
			{
				long.TryParse(array[num++], out value.condition);
			}
		}
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			ItemTransform itemTransform = new ItemTransform();
			int num = 0;
			itemTransform.id = int.Parse(array[num++]);
			itemTransform.itemid = long.Parse(array[num++]);
			itemTransform.isdlc = int.Parse(array[num++]) != 0;
			long.TryParse(array[num++], out itemTransform.condition);
			itemTransform.unlockcondition = array[num++];
			itemTransform.piece = int.Parse(array[num++]);
			itemTransform.hideOnMobile = int.Parse(array[num++]);
			if (!AppGame.Instance.m_MobileTest || itemTransform.hideOnMobile == 0)
			{
				mTemplateList[itemTransform.itemid] = itemTransform;
				List[itemTransform.id] = itemTransform;
			}
		}
	}

	public static ItemTransform Get(long itemid)
	{
		if (mTemplateList.ContainsKey(itemid))
		{
			return mTemplateList[itemid];
		}
		return null;
	}
}
