using System.Collections.Generic;

namespace SweetPotato;

public class SpellSynthesis
{
	public static Dictionary<long, SpellSynthesis> mTemplateList = new Dictionary<long, SpellSynthesis>();

	public long itemId;

	public int[] itemid = new int[8];

	public int exItem;

	public int costGanwu;

	public AnswerConditions[] condition;

	public bool isCostSpell;

	public AnswerConditions[] showCondition;

	public static string GetTableName()
	{
		return "spell_synthesis";
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			SpellSynthesis spellSynthesis = new SpellSynthesis();
			int num = 0;
			long.TryParse(array[num++], out spellSynthesis.itemId);
			for (int i = 0; i < 8; i++)
			{
				int.TryParse(array[num++], out spellSynthesis.itemid[i]);
			}
			int.TryParse(array[num++], out spellSynthesis.exItem);
			int.TryParse(array[num++], out spellSynthesis.costGanwu);
			spellSynthesis.condition = GameManualData.ParseCondition(array[num++]);
			if (int.TryParse(array[num++], out var result))
			{
				spellSynthesis.isCostSpell = result == 1;
			}
			spellSynthesis.showCondition = GameManualData.ParseCondition(array[num++]);
			mTemplateList[spellSynthesis.itemId] = spellSynthesis;
		}
	}

	public static Dictionary<long, SpellSynthesis> GetData()
	{
		return mTemplateList;
	}

	public static SpellSynthesis GetSynthesisByItemId(long itemId)
	{
		if (mTemplateList.TryGetValue(itemId, out var value))
		{
			return value;
		}
		return null;
	}
}
