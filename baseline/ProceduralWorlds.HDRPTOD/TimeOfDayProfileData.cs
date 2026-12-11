using System;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace ProceduralWorlds.HDRPTOD;

[Serializable]
public class TimeOfDayProfileData
{
	private float m_lastTimeOfDayValue = -1f;

	private TimeOfDayProfileData m_startingData;

	private bool m_hasBeenSetup;

	[Header("Duration")]
	public bool m_durationSettings;

	public float m_dayDuration = 300f;

	public float m_nightDuration = 120f;

	[Header("Sun")]
	public bool m_sunSettings;

	public bool m_enableSunShadows = true;

	public bool m_enableMoonShadows = true;

	public AnimationCurve m_sunRotation;

	public AnimationCurve m_sunIntensity;

	public AnimationCurve m_moonIntensity;

	public AnimationCurve m_sunIntensityMultiplier;

	public AnimationCurve m_sunTemperature;

	public Gradient m_sunColorFilter;

	public AnimationCurve m_moonRotation;

	public AnimationCurve m_moonTemperature;

	public Gradient m_moonColorFilter;

	public AnimationCurve m_sunVolumetrics;

	public AnimationCurve m_sunVolumetricShadowDimmer;

	public float m_globalLightMultiplier = 1f;

	[Header("Sky")]
	public bool m_skySettings;

	public float m_horizonOffset;

	public TimeOfDaySkyMode m_skyMode;

	public float m_skyboxExposure = 2.2f;

	public Color m_skyboxGroundColor = new Color(0.9609969f, 0.9024923f, 0.8708023f, 1f);

	public bool m_rotateStars = true;

	public AnimationCurve m_starIntensity;

	public AnimationCurve m_skyIntensity;

	public bool m_resetStarsRotationOnEnable = true;

	public Vector3 m_starsRotationSpeed = new Vector3(0.001f, 0.002f, 0.001f);

	[Header("Shadows")]
	public AnimationCurve m_shadowDistance;

	public AnimationCurve m_shadowTransmissionMultiplier;

	public int m_shadowCascadeCount = 4;

	public float m_shadowDistanceMultiplier = 1f;

	public float m_shadowDistanceMultiplierNight = 0.15f;

	public AnimationCurve m_sunShadowDimmer;

	public AnimationCurve m_moonShadowDimmer;

	public List<float> m_shadowCascadeFadeLength = new List<float>();

	[Header("Fog")]
	public bool m_fogSettings;

	public bool m_useFog = true;

	public bool m_enableVolumetricFog = true;

	public GeneralQuality m_fogQuality = GeneralQuality.Medium;

	public bool m_useDenoising = true;

	public GeneralQuality m_denoisingQuality = GeneralQuality.Medium;

	public Gradient m_fogColor;

	public AnimationCurve m_fogDistance;

	public AnimationCurve m_fogDensity;

	public AnimationCurve m_fogHeight;

	public AnimationCurve m_volumetricFogDistance;

	public bool m_useFogAnisotropyOverride = true;

	public AnimationCurve m_volumetricFogAnisotropy;

	public AnimationCurve m_volumetricFogSliceDistributionUniformity;

	public AnimationCurve m_localFogMultiplier;

	public float m_globalFogMultiplier = 1f;

	public float m_globalFogHeightMultiplier = 1f;

	public float m_globalFogDistanceMultiplier = 1f;

	public float m_localFogSize = 200f;

	[Header("Clouds")]
	public bool m_cloudSettings;

	public GlobalCloudType m_globalCloudType = GlobalCloudType.Volumetric;

	public bool m_useLocalClouds;

	public VolumetricClouds.CloudPresets m_cloudPresets = VolumetricClouds.CloudPresets.Custom;

	public AnimationCurve m_volumetricDensityMultiplier;

	public AnimationCurve m_volumetricDensityCurve;

	public AnimationCurve m_volumetricShapeFactor;

	public AnimationCurve m_volumetricShapeScale;

	public AnimationCurve m_volumetricErosionFactor;

	public AnimationCurve m_volumetricErosionScale;

	public VolumetricClouds.CloudErosionNoise m_erosionNoiseType;

	public AnimationCurve m_volumetricErosionCurve;

	public AnimationCurve m_volumetricAmbientOcclusionCurve;

	public AnimationCurve m_volumetricLowestCloudAltitude;

	public AnimationCurve m_volumetricCloudThickness;

	public AnimationCurve m_volumetricAmbientLightProbeDimmer;

	public AnimationCurve m_volumetricSunLightDimmer;

	public AnimationCurve m_volumetricErosionOcclusion;

	public Gradient m_volumetricScatteringTint;

	public AnimationCurve m_volumetricPowderEffectIntensity;

	public AnimationCurve m_volumetricMultiScattering;

	public bool m_volumetricCloudShadows = true;

	public VolumetricClouds.CloudShadowResolution m_volumetricCloudShadowResolution = VolumetricClouds.CloudShadowResolution.Medium256;

	public AnimationCurve m_volumetricCloudShadowOpacity;

	public float m_volumetricCloudHeightMultiplier = 1f;

	public CloudLayerType m_cloudLayers;

	public CloudResolution m_cloudResolution = CloudResolution.Resolution1024;

	public bool m_useCloudShadows;

	public AnimationCurve m_cloudOpacity;

	public Gradient m_cloudTintColor;

	public AnimationCurve m_cloudExposure;

	public AnimationCurve m_cloudWindDirection;

	public AnimationCurve m_cloudWindSpeed;

	public AnimationCurve m_cloudShadowOpacity;

	public bool m_cloudLighting = true;

	public Gradient m_cloudShadowColor;

	public CloudLayerChannelMode m_cloudLayerAChannel;

	public AnimationCurve m_cloudLayerAOpacityR;

	public AnimationCurve m_cloudLayerAOpacityG;

	public AnimationCurve m_cloudLayerAOpacityB;

	public AnimationCurve m_cloudLayerAOpacityA;

	public CloudLayerChannelMode m_cloudLayerBChannel = CloudLayerChannelMode.B;

	public AnimationCurve m_cloudLayerBOpacityR;

	public AnimationCurve m_cloudLayerBOpacityG;

	public AnimationCurve m_cloudLayerBOpacityB;

	public AnimationCurve m_cloudLayerBOpacityA;

	[Header("Advanced Lighting")]
	public bool m_advancedLightingSettings;

	public bool m_useSSGI;

	public bool m_ambientSSGICompensation;

	public bool m_reflectionAmbientSSGICompensation = true;

	public float m_ambientCompensationExposure = 2f;

	public float m_ambientCompensationAmount = 2.5f;

	public CompensationMode m_compensationMode = CompensationMode.DayOnly;

	public CompensationMode m_compensationModeAmbient = CompensationMode.DayOnly;

	public GeneralQuality m_ssgiQuality;

	public SSGIRenderMode m_ssgiRenderMode = SSGIRenderMode.Exterior;

	public bool m_useSSR;

	public GeneralQuality m_ssrQuality = GeneralQuality.Medium;

	public bool m_useSSS = true;

	public bool m_useContactShadows = true;

	public AnimationCurve m_contactShadowsDistance;

	public AnimationCurve m_contactShadowsOpacity;

	public bool m_useMicroShadows;

	public AnimationCurve m_microShadowOpacity;

	public TimeOfDayExposureMode m_exposureMode;

	public AnimationCurve m_generalExposure;

	public TimeOfDayAutomaticExposureSettings m_autoExposureSettings = new TimeOfDayAutomaticExposureSettings();

	public TimeOfDayPhysicalExposureSettings m_physicalExposureSettings = new TimeOfDayPhysicalExposureSettings();

	public bool m_useNonSSGIAmbientCorrection = true;

	public float m_ambientIntensityMultiplier = 1f;

	public AnimationCurve m_ambientIntensity;

	public AnimationCurve m_ambientReflectionIntensity;

	public AnimationCurve m_planarReflectionIntensity;

	public AnimationCurve m_nightIntensity;

	public TimeOfDayLensFlareProfile m_sunLensFlareProfile;

	public TimeOfDayLensFlareProfile m_moonLensFlareProfile;

	public const float m_nonSSGIAmbientIntensityDivider = 0.4f;

