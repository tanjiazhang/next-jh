using System;
using System.Collections.Generic;
using System.Reflection;

namespace ModSpace;

public class ItemPrototype : UIItemData
{
	public enum _CLASS
	{
		[MyEnum(LocalStringType.modreflect_class_0, 1)]
		C_EQUIP = 1,
		[MyEnum(LocalStringType.modreflect_class_1, 2)]
		C_QUEST,
		[MyEnum(LocalStringType.modreflect_class_2, 3)]
		C_MATERIAL,
		[MyEnum(LocalStringType.modreflect_class_3, 4)]
		C_USEABLE,
		C_Card,
		C_Other,
		Count
	}

	public enum _SUB_CLASS_EQUIP
	{
		[MyEnum(LocalStringType.modreflect_subclasse_0, 1)]
		SC_WEAPON = 1,
		[MyEnum(LocalStringType.modreflect_subclasse_1, 2)]
		SC_ARMOR,
		[MyEnum(LocalStringType.modreflect_subclasse_2, 3)]
		SC_SHOE,
		[MyEnum(LocalStringType.modreflect_subclasse_3, 4)]
		SC_BELT,
		[MyEnum(LocalStringType.modreflect_subclasse_4, 5)]
		SC_RING,
		[MyEnum(LocalStringType.modreflect_subclasse_5, 6)]
		SC_NECKLACE,
		[MyEnum(LocalStringType.modreflect_subclasse_6, 7)]
		SC_PENDANT,
		[MyEnum(LocalStringType.modreflect_subclasse_7, 8)]
		SC_TRESURE,
		SC_MA,
		SC_CHENGHAO,
		SC_SHIZHUANG,
		SC_EQUIP_END
	}

	public enum _SUB_CLASS_QUEST
	{
		[MyEnum(LocalStringType.modreflect_subclassq_0, 1)]
		SC_MAIN_QUEST = 1,
		SC_MINOR_QUEST,
		SC_GANG_QUEST,
		SC_QIYU,
		SC_SPECIAL,
		SC_SHOW,
		SC_ACTION,
		SC_MENPAISHENFEN,
		SC_QUEST_END
	}

	public enum _SUB_CLASS_MATERIAL
	{
		[MyEnum(LocalStringType.modreflect_subclassm_0, 1)]
		SC_MATERIAL_NORMAL = 1,
		[MyEnum(LocalStringType.modreflect_subclassm_1, 2)]
		SC_MATERIAL_ORE,
		[MyEnum(LocalStringType.modreflect_subclassm_2, 3)]
		SC_MATERIAL_HERB,
		SC_MATERIAL_BAITS,
		SC_MATERIAL_SEEDS,
		SC_SPECIAL_VALUE,
		SC_SPECIAL_ENTRY,
		SC_SPECIAL_DOUBLE,
		SC_SPECIAL_NOCOST,
		SC_SPECIAL_QUALITY,
		SC_JINGMAI_FREE,
		SC_JINGMAI_EXTRA,
		SC_SPECIAL_ADDWORD,
		SC_SPECIAL_ATTRIVALUE,
		SC_QINGGONG_UPGRADE,
		SC_MIJI_UPGRADE,
		SC_TGT_CGL,
		SC_MIJINODEWordEntry_DAO_JU,
		SC_MIJINODEWordEntry_DAN_YAO,
		SC_MIJINODEWordEntry_MI_JUAN,
		SC_MATERIAL_MIFA,
		SC_WEISHI,
		SC_CHONGWOSKILL,
		SC_CHUILIAN,
		SC_MATERIAL_END
	}

