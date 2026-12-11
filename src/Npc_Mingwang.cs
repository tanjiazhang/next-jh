using System.Collections.Generic;
using SweetPotato;

public class Npc_Mingwang : UIItemData
{
	public static Dictionary<int, Npc_Mingwang> mTemplateList = new Dictionary<int, Npc_Mingwang>();

	public int id;

	public int type;

	public int misvalue1;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			Npc_Mingwang npc_Mingwang = new Npc_Mingwang();
			int num = 0;
			int.TryParse(array[num++], out npc_Mingwang.id);
			int.TryParse(array[num++], out npc_Mingwang.type);
			int.TryParse(array[num++], out npc_Mingwang.misvalue1);
			mTemplateList[npc_Mingwang.id] = npc_Mingwang;
		}
	}

	public static string GetTableName()
	{
		return "npc_mingwang";
	}
}