	public bool ReturnFromWeather(HDRPTimeOfDayComponents components, bool isDay, bool overrideLightSource, float time, float duration)
	{
		if (!m_hasBeenSetup)
		{
			Debug.LogError(" Weather was not setup with the starting values please call SetupStartingSettings() before calling Apply weather");
			return false;
		}
		if (duration >= 1f)
		{
			return true;
		}
		HDAdditionalLightData hDAdditionalLightData = (isDay ? components.m_sunLightData : components.m_moonLightData);
		if (ValidateSun())
		{
			if (!overrideLightSource)
			{
				if (isDay)
				{
					hDAdditionalLightData.SetIntensity(LerpFloat(m_startingData.m_sunIntensity.Evaluate(m_lastTimeOfDayValue), m_sunIntensity.Evaluate(time) * m_globalLightMultiplier, duration));
					hDAdditionalLightData.SetColor(LerpColor(m_startingData.m_sunColorFilter.Evaluate(m_lastTimeOfDayValue), m_sunColorFilter.Evaluate(time), duration), LerpFloat(m_startingData.m_sunTemperature.Evaluate(m_lastTimeOfDayValue), m_sunTemperature.Evaluate(time), duration));
				}
				else
				{
					hDAdditionalLightData.SetIntensity(LerpFloat(m_startingData.m_moonIntensity.Evaluate(m_lastTimeOfDayValue), m_moonIntensity.Evaluate(time) * m_globalLightMultiplier, duration));
					hDAdditionalLightData.SetColor(LerpColor(m_startingData.m_moonColorFilter.Evaluate(m_lastTimeOfDayValue), m_moonColorFilter.Evaluate(time), duration), LerpFloat(m_startingData.m_moonTemperature.Evaluate(m_lastTimeOfDayValue), m_moonTemperature.Evaluate(time), duration));
				}
			}
			hDAdditionalLightData.volumetricDimmer = LerpFloat(m_startingData.m_sunVolumetrics.Evaluate(m_lastTimeOfDayValue), m_sunVolumetrics.Evaluate(time), duration);
			hDAdditionalLightData.volumetricShadowDimmer = LerpFloat(m_startingData.m_sunVolumetricShadowDimmer.Evaluate(m_lastTimeOfDayValue), m_sunVolumetricShadowDimmer.Evaluate(time), duration);
			hDAdditionalLightData.lightDimmer = LerpFloat(m_startingData.m_sunIntensityMultiplier.Evaluate(m_lastTimeOfDayValue), m_sunIntensityMultiplier.Evaluate(time), duration);
		}
		if (ValidateAdvancedLighting())
		{
			ApplyExposure(components, isDay, time, duration, HDRPTimeOfDay.Instance.GetCurrentOverrideData(), isReturningWeather: true);
			if (m_useSSGI)
			{
				components.m_timeOfDayVolumeComponenets.m_indirectLightingController.indirectDiffuseLightingMultiplier.value = LerpFloat(m_startingData.m_ambientIntensity.Evaluate(m_lastTimeOfDayValue), m_ambientIntensity.Evaluate(time) * m_ambientIntensityMultiplier, duration);
			}
			else
			{
				components.m_timeOfDayVolumeComponenets.m_indirectLightingController.indirectDiffuseLightingMultiplier.value = LerpFloat(m_startingData.m_ambientIntensity.Evaluate(m_lastTimeOfDayValue), m_ambientIntensity.Evaluate(time) * (m_ambientIntensityMultiplier / 0.4f), duration);
			}
			components.m_timeOfDayVolumeComponenets.m_indirectLightingController.reflectionLightingMultiplier.value = LerpFloat(m_startingData.m_ambientReflectionIntensity.Evaluate(m_lastTimeOfDayValue), m_ambientReflectionIntensity.Evaluate(time), duration);
			components.m_timeOfDayVolumeComponenets.m_indirectLightingController.reflectionProbeIntensityMultiplier.value = LerpFloat(m_startingData.m_planarReflectionIntensity.Evaluate(m_lastTimeOfDayValue), m_planarReflectionIntensity.Evaluate(time), duration);
		}
		ValidateFog();
		if (ValidateShadows())
		{
			components.m_timeOfDayVolumeComponenets.m_shadows.maxShadowDistance.value = LerpFloat(m_startingData.m_shadowDistance.Evaluate(m_lastTimeOfDayValue) * m_startingData.m_shadowDistanceMultiplier, m_shadowDistance.Evaluate(time) * m_shadowDistanceMultiplier, duration);
			components.m_timeOfDayVolumeComponenets.m_shadows.directionalTransmissionMultiplier.value = LerpFloat(m_startingData.m_shadowTransmissionMultiplier.Evaluate(m_lastTimeOfDayValue), m_shadowTransmissionMultiplier.Evaluate(time), duration);
		}
		if (ValidateClouds())
		{
			components.m_timeOfDayVolumeComponenets.m_volumetricClouds.cloudPreset.value = m_cloudPresets;
			components.m_timeOfDayVolumeComponenets.m_volumetricClouds.densityMultiplier.value = LerpFloat(m_startingData.m_volumetricDensityMultiplier.Evaluate(m_lastTimeOfDayValue), m_volumetricDensityMultiplier.Evaluate(time), duration);
			components.m_timeOfDayVolumeComponenets.m_volumetricClouds.shapeFactor.value = LerpFloat(m_startingData.m_volumetricShapeFactor.Evaluate(m_lastTimeOfDayValue), m_volumetricShapeFactor.Evaluate(time), duration);
			components.m_timeOfDayVolumeComponenets.m_volumetricClouds.shapeScale.value = LerpFloat(m_startingData.m_volumetricShapeScale.Evaluate(m_lastTimeOfDayValue), m_volumetricShapeScale.Evaluate(time), duration);
			components.m_timeOfDayVolumeComponenets.m_volumetricClouds.erosionFactor.value = LerpFloat(m_startingData.m_volumetricErosionFactor.Evaluate(m_lastTimeOfDayValue), m_volumetricErosionFactor.Evaluate(time), duration);
			components.m_timeOfDayVolumeComponenets.m_volumetricClouds.erosionScale.value = LerpFloat(m_startingData.m_volumetricErosionScale.Evaluate(m_lastTimeOfDayValue), m_volumetricErosionScale.Evaluate(time), duration);
			components.m_timeOfDayVolumeComponenets.m_volumetricClouds.customDensityCurve.value = m_volumetricDensityCurve;
			components.m_timeOfDayVolumeComponenets.m_volumetricClouds.lowestCloudAltitude.value = LerpFloat(m_startingData.m_volumetricLowestCloudAltitude.Evaluate(m_lastTimeOfDayValue), m_volumetricLowestCloudAltitude.Evaluate(time) * m_volumetricCloudHeightMultiplier, duration);
			components.m_timeOfDayVolumeComponenets.m_volumetricClouds.cloudThickness.value = LerpFloat(m_startingData.m_volumetricCloudThickness.Evaluate(m_lastTimeOfDayValue), m_volumetricCloudThickness.Evaluate(time), duration);
			components.m_timeOfDayVolumeComponenets.m_volumetricClouds.ambientLightProbeDimmer.value = LerpFloat(m_startingData.m_volumetricAmbientLightProbeDimmer.Evaluate(m_lastTimeOfDayValue), m_volumetricAmbientLightProbeDimmer.Evaluate(time), duration);
			components.m_timeOfDayVolumeComponenets.m_volumetricClouds.sunLightDimmer.value = LerpFloat(m_startingData.m_volumetricSunLightDimmer.Evaluate(m_lastTimeOfDayValue), m_volumetricSunLightDimmer.Evaluate(time), duration);
			components.m_timeOfDayVolumeComponenets.m_volumetricClouds.erosionOcclusion.value = LerpFloat(m_startingData.m_volumetricErosionOcclusion.Evaluate(m_lastTimeOfDayValue), m_volumetricErosionOcclusion.Evaluate(time), duration);
			components.m_timeOfDayVolumeComponenets.m_volumetricClouds.scatteringTint.value = LerpColor(m_startingData.m_volumetricScatteringTint.Evaluate(m_lastTimeOfDayValue), m_volumetricScatteringTint.Evaluate(time), duration);
			components.m_timeOfDayVolumeComponenets.m_volumetricClouds.powderEffectIntensity.value = LerpFloat(m_startingData.m_volumetricPowderEffectIntensity.Evaluate(m_lastTimeOfDayValue), m_volumetricPowderEffectIntensity.Evaluate(time), duration);
			components.m_timeOfDayVolumeComponenets.m_volumetricClouds.multiScattering.value = LerpFloat(m_startingData.m_volumetricMultiScattering.Evaluate(m_lastTimeOfDayValue), m_volumetricMultiScattering.Evaluate(time), duration);
			components.m_timeOfDayVolumeComponenets.m_volumetricClouds.shadowOpacity.value = LerpFloat(m_startingData.m_volumetricCloudShadowOpacity.Evaluate(m_lastTimeOfDayValue), m_volumetricCloudShadowOpacity.Evaluate(time), duration);
			components.m_timeOfDayVolumeComponenets.m_cloudLayer.opacity.value = LerpFloat(m_startingData.m_cloudOpacity.Evaluate(m_lastTimeOfDayValue), m_cloudOpacity.Evaluate(time), duration);
			components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerA.tint.value = Color.white;
			components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerB.tint.value = Color.white;
			components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerA.exposure.value = LerpFloat(m_startingData.m_cloudExposure.Evaluate(m_lastTimeOfDayValue), m_cloudExposure.Evaluate(time), duration);
			components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerB.exposure.value = LerpFloat(m_startingData.m_cloudExposure.Evaluate(m_lastTimeOfDayValue), m_cloudExposure.Evaluate(time), duration);
			components.m_timeOfDayVolumeComponenets.m_cloudLayer.shadowMultiplier.value = LerpFloat(m_startingData.m_cloudShadowOpacity.Evaluate(m_lastTimeOfDayValue), m_cloudShadowOpacity.Evaluate(time), duration);
			components.m_timeOfDayVolumeComponenets.m_cloudLayer.shadowTint.value = LerpColor(m_startingData.m_cloudShadowColor.Evaluate(m_lastTimeOfDayValue), m_cloudShadowColor.Evaluate(time), duration);
			switch (m_cloudLayerAChannel)
			{
			case CloudLayerChannelMode.R:
				components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerA.opacityR.value = LerpFloat(m_startingData.m_cloudLayerAOpacityR.Evaluate(m_lastTimeOfDayValue), m_cloudLayerAOpacityR.Evaluate(time), duration);
				components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerA.opacityG.value = 0f;
				components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerA.opacityB.value = 0f;
				components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerA.opacityA.value = 0f;
				break;
			case CloudLayerChannelMode.G:
				components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerA.opacityG.value = LerpFloat(m_startingData.m_cloudLayerAOpacityR.Evaluate(m_lastTimeOfDayValue), m_cloudLayerAOpacityR.Evaluate(time), duration);
				components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerA.opacityR.value = 0f;
				components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerA.opacityB.value = 0f;
				components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerA.opacityA.value = 0f;
				break;
			case CloudLayerChannelMode.B:
				components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerA.opacityB.value = LerpFloat(m_startingData.m_cloudLayerAOpacityR.Evaluate(m_lastTimeOfDayValue), m_cloudLayerAOpacityR.Evaluate(time), duration);
				components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerA.opacityR.value = 0f;
				components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerA.opacityG.value = 0f;
				components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerA.opacityA.value = 0f;
				break;
			case CloudLayerChannelMode.A:
				components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerA.opacityA.value = LerpFloat(m_startingData.m_cloudLayerAOpacityR.Evaluate(m_lastTimeOfDayValue), m_cloudLayerAOpacityR.Evaluate(time), duration);
				components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerA.opacityR.value = 0f;
				components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerA.opacityG.value = 0f;
				components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerA.opacityB.value = 0f;
				break;
			}
			switch (m_cloudLayerBChannel)
			{
			case CloudLayerChannelMode.R:
				components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerB.opacityR.value = LerpFloat(m_startingData.m_cloudLayerBOpacityR.Evaluate(m_lastTimeOfDayValue), m_cloudLayerBOpacityR.Evaluate(time), duration);
				components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerB.opacityG.value = 0f;
				components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerB.opacityB.value = 0f;
				components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerB.opacityA.value = 0f;
				break;
			case CloudLayerChannelMode.G:
				components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerB.opacityG.value = LerpFloat(m_startingData.m_cloudLayerBOpacityR.Evaluate(m_lastTimeOfDayValue), m_cloudLayerBOpacityR.Evaluate(time), duration);
				components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerB.opacityR.value = 0f;
				components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerB.opacityB.value = 0f;
				components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerB.opacityA.value = 0f;
				break;
			case CloudLayerChannelMode.B:
				components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerB.opacityB.value = LerpFloat(m_startingData.m_cloudLayerBOpacityR.Evaluate(m_lastTimeOfDayValue), m_cloudLayerBOpacityR.Evaluate(time), duration);
				components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerB.opacityR.value = 0f;
				components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerB.opacityG.value = 0f;
				components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerB.opacityA.value = 0f;
				break;
			case CloudLayerChannelMode.A:
				components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerB.opacityA.value = LerpFloat(m_startingData.m_cloudLayerBOpacityR.Evaluate(m_lastTimeOfDayValue), m_cloudLayerBOpacityR.Evaluate(time), duration);
				components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerB.opacityR.value = 0f;
				components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerB.opacityG.value = 0f;
				components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerB.opacityB.value = 0f;
				break;
			}
		}
		if (ValidateSunLensFlare())
		{
			components.m_sunLensFlare.intensity = LerpFloat(m_startingData.m_sunLensFlareProfile.m_intensity.Evaluate(m_lastTimeOfDayValue), m_sunLensFlareProfile.m_intensity.Evaluate(time), duration);
			components.m_sunLensFlare.scale = LerpFloat(m_startingData.m_sunLensFlareProfile.m_scale.Evaluate(m_lastTimeOfDayValue), m_sunLensFlareProfile.m_scale.Evaluate(time), duration);
		}
		if (ValidateMoonLensFlare())
		{
			components.m_moonLensFlare.intensity = LerpFloat(m_startingData.m_moonLensFlareProfile.m_intensity.Evaluate(m_lastTimeOfDayValue), m_moonLensFlareProfile.m_intensity.Evaluate(time), duration);
			components.m_moonLensFlare.scale = LerpFloat(m_startingData.m_moonLensFlareProfile.m_scale.Evaluate(m_lastTimeOfDayValue), m_moonLensFlareProfile.m_scale.Evaluate(time), duration);
		}
		return false;
	}

