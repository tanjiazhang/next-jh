namespace SweetPotato;

public class UnitHeadQuestInfo
{
	public bool m_MainQuest;

	public bool m_BranchQuest;

	public bool m_QiYuQuest;

	public bool m_WeiTuoQuestWaitAccept;

	public bool m_WeiTuoQuestAccepted;

	public bool m_WeiTuoQuestCanFinish;

	public bool m_IsWeiTuoQuestTarget;

	public bool m_XuanShangQuest;

	public bool m_IsXuanShangQuestTarget;

	public void Reset()
	{
		m_MainQuest = false;
		m_BranchQuest = false;
		m_QiYuQuest = false;
		m_WeiTuoQuestWaitAccept = false;
		m_WeiTuoQuestAccepted = false;
		m_WeiTuoQuestCanFinish = false;
		m_IsWeiTuoQuestTarget = false;
		m_XuanShangQuest = false;
		m_IsXuanShangQuestTarget = false;
	}
}
