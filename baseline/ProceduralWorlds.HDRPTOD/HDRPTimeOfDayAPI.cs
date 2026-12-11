using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace ProceduralWorlds.HDRPTOD;

public class HDRPTimeOfDayAPI
{
	public static HDRPTimeOfDay GetTimeOfDay()
	{
		return HDRPTimeOfDay.Instance;
	}

	public static void RefreshTimeOfDay()
	{
		if (IsPresent(out var timeOfDay))
		{
			timeOfDay.ProcessTimeOfDay();
		}
	}

	public static void SetAntiAliasing(HDAdditionalCameraData.AntialiasingMode aaMode, AntiAliasingQuality aaQuality = AntiAliasingQuality.High)
	{
		if (IsPresent(out var timeOfDay))
		{
			timeOfDay.m_cameraSettings.m_antialiasingMode = aaMode;
			timeOfDay.m_cameraSettings.m_antiAliasingQuality = aaQuality;
			timeOfDay.ApplyCameraSettings();
		}
	}

	public static HDAdditionalCameraData.AntialiasingMode GetAntialiasingMode()
	{
		if (IsPresent(out var timeOfDay))
		{
			return timeOfDay.m_cameraSettings.m_antialiasingMode;
		}
		return HDAdditionalCameraData.AntialiasingMode.None;
	}

	public static void SetOverallQuality(GeneralQuality overallQuality)
	{
		if (IsPresent(out var timeOfDay) && timeOfDay.TimeOfDayProfile != null && timeOfDay.TimeOfDayPostFxProfile != null)
		{
			timeOfDay.TimeOfDayProfile.TimeOfDayData.m_fogQuality = overallQuality;
			timeOfDay.TimeOfDayProfile.TimeOfDayData.m_denoisingQuality = overallQuality;
			timeOfDay.TimeOfDayProfile.TimeOfDayData.m_ssgiQuality = overallQuality;
			timeOfDay.TimeOfDayProfile.TimeOfDayData.m_ssrQuality = overallQuality;
			timeOfDay.TimeOfDayPostFxProfile.TimeOfDayPostFXData.m_postProcessingQuality = overallQuality;
		}
	}

	public static void SetTODBoolFunction(bool value, TODAPISetFunctions functionCall, GlobalCloudType enabledCloudType = GlobalCloudType.Both)
	{
		if (!IsPresent(out var timeOfDay))
		{
			return;
		}
		switch (functionCall)
		{
		case TODAPISetFunctions.SSGI:
			timeOfDay.TimeOfDayProfile.TimeOfDayData.m_useSSGI = value;
			break;
		case TODAPISetFunctions.SSR:
			timeOfDay.TimeOfDayProfile.TimeOfDayData.m_useSSR = value;
			break;
		case TODAPISetFunctions.ContactShadows:
			timeOfDay.TimeOfDayProfile.TimeOfDayData.m_useContactShadows = value;
			break;
		case TODAPISetFunctions.MicroShadows:
			timeOfDay.TimeOfDayProfile.TimeOfDayData.m_useMicroShadows = value;
			break;
		case TODAPISetFunctions.SunShadows:
			timeOfDay.TimeOfDayProfile.TimeOfDayData.m_enableSunShadows = value;
			break;
		case TODAPISetFunctions.MoonShadows:
			timeOfDay.TimeOfDayProfile.TimeOfDayData.m_enableMoonShadows = value;
			break;
		case TODAPISetFunctions.EnableClouds:
			if (value)
			{
				timeOfDay.TimeOfDayProfile.TimeOfDayData.m_globalCloudType = enabledCloudType;
			}
			else
			{
				timeOfDay.TimeOfDayProfile.TimeOfDayData.m_globalCloudType = GlobalCloudType.None;
			}
			break;
		case TODAPISetFunctions.SunLensFlare:
			timeOfDay.TimeOfDayProfile.TimeOfDayData.m_sunLensFlareProfile.m_useLensFlare = value;
			break;
		case TODAPISetFunctions.MoonLensFlare:
			timeOfDay.TimeOfDayProfile.TimeOfDayData.m_moonLensFlareProfile.m_useLensFlare = value;
			break;
		case TODAPISetFunctions.ProbeSystem:
			timeOfDay.EnableReflectionProbeSync = value;
			break;
		}
	}