	public enum _SUB_CLASS_USE_ITEM
	{
		SC_NORMAL = 1,
		SC_CAST_SPELL,
		SC_PROP_PRESENT,
		[MyEnum(LocalStringType.modreflect_subclassui_0, 4)]
		SC_PROP_FOOD,
		[MyEnum(LocalStringType.modreflect_subclassui_1, 5)]
		SC_PROP_EXLIXR,
		[MyEnum(LocalStringType.modreflect_subclassui_2, 6)]
		SC_PROP_WINE,
		[MyEnum(LocalStringType.modreflect_subclassui_3, 7)]
		SC_PROP_PEIFANG,
		[MyEnum(LocalStringType.modreflect_subclassui_4, 8)]
		SC_PROP_JIYISHU,
		SC_PROP_POSION,
		SC_PROP_ROD,
		SC_PROP_ANQI,
		SC_PROP_LOOT,
		SC_PROP_UNKOWNORE,
		SC_PROP_UNKOWNHERB,
		[MyEnum(LocalStringType.modreflect_subclassui_5, 15)]
		SC_PROP_MIJI,
		[MyEnum(LocalStringType.modreflect_subclassui_6, 16)]
		SC_PROP_BOOKTOEAT,
		SC_PROP_MISHUMIFASHU,
		SC_PROP_USEMATERIAL,
		SC_PROP_TIANGONGTU,
		[MyEnum(LocalStringType.modreflect_subclassui_7, 20)]
		SC_PROP_LearnHuTiJueJi,
		SC_PROP_MiJiDianXianShi,
		SC_PROP_CARDSKILL,
		SC_PROP_USEANDCREATE,
		SC_PROP_ADDPLAYERDEAD,
		SC_PROP_JINGJIEDAN,
		SC_PROP_DRAW,
		SC_PROP_BUFFITEM,
		SC_PROP_BOXMAP,
		SC_PROP_29,
		SC_PROP_REPEATABLE_BOXMAP,
		SC_PROP_END
	}

	public enum TAOLU_TYPE
	{
		TAOLU_NULL = -1,
		[MyEnum(LocalStringType.modreflect_tt_0, 0)]
		TAOLU_JIAN = 0,
		[MyEnum(LocalStringType.modreflect_tt_1, 1)]
		TAOLU_DAO = 1,
		[MyEnum(LocalStringType.modreflect_tt_2, 2)]
		TAOLU_QIANG = 2,
		[MyEnum(LocalStringType.modreflect_tt_3, 3)]
		TAOLU_QUAN = 3,
		[MyEnum(LocalStringType.modreflect_tt_4, 5)]
		TAOLU_ANQI = 5,
		[MyEnum(LocalStringType.modreflect_tt_5, 4)]
		TAOLU_TONGYONG = 4,
		TAOLU_COUNT = 5
	}

	public enum _SUB_CLASS_WEAPON
	{
		[MyEnum(LocalStringType.modreflect_scw_0, 0)]
		SC_WEAPON_SWORD = 0,
		[MyEnum(LocalStringType.modreflect_scw_1, 1)]
		SC_WEAPON_DAO = 1,
		[MyEnum(LocalStringType.modreflect_scw_2, 2)]
		SC_WEAPON_QIANG = 2,
		[MyEnum(LocalStringType.modreflect_scw_3, 3)]
		SC_WEAPON_QUAN = 3,
		[MyEnum(LocalStringType.modreflect_scw_4, 5)]
		SC_WEAPON_ANQI = 5
	}

	public enum _SUB_CLASS
	{
		SC_SPELL_SFX = 1,
		SC_Sword_SFX,
		SC_Knife_SFX,
		SC_Spear_SFX,
		SC_Fist_SFX
	}

	public enum ITEM_QUALITY
	{
		[MyEnum(LocalStringType.modreflect_iq_0, 1)]
		ITEM_QUALITY_1 = 1,
		[MyEnum(LocalStringType.modreflect_iq_1, 2)]
		ITEM_QUALITY_2,
		[MyEnum(LocalStringType.modreflect_iq_2, 3)]
		ITEM_QUALITY_3,
		[MyEnum(LocalStringType.modreflect_iq_3, 4)]
		ITEM_QUALITY_4,
		[MyEnum(LocalStringType.modreflect_iq_4, 5)]
		ITEM_QUALITY_5,
		[MyEnum(LocalStringType.modreflect_iq_5, 6)]
		ITEM_QUALITY_6,
		[MyEnum(LocalStringType.modreflect_iq_6, 7)]
		ITEM_QUALITY_7
	}

	public enum ITEM_LEVEL
	{
		[MyEnum(LocalStringType.modreflect_il_0, 1)]
		ITEM_LEVEL_1 = 1,
		[MyEnum(LocalStringType.modreflect_il_1, 2)]
		ITEM_LEVEL_2,
		[MyEnum(LocalStringType.modreflect_il_2, 3)]
		ITEM_LEVEL_3,
		[MyEnum(LocalStringType.modreflect_il_3, 4)]
		ITEM_LEVEL_4,
		[MyEnum(LocalStringType.modreflect_il_4, 5)]
		ITEM_LEVEL_5,
		[MyEnum(LocalStringType.modreflect_il_5, 6)]
		ITEM_LEVEL_6,
		[MyEnum(LocalStringType.modreflect_il_6, 7)]
		ITEM_LEVEL_7
	}

