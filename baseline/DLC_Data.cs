using System.Collections.Generic;

public class DLC_Data
{
	public int id;

	public int dlctype;

	public string dlcId;

	public long dlcName;

	public string sprite_bg;

	public string desc;

	public float price;

	public static Dictionary<int, DLC_Data> mTemplateList = new Dictionary<int, DLC_Data>();

	public static string GetTableName()
	{
		return "dlc_data";
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var result);
			if (mTemplateList.TryGetValue(result, out var value))
			{
				long.TryParse(array[num++], out value.dlcName);
			}
		}
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array != null)
		{
			DLC_Data dLC_Data = new DLC_Data();
			int num = 0;
			int.TryParse(array[num++], out dLC_Data.id);
			int.TryParse(array[num++], out dLC_Data.dlctype);
			dLC_Data.dlcId = array[num++];
			long.TryParse(array[num++], out dLC_Data.dlcName);
			dLC_Data.sprite_bg = array[num++];
			dLC_Data.desc = array[num++];
			if (num < array.Length)
			{
				dLC_Data.price = float.Parse(array[num++]);
			}
			mTemplateList[dLC_Data.id] = dLC_Data;
		}
	}
}
