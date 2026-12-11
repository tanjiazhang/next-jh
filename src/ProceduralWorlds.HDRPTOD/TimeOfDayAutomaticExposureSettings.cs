using System;
using UnityEngine;

namespace ProceduralWorlds.HDRPTOD;

[Serializable]
public class TimeOfDayAutomaticExposureSettings
{
	public Vector2 m_mixMaxLimit = new Vector2(11f, 14f);

	public Vector2 m_histogramPercentage = new Vector2(25f, 75f);

	public Vector2 m_adaptionSpeed = new Vector2(3f, 1.5f);

	public bool m_useSmartTransition = true;

	public float m_transitionDayDuration = 1f;

	public float m_transitionNightDuration = 3f;

	public Vector2 m_mixMaxLimitNight = new Vector2(6.75f, 7.25f);

	public void CopySettings(ref TimeOfDayAutomaticExposureSettings settings)
	{
		if (settings != null)
		{
			settings.m_mixMaxLimit = m_mixMaxLimit;
			settings.m_histogramPercentage = m_histogramPercentage;
			settings.m_adaptionSpeed = m_adaptionSpeed;
			settings.m_useSmartTransition = m_useSmartTransition;
			settings.m_transitionDayDuration = m_transitionDayDuration;
			settings.m_transitionNightDuration = m_transitionNightDuration;
			settings.m_mixMaxLimitNight = m_mixMaxLimitNight;
		}
	}
}
