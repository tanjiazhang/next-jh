using System.Collections.Generic;

namespace SweetPotato;

public class NpcTeamInfo
{
	public static Dictionary<int, NpcTeamInfo> mTemplateList = new Dictionary<int, NpcTeamInfo>();

	public int teamid;

	public long name;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			NpcTeamInfo npcTeamInfo = new NpcTeamInfo();
			int num = 0;
			int.TryParse(array[num++], out npcTeamInfo.teamid);
			long.TryParse(array[num++], out npcTeamInfo.name);
			mTemplateList.Add(npcTeamInfo.teamid, npcTeamInfo);
		}
	}

	public static string GetTableName()
	{
		return "npc_team_info";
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
			}
		}
	}

	public static string GetNpcTeamName(int teamId)
	{
		if (mTemplateList.TryGetValue(teamId, out var value))
		{
			return Stringlang.GetStr(value.name);
		}
		return string.Empty;
	}
}
