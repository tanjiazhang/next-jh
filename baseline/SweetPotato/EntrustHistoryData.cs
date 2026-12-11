using System.Collections.Generic;

namespace SweetPotato;

public class EntrustHistoryData
{
	public List<long> m_ChatDialogIds = new List<long>();

	public List<long> m_GetItemIds = new List<long>();

	public Dictionary<long, float> m_LoopEventFinishedTime = new Dictionary<long, float>();

	public Dictionary<long, float> m_EventFinishedTimeByAreaEvent = new Dictionary<long, float>();

	public Dictionary<long, float> m_BeStealItemAndTime = new Dictionary<long, float>();
}
