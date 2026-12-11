using System;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

namespace ProceduralWorlds.HDRPTOD;

[Serializable]
public class RTScreenSpaceGlobalIlluminationQuality
{
	public string m_qualityName;

	public RayCastingMode m_tracingMode = RayCastingMode.Mixed;

	[Range(0f, 7f)]
	public int m_textureLODBias = 7;

	public RayMarchingFallbackHierarchy m_rayMiss = RayMarchingFallbackHierarchy.ReflectionProbesAndSky;

	public RayMarchingFallbackHierarchy m_lastBounce = RayMarchingFallbackHierarchy.ReflectionProbesAndSky;

	public float m_maxRayLength = 50f;

	[Range(0.001f, 10f)]
	public float m_clampValue = 10f;

	public bool m_fullResolution;

	public int m_maxRaySteps = 48;

	public bool m_denoise = true;

	public bool m_halfResDenoise;

	[Range(0.001f, 1f)]
	public float m_denoiseRadius = 0.66f;

	public bool m_secondDenoiserPass = true;

	public bool m_motionRejection = true;

	public RayTracingMode m_rayTracingMode = RayTracingMode.Performance;

	public int m_sampleCount = 1;

	public int m_bounceCount = 1;

	public void Apply(GlobalIllumination gi, bool isRayTracing = false)
	{
		if (gi != null)
		{
			gi.quality.value = 3;
			gi.tracing.value = ((!isRayTracing) ? RayCastingMode.RayMarching : m_tracingMode);
			gi.textureLodBias.value = m_textureLODBias;
			gi.rayMiss.value = m_rayMiss;
			gi.lastBounceFallbackHierarchy.value = m_lastBounce;
			gi.rayLength = m_maxRayLength;
			gi.clampValue = m_clampValue;
			gi.fullResolution = m_fullResolution;
			gi.maxRaySteps = m_maxRaySteps;
			gi.maxMixedRaySteps = m_maxRaySteps;
			gi.denoise = m_denoise;
			gi.halfResolutionDenoiser = m_halfResDenoise;
			gi.halfResolutionDenoiserSS = m_secondDenoiserPass;
			gi.denoiserRadius = m_denoiseRadius;
			gi.denoiserRadiusSS = m_denoiseRadius;
			gi.denoiseSS = m_secondDenoiserPass;
			gi.receiverMotionRejection.value = m_motionRejection;
			gi.mode.value = m_rayTracingMode;
			gi.sampleCount.value = m_sampleCount;
			gi.bounceCount.value = m_bounceCount;
		}
	}
}
