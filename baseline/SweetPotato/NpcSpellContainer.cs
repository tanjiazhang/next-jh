using System.Collections.Generic;

namespace SweetPotato;

public class NpcSpellContainer
{
	public static Dictionary<int, NpcSpellContainer> mTemplateList = new Dictionary<int, NpcSpellContainer>();

	public int id;

	public int[] spellIdList;

	public long name;

	public string icon;

	public long desc;

	public static NpcSpellContainer GetInfoById(int id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			NpcSpellContainer npcSpellContainer = new NpcSpellContainer();
			int num = 0;
			int.TryParse(array[num++], out npcSpellContainer.id);
			npcSpellContainer.spellIdList = Tools.SplitToIntArray(array[num++], '|');
			long.TryParse(array[num++], out npcSpellContainer.name);
			npcSpellContainer.icon = StringPool.InternZero(array[num++]);
			long.TryParse(array[num++], out npcSpellContainer.desc);
			mTemplateList[npcSpellContainer.id] = npcSpellContainer;
		}
	}

	public static string GetTableName()
	{
		return "npc_spell_container";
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
				long.TryParse(array[num++], out value.desc);
			}
		}
	}
}
