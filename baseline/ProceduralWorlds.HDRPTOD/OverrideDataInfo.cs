using System;

namespace ProceduralWorlds.HDRPTOD;

[Serializable]
public class OverrideDataInfo
{
	public bool m_isInVolue;

	public float m_transitionTime;

	public OverrideVolumeSettings m_settings = new OverrideVolumeSettings();
}
