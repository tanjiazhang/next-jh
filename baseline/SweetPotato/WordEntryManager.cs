using System.Collections.Generic;
using Unity.Profiling;

namespace SweetPotato;

public class WordEntryManager
{
	[MemoryInclude(false)]
	public NpcEntity m_UnitEntity;

	public Dictionary<int, int> m_WordEntryValue = new Dictionary<int, int>();

	public Dictionary<long, int> m_WordEntryIdCount = new Dictionary<long, int>();

	public List<SpellAura> m_SpellAuraList = new List<SpellAura>();

	public Dictionary<int, int> m_AttriFromWordEntry = new Dictionary<int, int>();

	public Dictionary<int, int> m_HideAttriFromWordEntry = new Dictionary<int, int>();

	public Dictionary<int, Dictionary<long, Dictionary<int, int>>> m_HideAttriFromWordEntryByAffectType = new Dictionary<int, Dictionary<long, Dictionary<int, int>>>();

	public Dictionary<int, Dictionary<int, int>> m_HideAttriFromWordEntryComplex = new Dictionary<int, Dictionary<int, int>>();

	private static readonly ProfilerMarker sAddEntryValuePlayer = new ProfilerMarker("WordEntryManager.AddEntryValue.Player");

	private static readonly ProfilerMarker sAddEntryValueCommon = new ProfilerMarker("WordEntryManager.AddEntryValue.Common");

	private static readonly ProfilerMarker sCalAttriFromWordEntry = new ProfilerMarker("CalAttriFromWordEntry");

	private static readonly ProfilerMarker sCalAttriFromWordEntryStr = new ProfilerMarker("CalAttriFromWordEntry.string");

	private static readonly ProfilerMarker sReCalWordEntry = new ProfilerMarker("WordEntryManager.ReCalWordEntry");

	private static readonly ProfilerMarker sReCalWordEntry_SpellAura = new ProfilerMarker("ReCalWordEntry.SpellAura");

	private static readonly ProfilerMarker sReCalWordEntry_ItemStorage = new ProfilerMarker("ReCalWordEntry.ItemStorage");

	private static readonly ProfilerMarker sReCalWordEntry_MiJi = new ProfilerMarker("ReCalWordEntry.MiJi");

	private static readonly ProfilerMarker sReCalWordEntry_JingMai = new ProfilerMarker("ReCalWordEntry.JingMai");

	private static readonly ProfilerMarker sReCalWordEntry_JingJie = new ProfilerMarker("ReCalWordEntry.JingJie");

	private static readonly ProfilerMarker sReCalWordEntry_QingGong = new ProfilerMarker("ReCalWordEntry.QingGong");

	private static readonly ProfilerMarker sReCalWordEntry_Stunt = new ProfilerMarker("ReCalWordEntry.Stunt");

	private static readonly ProfilerMarker sReCalWordEntry_LianZhao = new ProfilerMarker("ReCalWordEntry.LianZhao");

	private static readonly ProfilerMarker sReCalWordEntry_CalAttri = new ProfilerMarker("ReCalWordEntry.CalAttri");

	private static readonly ProfilerMarker sReCalWordEntry_JingMai1 = new ProfilerMarker("ReCalWordEntry.JingMai.1");

	private static readonly ProfilerMarker sReCalWordEntry_JingMai2 = new ProfilerMarker("ReCalWordEntry.JingMai.2");

	private static readonly ProfilerMarker sReCalWordEntry_JingMai3 = new ProfilerMarker("ReCalWordEntry.JingMai.3");

	private static readonly ProfilerMarker sReCalWordEntry_JingMai4 = new ProfilerMarker("ReCalWordEntry.JingMai.4");

	public WordEntryManager(NpcEntity unitEntity)
	{
		m_UnitEntity = unitEntity;
	}

	public int GetWordEntryIdCount(int tid)
	{
		if (m_WordEntryIdCount.ContainsKey(tid))
		{
			return m_WordEntryIdCount[tid];
		}
		return 0;
	}

