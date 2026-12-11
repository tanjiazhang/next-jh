using UnityEngine;

namespace ProceduralWorlds.HDRPTOD;

public class HDRPTimeOfDayProfile : ScriptableObject
{
	[SerializeField]
	private TimeOfDayProfileData m_timeOfDayData = new TimeOfDayProfileData();

	[SerializeField]
	private UnderwaterOverrideData m_underwaterOverrideData = new UnderwaterOverrideData();

	[SerializeField]
	private RayTraceSettings m_rayTracingSettings = new RayTraceSettings();

	public TimeOfDayProfileData TimeOfDayData
	{
		get
		{
			return m_timeOfDayData;
		}
		set
		{
			if (m_timeOfDayData != value)
			{
				m_timeOfDayData = value;
			}
		}
	}

	public UnderwaterOverrideData UnderwaterOverrideData
	{
		get
		{
			return m_underwaterOverrideData;
		}
		set
		{
			m_underwaterOverrideData = value;
		}
	}

	public RayTraceSettings RayTracingSettings
	{
		get
		{
			return m_rayTracingSettings;
		}
		set
		{
			if (m_rayTracingSettings != value)
			{
				m_rayTracingSettings = value;
			}
		}
	}
}
