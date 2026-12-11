using System;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

namespace ProceduralWorlds.HDRPTOD;

[Serializable]
public class RTAmbientOcclusionQuality
{
	public string m_qualityName;

	public float m_maxRayLength = 10f;

	public int m_sampleCount = 2;

	public bool m_fullResolution = true;

	public bool m_denoise = true;

	[Range(0.001f, 1f)]
	public float m_denoiseRadius = 0.66f;

	public bool m_occluderMotionRejection = true;

	public bool m_receiverMotionRejection = true;

	public void Apply(AmbientOcclusion ao)
	{
		if (ao != null)
		{
			ao.quality.value = 3;
			ao.rayLength = m_maxRayLength;
			ao.sampleCount = m_sampleCount;
			ao.fullResolution = m_fullResolution;
			ao.denoise = m_denoise;
			ao.denoiserRadius = m_denoiseRadius;
			ao.occluderMotionRejection.value = m_occluderMotionRejection;
			ao.receiverMotionRejection.value = m_receiverMotionRejection;
		}
	}
}
