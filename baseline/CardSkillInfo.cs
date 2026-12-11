using System;
using System.Collections.Generic;
using SweetPotato;

[Serializable]
public class CardSkillInfo
{
	public int m_index;

	public int m_skillID;

	public int m_groupID;

	public int m_id;

	public long m_name;

	public long m_des;

	public string m_desCondition;

	public CardCreateType m_createType;

	public CardSubType m_subType;

	public CardQuality m_quality;

	public CardTriggerType m_triggerType;

	public CardUnitType m_unitType;

	public string m_triggerChance;

	public CardEffectType m_effectType;

	public int[] m_triggerID;

	public CardValueWithUnit m_valueWithUnit;

	public CardAttriType m_valueWithAttri;

	public string m_effectValue;

	public int m_useValue;

	public int m_useCount;

	public CardAttriType m_attriType;

	public bool m_conditionBool = true;

	public List<CardConditionType> m_conditionType;

	public int m_roundTime;

	public List<CardBuffAttri> m_AttriList;

	public CardTriggerType m_buffTriggerType;

	public int m_buffTriggerID;

	public int m_buffTriggerIndex;

	public List<int> m_AddBuffList;

	public int m_minLevel;

	public int m_maxLevel;

	public CardSkillCurInfo m_curInfo = new CardSkillCurInfo();

	public static CardSkillInfo Copy(CardSkillInfo skill)
	{
		CardSkillInfo obj = (CardSkillInfo)skill.MemberwiseClone();
		obj.m_curInfo = new CardSkillCurInfo();
		return obj;
	}

