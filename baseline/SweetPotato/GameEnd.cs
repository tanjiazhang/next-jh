using System.Collections.Generic;
using UnityEngine;

namespace SweetPotato;

public class GameEnd
{
	public static Dictionary<int, GameEnd> mTemplateList = new Dictionary<int, GameEnd>();

	public int id;

	public int type;

	public int nameId;

	public int descId;

	public string bgm;

	public int bgPic1;

	public int rarity;

	public int tips;

	public int chapterId;

	public int girlsgroupid;

	public int rewardpoint;

	public int imggroupid;

	public int bgPic2;

	public int scriptid;

	public List<int> descIds;

	public static GameEnd GetGameEndById(int id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public static string GetRandomEndDes(int id)
	{
		GameEnd gameEndById = GetGameEndById(id);
		if (gameEndById == null)
		{
			return string.Empty;
		}
		return Stringlang.GetStr(gameEndById.descIds[Random.Range(0, gameEndById.descIds.Count)]);
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length == 0)
		{
			return;
		}
		GameEnd gameEnd = new GameEnd();
		int num = 0;
		int.TryParse(array[num++], out gameEnd.id);
		int.TryParse(array[num++], out gameEnd.type);
		int.TryParse(array[num++], out gameEnd.nameId);
		string[] array2 = StringPool.InternZero(array[num++]).Split('|');
		gameEnd.descIds = new List<int>();
		for (int i = 0; i < array2.Length; i++)
		{
			if (i == 0)
			{
				gameEnd.descId = int.Parse(array2[i]);
			}
			gameEnd.descIds.Add(int.Parse(array2[i]));
		}
		gameEnd.bgm = StringPool.InternZero(array[num++]);
		int.TryParse(array[num++], out gameEnd.bgPic1);
		int.TryParse(array[num++], out gameEnd.rarity);
		int.TryParse(array[num++], out gameEnd.tips);
		int.TryParse(array[num++], out gameEnd.chapterId);
		int.TryParse(array[num++], out gameEnd.girlsgroupid);
		int.TryParse(array[num++], out gameEnd.rewardpoint);
		int.TryParse(array[num++], out gameEnd.imggroupid);
		int.TryParse(array[num++], out gameEnd.bgPic2);
		int.TryParse(array[num++], out gameEnd.scriptid);
		mTemplateList[gameEnd.id] = gameEnd;
	}

	public static List<GameEnd> GetGameEndslist(int chapterId)
	{
		List<GameEnd> list = new List<GameEnd>();
		foreach (KeyValuePair<int, GameEnd> mTemplate in mTemplateList)
		{
			if (mTemplate.Value.chapterId == chapterId)
			{
				list.Add(mTemplate.Value);
			}
		}
		return list;
	}

	public static string GetTableName()
	{
		return "game_end";
	}
}
