using System.Collections.Generic;

namespace SweetPotato.JingMai;

public class JingMaiEffectCondition
{
	public long xinFaId;

	public long spellEffectId;

	public Dictionary<int, int> conditionDict = new Dictionary<int, int>();

	public JingMaiEffectCondition(long xinFaId, string effectStr)
	{
		this.xinFaId = xinFaId;
		string[] array = effectStr.Split("|");
		if (array.Length < 2)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError($"心法{xinFaId}的周天效果{effectStr}配置错误");
			}
			return;
		}
		spellEffectId = long.Parse(array[0]);
		string[] array2 = null;
		for (int i = 1; i < array.Length; i++)
		{
			array2 = array[i].Split("&");
			if (array2.Length != 2)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError($"心法{xinFaId}中周天效果{spellEffectId}的条件{array[i]}配置错误");
				}
				break;
			}
			conditionDict[int.Parse(array2[0])] = int.Parse(array2[1]);
		}
	}
}
