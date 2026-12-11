using System;

namespace ProceduralWorlds.HDRPTOD;

[Serializable]
public class RayTraceSettings
{
	public bool m_rayTraceSettings;

	public bool m_renderInEditMode;

	public bool m_rayTraceSSGI;

	public GeneralQuality m_ssgiQuality = GeneralQuality.High;

	public float m_ssgiAmbientAmount = 0.75f;

	public bool m_rayTraceSSR = true;

	public GeneralQuality m_ssrQuality = GeneralQuality.High;

	public float m_ssrAmbientAmount = 0.75f;

	public bool m_rayTraceAmbientOcclusion;

	public GeneralQuality m_aoQuality = GeneralQuality.High;

	public bool m_recursiveRendering = true;

	public bool m_rayTraceSubSurfaceScattering;

	public int m_subSurfaceScatteringSampleCount = 2;

	public bool m_overrideQuality;

	public bool m_rayTraceShadows;

	public bool m_rayTraceContactShadows = true;

	public bool m_colorShadows = true;

	public bool m_denoiseShadows = true;

	public GeneralQuality m_shadowsQuality;

	public GeneralQuality m_overrideQualityValue;

	public RTGlobalQualitySettings RTGlobalQualitySettings = new RTGlobalQualitySettings();

	public bool IsRTActive()
	{
		if (!m_rayTraceSSGI)
		{
			return m_rayTraceAmbientOcclusion;
		}
		return true;
	}
}
