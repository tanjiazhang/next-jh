using UnityEngine;

namespace ProceduralWorlds.HDRPTOD;

public class HDRPTimeOfDayPostFXProfile : ScriptableObject
{
	[SerializeField]
	private TimeOfDayPostFXProfileData m_timeOfDayPostFXData = new TimeOfDayPostFXProfileData();

	public TimeOfDayPostFXProfileData TimeOfDayPostFXData
	{
		get
		{
			return m_timeOfDayPostFXData;
		}
		set
		{
			if (m_timeOfDayPostFXData != value)
			{
				m_timeOfDayPostFXData = value;
			}
		}
	}
}
