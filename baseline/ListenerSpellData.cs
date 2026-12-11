using System.Collections.Generic;

public class ListenerSpellData
{
	public int id;

	public int canManuallyEquip;

	public int hud;

	public string listenCondition;

	public string listenStage;

	public string removeStage;

	public static Dictionary<int, ListenerSpellData> m_AllData = new Dictionary<int, ListenerSpellData>();

	public static string GetTableName()
	{
		return "listener_spell";
	}

	public static void CreateFromCsvRow(string[] array)
	{
		if (array.Length != 0)
		{
			ListenerSpellData listenerSpellData = new ListenerSpellData();
			int num = 0;
			int.TryParse(array[num++], out listenerSpellData.id);
			int.TryParse(array[num++], out listenerSpellData.canManuallyEquip);
			int.TryParse(array[num++], out listenerSpellData.hud);
			listenerSpellData.listenCondition = array[num++];
			listenerSpellData.listenStage = array[num++];
			listenerSpellData.removeStage = array[num++];
			m_AllData.Add(listenerSpellData.id, listenerSpellData);
		}
	}

	public static ListenerSpellData GetListenerSpellData(int id)
	{
		if (m_AllData.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}
}
