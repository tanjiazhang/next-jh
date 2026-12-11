using System.Collections.Generic;

namespace ModSpace;

public class ShopProto : UIItemData
{
	public static Dictionary<long, ShopProto> mTemplateList = new Dictionary<long, ShopProto>();

	public static Dictionary<long, ShopProtoGroup> mTemplateGroupList = new Dictionary<long, ShopProtoGroup>();

	[MyReadOnly]
	[MyCustom(LocalStringType.modreflect_shop_id_name, LocalStringType.modreflect_shop_id_des, InputGroupType.None, "", false)]
	public long id;

	[MyReadOnly]
	[MyCustom(LocalStringType.modreflect_shop_group_name, LocalStringType.modreflect_shop_group_des, InputGroupType.None, "", false)]
	public long groupId;

	[MyCustom(LocalStringType.modreflect_shop_itemid_id, LocalStringType.modreflect_shop_itemid_des, InputGroupType.ItemGroup, "", false)]
	public long itemid;

	[MyCustom(LocalStringType.modreflect_shop_itemcount_name, LocalStringType.modreflect_shop_itemcount_des, InputGroupType.None, "", false)]
	public int itemcount;

	[MyCustom(LocalStringType.modreflect_shop_refreshtime_name, LocalStringType.modreflect_shop_refreshtime_des, InputGroupType.None, "", false)]
	public int refreshtime;

	public string condition;

	[MyDataPanel]
	[MyCustom(LocalStringType.modreflect_shop_condition_name, LocalStringType.None, InputGroupType.None, "", false)]
	public ModConditionGroups conditionList = new ModConditionGroups();

	public int costItem;

	public int costItemCount;

	[MyCustom(LocalStringType.modreflect_shop_costmoney_name, LocalStringType.None, InputGroupType.None, "", false)]
	public int costMoney;

	public int type;

	public int level;

	public int moneyType;

	public int isQuota;

	public static int ModReserveId = 0;

	public static int MaxGroupId = 300000;

	public static bool IsModReserve(long id)
	{
		return id >= 300000000;
	}

	public static void LoadCSV(int modId, string[] array)
	{
		if (array.Length != 0)
		{
			ShopProto shopProto = new ShopProto();
			int num = 0;
			long.TryParse(array[num++], out shopProto.id);
			long.TryParse(array[num++], out shopProto.itemid);
			int.TryParse(array[num++], out shopProto.itemcount);
			long.TryParse(array[num++], out shopProto.groupId);
			int.TryParse(array[num++], out shopProto.refreshtime);
			shopProto.conditionList.ParseCondition(array[num++]);
			int.TryParse(array[num++], out shopProto.costItem);
			int.TryParse(array[num++], out shopProto.costItemCount);
			int.TryParse(array[num++], out shopProto.costMoney);
			int.TryParse(array[num++], out shopProto.type);
			int.TryParse(array[num++], out shopProto.level);
			int.TryParse(array[num++], out shopProto.moneyType);
			int.TryParse(array[num++], out shopProto.isQuota);
			if (num < array.Length)
			{
				shopProto.m_Name = array[num++];
			}
			mTemplateList.Add(shopProto.id, shopProto);
			AddGroupProto(shopProto);
		}
	}

	public static void LoadFinishedTemplate()
	{
		MaxGroupId = ModReserveId / 1000;
	}

	private static int AddGroupProto(ShopProto entry)
	{
		if (!mTemplateGroupList.TryGetValue(entry.groupId, out var value))
		{
			value = new ShopProtoGroup();
			value.groupId = entry.groupId;
			mTemplateGroupList.Add(entry.groupId, value);
		}
		value.list.Add(entry);
		return value.list.Count;
	}

	public static void CreatePrototypeGroup()
	{
		ShopProto shopProto = new ShopProto();
		shopProto.groupId = ++MaxGroupId;
		int num = AddGroupProto(shopProto);
		shopProto.id = num + shopProto.groupId * 1000;
		mTemplateList.Add(shopProto.id, shopProto);
	}

	public static void CreatePrototype(long groupId)
	{
		ShopProto shopProto = new ShopProto();
		shopProto.groupId = groupId;
		int num = AddGroupProto(shopProto);
		shopProto.id = num + shopProto.groupId * 1000;
		mTemplateList.Add(shopProto.id, shopProto);
	}

	public static void CreateFromCsvRow(string[] array)
	{
		LoadCSV(0, array);
	}

	public static ShopProto GetInfoById(long id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public static ShopProto GetInfoByItemId(long itemId)
	{
		ShopProto result = null;
		foreach (KeyValuePair<long, ShopProto> mTemplate in mTemplateList)
		{
			if (mTemplate.Value != null && mTemplate.Value.itemid == itemId)
			{
				result = mTemplate.Value;
				break;
			}
		}
		return result;
	}

	public static string GetTableName()
	{
		return "shop";
	}

	public override long GetId()
	{
		return id;
	}

	public override string GetName()
	{
		if (string.IsNullOrEmpty(m_Name))
		{
			if (itemid == 0L)
			{
				m_Name = "出售";
			}
			else
			{
				m_Name = ItemPrototype.GetNameStr(itemid);
			}
		}
		return m_Name;
	}

	public string ToStringDB()
	{
		return string.Join("#", id, itemid, itemcount, groupId, refreshtime, conditionList.ToStringDB(), costItem, costItemCount, costMoney, type, level, moneyType, isQuota, m_Name) + "#";
	}
}
