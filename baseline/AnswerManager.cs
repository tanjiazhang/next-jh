using System;
using System.Collections.Generic;
using System.Linq;
using SweetPotato;

public class AnswerManager
{
	private static Dictionary<string, AnswerConditions> AnswerConditionDir = new Dictionary<string, AnswerConditions>();

	public static AnswerConditions ParseAnswers(string str, int modId)
	{
		if (!Tools.IsStrAvailable(str))
		{
			return null;
		}
		if (AnswerConditionDir.TryGetValue(str, out var value))
		{
			return value;
		}
		try
		{
			string[] array = str.Split('&');
			if (array.Length >= 2)
			{
				AnswerConditions answerConditions = new AnswerConditions();
				answerConditions.modid = modId;
				answerConditions.answerType = int.Parse(array[0]);
				List<AnswerCondition> list = new List<AnswerCondition>();
				string[] array2 = array[1].Split(';');
				foreach (string text in array2)
				{
					string text2 = text;
					AnswerCondition answerCondition = new AnswerCondition();
					if (text.Last().Equals('!'))
					{
						answerCondition.nor = true;
						text2 = text.Substring(0, text.Length - 1);
					}
					string[] str2 = text2.Split('|');
					if (answerCondition.ParseParam(str2))
					{
						list.Add(answerCondition);
					}
				}
				if (list.Count == 0)
				{
					return null;
				}
				answerConditions.answerValue = list.ToArray();
				AnswerConditionDir.Add(str, answerConditions);
				return answerConditions;
			}
		}
		catch (Exception ex)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("AnswerManager.ParseAnswers error: " + ex.Message);
			}
		}
		return null;
	}

	public static AnswerMultiConditions ParseMultiAnswers(string str)
	{
		return null;
	}
}
