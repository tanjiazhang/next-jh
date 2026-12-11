using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Excalibur;
using UnityEngine;

namespace SweetPotato;

public class DataMgr : Singleton<DataMgr>
{
	public delegate bool ConditionCheck(long id);

	public class RegisterType
	{
		public Type ProtoType { get; set; }

		public int Begin_ModReserveId { get; set; }

		public LoadMod loadCSV { get; set; }

		public RegisterType(Type protoType, LoadMod loadCSV, int ModReserveId)
		{
			Begin_ModReserveId = ModReserveId;
			this.loadCSV = loadCSV;
			ProtoType = protoType;
			FieldInfo field = protoType.GetField("Begin_ModReserveId", BindingFlags.Static | BindingFlags.Public);
			if (field != null)
			{
				field.SetValue(null, Begin_ModReserveId);
			}
		}

		public void ClearData()
		{
			MethodInfo method = ProtoType.GetMethod("ClearModData", BindingFlags.Static | BindingFlags.Public);
			if (method != null)
			{
				method.Invoke(null, new object[0]);
			}
		}
	}

	public struct CsvStaticMethods
	{
		public Action<int> PreLoad { get; set; }

		public Action<string[]> CreateFromCsvRow { get; set; }

		public Action PostLoad { get; set; }

		public bool HasAllMethods
		{
			get
			{
				if (PreLoad != null && CreateFromCsvRow != null)
				{
					return PostLoad != null;
				}
				return false;
			}
		}

		public bool HasAnyMethod
		{
			get
			{
				if (PreLoad == null && CreateFromCsvRow == null)
				{
					return PostLoad != null;
				}
				return true;
			}
		}
	}

	private GameSaving.GAME_TYPE curGameType = GameSaving.GAME_TYPE.GT_ZHENSHI;

	private int csvpos;

	public Dictionary<string, RegisterType> RegisterDir = new Dictionary<string, RegisterType>();

	private int InitCharacterLine = -1;

	private Dictionary<int, string> modLoads = new Dictionary<int, string>();

	public string GetModPath(int modid)
	{
		modLoads.TryGetValue(modid, out var value);
		return value;
	}

	public static void ConditionMakeInt64(int modId, ref long id, ConditionCheck cond)
	{
		if (cond(id))
		{
			MakeInt64(modId, ref id);
		}
	}

	public static void MakeInt64(int modId, ref long id)
	{
		if (id != 0L)
		{
			id = ((long)modId << 32) | id;
		}
	}

	public static long MakeInt64(int modId, int id)
	{
		return ((long)modId << 32) | id;
	}

	public static int GetModId(long id)
	{
		return (int)(id >> 32);
	}

	public static byte[] ReadFileToBytes(string filePath)
	{
		byte[] array = null;
		using FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
		using BinaryReader binaryReader = new BinaryReader(fileStream);
		return binaryReader.ReadBytes((int)fileStream.Length);
	}

	public static void Clear(Type type)
	{
		FieldInfo[] fields = type.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (FieldInfo fieldInfo in fields)
		{
			if (typeof(IDictionary).IsAssignableFrom(fieldInfo.FieldType))
			{
				if (fieldInfo.GetValue(null) is IDictionary dictionary)
				{
					dictionary.Clear();
				}
			}
			else if (typeof(IList).IsAssignableFrom(fieldInfo.FieldType) && fieldInfo.GetValue(null) is IList list)
			{
				list.Clear();
			}
		}
	}

	public bool ReadCsvLine(ref byte[] bs, out string str)
	{
		str = "";
		for (int i = csvpos; i < bs.Length; i++)
		{
			if (bs[i] == 10 && i > csvpos)
			{
				str = Encoding.UTF8.GetString(bs, csvpos, i - csvpos);
				csvpos = i + 1;
				return true;
			}
		}
		return false;
	}

	public DataMgr()
	{
		Init();
	}

	private new void Init()
	{
		GameSaving.GAME_TYPE gAME_TYPE = AppGame.Instance.CurGameType;
		AppGame.Instance.CurGameType = GameSaving.GAME_TYPE.GT_NONE;
		RegisterDir.Add(SpawnPointPrototype.GetTableName(), new RegisterType(typeof(SpawnPointPrototype), SpawnPointPrototype.LoadCSV, 0));
		RegisterDir.Add(QuestPrototype.GetTableName(), new RegisterType(typeof(QuestPrototype), QuestPrototype.LoadCSV, 10000000));
		RegisterDir.Add(ClientScriptsDef.GetTableName(), new RegisterType(typeof(ClientScriptsDef), ClientScriptsDef.LoadCSV, 10000000));
		RegisterDir.Add(NpcPrototype.GetTableName(), new RegisterType(typeof(NpcPrototype), NpcPrototype.LoadCSV, 1000000));
		RegisterDir.Add(ConditionPrototype.GetTableName(), new RegisterType(typeof(ConditionPrototype), ConditionPrototype.LoadCSV, 10200000));
		RegisterDir.Add(Stringlang.GetTableName(), new RegisterType(typeof(Stringlang), Stringlang.LoadCSV, 1300000000));
		RegisterDir.Add(NpcInteract.GetTableName(), new RegisterType(typeof(NpcInteract), NpcInteract.LoadCSV, 1200000000));
		RegisterDir.Add(FormulaBaseAttri.GetTableName(), new RegisterType(typeof(FormulaBaseAttri), FormulaBaseAttri.LoadCSV, 5000000));
		RegisterDir.Add(MiJiPage.GetTableName(), new RegisterType(typeof(MiJiPage), MiJiPage.LoadCSV, 500000));
		RegisterDir.Add(MiJi_graph.GetTableName(), new RegisterType(typeof(MiJi_graph), MiJi_graph.LoadCSV, 500000000));
		RegisterDir.Add(MiJi_node.GetTableName(), new RegisterType(typeof(MiJi_node), MiJi_node.LoadCSV, 20000000));
		RegisterDir.Add(SpellPrototype.GetTableName(), new RegisterType(typeof(SpellPrototype), SpellPrototype.LoadCSV, 50000000));
		RegisterDir.Add(ItemPrototype.GetTableName(), new RegisterType(typeof(ItemPrototype), ItemPrototype.LoadCSV, 10000000));
		RegisterDir.Add(ItemEquip.GetTableName(), new RegisterType(typeof(ItemEquip), ItemEquip.LoadCSV, 10000000));
		RegisterDir.Add(WordEntry.GetTableName(), new RegisterType(typeof(WordEntry), WordEntry.LoadCSV, 300000000));
		RegisterDir.Add(Areatrigger.GetTableName(), new RegisterType(typeof(Areatrigger), Areatrigger.LoadCSV, 400000));
		RegisterDir.Add(ShopProto.GetTableName(), new RegisterType(typeof(ShopProto), ShopProto.LoadCSV, 300000000));
		RegisterDir.Add(NpcAttriDynamic.GetTableName(), new RegisterType(typeof(NpcAttriDynamic), NpcAttriDynamic.LoadCSV, 1000000));
		RegisterDir.Add(NpcFight.GetTableName(), new RegisterType(typeof(NpcFight), NpcFight.LoadCSV, 1000000));
		RegisterDir.Add(Dialoguelist.GetTableName(), new RegisterType(typeof(Dialoguelist), Dialoguelist.LoadCSV, 1300000000));
		RegisterDir.Add(Loot_items.GetTableName(), new RegisterType(typeof(Loot_items), Loot_items.LoadCSV, 300000000));
		AppGame.Instance.CurGameType = gAME_TYPE;
	}

	public void ReInitCSVData()
	{
		if (curGameType != AppGame.Instance.CurGameType)
		{
			curGameType = AppGame.Instance.CurGameType;
			ReloadDBData();
		}
	}

	public void ReInitCSVData2()
	{
		Clear(typeof(ItemPrototype));
		Clear(typeof(FormulaBaseAttri));
		Clear(typeof(WordEntry));
		Dictionary<string, Type> dictionary = new Dictionary<string, Type>();
		dictionary.Add(ItemPrototype.GetTableName(), typeof(ItemPrototype));
		dictionary.Add(FormulaBaseAttri.GetTableName(), typeof(FormulaBaseAttri));
		dictionary.Add(WordEntry.GetTableName(), typeof(WordEntry));
		LoadDB(dictionary);
	}

	public static void ForeachClearDictionary<T>(Dictionary<long, T> dir)
	{
		List<long> list = new List<long>();
		foreach (KeyValuePair<long, T> item in dir)
		{
			if (GetModId(item.Key) != 0)
			{
				list.Add(item.Key);
			}
		}
		foreach (long item2 in list)
		{
			dir.Remove(item2);
		}
	}

	public static void EnsureCapacityictionary<T>(ref Dictionary<long, T> dir, int allCnt)
	{
		if (allCnt <= 0)
		{
			allCnt = 16;
		}
		if (dir == null)
		{
			dir = new Dictionary<long, T>(allCnt);
		}
		else
		{
			dir.EnsureCapacity(allCnt);
		}
	}

