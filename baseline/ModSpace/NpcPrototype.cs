using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace ModSpace;

public class NpcPrototype : UIItemData
{
	public enum NPC_TYPE
	{
		NT_LOCAL,
		[MyEnum(LocalStringType.modreflect_npc_t_0, 1)]
		NT_GLOBAL,
		NT_TEMPLATE,
		NT_RANDOM,
		NT_RANDOM_ORDER,
		NT_RANDOM_NOJUEDOU
	}

	public enum NPC_SUB_TYPE
	{
		NST_NPC = 0,
		NST_FUCTION = 2,
		NST_FISH_POINT = 3,
		NST_MINE = 5,
		NST_TREASURE_BOX = 6,
		NST_ARCHITECTURE = 7,
		NST_XUANSHANGBANG = 8,
		NST_XIULIANDIAN = 9,
		NST_TUFEIWODIAN = 10,
		NST_XIULIANDIAN_N = 11,
		NST_DEMOLISH = 12,
		NST_JustDoChat = 13,
		NST_FuBen = 14,
		NST_SCENE = 15,
		NST_DaZuo = 16,
		NST_Jail = 17,
		NST_ChuShi_Group = 18,
		NST_Build = 19,
		NST_RANDOM_START = 100,
		NST_RANDOM_JIAOHU = 100,
		NST_RANDOM_MENPAI = 101,
		NST_RANDOM_WANJIA = 102,
		NST_RANDOM_GUDING = 103,
		NST_RANDOM_ORDER_FIGHT = 104,
		NST_RANDOM_GUDING_NOGROW = 105,
		NST_RANDOM_END = 110,
		NST_MENPAI = 200,
		NST_MENPAI_GONGNENG = 201,
		NST_TELEPORT = 300
	}

	public enum NPC_ATTRI
	{
		NA_SHANGREN = 1,
		[MyEnum(LocalStringType.modreflect_npca_0, 2)]
		NA_CANBE_ATTACK = 2,
		NA_NO_INTERACT_SHOW_NAME_CANFIGHT = 4,
		NA_NOTRANDOMNPC_RANDOM_SPELL = 8,
		[MyEnum(LocalStringType.modreflect_npca_1, 16)]
		NA_BOSS = 0x10,
		NA_NO_INTERACT = 0x20,
		[MyEnum(LocalStringType.modreflect_npca_2, 64)]
		NA_JINGYING = 0x40,
		NA_SYSTEM = 0x80,
		NA_ENVIRONMENT = 0x100,
		NA_NOT_SHOW_EFFECT = 0x200,
		NA_CaoYao = 0x400,
		NA_KuangShi = 0x800,
		NA_Patrol = 0x1000
	}

	public enum NPC_RELATION_FILTER
	{
		NRF_FATHER = 1,
		NRF_MOTHER = 2,
		NRF_SON = 4,
		NRF_DAUGHTER = 8,
		NRF_SHIFU = 0x10,
		NRF_TUDI = 0x20,
		NRF_BROTHER = 0x40,
		NRF_SISTER = 0x80,
		NRF_ENEMY = 0x100,
		NRF_FRIEND = 0x200
	}

	public class ItemEquipId : UIItemData
	{
		[MyDataProvider("FilterEquipItem")]
		[MyCustom(LocalStringType.modreflect_equip_weapon_name, LocalStringType.None, InputGroupType.ItemGroup, "", false)]
		public long itemWeaponId;

		[MyDataProvider("FilterEquipItem")]
		[MyCustom(LocalStringType.modreflect_equip_cloth_name, LocalStringType.None, InputGroupType.ItemGroup, "", false)]
		public long itemFangJuId;

		[MyDataProvider("FilterEquipItem")]
		[MyCustom(LocalStringType.modreflect_equip_yao_name, LocalStringType.None, InputGroupType.ItemGroup, "", false)]
		public long itemYaoDaiId;

