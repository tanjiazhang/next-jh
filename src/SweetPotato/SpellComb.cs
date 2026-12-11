using System.Collections.Generic;
using UnityEngine;

namespace SweetPotato;

public class SpellComb : ScriptableObject
{
	public static Dictionary<int, SpellComb> mTemplateList = new Dictionary<int, SpellComb>();

	public int id;

	public List<int> combSpellArray = new List<int>();

	public List<int> combDelayTimeArray = new List<int>();

	public List<int> combShouzhaoTimeArray = new List<int>();

	private int combCount = 5;

	public static SpellComb GetInfo(int id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public static void CreateFromCsvRow(string[] array)
	{
		new List<int>();
		if (array.Length != 0)
		{
			SpellComb spellComb = new SpellComb();
			int num = 0;
			int.TryParse(array[num++], out spellComb.id);
			for (int i = 0; i < spellComb.combCount; i++)
			{
				spellComb.combSpellArray.Add(int.Parse(array[num++]));
			}
			for (int j = 0; j < spellComb.combCount; j++)
			{
				spellComb.combDelayTimeArray.Add(int.Parse(array[num++]));
			}
			for (int k = 0; k < spellComb.combCount; k++)
			{
				spellComb.combShouzhaoTimeArray.Add(int.Parse(array[num++]));
			}
			mTemplateList[spellComb.id] = spellComb;
		}
	}

	public static string GetTableName()
	{
		return "spellcomb";
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var _);
		}
	}
}
