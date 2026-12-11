using System.Collections.Generic;

namespace SweetPotato;

public class RelationShip
{
	public static Dictionary<int, RelationShip> mTemplateList = new Dictionary<int, RelationShip>();

	public int id;

	public int npcid;

	public string[] rela = new string[13];

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			RelationShip relationShip = new RelationShip();
			int num = 0;
			int.TryParse(array[num++], out relationShip.id);
			int.TryParse(array[num++], out relationShip.npcid);
			for (int i = 0; i < 13; i++)
			{
				relationShip.rela[i] = StringPool.InternZero(array[num++]);
			}
			mTemplateList[relationShip.id] = relationShip;
		}
	}

	public static int GetKeyByNpcid(long npcid)
	{
		Dictionary<int, RelationShip>.Enumerator enumerator = mTemplateList.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.Value.npcid == npcid)
			{
				return enumerator.Current.Key;
			}
		}
		return -1;
	}

	public static bool IsDeadNpc(long currentnpcid, int npcid, RELATION_TYPE type)
	{
		bool result = false;
		int keyByNpcid = GetKeyByNpcid(currentnpcid);
		if (mTemplateList.TryGetValue(keyByNpcid, out var value))
		{
			string[] array = value.rela[(int)type].Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split('&');
				if (array2.Length > 1 && int.TryParse(array2[0], out var result2) && result2 == npcid)
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	public static string GetTableName()
	{
		return "relationship";
	}
}
