using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SweetPotato;

public class FormulaBaseAttri
{
	public static Dictionary<long, FormulaBaseAttri> mTemplateList = new Dictionary<long, FormulaBaseAttri>();

	public static Dictionary<long, List<FormulaBaseAttri>> mTemplateGroupList = new Dictionary<long, List<FormulaBaseAttri>>();

	public long id;

	public long formulaGroupId;

	public int randomType;

	public sbyte attriType;

	public int minRandom;

	public int maxRandom;

	public short chance;

	public sbyte rate;

	public static DataMgr.ConditionCheck IsModReserve = (long id) => id >= 5000000;

	public static DataStructLoadFunc loadFunc = new DataStructLoadFunc(CreateFromCsvRow, preLoad);

	private static Dictionary<AttriType, int> dic = new Dictionary<AttriType, int>();

	private static Dictionary<FormulaBaseAttri, int> randomDic = new Dictionary<FormulaBaseAttri, int>();

	private static List<FormulaBaseAttri> listSelected = new List<FormulaBaseAttri>();

	public int ModId => DataMgr.GetModId(id);

	public static void LoadCSV(int modId, string[] array)
	{
		if (array.Length != 0)
		{
			FormulaBaseAttri formulaBaseAttri = new FormulaBaseAttri();
			int num = 0;
			long.TryParse(array[num++], out formulaBaseAttri.id);
			long.TryParse(array[num++], out formulaBaseAttri.formulaGroupId);
			int.TryParse(array[num++], out formulaBaseAttri.randomType);
			sbyte.TryParse(array[num++], out formulaBaseAttri.attriType);
			int.TryParse(array[num++], out formulaBaseAttri.minRandom);
			int.TryParse(array[num++], out formulaBaseAttri.maxRandom);
			short.TryParse(array[num++], out formulaBaseAttri.chance);
			sbyte.TryParse(array[num++], out formulaBaseAttri.rate);
			DataMgr.ConditionMakeInt64(modId, ref formulaBaseAttri.id, IsModReserve);
			DataMgr.ConditionMakeInt64(modId, ref formulaBaseAttri.formulaGroupId, ItemPrototype.IsModReserve);
			mTemplateList.Add(formulaBaseAttri.id, formulaBaseAttri);
			if (!mTemplateGroupList.TryGetValue(formulaBaseAttri.formulaGroupId, out var value))
			{
				value = new List<FormulaBaseAttri>();
				mTemplateGroupList.Add(formulaBaseAttri.formulaGroupId, value);
			}
			value.Add(formulaBaseAttri);
		}
	}

	public static void CreateFromCsvRow(string[] array)
	{
		LoadCSV(0, array);
	}

	public static void ClearModData()
	{
		DataMgr.ForeachClearDictionary(mTemplateList);
		DataMgr.ForeachClearDictionary(mTemplateGroupList);
	}

	public static void preLoad(int allCnt)
	{
		DataMgr.EnsureCapacityictionary(ref mTemplateList, allCnt);
	}

	public static string GetTableName()
	{
		return string.Format("{0}{1}", "formula_baseattri", AppGame.Instance.IsXiaNeJianHu ? "_xianejianghu" : (AppGame.Instance.IsZhenShiJiangHu ? "_zhenshijianghu" : (AppGame.Instance.IsDangMoJiangHu ? "_dangmojianghu" : "")));
	}

	public static List<FormulaBaseAttri> GetInfoListByGroupId(long formulaGroupId)
	{
		if (mTemplateGroupList.TryGetValue(formulaGroupId, out var value))
		{
			return value;
		}
		return new List<FormulaBaseAttri>();
	}

