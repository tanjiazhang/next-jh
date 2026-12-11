namespace SweetPotato;

public class RandomEventsMgr
{
	private static RandomEventsMgr m_Instance;

	public static RandomEventsMgr Instance
	{
		get
		{
			if (m_Instance == null)
			{
				m_Instance = new RandomEventsMgr();
			}
			return m_Instance;
		}
	}

	public void TriggerEvent()
	{
		WorldManager.Instance.m_PlayerEntity.m_randomEvents.ChangeStateTrigger();
	}

	public void SuccessEvent(int id)
	{
		WorldManager.Instance.m_PlayerEntity.m_randomEvents.ChangeStateSuccess();
	}

	public void FailedEvent(int id)
	{
		WorldManager.Instance.m_PlayerEntity.m_randomEvents.ChangeStateFailed();
	}
}
