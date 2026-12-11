using System.Collections.Generic;

namespace SweetPotato;

public class NpcTeam
{
	public static List<NpcTeam> mTemplateList = new List<NpcTeam>();

	public int npcid;

	public int teamId;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			NpcTeam npcTeam = new NpcTeam();
			int num = 0;
			int.TryParse(array[num++], out npcTeam.npcid);
			int.TryParse(array[num++], out npcTeam.teamId);
			mTemplateList.Add(npcTeam);
		}
	}

	public static string GetTableName()
	{
		return "npc_team";
	}
}
