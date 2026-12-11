using System.Collections.Generic;

namespace ModSpace;

public class ModConditionGroups
{
	[MyCustom(LocalStringType.modreflect_mcgs_ct_name, LocalStringType.None, InputGroupType.None, "", false)]
	public ModConditionType conditionType;

	[MyCustom(LocalStringType.modreflect_mcgs_c_name, LocalStringType.None, InputGroupType.None, "", false)]
	public List<ModConditionGroup> conditionList = new List<ModConditionGroup>();

	public void ParseCondition(string str)
	{
		conditionList.Clear();
		if (!Tools.IsStrAvailable(str))
		{
			return;
		}
		string[] array = str.Split('&');
		if (array.Length < 2)
		{
			return;
		}
		conditionType = (ModConditionType)int.Parse(array[0]);
		string[] array2 = array[1].Split(';');
		foreach (string obj in array2)
		{
			ModConditionGroup modConditionGroup = new ModConditionGroup();
			string[] param = obj.Split('|');
			if (modConditionGroup.ParseParam(param))
			{
				conditionList.Add(modConditionGroup);
			}
		}
	}

	public string ToStringDB()
	{
		List<string> list = new List<string>();
		foreach (ModConditionGroup condition in conditionList)
		{
			string text = condition.ToStringDB();
			if (!string.IsNullOrEmpty(text))
			{
				list.Add(text);
			}
		}
		if (list.Count == 0)
		{
			return "";
		}
		string arg = string.Join(";", list.ToArray());
		return $"{(int)conditionType}&{arg}";
	}
}