		[MyDataProvider("FilterEquipItem")]
		[MyCustom(LocalStringType.modreflect_equip_xie_name, LocalStringType.None, InputGroupType.ItemGroup, "", false)]
		public long itemXieZiId;

		[MyDataProvider("FilterEquipItem")]
		[MyCustom(LocalStringType.modreflect_equip_pei_name, LocalStringType.None, InputGroupType.ItemGroup, "", false)]
		public long itemPeiSId;

		[MyDataProvider("FilterEquipItem")]
		[MyCustom(LocalStringType.modreflect_equip_xiang_name, LocalStringType.None, InputGroupType.ItemGroup, "", false)]
		public long itemXiangLiangId;

		[MyDataProvider("FilterEquipItem")]
		[MyCustom(LocalStringType.modreflect_equip_jie_name, LocalStringType.None, InputGroupType.ItemGroup, "", false)]
		public long itemJieZiId;

		[MyDataProvider("FilterEquipItem")]
		[MyCustom(LocalStringType.modreflect_equip_bao_name, LocalStringType.None, InputGroupType.ItemGroup, "", false)]
		public long itemBaoWuId;

		public long itemId;

		public List<long> ToList()
		{
			List<long> list = new List<long>();
			if (itemWeaponId != 0L)
			{
				list.Add(itemWeaponId);
			}
			if (itemFangJuId != 0L)
			{
				list.Add(itemFangJuId);
			}
			if (itemYaoDaiId != 0L)
			{
				list.Add(itemYaoDaiId);
			}
			if (itemXieZiId != 0L)
			{
				list.Add(itemXieZiId);
			}
			if (itemPeiSId != 0L)
			{
				list.Add(itemPeiSId);
			}
			if (itemXiangLiangId != 0L)
			{
				list.Add(itemXiangLiangId);
			}
			if (itemJieZiId != 0L)
			{
				list.Add(itemJieZiId);
			}
			if (itemBaoWuId != 0L)
			{
				list.Add(itemBaoWuId);
			}
			return list;
		}
	}

	public static Dictionary<long, NpcPrototype> mTemplateList = new Dictionary<long, NpcPrototype>();

	[MyReadOnly]
	[MyCustom(LocalStringType.modreflect_npc_id_name, LocalStringType.modreflect_npc_id_des, InputGroupType.None, "", false)]
	public long id;

	public long nameId;

	[Name]
	[MyCustom(LocalStringType.modreflect_npc_name_name, LocalStringType.None, InputGroupType.None, "", false)]
	public string name;

	public long titleId;

	[MyCustom(LocalStringType.modreflect_npc_title_name, LocalStringType.None, InputGroupType.None, "", false)]
	public string titleName;

	[MyCustom(LocalStringType.modreflect_npc_type_name, LocalStringType.None, InputGroupType.None, "", false)]
	public NPC_TYPE NpcType;

	[MyCustom(LocalStringType.modreflect_npc_subtype_name, LocalStringType.None, InputGroupType.None, "", false)]
	public NPC_SUB_TYPE NpcSubType;

	[MyCustom(LocalStringType.modreflect_npc_shop_name, LocalStringType.modreflect_npc_shop_des, InputGroupType.ShopGroupGroup, "", false)]
	public long shopID;

	public int[] popoId;

	[MyCustom(LocalStringType.modreflect_npc_sc_name, LocalStringType.modreflect_npc_sc_des, InputGroupType.None, "", false)]
	public int chatScript;

	public int miscValue;

	[MyCustom(LocalStringType.modreflect_npc_loot_name, LocalStringType.modreflect_npc_loot_des, InputGroupType.LootItemGroupGroup, "", false)]
	public long lootGroupValue;

	public sbyte mapId = 1;

	public float x;

	public float y;

	public float z;

	[MyCustom(LocalStringType.modreflect_npc_pos_name, LocalStringType.modreflect_npc_pos_des, InputGroupType.None, "", false)]
	public Vector3 pos;

