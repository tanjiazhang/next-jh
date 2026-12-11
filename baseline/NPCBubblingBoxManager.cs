using System.Collections.Generic;
using SweetPotato;

public class NPCBubblingBoxManager
{
	private static NPCBubblingBoxManager mInstance = new NPCBubblingBoxManager();

	private List<NPCBubblingBox> lstRefBox = new List<NPCBubblingBox>();

	public static NPCBubblingBoxManager Instance => mInstance;

	public void PopMsgBox(string text, LocatableController go, float time = 15f)
	{
		if (!string.IsNullOrEmpty(text))
		{
			for (int i = 0; i < lstRefBox.Count; i++)
			{
				lstRefBox[i].Close();
			}
			lstRefBox.Clear();
		}
	}

	public void CloseForm()
	{
		for (int i = 0; i < lstRefBox.Count; i++)
		{
			lstRefBox[i].Close();
		}
	}
}
