using System.Collections.Generic;
using SweetPotato;

public class MenPaiEntrustPrototype
{
	public static Dictionary<int, MenPaiEntrustPrototype> mTemplateList = new Dictionary<int, MenPaiEntrustPrototype>();

	public static Dictionary<int, List<MenPaiEntrustPrototype>> groupDir = new Dictionary<int, List<MenPaiEntrustPrototype>>();

	public static List<long> menpaiEntrustList = new List<long>();

	public int id;

	public int group;

	public int entrust;

	public int pingfen;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			MenPaiEntrustPrototype menPaiEntrustPrototype = new MenPaiEntrustPrototype();
			int num = 0;
			int.TryParse(array[num++], out menPaiEntrustPrototype.id);
			int.TryParse(array[num++], out menPaiEntrustPrototype.group);
			int.TryParse(array[num++], out menPaiEntrustPrototype.entrust);
			int.TryParse(array[num++], out menPaiEntrustPrototype.pingfen);
			mTemplateList.Add(menPaiEntrustPrototype.id, menPaiEntrustPrototype);
			if (!groupDir.ContainsKey(menPaiEntrustPrototype.group))
			{
				groupDir.Add(menPaiEntrustPrototype.group, new List<MenPaiEntrustPrototype>());
			}
			groupDir[menPaiEntrustPrototype.group].Add(menPaiEntrustPrototype);
			menpaiEntrustList.Add(menPaiEntrustPrototype.entrust);
		}
	}

	public static bool CheckMenPaiEntrust(long id)
	{
		return menpaiEntrustList.Contains(id);
	}

	public static List<MenPaiEntrustPrototype> GetInfoListByType(MenPaiMenType type)
	{
		groupDir.TryGetValue((int)type, out var value);
		return value;
	}

	public static MenPaiEntrustPrototype GetInfoByID(int id)
	{
		if (mTemplateList.ContainsKey(id))
		{
			return mTemplateList[id];
		}
		return null;
	}

	public static string GetTableName()
	{
		return "menpaientrust";
	}
}
