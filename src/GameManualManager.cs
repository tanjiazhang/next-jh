using System.Collections.Generic;
using Excalibur;
using LitJson;
using SweetPotato;
using UnityEngine;

public class GameManualManager : Singleton<GameManualManager>
{
	public Dictionary<GameManualItemType, List<GameManualData>> gameManualTypeDatas = new Dictionary<GameManualItemType, List<GameManualData>>();

	public Dictionary<ItemLevel, List<GameManualData>> propLevelManaualDatas = new Dictionary<ItemLevel, List<GameManualData>>();

	public Dictionary<ItemLevel, List<GameManualData>> equipmentLevelManaualDatas = new Dictionary<ItemLevel, List<GameManualData>>();

	public Dictionary<ItemLevel, List<GameManualData>> rareBookLevelManaualDatas = new Dictionary<ItemLevel, List<GameManualData>>();

	public bool globalNeedShowNew;

	private float m_UpdateFrequency = 0.3f;

	private int m_UpdateStep;

	private Dictionary<int, int> m_UnlockNumber = new Dictionary<int, int>();

	public new void Init()
	{
		InitializeTypeLevelManaualDic();
	}

	private void InitializeTypeLevelManaualDic()
	{
		for (GameManualItemType gameManualItemType = GameManualItemType.Prop; gameManualItemType <= GameManualItemType.Anecdotes; gameManualItemType++)
		{
			gameManualTypeDatas[gameManualItemType] = new List<GameManualData>();
		}
		for (ItemLevel itemLevel = ItemLevel.FirstLevel; itemLevel <= ItemLevel.SeventhLevel; itemLevel++)
		{
			if (!propLevelManaualDatas.ContainsKey(itemLevel))
			{
				propLevelManaualDatas[itemLevel] = new List<GameManualData>();
			}
			if (!equipmentLevelManaualDatas.ContainsKey(itemLevel))
			{
				equipmentLevelManaualDatas[itemLevel] = new List<GameManualData>();
			}
			if (!rareBookLevelManaualDatas.ContainsKey(itemLevel))
			{
				rareBookLevelManaualDatas[itemLevel] = new List<GameManualData>();
			}
		}
	}

	public void ManagedUpdate()
	{
		if (MainView.instance == null || !(m_UpdateFrequency > 0f) || globalNeedShowNew)
		{
			return;
		}
		m_UpdateFrequency -= Time.deltaTime;
		if (m_UpdateFrequency < 0f)
		{
			m_UpdateFrequency = 0.3f;
			switch (m_UpdateStep)
			{
			case 0:
				m_UpdateStep++;
				m_UpdateFrequency = 0.5f;
				CheckNew(gameManualTypeDatas[GameManualItemType.Prop]);
				break;
			case 1:
				m_UpdateStep++;
				m_UpdateFrequency = 0.5f;
				CheckNew(gameManualTypeDatas[GameManualItemType.Equipment]);
				break;
			case 2:
				m_UpdateStep++;
				m_UpdateFrequency = 0.5f;
				CheckNew(gameManualTypeDatas[GameManualItemType.RareBook]);
				break;
			case 3:
				m_UpdateStep++;
				m_UpdateFrequency = 0.5f;
				CheckNew(gameManualTypeDatas[GameManualItemType.Sect]);
				break;
			case 4:
				m_UpdateStep++;
				m_UpdateFrequency = 0.5f;
				CheckNew(gameManualTypeDatas[GameManualItemType.Role]);
				break;
			case 5:
				m_UpdateStep++;
				m_UpdateFrequency = 0.5f;
				CheckNew(gameManualTypeDatas[GameManualItemType.Anecdotes]);
				break;
			}
		}
	}