	public static bool GetTODBoolFunction(TODAPISetFunctions functionCall, GlobalCloudType enabledCloudType = GlobalCloudType.Both)
	{
		if (IsPresent(out var timeOfDay))
		{
			switch (functionCall)
			{
			case TODAPISetFunctions.SSGI:
				return timeOfDay.TimeOfDayProfile.TimeOfDayData.m_useSSGI;
			case TODAPISetFunctions.SSR:
				return timeOfDay.TimeOfDayProfile.TimeOfDayData.m_useSSR;
			case TODAPISetFunctions.ContactShadows:
				return timeOfDay.TimeOfDayProfile.TimeOfDayData.m_useContactShadows;
			case TODAPISetFunctions.MicroShadows:
				return timeOfDay.TimeOfDayProfile.TimeOfDayData.m_useMicroShadows;
			case TODAPISetFunctions.SunShadows:
				return timeOfDay.TimeOfDayProfile.TimeOfDayData.m_enableSunShadows;
			case TODAPISetFunctions.MoonShadows:
				return timeOfDay.TimeOfDayProfile.TimeOfDayData.m_enableMoonShadows;
			case TODAPISetFunctions.EnableClouds:
				return timeOfDay.TimeOfDayProfile.TimeOfDayData.m_globalCloudType != GlobalCloudType.None;
			case TODAPISetFunctions.SunLensFlare:
				return timeOfDay.TimeOfDayProfile.TimeOfDayData.m_sunLensFlareProfile.m_useLensFlare;
			case TODAPISetFunctions.MoonLensFlare:
				return timeOfDay.TimeOfDayProfile.TimeOfDayData.m_moonLensFlareProfile.m_useLensFlare;
			case TODAPISetFunctions.ProbeSystem:
				return timeOfDay.EnableReflectionProbeSync;
			}
		}
		return false;
	}

	public static void SetCameraRenderDistance(float value)
	{
		if (IsPresent(out var timeOfDay))
		{
			timeOfDay.m_cameraSettings.m_farClipPlane = value;
			timeOfDay.ApplyCameraSettings();
		}
	}

	public static float GetCameraRenderDistance()
	{
		if (IsPresent(out var timeOfDay))
		{
			return timeOfDay.m_cameraSettings.m_farClipPlane;
		}
		return 20000f;
	}

	public static void SetReflectionProbeSystemRenderState(bool value)
	{
		if (IsPresent(out var timeOfDay))
		{
			timeOfDay.EnableReflectionProbeSync = value;
		}
	}

	public static void StartWeather(int weatherProfileIndex)
	{
		if (IsPresent(out var timeOfDay) && weatherProfileIndex != -1 && weatherProfileIndex <= timeOfDay.WeatherProfiles.Count - 1 && weatherProfileIndex >= 0)
		{
			timeOfDay.StartWeather(weatherProfileIndex);
		}
	}

	public static int GetWeatherIDByName(string name)
	{
		if (IsPresent(out var timeOfDay))
		{
			for (int i = 0; i < timeOfDay.WeatherProfiles.Count; i++)
			{
				if (timeOfDay.WeatherProfiles[i].WeatherData.m_weatherName.Contains(name))
				{
					return i;
				}
			}
		}
		return -1;
	}

	public static void StopWeather(bool instant = false)
	{
		if (IsPresent(out var timeOfDay))
		{
			timeOfDay.StopWeather(instant);
		}
	}

	public static bool WeatherActive()
	{
		if (IsPresent(out var timeOfDay))
		{
			return timeOfDay.WeatherActive();
		}
		return false;
	}

	public static float GetCurrentTime()
	{
		if (IsPresent(out var timeOfDay))
		{
			return timeOfDay.TimeOfDay;
		}
		return -1f;
	}

	public static void SetCurrentTime(float time, bool is0To1 = false)
	{
		if (IsPresent(out var timeOfDay))
		{
			if (is0To1)
			{
				timeOfDay.TimeOfDay = Mathf.Clamp(time * 24f, 0f, 24f);
			}
			else
			{
				timeOfDay.TimeOfDay = Mathf.Clamp(time, 0f, 24f);
			}
		}
	}

	public static void RefreshExposure()
	{
		if (IsPresent(out var timeOfDay))
		{
			timeOfDay.RefreshExposure();
		}
	}

