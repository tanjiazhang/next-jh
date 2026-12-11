using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using Excalibur;
using UnityEngine;

namespace ModSpace;

public class DataMgr : Singleton<DataMgr>
{
	public class RegisterType
	{
		public bool IsLoadModOnlyDB;

		public Type Type;

		public int Begin_ModReserveId;

		public int ModReserveId;

		public RegisterType(bool isLoadModOnlyDB, Type type, int begin_ModReserveId)
		{
			IsLoadModOnlyDB = isLoadModOnlyDB;
			Type = type;
			Begin_ModReserveId = begin_ModReserveId;
			ModReserveId = Begin_ModReserveId;
		}

		public bool IsModReserve(long id)
		{
			if (Begin_ModReserveId == 0)
			{
				return false;
			}
			return id >= Begin_ModReserveId;
		}
	}

	public Dictionary<long, QuestPrototype>[] BeginQuests = new Dictionary<long, QuestPrototype>[7]
	{
		new Dictionary<long, QuestPrototype>(),
		new Dictionary<long, QuestPrototype>(),
		new Dictionary<long, QuestPrototype>(),
		new Dictionary<long, QuestPrototype>(),
		new Dictionary<long, QuestPrototype>(),
		new Dictionary<long, QuestPrototype>(),
		new Dictionary<long, QuestPrototype>()
	};

	public Dictionary<long, QuestPrototype>[] EndQuests = new Dictionary<long, QuestPrototype>[7]
	{
		new Dictionary<long, QuestPrototype>(),
		new Dictionary<long, QuestPrototype>(),
		new Dictionary<long, QuestPrototype>(),
		new Dictionary<long, QuestPrototype>(),
		new Dictionary<long, QuestPrototype>(),
		new Dictionary<long, QuestPrototype>(),
		new Dictionary<long, QuestPrototype>()
	};

	public HashSet<RegisterType> registerType = new HashSet<RegisterType>();

	public List<QuestPrototype> BeginQuestLine = new List<QuestPrototype>();

	public Dictionary<Type, RegisterType> RegisterDir = new Dictionary<Type, RegisterType>();

	private Dictionary<long, QuestPrototype> questProtos;

	private int csvpos;

	public string ModWorkPath { get; set; }

	protected override void Init()
	{
		registerType.Clear();
		registerType.Add(new RegisterType(isLoadModOnlyDB: true, typeof(Dialoguelist), 1300000000));
		registerType.Add(new RegisterType(isLoadModOnlyDB: false, typeof(QuestPrototype), 10000000));
		registerType.Add(new RegisterType(isLoadModOnlyDB: false, typeof(ItemPrototype), 10000000));
		registerType.Add(new RegisterType(isLoadModOnlyDB: false, typeof(ItemEquip), 10000000));
		registerType.Add(new RegisterType(isLoadModOnlyDB: false, typeof(NpcPrototype), 1000000));
		registerType.Add(new RegisterType(isLoadModOnlyDB: false, typeof(NpcPrototypeBase), 0));
		registerType.Add(new RegisterType(isLoadModOnlyDB: false, typeof(SpellPrototype), 50000000));
		registerType.Add(new RegisterType(isLoadModOnlyDB: false, typeof(SpellEffect), 0));
		registerType.Add(new RegisterType(isLoadModOnlyDB: false, typeof(WordEntryType), 0));
		registerType.Add(new RegisterType(isLoadModOnlyDB: true, typeof(YedScript), 10000000));
		registerType.Add(new RegisterType(isLoadModOnlyDB: true, typeof(LootItem), 300000000));
		registerType.Add(new RegisterType(isLoadModOnlyDB: true, typeof(ConditionPrototype), 10200000));
		registerType.Add(new RegisterType(isLoadModOnlyDB: true, typeof(NpcFight), 1000000));
		registerType.Add(new RegisterType(isLoadModOnlyDB: true, typeof(NpcInteract), 1200000000));
		registerType.Add(new RegisterType(isLoadModOnlyDB: true, typeof(ShopProto), 300000000));
		registerType.Add(new RegisterType(isLoadModOnlyDB: true, typeof(NpcAttriDynamic), 2000000));
		registerType.Add(new RegisterType(isLoadModOnlyDB: true, typeof(WordEntry), 300000000));
		registerType.Add(new RegisterType(isLoadModOnlyDB: true, typeof(FormulaBaseAttri), 5000000));
		registerType.Add(new RegisterType(isLoadModOnlyDB: true, typeof(MiJi_graph), 500000000));
		registerType.Add(new RegisterType(isLoadModOnlyDB: true, typeof(MiJiPage), 500000));
		registerType.Add(new RegisterType(isLoadModOnlyDB: true, typeof(MiJi_node), 20000000));
		registerType.Add(new RegisterType(isLoadModOnlyDB: true, typeof(Areatrigger), 400000));
		registerType.Add(new RegisterType(isLoadModOnlyDB: false, typeof(Stringlang), 1300000000));
		foreach (RegisterType item in registerType)
		{
			RegisterDir.Add(item.Type, item);
		}
	}