	[MyCustom(LocalStringType.modreflect_npc_o_name, LocalStringType.modreflect_npc_o_des, InputGroupType.None, "", false)]
	public float o;

	[MyCustom(LocalStringType.modreflect_npc_act_des, LocalStringType.modreflect_npc_act_name, InputGroupType.None, "", false)]
	public bool isactive;

	[MyCustom(LocalStringType.modreflect_npc_ai_name, LocalStringType.modreflect_npc_ai_des, InputGroupType.None, "", false)]
	public int aiScript;

	public long introduceId;

	[MyStrInput]
	[MyCustom(LocalStringType.modreflect_npc_info_name, LocalStringType.None, InputGroupType.None, "", false)]
	public string introduceName;

	public string defaultAnim;

	[MyCustom(LocalStringType.modreflect_npc_bag_name, LocalStringType.modreflect_npc_bag_des, InputGroupType.LootItemGroupGroup, "", false)]
	public long bagValue;

	[MyDataPanel]
	[MyCustom(LocalStringType.modreflect_slot_id_name, LocalStringType.None, InputGroupType.NpcEquipSlot, "", false)]
	public ItemEquipId itemEquipId = new ItemEquipId();

	[MyCustom(LocalStringType.modreflect_slot_scale_name, LocalStringType.None, InputGroupType.None, "", false)]
	public float scale = 1f;

	[MyCustom(LocalStringType.modreflect_slot_sect_name, LocalStringType.None, InputGroupType.None, "", false)]
	public int[] sectGenreValue;

	[MyDataProvider("FilterNpcPrototypeBase")]
	[MyCustom(LocalStringType.modreflect_slot_base_name, LocalStringType.None, InputGroupType.NpcPrototypeBaseGroup, "", true)]
	public int baseId;

	[MyEnumFlag(typeof(NPC_ATTRI))]
	[MyCustom(LocalStringType.modreflect_slot_att_name, LocalStringType.modreflect_slot_att_des, InputGroupType.None, "", false)]
	public int npcAttribute;

	public int miscValue2;

	public sbyte miscValue3;

	public string bubblegroupid;

	public int[] talentValue;

	public int[] stuntValue;

	[MyCustom(LocalStringType.modreflect_slot_money_name, LocalStringType.modreflect_slot_money_des, InputGroupType.None, "", false)]
	public int shopInitMoney;

	[MyCustom(LocalStringType.modreflect_slot_int_name, LocalStringType.None, InputGroupType.None, "", false)]
	public List<NpcInteract> interacts = new List<NpcInteract>();

	[MyDataPanel]
	[MyCustom(LocalStringType.modreflect_slot_fight_name, LocalStringType.None, InputGroupType.None, "", false)]
	public NpcFight npcFight = new NpcFight();

	[MyCustom(LocalStringType.modreflect_slot_atts_name, LocalStringType.None, InputGroupType.None, "", false)]
	public List<NpcAttriDynamic> npcattris = new List<NpcAttriDynamic>();

	public int[] menpaitalentValue;

	public sbyte characterlineFlag;

	public int[] menpaiinfo;

	public int isExportMod;

	public string equipstr;

	public static int ModReserveId = 1000000;

	public static bool IsModReserve(long id)
	{
		return id >= 1000000;
	}

	public List<UIItemData> FilterNpcPrototypeBase(object target)
	{
		List<UIItemData> list = new List<UIItemData>();
		foreach (KeyValuePair<int, NpcPrototypeBase> mTemplate in NpcPrototypeBase.mTemplateList)
		{
			list.Add(mTemplate.Value);
		}
		return list;
	}

	public static void CreateNpcPrototype()
	{
		NpcPrototype npcPrototype = new NpcPrototype();
		npcPrototype.id = ++ModReserveId;
		npcPrototype.isactive = true;
		mTemplateList.Add(npcPrototype.id, npcPrototype);
	}