	public enum Miscvalue3Type
	{
		ZhuangBeiShaiXuan1 = 1,
		ZhuangBeiShaiXuan2,
		JingMaiXuHao,
		WuZangXuHao,
		JingMaiWuZangDianWei,
		MiJiMouYiXi,
		MiJiID,
		MiJiJuTiJiNengID,
		LianZhaoTaoLuTypeID,
		LianZhaoMouDianID,
		HeChengLeiXingYong
	}

	public struct AppearanceData
	{
		public int ShenFenXianId;

		public uint ModelId;
	}

	public enum KeyValuePairType
	{
		[MyEnum(LocalStringType.modreflect_kvpt_0_name, 0)]
		固定值,
		[MyEnum(LocalStringType.modreflect_kvpt_1_name, 1)]
		比例值
	}

	public class MiscEffectAttri
	{
		[MyCustom(LocalStringType.modreflect_mea_type_name, LocalStringType.None, InputGroupType.None, "", false)]
		public AttriType type;

		[MyCustom(LocalStringType.modreflect_mea_v_name, LocalStringType.None, InputGroupType.None, "", false)]
		public int v;

		[MyCustom(LocalStringType.modreflect_mea_kvpt_name, LocalStringType.None, InputGroupType.None, "", false)]
		public KeyValuePairType keyValuePairType;
	}

	public class TouluTypStruct
	{
		[MyCustom(LocalStringType.modreflect_tts_type_name, LocalStringType.None, InputGroupType.None, "", false)]
		public TAOLU_TYPE type;
	}

	public static Dictionary<long, ItemPrototype> mTemplateList = new Dictionary<long, ItemPrototype>();

	[MyCustom(LocalStringType.modreflect_item_id_name, LocalStringType.modreflect_item_id_des, InputGroupType.None, "", false)]
	public long itemId;

	[Name]
	[MyCustom(LocalStringType.modreflect_item_name_name, LocalStringType.None, InputGroupType.None, "", false)]
	public string itemName;

	[MyBranch("SetClassType")]
	[MyCustom(LocalStringType.modreflect_item_type_name, LocalStringType.None, InputGroupType.None, "", false)]
	public _CLASS type = _CLASS.C_EQUIP;

	[MyEnumCond("ShowSubEnumName")]
	[MyBranch("")]
	[MyCustom(LocalStringType.modreflect_item_subtype_name, LocalStringType.None, InputGroupType.None, "", false)]
	public int subType = 1;

	[MyCustom(LocalStringType.modreflect_item_weapon_name, LocalStringType.None, InputGroupType.None, "CheckSubClassWeaponShow", false)]
	public _SUB_CLASS_WEAPON weaponType;

	[MyCustom(LocalStringType.modreflect_item_use_name, LocalStringType.None, InputGroupType.None, "CheckShowAll", false)]
	public TAOLU_TYPE useConditionEnum = TAOLU_TYPE.TAOLU_TONGYONG;

	public int quality;

	[MyCustom(LocalStringType.modreflect_item_qua_name, LocalStringType.None, InputGroupType.None, "", false)]
	public ITEM_QUALITY _quality;

	public int levelPro;

	[MyCustom(LocalStringType.modreflect_item_lv_name, LocalStringType.None, InputGroupType.None, "", false)]
	public ITEM_LEVEL _levelPro;

	[MyCustom(LocalStringType.modreflect_item_cost_name, LocalStringType.None, InputGroupType.None, "", false)]
	public int cost;

	[MyIntRange(1, int.MaxValue)]
	[MyCustom(LocalStringType.modreflect_item_lap_name, LocalStringType.modreflect_item_lap_des, InputGroupType.None, "", false)]
	public int overlapMax = 99;

	public int usable;

	[MyCustom(LocalStringType.modreflect_item_sale_name, LocalStringType.None, InputGroupType.None, "CheckShowAll", false)]
	public bool sale;

	public int spellId;

	public long scriptId;

	[MyCustom(LocalStringType.modreflect_item_icon_name, LocalStringType.None, InputGroupType.None, "", true)]
	public string icon;

	public long nameId;

	public int useDesc;

	public long baseDesc;

	[MyStrInput]
	[MyCustom(LocalStringType.modreflect_item_des_name, LocalStringType.None, InputGroupType.None, "", false)]
	public string baseDescStr;

	public uint lootappearance = 3601u;

	public long attributeId;

