using System.Collections.Generic;
using System.Linq;
using SweetPotato;

public class MenPaiPeiFangProtype
{
	public static Dictionary<int, MenPaiPeiFangProtype> mTemplateList = new Dictionary<int, MenPaiPeiFangProtype>();

	public static Dictionary<int, List<MenPaiPeiFangProtype>> groupDir = new Dictionary<int, List<MenPaiPeiFangProtype>>();

	public int id;

	public int group;

	public int itemId;

	public AnswerConditions[] condition;

	public AnswerConditions[] activeCondition;

	public string use;

	public long des;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			MenPaiPeiFangProtype menPaiPeiFangProtype = new MenPaiPeiFangProtype();
			int num = 0;
			int.TryParse(array[num++], out menPaiPeiFangProtype.id);
			int.TryParse(array[num++], out menPaiPeiFangProtype.group);
			int.TryParse(array[num++], out menPaiPeiFangProtype.itemId);
			menPaiPeiFangProtype.condition = GameManualData.ParseCondition(array[num++]);
			menPaiPeiFangProtype.activeCondition = GameManualData.ParseCondition(array[num++]);
			long.TryParse(array[num++], out menPaiPeiFangProtype.des);
			menPaiPeiFangProtype.use = StringPool.InternZero(array[num++]);
			mTemplateList.Add(menPaiPeiFangProtype.id, menPaiPeiFangProtype);
			if (!groupDir.ContainsKey(menPaiPeiFangProtype.group))
			{
				groupDir.Add(menPaiPeiFangProtype.group, new List<MenPaiPeiFangProtype>());
			}
			groupDir[menPaiPeiFangProtype.group].Add(menPaiPeiFangProtype);
		}
	}

	public MenPaiAttriExpend GetExpend()
	{
		string[] array = use.Split("|").ToArray();
		int.TryParse(array[0], out var result);
		int.TryParse(array[1], out var result2);
		return new MenPaiAttriExpend((MenPaiAttriType)result, result2);
	}

	public static MenPaiPeiFangProtype GetInfoByID(int id)
	{
		if (mTemplateList.ContainsKey(id))
		{
			return mTemplateList[id];
		}
		return null;
	}

	public static List<MenPaiPeiFangProtype> GetInfoByGroup(MenPaiAttriType type, bool checkActive = true)
	{
		List<MenPaiPeiFangProtype> list = new List<MenPaiPeiFangProtype>();
		foreach (MenPaiPeiFangProtype item in groupDir[(int)type])
		{
			if (checkActive && CheckActive(item.id))
			{
				list.Add(item);
			}
			else
			{
				list.Add(item);
			}
		}
		return list;
	}

	public static bool CheckLock(int _Id)
	{
		return !AnswerViewNew.IsMatchMultCondition(GetInfoByID(_Id).condition, null);
	}

	public static bool CheckActive(int _Id)
	{
		MenPaiPeiFangProtype infoByID = GetInfoByID(_Id);
		if (infoByID.activeCondition != null)
		{
			return AnswerViewNew.IsMatchMultCondition(infoByID.activeCondition, null);
		}
		return true;
	}

	public static string GetTableName()
	{
		return "menpaipeifang";
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var result);
			if (mTemplateList.TryGetValue(result, out var value))
			{
				long.TryParse(array[num++], out value.des);
			}
		}
	}
}
