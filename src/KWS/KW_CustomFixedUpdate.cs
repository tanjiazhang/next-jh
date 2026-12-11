namespace KWS;

public class KW_CustomFixedUpdate
{
	public delegate void OnFixedUpdateCallback();

	private float m_Timer;

	private int MaxAllowedFrames;

	private OnFixedUpdateCallback m_Callback;

	public KW_CustomFixedUpdate(OnFixedUpdateCallback aCallback, int maxAllowedFrames)
	{
		m_Callback = aCallback;
		MaxAllowedFrames = maxAllowedFrames;
	}

	public void Update(float currentDeltaTime, float floatFixedDeltaTime)
	{
		m_Timer += currentDeltaTime;
		int num = 0;
		while (m_Timer > 0f)
		{
			m_Callback();
			m_Timer -= floatFixedDeltaTime;
			num++;
			if (num > MaxAllowedFrames)
			{
				m_Timer = 0f;
				break;
			}
		}
	}
}
