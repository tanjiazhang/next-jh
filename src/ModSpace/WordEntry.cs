using System.Collections.Generic;

namespace ModSpace;

public class WordEntry : UIItemData
{
	public static Dictionary<long, WordEntry> mTemplateList = new Dictionary<long, WordEntry>();

	public static Dictionary<long, WordEntryGroup> mTemplateGroupList = new Dictionary<long, WordEntryGroup>();

	[MyCustom(LocalStringType.modreflect_word_id_name, LocalStringType.None, InputGroupType.None, "", false)]
	public long id;

	[MyCustom(LocalStringType.modreflect_word_type_name, LocalStringType.None, InputGroupType.WordEntryTypeGroup, "", false)]
	public int worldType;

	public long groupId;

	public byte ratetype;

	[MyCustom(LocalStringType.modreflect_word_rate_name, LocalStringType.None, InputGroupType.None, "", false)]
	public int rate;

	[MyCustom(LocalStringType.modreflect_word_min_name, LocalStringType.None, InputGroupType.None, "", false)]
	public int min;

	[MyCustom(LocalStringType.modreflect_word_max_name, LocalStringType.None, InputGroupType.None, "", false)]
	public int max;

	public AnswerConditions condition;

	public int desId;

	public sbyte quality;

	public string xjConditionSpecial;

	public static int ModReserveId = 0;

	public static int MaxGroupId = 300000;

	public static bool IsModReserve(long id)
	{
		return id >= 300000000;
	}

	public static string GetTableName()
	{
		return "wordentry";
	}

	public override long GetId()
	{
		return id;
	}

	public override string GetName()
	{
		if (string.IsNullOrEmpty(m_Name))
		{
			m_Name = WordEntryType.GetWordEntryTypeName(worldType);
			if (string.IsNullOrEmpty(m_Name))
			{
				m_Name = "词条组" + groupId;
			}
		}
		return m_Name;
	}

	public string ToStringDB()
	{
		return string.Join("#", id, worldType, groupId, ratetype, rate, min, max, "", 300000 + worldType, quality, "", m_Name);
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
			int.TryParse(array[num++], out wordEntry.rate);
			int.TryParse(array[num++], out wordEntry.min);
			int.TryParse(array[num++], out wordEntry.max);
			wordEntry.condition = AnswerManager.ParseAnswers(array[num++], 0);
			int.TryParse(array[num++], out wordEntry.desId);
			sbyte.TryParse(array[num++], out wordEntry.quality);
			wordEntry.xjConditionSpecial = array[num++];
			if (num < array.Length)
			{
				wordEntry.m_Name = array[num++];
			}
			mTemplateList[wordEntry.id] = wordEntry;
			AddGroupProto(wordEntry);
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

	public static WordEntry GetWordEntry(int id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public static void CreatePrototypeGroup()
	{
		WordEntry wordEntry = new WordEntry();
		wordEntry.groupId = ++MaxGroupId;
		int num = AddGroupProto(wordEntry);
		wordEntry.id = num + wordEntry.groupId * 1000;
		mTemplateList.Add(wordEntry.id, wordEntry);
	}

	private static int AddGroupProto(WordEntry entry)
	{
		if (!mTemplateGroupList.TryGetValue(entry.groupId, out var value))
		{
			value = new WordEntryGroup();
			value.id = entry.groupId;
			mTemplateGroupList.Add(entry.groupId, value);
		}
		value.list.Add(entry);
		return value.list.Count;
	}

	public static void CreatePrototype(long groupId)
	{
		WordEntry wordEntry = new WordEntry();
		wordEntry.groupId = groupId;
		int num = AddGroupProto(wordEntry);
		wordEntry.id = num + wordEntry.groupId * 1000;
		mTemplateList.Add(wordEntry.id, wordEntry);
	}
}
