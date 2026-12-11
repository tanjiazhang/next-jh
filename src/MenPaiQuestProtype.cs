using System.Collections.Generic;
using System.Linq;
using SweetPotato;

public class MenPaiQuestProtype
{
	public static Dictionary<int, MenPaiQuestProtype> mTemplateList = new Dictionary<int, MenPaiQuestProtype>();

	public static Dictionary<int, List<MenPaiQuestProtype>> groupDir = new Dictionary<int, List<MenPaiQuestProtype>>();

	public int id;

	public long name;

	public long description;

	public int group;

	public int min;

	public int max;

	public int difficulty;

	public int[] rewards;

	public int finishTime;

	public int succeed;

	public int type;

	public string expend;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			MenPaiQuestProtype menPaiQuestProtype = new MenPaiQuestProtype();
			int num = 0;
			int.TryParse(array[num++], out menPaiQuestProtype.id);
			long.TryParse(array[num++], out menPaiQuestProtype.name);
			long.TryParse(array[num++], out menPaiQuestProtype.description);
			int.TryParse(array[num++], out menPaiQuestProtype.group);
			int.TryParse(array[num++], out menPaiQuestProtype.min);
			int.TryParse(array[num++], out menPaiQuestProtype.max);
			int.TryParse(array[num++], out menPaiQuestProtype.difficulty);
			menPaiQuestProtype.rewards = Tools.SplitToIntArray(array[num++], '|');
			int.TryParse(array[num++], out menPaiQuestProtype.finishTime);
			int.TryParse(array[num++], out menPaiQuestProtype.succeed);
			int.TryParse(array[num++], out menPaiQuestProtype.type);
			menPaiQuestProtype.expend = StringPool.InternZero(array[num++]);
			mTemplateList.Add(menPaiQuestProtype.id, menPaiQuestProtype);
			if (!groupDir.ContainsKey(menPaiQuestProtype.group))
			{
				groupDir.Add(menPaiQuestProtype.group, new List<MenPaiQuestProtype>());
			}
			groupDir[menPaiQuestProtype.group].Add(menPaiQuestProtype);
		}
	}

	public static MenPaiQuestProtype GetInfoByID(int id)
	{
		if (mTemplateList.ContainsKey(id))
		{
			return mTemplateList[id];
		}
		return null;
	}

	public MenPaiAttriExpend GetExpend()
	{
		if (!Tools.IsStrAvailable(expend))
		{
			return new MenPaiAttriExpend(MenPaiAttriType.资金, 0);
		}
		string[] array = expend.Split("|").ToArray();
		int.TryParse(array[0], out var result);
		int.TryParse(array[1], out var result2);
		return new MenPaiAttriExpend((MenPaiAttriType)result, result2);
	}

	public int GetValue()
	{
		int result = 0;
		if (rewards != null && rewards.Length >= 3)
		{
			result = rewards[2];
		}
		return result;
	}

	public static MenPaiQuestProtype GetRandom()
	{
		return Tools.GetRandomKeyPairDictionary(mTemplateList).Value;
	}

	public static List<MenPaiQuestProtype> GetInfoByGroup(MenPaiQuestGroupType type, MenPaiAttriType attri = MenPaiAttriType.商业)
	{
		List<MenPaiQuestProtype> list = groupDir[(int)type];
		if (type == MenPaiQuestGroupType.发展)
		{
			int _type = (int)attri;
			list = list.Where((MenPaiQuestProtype e) => (e.type == _type) ? true : false).ToList();
		}
		return list;
	}

	public static string GetTableName()
	{
		return "menpaiquest";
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
				long.TryParse(array[num++], out value.description);
			}
		}
	}
}
