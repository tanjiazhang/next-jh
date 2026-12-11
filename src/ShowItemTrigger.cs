using System;
using SweetPotato;

public class ShowItemTrigger : IEquatable<ShowItemTrigger>
{
	public long index;

	public int group;

	public ShowItemTriggetType type;

	public int triggerId;

	public int npcId;

	public string condition;

	public string addItems;

	public string removeItems;

	public AnswerConditions condition2;

	public long talkId;

	public int otherId;

	public int weiTuoGroup;

	public int ModId => DataMgr.GetModId(index);

	public static string GetTableName()
	{
		return "showitem";
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as ShowItemTrigger);
	}

	public bool Equals(ShowItemTrigger other)
	{
		if (other != null)
		{
			return index == other.index;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(index);
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			ShowItemTrigger showItemTrigger = new ShowItemTrigger();
			int num = 0;
			showItemTrigger.index = long.Parse(array[num++]);
			showItemTrigger.group = int.Parse(array[num++]);
			showItemTrigger.type = (ShowItemTriggetType)int.Parse(array[num++]);
			showItemTrigger.triggerId = int.Parse(array[num++]);
			showItemTrigger.npcId = int.Parse(array[num++]);
			showItemTrigger.condition = StringPool.InternZero(array[num++]);
			showItemTrigger.addItems = StringPool.InternZero(array[num++]);
			showItemTrigger.removeItems = StringPool.InternZero(array[num++]);
			showItemTrigger.condition2 = AnswerManager.ParseAnswers(array[num++], 0);
			showItemTrigger.talkId = long.Parse(array[num++]);
			showItemTrigger.otherId = int.Parse(array[num++]);
			StringPool.InternZero(array[num++]);
			int.TryParse(array[num++], out showItemTrigger.weiTuoGroup);
			ShowItemView.showItemTrigger.TryAdd(showItemTrigger.index, showItemTrigger);
		}
	}
}