	public static Dictionary<AttriType, int> GetAttriDicByGroupId(int formulaGroupId, bool byChance = true, int[] randomLimit = null, bool mbRandomMaxVaule = false, bool mbOrder = true, Dictionary<AttriType, int> result = null)
	{
		Dictionary<AttriType, int> dictionary = result;
		if (dictionary == null)
		{
			dic.Clear();
			dictionary = dic;
		}
		List<FormulaBaseAttri> infoListByGroupId = GetInfoListByGroupId(formulaGroupId);
		if (infoListByGroupId == null || infoListByGroupId.Count == 0)
		{
			return dictionary;
		}
		List<FormulaBaseAttri> list = null;
		FormulaRandomType formulaRandomType = (FormulaRandomType)infoListByGroupId[0].randomType;
		if (formulaRandomType == FormulaRandomType.FRT_RANDOM)
		{
			if (randomLimit == null)
			{
				list = infoListByGroupId;
			}
			else
			{
				int num = randomLimit[0];
				int num2 = randomLimit[1];
				int num3 = (int)Tools.Random(num, num2 + 1);
				if (num3 >= infoListByGroupId.Count)
				{
					list = infoListByGroupId;
				}
				else
				{
					randomDic.Clear();
					foreach (FormulaBaseAttri item in infoListByGroupId)
					{
						randomDic.Add(item, item.chance);
					}
					listSelected.Clear();
					list = Tools.RandomMuti(randomDic, num3, listSelected);
				}
			}
		}
		foreach (FormulaBaseAttri item2 in list)
		{
			if (formulaRandomType == FormulaRandomType.FRT_RANDOM && randomLimit == null && byChance && (int)Tools.Random(0f, 10000f) > item2.chance)
			{
				continue;
			}
			AttriType key = (AttriType)item2.attriType;
			int num4 = 0;
			num4 = ((!mbRandomMaxVaule) ? ((int)Tools.Random(item2.minRandom, item2.maxRandom + 1)) : item2.maxRandom);
			if (dictionary.ContainsKey(key))
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("FormulaBaseAttri 配方含有相同属性错误，formulaGroupId：{0}", formulaGroupId);
				}
			}
			else
			{
				if (num4 == 0)
				{
					num4++;
				}
				dictionary.Add(key, num4);
			}
		}
		if (mbOrder)
		{
			dictionary = dictionary.OrderBy((KeyValuePair<AttriType, int> o) => o.Key).ToDictionary((KeyValuePair<AttriType, int> o) => o.Key, (KeyValuePair<AttriType, int> p) => p.Value);
		}
		return dictionary;
	}

	public static List<FormulaBaseAttri> GetConfigsByLevelAndQuality(int attributeid, int level, int quality)
	{
		int num = (level + 1) * 10 + (quality + 1);
		List<FormulaBaseAttri> list = new List<FormulaBaseAttri>();
		Dictionary<long, FormulaBaseAttri>.Enumerator enumerator = mTemplateList.GetEnumerator();
		while (enumerator.MoveNext())
		{
			FormulaBaseAttri value = enumerator.Current.Value;
			if (value.formulaGroupId == attributeid && value.rate == num)
			{
				list.Add(value);
			}
		}
		bool flag = true;
		while (flag)
		{
			flag = false;
			for (int i = 0; i < list.Count - 1; i++)
			{
				if (list[i].attriType > list[i + 1].attriType)
				{
					FormulaBaseAttri value2 = list[i];
					list[i] = list[i + 1];
					list[i + 1] = value2;
					flag = true;
				}
			}
		}
		return list;
	}

	public static int GetBaseAttriByTypeRandNum(long groupId, int type)
	{
		int result = 0;
		FormulaBaseAttri formulaBaseAttri = null;
		foreach (KeyValuePair<long, FormulaBaseAttri> mTemplate in mTemplateList)
		{
			if (mTemplate.Value != null && mTemplate.Value.formulaGroupId == groupId && mTemplate.Value.attriType == type)
			{
				formulaBaseAttri = mTemplate.Value;
				break;
			}
		}
		if (formulaBaseAttri != null)
		{
			result = Random.Range(formulaBaseAttri.minRandom, formulaBaseAttri.maxRandom + 1);
		}
		return result;
	}

	public static Dictionary<long, int> GetLivingItemRandomAttri(long randomGrp, int randomCtn, int formularid, int formularchance)
	{
		Dictionary<long, int> dictionary = new Dictionary<long, int>();
		Dictionary<long, int> dictionary2 = new Dictionary<long, int>();
		foreach (KeyValuePair<long, FormulaBaseAttri> mTemplate in mTemplateList)
		{
			if (mTemplate.Value.formulaGroupId == randomGrp)
			{
				long num = mTemplate.Value.id;
				int num2 = mTemplate.Value.chance;
				if (num == formularid)
				{
					num2 += formularchance;
				}
				dictionary2.Add(num, num2);
			}
		}
		while (dictionary.Count < randomCtn)
		{
			long key = Tools.RandomOne(dictionary2);
			int minInclusive = mTemplateList[key].minRandom;
			int maxExclusive = mTemplateList[key].maxRandom + 1;
			int value = Random.Range(minInclusive, maxExclusive);
			if (!dictionary.ContainsKey(key))
			{
				dictionary.Add(key, value);
			}
		}
		return dictionary;
	}
}
