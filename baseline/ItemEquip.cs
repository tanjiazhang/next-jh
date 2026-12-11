using System.Collections.Generic;
using SweetPotato;

public class ItemEquip : UIItemData
{
	public enum EQUIP_PART
	{
		EP_NONE,
		EP_WEAPON,
		EP_ARMOR,
		EP_JEWELRY,
		EP_SPECIAL,
		EP_MA,
		EP_CHENGHAO,
		EP_SHIZHUANG,
		EP_COUNT
	}

	public enum EQUIP_SUBTYPE
	{
		ES_NONE = -1,
		ES_WEAPON_START = 0,
		ES_JIAN = 0,
		ES_DAO = 1,
		ES_QIANG_GUN = 2,
		ES_BO_JI = 3,
		ES_AN_QI = 5,
		ES_YIN_LV = 6,
		ES_WEAPON_COUNT = 7,
		ES_ARMOR_START = 20,
		ES_ARMOR_Armor = 20,
		ES_ARMOR_Belt = 21,
		ES_ARMOR_Shoe = 22,
		ES_ARMOR_COUNT = 23,
		ES_SHOU_SHI_START = 40,
		ES_SHOU_SHI_Ring = 40,
		ES_SHOU_SHI_Necklace = 41,
		ES_SHOU_SHI_Pendant = 42,
		ES_SHOU_SHI_Treasure = 43,
		ES_SHOU_SHI_COUNT = 44,
		ES_SPECIAL_COUNT = 45,
		ES_MA = 80,
		ES_MA_COUNT = 81,
		ES_CHENGHAO = 90,
		ES_CHENGHAO_COUNT = 91,
		ES_SHIZHUANG = 100,
		ES_SHIZHUANG_COUNT = 101
	}

	public enum Miscvalue1Type
	{

	}

	public enum Miscvalue2Type
	{

	}

	public enum Miscvalue3Type
	{

	}

	public static Dictionary<long, ItemEquip> mTemplateList = new Dictionary<long, ItemEquip>();

	public long equipId;

	public int partTypeId;

	public uint subTypeId;

	public string dummyPoint;

	public int weiliMin;

	public int weiliMax;

	public int buffgroupid;

	public int attachment;

	public int baoshicount;

	public int tenacity;

	public int sharp;

	public int durability;

	public string paihangShowCondition;

	public static void LoadCSV(int modId, string[] array)
	{
		if (array.Length != 0)
		{
			ItemEquip itemEquip = new ItemEquip();
			int num = 0;
			long.TryParse(array[num++], out itemEquip.equipId);
			int.TryParse(array[num++], out itemEquip.partTypeId);
			uint.TryParse(array[num++], out itemEquip.subTypeId);
			itemEquip.dummyPoint = StringPool.InternZero(array[num++]);
			int.TryParse(array[num++], out itemEquip.weiliMin);
			int.TryParse(array[num++], out itemEquip.weiliMax);
			int.TryParse(array[num++], out itemEquip.buffgroupid);
			int.TryParse(array[num++], out itemEquip.attachment);
			int.TryParse(array[num++], out itemEquip.baoshicount);
			int.TryParse(array[num++], out itemEquip.tenacity);
			int.TryParse(array[num++], out itemEquip.sharp);
			int.TryParse(array[num++], out itemEquip.durability);
			DataMgr.ConditionMakeInt64(modId, ref itemEquip.equipId, ItemPrototype.IsModReserve);
			mTemplateList.Add(itemEquip.equipId, itemEquip);
			CheckConfigError(itemEquip);
		}
	}

	public static void CreateFromCsvRow(string[] array)
	{
		LoadCSV(0, array);
	}

	public static string GetTableName()
	{
		return "item_equip";
	}

	public static ItemEquip GetEntry(long itemId)
	{
		ItemEquip value = null;
		if (mTemplateList.TryGetValue(itemId, out value))
		{
			return value;
		}
		DebugManager.ExDebugLogErrorFormat("itemEquip中没有id为{0}的数据", itemId);
		return null;
	}

	public static string GetParttypeName(int parttypeId)
	{
		return Stringlang.GetStr(parttypeId + 400000);
	}

	public static string GetSubtypeName(int subtypeId)
	{
		return Stringlang.GetStr(subtypeId + 400021);
	}

	private static void CheckConfigError(ItemEquip _DataInfo)
	{
		if (ItemPrototype.GetItemPrototype(_DataInfo.equipId) == null)
		{
			DebugManager.ExDebugLogFormat("ItemEquip，itemPrototype == null，id:{0}", _DataInfo.equipId);
		}
	}

	public static void ClearModData()
	{
		DataMgr.ForeachClearDictionary(mTemplateList);
	}
}
