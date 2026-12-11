using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

namespace ProceduralWorlds.HDRPTOD;

public class HDRPTimeOfDayRayTracingUtils
{
	public static void ApplyRayTracingSettings(HDRPTimeOfDayComponents components, RayTraceSettings settings, HDRPTimeOfDay timeOfDay, RayCastingMode rtxMode = RayCastingMode.Mixed)
	{
		IsRayTracingSetup();
	}

	public static void CheckRayTracingQualityExists(HDRPTimeOfDay timeOfDay)
	{
		if (timeOfDay != null && timeOfDay.TimeOfDayProfile != null)
		{
			if (timeOfDay.TimeOfDayProfile.RayTracingSettings.RTGlobalQualitySettings.RTSSGIQuality.Count <= 0)
			{
				List<RTScreenSpaceGlobalIlluminationQuality> collection = new List<RTScreenSpaceGlobalIlluminationQuality>
				{
					new RTScreenSpaceGlobalIlluminationQuality
					{
						m_qualityName = "Low",
						m_tracingMode = RayCastingMode.Mixed,
						m_textureLODBias = 7,
						m_rayMiss = RayMarchingFallbackHierarchy.ReflectionProbesAndSky,
						m_lastBounce = RayMarchingFallbackHierarchy.ReflectionProbesAndSky,
						m_maxRayLength = 100f,
						m_clampValue = 10f,
						m_fullResolution = false,
						m_maxRaySteps = 32,
						m_denoise = true,
						m_halfResDenoise = true,
						m_denoiseRadius = 0.66f,
						m_secondDenoiserPass = true,
						m_motionRejection = true
					},
					new RTScreenSpaceGlobalIlluminationQuality
					{
						m_qualityName = "Medium",
						m_tracingMode = RayCastingMode.Mixed,
						m_textureLODBias = 7,
						m_rayMiss = RayMarchingFallbackHierarchy.ReflectionProbesAndSky,
						m_lastBounce = RayMarchingFallbackHierarchy.ReflectionProbesAndSky,
						m_maxRayLength = 200f,
						m_clampValue = 10f,
						m_fullResolution = false,
						m_maxRaySteps = 64,
						m_denoise = true,
						m_halfResDenoise = false,
						m_denoiseRadius = 0.66f,
						m_secondDenoiserPass = true,
						m_motionRejection = true
					},
					new RTScreenSpaceGlobalIlluminationQuality
					{
						m_qualityName = "High",
						m_tracingMode = RayCastingMode.Mixed,
						m_textureLODBias = 7,
						m_rayMiss = RayMarchingFallbackHierarchy.ReflectionProbesAndSky,
						m_lastBounce = RayMarchingFallbackHierarchy.ReflectionProbesAndSky,
						m_maxRayLength = 500f,
						m_clampValue = 10f,
						m_fullResolution = true,
						m_maxRaySteps = 128,
						m_denoise = true,
						m_halfResDenoise = false,
						m_denoiseRadius = 0.4f,
						m_secondDenoiserPass = true,
						m_motionRejection = true
					}
				};
				timeOfDay.TimeOfDayProfile.RayTracingSettings.RTGlobalQualitySettings.RTSSGIQuality.AddRange(collection);
			}
			if (timeOfDay.TimeOfDayProfile.RayTracingSettings.RTGlobalQualitySettings.RTSSRQuality.Count <= 0)
			{
				List<RTScreenSpaceReflectionQuality> collection2 = new List<RTScreenSpaceReflectionQuality>
				{
					new RTScreenSpaceReflectionQuality
					{
						m_qualityName = "Low",
						m_tracingMode = RayCastingMode.Mixed,
						m_textureLODBias = 7,
						m_rayMiss = RayTracingFallbackHierachy.ReflectionProbesAndSky,
						m_lastBounce = RayTracingFallbackHierachy.ReflectionProbesAndSky,
						m_minimumSmoothness = 0.25f,
						m_smoothnessFadeStart = 0f,
						m_maxRayLength = 50f,
						m_clampValue = 1.2f,
						m_fullResolution = false,
						m_maxRaySteps = 32,
						m_denoise = true,
						m_denoiseRadius = 16,
						m_affectsSmoothSurfaces = false
					},
					new RTScreenSpaceReflectionQuality
					{
						m_qualityName = "Medium",
						m_tracingMode = RayCastingMode.Mixed,
						m_textureLODBias = 3,
						m_rayMiss = RayTracingFallbackHierachy.ReflectionProbesAndSky,
						m_lastBounce = RayTracingFallbackHierachy.ReflectionProbesAndSky,
						m_minimumSmoothness = 0.2f,
						m_smoothnessFadeStart = 0f,
						m_maxRayLength = 150f,
						m_clampValue = 1.2f,
						m_fullResolution = false,
						m_maxRaySteps = 64,
						m_denoise = true,
						m_denoiseRadius = 16,
						m_affectsSmoothSurfaces = false
					},
					new RTScreenSpaceReflectionQuality
					{
						m_qualityName = "High",
						m_tracingMode = RayCastingMode.Mixed,
						m_textureLODBias = 0,
						m_rayMiss = RayTracingFallbackHierachy.ReflectionProbesAndSky,
						m_lastBounce = RayTracingFallbackHierachy.ReflectionProbesAndSky,
						m_minimumSmoothness = 0.2f,
						m_smoothnessFadeStart = 0f,
						m_maxRayLength = 300f,
						m_clampValue = 1.2f,
						m_fullResolution = true,
						m_maxRaySteps = 64,
						m_denoise = true,
						m_denoiseRadius = 16,
						m_affectsSmoothSurfaces = false
					}
				};
				timeOfDay.TimeOfDayProfile.RayTracingSettings.RTGlobalQualitySettings.RTSSRQuality.AddRange(collection2);
			}
			if (timeOfDay.TimeOfDayProfile.RayTracingSettings.RTGlobalQualitySettings.RTAOQuality.Count <= 0)
			{
				List<RTAmbientOcclusionQuality> collection3 = new List<RTAmbientOcclusionQuality>
				{
					new RTAmbientOcclusionQuality
					{
						m_qualityName = "Low",
						m_maxRayLength = 4f,
						m_sampleCount = 2,
						m_fullResolution = false,
						m_denoise = true,
						m_denoiseRadius = 0.66f,
						m_occluderMotionRejection = true,
						m_receiverMotionRejection = true
					},
					new RTAmbientOcclusionQuality
					{
						m_qualityName = "Medium",
						m_maxRayLength = 10f,
						m_sampleCount = 4,
						m_fullResolution = false,
						m_denoise = true,
						m_denoiseRadius = 0.66f,
						m_occluderMotionRejection = true,
						m_receiverMotionRejection = true
					},
					new RTAmbientOcclusionQuality
					{
						m_qualityName = "High",
						m_maxRayLength = 20f,
						m_sampleCount = 8,
						m_fullResolution = true,
						m_denoise = true,
						m_denoiseRadius = 0.66f,
						m_occluderMotionRejection = true,
						m_receiverMotionRejection = true
					}
				};
				timeOfDay.TimeOfDayProfile.RayTracingSettings.RTGlobalQualitySettings.RTAOQuality.AddRange(collection3);
			}
		}
	}

