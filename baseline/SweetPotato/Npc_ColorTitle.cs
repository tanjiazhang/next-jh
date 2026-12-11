using System.Collections.Generic;

namespace SweetPotato;

public class Npc_ColorTitle
{
	public long npcId;

	public long title;

	public string color;

	public static Dictionary<long, Npc_ColorTitle> mTemplateList = new Dictionary<long, Npc_ColorTitle>();

	public static string GetTableName()
	{
		return "color_title";
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var result);
			if (mTemplateList.TryGetValue(result, out var value))
			{
				long.TryParse(array[num++], out value.title);
			}
		}
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			Npc_ColorTitle npc_ColorTitle = new Npc_ColorTitle();
			int num = 0;
			long.TryParse(array[num++], out npc_ColorTitle.npcId);
			long.TryParse(array[num++], out npc_ColorTitle.title);
			npc_ColorTitle.color = StringPool.InternZero(array[num++]);
			mTemplateList.Add(npc_ColorTitle.npcId, npc_ColorTitle);
		}
	}

	public static Npc_ColorTitle GetTitle(long npcId)
	{
		if (mTemplateList.TryGetValue(npcId, out var value))
		{
			return value;
		}
		return null;
	}
}