	public static void SetDirection(float direction)
	{
		if (IsPresent(out var timeOfDay))
		{
			timeOfDay.DirectionY = direction;
		}
	}

	public static void SetPostProcessingState(bool state)
	{
		if (IsPresent(out var timeOfDay))
		{
			timeOfDay.UsePostFX = state;
		}
	}

	public static void SetAmbientAudioState(bool state)
	{
		if (IsPresent(out var timeOfDay))
		{
			timeOfDay.UseAmbientAudio = state;
		}
	}

	public static void SetUnderwaterState(bool state, UnderwaterOverrideSystemType mode)
	{
		if (IsPresent(out var timeOfDay))
		{
			timeOfDay.TimeOfDayProfile.UnderwaterOverrideData.m_useOverrides = state;
			timeOfDay.TimeOfDayProfile.UnderwaterOverrideData.m_systemType = mode;
		}
	}

	public static void SetWeatherState(bool state)
	{
		if (IsPresent(out var timeOfDay))
		{
			timeOfDay.UseWeatherFX = state;
		}
	}

	public static void SetGlobalShadowMultiplier(float value)
	{
		if (IsPresent(out var timeOfDay) && timeOfDay.TimeOfDayProfile != null)
		{
			timeOfDay.TimeOfDayProfile.TimeOfDayData.m_shadowDistanceMultiplier = value;
			RefreshTimeOfDay();
		}
	}

	public static float GetGlobalShadowMultiplier()
	{
		if (IsPresent(out var timeOfDay) && timeOfDay.TimeOfDayProfile != null)
		{
			return timeOfDay.TimeOfDayProfile.TimeOfDayData.m_shadowDistanceMultiplier;
		}
		return 1f;
	}

	public static void SetGlobalFogMultiplier(float value)
	{
		if (IsPresent(out var timeOfDay) && timeOfDay.TimeOfDayProfile != null)
		{
			timeOfDay.TimeOfDayProfile.TimeOfDayData.m_globalFogMultiplier = value;
			RefreshTimeOfDay();
		}
	}

	public static float GetGlobalFogMultiplier()
	{
		if (IsPresent(out var timeOfDay) && timeOfDay.TimeOfDayProfile != null)
		{
			return timeOfDay.TimeOfDayProfile.TimeOfDayData.m_globalFogMultiplier;
		}
		return 1f;
	}

	public static void SetGlobalSunMultiplier(float value)
	{
		if (IsPresent(out var timeOfDay) && timeOfDay.TimeOfDayProfile != null)
		{
			timeOfDay.TimeOfDayProfile.TimeOfDayData.m_globalLightMultiplier = value;
			RefreshTimeOfDay();
		}
	}

	public static float GetGlobalSunMultiplier()
	{
		if (IsPresent(out var timeOfDay) && timeOfDay.TimeOfDayProfile != null)
		{
			return timeOfDay.TimeOfDayProfile.TimeOfDayData.m_globalLightMultiplier;
		}
		return 1f;
	}

	public static void SetAutoUpdateMultiplier(bool autoUpdate, float value)
	{
		if (IsPresent(out var timeOfDay) && timeOfDay.TimeOfDayProfile != null)
		{
			timeOfDay.m_enableTimeOfDaySystem = autoUpdate;
			timeOfDay.m_timeOfDayMultiplier = value;
		}
	}

	public static void GetAutoUpdateMultiplier(out bool autoUpdate, out float value)
	{
		autoUpdate = false;
		value = 1f;
		if (IsPresent(out var timeOfDay) && timeOfDay.TimeOfDayProfile != null)
		{
			autoUpdate = timeOfDay.m_enableTimeOfDaySystem;
			value = timeOfDay.m_timeOfDayMultiplier;
		}
	}

	public static bool ValidateRayTracingEnabled(bool isEnabled)
	{
		if (IsPresent(out var timeOfDay) && timeOfDay.UseRayTracing && GraphicsSettings.renderPipelineAsset != null)
		{
			HDRenderPipelineAsset hDRenderPipelineAsset = (HDRenderPipelineAsset)GraphicsSettings.renderPipelineAsset;
			if (hDRenderPipelineAsset != null)
			{
				if (!hDRenderPipelineAsset.currentPlatformRenderPipelineSettings.supportRayTracing)
				{
					Debug.LogWarning("You have enabled ray tracing in time of day but the current render pipeline asset does not support ray tracing please enable it in the pipeline asset.");
				}
				return hDRenderPipelineAsset.currentPlatformRenderPipelineSettings.supportRayTracing;
			}
		}
		return false;
	}

