using System.Collections.Generic;

namespace SweetPotato;

public class RandomEvent
{
	public static Dictionary<int, RandomEvent> mTemplateList = new Dictionary<int, RandomEvent>();

	public int id;

	public int eventId;

	public int type;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			RandomEvent randomEvent = new RandomEvent();
			int num = 0;
			int.TryParse(array[num++], out randomEvent.id);
			int.TryParse(array[num++], out randomEvent.eventId);
			int.TryParse(array[num++], out randomEvent.type);
			mTemplateList[randomEvent.id] = randomEvent;
		}
	}

	public static RandomEvent GetInfoById(int id, bool mbShowLog = true)
	{
		if (mTemplateList.TryGetValue(id, out var value))
		{
			return value;
		}
		if (mbShowLog && Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("RandomEvent==null,id:{0}", id);
		}
		return null;
	}

	public static string GetTableName()
	{
		return "randomevent";
	}
}
