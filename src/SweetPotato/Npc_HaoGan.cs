using System.Collections.Generic;

namespace SweetPotato;

public class Npc_HaoGan
{
	public static Dictionary<long, Npc_HaoGan> mTemplateList = new Dictionary<long, Npc_HaoGan>();

	public int id;

	public long npcid;

	public string condition;

	public int haogan;

	public long dialog;

	public static Npc_HaoGan GetInfoById(int npcid)
	{
		if (mTemplateList.TryGetValue(npcid, out var value))
		{
			return value;
		}
		return null;
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			Npc_HaoGan npc_HaoGan = new Npc_HaoGan();
			int num = 0;
			int.TryParse(array[num++], out npc_HaoGan.id);
			long.TryParse(array[num++], out npc_HaoGan.npcid);
			npc_HaoGan.condition = array[num++];
			int.TryParse(array[num++], out npc_HaoGan.haogan);
			long.TryParse(array[num++], out npc_HaoGan.dialog);
			mTemplateList[npc_HaoGan.id] = npc_HaoGan;
		}
	}

	public static string GetTableName()
	{
		return "npc_haogan";
	}
}