	public static void SetCloudSettings(Vector2 minMax, float cloudThickness = -1f)
	{
		if (!IsPresent(out var timeOfDay))
		{
			return;
		}
		HDRPTimeOfDayProfile timeOfDayProfile = timeOfDay.TimeOfDayProfile;
		if (timeOfDayProfile != null)
		{
			Keyframe[] array = new Keyframe[3];
			array[0].value = minMax.x;
			array[0].time = 0f;
			array[1].value = minMax.y;
			array[1].time = 0.5f;
			array[2].value = minMax.x;
			array[2].time = 1f;
			timeOfDayProfile.TimeOfDayData.m_volumetricLowestCloudAltitude = new AnimationCurve(array);
			if (cloudThickness != -1f)
			{
				timeOfDayProfile.TimeOfDayData.m_volumetricCloudThickness = AnimationCurve.Constant(0f, 1f, cloudThickness);
			}
			timeOfDay.RefreshTimeOfDay();
		}
	}

	public static void SetRayTracingOption(bool value, RayTracingFunction option, GeneralQuality quality = GeneralQuality.Low)
	{
		if (!IsPresent(out var timeOfDay) || !ValidateRayTracingEnabled(timeOfDay.UseRayTracing) || !(timeOfDay != null) || !(timeOfDay != null))
		{
			return;
		}
		HDRPTimeOfDayProfile timeOfDayProfile = timeOfDay.TimeOfDayProfile;
		if (!(timeOfDayProfile != null))
		{
			return;
		}
		switch (option)
		{
		case RayTracingFunction.ScreenSpaceGlobalIllumination:
			timeOfDayProfile.RayTracingSettings.m_rayTraceSSGI = value;
			timeOfDayProfile.RayTracingSettings.m_ssgiQuality = quality;
			break;
		case RayTracingFunction.ScreenSpaceReflections:
			timeOfDayProfile.RayTracingSettings.m_rayTraceSSR = value;
			timeOfDayProfile.RayTracingSettings.m_ssrQuality = quality;
			break;
		case RayTracingFunction.AmbientOcclusion:
			timeOfDayProfile.RayTracingSettings.m_rayTraceAmbientOcclusion = value;
			timeOfDayProfile.RayTracingSettings.m_aoQuality = quality;
			break;
		case RayTracingFunction.RecursiveRendering:
			timeOfDayProfile.RayTracingSettings.m_recursiveRendering = value;
			break;
		case RayTracingFunction.SubSurfaceScattering:
			timeOfDayProfile.RayTracingSettings.m_rayTraceSubSurfaceScattering = value;
			switch (quality)
			{
			case GeneralQuality.Low:
				timeOfDayProfile.RayTracingSettings.m_subSurfaceScatteringSampleCount = 2;
				break;
			case GeneralQuality.Medium:
				timeOfDayProfile.RayTracingSettings.m_subSurfaceScatteringSampleCount = 4;
				break;
			case GeneralQuality.High:
				timeOfDayProfile.RayTracingSettings.m_subSurfaceScatteringSampleCount = 8;
				break;
			}
			break;
		case RayTracingFunction.Shadows:
			timeOfDayProfile.RayTracingSettings.m_rayTraceShadows = value;
			timeOfDayProfile.RayTracingSettings.m_shadowsQuality = quality;
			break;
		}
		HDRPTimeOfDayRayTracingUtils.ApplyRayTracingSettings(timeOfDay.GetTODComponents(), timeOfDayProfile.RayTracingSettings, timeOfDay);
	}