	public static string GetTableName()
	{
		return "cardinfo";
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var result);
			if (LunDaoCardSkill.cardSkillInfo.TryGetValue(result, out var value))
			{
				long.TryParse(array[num++], out value.m_name);
				long.TryParse(array[num++], out value.m_des);
			}
		}
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length == 0)
		{
			return;
		}
		CardSkillInfo cardSkillInfo = new CardSkillInfo();
		int num = 0;
		int.TryParse(array[num++], out cardSkillInfo.m_id);
		long.TryParse(array[num++], out cardSkillInfo.m_name);
		int.TryParse(array[num++], out cardSkillInfo.m_skillID);
		int.TryParse(array[num++], out cardSkillInfo.m_groupID);
		cardSkillInfo.m_createType = (CardCreateType)int.Parse(array[num++]);
		cardSkillInfo.m_subType = (CardSubType)int.Parse(array[num++]);
		string text = StringPool.InternZero(array[num++]);
		if (Tools.IsStrAvailable(text))
		{
			string[] array2 = text.Split("|");
			if (array2.Length == 2)
			{
				cardSkillInfo.m_minLevel = int.Parse(array2[0]);
				cardSkillInfo.m_maxLevel = int.Parse(array2[1]);
			}
			else
			{
				cardSkillInfo.m_minLevel = 0;
				cardSkillInfo.m_maxLevel = 1;
			}
		}
		else
		{
			cardSkillInfo.m_minLevel = 0;
			cardSkillInfo.m_maxLevel = 1;
		}
		cardSkillInfo.m_triggerType = (CardTriggerType)int.Parse(array[num++]);
		cardSkillInfo.m_triggerChance = StringPool.InternZero(array[num++]);
		cardSkillInfo.m_effectType = (CardEffectType)int.Parse(array[num++]);
		string[] array3 = array[num++].Split('|');
		int[] array4 = new int[array3.Length];
		for (int i = 0; i < array3.Length; i++)
		{
			if (!int.TryParse(array3[i], out array4[i]))
			{
				array4 = null;
			}
		}
		cardSkillInfo.m_triggerID = array4;
		cardSkillInfo.m_valueWithUnit = (CardValueWithUnit)int.Parse(array[num++]);
		cardSkillInfo.m_valueWithAttri = (CardAttriType)int.Parse(array[num++]);
		cardSkillInfo.m_effectValue = StringPool.InternZero(array[num++]);
		int.TryParse(array[num++], out cardSkillInfo.m_useValue);
		long.TryParse(array[num++], out cardSkillInfo.m_des);
		cardSkillInfo.m_desCondition = StringPool.InternZero(array[num++]);
		cardSkillInfo.m_useCount = int.Parse(array[num++]);
		cardSkillInfo.m_attriType = (CardAttriType)int.Parse(array[num++]);
		string[] array5 = array[num++].Split('|');
		if (array5.Length != 0)
		{
			cardSkillInfo.m_conditionBool = array5[0] == "0";
			List<CardConditionType> list = new List<CardConditionType>();
			for (int j = 1; j < array5.Length; j++)
			{
				string[] array6 = array5[j].Split("&");
				CardConditionType cardConditionType = new CardConditionType();
				cardConditionType.valueType = (CardOtherValue)int.Parse(array6[0]);
				if (array6[1] == "<")
				{
					cardConditionType.relation = CardValueRelation.Less;
				}
				else if (array6[1] == ">")
				{
					cardConditionType.relation = CardValueRelation.Greater;
				}
				else if (array6[1] == "=")
				{
					cardConditionType.relation = CardValueRelation.Equal;
				}
				else if (array6[1] == "%")
				{
					cardConditionType.relation = CardValueRelation.Remainder;
				}
				cardConditionType.compareValue = int.Parse(array6[2]);
				cardConditionType.withUnit = (CardValueWithUnit)int.Parse(array6[3]);
				list.Add(cardConditionType);
			}
			cardSkillInfo.m_conditionType = list;
		}
		cardSkillInfo.m_unitType = (CardUnitType)int.Parse(array[num++]);
		if (LunDaoCardSkill.cardSkillInfo.ContainsKey(cardSkillInfo.m_id))
		{
			return;
		}
		LunDaoCardSkill.cardSkillInfo.Add(cardSkillInfo.m_id, cardSkillInfo);
		if (cardSkillInfo.m_id != 0 && cardSkillInfo.m_id < 4800 && cardSkillInfo.m_createType == CardCreateType.ZhuDong)
		{
			LunDaoCardSkill.cardSkillInfo_zhudong.Add(cardSkillInfo.m_id, cardSkillInfo);
		}
		if (cardSkillInfo.m_id != 0 && cardSkillInfo.m_id < 4800 && cardSkillInfo.m_createType == CardCreateType.BeiDong)
		{
			LunDaoCardSkill.cardSkillInfo_beidong.Add(cardSkillInfo.m_id, cardSkillInfo);
		}
		if (cardSkillInfo.m_id >= 100000)
		{
			string[] array7 = array[num++].Split('|');
			List<CardBuffAttri> list2 = new List<CardBuffAttri>();
			if ((array7.Length != 0) & Tools.IsStrAvailable(array7[0]))
			{
				for (int k = 0; k < array7.Length; k++)
				{
					CardBuffAttri cardBuffAttri = new CardBuffAttri();
					if (int.TryParse(array7[k], out var result))
					{
						cardBuffAttri.m_attryType = (CardAttriType)result;
					}
					else if (Debuger.EnableLog)
					{
						Debuger.LogError("CardSkillInfo 配置错误int.TryParse(attriListNum[i], out int attritype)");
					}
					if (cardSkillInfo.m_effectValue != null && cardSkillInfo.m_effectValue.Length > k)
					{
						int.TryParse(cardSkillInfo.m_effectValue, out cardBuffAttri.m_value);
					}
					else if (Debuger.EnableLog)
					{
						Debuger.LogError("CardSkillInfo _DataInfo.m_effectValue != null && _DataInfo.m_effectValue.Length > i");
					}
					list2.Add(cardBuffAttri);
				}
			}
			cardSkillInfo.m_AttriList = list2;
			cardSkillInfo.m_roundTime = int.Parse(array[num++]);
			LunDaoCardSkill.cardBuffInfo.Add(cardSkillInfo.m_id, cardSkillInfo);
			switch ((CardBuffType)cardSkillInfo.m_subType)
			{
			case CardBuffType.Nomal:
				LunDaoCardSkill.cardNomalBuffInfo.Add(cardSkillInfo.m_id, cardSkillInfo);
				break;
			case CardBuffType.ConduceBuff:
				LunDaoCardSkill.cardConduceBuffInfo.Add(cardSkillInfo.m_id, cardSkillInfo);
				break;
			case CardBuffType.DeBuff:
				LunDaoCardSkill.cardDeBuffInfo.Add(cardSkillInfo.m_id, cardSkillInfo);
				break;
			}
			cardSkillInfo.m_buffTriggerType = (CardTriggerType)int.Parse(array[num++]);
			cardSkillInfo.m_buffTriggerID = int.Parse(array[num++]);
			cardSkillInfo.m_buffTriggerIndex = int.Parse(array[num++]);
		}
		else
		{
			string[] array8 = array[num++].Split('|');
			List<int> list3 = new List<int>();
			if ((array8.Length != 0) & Tools.IsStrAvailable(array8[0]))
			{
				for (int l = 0; l < array8.Length; l++)
				{
					int item = 0;
					if (int.TryParse(array8[l], out var result2))
					{
						item = result2;
					}
					else if (Debuger.EnableLog)
					{
						Debuger.LogError("CardSkillInfo 配置错误int.TryParse(attriListNum[i], out int buffid)");
					}
					list3.Add(item);
				}
			}
			cardSkillInfo.m_AddBuffList = list3;
			cardSkillInfo.m_roundTime = int.Parse(array[num++]);
		}
		if (cardSkillInfo.m_groupID != 0)
		{
			int key = cardSkillInfo.m_groupID / 100 + 1;
			if (!LunDaoCardSkill.cardGroupInfo.ContainsKey(key))
			{
				LunDaoCardSkill.cardGroupInfo.Add(key, new Dictionary<int, List<CardSkillInfo>>());
			}
			if (!LunDaoCardSkill.cardGroupInfo[key].ContainsKey(cardSkillInfo.m_groupID))
			{
				LunDaoCardSkill.cardGroupInfo[key].Add(cardSkillInfo.m_groupID, new List<CardSkillInfo>());
			}
			LunDaoCardSkill.cardGroupInfo[key][cardSkillInfo.m_groupID].Add(cardSkillInfo);
		}
	}
}
