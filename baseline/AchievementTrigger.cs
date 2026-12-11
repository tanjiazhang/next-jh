using System.Collections.Generic;
using SweetPotato;

public class AchievementTrigger
{
	public static Dictionary<long, AchievementTrigger> mTemplateList = new Dictionary<long, AchievementTrigger>();

	public long id;

	public long name;

	public int identity;

	public AchievemenMapType map;

	public int group;

	public int index;

	public AchievemenType type;

	public string rewards;

	public AnswerConditions condition;

	public long lockdes;

	public string plandes;

	public int value1;

	public string value2;

	public string value3;

	public long des;

	public sbyte characterlineFlag;

	public int hide;

	public int addTalent;

	public string steamAPIName;

	public int inheritPoint;

	public int ModId => DataMgr.GetModId(id);

	public static string GetTableName()
	{
		return string.Format("{0}{1}", "achievement", AppGame.Instance.IsXiaNeJianHu ? "_xianejianghu" : (AppGame.Instance.IsZhenShiJiangHu ? "_zhenshijianghu" : ""));
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var result);
			if (mTemplateList.TryGetValue(result, out var value))
			{
				long.TryParse(array[num++], out value.name);
				long.TryParse(array[num++], out value.lockdes);
				long.TryParse(array[num++], out value.des);
			}
		}
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length == 0)
		{
			return;
		}
		AchievementTrigger achievementTrigger = new AchievementTrigger();
		int num = 0;
		achievementTrigger.id = long.Parse(array[num++]);
		long.TryParse(array[num++], out achievementTrigger.name);
		num++;
		achievementTrigger.identity = int.Parse(array[num++]);
		achievementTrigger.map = (AchievemenMapType)int.Parse(array[num++]);
		achievementTrigger.group = int.Parse(array[num++]);
		achievementTrigger.index = int.Parse(array[num++]);
		achievementTrigger.type = (AchievemenType)int.Parse(array[num++]);
		achievementTrigger.rewards = StringPool.InternZero(array[num++]);
		achievementTrigger.condition = AnswerManager.ParseAnswers(array[num++], achievementTrigger.ModId);
		long.TryParse(array[num++], out achievementTrigger.lockdes);
		achievementTrigger.plandes = StringPool.InternZero(array[num++]);
		achievementTrigger.value1 = int.Parse(array[num++]);
		achievementTrigger.value2 = StringPool.InternZero(array[num++]);
		achievementTrigger.value3 = StringPool.InternZero(array[num++]);
		long.TryParse(array[num++], out achievementTrigger.des);
		string text = StringPool.InternZero(array[num++]);
		achievementTrigger.characterlineFlag = 0;
		string[] array2 = text.Split("|");
		foreach (string s in array2)
		{
			sbyte result = 0;
			if (sbyte.TryParse(s, out result))
			{
				achievementTrigger.characterlineFlag |= result;
			}
		}
		int.TryParse(array[num++], out achievementTrigger.hide);
		int.TryParse(array[num++], out achievementTrigger.addTalent);
		achievementTrigger.steamAPIName = array[num++];
		int.TryParse(array[num++], out achievementTrigger.inheritPoint);
		mTemplateList.Add(achievementTrigger.id, achievementTrigger);
	}

	public static void InitAchievementMap(bool stripCharacter = false)
	{
		AchievementView.achievementTrigger.Clear();
		AchievementView.achievementListByMap.Clear();
		AchievementView.allYouLi = 0;
		foreach (KeyValuePair<long, AchievementTrigger> mTemplate in mTemplateList)
		{
			AchievementTrigger value = mTemplate.Value;
			if (value.hide != 1 && (!stripCharacter || value.characterlineFlag == 0 || (value.characterlineFlag & WorldManager.Instance.GetCharacterLine()) != 0))
			{
				if ((value.map >= AchievemenMapType.Count || value.type >= AchievemenType.Count) && Debuger.EnableLog)
				{
					Debuger.LogError($"成就id={value.id}类型配置有误！");
				}
				if (!AchievementView.achievementTrigger.ContainsKey(value.map))
				{
					AchievementView.achievementTrigger.Add(value.map, new Dictionary<int, List<AchievementTrigger>>());
				}
				if (!AchievementView.achievementTrigger[value.map].ContainsKey(value.group))
				{
					AchievementView.achievementTrigger[value.map].Add(value.group, new List<AchievementTrigger>());
				}
				AchievementView.achievementTrigger[value.map][value.group].Add(value);
				if (!AchievementView.achievementListByMap.ContainsKey((int)value.map))
				{
					AchievementView.achievementListByMap.Add((int)value.map, new List<long>());
				}
				AchievementView.achievementListByMap[(int)value.map].Add(value.id);
				AchievementView.allYouLi += value.value1;
			}
		}
	}
}
