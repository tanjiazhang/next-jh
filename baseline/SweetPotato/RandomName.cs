using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace SweetPotato;

public class RandomName
{
	public enum NameType
	{
		NT_FIRST = 1,
		NT_SECOND
	}

	public static int xingStart = int.MaxValue;

	public static int xingEnd = 0;

	public static int mingStart = int.MaxValue;

	public static int mingEnd = 0;

	public static Dictionary<int, RandomName> mTemplateList = new Dictionary<int, RandomName>();

	public int id;

	public long name;

	public int nametype;

	public NameType nameType;

	public int gender;

	private static List<RandomName> lst_First = new List<RandomName>();

	private static List<RandomName> lst_Second = new List<RandomName>();

	public static Dictionary<long, int> mFirstDir = new Dictionary<long, int>();

	public static List<uint> randomNameList = new List<uint>();

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length == 0)
		{
			return;
		}
		RandomName randomName = new RandomName();
		int num = 0;
		int.TryParse(array[num++], out randomName.id);
		long.TryParse(array[num++], out randomName.name);
		int.TryParse(array[num++], out randomName.nametype);
		randomName.nameType = (NameType)randomName.nametype;
		int.TryParse(array[num++], out randomName.gender);
		mTemplateList[randomName.id] = randomName;
		switch (randomName.nameType)
		{
		case NameType.NT_FIRST:
			lst_First.Add(randomName);
			if (!mFirstDir.ContainsKey(randomName.name))
			{
				mFirstDir.Add(randomName.name, randomName.id);
				break;
			}
			DebugManager.ExDebugLogErrorFormat("RandomName中{0}和{1}的姓氏重复", randomName.id, mFirstDir[randomName.name]);
			break;
		case NameType.NT_SECOND:
			lst_Second.Add(randomName);
			break;
		}
		if (randomName.nametype == 1)
		{
			if (randomName.id < xingStart)
			{
				xingStart = randomName.id;
			}
			if (randomName.id > xingEnd)
			{
				xingEnd = randomName.id;
			}
		}
		else if (randomName.nametype == 2)
		{
			if (randomName.id < mingStart)
			{
				mingStart = randomName.id;
			}
			if (randomName.id > mingEnd)
			{
				mingEnd = randomName.id;
			}
		}
	}

	public static string GetTableName()
	{
		return "randomname";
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
			}
		}
	}

	public static int RandomNameStr(NpcProBaseType gender, ref string randomName)
	{
		int num = -1;
		int num2 = -1;
		int randomNameID = RandomNameNew.GetRandomNameID(gender);
		if (randomNameID != -1)
		{
			RandomNameNew infoById = RandomNameNew.GetInfoById(randomNameID, gender);
			randomName = infoById.name;
			return infoById.firstnameid;
		}
		while (!IsRandomNameAvaiable(num, num2))
		{
			num = RandomFirstNameInfoId();
			num2 = RandomSecondNameInfoId(gender);
		}
		if (num != -1 && num2 != -1)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(Stringlang.GetStr(mTemplateList[num].name));
			stringBuilder.Append(Stringlang.GetStr(mTemplateList[num2].name));
			randomName = stringBuilder.ToString();
		}
		return num;
	}

	public static int RandomFirstNameInfoId()
	{
		int index = Random.Range(0, lst_First.Count);
		return lst_First[index].id;
	}

	public static int RandomSecondNameInfoId(NpcProBaseType gender = NpcProBaseType.NPBT_NULL)
	{
		int index = Random.Range(0, lst_Second.Count);
		while (gender > NpcProBaseType.NPBT_NULL && lst_Second[index].gender > 0 && lst_Second[index].gender != (int)gender)
		{
			index = Random.Range(0, lst_Second.Count);
		}
		return lst_Second[index].id;
	}

	public static bool IsRandomNameAvaiable(int firstNameId, int secondNameId)
	{
		if (firstNameId == -1 || secondNameId == -1)
		{
			return false;
		}
		uint item = (uint)((firstNameId << 14) | Random.Range(mingStart, mingEnd + 1) | 0xC0000000u);
		if (!randomNameList.Contains(item))
		{
			randomNameList.Add(item);
			return true;
		}
		return false;
	}
}
