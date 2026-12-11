using System.Collections.Generic;
using System.Linq;
using SweetPotato;

public class ConditionNpcAnimPrototype
{
	public static Dictionary<long, ConditionNpcAnimPrototype> mTemplateList = new Dictionary<long, ConditionNpcAnimPrototype>();

	public static Dictionary<long, List<string>> mTemplateListOfNpcIdAnims = new Dictionary<long, List<string>>();

	public int id;

	public long npcId;

	public string chatAnim;

	public List<string> chatAnimList = new List<string>();

	public static void CreateFromCsvRow(string[] array)
	{
		ConditionNpcAnimPrototype conditionNpcAnimPrototype = new ConditionNpcAnimPrototype();
		int num = 0;
		int.TryParse(array[num++], out conditionNpcAnimPrototype.id);
		long.TryParse(array[num++], out conditionNpcAnimPrototype.npcId);
		conditionNpcAnimPrototype.chatAnim = StringPool.InternZero(array[num++]);
		mTemplateList[conditionNpcAnimPrototype.id] = conditionNpcAnimPrototype;
		mTemplateListOfNpcIdAnims[conditionNpcAnimPrototype.npcId] = conditionNpcAnimPrototype.chatAnim.Split("|").ToList();
		conditionNpcAnimPrototype.chatAnimList = mTemplateListOfNpcIdAnims[conditionNpcAnimPrototype.npcId];
	}

	public static string GetTableName()
	{
		return "condition_npc_anim";
	}
}
