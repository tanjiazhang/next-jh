using System;
using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using UnityEngine;

public class GameManualData : IEquatable<GameManualData>
{
	public static Dictionary<int, GameManualData> gameManualDatas = new Dictionary<int, GameManualData>();

	public static Dictionary<GameManualItemType, List<GameManualData>> gameManualTypeDatas = new Dictionary<GameManualItemType, List<GameManualData>>();

	public static Dictionary<ItemQualityColor, List<GameManualData>> propQualityManaualDatas = new Dictionary<ItemQualityColor, List<GameManualData>>();

	public static Dictionary<ItemQualityColor, List<GameManualData>> equipmentQualityManaualDatas = new Dictionary<ItemQualityColor, List<GameManualData>>();

	public static Dictionary<ItemQualityColor, List<GameManualData>> rareBookQualityManaualDatas = new Dictionary<ItemQualityColor, List<GameManualData>>();

	public static bool isInitializedTypeQualityManaualDic = false;

	public int id;

	public int type;

	public AnswerConditions[] unlockCondition;

	public AnswerConditions[] finishedCondition;

	public long item;

	public long description;

	public string illustration;

	public int clueGroupId;

	public long name;

	public int colorIndex;

	public int unlockNumber;

	public bool bNeedShowNew;

	public bool unlock;

	public bool finished;

	public static void ClearData()
	{
		foreach (KeyValuePair<int, GameManualData> gameManualData in gameManualDatas)
		{
			gameManualData.Value.unlockNumber = 0;
			gameManualData.Value.bNeedShowNew = false;
			gameManualData.Value.unlock = false;
			gameManualData.Value.finished = false;
		}
	}

