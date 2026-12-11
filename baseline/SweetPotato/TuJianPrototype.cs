using System;
using System.Collections.Generic;

namespace SweetPotato;

public class TuJianPrototype
{
	public long id;

	public int parentId;

	public long title;

	public long desTitle;

	public long desName;

	public long des1;

	public string des1Condition;

	public long des2;

	public AnswerConditions[] des2Condition;

	public long des3;

	public AnswerConditions[] des3Condition;

	public int infoID;

	public long destype;

	public TuJianType type;

	public int peifangId;

	public AnswerConditions[] showCondition;

	public AnswerConditions[] showCondition2;

	public static Dictionary<long, TuJianPrototype> mTemplateList = new Dictionary<long, TuJianPrototype>();

	public static Dictionary<long, List<TuJianPrototype>> mParentMapChildrens = new Dictionary<long, List<TuJianPrototype>>();

	public static List<TuJianPrototype> mRootList = new List<TuJianPrototype>();

	public int m_NewConditionTag;

	public List<NewCondDef> m_ActiveConditions = new List<NewCondDef>();

	public int m_NewCondCheckType;

	public int ModId => DataMgr.GetModId(id);

	public static string GetTableName()
	{
		return "tujian";
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var result);
			if (mTemplateList.TryGetValue(result, out var value))
			{
				long.TryParse(array[num++], out value.title);
				long.TryParse(array[num++], out value.desTitle);
				long.TryParse(array[num++], out value.desName);
				long.TryParse(array[num++], out value.des1);
				long.TryParse(array[num++], out value.des2);
				long.TryParse(array[num++], out value.des3);
				long.TryParse(array[num++], out value.destype);
			}
		}
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array != null)
		{
			TuJianPrototype tuJianPrototype = new TuJianPrototype();
			int num = 0;
			long.TryParse(array[num++], out tuJianPrototype.id);
			int.TryParse(array[num++], out tuJianPrototype.parentId);
			long.TryParse(array[num++], out tuJianPrototype.title);
			long.TryParse(array[num++], out tuJianPrototype.desTitle);
			long.TryParse(array[num++], out tuJianPrototype.desName);
			long.TryParse(array[num++], out tuJianPrototype.des1);
			tuJianPrototype.des1Condition = array[num++];
			long.TryParse(array[num++], out tuJianPrototype.des2);
			tuJianPrototype.des2Condition = GameManualData.ParseCondition(array[num++]);
			long.TryParse(array[num++], out tuJianPrototype.des3);
			tuJianPrototype.des3Condition = GameManualData.ParseCondition(array[num++]);
			int.TryParse(array[num++], out tuJianPrototype.infoID);
			long.TryParse(array[num++], out tuJianPrototype.destype);
			tuJianPrototype.type = (TuJianType)int.Parse(array[num++]);
			int.TryParse(array[num++], out tuJianPrototype.peifangId);
			tuJianPrototype.showCondition = GameManualData.ParseCondition(array[num++]);
			tuJianPrototype.showCondition2 = GameManualData.ParseCondition(array[num++]);
			mTemplateList[tuJianPrototype.id] = tuJianPrototype;
			if (tuJianPrototype.parentId == 0)
			{
				mRootList.Add(tuJianPrototype);
			}
			if (!mParentMapChildrens.ContainsKey(tuJianPrototype.parentId))
			{
				mParentMapChildrens[tuJianPrototype.parentId] = new List<TuJianPrototype>();
			}
			mParentMapChildrens[tuJianPrototype.parentId].Add(tuJianPrototype);
		}
	}

	public bool IsNeedCheckActiveCondition(NewConditionType newConditionType)
	{
		if (m_NewCondCheckType > 0)
		{
			return ((uint)m_NewCondCheckType & (uint)newConditionType) != 0;
		}
		return false;
	}

	public bool IsMatchNewCondition()
	{
		bool flag = true;
		foreach (NewCondDef activeCondition in m_ActiveConditions)
		{
			bool flag2 = false;
			try
			{
				flag2 = ConditionPrototype.CheckOneNewCondDef(activeCondition);
			}
			catch (Exception message)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError("EntrustEventPrototype id=" + id + " 配置错误");
				}
				if (Debuger.EnableLog)
				{
					Debuger.LogError(message);
				}
			}
			flag = flag2;
			if (m_NewConditionTag == 1)
			{
				if (flag)
				{
					break;
				}
			}
			else if (m_NewConditionTag == 0 && !flag)
			{
				break;
			}
		}
		return flag;
	}
}
