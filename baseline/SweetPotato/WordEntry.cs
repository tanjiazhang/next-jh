using System.Collections.Generic;
using Excalibur;
using LitJson;

namespace SweetPotato;

public class WordEntry : UIItemData
{
	public static DataStructLoadFunc loadFunc = new DataStructLoadFunc(CreateFromCsvRow, preLoad);

	public static Dictionary<long, WordEntry> mTemplateList = new Dictionary<long, WordEntry>();

	private static Dictionary<long, List<WordEntry>> mTemplateGroupList = new Dictionary<long, List<WordEntry>>();

	public long id;

	public int worldType;

	public long groupId;

	public byte ratetype;

	public short rate;

	public short min;

	public short max;

	public AnswerConditions condition;

	public int desId;

	public sbyte quality;

	public string xjConditionSpecial;

	public WordEntryType wordEntryType;

	public static DataMgr.ConditionCheck IsModReserve = (long id) => id >= 300000000;

	public static bool IsModReserveGroup(long id)
	{
		return id >= 300000;
	}

	public static string GetTableName()
	{
		return string.Format("{0}{1}", "wordentry", AppGame.Instance.IsXiaNeJianHu ? "_xianejianghu" : (AppGame.Instance.IsZhenShiJiangHu ? "_zhenshijianghu" : (AppGame.Instance.IsDangMoJiangHu ? "_dangmojianghu" : "")));
	}

	public static void preLoad(int allCnt)
	{
		DataMgr.EnsureCapacityictionary(ref mTemplateList, allCnt);
	}

	public static void LoadCSV(int modId, string[] array)
	{
		if (array.Length != 0)
		{
			WordEntry wordEntry = new WordEntry();
			int num = 0;
			long.TryParse(array[num++], out wordEntry.id);
			int.TryParse(array[num++], out wordEntry.worldType);
			long.TryParse(array[num++], out wordEntry.groupId);
			byte.TryParse(array[num++], out wordEntry.ratetype);
			short.TryParse(array[num++], out wordEntry.rate);
			short.TryParse(array[num++], out wordEntry.min);
			short.TryParse(array[num++], out wordEntry.max);
			wordEntry.condition = AnswerManager.ParseAnswers(array[num++], 0);
			int.TryParse(array[num++], out wordEntry.desId);
			sbyte.TryParse(array[num++], out wordEntry.quality);
			wordEntry.xjConditionSpecial = StringPool.InternZero(array[num++]);
			if (IsModReserve(wordEntry.id))
			{
				DataMgr.MakeInt64(modId, ref wordEntry.groupId);
				DataMgr.ConditionMakeInt64(modId, ref wordEntry.id, IsModReserve);
			}
			mTemplateList[wordEntry.id] = wordEntry;
			if (mTemplateGroupList.TryGetValue(wordEntry.groupId, out var value))
			{
				value.Add(wordEntry);
				return;
			}
			mTemplateGroupList[wordEntry.groupId] = new List<WordEntry> { wordEntry };
		}
	}

	public static void CreateFromCsvRow(string[] array)
	{
		LoadCSV(0, array);
	}

	public static WordEntry GetWordEntry(long id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		if (Singleton<WordEntryGlobalManager>.Instance != null)
		{
			value = Singleton<WordEntryGlobalManager>.Instance.GetWordEntry((ulong)id);
			if (value != null)
			{
				return value;
			}
		}
		return null;
	}

	public static List<WordEntry> GetWordEntryByGroup(long groupId)
	{
		if (mTemplateGroupList.TryGetValue(groupId, out var value))
		{
			return value;
		}
		return new List<WordEntry>();
	}

	public static void ParseWordEntryType()
	{
		foreach (KeyValuePair<long, WordEntry> mTemplate in mTemplateList)
		{
			mTemplate.Value.wordEntryType = WordEntryType.GetWordEntryType(mTemplate.Value.worldType);
		}
	}

	public static void ClearModData()
	{
		DataMgr.ForeachClearDictionary(mTemplateList);
		DataMgr.ForeachClearDictionary(mTemplateGroupList);
	}

	public void Save(JsonWriterWrap jsonData)
	{
		jsonData.WriteProperty("id", id);
		jsonData.WriteProperty("worldType", worldType);
		jsonData.WriteProperty("group", groupId);
		jsonData.WriteProperty("ratetype", ratetype);
		jsonData.WriteProperty("rate", rate);
		jsonData.WriteProperty("min", min);
		jsonData.WriteProperty("max", max);
		jsonData.WriteProperty("desId", desId);
		jsonData.WriteProperty("quality", quality);
	}

	public void Load(JsonData jsonData)
	{
		if (jsonData.ContainsKey("id"))
		{
			id = (int)jsonData["id"];
		}
		if (jsonData.ContainsKey("worldType"))
		{
			worldType = (int)jsonData["worldType"];
		}
		if (jsonData.ContainsKey("group"))
		{
			groupId = (int)jsonData["group"];
		}
		if (jsonData.ContainsKey("ratetype"))
		{
			ratetype = (byte)(int)jsonData["ratetype"];
		}
		if (jsonData.ContainsKey("rate"))
		{
			rate = (short)(int)jsonData["rate"];
		}
		if (jsonData.ContainsKey("min"))
		{
			min = (short)(int)jsonData["min"];
		}
		if (jsonData.ContainsKey("max"))
		{
			max = (short)(int)jsonData["max"];
		}
		if (jsonData.ContainsKey("desId"))
		{
			desId = (int)jsonData["desId"];
		}
		if (jsonData.ContainsKey("quality"))
		{
			quality = (sbyte)(int)jsonData["quality"];
		}
	}
}
