using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace ProceduralWorlds.HDRPTOD;

[Serializable]
public class OverrideVolumeSettings
{
	public bool m_drawGimzo = true;

	public bool m_drawGizmoSelectedOnly = true;

	public bool m_volumeActiveInWeather;

	public bool m_addOverrideVolumeType = true;

	public bool m_removeFromController = true;

	public OverrideTODType m_volumeType;

	public Color m_gizmoColor = new Color(1f, 0f, 0f, 0.25f);

	public float m_blendTime = 3f;

	public ClampedFloatParameter m_sunVolumetric = new ClampedFloatParameter(1f, 0f, 16f);

	public ClampedFloatParameter m_sunVolumetricDimmer = new ClampedFloatParameter(1f, 0f, 1f);

	public ClampedFloatParameter m_exposure = new ClampedFloatParameter(0f, -10f, 10f);

	public ClampedFloatParameter m_ambientIntensity = new ClampedFloatParameter(1f, 0f, 4f);

	public ClampedFloatParameter m_ambientReflectionIntensity = new ClampedFloatParameter(1f, 0f, 4f);

	public ClampedFloatParameter m_shadowDistanceMultiplier = new ClampedFloatParameter(1f, 0.005f, 5f);

	public bool IsAnyOverrideEnabled()
	{
		if (m_sunVolumetric.overrideState)
		{
			return true;
		}
		if (m_sunVolumetricDimmer.overrideState)
		{
			return true;
		}
		if (m_exposure.overrideState)
		{
			return true;
		}
		if (m_ambientIntensity.overrideState)
		{
			return true;
		}
		if (m_ambientReflectionIntensity.overrideState)
		{
			return true;
		}
		if (m_shadowDistanceMultiplier.overrideState)
		{
			return true;
		}
		return false;
	}
}
