using System.Collections.Generic;
using SweetPotato;
using UnityEngine;

public class ItemPrototype : UIItemData
{
	public enum _CLASS
	{
		C_EQUIP = 1,
		C_QUEST,
		C_MATERIAL,
		C_USEABLE,
		C_Card,
		C_Other,
		C_MenPai,
		C_CantEQUIP,
		Count
	}

	public enum _SUB_CLASS
	{
		SC_WEAPON = 1,
		SC_ARMOR = 2,
		SC_SHOE = 3,
		SC_BELT = 4,
		SC_RING = 5,
		SC_NECKLACE = 6,
		SC_PENDANT = 7,
		SC_TRESURE = 8,
		SC_MA = 9,
		SC_CHENGHAO = 10,
		SC_SHIZHUANG = 11,
		SC_EQUIP_END = 12,
		SC_MAIN_QUEST = 1,
		SC_MINOR_QUEST = 2,
		SC_GANG_QUEST = 3,
		SC_QIYU = 4,
		SC_SPECIAL = 5,
		SC_SHOW = 6,
		SC_ACTION = 7,
		SC_MENPAISHENFEN = 8,
		SC_QUEST_END = 9,
		SC_SPELL_SFX = 1,
		SC_Sword_SFX = 2,
		SC_Knife_SFX = 3,
		SC_Spear_SFX = 4,
		SC_Fist_SFX = 5,
		SC_QingGong_Anim = 6,
		SC_MATERIAL_NORMAL = 1,
		SC_MATERIAL_ORE = 2,
		SC_MATERIAL_HERB = 3,
		SC_MATERIAL_BAITS = 4,
		SC_MATERIAL_SEEDS = 5,
		SC_SPECIAL_VALUE = 6,
		SC_SPECIAL_ENTRY = 7,
		SC_SPECIAL_DOUBLE = 8,
		SC_SPECIAL_NOCOST = 9,
		SC_SPECIAL_QUALITY = 10,
		SC_JINGMAI_FREE = 11,
		SC_JINGMAI_EXTRA = 12,
		SC_SPECIAL_ADDWORD = 13,
		SC_SPECIAL_ATTRIVALUE = 14,
		SC_QINGGONG_UPGRADE = 15,
		SC_MIJI_UPGRADE = 16,
		SC_TGT_CGL = 17,
		SC_MIJINODEWordEntry_DAO_JU = 18,
		SC_MIJINODEWordEntry_DAN_YAO = 19,
		SC_MIJINODEWordEntry_MI_JUAN = 20,
		SC_MATERIAL_MIFA = 21,
		SC_WEISHI = 22,
		SC_CHONGWOSKILL = 23,
		SC_CHUILIAN = 24,
		SC_MATERIAL_END = 25,
		SC_NORMAL = 1,
		SC_CAST_SPELL = 2,
		SC_PROP_PRESENT = 3,
		SC_PROP_FOOD = 4,
		SC_PROP_EXLIXR = 5,
		SC_PROP_WINE = 6,
		SC_PROP_PEIFANG = 7,
		SC_PROP_JIYISHU = 8,
		SC_PROP_POSION = 9,
		SC_PROP_ROD = 10,
		SC_PROP_ANQI = 11,
		SC_PROP_LOOT = 12,
		SC_PROP_UNKOWNORE = 13,
		SC_PROP_UNKOWNHERB = 14,
		SC_PROP_MIJI = 15,
		SC_PROP_BOOKTOEAT = 16,
		SC_PROP_MISHUMIFASHU = 17,
		SC_PROP_USEMATERIAL = 18,
		SC_PROP_TIANGONGTU = 19,
		SC_PROP_LearnHuTiJueJi = 20,
		SC_PROP_MiJiDianXianShi = 21,
		SC_PROP_CARDSKILL = 22,
		SC_PROP_USEANDCREATE = 23,
		SC_PROP_ADDPLAYERDEAD = 24,
		SC_PROP_JINGJIEDAN = 25,
		SC_PROP_DRAW = 26,
		SC_PROP_BUFFITEM = 27,
		SC_PROP_BOXMAP = 28,
		SC_PROP_29 = 29,
		SC_PROP_REPEATABLE_BOXMAP = 30,
		SC_PROP_END = 31,
		SC_WEAPON_SWORD = 0,
		SC_WEAPON_DAO = 1,
		SC_WEAPON_QIANG = 2,
		SC_WEAPON_QUAN = 3
	}

