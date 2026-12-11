using System.Collections.Generic;
using System.Linq;

namespace ModSpace;

public class NpcFight : UIItemData
{
	public class SpellNanDuData
	{
		public int nanDu;

		public int[] spellList;
	}

	public static Dictionary<long, NpcFight> mTemplateList = new Dictionary<long, NpcFight>();

	public long id;

	public float SightRangeFront = 5.5f;

	public float SightRangeBack = 3f;

	public float WarnRangeFront = 10f;

	public float CombatRange = 1.2f;

	public float DefenceRange = 19f;

	public float TrackRange = 18f;

	[MyCustom(LocalStringType.modreflect_npcf_sp_name, LocalStringType.modreflect_npcf_sp_des, InputGroupType.None, "", false)]
	public List<SpellProtoId> spellList = new List<SpellProtoId>();

	public List<SpellNanDuData> spellListNanduSpecial;

	[MyCustom(LocalStringType.modreflect_npcf_f_name, LocalStringType.modreflect_npcf_f_des, InputGroupType.None, "", false)]
	public int fightScript = 10010;

	public List<KeyValuePair> fightScriptNanduSpecial;

	public List<int> spellContainer = new List<int> { 3 };

	public string fightMusic;

	public sbyte characterlineFlag;

	public string[] randomMusic;

	public override long GetId()
	{
		return id;
	}

	public override string GetName()
	{
		return "NpcFight";
	}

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
			if (array2.Length == 2)
			{
				SpellNanDuData spellNanDuData = new SpellNanDuData();
				spellNanDuData.nanDu = int.Parse(array2[0]);
				spellNanDuData.spellList = Tools.SplitToIntArray(array2[1], '|');
				spellListNanduSpecial.Add(spellNanDuData);
			}
		}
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
				keyValuePair.key = (AttriType)int.Parse(array2[0]);
				keyValuePair.value = int.Parse(array2[1]);
				keyValuePair.type = KeyValuePairType.固定值;
				if (keyValuePair.key > AttriType.ATTRI_PCT_START)
				{
					keyValuePair.key -= 1000;
					keyValuePair.type = KeyValuePairType.比例值;
				}
				fightScriptNanduSpecial.Add(keyValuePair);
			}
		}
	}

	public static bool IsModReserve(long id)
	{
		return id >= 1000000;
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
		int[] array2 = Tools.SplitToIntArray(array[num++], '|');
		if (array2 != null && array2.Length != 0)
		{
			int[] array3 = array2;
			foreach (int num2 in array3)
			{
				SpellProtoId spellProtoId = new SpellProtoId();
				spellProtoId.spellId = num2;
				npcFight.spellList.Add(spellProtoId);
			}
		}
		npcFight.ParseSpellNanDu(array[num++]);
		int.TryParse(array[num++], out npcFight.fightScript);
		npcFight.ParseScriptSpell(array[num++]);
		int[] array4 = Tools.SplitToIntArray(array[num++], '|');
		if (array4 != null)
		{
			npcFight.spellContainer = array4.ToList();
		}
		npcFight.fightMusic = array[num++];
		string obj = array[num++];
		npcFight.characterlineFlag = 0;
		string[] array5 = obj.Split("|");
		foreach (string s in array5)
		{
			sbyte result = 0;
			if (sbyte.TryParse(s, out result))
			{
				npcFight.characterlineFlag |= result;
			}
		}
		string[] array6 = array[num++].Split('|');
		if (array6 != null && array6.Length != 0)
		{
			npcFight.randomMusic = array6[0].Split('^');
		}
		mTemplateList[npcFight.id] = npcFight;
	}

	public static void CreateFromCsvRow(string[] array)
	{
		LoadCSV(0, array);
	}

	public static void CreateNpcFight(long npcId)
	{
		if (!mTemplateList.TryGetValue(npcId, out var _))
		{
			NpcFight npcFight = new NpcFight();
			npcFight.id = npcId;
			mTemplateList.Add(npcId, npcFight);
		}
	}

	public static string GetTableName()
	{
		return "npc_fight";
	}

	public static void CreateByNpcPrototytpe(NpcPrototype npc)
	{
		npc.npcFight.id = npc.id;
		mTemplateList.Add(npc.npcFight.id, npc.npcFight);
	}

	public static void ClearData()
	{
		mTemplateList.Clear();
	}

	public string ToStringDB()
	{
		SightRangeFront = 5.5f;
		SightRangeBack = 3f;
		WarnRangeFront = 10f;
		CombatRange = 1.2f;
		DefenceRange = 19f;
		TrackRange = 18f;
		string text = "";
		List<long> list = new List<long>();
		foreach (SpellProtoId spell in spellList)
		{
			list.Add(spell.spellId);
		}
		text = string.Join("|", list.ToArray());
		spellContainer.Clear();
		NpcPrototype infoById = NpcPrototype.GetInfoById(id);
		if (infoById != null)
		{
			ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(infoById.itemEquipId.itemWeaponId);
			if (itemPrototype != null)
			{
				switch ((ItemPrototype._SUB_CLASS_WEAPON)itemPrototype.subType)
				{
				case ItemPrototype._SUB_CLASS_WEAPON.SC_WEAPON_SWORD:
					spellContainer.Add(1);
					break;
				case ItemPrototype._SUB_CLASS_WEAPON.SC_WEAPON_DAO:
					spellContainer.Add(2);
					break;
				case ItemPrototype._SUB_CLASS_WEAPON.SC_WEAPON_QIANG:
					spellContainer.Add(4);
					break;
				case ItemPrototype._SUB_CLASS_WEAPON.SC_WEAPON_QUAN:
					spellContainer.Add(3);
					break;
				default:
					spellContainer.Add(3);
					break;
				}
			}
		}
		if (spellContainer.Count == 0)
		{
			spellContainer.Add(3);
		}
		return string.Join("#", id, SightRangeFront, SightRangeBack, WarnRangeFront, CombatRange, DefenceRange, TrackRange, text, "", fightScript, "", spellContainer[0], fightMusic, "", "") + "#";
	}
}
