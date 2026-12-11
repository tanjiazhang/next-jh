using System.Collections.Generic;
using SweetPotato;

public class Loot_items
{
	public static DataStructLoadFunc loadFunc = new DataStructLoadFunc(CreateFromCsvRow, preLoad);

	public static Dictionary<long, Loot_items> mTemplateList = new Dictionary<long, Loot_items>();

	public static Dictionary<long, List<Loot_items>> mTemplateGroupList = new Dictionary<long, List<Loot_items>>();

	public static Dictionary<long, Dictionary<sbyte, List<Loot_items>>> mTemplateListByGroupIdAndLevel = new Dictionary<long, Dictionary<sbyte, List<Loot_items>>>();

	public static int virtualLootItemsId = 900000000;

	public long id;

	public long groupId;

	public sbyte type;

	public sbyte grouplootcount;

	public long lootItemid;

	public short chance;

	public short countMin;

	public short countMax;

	public long conditionProtoId;

	public sbyte loottype;

	public sbyte maxLootCount;

	public sbyte flag;

	public sbyte lootlevel;

	public sbyte difficulty;

	public static DataMgr.ConditionCheck IsModReserve = (long id) => id >= 300000000;

	public static bool IsModGroupReserve(long id)
	{
		return id >= 300000;
	}

	public static void ClearModData()
	{
		DataMgr.ForeachClearDictionary(mTemplateList);
		DataMgr.ForeachClearDictionary(mTemplateGroupList);
	}

	public static void LoadCSV(int modId, string[] array)
	{
		if (array.Length != 0)
		{
			Loot_items loot_items = new Loot_items();
			int num = 0;
			long.TryParse(array[num++], out loot_items.id);
			long.TryParse(array[num++], out loot_items.groupId);
			sbyte.TryParse(array[num++], out loot_items.type);
			sbyte.TryParse(array[num++], out loot_items.grouplootcount);
			if (loot_items.grouplootcount <= 0)
			{
				loot_items.grouplootcount = 1;
			}
			long.TryParse(array[num++], out loot_items.lootItemid);
			DataMgr.ConditionMakeInt64(modId, ref loot_items.lootItemid, ItemPrototype.IsModReserve);
			short.TryParse(array[num++], out loot_items.chance);
			short.TryParse(array[num++], out loot_items.countMin);
			short.TryParse(array[num++], out loot_items.countMax);
			long.TryParse(array[num++], out loot_items.conditionProtoId);
			DataMgr.ConditionMakeInt64(modId, ref loot_items.conditionProtoId, ConditionPrototype.IsModReserve);
			sbyte.TryParse(array[num++], out loot_items.loottype);
			sbyte.TryParse(array[num++], out loot_items.maxLootCount);
			sbyte.TryParse(array[num++], out loot_items.flag);
			sbyte.TryParse(array[num++], out loot_items.lootlevel);
			sbyte.TryParse(array[num++], out loot_items.difficulty);
			if (IsModReserve(loot_items.id))
			{
				DataMgr.MakeInt64(modId, ref loot_items.id);
				DataMgr.MakeInt64(modId, ref loot_items.groupId);
			}
			mTemplateList[loot_items.id] = loot_items;
		}
	}

	public static void preLoad(int allCnt)
	{
		DataMgr.EnsureCapacityictionary(ref mTemplateList, allCnt);
	}

	public static void CreateFromCsvRow(string[] array)
	{
		LoadCSV(0, array);
	}

	public static Loot_items GetInfoById(long id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public static void RemoveVirutalLootItems(long id)
	{
		if (id >= 900000000 && mTemplateList.ContainsKey(id) && DataMgr.GetModId(id) == 0)
		{
			mTemplateList.Remove(id);
		}
	}

	public static List<Loot_items> GetInfoByGroupID(long groupId)
	{
		List<Loot_items> value = null;
		mTemplateGroupList.TryGetValue(groupId, out value);
		if (value == null)
		{
			value = new List<Loot_items>();
		}
		return value;
	}

	public static List<Loot_items> GetInfosByGroupIdAndLevel(long groupId, int level)
	{
		if (mTemplateListByGroupIdAndLevel.TryGetValue(groupId, out var value) && value.TryGetValue((sbyte)level, out var value2))
		{
			return value2;
		}
		return new List<Loot_items>();
	}

	public static string GetTableName()
	{
		return string.Format("{0}{1}", "loot_items", AppGame.Instance.IsXiaNeJianHu ? "_xianejianghu" : (AppGame.Instance.IsZhenShiJiangHu ? "_zhenshijianghu" : (AppGame.Instance.IsDangMoJiangHu ? "_dangmojianghu" : "")));
	}

	public static void CheckGroup()
	{
		mTemplateGroupList.Clear();
		mTemplateListByGroupIdAndLevel.Clear();
		List<long> list = new List<long>();
		foreach (KeyValuePair<long, Loot_items> mTemplate in mTemplateList)
		{
			if (mTemplate.Value.loottype == 0 && ItemPrototype.GetItemPrototype(mTemplate.Value.lootItemid) == null)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("Loot_items:{0}中lootItemid对应的物品在ItemPrototype表中不存在 ItemID:{1}", mTemplate.Value.id, mTemplate.Value.lootItemid);
				}
				list.Add(mTemplate.Key);
				continue;
			}
			List<Loot_items> value = null;
			if (!mTemplateGroupList.TryGetValue(mTemplate.Value.groupId, out value))
			{
				value = new List<Loot_items>();
				mTemplateGroupList[mTemplate.Value.groupId] = value;
			}
			if (mTemplate.Value.difficulty == 0 || (int)mTemplate.Value.difficulty <= (int)AppGame.Instance.m_GAME_DIFF)
			{
				value.Add(mTemplate.Value);
			}
			if (!mTemplateListByGroupIdAndLevel.ContainsKey(mTemplate.Value.groupId))
			{
				mTemplateListByGroupIdAndLevel[mTemplate.Value.groupId] = new Dictionary<sbyte, List<Loot_items>>();
			}
			if (!mTemplateListByGroupIdAndLevel[mTemplate.Value.groupId].ContainsKey(mTemplate.Value.lootlevel))
			{
				mTemplateListByGroupIdAndLevel[mTemplate.Value.groupId][mTemplate.Value.lootlevel] = new List<Loot_items>();
			}
			mTemplateListByGroupIdAndLevel[mTemplate.Value.groupId][mTemplate.Value.lootlevel].Add(mTemplate.Value);
		}
		foreach (long item in list)
		{
			mTemplateList.Remove(item);
		}
	}
}
