using System;
using System.Collections.Generic;

public class NpcConditionalDialogueData : IEquatable<NpcConditionalDialogueData>
{
	public static Dictionary<int, NpcConditionalDialogueData> npcConditionalDialogueDatas = new Dictionary<int, NpcConditionalDialogueData>();

	public int id;

	public int type;

	public int groupId;

	public int priority;

	public int npcId;

	public int urgent;

	public AnswerConditions[] condition;

	public int stringId;

	public string anim;

	public int showTimes;

	public int showDuration;

	public AnswerConditions[] ignoreCondition;

	public static string GetTableName()
	{
		return "npc_conditional_dialogue";
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as NpcConditionalDialogueData);
	}

	public bool Equals(NpcConditionalDialogueData other)
	{
		if (other != null)
		{
			return id == other.id;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(id);
	}

	public static void CreateFromCsvRow(string[] arr)
	{
		if (arr.Length != 0)
		{
			NpcConditionalDialogueData npcConditionalDialogueData = new NpcConditionalDialogueData();
			int num = 0;
			int.TryParse(arr[num++], out npcConditionalDialogueData.id);
			int.TryParse(arr[num++], out npcConditionalDialogueData.type);
			int.TryParse(arr[num++], out npcConditionalDialogueData.groupId);
			int.TryParse(arr[num++], out npcConditionalDialogueData.priority);
			int.TryParse(arr[num++], out npcConditionalDialogueData.npcId);
			int.TryParse(arr[num++], out npcConditionalDialogueData.urgent);
			npcConditionalDialogueData.condition = GameManualData.ParseCondition(arr[num++]);
			int.TryParse(arr[num++], out npcConditionalDialogueData.stringId);
			npcConditionalDialogueData.anim = arr[num++];
			int.TryParse(arr[num++], out npcConditionalDialogueData.showTimes);
			int.TryParse(arr[num++], out npcConditionalDialogueData.showDuration);
			npcConditionalDialogueData.ignoreCondition = GameManualData.ParseCondition(arr[num++]);
			npcConditionalDialogueDatas.Add(npcConditionalDialogueData.id, npcConditionalDialogueData);
		}
	}
}