	public void AddEntryValue(long tid, int tvalue)
	{
		using (sAddEntryValuePlayer.Auto())
		{
			if (WorldManager.Instance.IsPlayer(m_UnitEntity.guid))
			{
				if (m_WordEntryIdCount.ContainsKey(tid))
				{
					m_WordEntryIdCount[tid]++;
				}
				else
				{
					m_WordEntryIdCount.Add(tid, 1);
				}
			}
		}
		using (sAddEntryValueCommon.Auto())
		{
			WordEntryType wordEntryTypeFromWordId = WordEntryType.GetWordEntryTypeFromWordId(tid);
			if (wordEntryTypeFromWordId != null)
			{
				if (m_WordEntryValue.ContainsKey(wordEntryTypeFromWordId.wordtype))
				{
					m_WordEntryValue[wordEntryTypeFromWordId.wordtype] += tvalue;
				}
				else
				{
					m_WordEntryValue.Add(wordEntryTypeFromWordId.wordtype, tvalue);
				}
			}
		}
	}

	public void AddAttriFromWordEntryValue(int tid, int tvalue)
	{
		if (m_AttriFromWordEntry.ContainsKey(tid))
		{
			m_AttriFromWordEntry[tid] += tvalue;
		}
		else
		{
			m_AttriFromWordEntry.Add(tid, tvalue);
		}
	}

	public void AddHideAttriFromWordEntryValue(int tid, int tvalue)
	{
		if (m_HideAttriFromWordEntry.ContainsKey(tid))
		{
			m_HideAttriFromWordEntry[tid] += tvalue;
		}
		else
		{
			m_HideAttriFromWordEntry.Add(tid, tvalue);
		}
	}

	public int GetHideAttriFromWordEntry(AttriType attriType)
	{
		int result = 0;
		if (m_HideAttriFromWordEntry.ContainsKey((int)attriType))
		{
			result = m_HideAttriFromWordEntry[(int)attriType];
		}
		return result;
	}

	public void AddHideAttriFromWordEntryByAffectTypeValue(int affectType, int typeInAffectType, int tid, int tvalue)
	{
		if (!m_HideAttriFromWordEntryByAffectType.ContainsKey(affectType))
		{
			m_HideAttriFromWordEntryByAffectType.Add(affectType, new Dictionary<long, Dictionary<int, int>>());
		}
		if (m_HideAttriFromWordEntryByAffectType[affectType].ContainsKey(typeInAffectType))
		{
			if (m_HideAttriFromWordEntryByAffectType[affectType][typeInAffectType].ContainsKey(tid))
			{
				m_HideAttriFromWordEntryByAffectType[affectType][typeInAffectType][tid] += tvalue;
			}
			else
			{
				m_HideAttriFromWordEntryByAffectType[affectType][typeInAffectType][tid] = tvalue;
			}
		}
		else
		{
			m_HideAttriFromWordEntryByAffectType[affectType][typeInAffectType] = new Dictionary<int, int>();
			m_HideAttriFromWordEntryByAffectType[affectType][typeInAffectType][tid] = tvalue;
		}
	}

	public int GetHideAttriFromWordEntryByAffectType(int affectType, long type, int tid)
	{
		int value = 0;
		if (m_HideAttriFromWordEntryByAffectType.ContainsKey(affectType) && m_HideAttriFromWordEntryByAffectType[affectType].ContainsKey(type))
		{
			m_HideAttriFromWordEntryByAffectType[affectType][type].TryGetValue(tid, out value);
		}
		return value;
	}

	public void AddHideAttriFromWordEntryByComplexType(int complexId, int tid, int tvalue)
	{
		if (m_HideAttriFromWordEntryComplex.ContainsKey(tid))
		{
			if (m_HideAttriFromWordEntryComplex[tid].ContainsKey(complexId))
			{
				m_HideAttriFromWordEntryComplex[tid][complexId] += tvalue;
			}
			else
			{
				m_HideAttriFromWordEntryComplex[tid].Add(complexId, tvalue);
			}
		}
		else
		{
			m_HideAttriFromWordEntryComplex[tid] = new Dictionary<int, int>();
			m_HideAttriFromWordEntryComplex[tid].Add(complexId, tvalue);
		}
	}

