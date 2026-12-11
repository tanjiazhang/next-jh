using System.Collections.Generic;

namespace SweetPotato;

public class NpcSpellDynamicGroup
{
	public static Dictionary<int, Dictionary<int, int>> mTemplateListDir = new Dictionary<int, Dictionary<int, int>>();

	public int id;

	public int menpaiId;

	public int liupai;

	public int groupId;

	public static string GetTableName()
	{
		return "npc_spell_dynamic_group";
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			NpcSpellDynamicGroup npcSpellDynamicGroup = new NpcSpellDynamicGroup();
			int num = 0;
			int.TryParse(array[num++], out npcSpellDynamicGroup.id);
			int.TryParse(array[num++], out npcSpellDynamicGroup.menpaiId);
			int.TryParse(array[num++], out npcSpellDynamicGroup.liupai);
			int.TryParse(array[num++], out npcSpellDynamicGroup.groupId);
			if (!mTemplateListDir.ContainsKey(npcSpellDynamicGroup.menpaiId))
			{
				mTemplateListDir.Add(npcSpellDynamicGroup.menpaiId, new Dictionary<int, int>());
			}
			if (!mTemplateListDir[npcSpellDynamicGroup.menpaiId].ContainsKey(npcSpellDynamicGroup.liupai))
			{
				mTemplateListDir[npcSpellDynamicGroup.menpaiId].Add(npcSpellDynamicGroup.liupai, npcSpellDynamicGroup.groupId);
			}
		}
	}

	public static int GetGroupId(int menpaiId, int liupaiId)
	{
		int result = 0;
		if (mTemplateListDir.ContainsKey(menpaiId) && mTemplateListDir[menpaiId].ContainsKey(liupaiId))
		{
			result = mTemplateListDir[menpaiId][liupaiId];
		}
		else if (mTemplateListDir.ContainsKey(menpaiId) && mTemplateListDir[menpaiId].ContainsKey(-1))
		{
			result = mTemplateListDir[menpaiId][-1];
		}
		return result;
	}
}
