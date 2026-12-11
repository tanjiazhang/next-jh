using System;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace ProceduralWorlds.HDRPTOD;

[Serializable]
public class HDRPTimeOfDayComponents
{
	public GameObject m_componentsObject;

	public GameObject m_sunRotationObject;

	public GameObject m_moonRotationObject;

	public Light m_sunLight;

	public HDAdditionalLightData m_sunLightData;

	public Light m_moonLight;

	public HDAdditionalLightData m_moonLightData;

	public Volume m_timeOfDayVolume;

	public VolumeProfile m_timeOfDayVolumeProfile;

	public HDRPTimeOfDayReflectionProbeManager m_reflectionProbeManager;

	public WindZone m_windZone;

	public LocalVolumetricFog m_localVolumetricFog;

	public HDRPTimeOfDayVolumeComponenets m_timeOfDayVolumeComponenets = new HDRPTimeOfDayVolumeComponenets();

	public Volume m_timeOfDayPostFXVolume;

	public VolumeProfile m_timeOfDayPostFXVolumeProfile;

	public ColorAdjustments m_colorAdjustments;

	public WhiteBalance m_whiteBalance;

	public UnityEngine.Rendering.HighDefinition.Bloom m_bloom;

	public SplitToning m_splitToning;

	public Vignette m_vignette;

	public AmbientOcclusion m_ambientOcclusion;

	public UnityEngine.Rendering.HighDefinition.DepthOfField m_depthOfField;

	public LensFlareComponentSRP m_sunLensFlare;

	public LensFlareComponentSRP m_moonLensFlare;

	public Camera m_camera;

	public HDAdditionalCameraData m_cameraData;

	public List<CinemachineVirtualCamera> m_cinemachineVirtualCameras = new List<CinemachineVirtualCamera>();

	public Volume m_weatherBlendVolume;

	public VolumeProfile m_weatherBlendProfile;

	public Volume m_rayTracingVolume;

	public bool Validated(out string failedObject)
	{
		failedObject = "Unknown";
		if (m_camera == null)
		{
			failedObject = "m_camera";
			return false;
		}
		if (m_cameraData == null)
		{
			failedObject = "m_cameraData";
			return false;
		}
		if (m_windZone == null)
		{
			failedObject = "m_windZone";
			return false;
		}
		if (m_reflectionProbeManager == null)
		{
			failedObject = "m_reflectionProbeManager";
			return false;
		}
		if (m_sunRotationObject == null)
		{
			failedObject = "m_sunRotationObject";
			return false;
		}
		if (m_moonRotationObject == null)
		{
			failedObject = "m_moonRotationObject";
			return false;
		}
		if (m_sunLight == null)
		{
			failedObject = "m_sunLight";
			return false;
		}
		if (m_sunLightData == null)
		{
			failedObject = "m_sunLightData";
			return false;
		}
		if (m_moonLight == null)
		{
			failedObject = "m_moonLight";
			return false;
		}
		if (m_moonLightData == null)
		{
			failedObject = "m_moonLightData";
			return false;
		}
		if (m_localVolumetricFog == null)
		{
			failedObject = "m_localVolumetricFog";
			return false;
		}
		if (m_timeOfDayVolume == null)
		{
			failedObject = "m_timeOfDayVolume";
			return false;
		}
		if (m_timeOfDayVolumeProfile == null)
		{
			failedObject = "m_timeOfDayVolumeProfile";
			return false;
		}
		if (!m_timeOfDayVolumeComponenets.Validated(out failedObject))
		{
			return false;
		}
		if (m_timeOfDayPostFXVolume == null)
		{
			failedObject = "m_timeOfDayPostFXVolume";
			return false;
		}
		if (m_timeOfDayPostFXVolumeProfile == null)
		{
			failedObject = "m_timeOfDayPostFXVolumeProfile";
			return false;
		}
		if (m_colorAdjustments == null)
		{
			failedObject = "m_colorAdjustments";
			return false;
		}
		if (m_whiteBalance == null)
		{
			failedObject = "m_whiteBalance";
			return false;
		}
		if (m_bloom == null)
		{
			failedObject = "m_bloom";
			return false;
		}
		if (m_splitToning == null)
		{
			failedObject = "m_splitToning";
			return false;
		}
		if (m_vignette == null)
		{
			failedObject = "m_vignette";
			return false;
		}
		if (m_ambientOcclusion == null)
		{
			failedObject = "m_ambientOcclusion";
			return false;
		}
		if (m_depthOfField == null)
		{
			failedObject = "m_depthOfField";
			return false;
		}
		if (m_sunLensFlare == null)
		{
			failedObject = "m_sunLensFlare";
			return false;
		}
		if (m_moonLensFlare == null)
		{
			failedObject = "m_moonLensFlare";
			return false;
		}
		if (m_weatherBlendVolume == null)
		{
			failedObject = "m_weatherBlendVolume";
			return false;
		}
		failedObject = null;
		return true;
	}

	public void SetSunMoonState(bool isDay)
	{
		if (isDay)
		{
			m_sunLightData.affectOnlyRenderSky = false;
			m_sunLightData.EnableShadows(enabled: true);
			m_moonLightData.affectOnlyRenderSky = true;
			m_moonLightData.EnableShadows(enabled: false);
		}
		else
		{
			m_sunLightData.affectOnlyRenderSky = true;
			m_sunLightData.EnableShadows(enabled: false);
			m_moonLightData.affectOnlyRenderSky = false;
			m_moonLightData.EnableShadows(enabled: true);
		}
	}
}
