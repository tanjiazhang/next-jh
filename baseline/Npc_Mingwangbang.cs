using System.Collections.Generic;
using SweetPotato;

public class Npc_Mingwangbang : UIItemData
{
	public static Dictionary<long, Npc_Mingwangbang> mTemplateList = new Dictionary<long, Npc_Mingwangbang>();

	public static Dictionary<long, Npc_Mingwangbang> mTemplateList_Gz = new Dictionary<long, Npc_Mingwangbang>();

	public static Dictionary<long, Npc_Mingwangbang> mTemplateList_Hy = new Dictionary<long, Npc_Mingwangbang>();

	public int id;

	public long npcid;

	public int gender;

	public int chakanCostMoney;

	public string title;

	public int mingwang;

	public string precodition;

	public string finishcondition;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			Npc_Mingwangbang npc_Mingwangbang = new Npc_Mingwangbang();
			int num = 0;
			int.TryParse(array[num++], out npc_Mingwangbang.id);
			long.TryParse(array[num++], out npc_Mingwangbang.npcid);
			int.TryParse(array[num++], out npc_Mingwangbang.gender);
			int.TryParse(array[num++], out npc_Mingwangbang.chakanCostMoney);
			npc_Mingwangbang.title = StringPool.InternZero(array[num++]);
			int.TryParse(array[num++], out npc_Mingwangbang.mingwang);
			npc_Mingwangbang.precodition = StringPool.InternZero(array[num++]);
			npc_Mingwangbang.finishcondition = StringPool.InternZero(array[num++]);
			mTemplateList[npc_Mingwangbang.id] = npc_Mingwangbang;
			if (npc_Mingwangbang.gender == 1)
			{
				mTemplateList_Gz[npc_Mingwangbang.id] = npc_Mingwangbang;
			}
			else
			{
				mTemplateList_Hy[npc_Mingwangbang.id] = npc_Mingwangbang;
			}
		}
	}

	public static string GetTableName()
	{
		return "npc_mingwangbang";
	}

	public static Dictionary<long, Npc_Mingwangbang> GetDataByGender(bool isMale)
	{
		if (isMale)
		{
			return mTemplateList_Gz;
		}
		return mTemplateList_Hy;
	}
}
