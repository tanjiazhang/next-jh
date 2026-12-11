using System;

namespace ProceduralWorlds.HDRPTOD;

[Serializable]
public class TimeOfDayDebugSettings
{
	public bool m_roundUp = true;

	public bool m_showDebugLogs = true;

	public float m_simulationSpeed = 1f;

	public bool m_simulate;
}