	[MyCustom(LocalStringType.modreflect_item_att_name, LocalStringType.modreflect_item_att_des, InputGroupType.None, "CheckShowAll", false)]
	public Dictionary<AttriType, FormulaBaseAttri> attributes = new Dictionary<AttriType, FormulaBaseAttri>();

	public string miscvalue1;

	[MyCustom(LocalStringType.modreflect_item_miji_name, LocalStringType.modreflect_item_miji_des, InputGroupType.None, "CheckShowAll", false)]
	public List<MiJiPage> mijis = new List<MiJiPage>();

	public string miscvalue2;

	[MyCustom(LocalStringType.modreflect_item_mea_name, LocalStringType.modreflect_item_mea_des, InputGroupType.None, "CheckShowAll", false)]
	public List<MiscEffectAttri> _Misc2IntValue = new List<MiscEffectAttri>();

	[MyCustom(LocalStringType.modreflect_item_tts_name, LocalStringType.None, InputGroupType.None, "CheckShowAll", false)]
	public List<TouluTypStruct> _Misc2Toulu = new List<TouluTypStruct>();

	public string miscvalue3;

	[MyCustom(LocalStringType.modreflect_item_mea2_name, LocalStringType.modreflect_item_mea2_des, InputGroupType.None, "CheckShowAll", false)]
	public List<MiscEffectAttri> _Misc3IntValue = new List<MiscEffectAttri>();

	public string miscvalue4;

	public int weight;

	public int randomgroupid;

	public int randomattricount;

	[MyCustom(LocalStringType.modreflect_item_word_name, LocalStringType.modreflect_item_word_des, InputGroupType.WordEntryGroup, "CheckShowAll", false)]
	public int wordentrygroup;

	[MyIntRange(1, int.MaxValue)]
	[MyCustom(LocalStringType.modreflect_item_min_name, LocalStringType.modreflect_item_min_des, InputGroupType.None, "CheckShowAll", false)]
	public int wordentrycountMin;

	[MyIntRange(1, int.MaxValue)]
	[MyCustom(LocalStringType.modreflect_item_max_name, LocalStringType.modreflect_item_max_des, InputGroupType.None, "CheckShowAll", false)]
	public int wordentrycountMax;

	public string randomNpcGang;

	public int notShowTip;

	public string costItem;

	public string useCondition;

	public int useShowDialogId;

	public string mijiNodeWordEntryWash;

	public int m_MastBeDuoQu;

	public int randomCreateMaxCount;

	public string fabricationList;

	[MyStrInput]
	[MyCustom(LocalStringType.modreflect_item_source_name, LocalStringType.None, InputGroupType.None, "", false)]
	public string sourceDes;

	public int shangchengshow;

	public int partType;

	public sbyte characterlineFlag;

	public int hideHandbook;

	public int isExportMod;

	private List<AppearanceData> m_AppearanceDataList;

	public static int ModReserveId = 0;

	[MyCustom(LocalStringType.modreflect_item_asdata_name, LocalStringType.None, InputGroupType.None, "CheckShowAll", false)]
	public AssemblyData assemblyData = new AssemblyData();

	private bool isInit;

	public static bool IsModReserve(long id)
	{
		return id >= 10000000;
	}

	public void ParseNeedItems()
	{
		if (!isInit)
		{
			isInit = true;
			miscvalue4.Split('&');
		}
	}

	public override long GetId()
	{
		return itemId;
	}

	public override string GetName()
	{
		return itemName;
	}

	public override void SetName(string name)
	{
		itemName = name;
	}

	private int GetFirstTypeSubValue()
	{
		MemberInfo[] members = ShowSubEnumName().GetMembers();
		for (int i = 0; i < members.Length; i++)
		{
			MyEnumAttribute customAttribute = members[i].GetCustomAttribute<MyEnumAttribute>();
			if (customAttribute != null)
			{
				return customAttribute.Value;
			}
		}
		return -1;
	}

	public bool SetClassType()
	{
		int firstTypeSubValue = GetFirstTypeSubValue();
		if (firstTypeSubValue != -1)
		{
			subType = firstTypeSubValue;
		}
		if (type == _CLASS.C_EQUIP)
		{
			overlapMax = 1;
		}
		else
		{
			overlapMax = 99;
		}
		return true;
	}

