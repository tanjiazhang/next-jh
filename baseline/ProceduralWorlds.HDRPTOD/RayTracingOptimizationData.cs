using System;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace ProceduralWorlds.HDRPTOD;

[Serializable]
public class RayTracingOptimizationData
{
	public bool m_ignoreIfAnimatorFound = true;

	public bool m_setStaticShadowCasting = true;

	public bool m_setObjectLayer;

	public bool m_overrideStatic = true;

	public LayerMask m_rayTracedLayer = -1;

	public string m_nonRayTracedLayer = "RTX Ignore";

	public float m_nonRayTracedObjectScale = 1f;

	public RayTracingMode m_staticRayTracingMode = RayTracingMode.Static;

	public RayTracingMode m_dynamicRayTracingMode = RayTracingMode.DynamicTransform;

	public LightProbeUsage m_lightProbes = LightProbeUsage.BlendProbes;

	public MotionVectorGenerationMode m_motionVectors;

	public bool m_dynamicOcclusion = true;

	public RayTracingOptimizationData(bool defaults)
	{
		if (defaults)
		{
			m_ignoreIfAnimatorFound = true;
			m_setStaticShadowCasting = true;
			m_setObjectLayer = true;
			m_overrideStatic = true;
			m_rayTracedLayer = -1;
			m_nonRayTracedLayer = "RTX Ignore";
			m_nonRayTracedObjectScale = 1.5f;
			m_staticRayTracingMode = RayTracingMode.Static;
			m_dynamicRayTracingMode = RayTracingMode.DynamicTransform;
			m_lightProbes = LightProbeUsage.BlendProbes;
			m_motionVectors = MotionVectorGenerationMode.Camera;
			m_dynamicOcclusion = true;
		}
	}

	public void ProcessMesh(MeshRenderer renderer)
	{
		if (renderer != null)
		{
			Vector3 size = renderer.bounds.size;
			float num = size.x;
			if (size.y > num)
			{
				num = size.y;
			}
			else if (size.z > num)
			{
				num = size.z;
			}
			renderer.lightProbeUsage = m_lightProbes;
			renderer.allowOcclusionWhenDynamic = m_dynamicOcclusion;
			bool isStatic = renderer.gameObject.isStatic;
			renderer.rayTracingMode = (isStatic ? m_staticRayTracingMode : m_dynamicRayTracingMode);
			if (m_overrideStatic || isStatic)
			{
				renderer.rayTracingMode = m_staticRayTracingMode;
				renderer.motionVectorGenerationMode = MotionVectorGenerationMode.Camera;
			}
			else
			{
				renderer.motionVectorGenerationMode = m_motionVectors;
			}
			bool flag = num < m_nonRayTracedObjectScale;
			if (m_setObjectLayer && flag)
			{
				renderer.gameObject.layer = LayerMask.NameToLayer(m_nonRayTracedLayer);
			}
			if (flag)
			{
				renderer.rayTracingMode = RayTracingMode.Off;
			}
			if (m_setStaticShadowCasting)
			{
				renderer.staticShadowCaster = isStatic;
			}
		}
	}
}
