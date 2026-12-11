using System.Collections.Generic;

namespace SweetPotato;

public class NpcChongWuPrototype
{
	public static Dictionary<int, NpcChongWuPrototype> mTemplateList = new Dictionary<int, NpcChongWuPrototype>();

	private static Dictionary<long, NpcChongWuPrototype> mTemplateListByNpcId = new Dictionary<long, NpcChongWuPrototype>();

	private static Dictionary<int, List<NpcChongWuPrototype>> mTemplateListByChongWuType = new Dictionary<int, List<NpcChongWuPrototype>>();

	private static Dictionary<int, Dictionary<int, List<NpcChongWuPrototype>>> mTemplateListByChongWuTypeAndSubType = new Dictionary<int, Dictionary<int, List<NpcChongWuPrototype>>>();

	public int id;

	public int npcId;

	public int chongWuType;

	public int chongWuSubType;

	public int spellId;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			NpcChongWuPrototype npcChongWuPrototype = new NpcChongWuPrototype();
			int num = 0;
			int.TryParse(array[num++], out npcChongWuPrototype.id);
			int.TryParse(array[num++], out npcChongWuPrototype.npcId);
			int.TryParse(array[num++], out npcChongWuPrototype.chongWuType);
			int.TryParse(array[num++], out npcChongWuPrototype.chongWuSubType);
			int.TryParse(array[num++], out npcChongWuPrototype.spellId);
			mTemplateList[npcChongWuPrototype.id] = npcChongWuPrototype;
			mTemplateListByNpcId[npcChongWuPrototype.npcId] = npcChongWuPrototype;
			if (!mTemplateListByChongWuType.ContainsKey(npcChongWuPrototype.chongWuType))
			{
				mTemplateListByChongWuType[npcChongWuPrototype.chongWuType] = new List<NpcChongWuPrototype>();
			}
			mTemplateListByChongWuType[npcChongWuPrototype.chongWuType].Add(npcChongWuPrototype);
			if (!mTemplateListByChongWuTypeAndSubType.ContainsKey(npcChongWuPrototype.chongWuType))
			{
				mTemplateListByChongWuTypeAndSubType[npcChongWuPrototype.chongWuType] = new Dictionary<int, List<NpcChongWuPrototype>>();
			}
			if (!mTemplateListByChongWuTypeAndSubType[npcChongWuPrototype.chongWuType].ContainsKey(npcChongWuPrototype.chongWuSubType))
			{
				mTemplateListByChongWuTypeAndSubType[npcChongWuPrototype.chongWuType][npcChongWuPrototype.chongWuSubType] = new List<NpcChongWuPrototype>();
			}
			mTemplateListByChongWuTypeAndSubType[npcChongWuPrototype.chongWuType][npcChongWuPrototype.chongWuSubType].Add(npcChongWuPrototype);
		}
	}

	public static string GetTableName()
	{
		return "npc_chongwu";
	}

	public static NpcChongWuPrototype GetByNpcId(long npcId)
	{
		mTemplateListByNpcId.TryGetValue(npcId, out var value);
		return value;
	}
}
