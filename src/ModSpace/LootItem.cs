using System.Collections.Generic;

namespace ModSpace;

public class LootItem : UIItemData
{
	public static Dictionary<long, LootItem> mTemplateList = new Dictionary<long, LootItem>();

	public static Dictionary<long, LootItemGroup> mTemplateGroupList = new Dictionary<long, LootItemGroup>();

	public static int virtualLootItemsId = 900000000;

	[MyReadOnly]
	[MyCustom(LocalStringType.modreflect_loot_id_name, LocalStringType.modreflect_loot_id_des, InputGroupType.None, "", false)]
	public long id;

	[MyReadOnly]
	[MyCustom(LocalStringType.modreflect_loot_group_name, LocalStringType.modreflect_loot_group_des, InputGroupType.None, "", false)]
	public long groupId;

	public sbyte type;

	public sbyte grouplootcount;

	[MyCustom(LocalStringType.modreflect_loot_item_name, LocalStringType.modreflect_loot_item_des, InputGroupType.ItemGroup, "", false)]
	public long lootItemid;

	[MyCustom(LocalStringType.modreflect_loot_cc_name, LocalStringType.modreflect_loot_cc_des, InputGroupType.None, "", false)]
	public int chance;

	[MyCustom(LocalStringType.modreflect_loot_min_name, LocalStringType.modreflect_loot_min_des, InputGroupType.None, "", false)]
	public int countMin;

	[MyCustom(LocalStringType.modreflect_loot_max_name, LocalStringType.modreflect_loot_max_des, InputGroupType.None, "", false)]
	public int countMax;

	public long conditionProtoId;

	public int loottype;

	[MyCustom(LocalStringType.modreflect_loot_count_name, LocalStringType.modreflect_loot_count_des, InputGroupType.None, "", false)]
	public int maxLootCount;

	[MyCustom(LocalStringType.modreflect_loot_flag_name, LocalStringType.modreflect_loot_flag_des, InputGroupType.None, "", false)]
	public int flag;

	public sbyte lootlevel;

	public sbyte difficulty;

	public static int ModReserveId = 0;

	public static int MaxGroupId = 300000;

	public static bool IsModReserve(long id)
	{
		return id >= 300000000;
	}

	public string ToStringDB()
	{
		return string.Join("#", id, groupId, type, grouplootcount, lootItemid, chance, countMin, countMax, conditionProtoId, loottype, maxLootCount, flag, lootlevel, difficulty, m_Name) + "#";
	}

	public static void LoadCSV(int modId, string[] array)
	{
		if (array.Length != 0)
		{
			LootItem lootItem = new LootItem();
			int num = 0;
			long.TryParse(array[num++], out lootItem.id);
			long.TryParse(array[num++], out lootItem.groupId);
			sbyte.TryParse(array[num++], out lootItem.type);
			sbyte.TryParse(array[num++], out lootItem.grouplootcount);
			if (lootItem.grouplootcount <= 0)
			{
				lootItem.grouplootcount = 1;
			}
			long.TryParse(array[num++], out lootItem.lootItemid);
			int.TryParse(array[num++], out lootItem.chance);
			int.TryParse(array[num++], out lootItem.countMin);
			int.TryParse(array[num++], out lootItem.countMax);
			long.TryParse(array[num++], out lootItem.conditionProtoId);
			int.TryParse(array[num++], out lootItem.loottype);
			int.TryParse(array[num++], out lootItem.maxLootCount);
			int.TryParse(array[num++], out lootItem.flag);
			sbyte.TryParse(array[num++], out lootItem.lootlevel);
			sbyte.TryParse(array[num++], out lootItem.difficulty);
			if (num < array.Length)
			{
				lootItem.m_Name = array[num++];
			}
			AddGroupProto(lootItem);
			mTemplateList.Add(lootItem.id, lootItem);
		}
	}

	public static void LoadFinishedTemplate()
	{
		MaxGroupId = ModReserveId / 1000;
	}

	public static void CreateFromCsvRow(string[] array)
	{
		LoadCSV(0, array);
	}

	private static int AddGroupProto(LootItem entry)
	{
		if (!mTemplateGroupList.TryGetValue(entry.groupId, out var value))
		{
			value = new LootItemGroup();
			value.groupId = entry.groupId;
			mTemplateGroupList.Add(entry.groupId, value);
		}
		value.list.Add(entry);
		return value.list.Count;
	}

	public static LootItem GetInfoById(long id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public static string GetTableName()
	{
		return "loot_items";
	}

	public static void CreatePrototypeGroup()
	{
		LootItem lootItem = new LootItem();
		lootItem.groupId = ++MaxGroupId;
		int num = AddGroupProto(lootItem);
		lootItem.id = num + lootItem.groupId * 1000;
		mTemplateList.Add(lootItem.id, lootItem);
	}

	public static void CreatePrototype(long groupId)
	{
		LootItem lootItem = new LootItem();
		lootItem.groupId = groupId;
		int num = AddGroupProto(lootItem);
		lootItem.id = num + lootItem.groupId * 1000;
		mTemplateList.Add(lootItem.id, lootItem);
	}

	public override long GetId()
	{
		return id;
	}

	public override string GetName()
	{
		if (string.IsNullOrEmpty(m_Name) && string.IsNullOrEmpty(ItemPrototype.GetNameStr(lootItemid)))
		{
			m_Name = string.Format(LocalString.modlootName, id % 1000);
		}
		return m_Name;
	}
}
