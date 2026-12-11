using System;
using System.Collections.Generic;

namespace SweetPotato;

public class ChuanWenProtoType
{
	public static Dictionary<int, ChuanWenProtoType> mTemplateList = new Dictionary<int, ChuanWenProtoType>();

	public static Dictionary<int, ChuanWenProtoType> m_GlobalChuanWen = new Dictionary<int, ChuanWenProtoType>();

	public static Dictionary<int, Dictionary<int, List<ChuanWenProtoType>>> mTemplateListTypeSubTypeDic = new Dictionary<int, Dictionary<int, List<ChuanWenProtoType>>>();

	public int id;

	public int type;

	public int itemId;

	public int conditionid;

	public string successContent;

	public string failedContent;

	public int limittime;

	public long desc;

	public int subType;

	public long title;

	public AnswerConditions conditionShow;

	public int scriptBegin;

	public int scriptEnd;

	public static string GetTableName()
	{
		return "chuanwenprototype";
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var result);
			if (mTemplateList.TryGetValue(result, out var value))
			{
				long.TryParse(array[num++], out value.desc);
				long.TryParse(array[num++], out value.title);
			}
		}
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length == 0)
		{
			return;
		}
		ChuanWenProtoType chuanWenProtoType = new ChuanWenProtoType();
		int num = 0;
		int.TryParse(array[num++], out chuanWenProtoType.id);
		int.TryParse(array[num++], out chuanWenProtoType.type);
		int.TryParse(array[num++], out chuanWenProtoType.itemId);
		int.TryParse(array[num++], out chuanWenProtoType.conditionid);
		chuanWenProtoType.successContent = StringPool.InternZero(array[num++]);
		chuanWenProtoType.failedContent = StringPool.InternZero(array[num++]);
		int.TryParse(array[num++], out chuanWenProtoType.limittime);
		long.TryParse(array[num++], out chuanWenProtoType.desc);
		int.TryParse(array[num++], out chuanWenProtoType.subType);
		long.TryParse(array[num++], out chuanWenProtoType.title);
		chuanWenProtoType.conditionShow = AnswerManager.ParseAnswers(array[num++], 0);
		int.TryParse(array[num++], out chuanWenProtoType.scriptBegin);
		int.TryParse(array[num++], out chuanWenProtoType.scriptEnd);
		mTemplateList.Add(chuanWenProtoType.id, chuanWenProtoType);
		if (chuanWenProtoType.type < 100)
		{
			if (!mTemplateListTypeSubTypeDic.ContainsKey(chuanWenProtoType.type))
			{
				mTemplateListTypeSubTypeDic[chuanWenProtoType.type] = new Dictionary<int, List<ChuanWenProtoType>>();
			}
			if (!mTemplateListTypeSubTypeDic[chuanWenProtoType.type].ContainsKey(chuanWenProtoType.subType))
			{
				mTemplateListTypeSubTypeDic[chuanWenProtoType.type][chuanWenProtoType.subType] = new List<ChuanWenProtoType>();
			}
			mTemplateListTypeSubTypeDic[chuanWenProtoType.type][chuanWenProtoType.subType].Add(chuanWenProtoType);
		}
		else
		{
			m_GlobalChuanWen.Add(chuanWenProtoType.id, chuanWenProtoType);
		}
	}

	public static List<ChuanWenProtoType> GetChuanWenListByType(ChuanWenType type)
	{
		List<ChuanWenProtoType> list = new List<ChuanWenProtoType>();
		foreach (KeyValuePair<int, ChuanWenProtoType> mTemplate in mTemplateList)
		{
			if (mTemplate.Value.type == (int)type)
			{
				list.Add(mTemplate.Value);
			}
		}
		return list;
	}

	public static ChuanWenProtoType GetChuanwenProtoByTypeAndCondition(ChuanWenType type, Predicate<ChuanWenProtoType> match = null)
	{
		List<ChuanWenProtoType> chuanWenListByType = GetChuanWenListByType(type);
		if (chuanWenListByType == null || chuanWenListByType.Count <= 0)
		{
			return null;
		}
		return chuanWenListByType.Find(match);
	}

	public static ChuanWenProtoType GetChuanwenById(int id)
	{
		ChuanWenProtoType value = null;
		mTemplateList.TryGetValue(id, out value);
		return value;
	}

	public static ChuanWenProtoType GetHuoDongProtoByType(ChuanWenHuoDongSubType type)
	{
		if (mTemplateListTypeSubTypeDic.TryGetValue(4, out var value) && value.TryGetValue((int)type, out var value2) && value2.Count > 0)
		{
			return value2[0];
		}
		return null;
	}

	public static ChuanWenProtoType GetByTypeSubTypeAndItemId(int type, int subType, long itemId)
	{
		if (mTemplateListTypeSubTypeDic.TryGetValue(type, out var value) && value.TryGetValue(subType, out var value2))
		{
			foreach (ChuanWenProtoType item in value2)
			{
				if (item.itemId == itemId)
				{
					return item;
				}
			}
		}
		return null;
	}
}