	public static void ApplyOverrideRayTracingQuality(HDRPTimeOfDayComponents components, RayTraceSettings settings)
	{
		IsRayTracingSetup();
	}

	private static void SetRayTracedShadowsQuality(HDRPTimeOfDayComponents components, GeneralQuality quality)
	{
		switch (quality)
		{
		case GeneralQuality.Low:
			components.m_moonLightData.numRayTracingSamples = 4;
			components.m_moonLightData.filterSizeTraced = 8;
			components.m_sunLightData.numRayTracingSamples = 4;
			components.m_sunLightData.filterSizeTraced = 8;
			break;
		case GeneralQuality.Medium:
			components.m_moonLightData.numRayTracingSamples = 8;
			components.m_moonLightData.filterSizeTraced = 16;
			components.m_sunLightData.numRayTracingSamples = 8;
			components.m_sunLightData.filterSizeTraced = 16;
			break;
		case GeneralQuality.High:
			components.m_moonLightData.numRayTracingSamples = 16;
			components.m_moonLightData.filterSizeTraced = 32;
			components.m_sunLightData.numRayTracingSamples = 16;
			components.m_sunLightData.filterSizeTraced = 32;
			break;
		}
	}

	public static void OptimizeMeshesForRayTracing(RayTracingOptimizationData rtxData, MeshRenderer[] meshRenderers)
	{
		if (rtxData == null)
		{
			return;
		}
		if (meshRenderers.Length < 1)
		{
			meshRenderers = Object.FindObjectsOfType<MeshRenderer>();
		}
		if (meshRenderers.Length == 0)
		{
			return;
		}
		for (int i = 0; i < meshRenderers.Length; i++)
		{
			if (!rtxData.m_ignoreIfAnimatorFound || (!meshRenderers[i].GetComponent<Animator>() && !meshRenderers[i].GetComponent<Animation>()))
			{
				rtxData.ProcessMesh(meshRenderers[i]);
			}
		}
	}

	private static bool IsRayTracingSetup()
	{
		if (HDRPTimeOfDay.Instance != null)
		{
			return HDRPTimeOfDay.Instance.IsRayTracingSetup();
		}
		return false;
	}
}