	public float GetNonSSGIAmbientDivider(bool isDay, bool useRayTracing, RayTraceSettings rayTraceSettings)
	{
		if (useRayTracing && rayTraceSettings.m_rayTraceSSGI)
		{
			return 1.25f;
		}
		if (m_useNonSSGIAmbientCorrection && !m_useSSGI)
		{
			if (!isDay)
			{
				return 1.4f;
			}
			return 0.45f;
		}
		if (m_ambientSSGICompensation)
		{
			if (m_compensationModeAmbient == CompensationMode.Both)
			{
				if (isDay)
				{
					if (!m_useSSGI)
					{
						return 0.4f;
					}
					return m_ambientCompensationAmount;
				}
				if (!m_useSSGI)
				{
					return 0.4f;
				}
				return m_ambientCompensationAmount * 0.4f;
			}
			if (m_compensationModeAmbient == CompensationMode.DayOnly)
			{
				if (isDay)
				{
					if (!m_useSSGI)
					{
						return 0.4f;
					}
					return m_ambientCompensationAmount;
				}
				if (!m_useSSGI)
				{
					return 0.4f;
				}
				return 1f;
			}
			if (!isDay)
			{
				if (!m_useSSGI)
				{
					return 0.4f;
				}
				return m_ambientCompensationAmount;
			}
			if (!m_useSSGI)
			{
				return 0.4f;
			}
			return 1f;
		}
		return 1f;
	}

	public void SetupStartingSettings(TimeOfDayProfileData startingData, float currentTimeOfDayValue)
	{
		m_startingData = startingData;
		m_lastTimeOfDayValue = currentTimeOfDayValue;
		m_hasBeenSetup = startingData != null && m_lastTimeOfDayValue != -1f;
	}

	public void Reset()
	{
		m_startingData = null;
		m_hasBeenSetup = false;
		m_lastTimeOfDayValue = -1f;
	}

	public void ApplyExposure(HDRPTimeOfDayComponents components, bool isDay, float time, float duration, OverrideDataInfo overrideData = null, bool isReturningWeather = false)
	{
		bool flag = true;
		if (overrideData != null)
		{
			flag = overrideData.m_transitionTime < 1f;
		}
		switch (m_exposureMode)
		{
		case TimeOfDayExposureMode.Automatic:
		{
			float value = components.m_timeOfDayVolumeComponenets.m_exposure.limitMin.value;
			float value2 = components.m_timeOfDayVolumeComponenets.m_exposure.limitMax.value;
			float x = m_autoExposureSettings.m_mixMaxLimit.x;
			float y = m_autoExposureSettings.m_mixMaxLimit.y;
			components.m_timeOfDayVolumeComponenets.m_exposure.mode.value = ExposureMode.AutomaticHistogram;
			if (m_autoExposureSettings.m_useSmartTransition)
			{
				x = (isDay ? m_autoExposureSettings.m_mixMaxLimit.x : m_autoExposureSettings.m_mixMaxLimitNight.x);
				y = (isDay ? m_autoExposureSettings.m_mixMaxLimit.y : m_autoExposureSettings.m_mixMaxLimitNight.y);
				if (!isDay)
				{
					x += (HDRPTimeOfDay.Instance.WeatherActive() ? 1f : 0f);
					y += (HDRPTimeOfDay.Instance.WeatherActive() ? 1f : 0f);
				}
				if (value != x || value2 != y)
				{
					HDRPTimeOfDay.Instance.StartExposureMinLerp(value, x, value2, y, isDay ? m_autoExposureSettings.m_transitionDayDuration : m_autoExposureSettings.m_transitionNightDuration);
				}
			}
			else
			{
				components.m_timeOfDayVolumeComponenets.m_exposure.limitMin.value = x;
				components.m_timeOfDayVolumeComponenets.m_exposure.limitMax.value = m_autoExposureSettings.m_mixMaxLimit.y;
			}
			components.m_timeOfDayVolumeComponenets.m_exposure.histogramPercentages.value = m_autoExposureSettings.m_histogramPercentage;
			components.m_timeOfDayVolumeComponenets.m_exposure.adaptationSpeedDarkToLight.value = m_autoExposureSettings.m_adaptionSpeed.x;
			components.m_timeOfDayVolumeComponenets.m_exposure.adaptationSpeedLightToDark.value = m_autoExposureSettings.m_adaptionSpeed.y;
			if (!overrideData.m_isInVolue)
			{
				if (flag)
				{
					components.m_timeOfDayVolumeComponenets.m_exposure.compensation.value = Mathf.Lerp(components.m_timeOfDayVolumeComponenets.m_exposure.compensation.value, 0f, overrideData.m_transitionTime);
				}
				else
				{
					components.m_timeOfDayVolumeComponenets.m_exposure.compensation.value = 0f;
				}
			}
			else
			{
				if (overrideData.m_settings == null)
				{
					break;
				}
				if (overrideData.m_settings.m_exposure.overrideState)
				{
					if (flag)
					{
						components.m_timeOfDayVolumeComponenets.m_exposure.compensation.value = Mathf.Lerp(components.m_timeOfDayVolumeComponenets.m_exposure.compensation.value, overrideData.m_settings.m_exposure.value, overrideData.m_transitionTime);
					}
					else
					{
						components.m_timeOfDayVolumeComponenets.m_exposure.compensation.value = overrideData.m_settings.m_exposure.value;
					}
				}
				else if (flag)
				{
					components.m_timeOfDayVolumeComponenets.m_exposure.compensation.value = Mathf.Lerp(components.m_timeOfDayVolumeComponenets.m_exposure.compensation.value, 0f, overrideData.m_transitionTime);
				}
				else
				{
					components.m_timeOfDayVolumeComponenets.m_exposure.compensation.value = 0f;
				}
			}
			break;
		}
		case TimeOfDayExposureMode.Fixed:
			components.m_timeOfDayVolumeComponenets.m_exposure.mode.value = ExposureMode.Fixed;
			if (isReturningWeather)
			{
				components.m_timeOfDayVolumeComponenets.m_exposure.fixedExposure.value = LerpFloat(m_startingData.m_generalExposure.Evaluate(m_lastTimeOfDayValue), m_generalExposure.Evaluate(time), duration);
			}
			else if (!overrideData.m_isInVolue)
			{
				if (flag)
				{
					components.m_timeOfDayVolumeComponenets.m_exposure.fixedExposure.value = Mathf.Lerp(components.m_timeOfDayVolumeComponenets.m_exposure.fixedExposure.value, m_generalExposure.Evaluate(time), overrideData.m_transitionTime);
				}
				else
				{
					components.m_timeOfDayVolumeComponenets.m_exposure.fixedExposure.value = m_generalExposure.Evaluate(time);
				}
			}
			else
			{
				if (overrideData.m_settings == null)
				{
					break;
				}
				if (overrideData.m_settings.m_exposure.overrideState)
				{
					if (flag)
					{
						components.m_timeOfDayVolumeComponenets.m_exposure.fixedExposure.value = Mathf.Lerp(components.m_timeOfDayVolumeComponenets.m_exposure.fixedExposure.value, overrideData.m_settings.m_exposure.value, overrideData.m_transitionTime);
					}
					else
					{
						components.m_timeOfDayVolumeComponenets.m_exposure.fixedExposure.value = overrideData.m_settings.m_exposure.value;
					}
				}
				else if (flag)
				{
					components.m_timeOfDayVolumeComponenets.m_exposure.fixedExposure.value = Mathf.Lerp(components.m_timeOfDayVolumeComponenets.m_exposure.fixedExposure.value, m_generalExposure.Evaluate(time), overrideData.m_transitionTime);
				}
				else
				{
					components.m_timeOfDayVolumeComponenets.m_exposure.fixedExposure.value = m_generalExposure.Evaluate(time);
				}
			}
			break;
		case TimeOfDayExposureMode.Physical:
		{
			if (!overrideData.m_isInVolue)
			{
				if (flag)
				{
					components.m_timeOfDayVolumeComponenets.m_exposure.compensation.value = Mathf.Lerp(components.m_timeOfDayVolumeComponenets.m_exposure.compensation.value, 0f, overrideData.m_transitionTime);
				}
				else
				{
					components.m_timeOfDayVolumeComponenets.m_exposure.compensation.value = 0f;
				}
			}
			else if (overrideData.m_settings != null)
			{
				if (overrideData.m_settings.m_exposure.overrideState)
				{
					if (flag)
					{
						components.m_timeOfDayVolumeComponenets.m_exposure.compensation.value = Mathf.Lerp(components.m_timeOfDayVolumeComponenets.m_exposure.compensation.value, overrideData.m_settings.m_exposure.value, overrideData.m_transitionTime);
					}
					else
					{
						components.m_timeOfDayVolumeComponenets.m_exposure.compensation.value = overrideData.m_settings.m_exposure.value;
					}
				}
				else if (flag)
				{
					components.m_timeOfDayVolumeComponenets.m_exposure.compensation.value = Mathf.Lerp(components.m_timeOfDayVolumeComponenets.m_exposure.compensation.value, 0f, overrideData.m_transitionTime);
				}
				else
				{
					components.m_timeOfDayVolumeComponenets.m_exposure.compensation.value = 0f;
				}
			}
			components.m_timeOfDayVolumeComponenets.m_exposure.mode.value = ExposureMode.UsePhysicalCamera;
			if (!components.m_camera.usePhysicalProperties)
			{
				float fieldOfView = components.m_camera.fieldOfView;
				components.m_camera.usePhysicalProperties = true;
				components.m_camera.fieldOfView = fieldOfView;
			}
			components.m_cameraData.physicalParameters.iso = m_physicalExposureSettings.m_iso;
			components.m_cameraData.physicalParameters.shutterSpeed = m_physicalExposureSettings.m_shutterSpeed;
			components.m_cameraData.physicalParameters.aperture = m_physicalExposureSettings.m_aperture.Evaluate(time);
			if (components.m_cinemachineVirtualCameras.Count <= 0)
			{
				break;
			}
			for (int i = 0; i < components.m_cinemachineVirtualCameras.Count; i++)
			{
				CinemachineVirtualCamera cinemachineVirtualCamera = components.m_cinemachineVirtualCameras[i];
				if (cinemachineVirtualCamera != null)
				{
					cinemachineVirtualCamera.m_Lens.Iso = m_physicalExposureSettings.m_iso;
					cinemachineVirtualCamera.m_Lens.ShutterSpeed = m_physicalExposureSettings.m_shutterSpeed;
					cinemachineVirtualCamera.m_Lens.Aperture = m_physicalExposureSettings.m_aperture.Evaluate(time);
				}
			}
			break;
		}
		}
	}

