using System.Collections.Generic;
using SweetPotato;

public class GuanQiaEnemy
{
	public static Dictionary<int, GuanQiaEnemy> mTemplateList = new Dictionary<int, GuanQiaEnemy>();

	public int id;

	public int npc;

	public string pos;

	public static string GetTableName()
	{
		return string.Format("{0}{1}", "guanqiaenemy", AppGame.Instance.IsXiaNeJianHu ? "_xianejianghu" : (AppGame.Instance.IsZhenShiJiangHu ? "_zhenshijianghu" : (AppGame.Instance.IsDangMoJiangHu ? "_dangmojianghu" : "")));
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var _);
		}
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			GuanQiaEnemy guanQiaEnemy = new GuanQiaEnemy();
			int num = 0;
			guanQiaEnemy.id = int.Parse(array[num++]);
			guanQiaEnemy.npc = int.Parse(array[num++]);
			guanQiaEnemy.pos = StringPool.InternZero(array[num++]);
			mTemplateList.Add(guanQiaEnemy.id, guanQiaEnemy);
		}
	}

	public static GuanQiaEnemy GetInfoById(int id)
	{
		if (mTemplateList.ContainsKey(id))
		{
			return mTemplateList[id];
		}
		return null;
	}

	public List<int> GetSpawnPoint()
	{
		List<int> list = new List<int>();
		string[] array = pos.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			int.TryParse(array[i], out var result);
			list.Add(result);
		}
		return list;
	}
}
