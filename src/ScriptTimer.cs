public class ScriptTimer
{
	public enum ScriptTimerType
	{
		ST_SINGLE,
		ST_TOTAL,
		ST_END
	}

	private float m_fSpeed;

	private float m_fTime;

	public float Speed
	{
		get
		{
			return m_fSpeed;
		}
		set
		{
			m_fSpeed = value;
		}
	}

	public float Time
	{
		get
		{
			return m_fTime;
		}
		set
		{
			m_fTime = value;
		}
	}

	public ScriptTimer()
	{
		m_fTime = 0f;
		m_fSpeed = 1f;
	}

	public void Update(float dt)
	{
		m_fTime += m_fSpeed * dt;
	}
}