	public static string GetTableName()
	{
		return "game_manual";
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var result);
			if (gameManualDatas.TryGetValue(result, out var value))
			{
				long.TryParse(array[num++], out value.item);
				long.TryParse(array[num++], out value.description);
			}
		}
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as GameManualData);
	}

	public bool Equals(GameManualData other)
	{
		if (other != null)
		{
			return id == other.id;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(id);
	}

	public static AnswerConditions[] ParseCondition(string conditions)
	{
		try
		{
			if (!Tools.IsStrAvailable(conditions))
			{
				return null;
			}
			List<AnswerConditions> list = new List<AnswerConditions>();
			string[] array = conditions.Split('+');
			for (int i = 0; i < array.Length; i++)
			{
				AnswerConditions answerConditions = AnswerManager.ParseAnswers(array[i], 0);
				if (answerConditions != null)
				{
					list.Add(answerConditions);
				}
			}
			if (list.Count > 0)
			{
				return list.ToArray();
			}
		}
		catch (Exception ex)
		{
			DebugManager.ExDebugLogErrorFormat("ParseCondition Error:{0},conditions:{1}", ex.Message, conditions);
		}
		return null;
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			GameManualData gameManualData = new GameManualData();
			int num = 0;
			int.TryParse(array[num++], out gameManualData.id);
			num++;
			int.TryParse(array[num++], out gameManualData.type);
			gameManualData.unlockCondition = ParseCondition(array[num++]);
			gameManualData.finishedCondition = ParseCondition(array[num++]);
			long.TryParse(array[num++], out gameManualData.item);
			long.TryParse(array[num++], out gameManualData.description);
			gameManualData.illustration = StringPool.InternZero(array[num++]);
			int.TryParse(array[num++], out gameManualData.clueGroupId);
			gameManualDatas.TryAdd(gameManualData.id, gameManualData);
			GameManualItemType key = (GameManualItemType)gameManualData.type;
			if (!Singleton<GameManualManager>.Instance.gameManualTypeDatas.ContainsKey(key))
			{
				Singleton<GameManualManager>.Instance.gameManualTypeDatas[key] = new List<GameManualData>();
			}
			if (!Singleton<GameManualManager>.Instance.gameManualTypeDatas[key].Contains(gameManualData))
			{
				Singleton<GameManualManager>.Instance.gameManualTypeDatas[key].Add(gameManualData);
			}
		}
	}

	public static void ClassifyLevelManual()
	{
		foreach (KeyValuePair<int, GameManualData> gameManualData2 in gameManualDatas)
		{
			GameManualData gameManualData = gameManualData2.Value;
			switch ((GameManualItemType)gameManualData.type)
			{
			case GameManualItemType.Prop:
				ClassifyLevelManual(ref gameManualData, ref Singleton<GameManualManager>.Instance.propLevelManaualDatas);
				break;
			case GameManualItemType.Equipment:
				ClassifyLevelManual(ref gameManualData, ref Singleton<GameManualManager>.Instance.equipmentLevelManaualDatas);
				break;
			case GameManualItemType.RareBook:
				ClassifyLevelManual(ref gameManualData, ref Singleton<GameManualManager>.Instance.rareBookLevelManaualDatas);
				break;
			case GameManualItemType.Role:
			{
				NpcPrototype infoById = NpcPrototype.GetInfoById(gameManualData.item);
				if (infoById != null)
				{
					gameManualData.name = infoById.nameId;
				}
				break;
			}
			default:
				gameManualData.name = gameManualData.item;
				break;
			}
		}
	}

	public static GameManualData GetData(int id)
	{
		if (id == 0)
		{
			return null;
		}
		if (!gameManualDatas.TryGetValue(id, out var value))
		{
			return null;
		}
		return value;
	}

	public static void ClassifyQualityManual(ref GameManualData gameManualData, ref Dictionary<ItemQualityColor, List<GameManualData>> typeQualityManuals)
	{
		if (gameManualData == null)
		{
			return;
		}
		ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(gameManualData.item);
		if (itemPrototype == null)
		{
			return;
		}
		gameManualData.name = itemPrototype.nameId;
		if (Tools.IsStrAvailable(itemPrototype.icon))
		{
			gameManualData.illustration = itemPrototype.icon;
		}
		if (typeQualityManuals == null)
		{
			typeQualityManuals = new Dictionary<ItemQualityColor, List<GameManualData>>();
		}
		BaseProbability info = BaseProbability.GetInfo(itemPrototype.quality);
		if (info.probability != null && info.probability.Count != 0)
		{
			List<int> list = new List<int>(info.probability.Keys);
			int value = list[list.Count - 1];
			value = Mathf.Clamp(value, 0, 6);
			gameManualData.colorIndex = value;
			ItemQualityColor key = (ItemQualityColor)value;
			if (!typeQualityManuals.ContainsKey(key))
			{
				typeQualityManuals[key] = new List<GameManualData>();
			}
			if (!typeQualityManuals[key].Contains(gameManualData))
			{
				typeQualityManuals[key].Add(gameManualData);
			}
		}
	}

	public static void ClassifyLevelManual(ref GameManualData gameManualData, ref Dictionary<ItemLevel, List<GameManualData>> typeLevelManuals)
	{
		if (gameManualData == null)
		{
			return;
		}
		ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(gameManualData.item);
		if (itemPrototype == null)
		{
			return;
		}
		gameManualData.name = itemPrototype.nameId;
		if (Tools.IsStrAvailable(itemPrototype.icon))
		{
			gameManualData.illustration = itemPrototype.icon;
		}
		if (typeLevelManuals == null)
		{
			typeLevelManuals = new Dictionary<ItemLevel, List<GameManualData>>();
		}
		BaseProbability info = BaseProbability.GetInfo(itemPrototype.quality);
		if (info.probability != null && info.probability.Count != 0)
		{
			List<int> list = new List<int>(info.probability.Keys);
			int value = list[list.Count - 1];
			value = Mathf.Clamp(value, 0, 6);
			gameManualData.colorIndex = value;
			ItemLevel probabilityById = (ItemLevel)BaseProbability.GetProbabilityById(itemPrototype.levelPro);
			if (!typeLevelManuals.ContainsKey(probabilityById))
			{
				typeLevelManuals[probabilityById] = new List<GameManualData>();
			}
			if (!typeLevelManuals[probabilityById].Contains(gameManualData))
			{
				typeLevelManuals[probabilityById].Add(gameManualData);
			}
		}
	}

	public static void InitializeTypeQualityManaualDic()
	{
		if (isInitializedTypeQualityManaualDic)
		{
			return;
		}
		for (ItemQualityColor itemQualityColor = ItemQualityColor.White; itemQualityColor <= ItemQualityColor.RainbowColor; itemQualityColor++)
		{
			if (!propQualityManaualDatas.ContainsKey(itemQualityColor))
			{
				propQualityManaualDatas[itemQualityColor] = new List<GameManualData>();
			}
			if (!equipmentQualityManaualDatas.ContainsKey(itemQualityColor))
			{
				equipmentQualityManaualDatas[itemQualityColor] = new List<GameManualData>();
			}
			if (!rareBookQualityManaualDatas.ContainsKey(itemQualityColor))
			{
				rareBookQualityManaualDatas[itemQualityColor] = new List<GameManualData>();
			}
		}
		isInitializedTypeQualityManaualDic = true;
	}

	public static List<GameManualData> GetValidTypeQualityDatas(GameManualItemType type)
	{
		InitializeTypeQualityManaualDic();
		for (ItemQualityColor itemQualityColor = ItemQualityColor.White; itemQualityColor <= ItemQualityColor.RainbowColor; itemQualityColor++)
		{
			Dictionary<ItemQualityColor, List<GameManualData>> dictionary = null;
			switch (type)
			{
			case GameManualItemType.Prop:
				dictionary = propQualityManaualDatas;
				break;
			case GameManualItemType.Equipment:
				dictionary = equipmentQualityManaualDatas;
				break;
			case GameManualItemType.RareBook:
				dictionary = rareBookQualityManaualDatas;
				break;
			}
			if (dictionary != null && dictionary[itemQualityColor].Count > 0)
			{
				return dictionary[itemQualityColor];
			}
		}
		return null;
	}

	public static List<GameManualData> GetTypeQualityDatas(GameManualItemType type, ItemQualityColor color)
	{
		InitializeTypeQualityManaualDic();
		Dictionary<ItemQualityColor, List<GameManualData>> dictionary = null;
		switch (type)
		{
		case GameManualItemType.Prop:
			dictionary = propQualityManaualDatas;
			break;
		case GameManualItemType.Equipment:
			dictionary = equipmentQualityManaualDatas;
			break;
		case GameManualItemType.RareBook:
			dictionary = rareBookQualityManaualDatas;
			break;
		}
		if (dictionary == null || dictionary.Count == 0)
		{
			return null;
		}
		if (!dictionary.TryGetValue(color, out var value))
		{
			return null;
		}
		return value;
	}
}