	public bool CheckShowAll(FieldInfo fieldInfo)
	{
		if (fieldInfo.Name == "attributes")
		{
			return type == _CLASS.C_EQUIP;
		}
		if (fieldInfo.Name == "mijis")
		{
			if (type == _CLASS.C_USEABLE)
			{
				return subType == 15;
			}
			return false;
		}
		if ((fieldInfo.Name == "wordentrygroup" || fieldInfo.Name == "wordentrycountMin" || fieldInfo.Name == "wordentrycountMax") && (type == _CLASS.C_EQUIP || (type == _CLASS.C_MATERIAL && (subType == 2 || subType == 3))))
		{
			return true;
		}
		if ((fieldInfo.Name == "_Misc2IntValue" || fieldInfo.Name == "_Misc3IntValue") && type == _CLASS.C_USEABLE && (subType == 4 || subType == 5 || subType == 6 || subType == 8))
		{
			return true;
		}
		if (fieldInfo.Name == "_Misc2Toulu" && type == _CLASS.C_USEABLE && (subType == 15 || subType == 20))
		{
			return true;
		}
		if (fieldInfo.Name == "assemblyData" && type == _CLASS.C_USEABLE && subType == 7)
		{
			return true;
		}
		if (fieldInfo.Name == "useConditionEnum" && type == _CLASS.C_EQUIP && subType == 8)
		{
			return true;
		}
		return false;
	}

	public bool CheckSubClassWeaponShow(FieldInfo fieldInfo)
	{
		if (type == _CLASS.C_EQUIP)
		{
			return subType == 1;
		}
		return false;
	}

	public Type ShowSubEnumName()
	{
		if (type == _CLASS.C_EQUIP)
		{
			return typeof(_SUB_CLASS_EQUIP);
		}
		if (type == _CLASS.C_QUEST)
		{
			return typeof(_SUB_CLASS_QUEST);
		}
		if (type == _CLASS.C_MATERIAL)
		{
			return typeof(_SUB_CLASS_MATERIAL);
		}
		if (type == _CLASS.C_USEABLE)
		{
			return typeof(_SUB_CLASS_USE_ITEM);
		}
		if (type == _CLASS.C_USEABLE)
		{
			return typeof(_SUB_CLASS_USE_ITEM);
		}
		return typeof(_SUB_CLASS);
	}

	public static void CreatePrototype()
	{
		ItemPrototype itemPrototype = new ItemPrototype();
		itemPrototype.itemId = ++ModReserveId;
		itemPrototype.itemName = LocalString.moditemname;
		mTemplateList.Add(itemPrototype.itemId, itemPrototype);
	}