	public enum Miscvalue1Type
	{
		None,
		QingShenGong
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

	public static Dictionary<long, ItemPrototype> mTemplateList = new Dictionary<long, ItemPrototype>();

	public static Dictionary<long, Dictionary<long, int>> mTemplateListRandomSpecial = new Dictionary<long, Dictionary<long, int>>();

	public static Dictionary<int, Dictionary<long, int>> mTemplateListRandomGenreid = new Dictionary<int, Dictionary<long, int>>();

	public static Dictionary<int, Dictionary<int, Dictionary<long, int>>> mTemplateListRandomGang = new Dictionary<int, Dictionary<int, Dictionary<long, int>>>();

	public static Dictionary<int, ItemPrototype> mTemplateList_JingYuZhuXuanZe = new Dictionary<int, ItemPrototype>();

	public static Dictionary<long, ItemPrototype> m_ShiZhuangList = new Dictionary<long, ItemPrototype>();

	public static Dictionary<long, ItemPrototype> m_ZuoQiList = new Dictionary<long, ItemPrototype>();

	public static Dictionary<long, ItemPrototype> m_ChengHaoList = new Dictionary<long, ItemPrototype>();

	public static Dictionary<long, ItemPrototype> m_JiNengTeXiaoList = new Dictionary<long, ItemPrototype>();

	public static Dictionary<long, ItemPrototype> m_WuqiTeXiaoList = new Dictionary<long, ItemPrototype>();

	public static Dictionary<long, ItemPrototype> m_QingGongAnimList = new Dictionary<long, ItemPrototype>();

	public static Dictionary<sbyte, Dictionary<sbyte, List<long>>> mTemplateMailDic = new Dictionary<sbyte, Dictionary<sbyte, List<long>>>();

	private static Dictionary<long, string> mTemplateList_costItem = new Dictionary<long, string>();

	public static int MaxOverlapCnt = 9999;

	public long itemId;

	public sbyte type;

	public sbyte subType;

	public short quality;

	public sbyte levelPro;

	public int cost;

	public int overlapMax;

	public int usable;

	public sbyte sale;

	public int spellId;

	public long scriptId;

	public string icon;

	public long nameId;

	public int useDesc;

	public long baseDescId;

	public uint lootappearance;

	public long attributeId;

	public string miscvalue1;

	public string miscvalue2;

	public string miscvalue3;

	public string miscvalue4;

	public int weight;

	public int randomgroupid;

	public int randomattricount;

	public long wordentrygroup;

	public sbyte wordentrycountMin;

	public sbyte wordentrycountMax;

	public string randomNpcGang;

	public int notShowTip;

	public string costItem;

	public AnswerConditions[] useCondition;

	public int useShowDialogId;

	public string mijiNodeWordEntryWash;

	public int m_MastBeDuoQu;

	public int randomCreateMaxCount;

	public string fabricationList;

	public string sourceDes;

	public int shangchengshow;

	public int partType;

	public int characterlineFlag;

	public int hideHandbook;

	public string source_mobile;

	private List<AppearanceData> m_AppearanceDataList;

	private int genreId = -1;

	private int rate;

	public List<MiJuanSubItemData> needItems;

	private bool isInit;

	public static DataMgr.ConditionCheck IsModReserve = (long id) => id >= 10000000;

	public int ModId => DataMgr.GetModId(itemId);

