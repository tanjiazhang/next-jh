using System.Collections.Generic;

namespace SweetPotato;

public class EntrustStateData
{
	public long m_CurrentEntrustEventId;

	public long m_WaitingAcceptEntrustEventId;

	public double m_LastEntrustRefreshTime;

	public double m_CurrentEntrustAcceptTime;

	public double m_LastEntrustFinisedTime;

	public List<long> m_FinisedFixedEntrustIds = new List<long>();

	public int m_CurrentEntrustLevel;

	public float m_LastUpdateTime;

	public bool m_HavntNpcInteracts;

	public bool m_DotWaitTimeRefresh;

	public bool m_DirectChatWeituo;

	public bool m_LastCanFinish;
}
