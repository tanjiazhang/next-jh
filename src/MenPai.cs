using System;
using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using UnityEngine;

public class MenPai
{
	public enum MenPaiRelationType
	{
		MERT_NONE,
		MPRT_FRIEND,
		MPRT_ENEMY
	}

	public static Dictionary<int, MenPai> mTemplateList = new Dictionary<int, MenPai>();

	public static List<int> lst_RandomNpcSect = new List<int>();

	public static Dictionary<int, List<int>> m_SectRelationEnemy = new Dictionary<int, List<int>>();

	public static Dictionary<int, List<int>> m_SectRelationFriend = new Dictionary<int, List<int>>();

	public static Dictionary<int, List<MenPai>> m_CountryDir = new Dictionary<int, List<MenPai>>();

	public ushort sectid;

	public int gangtype;

	public long _name;

	public int haogandu;

	public int faction;

	public string didui;

	public string haoyou;

	public int rdmNpcJionGroup;

	public string rdmNpcIntroduce;

	public int menpaidaibiItemId;

	public int country;

	public long des;

	public long weapon;

	public string attri;

	public int shop;

	public string name => Singleton<MenPaiManager>.Instance.GetMenPaiName(sectid, Stringlang.GetStr(_name));

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length == 0)
		{
			return;
		}
		MenPai menPai = new MenPai();
		int num = 0;
		ushort.TryParse(array[num++], out menPai.sectid);
		int.TryParse(array[num++], out menPai.gangtype);
		long.TryParse(array[num++], out menPai._name);
		int.TryParse(array[num++], out menPai.haogandu);
		int.TryParse(array[num++], out menPai.faction);
		menPai.didui = StringPool.InternZero(array[num++]);
		menPai.haoyou = StringPool.InternZero(array[num++]);
		int.TryParse(array[num++], out menPai.rdmNpcJionGroup);
		menPai.rdmNpcIntroduce = StringPool.InternZero(array[num++]);
		int.TryParse(array[num++], out menPai.menpaidaibiItemId);
		int.TryParse(array[num++], out menPai.country);
		long.TryParse(array[num++], out menPai.des);
		long.TryParse(array[num++], out menPai.weapon);
		menPai.attri = StringPool.InternZero(array[num++]);
		int.TryParse(array[num++], out menPai.shop);
		mTemplateList.Add(menPai.sectid, menPai);
		if (menPai.country != 0)
		{
			if (!m_CountryDir.ContainsKey(menPai.country))
			{
				m_CountryDir.Add(menPai.country, new List<MenPai>());
			}
			m_CountryDir[menPai.country].Add(menPai);
		}
		if (menPai.rdmNpcJionGroup > 0)
		{
			lst_RandomNpcSect.Add(menPai.sectid);
		}
	}

	public static string GetTableName()
	{
		return "menpai";
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var result);
			if (mTemplateList.TryGetValue(result, out var value))
			{
				long.TryParse(array[num++], out value._name);
				long.TryParse(array[num++], out value.des);
				long.TryParse(array[num++], out value.weapon);
			}
		}
	}

	public static MenPai GetInfoById(long id)
	{
		if (mTemplateList.TryGetValue((int)id, out var value))
		{
			return value;
		}
		DebugManager.ExDebugLogErrorFormat("meipai表中没有id为{0}的数据", id);
		return null;
	}

	public static int GetNpcRandomSect()
	{
		return lst_RandomNpcSect[UnityEngine.Random.Range(0, lst_RandomNpcSect.Count)];
	}

	public static MenPaiRelationType GetMenPaiRelation(int sect1, int sect2)
	{
		if (mTemplateList.TryGetValue(sect1, out var value))
		{
			if (value.didui.Contains("-1"))
			{
				return MenPaiRelationType.MPRT_ENEMY;
			}
			if (value.didui.Contains(sect2.ToString()))
			{
				return MenPaiRelationType.MPRT_ENEMY;
			}
			if (value.haoyou.Contains(sect2.ToString()))
			{
				return MenPaiRelationType.MPRT_FRIEND;
			}
		}
		return MenPaiRelationType.MERT_NONE;
	}

	public static void GetMenPaiTargets()
	{
		m_SectRelationEnemy.Clear();
		m_SectRelationFriend.Clear();
		List<int> list = new List<int>();
		foreach (int key in mTemplateList.Keys)
		{
			list.Add(key);
		}
		foreach (MenPai value in mTemplateList.Values)
		{
			m_SectRelationEnemy.Add(value.sectid, new List<int>());
			string text = value.didui;
			string[] array;
			if (Tools.IsStrAvailable(text))
			{
				if (text.Equals("-1"))
				{
					m_SectRelationEnemy[value.sectid] = list;
				}
				else
				{
					array = value.didui.Split("|");
					for (int i = 0; i < array.Length; i++)
					{
						m_SectRelationEnemy[value.sectid].Add(Convert.ToInt32(array[i]));
					}
				}
			}
			m_SectRelationFriend.Add(value.sectid, new List<int>());
			text = value.haoyou;
			if (!Tools.IsStrAvailable(text))
			{
				continue;
			}
			if (text.Equals("-1"))
			{
				m_SectRelationFriend[value.sectid] = list;
				continue;
			}
			array = value.haoyou.Split("|");
			for (int j = 0; j < array.Length; j++)
			{
				m_SectRelationFriend[value.sectid].Add(Convert.ToInt32(array[j]));
			}
		}
	}

	public static int GetNpcRandomIntroduce(int sect)
	{
		MenPai infoById = GetInfoById(sect);
		if (infoById == null)
		{
			return 0;
		}
		string text = infoById.rdmNpcIntroduce;
		if (!Tools.IsStrAvailable(text))
		{
			return 0;
		}
		string[] array = text.Split('|');
		return int.Parse(array[UnityEngine.Random.Range(0, array.Length)]);
	}
}
