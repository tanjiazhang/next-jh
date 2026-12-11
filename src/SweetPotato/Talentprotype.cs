using System.Collections.Generic;
using UnityEngine;

namespace SweetPotato;

public class Talentprotype
{
	public static Dictionary<int, Talentprotype> mTemplateList = new Dictionary<int, Talentprotype>();

	private static Dictionary<int, List<Talentprotype>> mTemplateListByGroupId = new Dictionary<int, List<Talentprotype>>();

	private static List<Talentprotype> lst_Talent = new List<Talentprotype>();

	public int id;

	public long name;

	public long desc;

	public string icon;

	public int effectId;

	public int type;

	public int attrid;

	public int roletype;

	public int needexp;

	public int quality;

	public int[] groupIds;

	public int chance;

	public string chanceStr;

	public Dictionary<int, int> chanceStrDic = new Dictionary<int, int>();

	public long[] addItemId;

	public int addItemCount;

	public int costDianShu;

	public static Talentprotype GetInfoById(int id)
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
		Talentprotype talentprotype = new Talentprotype();
		int num = 0;
		int.TryParse(array[num++], out talentprotype.id);
		long.TryParse(array[num++], out talentprotype.name);
		num++;
		long.TryParse(array[num++], out talentprotype.desc);
		talentprotype.icon = StringPool.InternZero(array[num++]);
		int.TryParse(array[num++], out talentprotype.effectId);
		int.TryParse(array[num++], out talentprotype.type);
		int.TryParse(array[num++], out talentprotype.attrid);
		int.TryParse(array[num++], out talentprotype.roletype);
		int.TryParse(array[num++], out talentprotype.needexp);
		int.TryParse(array[num++], out talentprotype.quality);
		talentprotype.groupIds = Tools.SplitToIntArray(array[num++], '|');
		int.TryParse(array[num++], out talentprotype.chance);
		talentprotype.chanceStr = StringPool.InternZero(array[num++]);
		if (Tools.IsStrAvailable(talentprotype.chanceStr))
		{
			string[] array2 = talentprotype.chanceStr.Split("&");
			for (int i = 0; i < array2.Length; i++)
			{
				string[] array3 = array2[i].Split("|");
				if (array3.Length >= 2 && int.TryParse(array3[0], out var result) && int.TryParse(array3[1], out var result2))
				{
					talentprotype.chanceStrDic[result] = result2;
				}
			}
		}
		string src = StringPool.InternZero(array[num++]);
		talentprotype.addItemId = Tools.SplitToInt64Array(src, '|');
		int.TryParse(array[num++], out talentprotype.addItemCount);
		int.TryParse(array[num++], out talentprotype.costDianShu);
		mTemplateList[talentprotype.id] = talentprotype;
		lst_Talent.Add(talentprotype);
		if (talentprotype.groupIds == null)
		{
			return;
		}
		int[] array4 = talentprotype.groupIds;
		foreach (int key in array4)
		{
			if (!mTemplateListByGroupId.ContainsKey(key))
			{
				mTemplateListByGroupId[key] = new List<Talentprotype>();
			}
			mTemplateListByGroupId[key].Add(talentprotype);
		}
	}

	public static string GetTableName()
	{
		return "talent_proto";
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
				long.TryParse(array[num++], out value.desc);
			}
		}
	}

	public static List<Talentprotype> GetByGroupId(int groupId)
	{
		if (mTemplateListByGroupId.TryGetValue(groupId, out var value))
		{
			return value;
		}
		return new List<Talentprotype>();
	}

	public static string GetTypeName(int talentProtypeId)
	{
		if (mTemplateList.TryGetValue(talentProtypeId, out var value))
		{
			return Stringlang.GetStr(value.type);
		}
		return "";
	}

	public static string GetName(int talentProtypeId)
	{
		if (mTemplateList.TryGetValue(talentProtypeId, out var value))
		{
			return Stringlang.GetStr(value.name);
		}
		return "";
	}

	public static string GetDesc(int talentProtypeId)
	{
		if (mTemplateList.TryGetValue(talentProtypeId, out var value))
		{
			return Stringlang.GetStr(value.desc);
		}
		return "";
	}

	public static int[] GetTalentByWeight(float weight, int talenttype)
	{
		int num = 0;
		int num2 = lst_Talent.Count - 1;
		int num3 = ((weight >= 0.8f) ? 4 : ((weight >= 0.7f) ? 3 : ((weight >= 0.6f) ? 2 : ((weight >= 0.5f) ? 1 : 0))));
		int[] array = new int[3];
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		while (num < num2)
		{
			Talentprotype talentprotype = lst_Talent[num++];
			Talentprotype talentprotype2 = lst_Talent[num2--];
			if (talentprotype.type == talenttype)
			{
				if (talentprotype.quality == num3)
				{
					list.Add(talentprotype.id);
				}
				if (talentprotype.quality <= num3)
				{
					list2.Add(talentprotype.id);
				}
			}
			if (talentprotype2.type == talenttype)
			{
				if (talentprotype2.quality == num3)
				{
					list.Add(talentprotype2.id);
				}
				if (talentprotype2.quality <= num3)
				{
					list2.Add(talentprotype2.id);
				}
			}
		}
		for (int i = 0; i < array.Length; i++)
		{
			if (i == 0)
			{
				array[i] = list[Random.Range(0, list.Count)];
			}
			else
			{
				array[i] = list2[Random.Range(0, list2.Count)];
			}
			list2.Remove(array[i]);
		}
		for (int j = 0; j < array.Length; j++)
		{
			int num4 = Random.Range(0, array.Length);
			int num5 = array[j];
			array[j] = array[num4];
			array[num4] = num5;
		}
		return array;
	}
}
