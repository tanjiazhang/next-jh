using System;
using UnityEngine;

namespace ProceduralWorlds.HDRPTOD;

[Serializable]
public class ReflectionProbeTODData
{
	public string m_name;

	public Cubemap m_probeCubeMap;

	public float m_intensity = 1f;

	public float m_weatherIntensityMultiplier = 0.5f;

	public LayerMask m_renderLayers = -1;

	public bool m_isNightProbe;

	public Vector2 m_timeOfDayAcceptance = new Vector2(6f, 11f);

	public bool m_enableSSGIMultiplier = true;

	public float m_ssgiMultiplier = 0.2f;

	public bool m_showSettings;

	public bool Validate(HDRPTimeOfDay timeOfDay, ProbeTimeMode timeMode)
	{
		if (m_probeCubeMap != null && timeOfDay != null)
		{
			switch (timeMode)
			{
			case ProbeTimeMode.OneNightProbeOnly:
				if (m_isNightProbe)
				{
					return !timeOfDay.IsDayTime();
				}
				if (timeOfDay.TimeOfDay >= m_timeOfDayAcceptance.x && timeOfDay.TimeOfDay <= m_timeOfDayAcceptance.y)
				{
					return true;
				}
				break;
			case ProbeTimeMode.TimeTransition:
				return m_probeCubeMap != null;
			default:
				if (timeOfDay.TimeOfDay >= m_timeOfDayAcceptance.x && timeOfDay.TimeOfDay <= m_timeOfDayAcceptance.y)
				{
					return true;
				}
				break;
			}
		}
		return false;
	}
}
