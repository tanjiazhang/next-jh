using System;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using UnityEngine;

namespace SweetPotato;

public class WordEntryLooter
{
	public enum CreateHighWordEntryType
	{
		None,
		JingMai,
		LianZhao,
		MiJi,
		QingGong,
		LianQi,
		QiaoShou,
		FengRen
	}

	private static WordEntryLooter mInstance = null;

	private static System.Random rand = new System.Random();

	private static List<WordEntry> wordpool = new List<WordEntry>();

	private static List<WordEntryItem> needRemove = new List<WordEntryItem>();

	private static Dictionary<WordEntry, int> ratepool = new Dictionary<WordEntry, int>();

	private static List<WordEntry> retList = new List<WordEntry>();

	public static WordEntryLooter Instance
	{
		get
		{
			if (mInstance == null)
			{
				mInstance = new WordEntryLooter();
			}
			return mInstance;
		}
	}

	public List<WordEntryItem> LootEntryByGroup(NpcEntity npcEntity, long group, int count, Dictionary<long, int> m_Mod, CreateHighWordEntryType createHighWordEntryType = CreateHighWordEntryType.None, long mijiNodeShuaiXuanXinfaId = -1L, int[] controlPianXiang = null, WordEntryType.PARTTYPE thePartType = WordEntryType.PARTTYPE.PT_NONE)
	{
		int num = 0;
		if (mijiNodeShuaiXuanXinfaId != -1)
		{
			SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(mijiNodeShuaiXuanXinfaId);
			if (spellProtype != null && MiJi_graph.allNodeInfoDic.ContainsKey(spellProtype.id))
			{
				foreach (MiJiNodeInfo item3 in MiJi_graph.allNodeInfoDic[spellProtype.id])
				{
					if (item3 != null)
					{
						item3.nodeId = npcEntity.m_MiJiMgr.m_graphMgr.GetNodeId(item3.nodeGroupId);
						if (npcEntity.m_MiJiMgr.m_graphMgr.IsNodeActive(item3.nodeId))
						{
							num++;
						}
					}
				}
			}
		}
		wordpool.Clear();
		List<WordEntryItem> list = new List<WordEntryItem>();
		List<WordEntry> wordEntryByGroup = WordEntry.GetWordEntryByGroup(group);
		if (wordEntryByGroup == null)
		{
			return list;
		}
		foreach (WordEntry item4 in wordEntryByGroup)
		{
			if (mijiNodeShuaiXuanXinfaId != -1)
			{
				string xjConditionSpecial = item4.xjConditionSpecial;
				if (num <= 0)
				{
					continue;
				}
				int result = 0;
				if (!int.TryParse(xjConditionSpecial, out result) || num != result || (item4.condition != null && !AnswerViewNew.IsMatchAnswerExtraConditions(item4.condition)))
				{
					continue;
				}
				if (thePartType != WordEntryType.PARTTYPE.PT_NONE)
				{
					WordEntryType wordEntryType = WordEntryType.GetWordEntryType(item4.worldType);
					if (DataMgr.GetModId(group) == 0 && wordEntryType != null && wordEntryType.partType != (int)thePartType)
					{
						continue;
					}
				}
				wordpool.Add(item4);
			}
			else
			{
				if (item4.condition != null && !AnswerViewNew.IsMatchAnswerExtraConditions(item4.condition))
				{
					continue;
				}
				if (thePartType != WordEntryType.PARTTYPE.PT_NONE)
				{
					WordEntryType wordEntryType2 = item4.wordEntryType;
					if (DataMgr.GetModId(group) == 0 && wordEntryType2 != null && wordEntryType2.partType != (int)thePartType)
					{
						continue;
					}
				}
				wordpool.Add(item4);
			}
		}
		if (wordpool.Count == 0)
		{
			return list;
		}
		bool flag = npcEntity.m_StuntManager != null;
		if (wordpool[0].ratetype == 0 || wordpool[0].ratetype == 2)
		{
			ratepool.Clear();
			retList.Clear();
			foreach (WordEntry item5 in wordpool)
			{
				if (wordpool[0].ratetype == 2 && item5.rate == 10000)
				{
					retList.Add(item5);
				}
				else
				{
					if (controlPianXiang != null && controlPianXiang.Length != 0 && !controlPianXiang.Contains(item5.worldType))
					{
						continue;
					}
					ratepool.Add(item5, item5.rate);
					if (m_Mod != null && m_Mod.ContainsKey(item5.id))
					{
						ratepool[item5] += m_Mod[item5.id];
					}
					if (item5.quality < 4)
					{
						continue;
					}
					int num2 = 0;
					switch (createHighWordEntryType)
					{
					case CreateHighWordEntryType.JingMai:
						num2 = npcEntity.m_AttriManager.GetAttriResult(AttriType.MoFaXue);
						if (flag)
						{
							ratepool[item5] += Mathf.RoundToInt(10000f * npcEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.JingMaiGaoJiCiTiao, num2));
						}
						break;
					case CreateHighWordEntryType.LianZhao:
						num2 = npcEntity.m_AttriManager.GetAttriResult(AttriType.QiYi);
						if (flag)
						{
							ratepool[item5] += Mathf.RoundToInt(10000f * npcEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.WanZhongGaoJiCiTiao, num2));
						}
						break;
					case CreateHighWordEntryType.MiJi:
						num2 = npcEntity.m_AttriManager.GetAttriResult(AttriType.ShuFa);
						if (flag)
						{
							ratepool[item5] += Mathf.RoundToInt(10000f * npcEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.WuXueGaoJiShuXin, num2));
						}
						break;
					case CreateHighWordEntryType.QingGong:
						num2 = npcEntity.m_AttriManager.GetAttriResult(AttriType.JiuLiang);
						if (flag)
						{
							ratepool[item5] += Mathf.RoundToInt(10000f * npcEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.QingGongGaoJiCiTiao, num2));
						}
						break;
					case CreateHighWordEntryType.LianQi:
						num2 = npcEntity.m_AttriManager.GetAttriResult(AttriType.LianQi);
						if (flag)
						{
							ratepool[item5] += Mathf.RoundToInt(10000f * npcEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.DuanZhaoGaoJiCiTiao, num2));
						}
						break;
					case CreateHighWordEntryType.QiaoShou:
						num2 = npcEntity.m_AttriManager.GetAttriResult(AttriType.QiaoShou);
						if (flag)
						{
							ratepool[item5] += Mathf.RoundToInt(10000f * npcEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.QiaoShouGaoJiCiTiao, num2));
						}
						break;
					case CreateHighWordEntryType.FengRen:
						num2 = npcEntity.m_AttriManager.GetAttriResult(AttriType.FengRen);
						if (flag)
						{
							ratepool[item5] += Mathf.RoundToInt(10000f * npcEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.FengRenGaoJiCiTiao, num2));
						}
						break;
					}
				}
			}
			if (wordpool[0].ratetype == 2)
			{
				int num3 = count - retList.Count;
				if (num3 > 0)
				{
					foreach (WordEntry item6 in Tools.RandomMuti(ratepool, num3))
					{
						retList.Add(item6);
					}
				}
			}
			else
			{
				retList = Tools.RandomMuti(ratepool, count, retList);
			}
			foreach (WordEntry ret in retList)
			{
				if (ret.ratetype != 100)
				{
					int minValue = Mathf.Min(ret.min, ret.max);
					int num4 = Mathf.Max(ret.min, ret.max);
					WordEntryItem item = new WordEntryItem(ret.id, rand.Next(minValue, num4 + 1));
					list.Add(item);
				}
			}
		}
		else if (wordpool[0].ratetype == 1)
		{
			foreach (WordEntry item7 in wordpool)
			{
				int num5 = item7.rate;
				if (m_Mod != null && m_Mod.ContainsKey(item7.id))
				{
					num5 += m_Mod[item7.id];
				}
				if (WordEntry.GetWordEntry(item7.id).quality >= 4)
				{
					int num6 = 0;
					switch (createHighWordEntryType)
					{
					case CreateHighWordEntryType.JingMai:
						num6 = npcEntity.m_AttriManager.GetAttriResult(AttriType.MoFaXue);
						if (flag)
						{
							num5 += Mathf.RoundToInt(10000f * npcEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.JingMaiGaoJiCiTiao, num6));
						}
						break;
					case CreateHighWordEntryType.LianZhao:
						num6 = npcEntity.m_AttriManager.GetAttriResult(AttriType.QiYi);
						if (flag)
						{
							num5 += Mathf.RoundToInt(10000f * npcEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.WanZhongGaoJiCiTiao, num6));
						}
						break;
					case CreateHighWordEntryType.MiJi:
						num6 = npcEntity.m_AttriManager.GetAttriResult(AttriType.ShuFa);
						if (flag)
						{
							num5 += Mathf.RoundToInt(10000f * npcEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.WuXueGaoJiShuXin, num6));
						}
						break;
					case CreateHighWordEntryType.QingGong:
						num6 = npcEntity.m_AttriManager.GetAttriResult(AttriType.JiuLiang);
						if (flag)
						{
							num5 += Mathf.RoundToInt(10000f * npcEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.QingGongGaoJiCiTiao, num6));
						}
						break;
					case CreateHighWordEntryType.LianQi:
						num6 = npcEntity.m_AttriManager.GetAttriResult(AttriType.LianQi);
						if (flag)
						{
							num5 += Mathf.RoundToInt(10000f * npcEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.DuanZhaoGaoJiCiTiao, num6));
						}
						break;
					case CreateHighWordEntryType.QiaoShou:
						num6 = npcEntity.m_AttriManager.GetAttriResult(AttriType.QiaoShou);
						if (flag)
						{
							num5 += Mathf.RoundToInt(10000f * npcEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.QiaoShouGaoJiCiTiao, num6));
						}
						break;
					case CreateHighWordEntryType.FengRen:
						num6 = npcEntity.m_AttriManager.GetAttriResult(AttriType.FengRen);
						if (flag)
						{
							num5 += Mathf.RoundToInt(10000f * npcEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.FengRenGaoJiCiTiao, num6));
						}
						break;
					}
				}
				if (rand.Next(0, 10000) < num5)
				{
					WordEntry wordEntry = item7;
					WordEntryItem item2 = new WordEntryItem(wordEntry.id, rand.Next(wordEntry.min, wordEntry.max + 1));
					list.Add(item2);
				}
			}
		}
		needRemove.Clear();
		foreach (WordEntryItem item8 in list)
		{
			WordEntryType wordEntryTypeFromWordId = WordEntryType.GetWordEntryTypeFromWordId(item8.id);
			if (wordEntryTypeFromWordId == null || wordEntryTypeFromWordId.wordfunction != 13 || wordEntryTypeFromWordId.param0 <= 0)
			{
				continue;
			}
			WordEntryItem createWordEntryItem = Singleton<WordEntryGlobalManager>.Instance.CreateOneWrodEntryTypeByRandomGroupId(wordEntryTypeFromWordId.param0);
			if (createWordEntryItem != null)
			{
				if (list.Where((WordEntryItem e) => e.id == createWordEntryItem.id).Count() > 0)
				{
					needRemove.Add(item8);
					continue;
				}
				item8.id = createWordEntryItem.id;
				item8.wvalue = createWordEntryItem.wvalue;
			}
		}
		foreach (WordEntryItem item9 in needRemove)
		{
			list.Remove(item9);
		}
		return list;
	}

	public List<WordEntryItem> LootEntryByGroup(NpcEntity npcEntity, long group, int count, CreateHighWordEntryType createHighWordEntryType = CreateHighWordEntryType.None, long mijiNodeShuaiXuanXinfaId = -1L, int[] controlPianXiang = null, WordEntryType.PARTTYPE thePartType = WordEntryType.PARTTYPE.PT_NONE)
	{
		return LootEntryByGroup(npcEntity, group, count, null, createHighWordEntryType, mijiNodeShuaiXuanXinfaId, controlPianXiang, thePartType);
	}

	public List<WordEntry> GetGroupWords(long wordgroup)
	{
		return WordEntry.GetWordEntryByGroup(wordgroup);
	}

	public WordEntry GetWord(long wordid)
	{
		WordEntry wordEntry = WordEntry.GetWordEntry(wordid);
		if (wordEntry == null)
		{
			DebugManager.ExDebugLogErrorFormat("word_entry未配置id为{0}的数据", wordid);
		}
		return wordEntry;
	}

	public string GetWordName(long id)
	{
		WordEntry wordEntry = WordEntry.GetWordEntry(id);
		if (wordEntry != null)
		{
			return WordEntryType.GetWordEntryTypeName(wordEntry.worldType);
		}
		return "";
	}

	public bool GetIsPCT(long id)
	{
		WordEntryType wordEntryTypeFromWordId = WordEntryType.GetWordEntryTypeFromWordId(id);
		if (wordEntryTypeFromWordId != null)
		{
			return wordEntryTypeFromWordId.isPCT == 1;
		}
		return false;
	}

	public int GetTitle(long id)
	{
		return WordEntryType.GetWordEntryTypeFromWordId(id)?.title ?? 0;
	}

	public string GetWordDes(long id, int value, bool mbHideValue = false)
	{
		WordEntry wordEntry = WordEntry.GetWordEntry(id);
		if (wordEntry != null)
		{
			string text = Stringlang.GetStr(wordEntry.desId);
			WordEntryType wordEntryTypeFromWordId = WordEntryType.GetWordEntryTypeFromWordId(id);
			if (wordEntryTypeFromWordId != null)
			{
				SpellPrototype spellPrototype = null;
				SpellEffect spellEffect = null;
				if (wordEntryTypeFromWordId.param1 == 0)
				{
					spellPrototype = SpellPrototype.GetSpellProtype(wordEntryTypeFromWordId.param2);
				}
				else if (wordEntryTypeFromWordId.param1 == 4)
				{
					spellEffect = SpellEffect.GetInfoById(wordEntryTypeFromWordId.param2);
				}
				if (spellPrototype != null)
				{
					text = text.Replace("{spellName}", SpellPrototype.GetNameStr(spellPrototype.id));
				}
				if (text.Contains("{spellName}"))
				{
					text = text.Replace("{spellName}", "");
				}
				if (spellEffect != null)
				{
					text = text.Replace("{effectName}", SpellEffect.GetNameStr(spellEffect.id));
				}
				if (text.Contains("{effectName}"))
				{
					text = text.Replace("{effectName}", "");
				}
			}
			try
			{
				bool isPCT = Instance.GetIsPCT(id);
				if (mbHideValue)
				{
					text = string.Format(text, isPCT ? "?" : "?");
				}
				else
				{
					string wordItemValueColor = Tools.GetWordItemValueColor(id, Mathf.Abs(value), mbHideValue);
					string arg = $"<color={wordItemValueColor}>{(isPCT ? $"{Mathf.Abs(value)}%" : $"{Mathf.Abs(value)}")}</color>";
					text = string.Format(text, arg);
					text = ((!isPCT) ? (text + $"({Mathf.Max(Mathf.Abs(wordEntry.min), Mathf.Abs(wordEntry.max))})") : (text + $"({Mathf.Max(Mathf.Abs(wordEntry.min), Mathf.Abs(wordEntry.max))}%)"));
				}
			}
			catch (Exception exception)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("stringformat {0} 错误", text);
				}
				Debug.LogException(exception);
			}
			return text;
		}
		if (Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("WordEntry ID: {0} 不存在", id);
		}
		return "";
	}

	public string GetWordDesNew(long id, int value, bool mbHideValue = false)
	{
		WordEntry wordEntry = WordEntry.GetWordEntry(id);
		if (wordEntry != null)
		{
			string text = Stringlang.GetStr(wordEntry.desId);
			WordEntryType wordEntryTypeFromWordId = WordEntryType.GetWordEntryTypeFromWordId(id);
			if (wordEntryTypeFromWordId != null)
			{
				SpellPrototype spellPrototype = null;
				SpellEffect spellEffect = null;
				if (wordEntryTypeFromWordId.param1 == 0)
				{
					spellPrototype = SpellPrototype.GetSpellProtype(wordEntryTypeFromWordId.param2);
				}
				else if (wordEntryTypeFromWordId.param1 == 4)
				{
					spellEffect = SpellEffect.GetInfoById(wordEntryTypeFromWordId.param2);
				}
				if (spellPrototype != null)
				{
					text = text.Replace("{spellName}", SpellPrototype.GetNameStr(spellPrototype.id));
				}
				if (text.Contains("{spellName}"))
				{
					text = text.Replace("{spellName}", "");
				}
				if (spellEffect != null)
				{
					text = text.Replace("{effectName}", SpellEffect.GetNameStr(spellEffect.id));
				}
				if (text.Contains("{effectName}"))
				{
					text = text.Replace("{effectName}", "");
				}
			}
			try
			{
				bool isPCT = Instance.GetIsPCT(id);
				if (mbHideValue)
				{
					text = string.Format(text, isPCT ? "?" : "?");
				}
				else
				{
					string wordItemValueColor = Tools.GetWordItemValueColor(id, Mathf.Abs(value), mbHideValue);
					string arg = (isPCT ? $"{Mathf.Abs(value)}%" : $"{Mathf.Abs(value)}");
					text = string.Format(text, arg);
					string text2 = "";
					text2 = ((!isPCT) ? (text2 + $"({Mathf.Max(Mathf.Abs(wordEntry.min), Mathf.Abs(wordEntry.max))})") : (text2 + $"({Mathf.Max(Mathf.Abs(wordEntry.min), Mathf.Abs(wordEntry.max))}%)"));
					text += $"<color={wordItemValueColor}>{text2}</color>";
				}
			}
			catch (Exception exception)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("stringformat {0} 错误", text);
				}
				Debug.LogException(exception);
			}
			return text;
		}
		if (Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("WordEntry ID: {0} 不存在", id);
		}
		return "";
	}

	public int GetWordQuality(long id)
	{
		int result = 0;
		WordEntry wordEntry = WordEntry.GetWordEntry(id);
		if (wordEntry != null)
		{
			result = wordEntry.quality;
		}
		return result;
	}
}