	public int GetHideAttriFromWordEntryByComplexType(int complexId, int tid)
	{
		int num = 0;
		if (m_HideAttriFromWordEntryComplex.ContainsKey(tid))
		{
			foreach (KeyValuePair<int, int> item in m_HideAttriFromWordEntryComplex[tid])
			{
				if ((item.Key | complexId) == complexId)
				{
					num += item.Value;
				}
			}
		}
		return num;
	}

	public void GetModifiedValueInEffect(AttriType attriType, SpellEffect spellEffect, ref int value)
	{
		value += GetHideAttriInEffect(attriType, spellEffect);
		value = (int)((float)value * (1f + (float)GetHideAttriInEffect(attriType + 1000, spellEffect) / 100f));
	}

	public void GetModifiedValueInAttack(AttriType attriType, SpellPrototype spellPrototype, ref float value, SpellEffect spellEffect = null)
	{
		value += GetHideAttriInAttack(attriType, spellPrototype, spellEffect);
		value = value * (float)(100 + GetHideAttriInAttack(attriType + 1000, spellPrototype, spellEffect)) / 100f;
	}

	public void GetModifiedValueInAttack(AttriType attriType, SpellPrototype spellPrototype, ref int value, SpellEffect spellEffect = null)
	{
		value += GetHideAttriInAttack(attriType, spellPrototype, spellEffect);
		long num = GetHideAttriInAttack(attriType + 1000, spellPrototype, spellEffect) + 100;
		long num2 = value * num;
		value = (int)(num2 / 100);
	}

	public int GetHideAttriInEffect(AttriType attriType, SpellEffect spellEffect)
	{
		return 0 + GetHideAttriFromWordEntryByAffectType(4, spellEffect.id, (int)attriType);
	}

	public int GetHideAttriInAttack(AttriType attriType, SpellPrototype spellPrototype, SpellEffect spellEffect = null)
	{
		int num = 0;
		if (spellPrototype != null)
		{
			TAOLU_TYPE curTaoluType = m_UnitEntity.m_SpellManager.curTaoluType;
			PIANXIANG_STATE pianxiang = (PIANXIANG_STATE)spellPrototype.pianxiang;
			int wordType = spellPrototype.wordType;
			int complexType = GetComplexType(wordType, (int)curTaoluType);
			num += GetHideAttriFromWordEntry(attriType);
			num += GetHideAttriFromWordEntryByAffectType(0, spellPrototype.id, (int)attriType);
			num += GetHideAttriFromWordEntryByAffectType(2, (long)curTaoluType, (int)attriType);
			num += GetHideAttriFromWordEntryByAffectType(3, (long)pianxiang, (int)attriType);
			num += GetHideAttriFromWordEntryByAffectType(1, wordType, (int)attriType);
			if (spellEffect != null)
			{
				num += GetHideAttriFromWordEntryByAffectType(4, spellEffect.id, (int)attriType);
			}
			num += GetHideAttriFromWordEntryByComplexType(complexType, (int)attriType);
		}
		return num;
	}

	public float GetPianXiangMuti(AttriType attritype)
	{
		float num = 1f;
		if (attritype >= AttriType.Yin && attritype <= AttriType.Du)
		{
			foreach (KeyValuePair<int, int> item in m_WordEntryValue)
			{
				WordEntryType wordEntryType = WordEntryType.GetWordEntryType(item.Key);
				if (wordEntryType != null && wordEntryType.wordfunction == 4 && wordEntryType.param0 == (int)attritype)
				{
					num += (float)item.Value / (float)wordEntryType.param2 / 100f * ((float)wordEntryType.param1 / 100f);
				}
			}
		}
		return num;
	}

