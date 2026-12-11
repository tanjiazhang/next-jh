using System.Collections.Generic;
using System.Linq;
using SweetPotato;
using UnityEngine;

public class MenPaiRdm
{
	public static Dictionary<int, MenPaiRdm> mTemplateList = new Dictionary<int, MenPaiRdm>();

	public static Dictionary<int, List<int>> mTemplateSectList = new Dictionary<int, List<int>>();

	public int id;

	public int sect;

	public sbyte genre;

	public int post;

	public long postStr;

	public int[] titleStr;

	public List<int[]> attrRdm;

	public List<int[]> equipRdm;

	private string spellRdm;

	public int spellContainerRdm;

	public List<int[]> talentRdm;

	public int[] realmRdm;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			MenPaiRdm menPaiRdm = new MenPaiRdm();
			int num = 0;
			int.TryParse(array[num++], out menPaiRdm.id);
			int.TryParse(array[num++], out menPaiRdm.sect);
			sbyte.TryParse(array[num++], out menPaiRdm.genre);
			int.TryParse(array[num++], out menPaiRdm.post);
			long.TryParse(array[num++], out menPaiRdm.postStr);
			menPaiRdm.titleStr = Tools.SplitToIntArray(array[num++], '&');
			menPaiRdm.attrRdm = ParseRdm(array[num++]);
			menPaiRdm.equipRdm = ParseRdm(array[num++]);
			menPaiRdm.spellRdm = array[num++];
			int.TryParse(array[num++], out menPaiRdm.spellContainerRdm);
			menPaiRdm.talentRdm = ParseRdm(array[num++]);
			menPaiRdm.realmRdm = Tools.SplitToIntArray(array[num++], '|');
			mTemplateList[menPaiRdm.id] = menPaiRdm;
			if (!mTemplateSectList.ContainsKey(menPaiRdm.sect))
			{
				mTemplateSectList.Add(menPaiRdm.sect, new List<int>());
			}
			mTemplateSectList[menPaiRdm.sect].Add(menPaiRdm.id);
		}
	}

	private static List<int[]> ParseRdm(string str)
	{
		if (!Tools.IsStrAvailable(str))
		{
			return null;
		}
		List<int[]> list = new List<int[]>();
		string[] array = str.Split('&');
		for (int i = 0; i < array.Length; i++)
		{
			list.Add(Tools.SplitToIntArray(array[i], '|'));
		}
		return list;
	}

	public static string GetTableName()
	{
		return "menpairandom";
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var result);
			if (mTemplateList.TryGetValue(result, out var value))
			{
				long.TryParse(array[num++], out value.postStr);
			}
		}
	}

	public static MenPaiRdm GetInfoById(int id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		if (id > 0)
		{
			DebugManager.ExDebugLogErrorFormat("menpairdm不存在id为{0}的数据", id);
		}
		return null;
	}

	public static int[] GetRdmAttr(int id)
	{
		MenPaiRdm infoById = GetInfoById(id);
		if (infoById == null)
		{
			return null;
		}
		if (infoById.attrRdm == null)
		{
			return null;
		}
		return infoById.attrRdm[Random.Range(0, infoById.attrRdm.Count)];
	}

	public static int[] GetRdmEquip(int id)
	{
		MenPaiRdm infoById = GetInfoById(id);
		if (infoById == null)
		{
			return null;
		}
		if (infoById.equipRdm == null)
		{
			return null;
		}
		return infoById.equipRdm[Random.Range(0, infoById.equipRdm.Count)];
	}

	public static int[] GetRdmTalent(int id)
	{
		MenPaiRdm infoById = GetInfoById(id);
		if (infoById == null)
		{
			return null;
		}
		if (infoById.talentRdm == null)
		{
			return null;
		}
		return infoById.talentRdm[Random.Range(0, infoById.talentRdm.Count)];
	}

	public static int GetRdmTitleId(int id)
	{
		MenPaiRdm infoById = GetInfoById(id);
		if (infoById == null)
		{
			return 0;
		}
		if (infoById.titleStr == null)
		{
			return 0;
		}
		return infoById.titleStr[Random.Range(0, infoById.titleStr.Length)];
	}

	public static int GetRdmJingjie(int id)
	{
		MenPaiRdm infoById = GetInfoById(id);
		if (infoById == null)
		{
			return 0;
		}
		if (infoById.realmRdm == null)
		{
			return 0;
		}
		return infoById.realmRdm[Random.Range(0, infoById.realmRdm.Length)];
	}

	public static int GetRdmMaxJingJie(int id)
	{
		MenPaiRdm infoById = GetInfoById(id);
		if (infoById == null)
		{
			return 0;
		}
		if (infoById.realmRdm == null)
		{
			return 0;
		}
		return infoById.realmRdm.Select((int e) => e).Max();
	}

	public static int GetRdmGenreID(int sectid)
	{
		if (!mTemplateSectList.ContainsKey(sectid))
		{
			return -1;
		}
		if (mTemplateSectList[sectid].Count <= 0)
		{
			return -1;
		}
		return mTemplateSectList[sectid][Random.Range(0, mTemplateSectList[sectid].Count)];
	}
}