	public static void CopySettings(TimeOfDayProfileData copyTo, TimeOfDayProfileData copyFrom)
	{
		if (copyTo != null && copyFrom != null)
		{
			copyTo.m_enableSunShadows = copyFrom.m_enableSunShadows;
			copyTo.m_enableMoonShadows = copyFrom.m_enableMoonShadows;
			copyTo.m_sunIntensity = CopyCurve(copyFrom.m_sunIntensity);
			copyTo.m_moonIntensity = CopyCurve(copyFrom.m_moonIntensity);
			copyTo.m_sunIntensityMultiplier = CopyCurve(copyFrom.m_sunIntensityMultiplier);
			copyTo.m_sunTemperature = CopyCurve(copyFrom.m_sunTemperature);
			copyTo.m_sunColorFilter = CopyGradient(copyFrom.m_sunColorFilter);
			copyTo.m_moonTemperature = CopyCurve(copyFrom.m_moonTemperature);
			copyTo.m_moonColorFilter = CopyGradient(copyFrom.m_moonColorFilter);
			copyTo.m_sunVolumetrics = CopyCurve(copyFrom.m_sunVolumetrics);
			copyTo.m_sunVolumetricShadowDimmer = CopyCurve(copyFrom.m_sunVolumetricShadowDimmer);
			copyTo.m_sunShadowDimmer = CopyCurve(copyFrom.m_sunShadowDimmer);
			copyTo.m_moonShadowDimmer = CopyCurve(copyFrom.m_moonShadowDimmer);
			copyTo.m_globalLightMultiplier = copyFrom.m_globalLightMultiplier;
			copyTo.m_horizonOffset = copyFrom.m_horizonOffset;
			copyTo.m_skyMode = copyFrom.m_skyMode;
			copyTo.m_skyboxExposure = copyFrom.m_skyboxExposure;
			copyTo.m_skyboxGroundColor = copyFrom.m_skyboxGroundColor;
			copyTo.m_rotateStars = copyFrom.m_rotateStars;
			copyTo.m_starIntensity = CopyCurve(copyFrom.m_starIntensity);
			copyTo.m_skyIntensity = CopyCurve(copyFrom.m_skyIntensity);
			copyTo.m_resetStarsRotationOnEnable = copyFrom.m_resetStarsRotationOnEnable;
			copyTo.m_starsRotationSpeed = copyFrom.m_starsRotationSpeed;
			copyTo.m_shadowDistance = CopyCurve(copyFrom.m_shadowDistance);
			copyTo.m_shadowTransmissionMultiplier = CopyCurve(copyFrom.m_shadowTransmissionMultiplier);
			copyTo.m_shadowCascadeCount = copyFrom.m_shadowCascadeCount;
			copyTo.m_shadowDistanceMultiplier = copyFrom.m_shadowDistanceMultiplier;
			copyTo.m_shadowDistanceMultiplierNight = copyFrom.m_shadowDistanceMultiplierNight;
			copyTo.m_shadowCascadeFadeLength = copyFrom.m_shadowCascadeFadeLength;
			copyTo.m_useFog = copyFrom.m_useFog;
			copyTo.m_enableVolumetricFog = copyFrom.m_enableVolumetricFog;
			copyTo.m_fogQuality = copyFrom.m_fogQuality;
			copyTo.m_useDenoising = copyFrom.m_useDenoising;
			copyTo.m_denoisingQuality = copyFrom.m_denoisingQuality;
			copyTo.m_fogColor = CopyGradient(copyFrom.m_fogColor);
			copyTo.m_fogDistance = CopyCurve(copyFrom.m_fogDistance);
			copyTo.m_fogDensity = CopyCurve(copyFrom.m_fogDensity);
			copyTo.m_fogHeight = CopyCurve(copyFrom.m_fogHeight);
			copyTo.m_volumetricFogDistance = CopyCurve(copyFrom.m_volumetricFogDistance);
			copyTo.m_volumetricFogAnisotropy = CopyCurve(copyFrom.m_volumetricFogAnisotropy);
			copyTo.m_useFogAnisotropyOverride = copyFrom.m_useFogAnisotropyOverride;
			copyTo.m_volumetricFogSliceDistributionUniformity = CopyCurve(copyFrom.m_volumetricFogSliceDistributionUniformity);
			copyTo.m_localFogMultiplier = CopyCurve(copyFrom.m_localFogMultiplier);
			copyTo.m_globalFogMultiplier = copyFrom.m_globalFogMultiplier;
			copyTo.m_globalFogHeightMultiplier = copyFrom.m_globalFogHeightMultiplier;
			copyTo.m_globalFogDistanceMultiplier = copyFrom.m_globalFogDistanceMultiplier;
			copyTo.m_localFogSize = copyFrom.m_localFogSize;
			copyTo.m_cloudPresets = copyFrom.m_cloudPresets;
			copyTo.m_volumetricDensityMultiplier = CopyCurve(copyFrom.m_volumetricDensityMultiplier);
			copyTo.m_volumetricDensityCurve = CopyCurve(copyFrom.m_volumetricDensityCurve);
			copyTo.m_volumetricShapeFactor = CopyCurve(copyFrom.m_volumetricShapeFactor);
			copyTo.m_volumetricShapeScale = CopyCurve(copyFrom.m_volumetricShapeScale);
			copyTo.m_volumetricErosionFactor = CopyCurve(copyFrom.m_volumetricErosionFactor);
			copyTo.m_volumetricErosionScale = CopyCurve(copyFrom.m_volumetricErosionScale);
			copyTo.m_erosionNoiseType = copyFrom.m_erosionNoiseType;
			copyTo.m_volumetricErosionCurve = CopyCurve(copyFrom.m_volumetricErosionCurve);
			copyTo.m_volumetricAmbientOcclusionCurve = CopyCurve(copyFrom.m_volumetricAmbientOcclusionCurve);
			copyTo.m_volumetricLowestCloudAltitude = CopyCurve(copyFrom.m_volumetricLowestCloudAltitude);
			copyTo.m_volumetricCloudThickness = CopyCurve(copyFrom.m_volumetricCloudThickness);
			copyTo.m_volumetricAmbientLightProbeDimmer = CopyCurve(copyFrom.m_volumetricAmbientLightProbeDimmer);
			copyTo.m_volumetricSunLightDimmer = CopyCurve(copyFrom.m_volumetricSunLightDimmer);
			copyTo.m_volumetricErosionOcclusion = CopyCurve(copyFrom.m_volumetricErosionOcclusion);
			copyTo.m_volumetricScatteringTint = CopyGradient(copyFrom.m_volumetricScatteringTint);
			copyTo.m_volumetricPowderEffectIntensity = CopyCurve(copyFrom.m_volumetricPowderEffectIntensity);
			copyTo.m_volumetricMultiScattering = CopyCurve(copyFrom.m_volumetricMultiScattering);
			copyTo.m_volumetricCloudShadows = copyFrom.m_volumetricCloudShadows;
			copyTo.m_volumetricCloudShadowResolution = copyFrom.m_volumetricCloudShadowResolution;
			copyTo.m_volumetricCloudShadowOpacity = CopyCurve(copyFrom.m_volumetricCloudShadowOpacity);
			copyTo.m_volumetricCloudHeightMultiplier = copyFrom.m_volumetricCloudHeightMultiplier;
			copyTo.m_cloudLayers = copyFrom.m_cloudLayers;
			copyTo.m_cloudResolution = copyFrom.m_cloudResolution;
			copyTo.m_useCloudShadows = copyFrom.m_useCloudShadows;
			copyTo.m_cloudOpacity = CopyCurve(copyFrom.m_cloudOpacity);
			copyTo.m_cloudTintColor = CopyGradient(copyFrom.m_cloudTintColor);
			copyTo.m_cloudExposure = CopyCurve(copyFrom.m_cloudExposure);
			copyTo.m_cloudWindDirection = CopyCurve(copyFrom.m_cloudWindDirection);
			copyTo.m_cloudWindSpeed = CopyCurve(copyFrom.m_cloudWindSpeed);
			copyTo.m_cloudShadowOpacity = CopyCurve(copyFrom.m_cloudShadowOpacity);
			copyTo.m_cloudLighting = copyFrom.m_cloudLighting;
			copyTo.m_cloudShadowColor = CopyGradient(copyFrom.m_cloudShadowColor);
			copyTo.m_cloudLayerAChannel = copyFrom.m_cloudLayerAChannel;
			copyTo.m_cloudLayerAOpacityR = CopyCurve(copyFrom.m_cloudLayerAOpacityR);
			copyTo.m_cloudLayerAOpacityG = CopyCurve(copyFrom.m_cloudLayerAOpacityG);
			copyTo.m_cloudLayerAOpacityB = CopyCurve(copyFrom.m_cloudLayerAOpacityB);
			copyTo.m_cloudLayerAOpacityA = CopyCurve(copyFrom.m_cloudLayerAOpacityA);
			copyTo.m_cloudLayerBChannel = copyFrom.m_cloudLayerBChannel;
			copyTo.m_cloudLayerBOpacityR = CopyCurve(copyFrom.m_cloudLayerBOpacityR);
			copyTo.m_cloudLayerBOpacityG = CopyCurve(copyFrom.m_cloudLayerBOpacityG);
			copyTo.m_cloudLayerBOpacityB = CopyCurve(copyFrom.m_cloudLayerBOpacityB);
			copyTo.m_cloudLayerBOpacityA = CopyCurve(copyFrom.m_cloudLayerBOpacityA);
			copyTo.m_useSSGI = copyFrom.m_useSSGI;
			copyTo.m_ambientSSGICompensation = copyFrom.m_ambientSSGICompensation;
			copyTo.m_reflectionAmbientSSGICompensation = copyFrom.m_reflectionAmbientSSGICompensation;
			copyTo.m_ambientCompensationExposure = copyFrom.m_ambientCompensationExposure;
			copyTo.m_compensationMode = copyFrom.m_compensationMode;
			copyTo.m_ssgiQuality = copyFrom.m_ssgiQuality;
			copyTo.m_ssgiRenderMode = copyFrom.m_ssgiRenderMode;
			copyTo.m_useSSR = copyFrom.m_useSSR;
			copyTo.m_ssrQuality = copyFrom.m_ssrQuality;
			copyTo.m_useContactShadows = copyFrom.m_useContactShadows;
			copyTo.m_contactShadowsDistance = CopyCurve(copyFrom.m_contactShadowsDistance);
			copyTo.m_contactShadowsOpacity = CopyCurve(copyFrom.m_contactShadowsOpacity);
			copyTo.m_useMicroShadows = copyFrom.m_useMicroShadows;
			copyTo.m_microShadowOpacity = CopyCurve(copyFrom.m_microShadowOpacity);
			copyTo.m_exposureMode = copyFrom.m_exposureMode;
			copyTo.m_generalExposure = CopyCurve(copyFrom.m_generalExposure);
			copyFrom.m_autoExposureSettings.CopySettings(ref copyTo.m_autoExposureSettings);
			copyTo.m_ambientIntensityMultiplier = copyFrom.m_ambientIntensityMultiplier;
			copyTo.m_ambientIntensity = CopyCurve(copyFrom.m_ambientIntensity);
			copyTo.m_nightIntensity = CopyCurve(copyFrom.m_nightIntensity);
			copyTo.m_ambientReflectionIntensity = CopyCurve(copyFrom.m_ambientReflectionIntensity);
			copyTo.m_planarReflectionIntensity = CopyCurve(copyFrom.m_planarReflectionIntensity);
			copyFrom.m_sunLensFlareProfile.CopySettings(ref copyTo.m_sunLensFlareProfile);
			copyFrom.m_moonLensFlareProfile.CopySettings(ref copyTo.m_moonLensFlareProfile);
		}
	}