	public static void SetOverallRayTracingMode(RayTracingOverallQuality quality)
	{
		if (!IsPresent(out var timeOfDay))
		{
			return;
		}
		HDRPTimeOfDayProfile timeOfDayProfile = timeOfDay.TimeOfDayProfile;
		if (timeOfDayProfile != null)
		{
			timeOfDayProfile.RayTracingSettings.RTGlobalQualitySettings.CurrentQuality = quality;
			switch (quality)
			{
			case RayTracingOverallQuality.Off:
				timeOfDayProfile.RayTracingSettings.m_rayTraceSSGI = false;
				timeOfDayProfile.RayTracingSettings.m_ssgiQuality = GeneralQuality.Low;
				timeOfDayProfile.RayTracingSettings.m_rayTraceSSR = false;
				timeOfDayProfile.RayTracingSettings.m_ssrQuality = GeneralQuality.Low;
				timeOfDayProfile.RayTracingSettings.m_rayTraceAmbientOcclusion = false;
				timeOfDayProfile.RayTracingSettings.m_aoQuality = GeneralQuality.Medium;
				timeOfDayProfile.RayTracingSettings.m_recursiveRendering = false;
				timeOfDayProfile.RayTracingSettings.m_rayTraceSubSurfaceScattering = false;
				timeOfDayProfile.RayTracingSettings.m_subSurfaceScatteringSampleCount = 2;
				timeOfDayProfile.RayTracingSettings.m_rayTraceShadows = false;
				timeOfDayProfile.RayTracingSettings.m_shadowsQuality = GeneralQuality.Low;
				break;
			case RayTracingOverallQuality.PerformancePlus:
				timeOfDayProfile.RayTracingSettings.m_rayTraceSSGI = false;
				timeOfDayProfile.RayTracingSettings.m_ssgiQuality = GeneralQuality.Low;
				timeOfDayProfile.RayTracingSettings.m_rayTraceSSR = true;
				timeOfDayProfile.RayTracingSettings.m_ssrQuality = GeneralQuality.Low;
				timeOfDayProfile.RayTracingSettings.m_rayTraceAmbientOcclusion = true;
				timeOfDayProfile.RayTracingSettings.m_aoQuality = GeneralQuality.Medium;
				timeOfDayProfile.RayTracingSettings.m_recursiveRendering = false;
				timeOfDayProfile.RayTracingSettings.m_rayTraceSubSurfaceScattering = false;
				timeOfDayProfile.RayTracingSettings.m_subSurfaceScatteringSampleCount = 2;
				timeOfDayProfile.RayTracingSettings.m_rayTraceShadows = false;
				timeOfDayProfile.RayTracingSettings.m_shadowsQuality = GeneralQuality.Low;
				break;
			case RayTracingOverallQuality.Performance:
				timeOfDayProfile.RayTracingSettings.m_rayTraceSSGI = true;
				timeOfDayProfile.RayTracingSettings.m_ssgiQuality = GeneralQuality.Low;
				timeOfDayProfile.RayTracingSettings.m_rayTraceSSR = true;
				timeOfDayProfile.RayTracingSettings.m_ssrQuality = GeneralQuality.Medium;
				timeOfDayProfile.RayTracingSettings.m_rayTraceAmbientOcclusion = true;
				timeOfDayProfile.RayTracingSettings.m_aoQuality = GeneralQuality.High;
				timeOfDayProfile.RayTracingSettings.m_recursiveRendering = false;
				timeOfDayProfile.RayTracingSettings.m_rayTraceSubSurfaceScattering = false;
				timeOfDayProfile.RayTracingSettings.m_subSurfaceScatteringSampleCount = 2;
				timeOfDayProfile.RayTracingSettings.m_rayTraceShadows = false;
				timeOfDayProfile.RayTracingSettings.m_shadowsQuality = GeneralQuality.Low;
				break;
			case RayTracingOverallQuality.Quality:
				timeOfDayProfile.RayTracingSettings.m_rayTraceSSGI = true;
				timeOfDayProfile.RayTracingSettings.m_ssgiQuality = GeneralQuality.Medium;
				timeOfDayProfile.RayTracingSettings.m_rayTraceSSR = true;
				timeOfDayProfile.RayTracingSettings.m_ssrQuality = GeneralQuality.High;
				timeOfDayProfile.RayTracingSettings.m_rayTraceAmbientOcclusion = true;
				timeOfDayProfile.RayTracingSettings.m_aoQuality = GeneralQuality.High;
				timeOfDayProfile.RayTracingSettings.m_recursiveRendering = false;
				timeOfDayProfile.RayTracingSettings.m_rayTraceSubSurfaceScattering = true;
				timeOfDayProfile.RayTracingSettings.m_subSurfaceScatteringSampleCount = 2;
				timeOfDayProfile.RayTracingSettings.m_rayTraceShadows = false;
				timeOfDayProfile.RayTracingSettings.m_shadowsQuality = GeneralQuality.Low;
				break;
			}
			HDRPTimeOfDayRayTracingUtils.ApplyRayTracingSettings(timeOfDay.GetTODComponents(), timeOfDayProfile.RayTracingSettings, timeOfDay);
			timeOfDay.RefreshTimeOfDay();
		}
	}

