using System.Collections.Generic;

namespace SweetPotato;

public class WayPointEvent
{
	public static Dictionary<int, WayPointEvent> mTemplateList = new Dictionary<int, WayPointEvent>();

	public static Dictionary<int, List<WayPointEvent>> mTemplateGroupDir = new Dictionary<int, List<WayPointEvent>>();

	public int id;

	public int group;

	public short type;

	public int chance;

	public AnswerConditions[] condition;

	public int misvalueInt;

	public string misVauleStr;

	public string misVauleStr1;

	public string misVauleStr2;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			WayPointEvent wayPointEvent = new WayPointEvent();
			int num = 0;
			int.TryParse(array[num++], out wayPointEvent.id);
			int.TryParse(array[num++], out wayPointEvent.group);
			short.TryParse(array[num++], out wayPointEvent.type);
			int.TryParse(array[num++], out wayPointEvent.chance);
			wayPointEvent.condition = GameManualData.ParseCondition(array[num++]);
			int.TryParse(array[num++], out wayPointEvent.misvalueInt);
			wayPointEvent.misVauleStr = StringPool.InternZero(array[num++]);
			wayPointEvent.misVauleStr1 = StringPool.InternZero(array[num++]);
			wayPointEvent.misVauleStr2 = StringPool.InternZero(array[num++]);
			mTemplateList[wayPointEvent.id] = wayPointEvent;
			if (!mTemplateGroupDir.ContainsKey(wayPointEvent.group))
			{
				mTemplateGroupDir.Add(wayPointEvent.group, new List<WayPointEvent>());
			}
			mTemplateGroupDir[wayPointEvent.group].Add(wayPointEvent);
		}
	}

	public static WayPointEvent GetInfoById(int id)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public static string GetTableName()
	{
		return "way_point_event";
	}
}
