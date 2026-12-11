using System.Collections.Generic;

namespace SweetPotato;

public class NpcSpellDynamicName
{
	public static Dictionary<int, NpcSpellDynamicName> mTemplateList = new Dictionary<int, NpcSpellDynamicName>();

	public static Dictionary<int, Dictionary<int, long>> mTemplateListDir = new Dictionary<int, Dictionary<int, long>>();

	public int id;

	public int menpai;

	public int spelltype;

	public static string GetTableName()
	{
		return "npc_spell_dynamic_name";
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length == 0)
		{
			return;
		}
		int num = 0;
		int.TryParse(array[num++], out var result);
		if (mTemplateList.TryGetValue(result, out var value))
		{
			long.TryParse(array[num++], out var result2);
			if (mTemplateListDir.ContainsKey(value.spelltype) && mTemplateListDir[value.spelltype].ContainsKey(value.menpai))
			{
				mTemplateListDir[value.spelltype][value.menpai] = result2;
			}
		}
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length == 0)
		{
			return;
		}
		NpcSpellDynamicName npcSpellDynamicName = new NpcSpellDynamicName();
		int num = 0;
		int.TryParse(array[num++], out npcSpellDynamicName.id);
		int.TryParse(array[num++], out npcSpellDynamicName.menpai);
		int.TryParse(array[num++], out npcSpellDynamicName.spelltype);
		long.TryParse(array[num++], out var result);
		mTemplateList.Add(npcSpellDynamicName.id, npcSpellDynamicName);
		if (!mTemplateListDir.ContainsKey(npcSpellDynamicName.spelltype))
		{
			mTemplateListDir.Add(npcSpellDynamicName.spelltype, new Dictionary<int, long>());
		}
		if (!mTemplateListDir[npcSpellDynamicName.spelltype].ContainsKey(npcSpellDynamicName.menpai))
		{
			mTemplateListDir[npcSpellDynamicName.spelltype].Add(npcSpellDynamicName.menpai, result);
			return;
		}
		if (Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("NpcSpellDynamicName,id:{0}数据 与 randomName:{1}有数据的重复冲突", npcSpellDynamicName.id, mTemplateListDir[npcSpellDynamicName.spelltype][npcSpellDynamicName.menpai]);
		}
		mTemplateListDir[npcSpellDynamicName.spelltype][npcSpellDynamicName.menpai] = result;
	}

	public static long GetSpellDynamicName(int spelltype, int menpai)
	{
		if (mTemplateListDir.ContainsKey(spelltype))
		{
			if (mTemplateListDir[spelltype].ContainsKey(menpai))
			{
				return mTemplateListDir[spelltype][menpai];
			}
			if (mTemplateListDir[spelltype].ContainsKey(-1))
			{
				return mTemplateListDir[spelltype][-1];
			}
		}
		return 0L;
	}
}
