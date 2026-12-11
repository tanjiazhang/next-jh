using System.Collections.Generic;
using SweetPotato;

public class DLCPrototype : UIItemData
{
	public enum DLCstate
	{
		locked,
		unlock
	}

	public static Dictionary<int, DLCPrototype> mTemplateList = new Dictionary<int, DLCPrototype>();

	public int id;

	public long name;

	public int price;

	public string pic;

	public long des;

	public string buyinfo;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			DLCPrototype dLCPrototype = new DLCPrototype();
			int num = 0;
			int.TryParse(array[num++], out dLCPrototype.id);
			long.TryParse(array[num++], out dLCPrototype.name);
			int.TryParse(array[num++], out dLCPrototype.price);
			dLCPrototype.pic = StringPool.InternZero(array[num++]);
			long.TryParse(array[num++], out dLCPrototype.des);
			dLCPrototype.buyinfo = StringPool.InternZero(array[num++]);
			mTemplateList.Add(dLCPrototype.id, dLCPrototype);
		}
	}

	public static string GetTableName()
	{
		return "dlcinfo";
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var result);
			if (mTemplateList.TryGetValue(result, out var value))
			{
				long.TryParse(array[num++], out value.name);
				long.TryParse(array[num++], out value.des);
			}
		}
	}
}