	public static AnimationCurve CopyCurve(AnimationCurve curve)
	{
		if (curve != null)
		{
			Keyframe[] keys = curve.keys;
			AnimationCurve animationCurve = new AnimationCurve();
			Keyframe[] array = keys;
			foreach (Keyframe key in array)
			{
				animationCurve.AddKey(key);
			}
			return animationCurve;
		}
		return new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));
	}

	public static Gradient CopyGradient(Gradient gradient)
	{
		if (gradient != null)
		{
			GradientAlphaKey[] alphaKeys = gradient.alphaKeys;
			GradientColorKey[] colorKeys = gradient.colorKeys;
			Gradient gradient2 = new Gradient();
			GradientAlphaKey[] array = new GradientAlphaKey[gradient.alphaKeys.Length];
			for (int i = 0; i < gradient.alphaKeys.Length; i++)
			{
				array[i].time = alphaKeys[i].time;
				array[i].alpha = alphaKeys[i].alpha;
			}
			GradientColorKey[] array2 = new GradientColorKey[gradient.colorKeys.Length];
			for (int j = 0; j < gradient.colorKeys.Length; j++)
			{
				array2[j].time = colorKeys[j].time;
				array2[j].color = colorKeys[j].color;
			}
			gradient2.SetKeys(array2, array);
			return gradient2;
		}
		return new Gradient();
	}

	public float GetReflectionAmbientMultiplier(bool isDay, bool rayTacing = false, RayTraceSettings rayTraceSettings = null)
	{
		if (m_reflectionAmbientSSGICompensation && !m_useSSGI)
		{
			if (!isDay)
			{
				return 1.1f;
			}
			return 0.85f;
		}
		if (rayTacing && rayTraceSettings != null)
		{
			if (!rayTraceSettings.m_rayTraceSSGI)
			{
				return 1f;
			}
			return 0.8f;
		}
		return 1f;
	}

	public bool ValidateStars()
	{
		if (m_skyIntensity == null)
		{
			m_skyIntensity = AnimationCurve.Constant(0f, 1f, 1f);
		}
		if (m_starIntensity == null)
		{
			m_starIntensity = AnimationCurve.Constant(0f, 1f, 4500f);
			return false;
		}
		return true;
	}

	public void ApplyStarSettings(HDRPTimeOfDayComponents components, float time)
	{
		components.m_timeOfDayVolumeComponenets.m_physicallyBasedSky.spaceStarMultiplier.value = m_starIntensity.Evaluate(time);
		components.m_timeOfDayVolumeComponenets.m_physicallyBasedSky.spaceEmissionMultiplier.value = m_skyIntensity.Evaluate(time);
		if (m_rotateStars)
		{
			components.m_timeOfDayVolumeComponenets.m_physicallyBasedSky.spaceRotation.value += new Vector3(0.001f, 0.002f, 0.001f);
		}
	}

	public bool ValidateSun()
	{
		if (m_sunIntensity == null)
		{
			return false;
		}
		if (m_moonIntensity == null)
		{
			return false;
		}
		if (m_sunIntensityMultiplier == null)
		{
			return false;
		}
		if (m_sunTemperature == null)
		{
			return false;
		}
		if (m_sunColorFilter == null)
		{
			return false;
		}
		if (m_moonTemperature == null)
		{
			return false;
		}
		if (m_moonColorFilter == null)
		{
			return false;
		}
		if (m_sunVolumetrics == null)
		{
			return false;
		}
		if (m_sunVolumetricShadowDimmer == null)
		{
			return false;
		}
		if (m_sunShadowDimmer == null)
		{
			m_sunShadowDimmer = AnimationCurve.Constant(0f, 1f, 1f);
			return false;
		}
		if (m_moonShadowDimmer == null)
		{
			m_moonShadowDimmer = AnimationCurve.Constant(0f, 1f, 1f);
			return false;
		}
		return true;
	}

	public void ApplySunSettings(HDAdditionalLightData lightData, float time, bool isDay, bool overrideSource, OverrideDataInfo overrideData)
	{
		lightData.EnableColorTemperature(enable: true);
		if (!overrideSource)
		{
			if (isDay)
			{
				lightData.SetColor(m_sunColorFilter.Evaluate(time), m_sunTemperature.Evaluate(time));
				lightData.SetIntensity(m_sunIntensity.Evaluate(time) * m_globalLightMultiplier);
				lightData.EnableShadows(m_enableSunShadows);
				lightData.shadowDimmer = (HDRPTimeOfDayAPI.RayTracingSSGIActive() ? 1f : Mathf.Clamp01(m_sunShadowDimmer.Evaluate(time)));
			}
			else
			{
				lightData.SetColor(m_moonColorFilter.Evaluate(time), m_moonTemperature.Evaluate(time));
				lightData.SetIntensity(m_moonIntensity.Evaluate(time) * m_globalLightMultiplier);
				lightData.EnableShadows(m_enableMoonShadows);
				lightData.shadowDimmer = (HDRPTimeOfDayAPI.RayTracingSSGIActive() ? 1f : Mathf.Clamp01(m_moonShadowDimmer.Evaluate(time)));
			}
		}
		lightData.affectsVolumetric = true;
		lightData.lightDimmer = m_sunIntensityMultiplier.Evaluate(time);
		bool flag = overrideData.m_transitionTime < 1f;
		if (!overrideData.m_isInVolue)
		{
			if (flag)
			{
				lightData.volumetricDimmer = Mathf.Lerp(lightData.volumetricDimmer, m_sunVolumetrics.Evaluate(time), overrideData.m_transitionTime);
				lightData.volumetricShadowDimmer = Mathf.Lerp(lightData.volumetricShadowDimmer, m_sunVolumetricShadowDimmer.Evaluate(time), overrideData.m_transitionTime);
			}
			else
			{
				lightData.volumetricDimmer = m_sunVolumetrics.Evaluate(time);
				lightData.volumetricShadowDimmer = m_sunVolumetricShadowDimmer.Evaluate(time);
			}
		}
		else
		{
			if (overrideData.m_settings == null)
			{
				return;
			}
			if (overrideData.m_settings.m_sunVolumetric.overrideState)
			{
				if (flag)
				{
					lightData.volumetricDimmer = Mathf.Lerp(lightData.volumetricDimmer, overrideData.m_settings.m_sunVolumetric.value, overrideData.m_transitionTime);
				}
				else
				{
					lightData.volumetricDimmer = overrideData.m_settings.m_sunVolumetric.value;
				}
			}
			else if (flag)
			{
				lightData.volumetricDimmer = Mathf.Lerp(lightData.volumetricDimmer, m_sunVolumetrics.Evaluate(time), overrideData.m_transitionTime);
			}
			else
			{
				lightData.volumetricDimmer = m_sunVolumetrics.Evaluate(time);
			}
			if (overrideData.m_settings.m_sunVolumetricDimmer.overrideState)
			{
				if (flag)
				{
					lightData.volumetricShadowDimmer = Mathf.Lerp(lightData.volumetricShadowDimmer, overrideData.m_settings.m_sunVolumetricDimmer.value, overrideData.m_transitionTime);
				}
				else
				{
					lightData.volumetricShadowDimmer = overrideData.m_settings.m_sunVolumetricDimmer.value;
				}
			}
			else if (flag)
			{
				lightData.volumetricShadowDimmer = Mathf.Lerp(lightData.volumetricShadowDimmer, m_sunVolumetricShadowDimmer.Evaluate(time), overrideData.m_transitionTime);
			}
			else
			{
				lightData.volumetricShadowDimmer = m_sunVolumetricShadowDimmer.Evaluate(time);
			}
		}
	}

	public bool ValidateAdvancedLighting()
	{
		if (m_generalExposure == null)
		{
			return false;
		}
		if (m_ambientIntensity == null)
		{
			m_ambientIntensity = AnimationCurve.Constant(0f, 1f, 1f);
			return false;
		}
		if (m_nightIntensity == null)
		{
			m_nightIntensity = AnimationCurve.Constant(0f, 1f, 0f);
			return false;
		}
		if (m_ambientReflectionIntensity == null)
		{
			m_ambientReflectionIntensity = AnimationCurve.Constant(0f, 1f, 1f);
			return false;
		}
		if (m_planarReflectionIntensity == null)
		{
			m_planarReflectionIntensity = AnimationCurve.Constant(0f, 1f, 1f);
			return false;
		}
		if (m_contactShadowsDistance == null)
		{
			m_contactShadowsDistance = AnimationCurve.Constant(0f, 1f, 10000f);
			return false;
		}
		if (m_contactShadowsOpacity == null)
		{
			m_contactShadowsOpacity = AnimationCurve.Constant(0f, 1f, 1f);
			return false;
		}
		if (m_microShadowOpacity == null)
		{
			m_microShadowOpacity = AnimationCurve.Constant(0f, 1f, 1f);
		}
		return true;
	}

	public void ApplyAdvancedLighting(HDRPTimeOfDayComponents components, bool rayTracing, RayTraceSettings rayTraceSettings, bool isDay, float time, OverrideDataInfo overrideData)
	{
		bool flag = overrideData.m_transitionTime < 1f;
		float value = m_nightIntensity.Evaluate(time);
		Shader.SetGlobalFloat("NightStrength", value);
		components.m_timeOfDayVolumeComponenets.m_globalIllumination.active = true;
		components.m_timeOfDayVolumeComponenets.m_globalIllumination.enable.value = m_useSSGI;
		rayTraceSettings.RTGlobalQualitySettings.RTSSGIQuality[(int)m_ssgiQuality].Apply(components.m_timeOfDayVolumeComponenets.m_globalIllumination);
		switch (m_ssgiRenderMode)
		{
		case SSGIRenderMode.Interior:
			components.m_timeOfDayVolumeComponenets.m_globalIllumination.rayMiss.value = RayMarchingFallbackHierarchy.ReflectionProbes;
			break;
		case SSGIRenderMode.Exterior:
			components.m_timeOfDayVolumeComponenets.m_globalIllumination.rayMiss.value = RayMarchingFallbackHierarchy.Sky;
			break;
		case SSGIRenderMode.Both:
			components.m_timeOfDayVolumeComponenets.m_globalIllumination.rayMiss.value = RayMarchingFallbackHierarchy.ReflectionProbesAndSky;
			break;
		}
		components.m_timeOfDayVolumeComponenets.m_screenSpaceReflection.active = true;
		components.m_timeOfDayVolumeComponenets.m_screenSpaceReflection.enabled.value = m_useSSR;
		components.m_timeOfDayVolumeComponenets.m_screenSpaceReflection.enabledTransparent.value = m_useSSR;
		rayTraceSettings.RTGlobalQualitySettings.RTSSRQuality[(int)m_ssrQuality].Apply(components.m_timeOfDayVolumeComponenets.m_screenSpaceReflection);
		if (m_exposureMode == TimeOfDayExposureMode.Fixed)
		{
			components.m_timeOfDayVolumeComponenets.m_exposure.mode.value = ExposureMode.Fixed;
			if (!overrideData.m_isInVolue)
			{
				if (flag)
				{
					components.m_timeOfDayVolumeComponenets.m_exposure.fixedExposure.value = Mathf.Lerp(components.m_timeOfDayVolumeComponenets.m_exposure.fixedExposure.value, m_generalExposure.Evaluate(time), overrideData.m_transitionTime);
				}
				else
				{
					components.m_timeOfDayVolumeComponenets.m_exposure.fixedExposure.value = m_generalExposure.Evaluate(time);
				}
			}
			else if (overrideData.m_settings != null)
			{
				if (overrideData.m_settings.m_exposure.overrideState)
				{
					if (flag)
					{
						components.m_timeOfDayVolumeComponenets.m_exposure.fixedExposure.value = Mathf.Lerp(components.m_timeOfDayVolumeComponenets.m_exposure.fixedExposure.value, overrideData.m_settings.m_exposure.value, overrideData.m_transitionTime);
					}
					else
					{
						components.m_timeOfDayVolumeComponenets.m_exposure.fixedExposure.value = overrideData.m_settings.m_exposure.value;
					}
				}
				else if (flag)
				{
					components.m_timeOfDayVolumeComponenets.m_exposure.fixedExposure.value = Mathf.Lerp(components.m_timeOfDayVolumeComponenets.m_exposure.fixedExposure.value, m_generalExposure.Evaluate(time), overrideData.m_transitionTime);
				}
				else
				{
					components.m_timeOfDayVolumeComponenets.m_exposure.fixedExposure.value = m_generalExposure.Evaluate(time);
				}
			}
		}
		else
		{
			ApplyExposure(components, isDay, time, 0f, overrideData);
		}
		components.m_timeOfDayVolumeComponenets.m_contactShadows.active = true;
		components.m_timeOfDayVolumeComponenets.m_contactShadows.enable.value = m_useContactShadows;
		components.m_timeOfDayVolumeComponenets.m_contactShadows.maxDistance.value = Mathf.Clamp(m_contactShadowsDistance.Evaluate(time), 0.01f, float.MaxValue);
		components.m_timeOfDayVolumeComponenets.m_contactShadows.opacity.value = Mathf.Clamp01(m_contactShadowsOpacity.Evaluate(time));
		components.m_timeOfDayVolumeComponenets.m_microShadowing.active = true;
		components.m_timeOfDayVolumeComponenets.m_microShadowing.enable.value = m_useMicroShadows;
		components.m_timeOfDayVolumeComponenets.m_microShadowing.opacity.value = Mathf.Clamp01(m_microShadowOpacity.Evaluate(time));
		float num = m_ambientIntensity.Evaluate(time);
		float num2 = num;
		if (overrideData.m_isInVolue)
		{
			num2 = overrideData.m_settings.m_ambientIntensity.value;
		}
		components.m_timeOfDayVolumeComponenets.m_exposure.compensation.overrideState = true;
		if (!overrideData.m_isInVolue)
		{
			if (m_useSSGI && m_ambientSSGICompensation)
			{
				switch (m_compensationMode)
				{
				case CompensationMode.Both:
					components.m_timeOfDayVolumeComponenets.m_exposure.compensation.value = m_ambientCompensationExposure;
					break;
				case CompensationMode.DayOnly:
					if (isDay)
					{
						components.m_timeOfDayVolumeComponenets.m_exposure.compensation.value = m_ambientCompensationExposure;
					}
					else
					{
						components.m_timeOfDayVolumeComponenets.m_exposure.compensation.value = 0f;
					}
					break;
				case CompensationMode.NightOnly:
					if (!isDay)
					{
						components.m_timeOfDayVolumeComponenets.m_exposure.compensation.value = m_ambientCompensationExposure;
					}
					else
					{
						components.m_timeOfDayVolumeComponenets.m_exposure.compensation.value = 0f;
					}
					break;
				}
			}
			else
			{
				components.m_timeOfDayVolumeComponenets.m_exposure.compensation.value = 0f;
			}
		}
		if (!overrideData.m_isInVolue)
		{
			if (flag)
			{
				if (m_useSSGI)
				{
					components.m_timeOfDayVolumeComponenets.m_indirectLightingController.indirectDiffuseLightingMultiplier.value = Mathf.Lerp(components.m_timeOfDayVolumeComponenets.m_indirectLightingController.indirectDiffuseLightingMultiplier.value, num * (m_ambientIntensityMultiplier * GetNonSSGIAmbientDivider(isDay, rayTracing, rayTraceSettings)), overrideData.m_transitionTime);
				}
				else
				{
					components.m_timeOfDayVolumeComponenets.m_indirectLightingController.indirectDiffuseLightingMultiplier.value = Mathf.Lerp(components.m_timeOfDayVolumeComponenets.m_indirectLightingController.indirectDiffuseLightingMultiplier.value, num * (m_ambientIntensityMultiplier * GetNonSSGIAmbientDivider(isDay, rayTracing, rayTraceSettings)), overrideData.m_transitionTime);
				}
				components.m_timeOfDayVolumeComponenets.m_indirectLightingController.reflectionLightingMultiplier.value = Mathf.Lerp(components.m_timeOfDayVolumeComponenets.m_indirectLightingController.reflectionLightingMultiplier.value, m_ambientReflectionIntensity.Evaluate(time) * GetReflectionAmbientMultiplier(isDay, rayTracing, rayTraceSettings), overrideData.m_transitionTime);
			}
			else
			{
				components.m_timeOfDayVolumeComponenets.m_indirectLightingController.indirectDiffuseLightingMultiplier.value = num * (m_ambientIntensityMultiplier * GetNonSSGIAmbientDivider(isDay, rayTracing, rayTraceSettings));
				components.m_timeOfDayVolumeComponenets.m_indirectLightingController.reflectionLightingMultiplier.value = m_ambientReflectionIntensity.Evaluate(time) * GetReflectionAmbientMultiplier(isDay, rayTracing, rayTraceSettings);
				components.m_timeOfDayVolumeComponenets.m_indirectLightingController.reflectionProbeIntensityMultiplier.value = m_planarReflectionIntensity.Evaluate(time);
			}
			return;
		}
		if (overrideData.m_settings.m_ambientIntensity.overrideState)
		{
			if (flag)
			{
				if (m_useSSGI)
				{
					components.m_timeOfDayVolumeComponenets.m_indirectLightingController.indirectDiffuseLightingMultiplier.value = Mathf.Lerp(components.m_timeOfDayVolumeComponenets.m_indirectLightingController.indirectDiffuseLightingMultiplier.value, num2 * m_ambientIntensityMultiplier, overrideData.m_transitionTime);
				}
				else
				{
					components.m_timeOfDayVolumeComponenets.m_indirectLightingController.indirectDiffuseLightingMultiplier.value = Mathf.Lerp(components.m_timeOfDayVolumeComponenets.m_indirectLightingController.indirectDiffuseLightingMultiplier.value, num2 * (m_ambientIntensityMultiplier * GetNonSSGIAmbientDivider(isDay, rayTracing, rayTraceSettings)), overrideData.m_transitionTime);
				}
			}
			else if (m_useSSGI)
			{
				components.m_timeOfDayVolumeComponenets.m_indirectLightingController.indirectDiffuseLightingMultiplier.value = num2 * m_ambientIntensityMultiplier;
			}
			else
			{
				components.m_timeOfDayVolumeComponenets.m_indirectLightingController.indirectDiffuseLightingMultiplier.value = num2 * (m_ambientIntensityMultiplier * GetNonSSGIAmbientDivider(isDay, rayTracing, rayTraceSettings));
			}
		}
		else if (flag)
		{
			if (m_useSSGI)
			{
				components.m_timeOfDayVolumeComponenets.m_indirectLightingController.indirectDiffuseLightingMultiplier.value = Mathf.Lerp(components.m_timeOfDayVolumeComponenets.m_indirectLightingController.indirectDiffuseLightingMultiplier.value, num * m_ambientIntensityMultiplier, overrideData.m_transitionTime);
			}
			else
			{
				components.m_timeOfDayVolumeComponenets.m_indirectLightingController.indirectDiffuseLightingMultiplier.value = Mathf.Lerp(components.m_timeOfDayVolumeComponenets.m_indirectLightingController.indirectDiffuseLightingMultiplier.value, num * (m_ambientIntensityMultiplier * GetNonSSGIAmbientDivider(isDay, rayTracing, rayTraceSettings)), overrideData.m_transitionTime);
			}
		}
		else if (m_useSSGI)
		{
			components.m_timeOfDayVolumeComponenets.m_indirectLightingController.indirectDiffuseLightingMultiplier.value = num * m_ambientIntensityMultiplier;
		}
		else
		{
			components.m_timeOfDayVolumeComponenets.m_indirectLightingController.indirectDiffuseLightingMultiplier.value = num * (m_ambientIntensityMultiplier * GetNonSSGIAmbientDivider(isDay, rayTracing, rayTraceSettings));
		}
		if (overrideData.m_settings.m_ambientReflectionIntensity.overrideState)
		{
			if (flag)
			{
				if (m_useSSGI)
				{
					components.m_timeOfDayVolumeComponenets.m_indirectLightingController.reflectionLightingMultiplier.value = Mathf.Lerp(components.m_timeOfDayVolumeComponenets.m_indirectLightingController.reflectionLightingMultiplier.value, overrideData.m_settings.m_ambientReflectionIntensity.value, overrideData.m_transitionTime);
				}
				else
				{
					components.m_timeOfDayVolumeComponenets.m_indirectLightingController.reflectionLightingMultiplier.value = Mathf.Lerp(components.m_timeOfDayVolumeComponenets.m_indirectLightingController.reflectionLightingMultiplier.value, overrideData.m_settings.m_ambientReflectionIntensity.value * GetReflectionAmbientMultiplier(isDay, rayTracing, rayTraceSettings), overrideData.m_transitionTime);
				}
			}
			else if (m_useSSGI)
			{
				components.m_timeOfDayVolumeComponenets.m_indirectLightingController.reflectionLightingMultiplier.value = overrideData.m_settings.m_ambientReflectionIntensity.value;
			}
			else
			{
				components.m_timeOfDayVolumeComponenets.m_indirectLightingController.reflectionLightingMultiplier.value = overrideData.m_settings.m_ambientReflectionIntensity.value * GetReflectionAmbientMultiplier(isDay, rayTracing, rayTraceSettings);
			}
		}
		else if (flag)
		{
			if (m_useSSGI)
			{
				components.m_timeOfDayVolumeComponenets.m_indirectLightingController.reflectionLightingMultiplier.value = Mathf.Lerp(components.m_timeOfDayVolumeComponenets.m_indirectLightingController.reflectionLightingMultiplier.value, m_ambientReflectionIntensity.Evaluate(time), overrideData.m_transitionTime);
			}
			else
			{
				components.m_timeOfDayVolumeComponenets.m_indirectLightingController.reflectionLightingMultiplier.value = Mathf.Lerp(components.m_timeOfDayVolumeComponenets.m_indirectLightingController.reflectionLightingMultiplier.value, m_ambientReflectionIntensity.Evaluate(time) * GetReflectionAmbientMultiplier(isDay, rayTracing, rayTraceSettings), overrideData.m_transitionTime);
			}
		}
		else if (m_useSSGI)
		{
			components.m_timeOfDayVolumeComponenets.m_indirectLightingController.reflectionLightingMultiplier.value = m_ambientReflectionIntensity.Evaluate(time);
		}
		else
		{
			components.m_timeOfDayVolumeComponenets.m_indirectLightingController.reflectionLightingMultiplier.value = m_ambientReflectionIntensity.Evaluate(time) * GetReflectionAmbientMultiplier(isDay, rayTracing, rayTraceSettings);
		}
	}

	public bool ValidateFog()
	{
		if (m_fogColor == null)
		{
			return false;
		}
		if (m_fogDistance == null)
		{
			return false;
		}
		if (m_fogHeight == null)
		{
			return false;
		}
		if (m_volumetricFogDistance == null)
		{
			return false;
		}
		if (m_volumetricFogAnisotropy == null)
		{
			return false;
		}
		if (m_volumetricFogSliceDistributionUniformity == null)
		{
			return false;
		}
		if (m_localFogMultiplier == null)
		{
			return false;
		}
		if (m_fogDensity == null)
		{
			return false;
		}
		return true;
	}

	public void ApplyFogSettings(HDRPTimeOfDayComponents components, float time, out Color currrentFogColor, out float currentFogDistance)
	{
		currrentFogColor = Color.white;
		currentFogDistance = 150f;
		components.m_localVolumetricFog.parameters.meanFreePath = m_fogDensity.Evaluate(time) / m_globalFogMultiplier;
		currentFogDistance = components.m_localVolumetricFog.parameters.meanFreePath;
		components.m_localVolumetricFog.parameters.albedo = m_fogColor.Evaluate(time) * m_localFogMultiplier.Evaluate(time);
		components.m_localVolumetricFog.parameters.size = new Vector3(m_localFogSize, m_localFogSize, m_localFogSize);
		currrentFogColor = components.m_localVolumetricFog.parameters.albedo;
		components.m_timeOfDayVolumeComponenets.m_fog.active = m_useFog;
		components.m_localVolumetricFog.enabled = m_useFog;
		components.m_timeOfDayVolumeComponenets.m_fog.albedo.value = m_fogColor.Evaluate(time);
		components.m_timeOfDayVolumeComponenets.m_fog.meanFreePath.value = m_fogDistance.Evaluate(time) / m_globalFogDistanceMultiplier;
		float num = m_fogHeight.Evaluate(time) * m_globalFogHeightMultiplier;
		components.m_timeOfDayVolumeComponenets.m_fog.baseHeight.value = num;
		components.m_timeOfDayVolumeComponenets.m_fog.maximumHeight.value = num * 2f;
		components.m_timeOfDayVolumeComponenets.m_fog.depthExtent.value = m_volumetricFogDistance.Evaluate(time);
		if (m_useFogAnisotropyOverride)
		{
			components.m_timeOfDayVolumeComponenets.m_fog.anisotropy.value = m_volumetricFogAnisotropy.Evaluate(time);
		}
		else
		{
			components.m_timeOfDayVolumeComponenets.m_fog.anisotropy.value = 0f;
		}
		components.m_timeOfDayVolumeComponenets.m_fog.sliceDistributionUniformity.value = m_volumetricFogSliceDistributionUniformity.Evaluate(time);
		components.m_timeOfDayVolumeComponenets.m_fog.quality.value = (int)m_fogQuality;
		components.m_timeOfDayVolumeComponenets.m_fog.enableVolumetricFog.value = m_enableVolumetricFog;
		if (m_useDenoising)
		{
			switch (m_denoisingQuality)
			{
			case GeneralQuality.Low:
				components.m_timeOfDayVolumeComponenets.m_fog.denoisingMode.value = FogDenoisingMode.Reprojection;
				break;
			case GeneralQuality.Medium:
				components.m_timeOfDayVolumeComponenets.m_fog.denoisingMode.value = FogDenoisingMode.Gaussian;
				break;
			case GeneralQuality.High:
				components.m_timeOfDayVolumeComponenets.m_fog.denoisingMode.value = FogDenoisingMode.Both;
				break;
			}
		}
		else
		{
			components.m_timeOfDayVolumeComponenets.m_fog.denoisingMode.value = FogDenoisingMode.None;
		}
	}

	public bool ValidateShadows()
	{
		if (m_shadowDistance == null)
		{
			return false;
		}
		if (m_shadowTransmissionMultiplier == null)
		{
			return false;
		}
		return true;
	}

	public void ApplyShadowSettings(HDRPTimeOfDayComponents components, float time, OverrideDataInfo overrideData, bool isDay)
	{
		components.m_timeOfDayVolumeComponenets.m_shadows.directionalTransmissionMultiplier.value = m_shadowTransmissionMultiplier.Evaluate(time);
		components.m_timeOfDayVolumeComponenets.m_shadows.cascadeShadowSplitCount.value = Mathf.Clamp(m_shadowCascadeCount, 1, 4);
		if (m_shadowCascadeFadeLength.Count == 3)
		{
			components.m_timeOfDayVolumeComponenets.m_shadows.cascadeShadowSplit0.value = m_shadowCascadeFadeLength[0];
			components.m_timeOfDayVolumeComponenets.m_shadows.cascadeShadowSplit1.value = m_shadowCascadeFadeLength[1];
			components.m_timeOfDayVolumeComponenets.m_shadows.cascadeShadowSplit2.value = m_shadowCascadeFadeLength[2];
		}
		else
		{
			Debug.Log("Shadow cascade count needs to be a length of at least 3 to be applied.");
		}
		bool flag = overrideData.m_transitionTime < 1f;
		float num = m_shadowDistanceMultiplier;
		if (!isDay)
		{
			num = m_shadowDistanceMultiplierNight;
		}
		if (!overrideData.m_isInVolue)
		{
			if (flag)
			{
				components.m_timeOfDayVolumeComponenets.m_shadows.maxShadowDistance.value = Mathf.Lerp(components.m_timeOfDayVolumeComponenets.m_shadows.maxShadowDistance.value, m_shadowDistance.Evaluate(time) * num, overrideData.m_transitionTime);
			}
			else
			{
				components.m_timeOfDayVolumeComponenets.m_shadows.maxShadowDistance.value = m_shadowDistance.Evaluate(time) * num;
			}
		}
		else if (overrideData.m_settings.m_shadowDistanceMultiplier.overrideState)
		{
			if (flag)
			{
				components.m_timeOfDayVolumeComponenets.m_shadows.maxShadowDistance.value = Mathf.Lerp(components.m_timeOfDayVolumeComponenets.m_shadows.maxShadowDistance.value, m_shadowDistance.Evaluate(time) * overrideData.m_settings.m_shadowDistanceMultiplier.value, overrideData.m_transitionTime);
			}
			else
			{
				components.m_timeOfDayVolumeComponenets.m_shadows.maxShadowDistance.value = m_shadowDistance.Evaluate(time) * overrideData.m_settings.m_shadowDistanceMultiplier.value;
			}
		}
		else if (flag)
		{
			components.m_timeOfDayVolumeComponenets.m_shadows.maxShadowDistance.value = Mathf.Lerp(components.m_timeOfDayVolumeComponenets.m_shadows.maxShadowDistance.value, m_shadowDistance.Evaluate(time) * num, overrideData.m_transitionTime);
		}
		else
		{
			components.m_timeOfDayVolumeComponenets.m_shadows.maxShadowDistance.value = m_shadowDistance.Evaluate(time) * num;
		}
	}

	public bool ValidateClouds()
	{
		if (m_cloudOpacity == null)
		{
			return false;
		}
		if (m_cloudTintColor == null)
		{
			return false;
		}
		if (m_cloudExposure == null)
		{
			return false;
		}
		if (m_cloudWindDirection == null)
		{
			return false;
		}
		if (m_cloudWindSpeed == null)
		{
			return false;
		}
		if (m_cloudShadowOpacity == null)
		{
			return false;
		}
		if (m_cloudShadowColor == null)
		{
			return false;
		}
		if (m_cloudLayerAOpacityR == null)
		{
			return false;
		}
		if (m_cloudLayerAOpacityG == null)
		{
			return false;
		}
		if (m_cloudLayerAOpacityB == null)
		{
			return false;
		}
		if (m_cloudLayerAOpacityA == null)
		{
			return false;
		}
		if (m_cloudLayerBOpacityR == null)
		{
			return false;
		}
		if (m_cloudLayerBOpacityG == null)
		{
			return false;
		}
		if (m_cloudLayerBOpacityB == null)
		{
			return false;
		}
		if (m_cloudLayerBOpacityA == null)
		{
			return false;
		}
		if (m_volumetricDensityMultiplier == null)
		{
			return false;
		}
		if (m_volumetricDensityCurve == null)
		{
			return false;
		}
		if (m_volumetricShapeFactor == null)
		{
			return false;
		}
		if (m_volumetricShapeScale == null)
		{
			return false;
		}
		if (m_volumetricErosionFactor == null)
		{
			return false;
		}
		if (m_volumetricErosionScale == null)
		{
			return false;
		}
		if (m_volumetricErosionCurve == null)
		{
			return false;
		}
		if (m_volumetricAmbientOcclusionCurve == null)
		{
			return false;
		}
		if (m_volumetricAmbientLightProbeDimmer == null)
		{
			return false;
		}
		if (m_volumetricSunLightDimmer == null)
		{
			return false;
		}
		if (m_volumetricErosionOcclusion == null)
		{
			return false;
		}
		if (m_volumetricScatteringTint == null)
		{
			return false;
		}
		if (m_volumetricPowderEffectIntensity == null)
		{
			return false;
		}
		if (m_volumetricMultiScattering == null)
		{
			return false;
		}
		if (m_volumetricCloudShadowOpacity == null)
		{
			return false;
		}
		return true;
	}

	public float ApplyCloudSettings(HDRPTimeOfDayComponents components, float time)
	{
		components.m_timeOfDayVolumeComponenets.m_volumetricClouds.cloudPreset.value = m_cloudPresets;
		components.m_timeOfDayVolumeComponenets.m_volumetricClouds.localClouds.value = m_useLocalClouds;
		components.m_timeOfDayVolumeComponenets.m_volumetricClouds.densityMultiplier.value = m_volumetricDensityMultiplier.Evaluate(time);
		components.m_timeOfDayVolumeComponenets.m_volumetricClouds.shapeFactor.value = m_volumetricShapeFactor.Evaluate(time);
		components.m_timeOfDayVolumeComponenets.m_volumetricClouds.shapeScale.value = m_volumetricShapeScale.Evaluate(time);
		components.m_timeOfDayVolumeComponenets.m_volumetricClouds.erosionFactor.value = m_volumetricErosionFactor.Evaluate(time);
		components.m_timeOfDayVolumeComponenets.m_volumetricClouds.erosionScale.value = m_volumetricErosionScale.Evaluate(time);
		components.m_timeOfDayVolumeComponenets.m_volumetricClouds.erosionNoiseType.value = m_erosionNoiseType;
		components.m_timeOfDayVolumeComponenets.m_volumetricClouds.customDensityCurve.value = m_volumetricDensityCurve;
		components.m_timeOfDayVolumeComponenets.m_volumetricClouds.customErosionCurve.value = m_volumetricErosionCurve;
		components.m_timeOfDayVolumeComponenets.m_volumetricClouds.customAmbientOcclusionCurve.value = m_volumetricAmbientOcclusionCurve;
		components.m_timeOfDayVolumeComponenets.m_volumetricClouds.lowestCloudAltitude.value = m_volumetricLowestCloudAltitude.Evaluate(time) * m_volumetricCloudHeightMultiplier;
		components.m_timeOfDayVolumeComponenets.m_volumetricClouds.cloudThickness.value = m_volumetricCloudThickness.Evaluate(time);
		components.m_timeOfDayVolumeComponenets.m_volumetricClouds.ambientLightProbeDimmer.value = m_volumetricAmbientLightProbeDimmer.Evaluate(time);
		components.m_timeOfDayVolumeComponenets.m_volumetricClouds.sunLightDimmer.value = m_volumetricSunLightDimmer.Evaluate(time);
		components.m_timeOfDayVolumeComponenets.m_volumetricClouds.erosionOcclusion.value = m_volumetricErosionOcclusion.Evaluate(time);
		components.m_timeOfDayVolumeComponenets.m_volumetricClouds.scatteringTint.value = m_volumetricScatteringTint.Evaluate(time);
		components.m_timeOfDayVolumeComponenets.m_volumetricClouds.powderEffectIntensity.value = m_volumetricPowderEffectIntensity.Evaluate(time);
		components.m_timeOfDayVolumeComponenets.m_volumetricClouds.multiScattering.value = m_volumetricMultiScattering.Evaluate(time);
		components.m_timeOfDayVolumeComponenets.m_volumetricClouds.shadows.value = m_volumetricCloudShadows;
		if (m_volumetricCloudShadows)
		{
			components.m_timeOfDayVolumeComponenets.m_volumetricClouds.shadowResolution.value = m_volumetricCloudShadowResolution;
			components.m_timeOfDayVolumeComponenets.m_volumetricClouds.shadowOpacity.value = m_volumetricCloudShadowOpacity.Evaluate(time);
		}
		components.m_timeOfDayVolumeComponenets.m_cloudLayer.layers.value = (CloudMapMode)m_cloudLayers;
		switch (m_cloudResolution)
		{
		case CloudResolution.Resolution256:
			components.m_timeOfDayVolumeComponenets.m_cloudLayer.resolution.value = UnityEngine.Rendering.HighDefinition.CloudResolution.CloudResolution256;
			break;
		case CloudResolution.Resolution512:
			components.m_timeOfDayVolumeComponenets.m_cloudLayer.resolution.value = UnityEngine.Rendering.HighDefinition.CloudResolution.CloudResolution512;
			break;
		case CloudResolution.Resolution1024:
			components.m_timeOfDayVolumeComponenets.m_cloudLayer.resolution.value = UnityEngine.Rendering.HighDefinition.CloudResolution.CloudResolution1024;
			break;
		case CloudResolution.Resolution2048:
			components.m_timeOfDayVolumeComponenets.m_cloudLayer.resolution.value = UnityEngine.Rendering.HighDefinition.CloudResolution.CloudResolution2048;
			break;
		case CloudResolution.Resolution4096:
			components.m_timeOfDayVolumeComponenets.m_cloudLayer.resolution.value = UnityEngine.Rendering.HighDefinition.CloudResolution.CloudResolution4096;
			break;
		case CloudResolution.Resolution8192:
			components.m_timeOfDayVolumeComponenets.m_cloudLayer.resolution.value = UnityEngine.Rendering.HighDefinition.CloudResolution.CloudResolution8192;
			break;
		}
		components.m_timeOfDayVolumeComponenets.m_cloudLayer.opacity.value = m_cloudOpacity.Evaluate(time);
		components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerA.castShadows.value = m_useCloudShadows;
		components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerA.lighting.value = m_cloudLighting;
		components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerB.castShadows.value = m_useCloudShadows;
		components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerB.lighting.value = m_cloudLighting;
		components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerA.tint.value = m_cloudTintColor.Evaluate(time);
		components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerB.tint.value = m_cloudTintColor.Evaluate(time);
		components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerA.exposure.value = m_cloudExposure.Evaluate(time);
		components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerB.exposure.value = m_cloudExposure.Evaluate(time);
		components.m_timeOfDayVolumeComponenets.m_cloudLayer.shadowMultiplier.value = m_cloudShadowOpacity.Evaluate(time);
		components.m_timeOfDayVolumeComponenets.m_cloudLayer.shadowTint.value = m_cloudShadowColor.Evaluate(time);
		switch (m_cloudLayerAChannel)
		{
		case CloudLayerChannelMode.R:
			components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerA.opacityR.value = m_cloudLayerAOpacityR.Evaluate(time);
			components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerA.opacityG.value = 0f;
			components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerA.opacityB.value = 0f;
			components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerA.opacityA.value = 0f;
			break;
		case CloudLayerChannelMode.G:
			components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerA.opacityG.value = m_cloudLayerAOpacityR.Evaluate(time);
			components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerA.opacityR.value = 0f;
			components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerA.opacityB.value = 0f;
			components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerA.opacityA.value = 0f;
			break;
		case CloudLayerChannelMode.B:
			components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerA.opacityB.value = m_cloudLayerAOpacityR.Evaluate(time);
			components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerA.opacityR.value = 0f;
			components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerA.opacityG.value = 0f;
			components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerA.opacityA.value = 0f;
			break;
		case CloudLayerChannelMode.A:
			components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerA.opacityA.value = m_cloudLayerAOpacityR.Evaluate(time);
			components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerA.opacityR.value = 0f;
			components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerA.opacityG.value = 0f;
			components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerA.opacityB.value = 0f;
			break;
		}
		switch (m_cloudLayerBChannel)
		{
		case CloudLayerChannelMode.R:
			components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerB.opacityR.value = m_cloudLayerBOpacityR.Evaluate(time);
			components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerB.opacityG.value = 0f;
			components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerB.opacityB.value = 0f;
			components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerB.opacityA.value = 0f;
			break;
		case CloudLayerChannelMode.G:
			components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerB.opacityG.value = m_cloudLayerBOpacityR.Evaluate(time);
			components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerB.opacityR.value = 0f;
			components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerB.opacityB.value = 0f;
			components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerB.opacityA.value = 0f;
			break;
		case CloudLayerChannelMode.B:
			components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerB.opacityB.value = m_cloudLayerBOpacityR.Evaluate(time);
			components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerB.opacityR.value = 0f;
			components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerB.opacityG.value = 0f;
			components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerB.opacityA.value = 0f;
			break;
		case CloudLayerChannelMode.A:
			components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerB.opacityA.value = m_cloudLayerBOpacityR.Evaluate(time);
			components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerB.opacityR.value = 0f;
			components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerB.opacityG.value = 0f;
			components.m_timeOfDayVolumeComponenets.m_cloudLayer.layerB.opacityB.value = 0f;
			break;
		}
		float num = Mathf.Clamp01(m_cloudWindDirection.Evaluate(time)) * 360f;
		components.m_timeOfDayVolumeComponenets.m_visualEnvironment.windOrientation.value = num;
		components.m_timeOfDayVolumeComponenets.m_visualEnvironment.windSpeed.value = m_cloudWindSpeed.Evaluate(time);
		Vector3 eulerAngles = components.m_windZone.transform.eulerAngles;
		eulerAngles.y = num;
		components.m_windZone.transform.eulerAngles = eulerAngles;
		return components.m_timeOfDayVolumeComponenets.m_cloudLayer.opacity.value;
	}

	public bool ValidateSunLensFlare()
	{
		if (m_sunLensFlareProfile.m_lensFlareData == null)
		{
			return false;
		}
		if (m_sunLensFlareProfile.m_intensity == null)
		{
			return false;
		}
		if (m_sunLensFlareProfile.m_scale == null)
		{
			return false;
		}
		return true;
	}

	public bool ValidateMoonLensFlare()
	{
		if (m_moonLensFlareProfile.m_lensFlareData == null)
		{
			return false;
		}
		if (m_moonLensFlareProfile.m_intensity == null)
		{
			return false;
		}
		if (m_moonLensFlareProfile.m_scale == null)
		{
			return false;
		}
		return true;
	}

	public void ApplyLensFlare(HDRPTimeOfDayComponents componenets, float time, bool isDay)
	{
		LensFlareComponentSRP lensFlareComponentSRP = (isDay ? componenets.m_sunLensFlare : componenets.m_moonLensFlare);
		if (isDay)
		{
			lensFlareComponentSRP.enabled = m_sunLensFlareProfile.m_useLensFlare;
			componenets.m_moonLensFlare.enabled = false;
			if (m_sunLensFlareProfile.m_useLensFlare)
			{
				lensFlareComponentSRP.lensFlareData = m_sunLensFlareProfile.m_lensFlareData;
				lensFlareComponentSRP.intensity = m_sunLensFlareProfile.m_intensity.Evaluate(time);
				lensFlareComponentSRP.scale = m_sunLensFlareProfile.m_scale.Evaluate(time);
				lensFlareComponentSRP.useOcclusion = m_sunLensFlareProfile.m_enableOcclusion;
				lensFlareComponentSRP.occlusionRadius = m_sunLensFlareProfile.m_occlusionRadius;
				lensFlareComponentSRP.sampleCount = (uint)m_sunLensFlareProfile.m_sampleCount;
				lensFlareComponentSRP.occlusionOffset = m_sunLensFlareProfile.m_occlusionOffset;
				lensFlareComponentSRP.allowOffScreen = m_sunLensFlareProfile.m_allowOffScreen;
			}
		}
		else
		{
			lensFlareComponentSRP.enabled = m_moonLensFlareProfile.m_useLensFlare;
			componenets.m_sunLensFlare.enabled = false;
			if (m_moonLensFlareProfile.m_useLensFlare)
			{
				lensFlareComponentSRP.lensFlareData = m_moonLensFlareProfile.m_lensFlareData;
				lensFlareComponentSRP.intensity = m_moonLensFlareProfile.m_intensity.Evaluate(time);
				lensFlareComponentSRP.scale = m_moonLensFlareProfile.m_scale.Evaluate(time);
				lensFlareComponentSRP.useOcclusion = m_moonLensFlareProfile.m_enableOcclusion;
				lensFlareComponentSRP.occlusionRadius = m_moonLensFlareProfile.m_occlusionRadius;
				lensFlareComponentSRP.sampleCount = (uint)m_moonLensFlareProfile.m_sampleCount;
				lensFlareComponentSRP.occlusionOffset = m_moonLensFlareProfile.m_occlusionOffset;
				lensFlareComponentSRP.allowOffScreen = m_moonLensFlareProfile.m_allowOffScreen;
			}
		}
	}

	private float LerpFloat(float startingValue, float endValue, float time)
	{
		return Mathf.Lerp(startingValue, endValue, time);
	}

	private Color LerpColor(Color startingValue, Color endValue, float time)
	{
		return Color.Lerp(startingValue, endValue, time);
	}
}