	public static void LoadCSV(int modId, string[] array)
	{
		if (array.Length == 0)
		{
			return;
		}
		ItemPrototype itemPrototype = new ItemPrototype();
		int num = 0;
		long.TryParse(array[num++], out itemPrototype.itemId);
		num++;
		Enum.TryParse<_CLASS>(array[num++], out itemPrototype.type);
		int.TryParse(array[num++], out itemPrototype.subType);
		int.TryParse(array[num++], out itemPrototype.quality);
		if (itemPrototype.quality >= 10 && itemPrototype.quality <= 16)
		{
			itemPrototype._quality = (ITEM_QUALITY)(itemPrototype.quality - 9);
		}
		int.TryParse(array[num++], out itemPrototype.levelPro);
		itemPrototype._levelPro = (ITEM_LEVEL)(itemPrototype.levelPro - 9);
		int.TryParse(array[num++], out itemPrototype.cost);
		int.TryParse(array[num++], out itemPrototype.overlapMax);
		int.TryParse(array[num++], out itemPrototype.usable);
		sbyte.TryParse(array[num++], out var result);
		itemPrototype.sale = result == 1;
		int.TryParse(array[num++], out itemPrototype.spellId);
		long.TryParse(array[num++], out itemPrototype.scriptId);
		itemPrototype.icon = array[num++];
		long.TryParse(array[num++], out itemPrototype.nameId);
		int.TryParse(array[num++], out itemPrototype.useDesc);
		long.TryParse(array[num++], out itemPrototype.baseDesc);
		string appearanceData = array[num++];
		itemPrototype.ParseAppearanceData(appearanceData);
		uint.TryParse(array[num++], out itemPrototype.lootappearance);
		itemPrototype.lootappearance = 3601u;
		long.TryParse(array[num++], out itemPrototype.attributeId);
		itemPrototype.miscvalue1 = array[num++];
		itemPrototype.miscvalue2 = array[num++];
		itemPrototype.miscvalue3 = array[num++];
		itemPrototype.miscvalue4 = array[num++];
		int.TryParse(array[num++], out itemPrototype.weight);
		int.TryParse(array[num++], out itemPrototype.randomgroupid);
		int.TryParse(array[num++], out itemPrototype.randomattricount);
		int.TryParse(array[num++], out itemPrototype.wordentrygroup);
		int.TryParse(array[num++], out itemPrototype.wordentrycountMin);
		int.TryParse(array[num++], out itemPrototype.wordentrycountMax);
		string text = array[num++];
		if (Tools.IsStrAvailable(text))
		{
			text.Split('&');
		}
		string text2 = array[num++];
		if (Tools.IsStrAvailable(text2))
		{
			text2.Split('&');
		}
		itemPrototype.randomNpcGang = array[num++];
		int.TryParse(array[num++], out itemPrototype.notShowTip);
		itemPrototype.costItem = array[num++];
		itemPrototype.useCondition = array[num++];
		string[] array2 = itemPrototype.useCondition.Split("|");
		if (array2.Length == 2)
		{
			itemPrototype.useConditionEnum = (TAOLU_TYPE)int.Parse(array2[1]);
		}
		int.TryParse(array[num++], out itemPrototype.useShowDialogId);
		num++;
		itemPrototype.mijiNodeWordEntryWash = array[num++];
		int.TryParse(array[num++], out itemPrototype.m_MastBeDuoQu);
		int.TryParse(array[num++], out itemPrototype.randomCreateMaxCount);
		itemPrototype.fabricationList = array[num++];
		itemPrototype.sourceDes = array[num++];
		int.TryParse(array[num++], out itemPrototype.shangchengshow);
		int.TryParse(array[num++], out itemPrototype.partType);
		string obj = array[num++];
		itemPrototype.characterlineFlag = 0;
		string[] array3 = obj.Split("|");
		foreach (string s in array3)
		{
			sbyte result2 = 0;
			if (sbyte.TryParse(s, out result2))
			{
				itemPrototype.characterlineFlag |= result2;
			}
		}
		int.TryParse(array[num++], out itemPrototype.isExportMod);
		itemPrototype.hideHandbook = 0;
		itemPrototype.ParseMisc();
		int.TryParse(array[num++], out itemPrototype.hideHandbook);
		if (modId > 0 || itemPrototype.isExportMod == 1)
		{
			mTemplateList[itemPrototype.itemId] = itemPrototype;
		}
		ModReserveId = Math.Max((int)itemPrototype.itemId, ModReserveId);
	}

