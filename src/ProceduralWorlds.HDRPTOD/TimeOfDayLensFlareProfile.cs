using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace ProceduralWorlds.HDRPTOD;

[Serializable]
public class TimeOfDayLensFlareProfile
{
	public bool m_useLensFlare = true;

	public LensFlareDataSRP m_lensFlareData;

	public AnimationCurve m_intensity;

	public AnimationCurve m_scale;

	public bool m_enableOcclusion = true;

	public float m_occlusionRadius = 0.1f;

	public int m_sampleCount = 32;

	public float m_occlusionOffset = 0.05f;

	public bool m_allowOffScreen;

	public bool m_volumetricCloudOcclusion = true;

	public void CopySettings(ref TimeOfDayLensFlareProfile profile)
	{
		if (profile == null)
		{
			profile = new TimeOfDayLensFlareProfile();
		}
		if (profile != null)
		{
			profile.m_useLensFlare = m_useLensFlare;
			profile.m_lensFlareData = m_lensFlareData;
			profile.m_intensity = TimeOfDayProfileData.CopyCurve(m_intensity);
			profile.m_scale = TimeOfDayProfileData.CopyCurve(m_scale);
			profile.m_enableOcclusion = m_enableOcclusion;
			profile.m_occlusionRadius = m_occlusionRadius;
			profile.m_sampleCount = m_sampleCount;
			profile.m_occlusionOffset = m_occlusionOffset;
			profile.m_allowOffScreen = m_allowOffScreen;
		}
	}
}
