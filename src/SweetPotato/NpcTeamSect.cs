using System.Collections.Generic;

namespace SweetPotato;

public class NpcTeamSect
{
	public static Dictionary<int, NpcTeamSect> mTemplateList = new Dictionary<int, NpcTeamSect>();

	public int sectid;

	public int teamId;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			NpcTeamSect npcTeamSect = new NpcTeamSect();
			int num = 0;
			int.TryParse(array[num++], out npcTeamSect.sectid);
			int.TryParse(array[num++], out npcTeamSect.teamId);
			mTemplateList.Add(npcTeamSect.sectid, npcTeamSect);
		}
	}

	public static string GetTableName()
	{
		return "npc_team_sect";
	}
}