	public bool IsModReserve(UIItemData item)
	{
		if (RegisterDir.TryGetValue(item.GetType(), out var value))
		{
			return value.IsModReserve(item.GetId());
		}
		return false;
	}

	private void Start()
	{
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

	public void LoadMod()
	{
		new Dictionary<string, Type>();
		foreach (RegisterType item in registerType)
		{
			item.ModReserveId = item.Begin_ModReserveId;
			Clear(item.Type);
			FieldInfo field = item.Type.GetField("ModReserveId", BindingFlags.Static | BindingFlags.Public);
			if (field != null)
			{
				field.SetValue(null, item.ModReserveId);
			}
		}
		string dataName = $"{GetPersistentPath()}/DB/db1.txt";
		LoadDB(0, dataName);
		string text = ModWorkPath + "/db1_Mod.txt";
		if (File.Exists(text))
		{
			LoadDB(1, text);
		}
		foreach (KeyValuePair<long, QuestPrototype> mTemplate in QuestPrototype.mTemplateList)
		{
			if (mTemplate.Value.preQuestId == 0L)
			{
				BeginQuests[(int)mTemplate.Value.questType].TryAdd(mTemplate.Key, mTemplate.Value);
				if (QuestPrototype.IsModReserve(mTemplate.Value.Id))
				{
					BeginQuestLine.Add(mTemplate.Value);
				}
			}
			if (mTemplate.Value.next_quest_id == 0L)
			{
				EndQuests[(int)mTemplate.Value.questType].TryAdd(mTemplate.Key, mTemplate.Value);
			}
		}
		questProtos = QuestPrototype.mTemplateList;
		foreach (RegisterType item2 in registerType)
		{
			FieldInfo field2 = item2.Type.GetField("mTemplateList", BindingFlags.Static | BindingFlags.Public);
			if (field2 != null)
			{
				foreach (DictionaryEntry item3 in field2.GetValue(null) as IDictionary)
				{
					long num = ReflectMethod.CallMethod<long>(item3.Value, "GetId", null);
					item2.ModReserveId = Math.Max((int)num, item2.ModReserveId);
					ReflectMethod.CallMethod(item3.Value, "LoadFinished", new object[0]);
				}
				FieldInfo field3 = item2.Type.GetField("ModReserveId", BindingFlags.Static | BindingFlags.Public);
				if (field3 != null)
				{
					field3.SetValue(null, item2.ModReserveId);
				}
				FieldInfo field4 = item2.Type.GetField("Begin_ModReserveId", BindingFlags.Static | BindingFlags.Public);
				if (field4 != null)
				{
					field4.SetValue(null, item2.Begin_ModReserveId);
				}
				MethodInfo method = item2.Type.GetMethod("LoadFinishedTemplate", BindingFlags.Static | BindingFlags.Public);
				if (method != null)
				{
					method.Invoke(null, new object[0]);
				}
			}
			else if (Debuger.EnableLog)
			{
				Debuger.LogError("mTemplateList field not found for type " + item2.Type.Name);
			}
		}
	}

	public void CreateQuestPrototype()
	{
		QuestPrototype questPrototype = new QuestPrototype();
		questPrototype.Id = ++QuestPrototype.ModReserveId;
		questPrototype.finish_condition_groupid = questPrototype.Id;
		BeginQuestLine.Add(questPrototype);
		QuestPrototype.mTemplateList.Add(questPrototype.Id, questPrototype);
	}

	public void CreateQuestPrototype(QuestPrototype preQuest)
	{
		QuestPrototype questPrototype = new QuestPrototype();
		questPrototype.Id = ++QuestPrototype.ModReserveId;
		questPrototype.finish_condition_groupid = questPrototype.Id;
		questPrototype.questType = preQuest.questType;
		questPrototype.preQuestId = preQuest.Id;
		preQuest.next_quest_id = questPrototype.Id;
		QuestPrototype.mTemplateList.Add(questPrototype.Id, questPrototype);
	}

	public static string GetPersistentDataPath()
	{
		return Application.persistentDataPath + "/";
	}

	public static string GetPersistentPath()
	{
		StringBuilder stringBuilder = null;
		if (stringBuilder == null)
		{
			string text = GetPersistentDataPath() + "/StreamingAssets/";
			if (Application.platform == RuntimePlatform.WindowsPlayer || Application.platform == RuntimePlatform.WindowsEditor)
			{
				text = Application.dataPath + "/StreamingAssets/";
				if (!Directory.Exists(text))
				{
					Directory.CreateDirectory(text);
				}
			}
			stringBuilder = new StringBuilder(text);
		}
		if (Debuger.EnableLog)
		{
			Debuger.Log("Persistent " + stringBuilder.ToString());
		}
		return stringBuilder.ToString();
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

	public void LoadDB(int modId, string dataName)
	{
		Dictionary<string, Type> dictionary = new Dictionary<string, Type>();
		foreach (RegisterType item in registerType)
		{
			MethodInfo method = item.Type.GetMethod("GetTableName", BindingFlags.Static | BindingFlags.Public);
			item.Type.GetMethod("LoadCSV", BindingFlags.Static | BindingFlags.Public);
			string key = (string)method.Invoke(item, null);
			if (modId != 0 || !item.IsLoadModOnlyDB)
			{
				dictionary.Add(key, item.Type);
			}
		}
		byte[] bs = null;
		try
		{
			bs = File.ReadAllBytes(dataName);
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
			int result = 0;
			int.TryParse(array[1], out result);
			string key2 = array[0];
			if (!dictionary.TryGetValue(key2, out var value) || result == 0)
			{
				for (int i = 0; i < result; i++)
				{
					ReadCsvLine(ref bs, out var _);
				}
				continue;
			}
			for (int j = 0; j < result; j++)
			{
				if (ReadCsvLine(ref bs, out var str3))
				{
					string[] array2 = str3.Split('#');
					MethodInfo method2 = value.GetMethod("LoadCSV", BindingFlags.Static | BindingFlags.Public);
					if (method2 != null)
					{
						method2.Invoke(null, new object[2] { modId, array2 });
					}
					else if (Debuger.EnableLog)
					{
						Debuger.LogError("LoadCSV method not found for type " + value.Name);
					}
				}
				else if (Debuger.EnableLog)
				{
					Debuger.LogError("DB 读取错误，请检查");
				}
			}
		}
	}

	public void Update()
	{
		Input.GetKeyDown(KeyCode.F9);
	}

	public void SaveDB()
	{
		FormulaBaseAttri.ClearData();
		ItemEquip.ClearData();
		MiJiPage.ClearData();
		MiJi_graph.ClearData();
		MiJi_node.CreateData();
		SpellPrototype.CreateData();
		Stringlang.ClearData();
		NpcInteract.ClearData();
		NpcAttriDynamic.ClearData();
		NpcFight.ClearData();
		string path = string.Format("{0}/{1}.txt", ModWorkPath, "db1_Mod");
		string directoryName = Path.GetDirectoryName(path);
		if (!Directory.Exists(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		using StreamWriter streamWriter = new StreamWriter(path, append: false);
		foreach (RegisterType item in registerType)
		{
			MethodInfo method = item.Type.GetMethod("GetTableName", BindingFlags.Static | BindingFlags.Public);
			FieldInfo field = item.Type.GetField("mTemplateList", BindingFlags.Static | BindingFlags.Public);
			if (method == null)
			{
				continue;
			}
			string arg = (string)method.Invoke(null, null);
			if (!(field != null))
			{
				continue;
			}
			int num = 0;
			StringBuilder stringBuilder = new StringBuilder();
			foreach (DictionaryEntry item2 in field.GetValue(null) as IDictionary)
			{
				ReflectMethod.CallMethod<long>(item2.Value, "GetId", null);
				if (IsModReserve(item2.Value as UIItemData))
				{
					num++;
					stringBuilder.AppendLine(ReflectMethod.CallMethod<string>(item2.Value, "ToStringDB", null));
				}
			}
			if (num != 0)
			{
				streamWriter.WriteLine($"{arg}|{num}");
				string value = stringBuilder.ToString();
				if (!string.IsNullOrEmpty(value))
				{
					streamWriter.Write(value);
				}
			}
		}
	}

	public void InitData(string workPath)
	{
		ModWorkPath = workPath;
		LoadMod();
	}
}