	private void ReloadDBData()
	{
		Clear(typeof(AchievementTrigger));
		Clear(typeof(AttributeAdditionInfo));
		Clear(typeof(DaZuoInfo));
		Clear(typeof(FormulaBaseAttri));
		Clear(typeof(ItemPrototype));
		Clear(typeof(JingMai_node));
		Clear(typeof(LivingAssemblyConfig));
		Clear(typeof(Loot_items));
		Clear(typeof(MiJi_node));
		Clear(typeof(NpcAttriDynamic));
		Clear(typeof(NpcRankProptype));
		Clear(typeof(ShopProto));
		Clear(typeof(SpellEffect));
		Clear(typeof(SpellPrototype));
		Clear(typeof(WordEntry));
		Clear(typeof(Areatrigger));
		Clear(typeof(NpcFight));
		Clear(typeof(ConditionPrototype));
		Clear(typeof(QuestPrototype));
		Clear(typeof(SpawnPointPrototype));
		Clear(typeof(NpcPrototype));
		Clear(typeof(Dialoguelist));
		Clear(typeof(NpcInteract));
		Clear(typeof(GuanQiaInfo));
		Clear(typeof(GuanQiaEnemy));
		Dictionary<string, Type> dictionary = new Dictionary<string, Type>();
		dictionary.Add(AchievementTrigger.GetTableName(), typeof(AchievementTrigger));
		dictionary.Add(AttributeAdditionInfo.GetTableName(), typeof(AttributeAdditionInfo));
		dictionary.Add(DaZuoInfo.GetTableName(), typeof(DaZuoInfo));
		dictionary.Add(FormulaBaseAttri.GetTableName(), typeof(FormulaBaseAttri));
		dictionary.Add(ItemPrototype.GetTableName(), typeof(ItemPrototype));
		dictionary.Add(JingMai_node.GetTableName(), typeof(JingMai_node));
		dictionary.Add(LivingAssemblyConfig.GetTableName(), typeof(LivingAssemblyConfig));
		dictionary.Add(Loot_items.GetTableName(), typeof(Loot_items));
		dictionary.Add(MiJi_node.GetTableName(), typeof(MiJi_node));
		dictionary.Add(NpcAttriDynamic.GetTableName(), typeof(NpcAttriDynamic));
		dictionary.Add(NpcRankProptype.GetTableName(), typeof(NpcRankProptype));
		dictionary.Add(ShopProto.GetTableName(), typeof(ShopProto));
		dictionary.Add(SpellEffect.GetTableName(), typeof(SpellEffect));
		dictionary.Add(SpellPrototype.GetTableName(), typeof(SpellPrototype));
		dictionary.Add(WordEntry.GetTableName(), typeof(WordEntry));
		dictionary.Add(Areatrigger.GetTableName(), typeof(Areatrigger));
		dictionary.Add(NpcFight.GetTableName(), typeof(NpcFight));
		dictionary.Add(ConditionPrototype.GetTableName(), typeof(ConditionPrototype));
		dictionary.Add(QuestPrototype.GetTableName(), typeof(QuestPrototype));
		dictionary.Add(SpawnPointPrototype.GetTableName(), typeof(SpawnPointPrototype));
		dictionary.Add(NpcPrototype.GetTableName(), typeof(NpcPrototype));
		dictionary.Add(Dialoguelist.GetTableName(), typeof(Dialoguelist));
		dictionary.Add(NpcInteract.GetTableName(), typeof(NpcInteract));
		dictionary.Add(GuanQiaInfo.GetTableName(), typeof(GuanQiaInfo));
		dictionary.Add(GuanQiaEnemy.GetTableName(), typeof(GuanQiaEnemy));
		LoadDB(dictionary);
		Loot_items.CheckGroup();
		ConditionPrototype.OnLoadFinish();
		QuestPrototype.OnLoadFinish();
	}

	public void ReInitCharacterLineCSV()
	{
		if (WorldManager.Instance.GetCharacterLine() != InitCharacterLine)
		{
			InitCharacterLine = WorldManager.Instance.GetCharacterLine();
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			Debuger.Log("ReInitCharacterLineCSV start");
			NpcFight.ClearData();
			NpcAttriDynamic.ClearData();
			Areatrigger.ClearData();
			NpcPrototype.ClearData();
			ItemPrototype.ClearData();
			Dictionary<string, Type> dictionary = new Dictionary<string, Type>();
			dictionary.Clear();
			dictionary.Add(NpcPrototype.GetTableName(), typeof(NpcPrototype));
			dictionary.Add(Areatrigger.GetTableName(), typeof(Areatrigger));
			dictionary.Add(NpcAttriDynamic.GetTableName(), typeof(NpcAttriDynamic));
			dictionary.Add(NpcFight.GetTableName(), typeof(NpcFight));
			dictionary.Add(ItemPrototype.GetTableName(), typeof(ItemPrototype));
			LoadDB(dictionary);
			ItemPrototype.InitRandomItems();
			ItemPrototype.InitJingYuZhuXuanZeItems();
			GC.Collect(0, GCCollectionMode.Optimized);
			stopwatch.Stop();
			if (Debuger.EnableLog)
			{
				Debuger.LogFormat("LoadDB cost {0}ms", stopwatch.ElapsedMilliseconds);
			}
		}
	}

	public void LoadModData()
	{
		foreach (KeyValuePair<long, Areatrigger> mTemplate in Areatrigger.mTemplateList)
		{
			if (mTemplate.Value.ModId != 0 && WorldManager.Instance.GetEntity(mTemplate.Key) == null && mTemplate.Value.bSave == 1)
			{
				AreaTriggerEntity areaTriggerEntity = new AreaTriggerEntity();
				areaTriggerEntity.guid = mTemplate.Value.id;
				areaTriggerEntity.tempid = mTemplate.Value.id;
				areaTriggerEntity.count = mTemplate.Value.triggerCount;
				areaTriggerEntity.m_EntityType = EntityType.P_TRIGGER;
				areaTriggerEntity.saveMapid = mTemplate.Value.mapID;
				areaTriggerEntity.isActive = mTemplate.Value.isactive == 1;
				WorldManager.Instance.AddEntity(areaTriggerEntity.guid, areaTriggerEntity);
			}
		}
		foreach (KeyValuePair<long, NpcPrototype> mTemplate2 in NpcPrototype.mTemplateList)
		{
			if (mTemplate2.Value.ModId != 0 && WorldManager.Instance.GetEntity(mTemplate2.Key) == null && (mTemplate2.Value.NpcType == NpcPrototype.NPC_TYPE.NT_GLOBAL || mTemplate2.Value.NpcType == NpcPrototype.NPC_TYPE.NT_LOCAL))
			{
				EntityFactory.CreateEntity(mTemplate2.Key, mTemplate2.Key);
			}
		}
	}

	public void ClearModDB()
	{
		if (modLoads.Count == 0)
		{
			return;
		}
		modLoads.Clear();
		GameSaving.Instance.ModIdMax = 1;
		foreach (GameSaving.ModID useModel in GameSaving.Instance.useModels)
		{
			useModel.modId = 0;
		}
		foreach (KeyValuePair<string, RegisterType> item in RegisterDir)
		{
			item.Value.ClearData();
		}
	}

