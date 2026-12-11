using System.Collections.Generic;
using System.Linq;
using SweetPotato;

public class EntrustPrototype
{
	public long id;

	public long eventId;

	public int eventGroupId;

	public int weight;

	public static Dictionary<long, EntrustPrototype> mTemplateList = new Dictionary<long, EntrustPrototype>();

	public static Dictionary<long, List<EntrustPrototype>> mTemplateListByGroupId = new Dictionary<long, List<EntrustPrototype>>();

	public static DataMgr.ConditionCheck IsModReserve = (long id) => true;

	private static Dictionary<long, int> dicWeight = new Dictionary<long, int>();

	private static List<long> randomIds = new List<long>();

	public static void CreateFromCsvRow(string[] array)
	{
		if (array != null)
		{
			EntrustPrototype entrustPrototype = new EntrustPrototype();
			int num = 0;
			long.TryParse(array[num++], out entrustPrototype.id);
			long.TryParse(array[num++], out entrustPrototype.eventId);
			int.TryParse(array[num++], out entrustPrototype.eventGroupId);
			int.TryParse(array[num++], out entrustPrototype.weight);
			mTemplateList[entrustPrototype.id] = entrustPrototype;
			if (!mTemplateListByGroupId.ContainsKey(entrustPrototype.eventGroupId))
			{
				mTemplateListByGroupId[entrustPrototype.eventGroupId] = new List<EntrustPrototype>();
			}
			mTemplateListByGroupId[entrustPrototype.eventGroupId].Add(entrustPrototype);
		}
	}

	public static string GetTableName()
	{
		return "entrust_prototype";
	}

	public static List<EntrustPrototype> GetByGroupId(int groupId)
	{
		List<EntrustPrototype> value = new List<EntrustPrototype>();
		if (mTemplateListByGroupId.TryGetValue(groupId, out value))
		{
			return value;
		}
		return null;
	}

	public static List<long> GetRandomEventIdListByGroupId(NpcEntity npcEntity, int randomCount, int gmModValue = 0)
	{
		int jingjieGangLevel = npcEntity.jingjieGangLevel;
		if (mTemplateListByGroupId.ContainsKey(jingjieGangLevel))
		{
			dicWeight.Clear();
			randomIds.Clear();
			foreach (EntrustPrototype item in mTemplateListByGroupId[jingjieGangLevel])
			{
				EntrustEventPrototype infoById = EntrustEventPrototype.GetInfoById(item.eventId);
				if (infoById == null)
				{
					continue;
				}
				if (infoById.type == 3)
				{
					switch ((EntrustEventPrototype.RandomNpcEventType)infoById.eventType)
					{
					case EntrustEventPrototype.RandomNpcEventType.EET_RandomNpcGrowVirtualEventAddAttriNoLimit:
					{
						if (npcEntity == null || npcEntity.m_AttriManager == null)
						{
							continue;
						}
						int pingJingValue2 = infoById.pingJingValue;
						if (npcEntity.m_AttriManager.GetFirstPingJingAttri(pingJingValue2, gmModValue) == -1)
						{
							continue;
						}
						break;
					}
					case EntrustEventPrototype.RandomNpcEventType.EET_RandomNpcGrowVirtualEventAddAttriNoLimit_JingJie:
					{
						if (npcEntity == null || npcEntity.m_AttriManager == null || npcEntity.jingjieGangLevel >= 13)
						{
							continue;
						}
						int pingJingValue = infoById.pingJingValue;
						if (!Tools.JINGJIE_GRADE.Contains(pingJingValue))
						{
							continue;
						}
						int jingjieGangLevel2 = npcEntity.jingjieGangLevel;
						if (npcEntity.m_AttriManager.GetAttriResult(AttriType.XiuWei) + gmModValue != AttriManager.rdmNpcJingjieXiuWeiLimit[jingjieGangLevel2 + 1] || jingjieGangLevel2 + 1 != pingJingValue)
						{
							continue;
						}
						break;
					}
					}
				}
				dicWeight.Add(item.eventId, item.weight);
			}
			return Tools.RandomMuti(dicWeight, randomCount, randomIds);
		}
		return null;
	}
}