	public void CalAttriFromWordEntry()
	{
		using (sCalAttriFromWordEntry.Auto())
		{
			m_AttriFromWordEntry.Clear();
			m_HideAttriFromWordEntry.Clear();
			m_HideAttriFromWordEntryComplex.Clear();
			m_HideAttriFromWordEntryByAffectType.Clear();
			foreach (KeyValuePair<int, int> item in m_WordEntryValue)
			{
				WordEntryType wordEntryType = WordEntryType.GetWordEntryType(item.Key);
				if (wordEntryType == null)
				{
					continue;
				}
				if (wordEntryType.wordfunction == 0)
				{
					AddAttriFromWordEntryValue(wordEntryType.param0, item.Value);
				}
				else if (wordEntryType.wordfunction == 1)
				{
					AddAttriFromWordEntryValue(wordEntryType.param0, item.Value);
					AddAttriFromWordEntryValue(wordEntryType.param1, item.Value);
				}
				else if (wordEntryType.wordfunction == 2)
				{
					AddAttriFromWordEntryValue(wordEntryType.param0, item.Value);
					AddAttriFromWordEntryValue(wordEntryType.param1, item.Value);
					AddAttriFromWordEntryValue((int)wordEntryType.param2, item.Value);
				}
				else if (wordEntryType.wordfunction == 3)
				{
					using (sCalAttriFromWordEntryStr.Auto())
					{
						int[] paramInts = wordEntryType.GetParamInts();
						if (paramInts != null)
						{
							foreach (int tid in paramInts)
							{
								AddAttriFromWordEntryValue(tid, item.Value);
							}
						}
					}
				}
				else if (wordEntryType.wordfunction == 5)
				{
					AddHideAttriFromWordEntryValue(wordEntryType.param0, item.Value);
				}
				else if (wordEntryType.wordfunction == 6)
				{
					AddHideAttriFromWordEntryValue(wordEntryType.param0, item.Value);
					AddHideAttriFromWordEntryValue(wordEntryType.param1, item.Value);
				}
				else if (wordEntryType.wordfunction == 7)
				{
					using (sCalAttriFromWordEntryStr.Auto())
					{
						int[] paramInts2 = wordEntryType.GetParamInts();
						if (paramInts2 != null)
						{
							foreach (int tid2 in paramInts2)
							{
								AddHideAttriFromWordEntryValue(tid2, item.Value);
							}
						}
					}
				}
				else if (wordEntryType.wordfunction == 8)
				{
					AddHideAttriFromWordEntryByAffectTypeValue(wordEntryType.param1, (int)wordEntryType.param2, wordEntryType.param0, item.Value);
				}
				else if (wordEntryType.wordfunction == 12)
				{
					int[] paramInts3 = wordEntryType.GetParamInts();
					if (paramInts3 != null)
					{
						for (int k = 0; k < paramInts3.Length; k++)
						{
							AddHideAttriFromWordEntryByAffectTypeValue(wordEntryType.param1, paramInts3[k], wordEntryType.param0, item.Value);
						}
					}
				}
				else if (wordEntryType.wordfunction == 9)
				{
					int complexType = GetComplexType(wordEntryType.param1, (int)wordEntryType.param2);
					AddHideAttriFromWordEntryByComplexType(complexType, wordEntryType.param0, item.Value);
				}
				else if (wordEntryType.wordfunction == 10)
				{
					using (sCalAttriFromWordEntryStr.Auto())
					{
						int[] paramInts4 = wordEntryType.GetParamInts();
						if (paramInts4 != null)
						{
							foreach (int tid3 in paramInts4)
							{
								AddHideAttriFromWordEntryByAffectTypeValue(wordEntryType.param1, (int)wordEntryType.param2, tid3, item.Value);
							}
						}
					}
				}
				else
				{
					if (wordEntryType.wordfunction != 11)
					{
						continue;
					}
					using (sCalAttriFromWordEntryStr.Auto())
					{
						int[] paramInts5 = wordEntryType.GetParamInts();
						if (paramInts5 != null)
						{
							foreach (int tid4 in paramInts5)
							{
								int complexType2 = GetComplexType(wordEntryType.param1, (int)wordEntryType.param2);
								AddHideAttriFromWordEntryByComplexType(complexType2, tid4, item.Value);
							}
						}
					}
				}
			}
		}
	}

	public static int GetComplexType(int p1, int p2)
	{
		return ((p1 >= -1) ? (1 << p1) : 0) | ((p2 >= -1) ? (1 << p2 + 21) : 0);
	}

	public void AddWordEntryFromSpellEffect(SpellAura spellAura)
	{
		m_SpellAuraList.Add(spellAura);
		ReCalWordEntry();
	}

