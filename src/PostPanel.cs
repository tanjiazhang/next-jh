using UnityEngine;

public class PostPanel : MonoBehaviour
{
	private int m_FrameUpdate;

	private float m_LastUpdateShowTime;

	private float m_FPS;

	private GameObject water;

	public bool drawpanel;

	private float saturation = 2f;

	private float contrast = 0.85f;

	private float intensity = 1.08f;

	private float softknee = 0.9f;

	private float bradius = 3.2f;

	private float lodvalue = 0.1f;

	private void Start()
	{
	}

	private void OnPreCull()
	{
		m_FrameUpdate++;
		if (Time.realtimeSinceStartup - m_LastUpdateShowTime >= 1f)
		{
			m_FPS = (float)m_FrameUpdate / (Time.realtimeSinceStartup - m_LastUpdateShowTime);
			m_FrameUpdate = 0;
			m_LastUpdateShowTime = Time.realtimeSinceStartup;
		}
	}

	private void Update()
	{
	}
}
