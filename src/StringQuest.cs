using System.Collections.Generic;
using SweetPotato;

public class StringQuest
{
	public static Dictionary<uint, StringQuest> mTemplateList = new Dictionary<uint, StringQuest>();

	public uint QuestId;

	public string strName;

	public uint accpetChatId;

	public string strAccept;

	public uint unfinishedChatId;

	public string strUnFinished;

	public uint finishedChatId;

	public string strFinished;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			StringQuest stringQuest = new StringQuest();
			int num = 0;
			uint.TryParse(array[num++], out stringQuest.QuestId);
			stringQuest.strName = StringPool.InternZero(array[num++]);
			uint.TryParse(array[num++], out stringQuest.accpetChatId);
			stringQuest.strAccept = StringPool.InternZero(array[num++]);
			uint.TryParse(array[num++], out stringQuest.unfinishedChatId);
			stringQuest.strUnFinished = StringPool.InternZero(array[num++]);
			uint.TryParse(array[num++], out stringQuest.finishedChatId);
			stringQuest.strFinished = StringPool.InternZero(array[num++]);
			mTemplateList[stringQuest.QuestId] = stringQuest;
		}
	}

	public static string GetTableName()
	{
		return "string_quest";
	}
}
