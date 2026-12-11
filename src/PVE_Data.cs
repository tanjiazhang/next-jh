using System.Collections.Generic;
using SweetPotato;

public class PVE_Data : UIItemData
{
	public int id;

	public long placeName;

	public string placeIcon;

	public long desc;

	public float myPosX;

	public float myPosY;

	public float myPosZ;

	public float myPosW;

	public float enermyPosX;

	public float enermyPosY;

	public float enermyPosZ;

	public float enermyPosW;

	public float battlePosX;

	public float battlePosY;

	public float battlePosZ;

	public static Dictionary<int, PVE_Data> mTemplateList = new Dictionary<int, PVE_Data>();

	public static string GetTableName()
	{
		return "pve_data";
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var result);
			if (mTemplateList.TryGetValue(result, out var value))
			{
				long.TryParse(array[num++], out value.placeName);
				long.TryParse(array[num++], out value.desc);
			}
		}
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array != null)
		{
			PVE_Data pVE_Data = new PVE_Data();
			int num = 0;
			pVE_Data.id = int.Parse(array[num++]);
			long.TryParse(array[num++], out pVE_Data.placeName);
			pVE_Data.placeIcon = array[num++];
			long.TryParse(array[num++], out pVE_Data.desc);
			float.TryParse(array[num++], out pVE_Data.myPosX);
			float.TryParse(array[num++], out pVE_Data.myPosY);
			float.TryParse(array[num++], out pVE_Data.myPosZ);
			float.TryParse(array[num++], out pVE_Data.myPosW);
			float.TryParse(array[num++], out pVE_Data.enermyPosX);
			float.TryParse(array[num++], out pVE_Data.enermyPosY);
			float.TryParse(array[num++], out pVE_Data.enermyPosZ);
			float.TryParse(array[num++], out pVE_Data.enermyPosW);
			float.TryParse(array[num++], out pVE_Data.battlePosX);
			float.TryParse(array[num++], out pVE_Data.battlePosY);
			float.TryParse(array[num++], out pVE_Data.battlePosZ);
			mTemplateList[pVE_Data.id] = pVE_Data;
		}
	}

	public static List<PVE_Data> GetData()
	{
		List<PVE_Data> list = new List<PVE_Data>();
		foreach (KeyValuePair<int, PVE_Data> mTemplate in mTemplateList)
		{
			list.Add(mTemplate.Value);
		}
		return list;
	}
}
