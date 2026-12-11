using System;
using UnityEngine;

namespace ProceduralWorlds.HDRPTOD;

[Serializable]
public class TimeOfDayPhysicalExposureSettings
{
	public int m_iso = 200;

	public float m_shutterSpeed = 200f;

	public AnimationCurve m_aperture = AnimationCurve.Constant(0f, 1f, 6f);

	public void CopySettings(ref TimeOfDayPhysicalExposureSettings settings)
	{
		settings.m_iso = m_iso;
		settings.m_shutterSpeed = m_shutterSpeed;
		settings.m_aperture = m_aperture;
	}
}