	private int CompareByUnlockAndUndone(GameManualData a, GameManualData b)
	{
		if (a == null || b == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("game_manual data sort error: a or b is null!!");
			}
			return -1;
		}
		bool unlock = a.unlock;
		bool finished = a.finished;
		bool unlock2 = b.unlock;
		bool finished2 = b.finished;
		if (unlock == unlock2)
		{
			if (finished == finished2)
			{
				return a.id.CompareTo(b.id);
			}
			if (finished)
			{
				return 1;
			}
			return -1;
		}
		if (unlock)
		{
			return -1;
		}
		return 1;
	}

	public List<GameManualData> GetTypeDatas(GameManualItemType type)
	{
		if (gameManualTypeDatas.TryGetValue(type, out var value))
		{
			CheckNew(value);
			value.Sort(CompareByUnlockAndUndone);
		}
		return value;
	}

	public List<GameManualData> GetValidTypeLevelDatas(GameManualItemType type, out ItemLevel level)
	{
		for (ItemLevel itemLevel = ItemLevel.FirstLevel; itemLevel <= ItemLevel.SeventhLevel; itemLevel++)
		{
			Dictionary<ItemLevel, List<GameManualData>> dictionary = null;
			switch (type)
			{
			case GameManualItemType.Prop:
				dictionary = propLevelManaualDatas;
				break;
			case GameManualItemType.Equipment:
				dictionary = equipmentLevelManaualDatas;
				break;
			case GameManualItemType.RareBook:
				dictionary = rareBookLevelManaualDatas;
				break;
			}
			if (dictionary != null && dictionary[itemLevel].Count > 0)
			{
				level = itemLevel;
				return dictionary[itemLevel];
			}
		}
		level = ItemLevel.None;
		return null;
	}

	public List<GameManualData> GetTypeLevelDatas(GameManualItemType type, ItemLevel level)
	{
		Dictionary<ItemLevel, List<GameManualData>> dictionary = null;
		switch (type)
		{
		case GameManualItemType.Prop:
			dictionary = propLevelManaualDatas;
			break;
		case GameManualItemType.Equipment:
			dictionary = equipmentLevelManaualDatas;
			break;
		case GameManualItemType.RareBook:
			dictionary = rareBookLevelManaualDatas;
			break;
		}
		if (dictionary == null || dictionary.Count == 0)
		{
			return null;
		}
		if (dictionary.TryGetValue(level, out var value))
		{
			CheckNew(value);
			value.Sort(CompareByUnlockAndUndone);
		}
		return value;
	}

	private void CheckNew(List<GameManualData> typeManuals)
	{
		for (int i = 0; i < typeManuals.Count; i++)
		{
			GameManualData gameManualData = typeManuals[i];
			gameManualData.bNeedShowNew = false;
			if (!gameManualData.unlock)
			{
				gameManualData.unlock = gameManualData.unlockCondition == null || AnswerViewNew.IsMatchMultCondition(gameManualData.unlockCondition, null);
			}
			if (!gameManualData.unlock)
			{
				continue;
			}
			if (!gameManualData.finished)
			{
				gameManualData.finished = gameManualData.finishedCondition == null || AnswerViewNew.IsMatchMultCondition(gameManualData.finishedCondition, null);
			}
			if (m_UnlockNumber.ContainsKey(gameManualData.id) && m_UnlockNumber[gameManualData.id] >= gameManualData.unlockNumber)
			{
				continue;
			}
			List<GameManualClueData> groupDatas = GameManualClueData.GetGroupDatas(gameManualData.clueGroupId);
			int num = 0;
			if (groupDatas != null)
			{
				for (int j = 0; j < groupDatas.Count; j++)
				{
					GameManualClueData gameManualClueData = groupDatas[j];
					if (gameManualClueData.clueUnlockCondition == null || AnswerViewNew.IsMatchMultCondition(gameManualClueData.clueUnlockCondition, null))
					{
						num++;
					}
				}
			}
			if (m_UnlockNumber.ContainsKey(gameManualData.id) && m_UnlockNumber[gameManualData.id] >= num)
			{
				gameManualData.bNeedShowNew = false;
			}
			else if (num > 0)
			{
				gameManualData.bNeedShowNew = true;
				gameManualData.unlockNumber = num;
				globalNeedShowNew = true;
			}
		}
	}

	public void AddUnlockNumber(GameManualData data)
	{
		if (!m_UnlockNumber.ContainsKey(data.id))
		{
			m_UnlockNumber.Add(data.id, 0);
		}
		m_UnlockNumber[data.id] = data.unlockNumber;
		globalNeedShowNew = false;
	}

	public void MarkAllAsRead()
	{
		foreach (KeyValuePair<GameManualItemType, List<GameManualData>> gameManualTypeData in gameManualTypeDatas)
		{
			foreach (GameManualData item in gameManualTypeData.Value)
			{
				AddUnlockNumber(item);
			}
		}
	}

	public void Save(JsonWriterWrap data)
	{
		data.WritePropertyJson("GameManualUnlockNumber", m_UnlockNumber);
	}

	public void Load(JsonData data)
	{
		m_UnlockNumber = JsonMapper.ToObject<Dictionary<int, int>>(data["GameManualUnlockNumber"].ToString());
	}
}
