using System.Collections.Generic;

namespace SweetPotato;

public class MailCondition : UIItemData
{
	public static Dictionary<int, MailCondition> mTemplateList = new Dictionary<int, MailCondition>();

	public static List<int> mTemplateListDefault = new List<int>();

	public static Dictionary<int, List<int>> mTemplateListDicSpecial = new Dictionary<int, List<int>>();

	public int id;

	public int mailSubtype;

	public int delayTime;

	public int triggerLevel;

	public AnswerConditions[] triggerCondition;

	public string npcSpecialCondition;

	public string giftSystemId;

	public int randomTalkId;

	public List<int> npcSpecialList = new List<int>();

	public List<int> giftSystemIdList = new List<int>();

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length == 0)
		{
			return;
		}
		MailCondition mailCondition = new MailCondition();
		int num = 0;
		int.TryParse(array[num++], out mailCondition.id);
		int.TryParse(array[num++], out mailCondition.mailSubtype);
		int.TryParse(array[num++], out mailCondition.delayTime);
		int.TryParse(array[num++], out mailCondition.triggerLevel);
		string conditions = StringPool.InternZero(array[num++]);
		mailCondition.triggerCondition = GameManualData.ParseCondition(conditions);
		mailCondition.npcSpecialCondition = StringPool.InternZero(array[num++]);
		mailCondition.giftSystemId = StringPool.InternZero(array[num++]);
		int.TryParse(array[num++], out mailCondition.randomTalkId);
		mTemplateList[mailCondition.id] = mailCondition;
		if (Tools.IsStrAvailable(mailCondition.npcSpecialCondition))
		{
			string[] array2 = mailCondition.npcSpecialCondition.Split('|');
			foreach (string s in array2)
			{
				mailCondition.npcSpecialList.Add(int.Parse(s));
			}
		}
		if (Tools.IsStrAvailable(mailCondition.giftSystemId))
		{
			if (mailCondition.giftSystemId.Contains("-"))
			{
				string[] array3 = mailCondition.giftSystemId.Split('-');
				if (array3.Length == 2)
				{
					int num2 = int.Parse(array3[0]);
					int num3 = int.Parse(array3[1]);
					for (int j = num2; j <= num3; j++)
					{
						mailCondition.giftSystemIdList.Add(j);
					}
				}
			}
			else
			{
				string[] array2 = mailCondition.giftSystemId.Split('|');
				foreach (string s2 in array2)
				{
					mailCondition.giftSystemIdList.Add(int.Parse(s2));
				}
			}
		}
		if (Tools.IsStrAvailable(mailCondition.npcSpecialCondition))
		{
			if (mailCondition.triggerCondition == null || mailCondition.triggerCondition.Length == 0)
			{
				return;
			}
			for (int k = 0; k < mailCondition.triggerCondition.Length; k++)
			{
				AnswerCondition[] answerValue = mailCondition.triggerCondition[k].answerValue;
				foreach (AnswerCondition obj in answerValue)
				{
					_ = obj.nor;
					AnswerViewNew.ExtraConditonType conditionType = obj.conditionType;
					switch (conditionType)
					{
					case AnswerViewNew.ExtraConditonType.ECT_Task:
					case AnswerViewNew.ExtraConditonType.ECT_Item:
					case AnswerViewNew.ExtraConditonType.ECT_GoodWill:
					case AnswerViewNew.ExtraConditonType.ECT_NPCATTRI:
					case AnswerViewNew.ExtraConditonType.ECT_AutoChat:
					case AnswerViewNew.ExtraConditonType.ECT_ISBEATSOMENPC:
					case AnswerViewNew.ExtraConditonType.ECT_UsedItemCount:
					case AnswerViewNew.ExtraConditonType.ECT_HasXianLiaoGuoStringLangId:
					case AnswerViewNew.ExtraConditonType.ECT_IsNpcAutoChatFinished:
					case AnswerViewNew.ExtraConditonType.ECT_Social:
					case AnswerViewNew.ExtraConditonType.ECT_MailFinish:
					case AnswerViewNew.ExtraConditonType.ECT_CheckPlayerRank:
					case AnswerViewNew.ExtraConditonType.ECT_IsPlayerJoinedCurrentNpcMenPai:
					case AnswerViewNew.ExtraConditonType.ECT_CheckPlayerMenPaiHaoGan:
					case AnswerViewNew.ExtraConditonType.ECT_MenPaiWeiTuoShuLiangCheck:
						if (!mTemplateListDicSpecial.ContainsKey((int)conditionType))
						{
							mTemplateListDicSpecial.Add((int)conditionType, new List<int>());
						}
						if (!mTemplateListDicSpecial[(int)conditionType].Contains(mailCondition.id))
						{
							mTemplateListDicSpecial[(int)conditionType].Add(mailCondition.id);
						}
						break;
					}
				}
			}
		}
		else
		{
			mTemplateListDefault.Add(mailCondition.id);
		}
	}

	public static MailCondition GetInfoById(int id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public static bool IsSpecial(int id)
	{
		MailCondition infoById = GetInfoById(id);
		if (infoById != null)
		{
			return Tools.IsStrAvailable(infoById.npcSpecialCondition);
		}
		return false;
	}

	public static string GetTableName()
	{
		return "mailcondition";
	}
}
