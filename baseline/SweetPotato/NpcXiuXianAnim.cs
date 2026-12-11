using System.Collections.Generic;

namespace SweetPotato;

public class NpcXiuXianAnim
{
	public static Dictionary<int, NpcXiuXianAnim> mTemplateList = new Dictionary<int, NpcXiuXianAnim>();

	public int id;

	public int intervalTime;

	public string[] animAndPopIds = new string[5];

	public string[] conds = new string[5];

	public string sound;

	public List<string> anims = new List<string>();

	public static NpcXiuXianAnim GetInfoById(int id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length == 0)
		{
			return;
		}
		NpcXiuXianAnim npcXiuXianAnim = new NpcXiuXianAnim();
		int num = 0;
		int.TryParse(array[num++], out npcXiuXianAnim.id);
		int.TryParse(array[num++], out npcXiuXianAnim.intervalTime);
		for (int i = 0; i < npcXiuXianAnim.animAndPopIds.Length; i++)
		{
			npcXiuXianAnim.animAndPopIds[i] = StringPool.InternZero(array[num++]);
			string[] array2 = npcXiuXianAnim.animAndPopIds[i].Split('|');
			for (int j = 0; j < array2.Length; j++)
			{
				string[] array3 = array2[j].Split('&');
				if (array3.Length == 2 && Tools.IsStrAvailable(array3[0]))
				{
					npcXiuXianAnim.anims.Add(array3[0]);
				}
			}
		}
		for (int k = 0; k < npcXiuXianAnim.conds.Length; k++)
		{
			npcXiuXianAnim.conds[k] = StringPool.InternZero(array[num++]);
		}
		npcXiuXianAnim.sound = StringPool.InternZero(array[num++]);
		mTemplateList[npcXiuXianAnim.id] = npcXiuXianAnim;
	}

	public static string GetTableName()
	{
		return "npc_xiuxiananim";
	}
}