	public static NpcPrototype GetInfoById(long id, bool mbShowLog = true)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		if (mbShowLog && Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("NpcPrototype==null,id:{0}", id);
		}
		return null;
	}

	public List<UIItemData> FilterEquipItem(object target)
	{
		Dictionary<ItemPrototype._SUB_CLASS_EQUIP, string> obj = new Dictionary<ItemPrototype._SUB_CLASS_EQUIP, string>
		{
			{
				ItemPrototype._SUB_CLASS_EQUIP.SC_WEAPON,
				"itemWeaponId"
			},
			{
				ItemPrototype._SUB_CLASS_EQUIP.SC_ARMOR,
				"itemFangJuId"
			},
			{
				ItemPrototype._SUB_CLASS_EQUIP.SC_BELT,
				"itemYaoDaiId"
			},
			{
				ItemPrototype._SUB_CLASS_EQUIP.SC_RING,
				"itemJieZiId"
			},
			{
				ItemPrototype._SUB_CLASS_EQUIP.SC_NECKLACE,
				"itemXiangLiangId"
			},
			{
				ItemPrototype._SUB_CLASS_EQUIP.SC_PENDANT,
				"itemPeiSId"
			},
			{
				ItemPrototype._SUB_CLASS_EQUIP.SC_TRESURE,
				"itemBaoWuId"
			},
			{
				ItemPrototype._SUB_CLASS_EQUIP.SC_SHOE,
				"itemXieZiId"
			}
		};
		ItemPrototype._SUB_CLASS_EQUIP sUB_CLASS_EQUIP = ItemPrototype._SUB_CLASS_EQUIP.SC_WEAPON;
		string text = (target as FieldInfo).Name;
		foreach (KeyValuePair<ItemPrototype._SUB_CLASS_EQUIP, string> item in obj)
		{
			if (text == item.Value)
			{
				sUB_CLASS_EQUIP = item.Key;
				break;
			}
		}
		List<UIItemData> list = new List<UIItemData>();
		foreach (KeyValuePair<long, ItemPrototype> mTemplate in ItemPrototype.mTemplateList)
		{
			if (mTemplate.Value.type == ItemPrototype._CLASS.C_EQUIP && mTemplate.Value.subType == (int)sUB_CLASS_EQUIP)
			{
				list.Add(mTemplate.Value);
			}
		}
		return list;
	}

	public override long GetId()
	{
		return id;
	}

	public override string GetName()
	{
		if (string.IsNullOrEmpty(name))
		{
			name = id.ToString();
		}
		return name;
	}

	public override void SetName(string name)
	{
		this.name = name;
	}

	public void LoadFinished()
	{
		name = Stringlang.GetStr(nameId);
		titleName = Stringlang.GetStr(titleId);
		introduceName = Stringlang.GetStr(introduceId);
		NpcFight npcFight = NpcFight.GetNpcFight(id);
		if (npcFight != null)
		{
			this.npcFight = npcFight;
		}
		foreach (NpcAttriDynamic npcAttri in NpcAttriDynamic.GetNpcAttris(id))
		{
			npcattris.Add(npcAttri);
		}
		List<NpcInteract> npcInteracts = NpcInteract.GetNpcInteracts(id);
		if (npcInteracts != null)
		{
			foreach (NpcInteract item in npcInteracts)
			{
				interacts.Add(item);
			}
		}
		ParseEquip(equipstr);
	}

	public static void LoadCSV(int modId, string[] array)
	{
		if (array.Length == 0)
		{
			return;
		}
		NpcPrototype npcPrototype = new NpcPrototype();
		int num = 0;
		long.TryParse(array[num++], out npcPrototype.id);
		num++;
		long.TryParse(array[num++], out npcPrototype.nameId);
		long.TryParse(array[num++], out npcPrototype.titleId);
		Enum.TryParse<NPC_TYPE>(array[num++], out npcPrototype.NpcType);
		Enum.TryParse<NPC_SUB_TYPE>(array[num++], out npcPrototype.NpcSubType);
		long.TryParse(array[num++], out npcPrototype.shopID);
		npcPrototype.popoId = Tools.SplitToIntArray(array[num++], '&');
		int.TryParse(array[num++], out npcPrototype.chatScript);
		int.TryParse(array[num++], out npcPrototype.miscValue);
		long.TryParse(array[num++], out npcPrototype.lootGroupValue);
		sbyte.TryParse(array[num++], out npcPrototype.mapId);
		float.TryParse(array[num++], out npcPrototype.x);
		float.TryParse(array[num++], out npcPrototype.y);
		float.TryParse(array[num++], out npcPrototype.z);
		npcPrototype.pos = new Vector3(npcPrototype.x, npcPrototype.y, npcPrototype.z);
		float.TryParse(array[num++], out npcPrototype.o);
		int.TryParse(array[num++], out var result);
		npcPrototype.isactive = result == 1;
		int.TryParse(array[num++], out npcPrototype.aiScript);
		long.TryParse(array[num++], out npcPrototype.introduceId);
		string text = array[num++];
		npcPrototype.defaultAnim = ((text == "0") ? "" : text);
		long.TryParse(array[num++], out npcPrototype.bagValue);
		npcPrototype.equipstr = array[num++];
		int.TryParse(array[num++], out var result2);
		if (result2 != 0)
		{
			npcPrototype.scale = (float)result2 / 100f;
		}
		else
		{
			npcPrototype.scale = 1f;
		}
		num++;
		npcPrototype.sectGenreValue = Tools.SplitToIntArray(array[num++], '|');
		int.TryParse(array[num++], out npcPrototype.baseId);
		int.TryParse(array[num++], out npcPrototype.npcAttribute);
		int.TryParse(array[num++], out npcPrototype.miscValue2);
		sbyte.TryParse(array[num++], out npcPrototype.miscValue3);
		npcPrototype.bubblegroupid = array[num++];
		npcPrototype.talentValue = Tools.SplitToIntArray(array[num++], '|');
		npcPrototype.stuntValue = Tools.SplitToIntArray(array[num++], '|');
		int.TryParse(array[num++], out npcPrototype.shopInitMoney);
		npcPrototype.menpaitalentValue = Tools.SplitToIntArray(array[num++], '|');
		string obj = array[num++];
		npcPrototype.characterlineFlag = 0;
		string[] array2 = obj.Split("|");
		foreach (string s in array2)
		{
			sbyte result3 = 0;
			if (sbyte.TryParse(s, out result3))
			{
				npcPrototype.characterlineFlag |= result3;
			}
		}
		npcPrototype.menpaiinfo = Tools.SplitToIntArray(array[num++], '|');
		if (num < array.Length)
		{
			int.TryParse(array[num++], out npcPrototype.isExportMod);
		}
		if (modId > 0 || npcPrototype.isExportMod == 1)
		{
			mTemplateList[npcPrototype.id] = npcPrototype;
		}
		ModReserveId = Math.Max((int)npcPrototype.id, ModReserveId);
	}

	public static void CreateFromCsvRow(string[] array)
	{
		LoadCSV(0, array);
	}

	private void ParseEquip(string equip)
	{
		itemEquipId = new ItemEquipId();
		if (!Tools.IsStrAvailable(equip))
		{
			return;
		}
		int[] array = Tools.SplitToIntArray(equip, '|');
		if (array == null)
		{
			return;
		}
		int[] array2 = array;
		foreach (int num in array2)
		{
			ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(num);
			if (itemPrototype.type == ItemPrototype._CLASS.C_EQUIP)
			{
				switch ((ItemPrototype._SUB_CLASS_EQUIP)itemPrototype.subType)
				{
				case ItemPrototype._SUB_CLASS_EQUIP.SC_WEAPON:
					itemEquipId.itemWeaponId = num;
					break;
				case ItemPrototype._SUB_CLASS_EQUIP.SC_ARMOR:
					itemEquipId.itemFangJuId = num;
					break;
				case ItemPrototype._SUB_CLASS_EQUIP.SC_BELT:
					itemEquipId.itemYaoDaiId = num;
					break;
				case ItemPrototype._SUB_CLASS_EQUIP.SC_RING:
					itemEquipId.itemJieZiId = num;
					break;
				case ItemPrototype._SUB_CLASS_EQUIP.SC_NECKLACE:
					itemEquipId.itemXiangLiangId = num;
					break;
				case ItemPrototype._SUB_CLASS_EQUIP.SC_PENDANT:
					itemEquipId.itemPeiSId = num;
					break;
				case ItemPrototype._SUB_CLASS_EQUIP.SC_TRESURE:
					itemEquipId.itemBaoWuId = num;
					break;
				case ItemPrototype._SUB_CLASS_EQUIP.SC_SHOE:
					itemEquipId.itemXieZiId = num;
					break;
				}
			}
		}
	}

	public static string GetTableName()
	{
		return "npc_prototype";
	}

	public string ToStringDB()
	{
		Stringlang.PushStringLang(name, ref nameId);
		Stringlang.PushStringLang(titleName, ref titleId);
		Stringlang.PushStringLang(introduceName, ref introduceId);
		string text = "0";
		text = ((popoId == null || popoId.Length == 0) ? "0" : string.Join("|", popoId));
		if (bagValue == 0L)
		{
			bagValue = 62141L;
		}
		string text2 = "";
		if (itemEquipId != null)
		{
			List<long> values = itemEquipId.ToList();
			text2 = string.Join("|", values);
		}
		else
		{
			text2 = "";
		}
		string text3 = "";
		text3 = ((sectGenreValue == null || sectGenreValue.Length == 0) ? "" : string.Join("|", sectGenreValue));
		string text4 = "";
		text4 = ((talentValue == null || talentValue.Length == 0) ? "" : string.Join("|", talentValue));
		string text5 = "";
		text5 = ((stuntValue == null || stuntValue.Length == 0) ? "" : string.Join("|", stuntValue));
		string text6 = "";
		text6 = ((menpaitalentValue == null || menpaitalentValue.Length == 0) ? "" : string.Join("|", menpaitalentValue));
		string text7 = "";
		text7 = ((menpaiinfo == null || menpaiinfo.Length == 0) ? "" : string.Join("|", menpaiinfo));
		if (shopID != 0L)
		{
			bool flag = false;
			for (int i = 0; i < interacts.Count; i++)
			{
				if (interacts[i].type == NpcInteract.INTERACT_TYPE.IT_SHOP)
				{
					interacts[i].group = 3;
					flag = true;
				}
			}
			if (!flag)
			{
				NpcInteract npcInteract = new NpcInteract();
				npcInteract.type = NpcInteract.INTERACT_TYPE.IT_SHOP;
				npcInteract.group = 3;
				interacts.Add(npcInteract);
			}
		}
		NpcInteract.CreateByNpcPrototytpe(this);
		NpcFight.CreateByNpcPrototytpe(this);
		NpcAttriDynamic.CreateByNpcPrototytpe(this);
		return string.Join("#", id, name, nameId, titleId, (long)NpcType, (long)NpcSubType, shopID, text, chatScript, miscValue, lootGroupValue, mapId, pos.x, pos.y, pos.z, o, Convert.ToInt64(isactive), aiScript, introduceId, defaultAnim, bagValue, text2, ((scale == 0f) ? 1.0 : ((double)scale)) * 100.0, "0", text3, baseId, npcAttribute, miscValue2, miscValue3, bubblegroupid, text4, text5, shopInitMoney, text6, characterlineFlag, text7, isExportMod) + "#";
	}
}
