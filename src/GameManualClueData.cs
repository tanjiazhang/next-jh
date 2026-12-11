using System;
using System.Collections.Generic;

public class GameManualClueData : IEquatable<GameManualClueData>
{
	public static Dictionary<int, GameManualClueData> gameManualClueDatas = new Dictionary<int, GameManualClueData>();

	public static Dictionary<int, List<GameManualClueData>> gameManualClueGroupDatas = new Dictionary<int, List<GameManualClueData>>();

	public int id;

	public int group;

	public long clue;

	public AnswerConditions[] clueUnlockCondition;

	public int gotoType;

	public string gotoData;

	public static string GetTableName()
	{
		return "game_manual_clue";
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var result);
			if (gameManualClueDatas.TryGetValue(result, out var value))
			{
				long.TryParse(array[num++], out value.clue);
			}
		}
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as GameManualClueData);
	}

	public bool Equals(GameManualClueData other)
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

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			GameManualClueData gameManualClueData = new GameManualClueData();
			int num = 0;
			int.TryParse(array[num++], out gameManualClueData.id);
			int.TryParse(array[num++], out gameManualClueData.group);
			long.TryParse(array[num++], out gameManualClueData.clue);
			gameManualClueData.clueUnlockCondition = GameManualData.ParseCondition(array[num++]);
			int.TryParse(array[num++], out gameManualClueData.gotoType);
			gameManualClueData.gotoData = array[num++];
			gameManualClueDatas.TryAdd(gameManualClueData.id, gameManualClueData);
			if (!gameManualClueGroupDatas.ContainsKey(gameManualClueData.group))
			{
				gameManualClueGroupDatas[gameManualClueData.group] = new List<GameManualClueData>();
			}
			if (!gameManualClueGroupDatas[gameManualClueData.group].Contains(gameManualClueData))
			{
				gameManualClueGroupDatas[gameManualClueData.group].Add(gameManualClueData);
			}
		}
	}

	public static GameManualClueData GetData(int id)
	{
		if (!gameManualClueDatas.TryGetValue(id, out var value))
		{
			return null;
		}
		return value;
	}

	public static List<GameManualClueData> GetGroupDatas(int group)
	{
		if (group == 0)
		{
			return null;
		}
		if (!gameManualClueGroupDatas.TryGetValue(group, out var value))
		{
			return null;
		}
		return value;
	}
}
