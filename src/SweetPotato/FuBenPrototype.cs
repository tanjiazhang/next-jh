using System.Collections.Generic;

namespace SweetPotato;

public class FuBenPrototype
{
	public class NpcTemplateAndCount
	{
		public List<int> npcTemplateIds = new List<int>();

		public int count;
	}

	public static Dictionary<int, FuBenPrototype> mTemplateList = new Dictionary<int, FuBenPrototype>();

	public static Dictionary<int, List<FuBenPrototype>> mTemplateListByGroup = new Dictionary<int, List<FuBenPrototype>>();

	public int id;

	public float limitTime;

	public string spawnPointIds;

	public string npcTemplateAndCount;

	public int groupId;

	public long title;

	public int level;

	public string name2;

	public string name3;

	public long des;

	public List<int> spawnPointIdList = new List<int>();

	public List<NpcTemplateAndCount> NpcTemplateAndCountList = new List<NpcTemplateAndCount>();

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length == 0)
		{
			return;
		}
		FuBenPrototype fuBenPrototype = new FuBenPrototype();
		int num = 0;
		int.TryParse(array[num++], out fuBenPrototype.id);
		float.TryParse(array[num++], out fuBenPrototype.limitTime);
		fuBenPrototype.spawnPointIds = StringPool.InternZero(array[num++]);
		fuBenPrototype.npcTemplateAndCount = StringPool.InternZero(array[num++]);
		int.TryParse(array[num++], out fuBenPrototype.groupId);
		long.TryParse(array[num++], out fuBenPrototype.title);
		int.TryParse(array[num++], out fuBenPrototype.level);
		fuBenPrototype.name2 = StringPool.InternZero(array[num++]);
		fuBenPrototype.name3 = StringPool.InternZero(array[num++]);
		long.TryParse(array[num++], out fuBenPrototype.des);
		mTemplateList[fuBenPrototype.id] = fuBenPrototype;
		if (!mTemplateListByGroup.ContainsKey(fuBenPrototype.groupId))
		{
			mTemplateListByGroup[fuBenPrototype.groupId] = new List<FuBenPrototype>();
		}
		mTemplateListByGroup[fuBenPrototype.groupId].Add(fuBenPrototype);
		string[] array2;
		if (!string.IsNullOrEmpty(fuBenPrototype.spawnPointIds))
		{
			array2 = fuBenPrototype.spawnPointIds.Split("|");
			for (int i = 0; i < array2.Length; i++)
			{
				if (int.TryParse(array2[i], out var result))
				{
					fuBenPrototype.spawnPointIdList.Add(result);
				}
			}
		}
		if (string.IsNullOrEmpty(fuBenPrototype.npcTemplateAndCount))
		{
			return;
		}
		array2 = fuBenPrototype.npcTemplateAndCount.Split(",");
		for (int i = 0; i < array2.Length; i++)
		{
			string[] array3 = array2[i].Split("|");
			if (array3.Length < 2)
			{
				continue;
			}
			NpcTemplateAndCount npcTemplateAndCount = new NpcTemplateAndCount();
			for (int j = 0; j < array3.Length; j++)
			{
				int result3;
				if (j == array3.Length - 1)
				{
					if (int.TryParse(array3[j], out var result2))
					{
						npcTemplateAndCount.count = result2;
					}
				}
				else if (int.TryParse(array3[j], out result3))
				{
					npcTemplateAndCount.npcTemplateIds.Add(result3);
				}
			}
			fuBenPrototype.NpcTemplateAndCountList.Add(npcTemplateAndCount);
		}
	}

	public static FuBenPrototype GetById(int id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public static List<FuBenPrototype> GetByGroupId(int id)
	{
		if (mTemplateListByGroup.TryGetValue(id, out var value))
		{
			return value;
		}
		return new List<FuBenPrototype>();
	}

	public static string GetTableName()
	{
		return "fuben_prototype";
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var result);
			if (mTemplateList.TryGetValue(result, out var value))
			{
				long.TryParse(array[num++], out value.title);
				long.TryParse(array[num++], out value.des);
			}
		}
	}
}