	public void RemoveWordEntryFromSpellEffect(SpellAura spellAura)
	{
		m_SpellAuraList.Remove(spellAura);
		ReCalWordEntry();
	}

	public void ReCalWordEntry()
	{
		using (sReCalWordEntry.Auto())
		{
			m_WordEntryValue.Clear();
			m_WordEntryIdCount.Clear();
			using (sReCalWordEntry_SpellAura.Auto())
			{
				foreach (SpellAura spellAura in m_SpellAuraList)
				{
					if (!spellAura.m_worked)
					{
						continue;
					}
					foreach (WordEntryItem item2 in spellAura.m_WordEntry)
					{
						AddEntryValue(item2.id, item2.wvalue);
					}
				}
			}
			using (sReCalWordEntry_ItemStorage.Auto())
			{
				if (m_UnitEntity.m_itemStorage != null)
				{
					for (int i = 0; i < 12; i++)
					{
						Item item = m_UnitEntity.m_itemStorage.GetItem(i);
						if (item == null)
						{
							continue;
						}
						foreach (WordEntryItem wordEntry in item.m_WordEntryList)
						{
							AddEntryValue(wordEntry.id, wordEntry.wvalue);
						}
					}
				}
			}
			using (sReCalWordEntry_MiJi.Auto())
			{
				if (m_UnitEntity.m_MiJiMgr != null && m_UnitEntity.m_SpellManager != null)
				{
					foreach (long playerCurUseSpellNodeId in m_UnitEntity.m_MiJiMgr.m_graphMgr.GetPlayerCurUseSpellNodeIdList())
					{
						List<WordEntryItem> value = null;
						if (!m_UnitEntity.m_MiJiMgr.m_graphMgr.m_DirWordEntry.TryGetValue(playerCurUseSpellNodeId, out value))
						{
							continue;
						}
						foreach (WordEntryItem item3 in value)
						{
							AddEntryValue(item3.id, item3.wvalue);
						}
					}
				}
			}
			using (sReCalWordEntry_JingMai.Auto())
			{
				if (m_UnitEntity.m_JingMaiGraphMgr != null)
				{
					if (m_UnitEntity.m_JingMaiGraphMgr.m_DirActiveNodeNormal != null)
					{
						foreach (int item4 in m_UnitEntity.m_JingMaiGraphMgr.m_DirActiveNodeNormal)
						{
							List<WordEntryItem> value2 = null;
							if (m_UnitEntity.m_JingMaiGraphMgr.m_DirNodeForbid.Contains(item4))
							{
								continue;
							}
							if (m_UnitEntity.m_JingMaiGraphMgr.m_DirWordEntry.TryGetValue(item4, out value2))
							{
								foreach (WordEntryItem item5 in value2)
								{
									AddEntryValue(item5.id, item5.wvalue);
								}
							}
							if (m_UnitEntity.m_JingMaiGraphMgr.m_DirWordEntryAddition.TryGetValue(item4, out value2))
							{
								foreach (WordEntryItem item6 in value2)
								{
									AddEntryValue(item6.id, item6.wvalue);
								}
							}
							if (!m_UnitEntity.m_JingMaiGraphMgr.m_DirWordEntryAdditionXinfa.TryGetValue(item4, out value2))
							{
								continue;
							}
							foreach (WordEntryItem item7 in value2)
							{
								AddEntryValue(item7.id, item7.wvalue);
							}
						}
					}
					if (m_UnitEntity.m_JingMaiGraphMgr.m_DirActiveNodeWuZang != null)
					{
						foreach (int item8 in m_UnitEntity.m_JingMaiGraphMgr.m_DirActiveNodeWuZang)
						{
							List<WordEntryItem> value3 = null;
							if (m_UnitEntity.m_JingMaiGraphMgr.m_DirNodeForbid.Contains(item8) || !m_UnitEntity.m_JingMaiGraphMgr.m_DirEquipedNodeWuZang.Contains(item8))
							{
								continue;
							}
							if (m_UnitEntity.m_JingMaiGraphMgr.m_DirWordEntry.TryGetValue(item8, out value3))
							{
								foreach (WordEntryItem item9 in value3)
								{
									AddEntryValue(item9.id, item9.wvalue);
								}
							}
							if (m_UnitEntity.m_JingMaiGraphMgr.m_DirWordEntryAddition.TryGetValue(item8, out value3))
							{
								foreach (WordEntryItem item10 in value3)
								{
									AddEntryValue(item10.id, item10.wvalue);
								}
							}
							if (!m_UnitEntity.m_JingMaiGraphMgr.m_DirWordEntryAdditionXinfa.TryGetValue(item8, out value3))
							{
								continue;
							}
							foreach (WordEntryItem item11 in value3)
							{
								AddEntryValue(item11.id, item11.wvalue);
							}
						}
					}
					if (m_UnitEntity.m_JingMaiEditManager != null)
					{
						foreach (WordEntryItem equipedWordEntry in m_UnitEntity.m_JingMaiEditManager.GetEquipedWordEntryList())
						{
							AddEntryValue(equipedWordEntry.id, equipedWordEntry.wvalue);
						}
					}
					if (!WorldManager.Instance.IsPlayer(m_UnitEntity.guid) && m_UnitEntity.m_JingMaiGraphMgr.m_WordEntryList != null)
					{
						foreach (WordEntryItem wordEntry2 in m_UnitEntity.m_JingMaiGraphMgr.m_WordEntryList)
						{
							AddEntryValue(wordEntry2.id, wordEntry2.wvalue);
						}
					}
				}
			}
			using (sReCalWordEntry_JingJie.Auto())
			{
				if (m_UnitEntity.m_JingJieGraphMgr != null)
				{
					if (WorldManager.Instance.IsPlayer(m_UnitEntity.guid))
					{
						foreach (int item12 in m_UnitEntity.m_JingJieGraphMgr.m_DirActiveNode)
						{
							List<WordEntryItem> value4 = null;
							if (!m_UnitEntity.m_JingJieGraphMgr.m_DirWordEntry.TryGetValue(item12, out value4))
							{
								continue;
							}
							foreach (WordEntryItem item13 in value4)
							{
								AddEntryValue(item13.id, item13.wvalue);
							}
						}
					}
					else
					{
						foreach (WordEntryItem wordEntry3 in m_UnitEntity.m_JingJieGraphMgr.m_WordEntryList)
						{
							AddEntryValue(wordEntry3.id, wordEntry3.wvalue);
						}
					}
				}
			}
			using (sReCalWordEntry_QingGong.Auto())
			{
				if (m_UnitEntity.m_QingGongGraphMgr != null)
				{
					foreach (KeyValuePair<int, int> item14 in m_UnitEntity.m_QingGongGraphMgr.m_DirActiveNode)
					{
						List<WordEntryItem> value5 = null;
						foreach (QingGong_node item15 in QingGong_node.mNodeGroupList[item14.Key])
						{
							if (!m_UnitEntity.m_QingGongGraphMgr.m_DirWordEntry.TryGetValue(item15.id, out value5))
							{
								continue;
							}
							foreach (WordEntryItem item16 in value5)
							{
								AddEntryValue(item16.id, item16.wvalue);
							}
						}
					}
				}
			}
			using (sReCalWordEntry_Stunt.Auto())
			{
				if (m_UnitEntity.m_StuntManager != null)
				{
					foreach (WordEntryItem word in m_UnitEntity.m_StuntManager.words)
					{
						AddEntryValue(word.id, word.wvalue);
					}
				}
			}
			using (sReCalWordEntry_LianZhao.Auto())
			{
				LianZhaoGraphMgr lianZhaoGraphMgr = m_UnitEntity.m_LianZhaoGraphMgr;
				if (lianZhaoGraphMgr != null)
				{
					foreach (KeyValuePair<int, int> item17 in lianZhaoGraphMgr.m_DirActiveNode)
					{
						int value6 = item17.Value;
						foreach (WordEntryItem item18 in lianZhaoGraphMgr.GetWordEntry(value6))
						{
							AddEntryValue(item18.id, item18.wvalue);
						}
					}
				}
			}
			using (sReCalWordEntry_CalAttri.Auto())
			{
				CalAttriFromWordEntry();
			}
			m_UnitEntity.m_AttriManager.SetDirty(128);
		}
	}
}
