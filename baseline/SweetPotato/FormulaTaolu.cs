using System.Collections.Generic;

namespace SweetPotato;

public class FormulaTaolu
{
	public static Dictionary<int, FormulaTaolu> mTemplateList = new Dictionary<int, FormulaTaolu>();

	public int id;

	public int formulaGroupId;

	public int randomType;

	public int taoluType;

	public int index;

	public int minRandom;

	public int maxRandom;

	public int chance;

	public int maxCount;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			FormulaTaolu formulaTaolu = new FormulaTaolu();
			int num = 0;
			int.TryParse(array[num++], out formulaTaolu.id);
			int.TryParse(array[num++], out formulaTaolu.formulaGroupId);
			int.TryParse(array[num++], out formulaTaolu.randomType);
			int.TryParse(array[num++], out formulaTaolu.taoluType);
			int.TryParse(array[num++], out formulaTaolu.index);
			int.TryParse(array[num++], out formulaTaolu.minRandom);
			int.TryParse(array[num++], out formulaTaolu.maxRandom);
			int.TryParse(array[num++], out formulaTaolu.chance);
			int.TryParse(array[num++], out formulaTaolu.maxCount);
			mTemplateList.Add(formulaTaolu.id, formulaTaolu);
		}
	}

	public static string GetTableName()
	{
		return "formula_taolu";
	}
}
