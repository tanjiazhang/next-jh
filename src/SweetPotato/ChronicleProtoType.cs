using System.Collections.Generic;

namespace SweetPotato;

public class ChronicleProtoType
{
	public class ChronicleEvent
	{
		public int eventType;

		public string eventDesc;
	}

	public static Dictionary<int, ChronicleProtoType> mTemplateList = new Dictionary<int, ChronicleProtoType>();

	public int id;

	public int yearId;

	public int monthId;

	public bool noEvent;

	public List<ChronicleEvent> eventlist;

	public string eventDesc;

	public static string GetTableName()
	{
		return "chronicle_group";
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length == 0)
		{
			return;
		}
		ChronicleProtoType chronicleProtoType = new ChronicleProtoType();
		int num = 0;
		int.TryParse(array[num++], out chronicleProtoType.id);
		int.TryParse(array[num++], out chronicleProtoType.yearId);
		int.TryParse(array[num++], out chronicleProtoType.monthId);
		int.TryParse(array[num++], out var result);
		chronicleProtoType.noEvent = result == 1;
		if (chronicleProtoType.noEvent)
		{
			num++;
			chronicleProtoType.eventDesc = StringPool.InternZero(array[num++]);
		}
		else
		{
			string text = StringPool.InternZero(array[num++]);
			string text2 = StringPool.InternZero(array[num++]);
			string[] array2 = text.Split('/');
			string[] array3 = text2.Split('/');
			chronicleProtoType.eventlist = new List<ChronicleEvent>();
			for (int i = 0; i < array2.Length; i++)
			{
				ChronicleEvent chronicleEvent = new ChronicleEvent();
				int.TryParse(array2[i], out chronicleEvent.eventType);
				chronicleEvent.eventDesc = array3[i];
				chronicleProtoType.eventlist.Add(chronicleEvent);
			}
		}
		mTemplateList[chronicleProtoType.id] = chronicleProtoType;
	}

	public static List<ChronicleProtoType> GetAllChronicleByYear(int year)
	{
		List<ChronicleProtoType> list = new List<ChronicleProtoType>();
		foreach (KeyValuePair<int, ChronicleProtoType> mTemplate in mTemplateList)
		{
			if (mTemplate.Value.yearId == year)
			{
				list.Add(mTemplate.Value);
			}
		}
		return list;
	}
}
