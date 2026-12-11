using System.Collections.Generic;
using UnityEngine;

namespace SweetPotato;

public class RandomHeadIcon
{
	public static Dictionary<int, RandomHeadIcon> mTemplateList = new Dictionary<int, RandomHeadIcon>();

	public static Dictionary<int, List<RandomHeadIcon>> mTemplateListType = new Dictionary<int, List<RandomHeadIcon>>();

	public int id;

	public string headicon;

	public int[] strDesc;

	public int type;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length == 0)
		{
			return;
		}
		RandomHeadIcon randomHeadIcon = new RandomHeadIcon();
		int num = 0;
		int.TryParse(array[num++], out randomHeadIcon.id);
		randomHeadIcon.headicon = StringPool.InternZero(array[num++]);
		bool flag = Tools.HasAttribute(NpcPrototypeBase.GetNpcPrototypeBase(int.Parse(randomHeadIcon.headicon)).type, 8);
		randomHeadIcon.strDesc = Tools.SplitToIntArray(array[num++], '|');
		int.TryParse(array[num++], out randomHeadIcon.type);
		mTemplateList[randomHeadIcon.id] = randomHeadIcon;
		if (!mTemplateListType.ContainsKey(randomHeadIcon.type))
		{
			mTemplateListType.Add(randomHeadIcon.type, new List<RandomHeadIcon>());
		}
		switch ((RELATION_TYPE)randomHeadIcon.type)
		{
		case RELATION_TYPE.RT_FATHER:
			if (flag && Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("RandomHead id:{0} 性别不统一", randomHeadIcon.id);
			}
			break;
		case RELATION_TYPE.RT_MOTHER:
			if (!flag && Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("RandomHead id:{0} 性别不统一", randomHeadIcon.id);
			}
			break;
		case RELATION_TYPE.RT_SON:
			if (flag && Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("RandomHead id:{0} 性别不统一", randomHeadIcon.id);
			}
			break;
		case RELATION_TYPE.RT_DAUGHTER:
			if (!flag && Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("RandomHead id:{0} 性别不统一", randomHeadIcon.id);
			}
			break;
		case RELATION_TYPE.RT_BROTHER:
			if (flag && Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("RandomHead id:{0} 性别不统一", randomHeadIcon.id);
			}
			break;
		case RELATION_TYPE.RT_SISTER:
			if (!flag && Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("RandomHead id:{0} 性别不统一", randomHeadIcon.id);
			}
			break;
		}
		switch (randomHeadIcon.type)
		{
		case 10:
			if (flag && Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("RandomHead id:{0} 性别不统一", randomHeadIcon.id);
			}
			break;
		case 11:
			if (!flag && Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("RandomHead id:{0} 性别不统一", randomHeadIcon.id);
			}
			break;
		}
		mTemplateListType[randomHeadIcon.type].Add(randomHeadIcon);
	}

	public static string GetTableName()
	{
		return "randomheadicon";
	}

	public static RandomHeadIcon GetInfoById(int id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public static int GetRandomHeadIconIdByType(int type)
	{
		int result = 0;
		if (mTemplateListType.ContainsKey(type) && mTemplateListType[type].Count > 0)
		{
			int index = Random.Range(0, mTemplateListType[type].Count);
			RandomHeadIcon randomHeadIcon = mTemplateListType[type][index];
			if (randomHeadIcon != null)
			{
				result = randomHeadIcon.id;
			}
		}
		return result;
	}
}
