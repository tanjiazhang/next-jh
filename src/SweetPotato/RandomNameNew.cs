using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SweetPotato;

public class RandomNameNew
{
	public int id;

	public int gender;

	public string name;

	public int firstnameid;

	public static Dictionary<int, RandomNameNew> mTemplateListMALE = new Dictionary<int, RandomNameNew>();

	public static Dictionary<int, RandomNameNew> mTemplateListFEMAL = new Dictionary<int, RandomNameNew>();

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			RandomNameNew randomNameNew = new RandomNameNew();
			int num = 0;
			int.TryParse(array[num++], out randomNameNew.id);
			int.TryParse(array[num++], out randomNameNew.gender);
			randomNameNew.name = StringPool.InternZero(array[num++]);
			int.TryParse(array[num++], out randomNameNew.firstnameid);
			if (randomNameNew.gender == 0)
			{
				mTemplateListMALE[randomNameNew.id] = randomNameNew;
			}
			else
			{
				mTemplateListFEMAL[randomNameNew.id] = randomNameNew;
			}
		}
	}

	public static string GetTableName()
	{
		return "randomnamenew";
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var result);
			if (mTemplateListMALE.TryGetValue(result, out var value))
			{
				value.name = array[num++];
			}
			if (mTemplateListFEMAL.TryGetValue(result, out value))
			{
				value.name = array[num++];
			}
		}
	}

	public static RandomNameNew GetInfoById(int id, NpcProBaseType gender)
	{
		if (((gender == NpcProBaseType.NPBT_MALE) ? mTemplateListMALE : mTemplateListFEMAL).TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public static void RefreshUesd(NpcProBaseType gender)
	{
		if (gender == NpcProBaseType.NPBT_MALE)
		{
			WorldManager.Instance.m_PlayerEntity.m_RandomnameKeyListMALE = mTemplateListMALE.Keys.ToList();
		}
		else
		{
			WorldManager.Instance.m_PlayerEntity.m_RandomnameKeyListFEMAL = mTemplateListFEMAL.Keys.ToList();
		}
	}

	public static int GetRandomNameID(NpcProBaseType gender)
	{
		int num = -1;
		List<int> list = ((gender == NpcProBaseType.NPBT_MALE) ? WorldManager.Instance.m_PlayerEntity.m_RandomnameKeyListMALE : WorldManager.Instance.m_PlayerEntity.m_RandomnameKeyListFEMAL);
		if (list.Count <= 0)
		{
			RefreshUesd(gender);
		}
		else
		{
			num = list[Random.Range(0, list.Count)];
			list.Remove(num);
		}
		return num;
	}
}