	public void ParseMisc()
	{
		if (type == _CLASS.C_USEABLE && (subType == 4 || subType == 5 || subType == 6 || subType == 8))
		{
			string[] array = miscvalue2.Split('|');
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				int[] array3 = Tools.SplitToIntArray(array2[i], '&');
				if (array3 == null || array3.Length < 2)
				{
					continue;
				}
				MiscEffectAttri miscEffectAttri = new MiscEffectAttri();
				miscEffectAttri.type = (AttriType)array3[0];
				miscEffectAttri.v = array3[1];
				miscEffectAttri.keyValuePairType = KeyValuePairType.固定值;
				if (array3.Length >= 3)
				{
					if (array3[2] > 1)
					{
						array3[2] = 1;
					}
					KeyValuePairType keyValuePairType = (KeyValuePairType)array3[2];
					miscEffectAttri.keyValuePairType = keyValuePairType;
				}
				_Misc2IntValue.Add(miscEffectAttri);
			}
			array = miscvalue3.Split('|');
			if (array.Length >= 2)
			{
				int[] array4 = Tools.SplitToIntArray(array[1], '&');
				if (array4 != null && array4.Length >= 2)
				{
					MiscEffectAttri miscEffectAttri2 = new MiscEffectAttri();
					miscEffectAttri2.type = (AttriType)array4[0];
					miscEffectAttri2.v = array4[1];
					miscEffectAttri2.keyValuePairType = KeyValuePairType.固定值;
					if (array4.Length >= 3)
					{
						miscEffectAttri2.keyValuePairType = (KeyValuePairType)array4[2];
					}
					_Misc3IntValue.Add(miscEffectAttri2);
				}
			}
		}
		if (type != _CLASS.C_USEABLE || (subType != 15 && subType != 20))
		{
			return;
		}
		int[] array5 = Tools.SplitToIntArray(miscvalue2, '|', needCheckEmpty: false);
		if (array5 != null)
		{
			int[] array6 = array5;
			foreach (int num in array6)
			{
				TouluTypStruct touluTypStruct = new TouluTypStruct();
				touluTypStruct.type = (TAOLU_TYPE)num;
				_Misc2Toulu.Add(touluTypStruct);
			}
		}
	}

	public void ToStringDBMisc()
	{
		miscvalue2 = "";
		miscvalue3 = "";
		if (type == _CLASS.C_USEABLE && (subType == 4 || subType == 5 || subType == 6 || subType == 8))
		{
			List<string> list = new List<string>();
			foreach (MiscEffectAttri item in _Misc2IntValue)
			{
				if (item.v != 0)
				{
					list.Add(string.Join("&", (int)item.type, item.v, (int)item.keyValuePairType));
				}
			}
			miscvalue2 = string.Join("&", list);
			if (_Misc3IntValue.Count != 0)
			{
				MiscEffectAttri miscEffectAttri = _Misc3IntValue[0];
				if (miscEffectAttri.v != 0)
				{
					string arg = string.Join("&", (int)miscEffectAttri.type, miscEffectAttri.v, (int)miscEffectAttri.keyValuePairType);
					miscvalue3 = $"0|{arg}";
				}
			}
		}
		if (type != _CLASS.C_USEABLE || (subType != 15 && subType != 20))
		{
			return;
		}
		List<int> list2 = new List<int>();
		foreach (TouluTypStruct item2 in _Misc2Toulu)
		{
			list2.Add((int)item2.type);
		}
		miscvalue2 = string.Join("|", list2);
	}

	public void LoadFinished()
	{
		baseDescStr = Stringlang.GetStr(baseDesc);
		itemName = Stringlang.GetStr(nameId);
		attributes.Clear();
		if (FormulaBaseAttri.mTemplateGroupList.TryGetValue(itemId, out var value))
		{
			foreach (FormulaBaseAttri item in value)
			{
				if (!attributes.ContainsKey(item.attriType))
				{
					attributes.Add(item.attriType, item);
				}
			}
		}
		if (!MiJiPage.mTemplateGroupList.TryGetValue(itemId, out var value2))
		{
			return;
		}
		foreach (MiJiPage item2 in value2)
		{
			mijis.Add(item2);
		}
	}

	public string ToStringDB()
	{
		Stringlang.PushStringLang(baseDescStr, ref baseDesc);
		Stringlang.PushStringLang(itemName, ref nameId);
		quality = (int)(_quality + 9);
		levelPro = (int)(_levelPro + 9);
		attributeId = itemId;
		ToStringDBMisc();
		if (type == _CLASS.C_EQUIP)
		{
			partType = 0;
			switch (subType)
			{
			case 1:
				partType = 1;
				break;
			case 2:
			case 3:
			case 4:
				partType = 2;
				break;
			case 5:
			case 6:
			case 7:
			case 8:
				partType = 3;
				break;
			}
		}
		else
		{
			partType = 0;
		}
		if (type == _CLASS.C_USEABLE && subType == 15)
		{
			miscvalue1 = itemId.ToString();
			MiJiPage.CreateByItemPrototytpe(this);
		}
		string text = "";
		lootappearance = 0u;
		if (type == _CLASS.C_EQUIP)
		{
			switch ((_SUB_CLASS_WEAPON)subType)
			{
			case _SUB_CLASS_WEAPON.SC_WEAPON_SWORD:
				text = "3701";
				break;
			case _SUB_CLASS_WEAPON.SC_WEAPON_DAO:
				text = "3722";
				break;
			case _SUB_CLASS_WEAPON.SC_WEAPON_QUAN:
				text = "1&3741|2&3976";
				break;
			case _SUB_CLASS_WEAPON.SC_WEAPON_QIANG:
				text = "3761";
				break;
			}
			lootappearance = 3601u;
		}
		useCondition = "";
		if (type == _CLASS.C_EQUIP && subType == 8 && useConditionEnum != TAOLU_TYPE.TAOLU_TONGYONG)
		{
			useCondition = $"0&43|{(int)useConditionEnum}";
		}
		string result = string.Join("#", itemId, "", (int)type, subType, quality, levelPro, cost, overlapMax, usable, sale ? 1 : 0, spellId, scriptId, icon, nameId, useDesc, baseDesc, text, lootappearance, attributeId, miscvalue1, miscvalue2, miscvalue3, miscvalue4, weight, randomgroupid, randomattricount, wordentrygroup, wordentrycountMin, wordentrycountMax, "", "", randomNpcGang, notShowTip, costItem, useCondition, useShowDialogId, "", mijiNodeWordEntryWash, m_MastBeDuoQu, randomCreateMaxCount, fabricationList, sourceDes, shangchengshow, partType, "", hideHandbook, isExportMod);
		if (type == _CLASS.C_EQUIP)
		{
			FormulaBaseAttri.CreateFormulaBaseAttriByItemProto(this);
			ItemEquip.CreateItemEquipByItemProtottype(this);
		}
		return result;
	}

	public static void CreateFromCsvRow(string[] array)
	{
		LoadCSV(0, array);
	}

	public static string GetTableName()
	{
		return "item_base";
	}

	private void ParseAppearanceData(string AppearanceData)
	{
		m_AppearanceDataList = new List<AppearanceData>();
		string[] array = AppearanceData.Split('|');
		if (array.Length != 0)
		{
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split('&');
				if (array2.Length == 2)
				{
					int.TryParse(array2[0], out var result);
					uint.TryParse(array2[1], out var result2);
					m_AppearanceDataList.Add(new AppearanceData
					{
						ShenFenXianId = result,
						ModelId = result2
					});
				}
			}
		}
		if (m_AppearanceDataList.Count == 0)
		{
			uint.TryParse(AppearanceData, out var result3);
			m_AppearanceDataList.Add(new AppearanceData
			{
				ModelId = result3
			});
		}
	}

	public List<AppearanceData> GetAppearanceDataList()
	{
		return m_AppearanceDataList;
	}

	public uint GetAppearanceByShenFenXianId(int ShenFenXianId)
	{
		int count = m_AppearanceDataList.Count;
		uint result = ((count > 0) ? m_AppearanceDataList[0].ModelId : 0u);
		for (int i = 0; i < count; i++)
		{
			if (m_AppearanceDataList[i].ShenFenXianId == ShenFenXianId)
			{
				result = m_AppearanceDataList[i].ModelId;
				break;
			}
		}
		return result;
	}

	public static ItemPrototype GetItemPrototype(long itemId)
	{
		if (mTemplateList.TryGetValue(itemId, out var value))
		{
			return value;
		}
		return null;
	}

	public static string GetNameStr(long itemId, bool mbUseQuaColor = true, ColorType colorType = ColorType.CZX)
	{
		ItemPrototype itemPrototype = GetItemPrototype(itemId);
		if (itemPrototype != null)
		{
			string stringLangById = DataManager.GetStringLangById(itemPrototype.nameId);
			if (!mbUseQuaColor)
			{
				return stringLangById;
			}
			if (stringLangById != null && stringLangById != "0" && stringLangById != "")
			{
				return string.Format(Tools.GetQualityColorStr(itemPrototype.quality - itemPrototype.quality / 10 * 10, colorType), stringLangById);
			}
		}
		return "";
	}

	public static string GetNameStr(ItemPrototype item, bool mbUseQuaColor = true, ColorType colorType = ColorType.CZX)
	{
		if (item != null)
		{
			string stringLangById = DataManager.GetStringLangById(item.nameId);
			if (!mbUseQuaColor)
			{
				return stringLangById;
			}
			if (stringLangById != null && stringLangById != "0" && stringLangById != "")
			{
				return string.Format(Tools.GetQualityColorStr(item.quality - item.quality / 10 * 10, colorType), stringLangById);
			}
		}
		return "";
	}

	public static string GetNameItemStr(ItemPrototype item, bool mbUseQuaColor = true, ColorType colorType = ColorType.CZX)
	{
		if (item != null)
		{
			string stringLangById = DataManager.GetStringLangById(item.nameId);
			if (!mbUseQuaColor)
			{
				return stringLangById;
			}
			if (stringLangById != null && stringLangById != "0" && stringLangById != "")
			{
				return string.Format(Tools.GetQualityColorStr(item.quality - item.quality / 10 * 10, colorType), stringLangById);
			}
		}
		return "";
	}

	public static string GetBaseDescStr(long itemId, bool mbUseQuaColor = true)
	{
		ItemPrototype itemPrototype = GetItemPrototype(itemId);
		if (itemPrototype != null)
		{
			string stringLangById = DataManager.GetStringLangById((int)itemPrototype.baseDesc);
			if (!mbUseQuaColor)
			{
				return stringLangById;
			}
			if (stringLangById != null && stringLangById != "0" && stringLangById != "")
			{
				return string.Format(Tools.GetQualityColorStr(itemPrototype.quality), stringLangById);
			}
		}
		return "";
	}
}
