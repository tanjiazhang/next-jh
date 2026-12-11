public class AIDialogPrototype
{
	public static AIDialogPrototype dialogPrototype;

	public long welcomeStr;

	public long activityInfo;

	public string[] linksStr;

	public long overAskStr;

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			dialogPrototype = new AIDialogPrototype();
			int num = 0;
			long.TryParse(array[num++], out dialogPrototype.welcomeStr);
			long.TryParse(array[num++], out dialogPrototype.activityInfo);
			dialogPrototype.linksStr = array[num++].Split("<|>");
			long.TryParse(array[num++], out dialogPrototype.overAskStr);
		}
	}

	public static string GetTableName()
	{
		return "ai_dialog";
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var _);
			long.TryParse(array[num++], out dialogPrototype.welcomeStr);
			long.TryParse(array[num++], out dialogPrototype.activityInfo);
			long.TryParse(array[num++], out dialogPrototype.overAskStr);
		}
	}
}
