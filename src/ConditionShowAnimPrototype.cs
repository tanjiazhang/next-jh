using System.Collections.Generic;
using System.Linq;
using SweetPotato;

public class ConditionShowAnimPrototype
{
	public static Dictionary<int, ConditionShowAnimPrototype> mTemplateList = new Dictionary<int, ConditionShowAnimPrototype>();

	public int id;

	public int type;

	public string chatNpcAnimSet;

	public long animOptions1;

	public string animOptions2;

	public string animOptions3;

	public List<long> chatNpcAnimSetList = new List<long>();

	public static void CreateFromCsvRow(string[] array)
	{
		ConditionShowAnimPrototype conditionShowAnimPrototype = new ConditionShowAnimPrototype();
		int num = 0;
		int.TryParse(array[num++], out conditionShowAnimPrototype.id);
		int.TryParse(array[num++], out conditionShowAnimPrototype.type);
		conditionShowAnimPrototype.chatNpcAnimSet = StringPool.InternZero(array[num++]);
		long.TryParse(array[num++], out conditionShowAnimPrototype.animOptions1);
		conditionShowAnimPrototype.animOptions2 = StringPool.InternZero(array[num++]);
		conditionShowAnimPrototype.animOptions3 = StringPool.InternZero(array[num++]);
		mTemplateList[conditionShowAnimPrototype.id] = conditionShowAnimPrototype;
		if (!string.IsNullOrEmpty(conditionShowAnimPrototype.chatNpcAnimSet))
		{
			conditionShowAnimPrototype.chatNpcAnimSetList = (from e in conditionShowAnimPrototype.chatNpcAnimSet.Split("|")
				select long.Parse(e)).ToList();
		}
	}

	public static string GetTableName()
	{
		return "condition_show_anim";
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var result);
			if (mTemplateList.TryGetValue(result, out var value))
			{
				long.TryParse(array[num++], out var result2);
				value.animOptions1 = result2;
			}
		}
	}
}
