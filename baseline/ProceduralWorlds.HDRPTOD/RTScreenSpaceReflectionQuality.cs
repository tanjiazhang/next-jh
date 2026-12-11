using System;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

namespace ProceduralWorlds.HDRPTOD;

[Serializable]
public class RTScreenSpaceReflectionQuality
{
	public string m_qualityName;

	public RayCastingMode m_tracingMode = RayCastingMode.Mixed;

	[Range(0f, 7f)]
	public int m_textureLODBias = 7;

	public RayTracingFallbackHierachy m_rayMiss = RayTracingFallbackHierachy.ReflectionProbesAndSky;

	public RayTracingFallbackHierachy m_lastBounce = RayTracingFallbackHierachy.ReflectionProbesAndSky;

	[Range(0f, 1f)]
	public float m_minimumSmoothness = 0.2f;

	[Range(0f, 1f)]
	public float m_smoothnessFadeStart;

	public float m_maxRayLength = 50f;

	public float m_clampValue = 10f;

	public bool m_fullResolution;

	public int m_maxRaySteps = 64;

	public bool m_denoise = true;

	public int m_denoiseRadius = 16;

	public bool m_affectsSmoothSurfaces;

	public RayTracingMode m_rayTracingMode = RayTracingMode.Performance;

	public int m_sampleCount = 1;

	public int m_bounceCount = 1;

	public void Apply(ScreenSpaceReflection ssr, bool isRayTracing = false)
	{
		if (ssr != null)
		{
			ssr.quality.value = 3;
			ssr.tracing.value = ((!isRayTracing) ? RayCastingMode.RayMarching : m_tracingMode);
			ssr.textureLodBias.value = m_textureLODBias;
			ssr.rayMiss.value = m_rayMiss;
			ssr.lastBounceFallbackHierarchy.value = m_lastBounce;
			ssr.minSmoothness = m_minimumSmoothness;
			ssr.smoothnessFadeStart = Mathf.Clamp(m_smoothnessFadeStart, ssr.minSmoothness + 0.05f, 1f);
			ssr.rayLength = m_maxRayLength;
			ssr.clampValue = m_clampValue;
			ssr.fullResolution = m_fullResolution;
			ssr.rayMaxIterationsRT = m_maxRaySteps;
			ssr.denoise = m_denoise;
			ssr.denoiserRadius = m_denoiseRadius;
			ssr.affectSmoothSurfaces = m_affectsSmoothSurfaces;
			ssr.mode.value = m_rayTracingMode;
			ssr.sampleCount.value = m_sampleCount;
			ssr.bounceCount.value = m_bounceCount;
		}
	}
}
