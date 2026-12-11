using System;
using System.Collections.Generic;

namespace ProceduralWorlds.HDRPTOD;

[Serializable]
public class RTGlobalQualitySettings
{
	public RayTracingOverallQuality CurrentQuality;

	public bool UseRTAdditionalLightOptimization = true;

	public bool SortClosesLightSources = true;

	public int MaxRTAdditionalLightSources = 2;

	public float MaxRenderDistanceCheck = 300f;

	public List<RTScreenSpaceGlobalIlluminationQuality> RTSSGIQuality = new List<RTScreenSpaceGlobalIlluminationQuality>();

	public List<RTScreenSpaceReflectionQuality> RTSSRQuality = new List<RTScreenSpaceReflectionQuality>();

	public List<RTAmbientOcclusionQuality> RTAOQuality = new List<RTAmbientOcclusionQuality>();
}
