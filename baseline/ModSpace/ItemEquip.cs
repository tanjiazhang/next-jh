using System.Collections.Generic;

namespace ModSpace;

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

	public static Dictionary<long, ItemEquip> mTemplateList = new Dictionary<long, ItemEquip>();

	public long equipId;

	public int partTypeId;

	public int subTypeId;

	public string dummyPoint;

	public int weiliMin;

	public int weiliMax;

	public int buffgroupid;

	public int attachment;

	public int baoshicount;

	public int tenacity = 300;

	public int sharp = 20;

	public int durability = 20;

	public string paihangShowCondition;

	public static bool IsModReserve(long id)
	{
		return id >= 10000000;
	}

	public static void LoadCSV(int modId, string[] array)
	{
		if (array.Length != 0)
		{
			ItemEquip itemEquip = new ItemEquip();
			int num = 0;
			long.TryParse(array[num++], out itemEquip.equipId);
			int.TryParse(array[num++], out itemEquip.partTypeId);
			int.TryParse(array[num++], out itemEquip.subTypeId);
			itemEquip.dummyPoint = array[num++];
			int.TryParse(array[num++], out itemEquip.weiliMin);
			int.TryParse(array[num++], out itemEquip.weiliMax);
			int.TryParse(array[num++], out itemEquip.buffgroupid);
			int.TryParse(array[num++], out itemEquip.attachment);
			int.TryParse(array[num++], out itemEquip.baoshicount);
			int.TryParse(array[num++], out itemEquip.tenacity);
			int.TryParse(array[num++], out itemEquip.sharp);
			int.TryParse(array[num++], out itemEquip.durability);
			if (ItemPrototype.GetItemPrototype(itemEquip.equipId) != null)
			{
				mTemplateList.Add(itemEquip.equipId, itemEquip);
			}
		}
	}

	public static void CreateFromCsvRow(string[] array)
	{
		LoadCSV(0, array);
	}

	public override long GetId()
	{
		return equipId;
	}

	public override string GetName()
	{
		return ItemPrototype.GetNameStr(equipId);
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
		return null;
	}

	public string ToStringDB()
	{
		return string.Join("#", equipId, partTypeId, subTypeId, dummyPoint, weiliMin, weiliMax, buffgroupid, attachment, baoshicount, tenacity, sharp, durability) + "#";
	}

	public static void ClearData()
	{
		mTemplateList.Clear();
	}

	public static EQUIP_SUBTYPE GetEquipSlotByPart(int part, int subpart)
	{
		switch ((EQUIP_PART)part)
		{
		case EQUIP_PART.EP_WEAPON:
			return (EQUIP_SUBTYPE)(0 + subpart);
		case EQUIP_PART.EP_ARMOR:
			switch ((ItemPrototype._SUB_CLASS_EQUIP)subpart)
			{
			case ItemPrototype._SUB_CLASS_EQUIP.SC_ARMOR:
				return EQUIP_SUBTYPE.ES_ARMOR_START;
			case ItemPrototype._SUB_CLASS_EQUIP.SC_SHOE:
				return EQUIP_SUBTYPE.ES_ARMOR_Shoe;
			case ItemPrototype._SUB_CLASS_EQUIP.SC_BELT:
				return EQUIP_SUBTYPE.ES_ARMOR_Belt;
			}
			break;
		case EQUIP_PART.EP_JEWELRY:
			switch ((ItemPrototype._SUB_CLASS_EQUIP)subpart)
			{
			case ItemPrototype._SUB_CLASS_EQUIP.SC_RING:
				return EQUIP_SUBTYPE.ES_SHOU_SHI_START;
			case ItemPrototype._SUB_CLASS_EQUIP.SC_NECKLACE:
				return EQUIP_SUBTYPE.ES_SHOU_SHI_Necklace;
			case ItemPrototype._SUB_CLASS_EQUIP.SC_PENDANT:
				return EQUIP_SUBTYPE.ES_SHOU_SHI_Pendant;
			case ItemPrototype._SUB_CLASS_EQUIP.SC_TRESURE:
				return EQUIP_SUBTYPE.ES_SHOU_SHI_Treasure;
			}
			break;
		}
		return EQUIP_SUBTYPE.ES_WEAPON_START;
	}

	public static void CreateItemEquipByItemProtottype(ItemPrototype item)
	{
		ItemEquip itemEquip = new ItemEquip();
		itemEquip.partTypeId = item.partType;
		itemEquip.equipId = item.itemId;
		itemEquip.subTypeId = (int)GetEquipSlotByPart(itemEquip.partTypeId, item.subType);
		mTemplateList.Add(itemEquip.equipId, itemEquip);
	}
}
