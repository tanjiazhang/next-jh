using System.Collections.Generic;
using SweetPotato;

public class QuestJieMi : UIItemData
{
	public static Dictionary<int, QuestJieMi> mTemplateList = new Dictionary<int, QuestJieMi>();

	public static Dictionary<int, List<int>> mMatchDic = new Dictionary<int, List<int>>();

	public int Id;

	public int type;

	public int nameId;

	public int descId;

	public int roleItemId;

	public string strmatch;

	public int questionDescId;

	public string strAnswer;

	public int rightAnswerId;

	public string strShowCondition;

	public int jiemiContentStrId;

	public int scriptId;

	public long desc2;

	public int successDialogid;

	public long desc3;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length == 0)
		{
			return;
		}
		QuestJieMi questJieMi = new QuestJieMi();
		int num = 0;
		int.TryParse(array[num++], out questJieMi.Id);
		int.TryParse(array[num++], out questJieMi.type);
		int.TryParse(array[num++], out questJieMi.nameId);
		int.TryParse(array[num++], out questJieMi.descId);
		int.TryParse(array[num++], out questJieMi.roleItemId);
		questJieMi.strmatch = StringPool.InternZero(array[num++]);
		int.TryParse(array[num++], out questJieMi.questionDescId);
		questJieMi.strAnswer = StringPool.InternZero(array[num++]);
		int.TryParse(array[num++], out questJieMi.rightAnswerId);
		questJieMi.strShowCondition = StringPool.InternZero(array[num++]);
		int.TryParse(array[num++], out questJieMi.jiemiContentStrId);
		int.TryParse(array[num++], out questJieMi.scriptId);
		long.TryParse(array[num++], out questJieMi.desc2);
		int.TryParse(array[num++], out questJieMi.successDialogid);
		long.TryParse(array[num++], out questJieMi.desc3);
		mTemplateList.Add(questJieMi.Id, questJieMi);
		if (!Tools.IsStrAvailable(questJieMi.strmatch))
		{
			return;
		}
		string[] array2 = questJieMi.strmatch.Split('|');
		List<int> list = new List<int>();
		string[] array3 = array2;
		foreach (string s in array3)
		{
			list.Add(int.Parse(s));
		}
		if (mMatchDic.ContainsKey(questJieMi.Id))
		{
			return;
		}
		mMatchDic.Add(questJieMi.Id, list);
		for (int j = 0; j < list.Count; j++)
		{
			if (!mMatchDic.ContainsKey(list[j]))
			{
				List<int> list2 = new List<int>();
				list2.Add(questJieMi.Id);
				for (int k = 0; k < list.Count; k++)
				{
					if (j != k)
					{
						list2.Add(list[k]);
					}
				}
				mMatchDic.Add(list[j], list2);
			}
			else if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("QuestJieMi的“strmatch”字段配置有错误,_DataInfo.Id:{0}", questJieMi.Id);
			}
		}
	}

	public static QuestJieMi GetInfoById(int id)
	{
		QuestJieMi result = null;
		if (mTemplateList.ContainsKey(id))
		{
			result = mTemplateList[id];
		}
		return result;
	}

	public static List<int> GetAnswerIdList(int id)
	{
		List<int> list = new List<int>();
		QuestJieMi infoById = GetInfoById(id);
		if (infoById != null)
		{
			string[] array = infoById.strAnswer.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				int item = int.Parse(array[i]);
				list.Add(item);
			}
		}
		return list;
	}

	public static string GetNameStr(int id)
	{
		QuestJieMi infoById = GetInfoById(id);
		if (infoById == null)
		{
			return null;
		}
		return Stringlang.GetStr(infoById.nameId);
	}

	public static string GetDescStr(int id)
	{
		QuestJieMi infoById = GetInfoById(id);
		if (infoById == null)
		{
			return null;
		}
		return Stringlang.GetStr(infoById.descId);
	}

	public static string GetQuestionDescStr(int id)
	{
		QuestJieMi infoById = GetInfoById(id);
		if (infoById == null)
		{
			return null;
		}
		return Stringlang.GetStr(infoById.questionDescId);
	}

	public static string GetTableName()
	{
		return "questjiemi";
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var result);
			if (mTemplateList.TryGetValue(result, out var value))
			{
				long.TryParse(array[num++], out value.desc2);
				long.TryParse(array[num++], out value.desc3);
			}
		}
	}

	public static bool CheckStrShowCondition(int id)
	{
		QuestJieMi infoById = GetInfoById(id);
		if (infoById == null)
		{
			return false;
		}
		if (WorldManager.Instance != null && WorldManager.Instance.m_PlayerEntity != null && WorldManager.Instance.m_PlayerEntity.m_MatchStrShowConditionQuestJieMiIds.Contains(id))
		{
			return true;
		}
		if (ConditionCheck.IsMatchConditions(infoById.strShowCondition))
		{
			if (WorldManager.Instance != null && WorldManager.Instance.m_PlayerEntity != null)
			{
				WorldManager.Instance.m_PlayerEntity.m_MatchStrShowConditionQuestJieMiIds.Add(id);
			}
			return true;
		}
		return false;
	}
}
