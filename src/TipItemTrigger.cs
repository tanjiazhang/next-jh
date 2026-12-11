public class TipItemTrigger
{
	public int index;

	public TipItemTriggerType type;

	public int triggerId;

	public int talkId;

	public long name;

	public long description;

	public static string GetTableName()
	{
		return "triggertip";
	}

	public static void ChangeLanguageFuc(string[] array)
	{
		if (array.Length != 0)
		{
			int num = 0;
			int.TryParse(array[num++], out var result);
			if (TriggerTipManager.mTemplateList.TryGetValue(result, out var value))
			{
				long.TryParse(array[num++], out value.name);
				long.TryParse(array[num++], out value.description);
			}
		}
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			TipItemTrigger tipItemTrigger = new TipItemTrigger();
			int num = 0;
			tipItemTrigger.index = int.Parse(array[num++]);
			tipItemTrigger.type = (TipItemTriggerType)int.Parse(array[num++]);
			tipItemTrigger.triggerId = int.Parse(array[num++]);
			tipItemTrigger.talkId = int.Parse(array[num++]);
			long.TryParse(array[num++], out tipItemTrigger.name);
			long.TryParse(array[num++], out tipItemTrigger.description);
			if (tipItemTrigger.triggerId != 0)
			{
				TriggerTipManager.AllTriggerTips.TryAdd(tipItemTrigger.triggerId, tipItemTrigger);
			}
			TriggerTipManager.mTemplateList[tipItemTrigger.index] = tipItemTrigger;
		}
	}
}
