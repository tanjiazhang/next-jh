using System.Collections.Generic;

public class QuestStar
{
	public static Dictionary<uint, QuestStar> mTemplateList = new Dictionary<uint, QuestStar>();

	public uint Id;

	public uint pro;

	public uint time;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			QuestStar questStar = new QuestStar();
			int num = 0;
			uint.TryParse(array[num++], out questStar.Id);
			uint.TryParse(array[num++], out questStar.pro);
			uint.TryParse(array[num++], out questStar.time);
			mTemplateList.Add(questStar.Id, questStar);
		}
	}

	public static string GetTableName()
	{
		return "queststar";
	}
}
