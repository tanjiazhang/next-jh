using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

public class MenPaiPaiBie : IEquatable<MenPaiPaiBie>
{
	public int id;

	public int menPai;

	public int paiBie;

	public long name;

	public static ConcurrentDictionary<int, HashSet<MenPaiPaiBie>> m_MenPaiPaiBieDic = new ConcurrentDictionary<int, HashSet<MenPaiPaiBie>>();

	public static Dictionary<int, MenPaiPaiBie> m_MenPaiPaiBieTable = new Dictionary<int, MenPaiPaiBie>();

	public static string GetTableName()
	{
		return "menpaipaibie";
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var result);
			if (m_MenPaiPaiBieTable.TryGetValue(result, out var value))
			{
				long.TryParse(array[num++], out value.name);
			}
		}
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as MenPaiPaiBie);
	}

	public bool Equals(MenPaiPaiBie other)
	{
		if (other != null)
		{
			return id == other.id;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return id.GetHashCode();
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			MenPaiPaiBie _DataInfo = new MenPaiPaiBie();
			int.TryParse(array[num++], out _DataInfo.id);
			int.TryParse(array[num++], out _DataInfo.menPai);
			int.TryParse(array[num++], out _DataInfo.paiBie);
			long.TryParse(array[num++], out _DataInfo.name);
			m_MenPaiPaiBieDic.AddOrUpdate(_DataInfo.menPai, new HashSet<MenPaiPaiBie> { _DataInfo }, delegate(int key, HashSet<MenPaiPaiBie> existingSet)
			{
				existingSet.Add(_DataInfo);
				return existingSet;
			});
			m_MenPaiPaiBieTable.Add(_DataInfo.id, _DataInfo);
		}
	}
}
