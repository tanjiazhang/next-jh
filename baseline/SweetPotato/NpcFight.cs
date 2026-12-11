using System.Collections.Generic;

namespace SweetPotato;

public class NpcFight
{
	public class SpellNanDuData
	{
		public int nanDu;

		public long[] spellList;
	}

	public static Dictionary<long, NpcFight> mTemplateList = new Dictionary<long, NpcFight>();

	public long id;

	public float SightRangeFront;

	public float SightRangeBack;

	public float WarnRangeFront;

	public float CombatRange;

	public float DefenceRange;

	public float TrackRange;

	private long[] spellList;

	public List<SpellNanDuData> spellListNanduSpecial;

	private int fightScript;

	public List<KeyValuePair> fightScriptNanduSpecial;

	public int[] spellContainer;

	public string fightMusic;

	public sbyte characterlineFlag;

	public string[] randomMusic;

	public int ModId => DataMgr.GetModId(id);

	public static NpcFight GetNpcFight(long id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	private void ParseSpellNanDu(string target)
	{
		if (!Tools.IsStrAvailable(target))
		{
			return;
		}
		spellListNanduSpecial = new List<SpellNanDuData>();
		string[] array = target.Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('&');
			if (array2.Length != 2)
			{
				continue;
			}
			SpellNanDuData spellNanDuData = new SpellNanDuData();
			spellNanDuData.nanDu = int.Parse(array2[0]);
			spellNanDuData.spellList = Tools.SplitToInt64Array(array2[1], '|');
			if (spellNanDuData.spellList != null)
			{
				for (int j = 0; j < spellNanDuData.spellList.Length; j++)
				{
					DataMgr.ConditionMakeInt64(ModId, ref spellNanDuData.spellList[j], SpellPrototype.IsModReserve);
				}
			}
			spellListNanduSpecial.Add(spellNanDuData);
		}
	}

	public static void ClearModData()
	{
		DataMgr.ForeachClearDictionary(mTemplateList);
	}

	private void ParseScriptSpell(string target)
	{
		if (!Tools.IsStrAvailable(target))
		{
			return;
		}
		fightScriptNanduSpecial = new List<KeyValuePair>();
		string[] array = target.Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('&');
			if (array2.Length == 2)
			{
				KeyValuePair keyValuePair = new KeyValuePair();
				keyValuePair.key = int.Parse(array2[0]);
				keyValuePair.value = int.Parse(array2[1]);
				fightScriptNanduSpecial.Add(keyValuePair);
			}
		}
	}

	public static long[] GetSpellList(NpcFight npcFight)
	{
		if (npcFight.spellListNanduSpecial != null)
		{
			for (int i = 0; i < npcFight.spellListNanduSpecial.Count; i++)
			{
				if (AppGame.Instance.m_GAME_DIFF == (GameSaving.GAME_DIFF)npcFight.spellListNanduSpecial[i].nanDu)
				{
					return npcFight.spellListNanduSpecial[i].spellList;
				}
			}
		}
		return npcFight.spellList;
	}

	public static long GetFightScript(NpcFight npcFight)
	{
		long num = 0L;
		if (npcFight.fightScriptNanduSpecial != null)
		{
			foreach (KeyValuePair item in npcFight.fightScriptNanduSpecial)
			{
				if (AppGame.Instance.m_GAME_DIFF == (GameSaving.GAME_DIFF)item.key)
				{
					num = item.value;
					break;
				}
			}
		}
		if (num == 0L)
		{
			num = npcFight.fightScript;
		}
		DataMgr.ConditionMakeInt64(npcFight.ModId, ref num, ClientScriptsDef.IsModReserve);
		return num;
	}

	public static List<long> GetNpcSpell(NpcFight npcFight, SpellType spellType)
	{
		List<long> list = new List<long>();
		long[] array = GetSpellList(npcFight);
		if (array != null)
		{
			foreach (long item in array)
			{
				SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(item);
				if (spellProtype != null && spellProtype.spellType == (int)spellType)
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	public static void LoadCSV(int modId, string[] array)
	{
		if (array.Length == 0)
		{
			return;
		}
		NpcFight npcFight = new NpcFight();
		int num = 0;
		long.TryParse(array[num++], out npcFight.id);
		float.TryParse(array[num++], out npcFight.SightRangeFront);
		float.TryParse(array[num++], out npcFight.SightRangeBack);
		float.TryParse(array[num++], out npcFight.WarnRangeFront);
		float.TryParse(array[num++], out npcFight.CombatRange);
		float.TryParse(array[num++], out npcFight.DefenceRange);
		float.TryParse(array[num++], out npcFight.TrackRange);
		npcFight.spellList = Tools.SplitToInt64Array(array[num++], '|');
		if (npcFight.spellList != null)
		{
			for (int i = 0; i < npcFight.spellList.Length; i++)
			{
				DataMgr.ConditionMakeInt64(modId, ref npcFight.spellList[i], SpellPrototype.IsModReserve);
			}
		}
		npcFight.ParseSpellNanDu(array[num++]);
		int.TryParse(array[num++], out npcFight.fightScript);
		npcFight.ParseScriptSpell(array[num++]);
		npcFight.spellContainer = Tools.SplitToIntArray(array[num++], '|');
		npcFight.fightMusic = StringPool.InternZero(array[num++]);
		string text = StringPool.InternZero(array[num++]);
		npcFight.characterlineFlag = 0;
		string[] array2 = text.Split("|");
		foreach (string s in array2)
		{
			sbyte result = 0;
			if (sbyte.TryParse(s, out result))
			{
				npcFight.characterlineFlag |= result;
			}
		}
		if (AppGame.Instance.stripCharacterLineData && npcFight.characterlineFlag != 0 && (npcFight.characterlineFlag & WorldManager.Instance.GetCharacterLine()) == 0)
		{
			return;
		}
		string[] array3 = StringPool.InternZero(array[num++]).Split('|');
		if (array3 != null && array3.Length != 0)
		{
			if (array3.Length > WorldManager.Instance.m_CharacterLine)
			{
				npcFight.randomMusic = array3[WorldManager.Instance.m_CharacterLine].Split('^');
			}
			else
			{
				npcFight.randomMusic = array3[0].Split('^');
			}
		}
		DataMgr.ConditionMakeInt64(modId, ref npcFight.id, NpcPrototype.IsModReserve);
		mTemplateList[npcFight.id] = npcFight;
	}

	public static void CreateFromCsvRow(string[] array)
	{
		LoadCSV(0, array);
	}

	public static void ClearData()
	{
		List<NpcFight> list = new List<NpcFight>();
		foreach (KeyValuePair<long, NpcFight> mTemplate in mTemplateList)
		{
			if (NpcPrototype.IsModReserve(mTemplate.Key))
			{
				list.Add(mTemplate.Value);
			}
		}
		mTemplateList.Clear();
		foreach (NpcFight item in list)
		{
			mTemplateList.Add(item.id, item);
		}
	}

	public static string GetTableName()
	{
		return string.Format("{0}{1}", "npc_fight", AppGame.Instance.IsDangMoJiangHu ? "_dangmojianghu" : "");
	}
}
