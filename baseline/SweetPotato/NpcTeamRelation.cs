using System.Collections.Generic;

namespace SweetPotato;

public class NpcTeamRelation
{
	public static List<NpcTeamRelation> mTemplateList = new List<NpcTeamRelation>();

	public int team1;

	public int team2;

	public int relation;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			NpcTeamRelation npcTeamRelation = new NpcTeamRelation();
			int num = 0;
			int.TryParse(array[num++], out npcTeamRelation.team1);
			int.TryParse(array[num++], out npcTeamRelation.team2);
			int.TryParse(array[num++], out npcTeamRelation.relation);
			mTemplateList.Add(npcTeamRelation);
		}
	}

	public static string GetTableName()
	{
		return "npc_team_relation";
	}
}