	public static void SetShadowResolution(LightShadowResolutionQuality shadowResolution)
	{
		if (IsPresent(out var timeOfDay))
		{
			timeOfDay.SetLightShadowQuality(shadowResolution);
		}
	}

	public static void SetLightingRenderQuality(GeneralQuality overallQuality)
	{
		switch (overallQuality)
		{
		case GeneralQuality.Low:
			SetShadowResolution(LightShadowResolutionQuality.Medium);
			SetTODBoolFunction(value: false, TODAPISetFunctions.SSGI);
			SetTODBoolFunction(value: false, TODAPISetFunctions.SSR);
			SetTODBoolFunction(value: false, TODAPISetFunctions.ContactShadows);
			SetTODBoolFunction(value: false, TODAPISetFunctions.ProbeSystem);
			break;
		case GeneralQuality.Medium:
			SetShadowResolution(LightShadowResolutionQuality.High);
			SetTODBoolFunction(value: false, TODAPISetFunctions.SSGI);
			SetTODBoolFunction(value: true, TODAPISetFunctions.SSR);
			SetTODBoolFunction(value: true, TODAPISetFunctions.ContactShadows);
			SetTODBoolFunction(value: true, TODAPISetFunctions.ProbeSystem);
			break;
		case GeneralQuality.High:
			SetShadowResolution(LightShadowResolutionQuality.Ultra);
			SetTODBoolFunction(value: true, TODAPISetFunctions.SSGI);
			SetTODBoolFunction(value: true, TODAPISetFunctions.SSR);
			SetTODBoolFunction(value: true, TODAPISetFunctions.ContactShadows);
			SetTODBoolFunction(value: true, TODAPISetFunctions.ProbeSystem);
			break;
		}
		RefreshTimeOfDay();
	}

	public static void SetCameraFrameOverride(FrameSettingsField frameSettings, bool value)
	{
		if (IsPresent(out var timeOfDay))
		{
			timeOfDay.SetCameraFrameOverride(frameSettings, value);
		}
	}

	public static bool RayTracingSSGIActive()
	{
		if (IsPresent(out var timeOfDay) && timeOfDay.UseRayTracing)
		{
			HDRPTimeOfDayProfile timeOfDayProfile = timeOfDay.TimeOfDayProfile;
			if (timeOfDayProfile != null)
			{
				if (!Application.isPlaying)
				{
					if (timeOfDayProfile.RayTracingSettings.m_renderInEditMode)
					{
						return timeOfDayProfile.RayTracingSettings.m_rayTraceSSGI;
					}
					return false;
				}
				return timeOfDayProfile.RayTracingSettings.m_rayTraceSSGI;
			}
		}
		return false;
	}

	public static void SetGraphicSettingsLightAndShadowCulling(bool cullLights, bool cullShadows)
	{
	}

	private static bool IsPresent(out HDRPTimeOfDay timeOfDay)
	{
		timeOfDay = HDRPTimeOfDay.Instance;
		return timeOfDay != null;
	}

	public static Transform GetCamera()
	{
		Camera main = Camera.main;
		if (main != null)
		{
			return main.transform;
		}
		Camera[] array = Object.FindObjectsOfType<Camera>();
		if (array.Length != 0)
		{
			Camera[] array2 = array;
			foreach (Camera camera in array2)
			{
				if (camera.isActiveAndEnabled)
				{
					return camera.transform;
				}
			}
		}
		return null;
	}

	public static Vector3 CreateVector3FromFloat(float value)
	{
		return new Vector3(value, value, value);
	}

	public static float GetLargestBoundsSizeValue(Bounds bounds)
	{
		float num = -1f;
		for (int i = 0; i < 3; i++)
		{
			switch (i)
			{
			case 0:
				if (bounds.size.x > num)
				{
					num = bounds.size.x;
				}
				break;
			case 1:
				if (bounds.size.y > num)
				{
					num = bounds.size.y;
				}
				break;
			case 2:
				if (bounds.size.z > num)
				{
					num = bounds.size.z;
				}
				break;
			}
		}
		return num;
	}
}
