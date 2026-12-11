using System.Collections.Generic;
using System.Linq;
using Excalibur;
using LitJson;

namespace SweetPotato;

public class WordEntryGlobalManager : Singleton<WordEntryGlobalManager>
{
	private Dictionary<ulong, WordEntryType> m_RandomCreateWordEntryType = new Dictionary<ulong, WordEntryType>();

	private ulong m_RandomCreateWordEntryTypeIdGenerator = 20000000uL;

	private Dictionary<ulong, WordEntry> m_RandomCreateWordEntry = new Dictionary<ulong, WordEntry>();

	private ulong m_RandomCreateWordEntryIdGenerator = 20000000uL;

	private Dictionary<string, ulong> m_ExistKeyAndWordEntryId = new Dictionary<string, ulong>();

	public void Clear()
	{
		ReGenerateInstance();
	}

	public WordEntryType GetWordEntryType(ulong id)
	{
		if (m_RandomCreateWordEntryType.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public WordEntry GetWordEntry(ulong id)
	{
		if (m_RandomCreateWordEntry.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	private string GetWordEntryKey(WordEntry wordEntry, WordEntryType wordEntryType)
	{
		return $"{wordEntry.min}-{wordEntry.max}-{wordEntry.quality}-{wordEntryType.param0}-{wordEntryType.param1}-{wordEntryType.param2}-{wordEntryType.param3}-{wordEntryType.paramstr}" + $"{Stringlang.GetStr(wordEntryType.wname)}-{wordEntryType.isPCT}";
	}

	private bool GetOutExistWordEntry(WordEntry wordEntry, WordEntryType wordEntryType, out WordEntry existWordEntry)
	{
		existWordEntry = null;
		string wordEntryKey = GetWordEntryKey(wordEntry, wordEntryType);
		if (m_ExistKeyAndWordEntryId.TryGetValue(wordEntryKey, out var value) && m_RandomCreateWordEntry.TryGetValue(value, out var value2))
		{
			existWordEntry = value2;
			return true;
		}
		return false;
	}

	public WordEntryItem CreateOneWrodEntryTypeByRandomGroupId(int groupId)
	{
		List<WordEntryRandom> byGroupId = WordEntryRandom.GetByGroupId(groupId);
		if (byGroupId == null || byGroupId.Count == 0)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("WordEntryRandom gourpId {0} is 空", groupId);
			}
			return null;
		}
		WordEntryRandom wordEntryRandom = byGroupId[Tools.RandomInt(0, byGroupId.Count)];
		List<WordEntryRandomType> byGroupId2 = WordEntryRandomType.GetByGroupId(wordEntryRandom.randomTypeGroupId);
		if (byGroupId2 == null || byGroupId2.Count == 0)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("WordEntryRandomType gourpId {0} is 空", wordEntryRandom.randomTypeGroupId);
			}
			return null;
		}
		WordEntryRandomType wordEntryRandomType = byGroupId2[Tools.RandomInt(0, byGroupId2.Count)];
		SpellPrototype spellPrototype = null;
		SpellEffect spellEffect = null;
		switch (wordEntryRandom.type)
		{
		case 0:
			spellPrototype = SpellPrototype.GetSpellProtype(wordEntryRandom.typeValue);
			if (spellPrototype == null)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("SpellPrototype id {0} is 空", wordEntryRandom.typeValue);
				}
				return null;
			}
			break;
		case 1:
			spellEffect = SpellEffect.GetInfoById(wordEntryRandom.typeValue);
			if (spellEffect == null)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("SpellEffect id {0} is 空", wordEntryRandom.typeValue);
				}
				return null;
			}
			break;
		}
		ulong num = m_RandomCreateWordEntryTypeIdGenerator++;
		WordEntryType wordEntryType = new WordEntryType();
		wordEntryType.wordtype = (int)num;
		wordEntryType.wname = wordEntryRandomType.name;
		wordEntryType.isPCT = wordEntryRandomType.isPct;
		wordEntryType.wordfunction = wordEntryRandomType.wordFunctionType;
		switch (wordEntryRandomType.wordFunctionType)
		{
		case 0:
		case 1:
		case 2:
		case 3:
		case 6:
		case 7:
			wordEntryType.param0 = wordEntryRandomType.param0;
			wordEntryType.param1 = wordEntryRandomType.param1;
			wordEntryType.param2 = wordEntryRandomType.param2;
			wordEntryType.param3 = wordEntryRandomType.param3;
			wordEntryType.paramstr = wordEntryRandomType.paramstr;
			break;
		case 8:
		case 10:
			wordEntryType.param0 = wordEntryRandomType.param0;
			if (spellPrototype != null)
			{
				wordEntryType.param1 = 0;
				wordEntryType.param2 = spellPrototype.id;
			}
			if (spellEffect != null)
			{
				wordEntryType.param1 = 4;
				wordEntryType.param2 = spellEffect.id;
			}
			wordEntryType.paramstr = wordEntryRandomType.paramstr;
			break;
		}
		ulong num2 = m_RandomCreateWordEntryIdGenerator++;
		WordEntry wordEntry = new WordEntry();
		wordEntry.id = (int)num2;
		wordEntry.worldType = wordEntryType.wordtype;
		wordEntry.min = (short)wordEntryRandomType.min;
		wordEntry.max = (short)wordEntryRandomType.max;
		wordEntry.desId = wordEntryRandomType.descId;
		wordEntry.quality = (sbyte)wordEntryRandomType.quality;
		wordEntry.groupId = (int)num2;
		if (GetOutExistWordEntry(wordEntry, wordEntryType, out var existWordEntry))
		{
			wordEntry = existWordEntry;
			m_RandomCreateWordEntryIdGenerator--;
			m_RandomCreateWordEntryTypeIdGenerator--;
		}
		else
		{
			m_RandomCreateWordEntryType[num] = wordEntryType;
			m_RandomCreateWordEntry[num2] = wordEntry;
			string wordEntryKey = GetWordEntryKey(wordEntry, wordEntryType);
			m_ExistKeyAndWordEntryId[wordEntryKey] = (ulong)wordEntry.id;
		}
		int wvalue = Tools.RandomInt(wordEntryRandomType.min, wordEntryRandomType.max);
		return new WordEntryItem
		{
			id = wordEntry.id,
			wvalue = wvalue
		};
	}

	public void Save(JsonWriterWrap data)
	{
		JsonWriterWrap jsonWriterWrap = data.NewJsonData("WordEntryManagerData");
		jsonWriterWrap.WriteObjectStart();
		jsonWriterWrap.WritePropertyJson("m_RandomCreateWordEntryType_Keys", m_RandomCreateWordEntryType.Keys.ToList());
		foreach (KeyValuePair<ulong, WordEntryType> item in m_RandomCreateWordEntryType)
		{
			string name = "m_RandomCreateWordEntryType_" + item.Key;
			JsonWriterWrap jsonWriterWrap2 = jsonWriterWrap.NewJsonData(name);
			jsonWriterWrap2.WriteObjectStart();
			item.Value.Save(jsonWriterWrap2);
			jsonWriterWrap2.WriteEndObject();
		}
		jsonWriterWrap.WriteProperty("m_RandomCreateWordEntryTypeIdGenerator", m_RandomCreateWordEntryTypeIdGenerator);
		jsonWriterWrap.WritePropertyJson("m_RandomCreateWordEntry_Keys", m_RandomCreateWordEntry.Keys.ToList());
		foreach (KeyValuePair<ulong, WordEntry> item2 in m_RandomCreateWordEntry)
		{
			string name2 = "m_RandomCreateWordEntry_" + item2.Key;
			JsonWriterWrap jsonWriterWrap3 = jsonWriterWrap.NewJsonData(name2);
			jsonWriterWrap3.WriteObjectStart();
			item2.Value.Save(jsonWriterWrap3);
			jsonWriterWrap3.WriteEndObject();
		}
		jsonWriterWrap.WriteProperty("m_RandomCreateWordEntryIdGenerator", m_RandomCreateWordEntryIdGenerator);
		jsonWriterWrap.WriteEndObject();
	}

	public void Load(JsonData data)
	{
		if (data.ContainsKey("WordEntryManagerData"))
		{
			JsonData jsonData = data["WordEntryManagerData"];
			if (jsonData.ContainsKey("m_RandomCreateWordEntryType_Keys"))
			{
				foreach (int item in JsonMapper.ToObject<List<int>>(jsonData["m_RandomCreateWordEntryType_Keys"].ToString()))
				{
					string text = "m_RandomCreateWordEntryType_" + item;
					if (jsonData.ContainsKey(text))
					{
						WordEntryType wordEntryType = new WordEntryType();
						wordEntryType.Load(jsonData[text]);
						m_RandomCreateWordEntryType[(ulong)item] = wordEntryType;
					}
				}
			}
			if (jsonData.ContainsKey("m_RandomCreateWordEntryTypeIdGenerator"))
			{
				m_RandomCreateWordEntryTypeIdGenerator = ulong.Parse(jsonData["m_RandomCreateWordEntryTypeIdGenerator"].ToString());
			}
			if (jsonData.ContainsKey("m_RandomCreateWordEntry_Keys"))
			{
				foreach (int item2 in JsonMapper.ToObject<List<int>>(jsonData["m_RandomCreateWordEntry_Keys"].ToString()))
				{
					string text2 = "m_RandomCreateWordEntry_" + item2;
					if (jsonData.ContainsKey(text2))
					{
						WordEntry wordEntry = new WordEntry();
						wordEntry.Load(jsonData[text2]);
						m_RandomCreateWordEntry[(ulong)item2] = wordEntry;
					}
				}
			}
			if (jsonData.ContainsKey("m_RandomCreateWordEntryIdGenerator"))
			{
				m_RandomCreateWordEntryIdGenerator = ulong.Parse(jsonData["m_RandomCreateWordEntryIdGenerator"].ToString());
			}
			ParseKey();
		}
		foreach (KeyValuePair<ulong, WordEntry> item3 in m_RandomCreateWordEntry)
		{
			WordEntryType wordEntryTypeFromWordId = WordEntryType.GetWordEntryTypeFromWordId(item3.Value.id);
			if (wordEntryTypeFromWordId != null)
			{
				int wordfunction = wordEntryTypeFromWordId.wordfunction;
				if (wordfunction == 0 || wordfunction == 8 || wordfunction == 10)
				{
					if (wordEntryTypeFromWordId.param1 == 0 && SpellPrototype.GetSpellProtype(wordEntryTypeFromWordId.param2) == null && Debuger.EnableLog)
					{
						Debuger.LogErrorFormat("随机词条id:{0} 的对应技能id:{1} 不存在 请检查", item3.Value.id, wordEntryTypeFromWordId.param2);
					}
					if (wordEntryTypeFromWordId.param1 == 4 && SpellEffect.GetInfoById(wordEntryTypeFromWordId.param2) == null && Debuger.EnableLog)
					{
						Debuger.LogErrorFormat("随机词条id:{0} 的对应技能effect id:{1} 不存在 请检查", item3.Value.id, wordEntryTypeFromWordId.param2);
					}
				}
			}
			else if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("随机词条id:{0} 对应 WordEntryType id:{1} 不存在 请检查", item3.Value.id, item3.Value.worldType);
			}
		}
	}

	private void ParseKey()
	{
		foreach (WordEntry value in m_RandomCreateWordEntry.Values)
		{
			foreach (WordEntryType value2 in m_RandomCreateWordEntryType.Values)
			{
				string wordEntryKey = GetWordEntryKey(value, value2);
				m_ExistKeyAndWordEntryId[wordEntryKey] = (ulong)value.id;
			}
		}
	}
}