	public void ParseNeedItems()
	{
		if (isInit)
		{
			return;
		}
		isInit = true;
		string[] array = miscvalue4.Split('&');
		if (array.Length == 0)
		{
			return;
		}
		needItems = new List<MiJuanSubItemData>();
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('|');
			if (array2.Length == 2)
			{
				MiJuanSubItemData miJuanSubItemData = new MiJuanSubItemData();
				int.TryParse(array2[0], out miJuanSubItemData.itemId);
				int.TryParse(array2[1], out miJuanSubItemData.itemNeedCount);
				needItems.Add(miJuanSubItemData);
			}
		}
	}

	public int GetUseConditionWeaponType()
	{
		if (useCondition == null || useCondition.Length == 0)
		{
			return 5;
		}
		AnswerConditions answerConditions = useCondition[0];
		if (answerConditions.answerValue.Length != 0)
		{
			return answerConditions.answerValue[0].conditionValue1;
		}
		return 5;
	}

	public long GetMijiGroupId()
	{
		long id = int.Parse(miscvalue1);
		DataMgr.ConditionMakeInt64(ModId, ref id, IsModReserve);
		return id;
	}

	public static void LoadCSV(int modid, string[] array)
	{
		if (array.Length == 0)
		{
			return;
		}
		ItemPrototype itemPrototype = new ItemPrototype();
		int num = 0;
		long.TryParse(array[num++], out itemPrototype.itemId);
		num++;
		sbyte.TryParse(array[num++], out itemPrototype.type);
		sbyte.TryParse(array[num++], out itemPrototype.subType);
		short.TryParse(array[num++], out itemPrototype.quality);
		sbyte.TryParse(array[num++], out itemPrototype.levelPro);
		int.TryParse(array[num++], out itemPrototype.cost);
		int.TryParse(array[num++], out itemPrototype.overlapMax);
		int.TryParse(array[num++], out itemPrototype.usable);
		sbyte.TryParse(array[num++], out itemPrototype.sale);
		int.TryParse(array[num++], out itemPrototype.spellId);
		long.TryParse(array[num++], out itemPrototype.scriptId);
		DataMgr.ConditionMakeInt64(modid, ref itemPrototype.scriptId, ClientScriptsDef.IsModReserve);
		itemPrototype.icon = StringPool.InternZero(array[num++]);
		long.TryParse(array[num++], out itemPrototype.nameId);
		DataMgr.ConditionMakeInt64(modid, ref itemPrototype.nameId, Stringlang.IsModReserve);
		int.TryParse(array[num++], out itemPrototype.useDesc);
		long.TryParse(array[num++], out itemPrototype.baseDescId);
		DataMgr.ConditionMakeInt64(modid, ref itemPrototype.baseDescId, Stringlang.IsModReserve);
		string appearanceData = StringPool.InternZero(array[num++]);
		itemPrototype.ParseAppearanceData(appearanceData);
		uint.TryParse(array[num++], out itemPrototype.lootappearance);
		long.TryParse(array[num++], out itemPrototype.attributeId);
		DataMgr.ConditionMakeInt64(modid, ref itemPrototype.attributeId, IsModReserve);
		itemPrototype.miscvalue1 = StringPool.InternZero(array[num++]);
		itemPrototype.miscvalue2 = StringPool.InternZero(array[num++]);
		itemPrototype.miscvalue3 = StringPool.InternZero(array[num++]);
		itemPrototype.miscvalue4 = StringPool.InternZero(array[num++]);
		int.TryParse(array[num++], out itemPrototype.weight);
		int.TryParse(array[num++], out itemPrototype.randomgroupid);
		int.TryParse(array[num++], out itemPrototype.randomattricount);
		long.TryParse(array[num++], out itemPrototype.wordentrygroup);
		DataMgr.ConditionMakeInt64(modid, ref itemPrototype.wordentrygroup, WordEntry.IsModReserveGroup);
		sbyte.TryParse(array[num++], out itemPrototype.wordentrycountMin);
		sbyte.TryParse(array[num++], out itemPrototype.wordentrycountMax);
		string text = StringPool.InternZero(array[num++]);
		string[] array2;
		if (Tools.IsStrAvailable(text))
		{
			array2 = text.Split('&');
			for (int i = 0; i < array2.Length; i++)
			{
				string[] array3 = array2[i].Split('|');
				if (array3.Length == 2)
				{
					long num2 = long.Parse(array3[0]);
					int value = int.Parse(array3[1]);
					if (num2 != -1)
					{
						if (!mTemplateListRandomSpecial.ContainsKey(num2))
						{
							mTemplateListRandomSpecial.Add(num2, new Dictionary<long, int>());
						}
						if (!mTemplateListRandomSpecial[num2].ContainsKey(itemPrototype.itemId))
						{
							mTemplateListRandomSpecial[num2].Add(itemPrototype.itemId, value);
						}
					}
				}
				else if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("物品randomNpcSpecial配置格式错误,ItemPrototype.Id:{0}", itemPrototype.itemId);
				}
			}
		}
		string text2 = StringPool.InternZero(array[num++]);
		if (Tools.IsStrAvailable(text2))
		{
			array2 = text2.Split('&');
			for (int i = 0; i < array2.Length; i++)
			{
				string[] array4 = array2[i].Split('|');
				if (array4.Length == 2)
				{
					itemPrototype.genreId = int.Parse(array4[0]);
					itemPrototype.rate = int.Parse(array4[1]);
				}
				else if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("物品randomNpcGenreid配置格式错误,ItemPrototype.Id:{0}", itemPrototype.itemId);
				}
			}
		}
		itemPrototype.randomNpcGang = StringPool.InternZero(array[num++]);
		int.TryParse(array[num++], out itemPrototype.notShowTip);
		itemPrototype.costItem = StringPool.InternZero(array[num++]);
		itemPrototype.useCondition = GameManualData.ParseCondition(array[num++]);
		int.TryParse(array[num++], out itemPrototype.useShowDialogId);
		num++;
		itemPrototype.mijiNodeWordEntryWash = StringPool.InternZero(array[num++]);
		int.TryParse(array[num++], out itemPrototype.m_MastBeDuoQu);
		int.TryParse(array[num++], out itemPrototype.randomCreateMaxCount);
		itemPrototype.fabricationList = StringPool.InternZero(array[num++]);
		itemPrototype.sourceDes = array[num++];
		int.TryParse(array[num++], out itemPrototype.shangchengshow);
		int.TryParse(array[num++], out itemPrototype.partType);
		string text3 = StringPool.InternZero(array[num++]);
		itemPrototype.characterlineFlag = 0;
		array2 = text3.Split("|");
		foreach (string s in array2)
		{
			int result = 0;
			if (int.TryParse(s, out result))
			{
				itemPrototype.characterlineFlag |= result;
			}
		}
		if (AppGame.Instance.stripCharacterLineData && itemPrototype.characterlineFlag != 0 && (itemPrototype.characterlineFlag & WorldManager.Instance.GetCharacterLine()) == 0)
		{
			if (Debuger.EnableLog)
			{
				Debuger.Log($"当前道具itemid{itemPrototype.itemId}characterlineFlag-{itemPrototype.characterlineFlag}与游戏characterlineFlag{WorldManager.Instance.GetCharacterLine()}不一致跳过");
			}
			return;
		}
		itemPrototype.hideHandbook = 0;
		int.TryParse(array[num++], out itemPrototype.hideHandbook);
		if (modid == 0 && num < array.Length)
		{
			itemPrototype.source_mobile = array[num++];
		}
		num++;
		DataMgr.ConditionMakeInt64(modid, ref itemPrototype.itemId, IsModReserve);
		AddPrototype(itemPrototype);
		if (itemPrototype.hideHandbook == 0 && !RoleBagDataModel.m_bSetAllItemBaseData)
		{
			Item item = new Item();
			item.m_pProtoId = itemPrototype.itemId;
			item.GetItemPro();
			item.isIllustratedHandbook = true;
			RoleBagDataModel.m_AllItemBase.Add(item);
		}
	}

	public static void ClearModData()
	{
		DataMgr.ForeachClearDictionary(mTemplateList);
		DataMgr.ForeachClearDictionary(m_ShiZhuangList);
		DataMgr.ForeachClearDictionary(m_ZuoQiList);
		DataMgr.ForeachClearDictionary(m_ChengHaoList);
		DataMgr.ForeachClearDictionary(m_JiNengTeXiaoList);
		DataMgr.ForeachClearDictionary(m_WuqiTeXiaoList);
		DataMgr.ForeachClearDictionary(m_QingGongAnimList);
	}

	public static void AddPrototype(ItemPrototype item)
	{
		mTemplateList[item.itemId] = item;
		if (item.type == 1 && item.attributeId < 30000)
		{
			DebugManager.ExDebugLogErrorFormat("item_base表中装备id为{0}的attributeId填写不正确!", item.itemId);
		}
		if (!mTemplateMailDic.ContainsKey(item.type))
		{
			mTemplateMailDic.Add(item.type, new Dictionary<sbyte, List<long>>());
		}
		if (!mTemplateMailDic[item.type].ContainsKey(item.subType))
		{
			mTemplateMailDic[item.type].Add(item.subType, new List<long>());
		}
		mTemplateMailDic[item.type][item.subType].Add(item.itemId);
		if (item.type == 1 && item.subType == 11)
		{
			m_ShiZhuangList.Add(item.itemId, item);
		}
		if (item.type == 1 && item.subType == 9)
		{
			m_ZuoQiList.Add(item.itemId, item);
		}
		if (item.type == 1 && item.subType == 10)
		{
			m_ChengHaoList.Add(item.itemId, item);
		}
		if (item.type == 6 && item.subType == 1)
		{
			m_JiNengTeXiaoList.Add(item.itemId, item);
		}
		if (item.type == 6 && item.subType > 1 && item.subType <= 5)
		{
			m_WuqiTeXiaoList.Add(item.itemId, item);
		}
		if (item.type == 6 && item.subType == 6)
		{
			m_QingGongAnimList.Add(item.itemId, item);
		}
		if (item.genreId != -1)
		{
			if (!mTemplateListRandomGenreid.ContainsKey(item.genreId))
			{
				mTemplateListRandomGenreid.Add(item.genreId, new Dictionary<long, int>());
			}
			if (!mTemplateListRandomGenreid[item.genreId].ContainsKey(item.itemId))
			{
				mTemplateListRandomGenreid[item.genreId].Add(item.itemId, item.rate);
			}
		}
	}

	public static void ClearData()
	{
		List<ItemPrototype> list = new List<ItemPrototype>();
		foreach (KeyValuePair<long, ItemPrototype> mTemplate in mTemplateList)
		{
			if (IsModReserve(mTemplate.Key))
			{
				list.Add(mTemplate.Value);
			}
		}
		DataMgr.Clear(typeof(ItemPrototype));
		foreach (ItemPrototype item in list)
		{
			AddPrototype(item);
		}
	}

	public static void CreateFromCsvRow(string[] array)
	{
		LoadCSV(0, array);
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

	public static string GetItemTypeDes(int type, int subtype)
	{
		string result = "";
		switch ((_CLASS)type)
		{
		case _CLASS.C_EQUIP:
			switch ((_SUB_CLASS)subtype)
			{
			case _SUB_CLASS.SC_RING:
				result = LocalString.jiezi;
				break;
			case _SUB_CLASS.SC_NECKLACE:
				result = LocalString.xianglian;
				break;
			case _SUB_CLASS.SC_PENDANT:
				result = LocalString.peishi;
				break;
			}
			break;
		case _CLASS.C_USEABLE:
			switch ((_SUB_CLASS)subtype)
			{
			case _SUB_CLASS.SC_SHOE:
				result = LocalString.title_liwu;
				break;
			case _SUB_CLASS.SC_BELT:
				result = LocalString.title_shiwu;
				break;
			case _SUB_CLASS.SC_NECKLACE:
				result = LocalString.beer;
				break;
			case _SUB_CLASS.SC_RING:
				result = LocalString.title_danyao;
				break;
			case _SUB_CLASS.SC_TRESURE:
				result = LocalString.book;
				break;
			case _SUB_CLASS.SC_PROP_29:
				result = LocalString.huajuan;
				break;
			}
			break;
		}
		return result;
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

	public static Dictionary<int, int> GetCostItemDic(long id, ref int m_IsCostAll, ref int m_CostAllCount)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		string text = "";
		if (mTemplateList_costItem.ContainsKey(id))
		{
			text = mTemplateList_costItem[id];
		}
		if (Tools.IsStrAvailable(text))
		{
			string[] array = text.Split("&");
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split("|");
				if (array2[0].Equals("all"))
				{
					m_IsCostAll = 1;
					m_CostAllCount = int.Parse(array2[1]);
					break;
				}
				int key = int.Parse(array2[0]);
				int value = int.Parse(array2[1]);
				dictionary[key] = value;
			}
		}
		return dictionary;
	}

	private void AddToRandGangItem(int gangId)
	{
		int probabilityById = BaseProbability.GetProbabilityById(levelPro);
		int value = 100;
		if (!mTemplateListRandomGang.ContainsKey(gangId))
		{
			mTemplateListRandomGang.Add(gangId, new Dictionary<int, Dictionary<long, int>>());
		}
		if (!mTemplateListRandomGang[gangId].ContainsKey(probabilityById))
		{
			mTemplateListRandomGang[gangId].Add(probabilityById, new Dictionary<long, int>());
		}
		mTemplateListRandomGang[gangId][probabilityById].Add(itemId, value);
	}

	public static void InitRandomItems()
	{
		mTemplateListRandomGang.Clear();
		foreach (KeyValuePair<long, ItemPrototype> mTemplate in mTemplateList)
		{
			if (mTemplate.Value == null)
			{
				continue;
			}
			ItemPrototype value = mTemplate.Value;
			if (!Tools.IsStrAvailable(value.randomNpcGang))
			{
				continue;
			}
			int probabilityById = BaseProbability.GetProbabilityById(value.levelPro);
			if (value.randomNpcGang == "all")
			{
				for (int i = 0; i < 75; i++)
				{
					value.AddToRandGangItem(i);
				}
				value.AddToRandGangItem(999);
				continue;
			}
			string[] array = value.randomNpcGang.Split('&');
			for (int j = 0; j < array.Length; j++)
			{
				string[] array2 = array[j].Split('|');
				if (array2.Length == 2)
				{
					int key = int.Parse(array2[0]);
					int value2 = int.Parse(array2[1]);
					if (!mTemplateListRandomGang.ContainsKey(key))
					{
						mTemplateListRandomGang.Add(key, new Dictionary<int, Dictionary<long, int>>());
					}
					if (!mTemplateListRandomGang[key].ContainsKey(probabilityById))
					{
						mTemplateListRandomGang[key].Add(probabilityById, new Dictionary<long, int>());
					}
					mTemplateListRandomGang[key][probabilityById].Add(value.itemId, value2);
				}
				else if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("物品randomNpcGang配置格式错误,ItemPrototype.Id:{0}", value.itemId);
				}
			}
		}
	}

	public static void InitJingYuZhuXuanZeItems()
	{
		mTemplateList_JingYuZhuXuanZe.Clear();
		foreach (KeyValuePair<int, DaTingItems> mTemplate in DaTingItems.mTemplateList)
		{
			if (mTemplate.Value != null)
			{
				ItemPrototype itemPrototype = GetItemPrototype(mTemplate.Value.itemId);
				if (itemPrototype != null && mTemplate.Value.id >= 50000)
				{
					mTemplateList_JingYuZhuXuanZe[mTemplate.Key] = itemPrototype;
				}
			}
		}
	}

	public static string GetTableName()
	{
		return string.Format("{0}{1}", "item_base", AppGame.Instance.IsXiaNeJianHu ? "_xianejianghu" : (AppGame.Instance.IsZhenShiJiangHu ? "_zhenshijianghu" : (AppGame.Instance.IsDangMoJiangHu ? "_dangmojianghu" : "")));
	}

	public static ItemPrototype GetItemPrototype(long itemId)
	{
		if (mTemplateList.TryGetValue(itemId, out var value))
		{
			return value;
		}
		if (itemId != 0L)
		{
			DebugManager.ExDebugLogWarningFormat("ItemPrototype not find itemid =  " + itemId);
		}
		return null;
	}

	public static ItemPrototype GetItemBySpellId(long spellId)
	{
		foreach (KeyValuePair<long, ItemPrototype> mTemplate in mTemplateList)
		{
			if (mTemplate.Value.miscvalue1 == spellId.ToString())
			{
				return mTemplate.Value;
			}
		}
		return null;
	}

	public static List<ItemPrototype> GetItem(int type, int subtype)
	{
		List<ItemPrototype> list = new List<ItemPrototype>();
		foreach (KeyValuePair<long, ItemPrototype> mTemplate in mTemplateList)
		{
			if (mTemplate.Value.type == type && mTemplate.Value.subType == subtype)
			{
				list.Add(mTemplate.Value);
			}
		}
		return list;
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

	public static Sprite GetIcon(long itemid)
	{
		if (mTemplateList.TryGetValue(itemid, out var value))
		{
			return Tools.GetIconSprite(IconType.IT_ITEM, value.icon);
		}
		return null;
	}

	public static Sprite GetIcon(ItemPrototype proto)
	{
		if (proto != null)
		{
			return Tools.GetIconSprite(IconType.IT_ITEM, proto.icon);
		}
		return null;
	}

	public static string GetBaseDescStr(long itemId, bool mbUseQuaColor = true)
	{
		ItemPrototype itemPrototype = GetItemPrototype(itemId);
		if (itemPrototype != null)
		{
			string stringLangById = DataManager.GetStringLangById(itemPrototype.baseDescId);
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

	public static int GetCost(long itemId)
	{
		int num = 0;
		ItemPrototype itemPrototype = GetItemPrototype(itemId);
		if (itemPrototype != null)
		{
			num = itemPrototype.cost;
			ShopProto infoByItemId = ShopProto.GetInfoByItemId(itemId);
			if (infoByItemId != null)
			{
				string condition = infoByItemId.condition;
				if (!string.IsNullOrEmpty(condition) && condition.StartsWith("0&2"))
				{
					num = (int)((float)num * 0.8f);
				}
			}
		}
		return num;
	}

	public string GetSourceDes()
	{
		string text = "";
		if (ModId != 0)
		{
			text = (Tools.IsStrAvailable(sourceDes) ? sourceDes : "");
		}
		else
		{
			long.TryParse(sourceDes, out var result);
			text = (Tools.IsStrAvailable(Stringlang.GetStr(result)) ? Stringlang.GetStr(result) : "");
			if (AppGame.Instance.m_MobileTest)
			{
				text = (Tools.IsStrAvailable(source_mobile) ? source_mobile : text);
			}
		}
		return text;
	}

	public static float GetCostFactor(long itemId)
	{
		float result = 1f;
		ItemPrototype itemPrototype = GetItemPrototype(itemId);
		if (itemPrototype == null)
		{
			return result;
		}
		switch ((_CLASS)itemPrototype.type)
		{
		case _CLASS.C_EQUIP:
			if (itemPrototype.subType == 1)
			{
				result = 1.1f;
			}
			else if ((itemPrototype.subType >= 2) & (itemPrototype.subType <= 4))
			{
				result = 1.2f;
			}
			else if ((itemPrototype.subType >= 5) & (itemPrototype.subType <= 8))
			{
				result = 1.3f;
			}
			break;
		case _CLASS.C_USEABLE:
			if (itemPrototype.subType <= 6)
			{
				result = 1.2f;
			}
			else if (itemPrototype.subType > 6 && itemPrototype.subType != 15 && itemPrototype.subType != 8 && itemPrototype.subType != 16)
			{
				result = 1.3f;
			}
			else if (itemPrototype.subType == 15 || itemPrototype.subType == 8 || itemPrototype.subType == 16)
			{
				result = 1.5f;
			}
			else if (itemPrototype.subType == 3)
			{
				result = 1.1f;
			}
			break;
		case _CLASS.C_MATERIAL:
			result = 1.2f;
			break;
		case _CLASS.C_QUEST:
			result = 1.5f;
			break;
		}
		return result;
	}

	public static float GetGouMaiFactor(long itemId)
	{
		float result = 0f;
		ItemPrototype itemPrototype = GetItemPrototype(itemId);
		if (itemPrototype == null)
		{
			return result;
		}
		switch ((_CLASS)itemPrototype.type)
		{
		case _CLASS.C_EQUIP:
			result = 0.5f;
			break;
		case _CLASS.C_USEABLE:
			switch ((_SUB_CLASS)itemPrototype.subType)
			{
			case _SUB_CLASS.SC_PENDANT:
			case _SUB_CLASS.SC_TGT_CGL:
			case _SUB_CLASS.SC_MIJINODEWordEntry_DAN_YAO:
				result = 0.2f;
				break;
			case _SUB_CLASS.SC_BELT:
			case _SUB_CLASS.SC_RING:
			case _SUB_CLASS.SC_NECKLACE:
				result = 0.5f;
				break;
			case _SUB_CLASS.SC_TRESURE:
			case _SUB_CLASS.SC_QINGGONG_UPGRADE:
			case _SUB_CLASS.SC_MIJI_UPGRADE:
				result = 1f;
				break;
			}
			break;
		case _CLASS.C_MATERIAL:
			result = 0f;
			break;
		case _CLASS.C_QUEST:
			result = 1f;
			break;
		}
		return result;
	}

	public static float GetDaTingFactor(long itemId)
	{
		float result = 1f;
		ItemPrototype itemPrototype = GetItemPrototype(itemId);
		if (itemPrototype == null)
		{
			return result;
		}
		switch ((_CLASS)itemPrototype.type)
		{
		case _CLASS.C_EQUIP:
			result = 1.4f;
			break;
		case _CLASS.C_USEABLE:
			switch ((_SUB_CLASS)itemPrototype.subType)
			{
			case _SUB_CLASS.SC_PENDANT:
			case _SUB_CLASS.SC_TGT_CGL:
			case _SUB_CLASS.SC_MIJINODEWordEntry_DAN_YAO:
				result = 1f;
				break;
			case _SUB_CLASS.SC_BELT:
			case _SUB_CLASS.SC_RING:
			case _SUB_CLASS.SC_NECKLACE:
				result = 1.4f;
				break;
			case _SUB_CLASS.SC_TRESURE:
			case _SUB_CLASS.SC_QINGGONG_UPGRADE:
			case _SUB_CLASS.SC_MIJI_UPGRADE:
				result = 2f;
				break;
			}
			break;
		case _CLASS.C_MATERIAL:
			result = 1f;
			break;
		case _CLASS.C_QUEST:
			result = 2f;
			break;
		}
		return result;
	}

	public static int GetRecyclePrice(long itemId)
	{
		int result = 0;
		ItemPrototype itemPrototype = GetItemPrototype(itemId);
		if (itemPrototype != null)
		{
			result = ((itemPrototype.type != 6 || itemPrototype.subType != 4) ? ((int)((float)itemPrototype.cost * 0.3f)) : (itemPrototype.cost * 2));
		}
		return result;
	}
}