	public void LoadPlayerMod(int modId, string dataName)
	{
		if (modLoads.ContainsKey(modId))
		{
			return;
		}
		byte[] bs = null;
		try
		{
			string path = $"{dataName}/db1_Mod.txt";
			if (!File.Exists(path))
			{
				return;
			}
			modLoads.Add(modId, dataName);
			bs = File.ReadAllBytes(path);
		}
		catch (Exception ex)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("loaddb from streamingAssetsPath error : {0}", ex);
			}
		}
		csvpos = 0;
		string str;
		while (ReadCsvLine(ref bs, out str))
		{
			string[] array = str.Split('|');
			if (array.Length != 2)
			{
				break;
			}
			TestManagedHeap.GetUsedsizeMemory();
			int result = 0;
			int.TryParse(array[1], out result);
			string text = array[0];
			if (!RegisterDir.TryGetValue(text, out var value) || result == 0)
			{
				for (int i = 0; i < result; i++)
				{
					ReadCsvLine(ref bs, out var _);
				}
				continue;
			}
			try
			{
				if (text.Equals(ItemPrototype.GetTableName()) && !RoleBagDataModel.m_bSetAllItemBaseData)
				{
					RoleBagDataModel.m_AllItemBase = new List<Item>();
				}
				for (int j = 0; j < result; j++)
				{
					if (ReadCsvLine(ref bs, out var str3))
					{
						string[] array2 = str3.Split('#');
						value.loadCSV(modId, array2);
					}
					else if (Debuger.EnableLog)
					{
						Debuger.LogError("DB 读取错误，请检查");
					}
				}
			}
			catch (Exception exception)
			{
				UnityEngine.Debug.LogException(exception);
				if (Debuger.EnableLog)
				{
					Debuger.LogError("table name:" + array[0] + " DB 读取错误");
				}
			}
		}
		GC.Collect(0, GCCollectionMode.Optimized);
		foreach (KeyValuePair<long, ConditionPrototype> mTemplate in ConditionPrototype.mTemplateList)
		{
			_ = mTemplate;
		}
	}

	public long calcMemorySize<T, V>(Dictionary<T, V> dic)
	{
		long num = 0L;
		foreach (KeyValuePair<T, V> item in dic)
		{
			num += MemoryMeasurementUtility.Calculate(item.Value).TotalMemory;
		}
		return num;
	}

	public long calcMemorySizeShop(Dictionary<int, Dictionary<int, MenPaiShopTable>> shop)
	{
		long num = 0L;
		foreach (KeyValuePair<int, Dictionary<int, MenPaiShopTable>> item in shop)
		{
			foreach (KeyValuePair<int, MenPaiShopTable> item2 in item.Value)
			{
				num += MemoryMeasurementUtility.Calculate(item2.Value).TotalMemory;
			}
		}
		return num;
	}

	public long calcMemorySizeDic3<T1, T2>(Dictionary<T1, List<T2>> shop)
	{
		long num = 0L;
		foreach (KeyValuePair<T1, List<T2>> item in shop)
		{
			foreach (T2 item2 in item.Value)
			{
				num += MemoryMeasurementUtility.Calculate(item2).TotalMemory;
			}
		}
		return num;
	}

	public long calcMemorySizeDic4<T1, T2, T3>(Dictionary<T1, Dictionary<T2, List<T3>>> shop)
	{
		long num = 0L;
		foreach (KeyValuePair<T1, Dictionary<T2, List<T3>>> item in shop)
		{
			foreach (KeyValuePair<T2, List<T3>> item2 in item.Value)
			{
				foreach (T3 item3 in item2.Value)
				{
					num += MemoryMeasurementUtility.Calculate(item3).TotalMemory;
				}
			}
		}
		return num;
	}

	public long calcMemorySizeList<T>(List<T> team)
	{
		long num = 0L;
		foreach (T item in team)
		{
			num += MemoryMeasurementUtility.Calculate(item).TotalMemory;
		}
		return num;
	}

	public long calcMemorySizeDic2<T1, T2, T3>(Dictionary<T1, Dictionary<T2, T3>> dic)
	{
		long num = 0L;
		foreach (KeyValuePair<T1, Dictionary<T2, T3>> item in dic)
		{
			foreach (KeyValuePair<T2, T3> item2 in item.Value)
			{
				num += MemoryMeasurementUtility.Calculate(item2.Value).TotalMemory;
			}
		}
		return num;
	}

	public void calcCsvMemorySize()
	{
		Dictionary<string, long> obj = new Dictionary<string, long>
		{
			["MapInfo"] = calcMemorySize(MapInfo.mTemplateList),
			["ResoureNode"] = calcMemorySize(ResoureNode.mTemplateList),
			["NpcInteract"] = calcMemorySize(NpcInteract.mTemplateList),
			["RandomTalk"] = calcMemorySize(RandomTalk.mTemplateList),
			["ClientScriptsDef"] = calcMemorySize(ClientScriptsDef.mTemplateList),
			["Dialoguelist"] = calcMemorySize(Dialoguelist.mTemplateList),
			["Stringlang"] = calcMemorySize(Stringlang.mTemplateList),
			["SpellPrototype"] = calcMemorySize(SpellPrototype.mTemplateList),
			["WordEntry"] = calcMemorySize(WordEntry.mTemplateList),
			["WordEntryType"] = calcMemorySize(WordEntryType.mTemplateList),
			["PianXiang"] = calcMemorySize(PianXiang.mTemplateList),
			["SpellEffect"] = calcMemorySize(SpellEffect.mTemplateList),
			["PlayerPrototype"] = calcMemorySize(PlayerPrototype.mTemplateList),
			["QuestPrototype"] = calcMemorySize(QuestPrototype.mTemplateList),
			["QuestJieMi"] = calcMemorySize(QuestJieMi.mTemplateList),
			["ChuanWen"] = calcMemorySize(ChuanWen.mTemplateList),
			["Talentprotype"] = calcMemorySize(Talentprotype.mTemplateList),
			["ItemPrototype"] = calcMemorySize(ItemPrototype.mTemplateList),
			["ItemEquip"] = calcMemorySize(ItemEquip.mTemplateList),
			["ItemShenBing"] = calcMemorySize(ItemShenBing.mTemplateList),
			["Loot_items"] = calcMemorySize(Loot_items.mTemplateList),
			["Loot_dynamic"] = calcMemorySize(Loot_dynamic.mTemplateList),
			["Loot_steal"] = calcMemorySize(Loot_steal.mTemplateList),
			["ShopProto"] = calcMemorySize(ShopProto.mTemplateList),
			["KeywordFilter"] = calcMemorySize(KeywordFilter.mTemplateList),
			["CaijiTalk"] = calcMemorySize(CaijiTalk.mTemplateList),
			["MiJiPage"] = calcMemorySize(MiJiPage.mTemplateList),
			["MiJi_graph"] = calcMemorySize(MiJi_graph.mTemplateList),
			["MiJi_node"] = calcMemorySize(MiJi_node.mTemplateList),
			["QingGong_graph"] = calcMemorySize(QingGong_graph.mTemplateList),
			["QingGong_node"] = calcMemorySize(QingGong_node.mTemplateList),
			["LianZhao_graph"] = calcMemorySize(LianZhao_graph.mTemplateList),
			["LianZhao_node"] = calcMemorySize(LianZhao_node.mTemplateList),
			["GameEnd"] = calcMemorySize(GameEnd.mTemplateList),
			["MenPai"] = calcMemorySize(MenPai.mTemplateList),
			["MenPaiSoldier"] = calcMemorySize(MenPaiSoldier.mTemplateList),
			["MenPaiPaiBie"] = calcMemorySize(MenPaiPaiBie.m_MenPaiPaiBieTable),
			["MenPaiQuestProtype"] = calcMemorySize(MenPaiQuestProtype.mTemplateList),
			["MenPaiPeiFangProtype"] = calcMemorySize(MenPaiPeiFangProtype.mTemplateList),
			["MenPaiTalent"] = calcMemorySize(MenPaiTalent.mTemplateList),
			["MenPaiTalentGroup"] = calcMemorySize(MenPaiTalentGroup.mTemplateList),
			["MenPaiBuildProtype"] = calcMemorySize(MenPaiBuildProtype.mTemplateList),
			["MenPaiLivingRatio"] = calcMemorySize(MenPaiLivingRatio.mTemplateList),
			["MenPaiRdm"] = calcMemorySize(MenPaiRdm.mTemplateList),
			["MenPaiShopTable"] = calcMemorySizeShop(MenPaiShopTable.MMenPaiShopDic),
			["RandomQuestion"] = calcMemorySize(RandomQuestion.mTemplateList),
			["MakerPlayerProtype"] = calcMemorySize(MakerPlayerProtype.mTemplateList),
			["BaseProbability"] = calcMemorySize(BaseProbability.mTemplateList),
			["GirlsGroup"] = calcMemorySize(GirlsGroup.mTemplateList),
			["end_img"] = calcMemorySize(end_img.mTemplateList),
			["DLCPrototype"] = calcMemorySize(DLCPrototype.mTemplateList),
			["PlayerChoose"] = calcMemorySizeDic3(PlayerChoose.mTemplateList),
			["ConditionPrototype"] = calcMemorySize(ConditionPrototype.mTemplateList),
			["ConditionNpcAnimPrototype"] = calcMemorySize(ConditionNpcAnimPrototype.mTemplateList),
			["ConditionShowAnimPrototype"] = calcMemorySize(ConditionShowAnimPrototype.mTemplateList),
			["RelationShip"] = calcMemorySize(RelationShip.mTemplateList),
			["DemolishObject"] = calcMemorySize(DemolishObject.mTemplateList),
			["RandomName"] = calcMemorySize(RandomName.mTemplateList),
			["RandomHeadIcon"] = calcMemorySize(RandomHeadIcon.mTemplateList),
			["WayPoint"] = calcMemorySize(WayPoint.mTemplateList),
			["WayPointEvent"] = calcMemorySize(WayPointEvent.mTemplateList),
			["NpcFight"] = calcMemorySize(NpcFight.mTemplateList),
			["NpcTeam"] = calcMemorySizeList(NpcTeam.mTemplateList),
			["NpcTeamSect"] = calcMemorySize(NpcTeamSect.mTemplateList),
			["NpcTeamRelation"] = calcMemorySizeList(NpcTeamRelation.mTemplateList),
			["NpcTeamInfo"] = calcMemorySize(NpcTeamInfo.mTemplateList),
			["NpcSpellContainer"] = calcMemorySize(NpcSpellContainer.mTemplateList),
			["NpcEnvironmentSound"] = calcMemorySize(NpcEnvironmentSound.mTemplateList),
			["NpcXiuXianAnim"] = calcMemorySize(NpcXiuXianAnim.mTemplateList),
			["NpcAttriDynamic"] = calcMemorySize(NpcAttriDynamic.mTemplateList),
			["NpcAttriDynamicExtralTemplete"] = calcMemorySize(NpcAttriDynamicExtralTemplete.mTemplateList),
			["NpcAttriDynamicExtralJingYingBossTemplete"] = calcMemorySizeDic2(NpcAttriDynamicExtralJingYingBossTemplete.mTemplateList),
			["NpcSpellDynamic"] = calcMemorySize(NpcSpellDynamic.mTemplateList),
			["NpcPrototypeBase"] = calcMemorySize(NpcPrototypeBase.mTemplateList),
			["FormulaBaseAttri"] = calcMemorySize(FormulaBaseAttri.mTemplateList),
			["JingMai_graph"] = calcMemorySize(JingMai_graph.mTemplateList),
			["JingMai_node"] = calcMemorySize(JingMai_node.mTemplateList),
			["JingMai_ZhouTianEffect"] = calcMemorySize(JingMai_ZhouTianEffect.templateDict),
			["JingMai_node_zhoutian"] = calcMemorySize(JingMai_node_zhoutian.mTemplateList),
			["Guantongprotype"] = calcMemorySizeDic3(Guantongprotype.xinfaCountTemplateListDir),
			["JingMai_node_pos"] = calcMemorySize(JingMai_node_pos.mTemplateList),
			["JingJie_graph"] = calcMemorySize(JingJie_graph.mTemplateList),
			["JingJie_node"] = calcMemorySize(JingJie_node.mTemplateList),
			["JingJie_node_pos"] = calcMemorySize(JingJie_node_pos.mTemplateList),
			["SpellComb"] = calcMemorySize(SpellComb.mTemplateList),
			["LoadingItemProto"] = calcMemorySize(LoadingItemProto.mTemplateList),
			["LoadingTips"] = calcMemorySize(LoadingTips.mTemplateList),
			["LivingAssemblyConfig"] = calcMemorySize(LivingAssemblyConfig.mTemplateList),
			["LivingAssemblyskillGrouthDefine"] = calcMemorySize(LivingAssemblyskillGrouthDefine.mTemplateList),
			["AttributeAdditionInfo"] = calcMemorySize(AttributeAdditionInfo.mTemplateList),
			["teleport_spot"] = calcMemorySize(teleport_spot.mTemplateList),
			["Areatrigger"] = calcMemorySize(Areatrigger.mTemplateList),
			["NpcPrototype"] = calcMemorySize(NpcPrototype.mTemplateList),
			["born_points"] = calcMemorySize(born_points.mTemplateList),
			["SpawnPointPrototype"] = calcMemorySize(SpawnPointPrototype.mTemplateList),
			["ChronicleProtoType"] = calcMemorySize(ChronicleProtoType.mTemplateList),
			["ChuanWenProtoType"] = calcMemorySize(ChuanWenProtoType.mTemplateList),
			["RandomEventsProtoType"] = calcMemorySize(RandomEventsProtoType.mTemplateList),
			["Horoscope"] = calcMemorySize(Horoscope.mTemplateList),
			["KeyList"] = calcMemorySize(KeyList.mTemplateList),
			["RTTCamData"] = calcMemorySize(RTTCamData.mTemplateList),
			["StuntPrototype"] = calcMemorySize(StuntPrototype.mTemplateList),
			["EntrustEventPrototype"] = calcMemorySize(EntrustEventPrototype.mTemplateList),
			["EntrustPrototype"] = calcMemorySize(EntrustPrototype.mTemplateList),
			["Gift"] = calcMemorySize(Gift.mTemplateList),
			["MapAreaPrototype"] = calcMemorySize(MapAreaPrototype.mTemplateList),
			["SystemIntroduce"] = calcMemorySize(SystemIntroduce.mTemplateList),
			["XuanShangPrototype"] = calcMemorySize(XuanShangPrototype.mTemplateList),
			["XuanShangEventGroupPrototype"] = calcMemorySize(XuanShangEventGroupPrototype.mTemplateList),
			["XuanShangBangPrototype"] = calcMemorySize(XuanShangBangPrototype.mTemplateList),
			["EntrustEventPointPrototype"] = calcMemorySize(EntrustEventPointPrototype.mTemplateList),
			["TeleportTrans"] = calcMemorySize(TeleportTrans.mTemplateList),
			["MailRelation"] = calcMemorySize(MailRelation.mTemplateList),
			["MailCondition"] = calcMemorySize(MailCondition.mTemplateList),
			["Mystique"] = calcMemorySize(Mystique.mTemplateList),
			["IdentityPrototype"] = calcMemorySize(IdentityPrototype.mTemplateList),
			["DaTingItems"] = calcMemorySize(DaTingItems.mTemplateList),
			["XunWenPrototype"] = calcMemorySize(XunWenPrototype.mTemplateList),
			["TuJianPrototype"] = calcMemorySize(TuJianPrototype.mTemplateList),
			["QingJiaoPrototype"] = calcMemorySize(QingJiaoPrototype.mTemplateList),
			["ShangChengPrototype"] = calcMemorySize(ShangChengPrototype.mTemplateList),
			["CardSkillInfo"] = calcMemorySizeDic4(LunDaoCardSkill.cardGroupInfo),
			["WordEntryTitle"] = calcMemorySize(WordEntryTitle.mTemplateList),
			["VersionChange"] = MemoryMeasurementUtility.CalculateDictionarySize(VersionChange.mTemplateDir),
			["ShowItemTrigger"] = MemoryMeasurementUtility.CalculateDictionarySize(ShowItemView.showItemTrigger),
			["YingDaoPrototype"] = calcMemorySize(YingDaoPrototype.mTemplateList),
			["TipItemTrigger"] = MemoryMeasurementUtility.CalculateDictionarySize(TriggerTipManager.AllTriggerTips),
			["NpcChongWuPrototype"] = MemoryMeasurementUtility.CalculateDictionarySize(NpcChongWuPrototype.mTemplateList),
			["MapAreaTitlePrototype"] = calcMemorySize(MapAreaTitlePrototype.mTemplateList),
			["MapAreaShiLiPrototype"] = MemoryMeasurementUtility.CalculateDictionarySize(MapAreaShiLiPrototype.mTemplateList),
			["FuBenPrototype"] = calcMemorySize(FuBenPrototype.mTemplateList),
			["AchievementTrigger"] = MemoryMeasurementUtility.CalculateDictionarySize(AchievementTrigger.mTemplateList),
			["DaZuoInfo"] = MemoryMeasurementUtility.CalculateDictionarySize(DaZuoInfo.mTemplateList),
			["JailInfo"] = MemoryMeasurementUtility.CalculateDictionarySize(JailInfo.mTemplateList),
			["JailTorture"] = calcMemorySize(JailTorture.mTemplateList),
			["GuanQiaInfo"] = calcMemorySize(GuanQiaInfo.mTemplateList),
			["GuanQiaEnemy"] = calcMemorySize(GuanQiaEnemy.mTemplateList),
			["MusicGameInfo"] = calcMemorySize(MusicGameInfo.mTemplateList),
			["WordEntryRandom"] = calcMemorySize(WordEntryRandom.mTemplateList),
			["WordEntryRandomType"] = calcMemorySize(WordEntryRandomType.mTemplateList),
			["NpcRankProptype"] = MemoryMeasurementUtility.CalculateDictionarySize(NpcRankProptype.mTemplateList),
			["GameObjectDamagePrototype"] = calcMemorySize(GameObjectDamagePrototype.mTemplateList),
			["mTemplateListMALE"] = MemoryMeasurementUtility.CalculateDictionarySize(RandomNameNew.mTemplateListMALE),
			["mTemplateListFEMAL"] = MemoryMeasurementUtility.CalculateDictionarySize(RandomNameNew.mTemplateListFEMAL),
			["MenPaiGongZiPrototype"] = calcMemorySize(MenPaiGongZiPrototype.mTemplateList),
			["MenPaiZhongMenDaBiPrototype"] = calcMemorySize(MenPaiZhongMenDaBiPrototype.mTemplateList),
			["EmojiPrototype"] = MemoryMeasurementUtility.CalculateDictionarySize(EmojiManager.emojiDir),
			["JueYingLouPrototype"] = calcMemorySize(JueYingLouPrototype.mTemplateList),
			["ItemMaPrototype"] = calcMemorySize(ItemMaPrototype.mTemplateList),
			["NanDu"] = calcMemorySize(NanDu.mTemplateList),
			["DLC_Prototype"] = calcMemorySize(DLC_Prototype.mTemplateList),
			["DLC_Prototype_Mobile"] = calcMemorySize(DLC_Prototype_Mobile.mTemplateList),
			["DLC_Data"] = calcMemorySize(DLC_Data.mTemplateList),
			["SpellSynthesis"] = calcMemorySize(SpellSynthesis.mTemplateList),
			["Anqi_Learn"] = calcMemorySize(Anqi_Learn.mTemplateList),
			["Anqi_Dazao"] = calcMemorySize(Anqi_Dazao.mTemplateList),
			["PVE_Data"] = calcMemorySize(PVE_Data.mTemplateList),
			["CustomDataInfo"] = MemoryMeasurementUtility.CalculateDictionarySize(CustomDataInfo.m_TemplateDict),
			["MenPaiEntrustPrototype"] = calcMemorySize(MenPaiEntrustPrototype.mTemplateList),
			["MenPaiFengLuPrototype"] = calcMemorySize(MenPaiFengLuPrototype.mTemplateList),
			["GameManualData"] = MemoryMeasurementUtility.CalculateDictionarySize(GameManualData.gameManualDatas),
			["GameManualClueData"] = calcMemorySize(GameManualClueData.gameManualClueDatas),
			["NpcConditionalDialogueData"] = calcMemorySize(NpcConditionalDialogueData.npcConditionalDialogueDatas),
			["BuildPrototype"] = calcMemorySize(BuildPrototype.mTemplateList),
			["Npc_ColorTitle"] = calcMemorySize(Npc_ColorTitle.mTemplateList),
			["ListenerSpellData"] = calcMemorySize(ListenerSpellData.m_AllData),
			["Npc_Mingwang"] = calcMemorySize(Npc_Mingwang.mTemplateList),
			["Npc_Mingwangbang"] = calcMemorySize(Npc_Mingwangbang.mTemplateList)
		};
		long num = 0L;
		foreach (KeyValuePair<string, long> item in obj)
		{
			Debuger.LogFormat("csv {0} memory size : {1} MB", item.Key, (float)item.Value * 1f / 1048576f);
			num += item.Value;
		}
		Debuger.LogFormat("csv all memory size : {0} MB", (float)num * 1f / 1048576f);
	}

	public void InitCSV2()
	{
		if (Debuger.EnableLog)
		{
			Debuger.Log("loaddb start");
		}
		TestManagedHeap.printMemory();
		long usedsizeMemory = TestManagedHeap.GetUsedsizeMemory();
		Clear(typeof(SectSystem));
		Clear(typeof(MapInfo));
		Clear(typeof(ResoureNode));
		Clear(typeof(NpcInteract));
		Clear(typeof(RandomTalk));
		Clear(typeof(ClientScriptsDef));
		Clear(typeof(Dialoguelist));
		Clear(typeof(Stringlang));
		Clear(typeof(SpellPrototype));
		Clear(typeof(WordEntry));
		Clear(typeof(WordEntryType));
		Clear(typeof(WordEntryTitle));
		Clear(typeof(PianXiang));
		Clear(typeof(SpellEffect));
		Clear(typeof(PlayerPrototype));
		Clear(typeof(QuestPrototype));
		Clear(typeof(QuestJieMi));
		Clear(typeof(ChuanWen));
		Clear(typeof(Talentprotype));
		Clear(typeof(ItemPrototype));
		Clear(typeof(ItemEquip));
		Clear(typeof(ItemShenBing));
		Clear(typeof(Loot_items));
		Clear(typeof(Loot_dynamic));
		Clear(typeof(Loot_steal));
		Clear(typeof(ShopProto));
		Clear(typeof(KeywordFilter));
		Clear(typeof(CaijiTalk));
		Clear(typeof(MiJiPage));
		Clear(typeof(MiJi_graph));
		Clear(typeof(MiJi_node));
		Clear(typeof(QingGong_graph));
		Clear(typeof(QingGong_node));
		Clear(typeof(LianZhao_graph));
		Clear(typeof(LianZhao_node));
		Clear(typeof(GameEnd));
		Clear(typeof(MenPai));
		Clear(typeof(MenPaiRdm));
		Clear(typeof(RandomQuestion));
		Clear(typeof(MakerPlayerProtype));
		Clear(typeof(BaseProbability));
		Clear(typeof(GirlsGroup));
		Clear(typeof(end_img));
		Clear(typeof(DLCPrototype));
		Clear(typeof(PlayerChoose));
		Clear(typeof(ConditionPrototype));
		Clear(typeof(ConditionNpcAnimPrototype));
		Clear(typeof(ConditionShowAnimPrototype));
		Clear(typeof(RelationShip));
		Clear(typeof(DemolishObject));
		Clear(typeof(RandomName));
		Clear(typeof(RandomHeadIcon));
		Clear(typeof(WayPoint));
		Clear(typeof(WayPointEvent));
		Clear(typeof(NpcFight));
		Clear(typeof(NpcTeam));
		Clear(typeof(NpcTeamSect));
		Clear(typeof(NpcTeamRelation));
		Clear(typeof(NpcTeamInfo));
		Clear(typeof(NpcSpellContainer));
		Clear(typeof(NpcXiuXianAnim));
		Clear(typeof(NpcEnvironmentSound));
		Clear(typeof(NpcAttriDynamic));
		Clear(typeof(NpcAttriDynamicExtralTemplete));
		Clear(typeof(NpcAttriDynamicExtralJingYingBossTemplete));
		Clear(typeof(NpcSpellDynamicGroup));
		Clear(typeof(NpcSpellDynamicName));
		Clear(typeof(NpcSpellDynamic));
		Clear(typeof(NpcPrototypeBaseRandom));
		Clear(typeof(NpcPrototypeBase));
		Clear(typeof(FormulaBaseAttri));
		Clear(typeof(JingMai_graph));
		Clear(typeof(JingMai_node));
		Clear(typeof(JingMai_node_pos));
		Clear(typeof(JingMai_ZhouTianEffect));
		Clear(typeof(JingMai_node_zhoutian));
		Clear(typeof(Guantongprotype));
		Clear(typeof(JingJie_graph));
		Clear(typeof(JingJie_node));
		Clear(typeof(JingJie_node_pos));
		Clear(typeof(SpellComb));
		Clear(typeof(LoadingItemProto));
		Clear(typeof(LoadingTips));
		Clear(typeof(LivingAssemblyConfig));
		Clear(typeof(LivingAssemblyskillGrouthDefine));
		Clear(typeof(AttributeAdditionInfo));
		Clear(typeof(teleport_spot));
		Clear(typeof(Areatrigger));
		Clear(typeof(NpcPrototype));
		Clear(typeof(born_points));
		Clear(typeof(SpawnPointPrototype));
		Clear(typeof(ChronicleProtoType));
		Clear(typeof(ChuanWenProtoType));
		Clear(typeof(RandomEventsProtoType));
		Clear(typeof(Horoscope));
		Clear(typeof(KeyList));
		Clear(typeof(RTTCamData));
		Clear(typeof(StuntPrototype));
		Clear(typeof(EntrustEventPrototype));
		Clear(typeof(EntrustPrototype));
		Clear(typeof(Gift));
		Clear(typeof(Npc_HaoGan));
		Clear(typeof(MapAreaPrototype));
		Clear(typeof(SystemIntroduce));
		Clear(typeof(XuanShangPrototype));
		Clear(typeof(XuanShangEventGroupPrototype));
		Clear(typeof(XuanShangBangPrototype));
		Clear(typeof(EntrustEventPointPrototype));
		Clear(typeof(TeleportTrans));
		Clear(typeof(MailRelation));
		Clear(typeof(MailCondition));
		Clear(typeof(Mystique));
		Clear(typeof(IdentityPrototype));
		Clear(typeof(DaTingItems));
		Clear(typeof(XunWenPrototype));
		Clear(typeof(TuJianPrototype));
		Clear(typeof(QingJiaoPrototype));
		Clear(typeof(ShangChengPrototype));
		Clear(typeof(CardSkillInfo));
		Clear(typeof(VersionChange));
		Clear(typeof(ShowItemTrigger));
		Clear(typeof(YingDaoPrototype));
		Clear(typeof(TipItemTrigger));
		Clear(typeof(NpcChongWuPrototype));
		Clear(typeof(MapAreaTitlePrototype));
		Clear(typeof(FuBenPrototype));
		Clear(typeof(AchievementTrigger));
		Clear(typeof(WordEntryRandom));
		Clear(typeof(WordEntryRandomType));
		Clear(typeof(NpcRankProptype));
		Clear(typeof(GameObjectDamagePrototype));
		Clear(typeof(MenPaiGongZiPrototype));
		Clear(typeof(MenPaiZhongMenDaBiPrototype));
		Clear(typeof(JueYingLouPrototype));
		Clear(typeof(EmojiPrototype));
		Clear(typeof(ItemMaPrototype));
		Clear(typeof(NanDu));
		Clear(typeof(DLC_Prototype));
		Clear(typeof(DLC_Prototype_Mobile));
		Clear(typeof(DLC_Data));
		Clear(typeof(GameManualData));
		Clear(typeof(GameManualClueData));
		Clear(typeof(NpcConditionalDialogueData));
		Clear(typeof(BuildPrototype));
		Clear(typeof(Npc_ColorTitle));
		Clear(typeof(ListenerSpellData));
		Clear(typeof(MenPaiQuestProtype));
		Clear(typeof(MenPaiTalent));
		Clear(typeof(Npc_Mingwang));
		Clear(typeof(Npc_Mingwangbang));
		Clear(typeof(LocalTextString));
		Clear(typeof(MenPaiSoldier));
		Clear(typeof(MenPaiPaiBie));
		Clear(typeof(MenPaiPeiFangProtype));
		Clear(typeof(MenPaiTalentGroup));
		Clear(typeof(MenPaiBuildProtype));
		Clear(typeof(MenPaiLivingRatio));
		Clear(typeof(MenPaiShopTable));
		Clear(typeof(NpcPrototype));
		Clear(typeof(MapAreaShiLiPrototype));
		Clear(typeof(DaZuoInfo));
		Clear(typeof(JailInfo));
		Clear(typeof(JailTorture));
		Clear(typeof(GuanQiaInfo));
		Clear(typeof(GuanQiaEnemy));
		Clear(typeof(MusicGameInfo));
		Clear(typeof(RandomNameNew));
		Clear(typeof(AIDialogPrototype));
		Clear(typeof(SpellSynthesis));
		Clear(typeof(Anqi_Learn));
		Clear(typeof(Anqi_Dazao));
		Clear(typeof(PVE_Data));
		Clear(typeof(CustomDataInfo));
		Clear(typeof(MenPaiEntrustPrototype));
		Clear(typeof(MenPaiFengLuPrototype));
		Clear(typeof(AuctionItemPrototype));
		Clear(typeof(Inherit));
		Clear(typeof(ItemTransform));
		Dictionary<string, Type> dictionary = new Dictionary<string, Type>();
		dictionary.Clear();
		dictionary.Add(MapInfo.GetTableName(), typeof(MapInfo));
		dictionary.Add(ResoureNode.GetTableName(), typeof(ResoureNode));
		dictionary.Add(NpcInteract.GetTableName(), typeof(NpcInteract));
		dictionary.Add(RandomTalk.GetTableName(), typeof(RandomTalk));
		dictionary.Add(ClientScriptsDef.GetTableName(), typeof(ClientScriptsDef));
		dictionary.Add(Dialoguelist.GetTableName(), typeof(Dialoguelist));
		dictionary.Add(Stringlang.GetTableName(), typeof(Stringlang));
		dictionary.Add(SpellPrototype.GetTableName(), typeof(SpellPrototype));
		dictionary.Add(WordEntry.GetTableName(), typeof(WordEntry));
		dictionary.Add(WordEntryType.GetTableName(), typeof(WordEntryType));
		dictionary.Add(PianXiang.GetTableName(), typeof(PianXiang));
		dictionary.Add(SpellEffect.GetTableName(), typeof(SpellEffect));
		dictionary.Add(PlayerPrototype.GetTableName(), typeof(PlayerPrototype));
		dictionary.Add(QuestPrototype.GetTableName(), typeof(QuestPrototype));
		dictionary.Add(QuestJieMi.GetTableName(), typeof(QuestJieMi));
		dictionary.Add(ChuanWen.GetTableName(), typeof(ChuanWen));
		dictionary.Add(Talentprotype.GetTableName(), typeof(Talentprotype));
		dictionary.Add(ItemPrototype.GetTableName(), typeof(ItemPrototype));
		dictionary.Add(ItemEquip.GetTableName(), typeof(ItemEquip));
		dictionary.Add(ItemShenBing.GetTableName(), typeof(ItemShenBing));
		dictionary.Add(Loot_items.GetTableName(), typeof(Loot_items));
		dictionary.Add(Loot_dynamic.GetTableName(), typeof(Loot_dynamic));
		dictionary.Add(Loot_steal.GetTableName(), typeof(Loot_steal));
		dictionary.Add(ShopProto.GetTableName(), typeof(ShopProto));
		dictionary.Add(KeywordFilter.GetTableName(), typeof(KeywordFilter));
		dictionary.Add(CaijiTalk.GetTableName(), typeof(CaijiTalk));
		dictionary.Add(MiJiPage.GetTableName(), typeof(MiJiPage));
		dictionary.Add(MiJi_graph.GetTableName(), typeof(MiJi_graph));
		dictionary.Add(MiJi_node.GetTableName(), typeof(MiJi_node));
		dictionary.Add(QingGong_graph.GetTableName(), typeof(QingGong_graph));
		dictionary.Add(QingGong_node.GetTableName(), typeof(QingGong_node));
		dictionary.Add(LianZhao_graph.GetTableName(), typeof(LianZhao_graph));
		dictionary.Add(LianZhao_node.GetTableName(), typeof(LianZhao_node));
		dictionary.Add(GameEnd.GetTableName(), typeof(GameEnd));
		dictionary.Add(MenPai.GetTableName(), typeof(MenPai));
		dictionary.Add(MenPaiSoldier.GetTableName(), typeof(MenPaiSoldier));
		dictionary.Add(MenPaiPaiBie.GetTableName(), typeof(MenPaiPaiBie));
		dictionary.Add(MenPaiQuestProtype.GetTableName(), typeof(MenPaiQuestProtype));
		dictionary.Add(MenPaiPeiFangProtype.GetTableName(), typeof(MenPaiPeiFangProtype));
		dictionary.Add(MenPaiTalent.GetTableName(), typeof(MenPaiTalent));
		dictionary.Add(MenPaiTalentGroup.GetTableName(), typeof(MenPaiTalentGroup));
		dictionary.Add(MenPaiBuildProtype.GetTableName(), typeof(MenPaiBuildProtype));
		dictionary.Add(MenPaiLivingRatio.GetTableName(), typeof(MenPaiLivingRatio));
		dictionary.Add(MenPaiRdm.GetTableName(), typeof(MenPaiRdm));
		dictionary.Add(MenPaiShopTable.GetTableName(), typeof(MenPaiShopTable));
		dictionary.Add(RandomQuestion.GetTableName(), typeof(RandomQuestion));
		dictionary.Add(MakerPlayerProtype.GetTableName(), typeof(MakerPlayerProtype));
		dictionary.Add(BaseProbability.GetTableName(), typeof(BaseProbability));
		dictionary.Add(GirlsGroup.GetTableName(), typeof(GirlsGroup));
		dictionary.Add(end_img.GetTableName(), typeof(end_img));
		dictionary.Add(DLCPrototype.GetTableName(), typeof(DLCPrototype));
		dictionary.Add(PlayerChoose.GetTableName(), typeof(PlayerChoose));
		dictionary.Add(ConditionPrototype.GetTableName(), typeof(ConditionPrototype));
		dictionary.Add(ConditionNpcAnimPrototype.GetTableName(), typeof(ConditionNpcAnimPrototype));
		dictionary.Add(ConditionShowAnimPrototype.GetTableName(), typeof(ConditionShowAnimPrototype));
		dictionary.Add(RelationShip.GetTableName(), typeof(RelationShip));
		dictionary.Add(DemolishObject.GetTableName(), typeof(DemolishObject));
		dictionary.Add(RandomName.GetTableName(), typeof(RandomName));
		dictionary.Add(RandomHeadIcon.GetTableName(), typeof(RandomHeadIcon));
		dictionary.Add(WayPoint.GetTableName(), typeof(WayPoint));
		dictionary.Add(WayPointEvent.GetTableName(), typeof(WayPointEvent));
		dictionary.Add(NpcFight.GetTableName(), typeof(NpcFight));
		dictionary.Add(NpcTeam.GetTableName(), typeof(NpcTeam));
		dictionary.Add(NpcTeamSect.GetTableName(), typeof(NpcTeamSect));
		dictionary.Add(NpcTeamRelation.GetTableName(), typeof(NpcTeamRelation));
		dictionary.Add(NpcTeamInfo.GetTableName(), typeof(NpcTeamInfo));
		dictionary.Add(NpcSpellContainer.GetTableName(), typeof(NpcSpellContainer));
		dictionary.Add(NpcEnvironmentSound.GetTableName(), typeof(NpcEnvironmentSound));
		dictionary.Add(NpcXiuXianAnim.GetTableName(), typeof(NpcXiuXianAnim));
		dictionary.Add(NpcAttriDynamic.GetTableName(), typeof(NpcAttriDynamic));
		dictionary.Add(NpcAttriDynamicExtralTemplete.GetTableName(), typeof(NpcAttriDynamicExtralTemplete));
		dictionary.Add(NpcAttriDynamicExtralJingYingBossTemplete.GetTableName(), typeof(NpcAttriDynamicExtralJingYingBossTemplete));
		dictionary.Add(NpcSpellDynamicGroup.GetTableName(), typeof(NpcSpellDynamicGroup));
		dictionary.Add(NpcSpellDynamicName.GetTableName(), typeof(NpcSpellDynamicName));
		dictionary.Add(NpcSpellDynamic.GetTableName(), typeof(NpcSpellDynamic));
		dictionary.Add(NpcPrototypeBaseRandom.GetTableName(), typeof(NpcPrototypeBaseRandom));
		dictionary.Add(NpcPrototypeBase.GetTableName(), typeof(NpcPrototypeBase));
		dictionary.Add(FormulaBaseAttri.GetTableName(), typeof(FormulaBaseAttri));
		dictionary.Add(JingMai_graph.GetTableName(), typeof(JingMai_graph));
		dictionary.Add(JingMai_node.GetTableName(), typeof(JingMai_node));
		dictionary.Add(JingMai_ZhouTianEffect.GetTableName(), typeof(JingMai_ZhouTianEffect));
		dictionary.Add(JingMai_node_zhoutian.GetTableName(), typeof(JingMai_node_zhoutian));
		dictionary.Add(Guantongprotype.GetTableName(), typeof(Guantongprotype));
		dictionary.Add(JingMai_node_pos.GetTableName(), typeof(JingMai_node_pos));
		dictionary.Add(JingJie_graph.GetTableName(), typeof(JingJie_graph));
		dictionary.Add(JingJie_node.GetTableName(), typeof(JingJie_node));
		dictionary.Add(JingJie_node_pos.GetTableName(), typeof(JingJie_node_pos));
		dictionary.Add(SpellComb.GetTableName(), typeof(SpellComb));
		dictionary.Add(LoadingItemProto.GetTableName(), typeof(LoadingItemProto));
		dictionary.Add(LoadingTips.GetTableName(), typeof(LoadingTips));
		dictionary.Add(LivingAssemblyConfig.GetTableName(), typeof(LivingAssemblyConfig));
		dictionary.Add(LivingAssemblyskillGrouthDefine.GetTableName(), typeof(LivingAssemblyskillGrouthDefine));
		dictionary.Add(AttributeAdditionInfo.GetTableName(), typeof(AttributeAdditionInfo));
		dictionary.Add(teleport_spot.GetTableName(), typeof(teleport_spot));
		dictionary.Add(Areatrigger.GetTableName(), typeof(Areatrigger));
		dictionary.Add(NpcPrototype.GetTableName(), typeof(NpcPrototype));
		dictionary.Add(born_points.GetTableName(), typeof(born_points));
		dictionary.Add(SpawnPointPrototype.GetTableName(), typeof(SpawnPointPrototype));
		dictionary.Add(ChronicleProtoType.GetTableName(), typeof(ChronicleProtoType));
		dictionary.Add(ChuanWenProtoType.GetTableName(), typeof(ChuanWenProtoType));
		dictionary.Add(RandomEventsProtoType.GetTableName(), typeof(RandomEventsProtoType));
		dictionary.Add(Horoscope.GetTableName(), typeof(Horoscope));
		dictionary.Add(KeyList.GetTableName(), typeof(KeyList));
		dictionary.Add(RTTCamData.GetTableName(), typeof(RTTCamData));
		dictionary.Add(StuntPrototype.GetTableName(), typeof(StuntPrototype));
		dictionary.Add(EntrustEventPrototype.GetTableName(), typeof(EntrustEventPrototype));
		dictionary.Add(EntrustPrototype.GetTableName(), typeof(EntrustPrototype));
		dictionary.Add(Gift.GetTableName(), typeof(Gift));
		dictionary.Add(MapAreaPrototype.GetTableName(), typeof(MapAreaPrototype));
		dictionary.Add(SystemIntroduce.GetTableName(), typeof(SystemIntroduce));
		dictionary.Add(XuanShangPrototype.GetTableName(), typeof(XuanShangPrototype));
		dictionary.Add(XuanShangEventGroupPrototype.GetTableName(), typeof(XuanShangEventGroupPrototype));
		dictionary.Add(XuanShangBangPrototype.GetTableName(), typeof(XuanShangBangPrototype));
		dictionary.Add(EntrustEventPointPrototype.GetTableName(), typeof(EntrustEventPointPrototype));
		dictionary.Add(TeleportTrans.GetTableName(), typeof(TeleportTrans));
		dictionary.Add(MailRelation.GetTableName(), typeof(MailRelation));
		dictionary.Add(MailCondition.GetTableName(), typeof(MailCondition));
		dictionary.Add(Mystique.GetTableName(), typeof(Mystique));
		dictionary.Add(IdentityPrototype.GetTableName(), typeof(IdentityPrototype));
		dictionary.Add(DaTingItems.GetTableName(), typeof(DaTingItems));
		dictionary.Add(XunWenPrototype.GetTableName(), typeof(XunWenPrototype));
		dictionary.Add(TuJianPrototype.GetTableName(), typeof(TuJianPrototype));
		dictionary.Add(QingJiaoPrototype.GetTableName(), typeof(QingJiaoPrototype));
		dictionary.Add(ShangChengPrototype.GetTableName(), typeof(ShangChengPrototype));
		dictionary.Add(CardSkillInfo.GetTableName(), typeof(CardSkillInfo));
		dictionary.Add(WordEntryTitle.GetTableName(), typeof(WordEntryTitle));
		dictionary.Add(VersionChange.GetTableName(), typeof(VersionChange));
		dictionary.Add(ShowItemTrigger.GetTableName(), typeof(ShowItemTrigger));
		dictionary.Add(YingDaoPrototype.GetTableName(), typeof(YingDaoPrototype));
		dictionary.Add(TipItemTrigger.GetTableName(), typeof(TipItemTrigger));
		dictionary.Add(NpcChongWuPrototype.GetTableName(), typeof(NpcChongWuPrototype));
		dictionary.Add(MapAreaTitlePrototype.GetTableName(), typeof(MapAreaTitlePrototype));
		dictionary.Add(MapAreaShiLiPrototype.GetTableName(), typeof(MapAreaShiLiPrototype));
		dictionary.Add(FuBenPrototype.GetTableName(), typeof(FuBenPrototype));
		dictionary.Add(AchievementTrigger.GetTableName(), typeof(AchievementTrigger));
		dictionary.Add(DaZuoInfo.GetTableName(), typeof(DaZuoInfo));
		dictionary.Add(JailInfo.GetTableName(), typeof(JailInfo));
		dictionary.Add(JailTorture.GetTableName(), typeof(JailTorture));
		dictionary.Add(GuanQiaInfo.GetTableName(), typeof(GuanQiaInfo));
		dictionary.Add(GuanQiaEnemy.GetTableName(), typeof(GuanQiaEnemy));
		dictionary.Add(MusicGameInfo.GetTableName(), typeof(MusicGameInfo));
		dictionary.Add(WordEntryRandom.GetTableName(), typeof(WordEntryRandom));
		dictionary.Add(WordEntryRandomType.GetTableName(), typeof(WordEntryRandomType));
		dictionary.Add(NpcRankProptype.GetTableName(), typeof(NpcRankProptype));
		dictionary.Add(GameObjectDamagePrototype.GetTableName(), typeof(GameObjectDamagePrototype));
		dictionary.Add(RandomNameNew.GetTableName(), typeof(RandomNameNew));
		dictionary.Add(MenPaiGongZiPrototype.GetTableName(), typeof(MenPaiGongZiPrototype));
		dictionary.Add(MenPaiZhongMenDaBiPrototype.GetTableName(), typeof(MenPaiZhongMenDaBiPrototype));
		dictionary.Add(EmojiPrototype.GetTableName(), typeof(EmojiPrototype));
		dictionary.Add(JueYingLouPrototype.GetTableName(), typeof(JueYingLouPrototype));
		dictionary.Add(ItemMaPrototype.GetTableName(), typeof(ItemMaPrototype));
		dictionary.Add(NanDu.GetTableName(), typeof(NanDu));
		dictionary.Add(DLC_Prototype.GetTableName(), typeof(DLC_Prototype));
		dictionary.Add(DLC_Prototype_Mobile.GetTableName(), typeof(DLC_Prototype_Mobile));
		dictionary.Add(DLC_Data.GetTableName(), typeof(DLC_Data));
		dictionary.Add(AIDialogPrototype.GetTableName(), typeof(AIDialogPrototype));
		dictionary.Add(SpellSynthesis.GetTableName(), typeof(SpellSynthesis));
		dictionary.Add(Anqi_Learn.GetTableName(), typeof(Anqi_Learn));
		dictionary.Add(Anqi_Dazao.GetTableName(), typeof(Anqi_Dazao));
		dictionary.Add(PVE_Data.GetTableName(), typeof(PVE_Data));
		dictionary.Add(CustomDataInfo.GetTableName(), typeof(CustomDataInfo));
		dictionary.Add(MenPaiEntrustPrototype.GetTableName(), typeof(MenPaiEntrustPrototype));
		dictionary.Add(MenPaiFengLuPrototype.GetTableName(), typeof(MenPaiFengLuPrototype));
		dictionary.Add(GameManualData.GetTableName(), typeof(GameManualData));
		dictionary.Add(GameManualClueData.GetTableName(), typeof(GameManualClueData));
		dictionary.Add(NpcConditionalDialogueData.GetTableName(), typeof(NpcConditionalDialogueData));
		dictionary.Add(BuildPrototype.GetTableName(), typeof(BuildPrototype));
		dictionary.Add(Npc_ColorTitle.GetTableName(), typeof(Npc_ColorTitle));
		dictionary.Add(ListenerSpellData.GetTableName(), typeof(ListenerSpellData));
		dictionary.Add(Npc_Mingwang.GetTableName(), typeof(Npc_Mingwang));
		dictionary.Add(Npc_Mingwangbang.GetTableName(), typeof(Npc_Mingwangbang));
		dictionary.Add(AuctionItemPrototype.GetTableName(), typeof(AuctionItemPrototype));
		dictionary.Add(LocalTextString.GetTableName(), typeof(LocalTextString));
		dictionary.Add(Inherit.GetTableName(), typeof(Inherit));
		dictionary.Add(ItemTransform.GetTableName(), typeof(ItemTransform));
		LoadDB(dictionary);
		GameManualData.ClassifyLevelManual();
		Loot_items.CheckGroup();
		ConditionPrototype.OnLoadFinish();
		QuestPrototype.OnLoadFinish();
		long usedsizeMemory2 = TestManagedHeap.GetUsedsizeMemory();
		Debuger.LogFormat("mem use {0}MB", (usedsizeMemory2 - usedsizeMemory) / 1048576);
	}

	public void TrimExcessStaticDicOfType(Type type)
	{
		FieldInfo[] fields = type.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (FieldInfo fieldInfo in fields)
		{
			if (!fieldInfo.FieldType.IsGenericType)
			{
				continue;
			}
			Type genericTypeDefinition = fieldInfo.FieldType.GetGenericTypeDefinition();
			if (genericTypeDefinition == typeof(Dictionary<, >))
			{
				if (fieldInfo.GetValue(null) is IDictionary obj)
				{
					fieldInfo.FieldType.GetMethod("TrimExcess", Type.EmptyTypes)?.Invoke(obj, null);
				}
			}
			else if (genericTypeDefinition == typeof(List<>) && fieldInfo.GetValue(null) is IList obj2)
			{
				fieldInfo.FieldType.GetMethod("TrimExcess", Type.EmptyTypes)?.Invoke(obj2, null);
			}
		}
	}

	public static CsvStaticMethods GetCsvStaticMethods(Type type)
	{
		CsvStaticMethods result = default(CsvStaticMethods);
		MethodInfo method = type.GetMethod("preLoad", BindingFlags.Static | BindingFlags.Public, null, new Type[1] { typeof(int) }, null);
		if (method != null)
		{
			result.PreLoad = (Action<int>)Delegate.CreateDelegate(typeof(Action<int>), method);
		}
		else
		{
			FieldInfo templateField = type.GetField("mTemplateList", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			if (templateField != null)
			{
				result.PreLoad = delegate(int cnt)
				{
					object value = templateField.GetValue(null);
					Type fieldType = templateField.FieldType;
					if (value == null)
					{
						if (fieldType.IsGenericType && fieldType.GetGenericTypeDefinition() == typeof(Dictionary<, >))
						{
							ConstructorInfo constructor = fieldType.GetConstructor(new Type[1] { typeof(int) });
							object value2 = ((constructor != null) ? constructor.Invoke(new object[1] { cnt }) : Activator.CreateInstance(fieldType));
							templateField.SetValue(null, value2);
						}
					}
					else if (cnt > 0 && fieldType.IsGenericType && fieldType.GetGenericTypeDefinition() == typeof(Dictionary<, >))
					{
						fieldType.GetMethod("EnsureCapacity", new Type[1] { typeof(int) })?.Invoke(value, new object[1] { cnt });
					}
				};
			}
		}
		MethodInfo method2 = type.GetMethod("CreateFromCsvRow", BindingFlags.Static | BindingFlags.Public, null, new Type[1] { typeof(string[]) }, null);
		if (method2 != null)
		{
			result.CreateFromCsvRow = (Action<string[]>)Delegate.CreateDelegate(typeof(Action<string[]>), method2);
		}
		MethodInfo method3 = type.GetMethod("postLoad", BindingFlags.Static | BindingFlags.Public, null, Type.EmptyTypes, null);
		if (method3 != null)
		{
			result.PostLoad = (Action)Delegate.CreateDelegate(typeof(Action), method3);
		}
		return result;
	}

	private void LoadDB(Dictionary<string, Type> m_dic_csv)
	{
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		Stopwatch stopwatch2 = new Stopwatch();
		stopwatch2.Start();
		byte[] bs = null;
		if (string.IsNullOrEmpty(AppGame.Instance.dbVersionFilePath))
		{
			try
			{
				bs = File.ReadAllBytes(ResourcePath.GetPersistentPath() + "/DB/db1.txt");
			}
			catch (Exception ex)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("loaddb from streamingAssetsPath error : {0}", ex);
				}
			}
		}
		else
		{
			bs = ReadFileToBytes(AppGame.Instance.dbVersionFilePath);
		}
		if (Debuger.EnableLog)
		{
			Debuger.LogFormat("loaddb asset cost {0}ms", stopwatch2.ElapsedMilliseconds);
		}
		stopwatch2.Restart();
		if (Debuger.EnableLog)
		{
			Debuger.Log("loaddb csv start");
		}
		TestManagedHeap.printMemory();
		if (AppGame.Instance.m_LoadDBUseTask)
		{
			Dictionary<string, List<string[]>> dictionary = new Dictionary<string, List<string[]>>();
			string[] array = Encoding.UTF8.GetString(bs).Split('\n');
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i];
				string[] array2 = text.TrimEnd('\r').Split('|');
				if (array2.Length == 2)
				{
					string key = array2[0];
					int num = int.Parse(array2[1]);
					dictionary[key] = new List<string[]>();
					for (int j = 0; j < num; j++)
					{
						string text2 = array[i + 1 + j];
						dictionary[key].Add(text2.Split('#'));
					}
					i += num;
				}
				else if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat(i + " " + text);
				}
			}
			List<Task> list = new List<Task>();
			foreach (KeyValuePair<string, List<string[]>> item in dictionary)
			{
				string tableName = item.Key;
				List<string[]> lists = item.Value;
				list.Add(Task.Run(delegate
				{
					if (m_dic_csv.TryGetValue(tableName, out var value2))
					{
						CsvStaticMethods csvStaticMethods2 = GetCsvStaticMethods(value2);
						csvStaticMethods2.PreLoad?.Invoke(lists.Count);
						foreach (string[] item2 in lists)
						{
							try
							{
								csvStaticMethods2.CreateFromCsvRow?.Invoke(item2);
							}
							catch (Exception message)
							{
								if (Debuger.EnableLog)
								{
									Debuger.LogError(message);
								}
							}
						}
						csvStaticMethods2.PostLoad?.Invoke();
						TrimExcessStaticDicOfType(value2);
					}
				}));
			}
			Task.WaitAll(list.ToArray());
			if (Debuger.EnableLog)
			{
				Debuger.LogFormat("loaddb sb1 process cost {0}ms totalDataCount {1}", stopwatch2.ElapsedMilliseconds, array.Length);
			}
		}
		else
		{
			csvpos = 0;
			string str;
			while (ReadCsvLine(ref bs, out str))
			{
				string[] array3 = str.Split('|');
				if (array3.Length != 2)
				{
					break;
				}
				long usedsizeMemory = TestManagedHeap.GetUsedsizeMemory();
				int result = 0;
				int.TryParse(array3[1], out result);
				string text3 = array3[0];
				if (!m_dic_csv.TryGetValue(text3, out var value) || result == 0)
				{
					for (int num2 = 0; num2 < result; num2++)
					{
						ReadCsvLine(ref bs, out var _);
					}
					continue;
				}
				try
				{
					if (text3.Equals(ItemPrototype.GetTableName()) && !RoleBagDataModel.m_bSetAllItemBaseData)
					{
						RoleBagDataModel.m_AllItemBase = new List<Item>();
					}
					CsvStaticMethods csvStaticMethods = GetCsvStaticMethods(value);
					csvStaticMethods.PreLoad?.Invoke(result);
					for (int num3 = 0; num3 < result; num3++)
					{
						if (ReadCsvLine(ref bs, out var str3))
						{
							string[] obj = str3.Split('#');
							csvStaticMethods.CreateFromCsvRow?.Invoke(obj);
						}
						else
						{
							Debuger.LogError("DB 读取错误，请检查");
						}
					}
					csvStaticMethods.PostLoad?.Invoke();
					if (text3.Equals(ItemPrototype.GetTableName()) && !RoleBagDataModel.m_bSetAllItemBaseData)
					{
						RoleBagDataModel.m_bSetAllItemBaseData = true;
					}
					TrimExcessStaticDicOfType(value);
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
					if (Debuger.EnableLog)
					{
						Debuger.LogError("table name:" + array3[0] + " DB 读取错误");
					}
				}
				long num4 = TestManagedHeap.GetUsedsizeMemory() - usedsizeMemory;
				if (num4 > 1048576 && Debuger.EnableLog)
				{
					Debuger.Log("load table:" + array3[0] + "   使用内存:" + (float)num4 * 1f / 1024f / 1024f + "Mcost time:" + stopwatch2.ElapsedMilliseconds);
				}
			}
			GC.Collect(0, GCCollectionMode.Optimized);
			if (Debuger.EnableLog)
			{
				Debuger.LogFormat("loaddb sb1 cost {0}ms", stopwatch2.ElapsedMilliseconds);
			}
			stopwatch2.Restart();
		}
		WordEntry.ParseWordEntryType();
		stopwatch2.Restart();
		stopwatch.Stop();
		if (Debuger.EnableLog)
		{
			Debuger.LogFormat("LoadDB cost {0}ms", stopwatch.ElapsedMilliseconds);
		}
		if (Debuger.EnableLog)
		{
			Debuger.Log("loaddb end");
		}
		TestManagedHeap.printMemory();
	}

	private void CheckCsvError()
	{
		if (!AppGame.Instance.debug)
		{
			return;
		}
		foreach (KeyValuePair<long, QuestPrototype> mTemplate in QuestPrototype.mTemplateList)
		{
			if (mTemplate.Value.rewardid > 0 && Loot_items.GetInfoByGroupID(mTemplate.Value.rewardid).Count <= 0 && Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("QuestPrototype id {0} 的 rewardid {1} 对应的Loot_items 为空", mTemplate.Key, mTemplate.Value.rewardid);
			}
		}
		foreach (KeyValuePair<long, EntrustEventPrototype> mTemplate2 in EntrustEventPrototype.mTemplateList)
		{
			if (mTemplate2.Value.rewardId > 0 && Loot_items.GetInfoByGroupID(mTemplate2.Value.rewardId).Count <= 0 && Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("EntrustEventPrototype id {0} 的 rewardid {1} 对应的Loot_items 为空", mTemplate2.Key, mTemplate2.Value.rewardId);
			}
			if (!Tools.IsStrAvailable(mTemplate2.Value.rewardId2))
			{
				continue;
			}
			string[] array = mTemplate2.Value.rewardId2.Split("&");
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split("|");
				if (array2.Length >= 2)
				{
					int num = int.Parse(array2[0]);
					int.Parse(array2[1]);
					if (Loot_items.GetInfoByGroupID(num).Count <= 0 && Debuger.EnableLog)
					{
						Debuger.LogErrorFormat("EntrustEventPrototype id {0} 的 rewardid2 {1} 对应的Loot_items 为空", mTemplate2.Key, num);
					}
				}
			}
		}
		foreach (KeyValuePair<int, RelationShip> mTemplate3 in RelationShip.mTemplateList)
		{
			for (int j = 0; j < mTemplate3.Value.rela.Length; j++)
			{
				string[] array3 = mTemplate3.Value.rela[j].Split('|');
				for (int k = 0; k < array3.Length; k++)
				{
					int.TryParse(array3[k], out var result);
					if (result != 0)
					{
						NpcPrototype infoById = NpcPrototype.GetInfoById(result);
						int num2 = 0;
						num2 = infoById?.npcAttribute ?? 0;
						if ((Tools.HasAttribute(num2, 32) || Tools.HasAttribute(num2, 4)) && Debuger.EnableLog)
						{
							Debuger.LogErrorFormat("Relationship中 id：{0}中的 关系NpcGuid:{1}是非交互Npc，不能参与到关系当中", mTemplate3.Key, result);
						}
					}
				}
			}
		}
		NpcInteract.CheakConfigError();
		NpcSpellDynamic.CheakConfigError();
		SpellPrototype.CheakConfigError();
	}
}
