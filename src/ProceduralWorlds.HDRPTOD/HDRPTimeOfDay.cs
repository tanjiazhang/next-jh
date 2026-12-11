using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cinemachine;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.VFX;

namespace ProceduralWorlds.HDRPTOD;

[ExecuteAlways]
public class HDRPTimeOfDay : MonoBehaviour
{
	[SerializeField]
	private static HDRPTimeOfDay m_instance;

	[SerializeField]
	private Transform m_player;

	[SerializeField]
	private Transform m_volumeOverrideTransform;

	[SerializeField]
	private HDRPTimeOfDayProfile m_timeOfDayProfile;

	[SerializeField]
	private bool m_incrementalUpdate;

	[SerializeField]
	private int m_incrementalFrameCount = 25;

	[SerializeField]
	private bool m_usePostFX = true;

	[SerializeField]
	private HDRPTimeOfDayPostFXProfile m_timeOfDayPostFxProfile;

	[SerializeField]
	private TimeOfDayDebugSettings m_debugSettings = new TimeOfDayDebugSettings();

	[SerializeField]
	private HDRPTimeOfDayReflectionProbeProfile m_reflectionProbeProfile;

	[SerializeField]
	private float m_timeOfDay = 11f;

	[SerializeField]
	private float m_directionY;

	[SerializeField]
	private bool m_useRayTracing;

	[SerializeField]
	private bool m_refreshOverrideVolume;

	[SerializeField]
	private bool m_useOverrideVolumes;

	[SerializeField]
	private bool m_autoOrganizeOverrideVolumes;

	[SerializeField]
	private bool m_useWeatherFX;

	[SerializeField]
	private List<HDRPTimeOfDayWeatherProfile> m_weatherProfiles = new List<HDRPTimeOfDayWeatherProfile>();

	[SerializeField]
	private bool m_useAmbientAudio = true;

	[SerializeField]
	private HDRPTimeOfDayAmbientProfile m_audioProfile;

	[SerializeField]
	private bool m_enableReflectionProbeSync = true;

	[SerializeField]
	private bool m_useAdditionalReflectionProbes = true;

	[SerializeField]
	private ProbeRenderMode m_probeRenderMode = ProbeRenderMode.Sky;

	[SerializeField]
	private float m_probeRenderDistance = 5000f;

	[SerializeField]
	private HDRPTimeOfDaySeasonProfile m_seasonProfile;

	[SerializeField]
	private bool m_usingCinemachine = true;

	[SerializeField]
	private bool m_useMaterialSync = true;

	[SerializeField]
	private bool m_useLightSync = true;

	[SerializeField]
	private HDRPTimeOfDayPresetProfile m_presetProfile;

	public bool m_reflectionProbeSettings;

	public bool m_overrideVolumeSettings;

	public bool m_lightSourceOverride;

	public bool m_enableSeasons = true;

	public bool m_enableTimeOfDaySystem;

	public float m_timeOfDayMultiplier = 1f;

	public Vector2 m_randomWeatherTimer = new Vector2(120f, 400f);

	public Dictionary<int, HDRPTimeOfDayOverrideVolume> m_overrideVolumes = new Dictionary<int, HDRPTimeOfDayOverrideVolume>();

	public int m_overrideVolumeCount = -1;

	public bool m_resetWeatherShaderProperty = true;

	public bool m_instantWeatherStop = true;

	public bool m_avoidSameRandomWeather = true;

	public CameraSettings m_cameraSettings = new CameraSettings();

	public bool m_ignoreRealtimeGICheck;

	[SerializeField]
	private float m_savedTODTime = 8f;

	[SerializeField]
	private List<GameObject> m_disableItems = new List<GameObject>();

	[SerializeField]
	private bool m_rayTracingSetup;

	[SerializeField]
	private HDRPTimeOfDayComponents Components = new HDRPTimeOfDayComponents();

	[SerializeField]
	private Color m_currentFogColor = Color.white;

	[SerializeField]
	private float m_currentLocalFogDistance = 100f;

	private int m_currentIncrementalFrameCount;

	private float m_autoExposureLerpTimer;

	private bool m_autoExposureLerpEnabled;

	private float m_autoExposureStartMinValue;

	private float m_autoExposureEndMinValue;

	private float m_autoExposureStartMaxValue;

	private float m_autoExposureEndMaxValue;

	private float m_autoExposureTransitionDuration;

	public InteriorControllerManagerData m_interiorControllerData = new InteriorControllerManagerData();

	private HDRPTimeOfDayInteriorController m_currentInteriorController;

	public List<HDRPTimeOfDayLightComponent> m_lightComponenets = new List<HDRPTimeOfDayLightComponent>();

	private bool m_lastIsNightValue;

	private List<RTLightOptimization> m_rtLightOptimizations = new List<RTLightOptimization>();

	public List<HDRPTimeOfDayMaterialSync> m_materialSyncs = new List<HDRPTimeOfDayMaterialSync>();

	public List<HDRPTimeOfDayAdditionalProbe> m_additionalProbes = new List<HDRPTimeOfDayAdditionalProbe>();

	public LightProbeGeneratorSettings m_lightProbeSettings = new LightProbeGeneratorSettings();

	public List<HDRPTimeOfDayLightProbeVolume> m_lightProbeVolumes = new List<HDRPTimeOfDayLightProbeVolume>();

	public List<HDRPTimeOfDayLightProbeIncludeVolume> m_lightProbeIncludeVolumes = new List<HDRPTimeOfDayLightProbeIncludeVolume>();

	[SerializeField]
	private AudioSource m_ambientSourceA;

	[SerializeField]
	private AudioSource m_ambientSourceB;

	private bool m_hasBeenSetupCorrectly;

	private bool m_validating;

	private HDRPTimeOfDayOverrideVolume m_lastOverrideVolume;

	private OverrideDataInfo m_overrideVolumeData = new OverrideDataInfo();

	private bool m_audioInitilized;

	[SerializeField]
	private GameObject m_volumeMasterParent;

	[SerializeField]
	private GameObject m_volumeDayParent;

	[SerializeField]
	private GameObject m_volumeNightParent;

	public List<IHDRPWeatherVFX> m_additionalWeatherVFX = new List<IHDRPWeatherVFX>();

	private bool m_weatherIsActive;

	private float m_currentRandomWeatherTimer;

	private float m_weatherDurationTimer;

	private float m_currentWeatherTransitionDuration;

	private int m_selectedActiveWeatherProfile = -1;

	private HDRPTimeOfDayWeatherProfile m_selectedWeatherProfileAsset;

	private int m_lastSelectedWeatherProfile = -1;

	private bool m_resetDuration;

	private IHDRPWeatherVFX m_weatherVFX;

	private float m_lastCloudLayerOpacity;

	private int m_currentValidateCheckerFrames;

	private float m_audioBlendTimer;

	private bool m_weatherVFXStillPlaying;

	private bool m_resetAdditionalSystems;

	private bool m_isUnderwater;

	private List<VisualEffect> m_underwaterVisualEffects = new List<VisualEffect>();

	[SerializeField]
	private float CurrentTime;

	[SerializeField]
	private bool IsDay;

	private const string ComponentsPrefabName = "Time Of Day Components.prefab";

	private const string TimeOfDayDefaultsProfileName = "Defaults Profile.asset";

	private const int ValidateCheckerFrameLimit = 500;

	public static HDRPTimeOfDay Instance => m_instance;

	public Transform Player
	{
		get
		{
			return m_player;
		}
		set
		{
			m_player = value;
			UpdatePlayerTransform();
		}
	}

	public Transform VolumeOverrideTransform
	{
		get
		{
			return m_volumeOverrideTransform;
		}
		set
		{
			if (m_volumeOverrideTransform != value)
			{
				m_volumeOverrideTransform = value;
				if (m_useOverrideVolumes)
				{
					m_overrideVolumeData.m_isInVolue = CheckOverrideVolumes();
				}
			}
		}
	}

	public HDRPTimeOfDayProfile TimeOfDayProfile
	{
		get
		{
			return m_timeOfDayProfile;
		}
		set
		{
			if (m_timeOfDayProfile != value)
			{
				m_timeOfDayProfile = value;
				ProcessTimeOfDay();
			}
		}
	}

	public bool IncrementalUpdate
	{
		get
		{
			return m_incrementalUpdate;
		}
		set
		{
			if (m_incrementalUpdate != value)
			{
				m_incrementalUpdate = value;
				m_currentIncrementalFrameCount = 0;
			}
		}
	}

	public int IncrementalFrameCount
	{
		get
		{
			return m_incrementalFrameCount;
		}
		set
		{
			m_incrementalFrameCount = Mathf.Clamp(value, 1, int.MaxValue);
		}
	}

	public bool UsePostFX
	{
		get
		{
			return m_usePostFX;
		}
		set
		{
			if (m_usePostFX != value)
			{
				m_usePostFX = value;
				ProcessTimeOfDay();
				SetPostProcessingActive(value);
			}
		}
	}

	public HDRPTimeOfDayPostFXProfile TimeOfDayPostFxProfile
	{
		get
		{
			return m_timeOfDayPostFxProfile;
		}
		set
		{
			if (m_timeOfDayPostFxProfile != value)
			{
				m_timeOfDayPostFxProfile = value;
				ProcessTimeOfDay();
			}
		}
	}

	public TimeOfDayDebugSettings DebugSettings
	{
		get
		{
			return m_debugSettings;
		}
		set
		{
			if (m_debugSettings != value)
			{
				m_debugSettings = value;
			}
		}
	}

	public HDRPTimeOfDayReflectionProbeProfile ReflectionProbeProfile
	{
		get
		{
			return m_reflectionProbeProfile;
		}
		set
		{
			if (m_reflectionProbeProfile != value)
			{
				m_reflectionProbeProfile = value;
				SetReflectionProbeProfile();
			}
		}
	}

	public float TimeOfDay
	{
		get
		{
			return m_timeOfDay;
		}
		set
		{
			if (m_timeOfDay != value)
			{
				m_timeOfDay = Mathf.Clamp(value, 0f, 24f);
				ProcessTimeOfDay();
				ProcessLightSyncComponenets(overrideApply: false);
				if (!DebugSettings.m_simulate)
				{
					m_savedTODTime = value;
				}
			}
		}
	}

	public float DirectionY
	{
		get
		{
			return m_directionY;
		}
		set
		{
			if (m_directionY != value)
			{
				m_directionY = Mathf.Clamp(value, 0f, 360f);
				ProcessTimeOfDay();
			}
		}
	}

	public bool UseRayTracing
	{
		get
		{
			return m_useRayTracing;
		}
		set
		{
			if (m_useRayTracing != value)
			{
				m_useRayTracing = value;
				m_rayTracingSetup = SetupRayTracing(value);
				HDRPTimeOfDayAPI.ValidateRayTracingEnabled(value);
			}
		}
	}

	public bool RefreshOverrideVolume
	{
		get
		{
			return m_refreshOverrideVolume;
		}
		set
		{
			if (value)
			{
				m_overrideVolumeData.m_isInVolue = CheckOverrideVolumes();
				m_overrideVolumeData.m_transitionTime = 0f;
				RefreshTimeOfDay();
			}
		}
	}

	public bool UseOverrideVolumes
	{
		get
		{
			return m_useOverrideVolumes;
		}
		set
		{
			if (m_useOverrideVolumes == value)
			{
				return;
			}
			m_useOverrideVolumes = value;
			if (value)
			{
				HDRPTimeOfDayOverrideVolumeController hDRPTimeOfDayOverrideVolumeController = GetComponent<HDRPTimeOfDayOverrideVolumeController>();
				if (hDRPTimeOfDayOverrideVolumeController == null)
				{
					hDRPTimeOfDayOverrideVolumeController = base.gameObject.AddComponent<HDRPTimeOfDayOverrideVolumeController>();
				}
				RefreshTimeOfDay();
				SetupAllOverrideVolumes();
				hDRPTimeOfDayOverrideVolumeController.CheckState(overrideApply: true);
				return;
			}
			m_overrideVolumeData.m_transitionTime = 0f;
			m_overrideVolumeData.m_isInVolue = false;
			HDRPTimeOfDayOverrideVolume[] array = UnityEngine.Object.FindObjectsOfType<HDRPTimeOfDayOverrideVolume>();
			if (array.Length != 0)
			{
				m_overrideVolumeData.m_isInVolue = false;
				m_overrideVolumeData.m_settings = null;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].RemoveLocalFogVolume();
				}
			}
		}
	}

	public bool AutoOrganizeOverrideVolumes
	{
		get
		{
			return m_autoOrganizeOverrideVolumes;
		}
		set
		{
			if (m_autoOrganizeOverrideVolumes != value)
			{
				m_autoOrganizeOverrideVolumes = value;
				if (value)
				{
					SortAllOverrideVolumes();
				}
			}
		}
	}

	public bool UseWeatherFX
	{
		get
		{
			return m_useWeatherFX;
		}
		set
		{
			if (m_useWeatherFX != value)
			{
				m_useWeatherFX = value;
				if (value)
				{
					CheckCloudSettingsForWeather();
				}
				else if (m_weatherIsActive && m_selectedActiveWeatherProfile != -1 && m_selectedActiveWeatherProfile < WeatherProfiles.Count - 1)
				{
					StopCurrentWeatherVFX(IsDay, ConvertTimeOfDay(), instant: true);
				}
			}
		}
	}

	public List<HDRPTimeOfDayWeatherProfile> WeatherProfiles
	{
		get
		{
			return m_weatherProfiles;
		}
		set
		{
			if (m_weatherProfiles != value)
			{
				m_weatherProfiles = value;
			}
		}
	}

	public bool UseAmbientAudio
	{
		get
		{
			return m_useAmbientAudio;
		}
		set
		{
			if (m_useAmbientAudio != value)
			{
				m_useAmbientAudio = value;
				SetupAmbientAudio();
			}
		}
	}

	public HDRPTimeOfDayAmbientProfile AudioProfile
	{
		get
		{
			return m_audioProfile;
		}
		set
		{
			if (m_audioProfile != value)
			{
				m_audioProfile = value;
				SetupAmbientAudio();
			}
		}
	}

	public bool EnableReflectionProbeSync
	{
		get
		{
			return m_enableReflectionProbeSync;
		}
		set
		{
			if (m_enableReflectionProbeSync == value)
			{
				return;
			}
			m_enableReflectionProbeSync = value;
			SetReflectionProbeSystem();
			foreach (HDRPTimeOfDayAdditionalProbe additionalProbe in m_additionalProbes)
			{
				if (value)
				{
					additionalProbe.EnableProbe();
				}
				else
				{
					additionalProbe.DisableProbe();
				}
			}
		}
	}

	public bool UseAdditionalReflectionProbes
	{
		get
		{
			return m_useAdditionalReflectionProbes;
		}
		set
		{
			if (m_useAdditionalReflectionProbes == value)
			{
				return;
			}
			m_useAdditionalReflectionProbes = value;
			foreach (HDRPTimeOfDayAdditionalProbe additionalProbe in m_additionalProbes)
			{
				if (value)
				{
					additionalProbe.EnableProbe();
				}
				else
				{
					additionalProbe.DisableProbe();
				}
			}
		}
	}

	public ProbeRenderMode ProbeRenderMode
	{
		get
		{
			return m_probeRenderMode;
		}
		set
		{
			if (m_probeRenderMode != value)
			{
				m_probeRenderMode = value;
				SetReflectionProbeSystem();
			}
		}
	}

	public float ProbeRenderDistance
	{
		get
		{
			return m_probeRenderDistance;
		}
		set
		{
			if (m_probeRenderDistance != value)
			{
				m_probeRenderDistance = value;
				SetReflectionProbeSystem();
			}
		}
	}

	public HDRPTimeOfDaySeasonProfile SeasonProfile
	{
		get
		{
			return m_seasonProfile;
		}
		set
		{
			if (m_seasonProfile != value)
			{
				m_seasonProfile = value;
				UpdateSeasons();
			}
		}
	}

	public bool UsingCinemachine
	{
		get
		{
			return m_usingCinemachine;
		}
		set
		{
			if (m_usingCinemachine != value)
			{
				m_usingCinemachine = value;
				BuildCinemachine();
			}
		}
	}

	public bool UseMaterialSync
	{
		get
		{
			return m_useMaterialSync;
		}
		set
		{
			if (m_useMaterialSync != value)
			{
				m_useMaterialSync = value;
				BuildMaterialSync(forceUpdate: true);
			}
		}
	}

	public bool UseLightSync
	{
		get
		{
			return m_useLightSync;
		}
		set
		{
			if (m_useLightSync != value)
			{
				m_useLightSync = value;
				ProcessLightSyncComponenets(overrideApply: true);
			}
		}
	}

	public HDRPTimeOfDayPresetProfile PresetProfile
	{
		get
		{
			return m_presetProfile;
		}
		set
		{
			if (m_presetProfile != value)
			{
				m_presetProfile = value;
				ApplyPresetProfile(value);
			}
		}
	}

	private void OnEnable()
	{
		Enable();
	}

	private void OnDisable()
	{
		Disable();
	}

	private void Update()
	{
		OnUpdate();
	}

	public Transform GetOverrideVolumeTransform()
	{
		Transform result = Player;
		if (VolumeOverrideTransform != null)
		{
			result = VolumeOverrideTransform;
		}
		return result;
	}

	public void StartExposureMinLerp(float startMin, float endMin, float startMax, float endMax, float duration, bool overrideApply = false)
	{
		if (!m_autoExposureLerpEnabled || overrideApply)
		{
			m_autoExposureLerpTimer = 0f;
			m_autoExposureStartMinValue = startMin;
			m_autoExposureStartMaxValue = startMax;
			m_autoExposureEndMinValue = endMin;
			m_autoExposureEndMaxValue = endMax;
			m_autoExposureTransitionDuration = duration;
			m_autoExposureLerpEnabled = true;
		}
	}

	public void SaveCurrentAsPreset()
	{
		if (PresetProfile == null)
		{
			HDRPTimeOfDayPresetManager instance = HDRPTimeOfDayPresetManager.Instance;
			if (instance != null)
			{
				PresetProfile = instance.PresetProfile;
			}
		}
		if (PresetProfile != null)
		{
			PresetProfile.CreatePreset(this);
		}
	}

	public void CleanupSceneMapID(int checkCount = 2, string mapIDObjectName = "SceneIDMap")
	{
		for (int i = 0; i < checkCount; i++)
		{
			GameObject gameObject = GameObject.Find(mapIDObjectName);
			if (gameObject != null)
			{
				Debug.Log(gameObject.name + " was successfully removed from the scene");
				UnityEngine.Object.DestroyImmediate(gameObject);
			}
		}
	}

	public void SetSeaLevel(float value)
	{
		if (TimeOfDayProfile != null)
		{
			TimeOfDayProfile.UnderwaterOverrideData.m_seaLevel = value;
		}
	}

	public void AddLightProbeVolume(HDRPTimeOfDayLightProbeVolume volume)
	{
		m_lightProbeVolumes.Add(volume);
	}

	public void RemoveLightProbeVolume(HDRPTimeOfDayLightProbeVolume volume)
	{
		m_lightProbeVolumes.Remove(volume);
	}

	public void AddLightProbeIncludeVolume(HDRPTimeOfDayLightProbeIncludeVolume volume)
	{
		m_lightProbeIncludeVolumes.Add(volume);
	}

	public void RemoveLightProbeIncludeVolume(HDRPTimeOfDayLightProbeIncludeVolume volume)
	{
		m_lightProbeIncludeVolumes.Remove(volume);
	}

	public void SetSkyGroundColor(Color color)
	{
		if (TimeOfDayProfile != null)
		{
			TimeOfDayProfile.TimeOfDayData.m_skyboxGroundColor = color;
			SetSkySettings(TimeOfDayProfile.TimeOfDayData.m_skyboxExposure, TimeOfDayProfile.TimeOfDayData.m_skyboxGroundColor);
			RefreshTimeOfDay();
		}
	}

	public void SetCloudQuality(CloudResolutionQuality cloudQuality)
	{
		if (Components.m_timeOfDayVolumeComponenets.m_volumetricClouds != null)
		{
			switch (cloudQuality)
			{
			case CloudResolutionQuality.Low:
				Components.m_timeOfDayVolumeComponenets.m_volumetricClouds.numPrimarySteps.value = 32;
				Components.m_timeOfDayVolumeComponenets.m_volumetricClouds.numLightSteps.value = 4;
				break;
			case CloudResolutionQuality.Medium:
				Components.m_timeOfDayVolumeComponenets.m_volumetricClouds.numPrimarySteps.value = 64;
				Components.m_timeOfDayVolumeComponenets.m_volumetricClouds.numLightSteps.value = 8;
				break;
			case CloudResolutionQuality.High:
				Components.m_timeOfDayVolumeComponenets.m_volumetricClouds.numPrimarySteps.value = 128;
				Components.m_timeOfDayVolumeComponenets.m_volumetricClouds.numLightSteps.value = 16;
				break;
			case CloudResolutionQuality.VeryHigh:
				Components.m_timeOfDayVolumeComponenets.m_volumetricClouds.numPrimarySteps.value = 256;
				Components.m_timeOfDayVolumeComponenets.m_volumetricClouds.numLightSteps.value = 24;
				break;
			case CloudResolutionQuality.Ultra:
				Components.m_timeOfDayVolumeComponenets.m_volumetricClouds.numPrimarySteps.value = 512;
				Components.m_timeOfDayVolumeComponenets.m_volumetricClouds.numLightSteps.value = 24;
				break;
			case CloudResolutionQuality.Cinematic:
				Components.m_timeOfDayVolumeComponenets.m_volumetricClouds.numPrimarySteps.value = 1024;
				Components.m_timeOfDayVolumeComponenets.m_volumetricClouds.numLightSteps.value = 32;
				break;
			}
		}
		RefreshTimeOfDay();
	}

	public void SetReflectionProbeProfile()
	{
		if (Components.m_reflectionProbeManager != null)
		{
			Components.m_reflectionProbeManager.Profile = ReflectionProbeProfile;
			Components.m_reflectionProbeManager.Refresh(HDRPTimeOfDayAPI.RayTracingSSGIActive());
		}
	}

	public void SetReflectionProbeProfile(HDRPTimeOfDayReflectionProbeProfile profile)
	{
		if (Components.m_reflectionProbeManager != null)
		{
			ReflectionProbeProfile = profile;
		}
	}

	public void GetMainLightSources(out Light sun, out Light moon)
	{
		if (Components == null)
		{
			sun = null;
			moon = null;
		}
		else
		{
			sun = Components.m_sunLight;
			moon = Components.m_moonLight;
		}
	}

	public Camera GetMainCamera()
	{
		return Components.m_camera;
	}

	public Camera GetMainCamera(out HDAdditionalCameraData data)
	{
		data = Components.m_cameraData;
		return Components.m_camera;
	}

	public void SetPlanetPosition(Vector3 position, float yOverride = -6378100f)
	{
		if (Components.m_timeOfDayVolumeComponenets.m_physicallyBasedSky != null)
		{
			Vector3 value = position;
			value.y = yOverride;
			Components.m_timeOfDayVolumeComponenets.m_physicallyBasedSky.planetCenterPosition.value = value;
		}
	}

	public bool AddMaterialSync(HDRPTimeOfDayMaterialSync sync)
	{
		m_materialSyncs.Add(sync);
		return IsDayTime();
	}

	public void RemoveMaterialSync(HDRPTimeOfDayMaterialSync sync)
	{
		m_materialSyncs.Remove(sync);
	}

	public bool IsSSGIEnabled()
	{
		if (m_timeOfDayProfile.RayTracingSettings.m_rayTraceSSGI || m_timeOfDayProfile.TimeOfDayData.m_useSSGI)
		{
			return true;
		}
		return false;
	}

	public void SetWindSpeed(float value)
	{
		if (Components.m_windZone != null)
		{
			Components.m_windZone.windMain = value;
		}
	}

	public void SetCameraFrameOverride(FrameSettingsField frameSettings, bool value)
	{
		if (m_hasBeenSetupCorrectly)
		{
			Components.m_cameraData.customRenderingSettings = true;
			Components.m_cameraData.renderingPathCustomFrameSettingsOverrideMask.mask[(uint)frameSettings] = true;
			Components.m_cameraData.renderingPathCustomFrameSettings.SetEnabled(frameSettings, value);
		}
	}

	public void SetLightShadowQuality(LightShadowResolutionQuality shadowResolution)
	{
		int level = (int)shadowResolution;
		Components.m_sunLightData.shadowResolution.level = level;
		level = -1;
		if (level < 0)
		{
			level = 0;
		}
		Components.m_moonLightData.shadowResolution.level = level;
	}

	public void SetLODBiasOverride(float value)
	{
		if (Components.m_cameraData != null)
		{
			Components.m_cameraData.renderingPathCustomFrameSettings.SetEnabled(FrameSettingsField.LODBias, value: true);
			Components.m_cameraData.renderingPathCustomFrameSettings.SetEnabled(FrameSettingsField.LODBiasMode, value: true);
			Components.m_cameraData.renderingPathCustomFrameSettings.lodBiasMode = LODBiasMode.ScaleQualitySettings;
			Components.m_cameraData.renderingPathCustomFrameSettings.lodBias = value;
		}
	}

	public void ApplyCameraSettings()
	{
		m_cameraSettings.ApplyCameraSettings(Components.m_cameraData, Components.m_camera);
	}

	public bool IsRayTracingSetup()
	{
		return m_rayTracingSetup;
	}

	public void AddLightSyncComponent(HDRPTimeOfDayLightComponent component)
	{
		m_lightComponenets.Add(component);
	}

	public void RemoveLightSyncComponent(HDRPTimeOfDayLightComponent component)
	{
		m_lightComponenets.Remove(component);
	}

	public void SetCurrentIncrimentalFrameValue(int value)
	{
		m_currentIncrementalFrameCount = value;
	}

	public void ShowDebugLog(string message, DebugLogType type)
	{
		if (DebugSettings.m_showDebugLogs)
		{
			switch (type)
			{
			case DebugLogType.Log:
				Debug.Log(message);
				break;
			case DebugLogType.Warning:
				Debug.LogWarning(message);
				break;
			case DebugLogType.Error:
				Debug.LogError(message);
				break;
			}
		}
	}

	public HDRPTimeOfDayComponents GetTODComponents()
	{
		return Components;
	}

	public void UpdateReflectionProbeSystem()
	{
		if (!m_enableReflectionProbeSync)
		{
			return;
		}
		Components.m_reflectionProbeManager.Refresh(HDRPTimeOfDayAPI.RayTracingSSGIActive());
		if (!m_useAdditionalReflectionProbes)
		{
			return;
		}
		foreach (HDRPTimeOfDayAdditionalProbe additionalProbe in m_additionalProbes)
		{
			additionalProbe.Refresh(HDRPTimeOfDayAPI.RayTracingSSGIActive());
		}
	}

	public void UpdateMaterialSyncSystem()
	{
		if (!UseMaterialSync || m_materialSyncs.Count <= 0)
		{
			return;
		}
		foreach (HDRPTimeOfDayMaterialSync materialSync in m_materialSyncs)
		{
			materialSync.Process(IsDay);
		}
	}

	public void AddAdditionalProbe(HDRPTimeOfDayAdditionalProbe probe)
	{
		m_additionalProbes.Add(probe);
	}

	public void RemoveAdditionalProbe(HDRPTimeOfDayAdditionalProbe probe)
	{
		m_additionalProbes.Remove(probe);
	}

	public bool WeatherActive()
	{
		return m_weatherIsActive;
	}

	public bool WeatherActive(out HDRPTimeOfDayWeatherProfile activeWeatherProfileAsset)
	{
		activeWeatherProfileAsset = null;
		if (m_weatherIsActive)
		{
			activeWeatherProfileAsset = m_selectedWeatherProfileAsset;
		}
		return m_weatherIsActive;
	}

	public void StartWeather(int weatherProfile)
	{
		if (m_weatherIsActive)
		{
			Debug.Log("A weather system is currently active, weather blending from one to another is not yet supported. Please call StopWeather() and then start a new weather effect once the weather effect has finished.");
			return;
		}
		m_selectedActiveWeatherProfile = weatherProfile;
		m_selectedWeatherProfileAsset = m_weatherProfiles[m_selectedActiveWeatherProfile];
		m_currentRandomWeatherTimer = 0f;
		m_currentWeatherTransitionDuration = 0f;
		if (weatherProfile >= 0 && weatherProfile > m_weatherProfiles.Count - 1)
		{
			return;
		}
		if (m_selectedWeatherProfileAsset == null)
		{
			ShowDebugLog("Weather profile at " + weatherProfile + " is null.", DebugLogType.Error);
			return;
		}
		m_weatherVFXStillPlaying = true;
		m_weatherIsActive = true;
		m_weatherDurationTimer = UnityEngine.Random.Range(m_selectedWeatherProfileAsset.WeatherData.m_weatherDuration.x, m_selectedWeatherProfileAsset.WeatherData.m_weatherDuration.y);
		WeatherEffectsData weatherFXData = m_selectedWeatherProfileAsset.WeatherFXData;
		m_additionalWeatherVFX.Clear();
		if (weatherFXData.m_weatherEffect != null)
		{
			m_weatherVFX = HDRPTimeOfDayWeatherProfile.GetInterface(UnityEngine.Object.Instantiate(weatherFXData.m_weatherEffect));
			weatherFXData.SetupAdditionalEffectsCopy();
			if (weatherFXData.m_additionalEffectsCopy.Count > 0)
			{
				if (weatherFXData.m_randomizeAdditionalEffects)
				{
					weatherFXData.RandomizeEffects();
				}
				foreach (HDRPWeatherAdditionalEffects item in weatherFXData.m_additionalEffectsCopy)
				{
					if (item.m_active && weatherFXData.ValidateAdditionalEffect(item))
					{
						GameObject gameObject = UnityEngine.Object.Instantiate(item.m_effect);
						item.ApplyGlobalAudioEffect(gameObject);
						IHDRPWeatherVFX iHDRPWeatherVFX = HDRPTimeOfDayWeatherProfile.GetInterface(gameObject);
						if (iHDRPWeatherVFX != null)
						{
							iHDRPWeatherVFX.StartWeatherFX(m_selectedWeatherProfileAsset);
							m_additionalWeatherVFX.Add(iHDRPWeatherVFX);
						}
					}
				}
			}
		}
		TimeOfDayProfileData timeOfDayProfileData = new TimeOfDayProfileData();
		TimeOfDayProfileData.CopySettings(timeOfDayProfileData, m_timeOfDayProfile.TimeOfDayData);
		m_selectedWeatherProfileAsset.WeatherData.SetupStartingSettings(timeOfDayProfileData, CurrentTime);
		if (m_weatherVFX != null)
		{
			m_weatherVFX.StartWeatherFX(m_selectedWeatherProfileAsset);
			List<VisualEffect> list = m_weatherVFX.CanBeControlledByUnderwater();
			foreach (IHDRPWeatherVFX item2 in m_additionalWeatherVFX)
			{
				list.AddRange(item2.CanBeControlledByUnderwater());
			}
			m_interiorControllerData.AssignVisualEffects(list);
			if (m_interiorControllerData.m_refreshControllerSystemsOnWeatherStart)
			{
				SetupInteriorSystems();
			}
			m_underwaterVisualEffects.Clear();
			m_underwaterVisualEffects.AddRange(list);
		}
		m_resetDuration = true;
	}

	public void StopWeather(bool instant = false)
	{
		if (instant)
		{
			StopCurrentWeatherVFX(IsDay, CurrentTime, instant);
		}
		else
		{
			m_weatherDurationTimer = -1f;
		}
	}

	public float GetLocalFogSize()
	{
		if (TimeOfDayProfile != null)
		{
			return TimeOfDayProfile.TimeOfDayData.m_localFogSize;
		}
		return 200f;
	}

	public void RefreshGaiaSystems()
	{
	}

	public void SortAllOverrideVolumes()
	{
		HDRPTimeOfDayOverrideVolume[] array = UnityEngine.Object.FindObjectsOfType<HDRPTimeOfDayOverrideVolume>();
		if (array.Length >= 1)
		{
			SetupOverrideVolumeOrganize();
			HDRPTimeOfDayOverrideVolume[] array2 = array;
			foreach (HDRPTimeOfDayOverrideVolume volume in array2)
			{
				ParentOverrideVolume(volume, checkSetup: false);
			}
		}
	}

	public void ParentOverrideVolume(HDRPTimeOfDayOverrideVolume volume, bool checkSetup = true)
	{
		if (checkSetup)
		{
			SetupOverrideVolumeOrganize();
		}
		if (!(volume != null))
		{
			return;
		}
		switch (volume.m_volumeSettings.m_volumeType)
		{
		case OverrideTODType.Day:
			if (m_volumeDayParent != null)
			{
				volume.transform.SetParent(m_volumeDayParent.transform);
			}
			break;
		case OverrideTODType.Night:
			if (m_volumeNightParent != null)
			{
				volume.transform.SetParent(m_volumeNightParent.transform);
			}
			break;
		}
	}

	public void AddInteriorController(HDRPTimeOfDayInteriorController controller)
	{
		if (controller != null)
		{
			m_interiorControllerData.AddController(controller);
		}
	}

	public void RemoveInteriorController(HDRPTimeOfDayInteriorController controller)
	{
		if (controller != null)
		{
			m_interiorControllerData.RemoveController(controller);
		}
	}

	public Color GetCurrentFogColor()
	{
		return m_currentFogColor;
	}

	public float GetCurrentLocalFogDistance()
	{
		return m_currentLocalFogDistance;
	}

	public void SetCurrentLocalFogDistance(float value)
	{
		m_currentLocalFogDistance = value;
	}

	public void ResetOverrideVolumeBlendTime(bool resetIsInVolume)
	{
		m_overrideVolumeData.m_transitionTime = 0f;
		if (resetIsInVolume)
		{
			m_overrideVolumeData.m_isInVolue = false;
			m_overrideVolumeData.m_settings = null;
			m_lastOverrideVolume = null;
		}
	}

	public bool SetupHDRPTimeOfDay()
	{
		m_currentRandomWeatherTimer = UnityEngine.Random.Range(m_randomWeatherTimer.x, m_randomWeatherTimer.y);
		if (m_timeOfDayProfile == null)
		{
			return false;
		}
		bool num = BuildVolumesAndCollectComponents();
		if (num && Components.m_weatherBlendVolume != null)
		{
			Components.m_weatherBlendVolume.weight = 0f;
		}
		UpdatePlayerTransform();
		SetupVisualEnvironment();
		return num;
	}

	public void ProcessTimeOfDay()
	{
		if (!m_hasBeenSetupCorrectly)
		{
			return;
		}
		if (!Application.isPlaying)
		{
			if (Components == null)
			{
				ShowDebugLog("HDRP Time Of Day components is null.", DebugLogType.Error);
				return;
			}
			if (!Components.Validated(out var failedObject))
			{
				if (!string.IsNullOrEmpty(failedObject))
				{
					ShowDebugLog("HDRP Time Of Day components validate failed because " + failedObject + " was null. We recommend you refresh the time of day componenets by going to Debug Settings Panel and pressing Refresh Time Of Day Componenets.", DebugLogType.Error);
				}
				else
				{
					ShowDebugLog("HDRP Time Of Day components validate failed.", DebugLogType.Error);
				}
				return;
			}
		}
		else if (IncrementalUpdate && m_enableTimeOfDaySystem)
		{
			if (m_currentIncrementalFrameCount < m_incrementalFrameCount)
			{
				m_currentIncrementalFrameCount++;
				return;
			}
			m_currentIncrementalFrameCount = 0;
		}
		CurrentTime = ConvertTimeOfDay();
		UpdateRotation(CurrentTime);
		IsDay = IsDayTime();
		if (!m_weatherIsActive)
		{
			UpdateAdvancedLighting(CurrentTime, IsDay, m_timeOfDayProfile.TimeOfDayData);
			UpdateSun(CurrentTime, IsDay, m_lightSourceOverride, m_timeOfDayProfile.TimeOfDayData);
			UpdateFog(CurrentTime, m_timeOfDayProfile.TimeOfDayData);
			UpdateShadows(IsDay, CurrentTime, m_timeOfDayProfile.TimeOfDayData);
			UpdateClouds(CurrentTime, m_timeOfDayProfile.TimeOfDayData);
			UpdateLensFlare(CurrentTime, m_timeOfDayProfile.TimeOfDayData, IsDay);
			UpdateStars(IsDay, CurrentTime, m_timeOfDayProfile.TimeOfDayData);
		}
		else
		{
			ProcessWeather();
		}
		if (UsePostFX && TimeOfDayPostFxProfile != null)
		{
			UpdateAmbientOcclusion(CurrentTime, TimeOfDayPostFxProfile.TimeOfDayPostFXData);
			UpdateColorGrading(CurrentTime, TimeOfDayPostFxProfile.TimeOfDayPostFXData);
			UpdateBloom(CurrentTime, TimeOfDayPostFxProfile.TimeOfDayPostFXData);
			UpdateShadowToning(CurrentTime, TimeOfDayPostFxProfile.TimeOfDayPostFXData);
			UpdateVignette(CurrentTime, TimeOfDayPostFxProfile.TimeOfDayPostFXData);
			UpdateDepthOfField(CurrentTime, TimeOfDayPostFxProfile.TimeOfDayPostFXData);
		}
		UpdateReflectionProbeSystem();
		UpdateMaterialSyncSystem();
		SetCameraFrameSettings();
		RefreshGaiaSystems();
	}

	public void ProcessWeather(bool overrideApply = false)
	{
		if (m_selectedWeatherProfileAsset == null)
		{
			return;
		}
		float currentWeatherTransitionDuration = m_currentWeatherTransitionDuration;
		if (m_weatherVFX != null)
		{
			m_weatherVFX.GetCurrentDuration();
		}
		Components.SetSunMoonState(IsDay);
		if (m_weatherDurationTimer > 0f)
		{
			if (m_selectedWeatherProfileAsset.WeatherData.ApplyWeather(Components, IsDay, m_lightSourceOverride, CurrentTime, currentWeatherTransitionDuration))
			{
				m_weatherDurationTimer -= Time.deltaTime;
				TimeOfDayProfileData weatherData = m_selectedWeatherProfileAsset.WeatherData.m_weatherData;
				if (m_enableTimeOfDaySystem || overrideApply)
				{
					UpdateAdvancedLighting(CurrentTime, IsDay, weatherData);
					UpdateSun(CurrentTime, IsDay, m_lightSourceOverride, weatherData);
					UpdateFog(CurrentTime, weatherData);
					UpdateShadows(IsDay, CurrentTime, weatherData);
					UpdateClouds(CurrentTime, weatherData);
					UpdateLensFlare(CurrentTime, weatherData, IsDay);
					if (WeatherShaderManager.AllowGlobalShaderUpdates)
					{
						WeatherShaderManager.ApplyAllShaderValues(m_selectedWeatherProfileAsset.WeatherShaderData);
					}
				}
				else
				{
					UpdateSun(CurrentTime, IsDay, m_lightSourceOverride, weatherData);
				}
			}
			if (!m_enableTimeOfDaySystem)
			{
				TimeOfDayProfile.TimeOfDayData.ApplyExposure(Components, IsDay, CurrentTime, 0f, GetCurrentOverrideData());
			}
		}
		else
		{
			WeatherShaderManager.AllowGlobalShaderUpdates = false;
			StopCurrentWeatherVFX(IsDay, CurrentTime);
		}
	}

	public void RefreshLights(bool refreshIsDayCheck = false)
	{
		if (refreshIsDayCheck)
		{
			IsDay = IsDayTime();
		}
		StartCoroutine(RefreshSunSettings());
	}

	public bool HasWeatherTransitionCompleted()
	{
		if (m_weatherIsActive)
		{
			return m_weatherVFX.GetCurrentDuration() >= 1f;
		}
		return false;
	}

	public int HasWeatherTransitionCompletedSteps(out bool isPlayingVFX)
	{
		isPlayingVFX = m_weatherVFXStillPlaying;
		int result = -1;
		if (m_weatherIsActive)
		{
			float currentDuration = m_weatherVFX.GetCurrentDuration();
			result = ((!(currentDuration >= 0f) || !(currentDuration <= 0.1f)) ? ((currentDuration >= 0.1f && currentDuration <= 0.2f) ? 1 : ((currentDuration >= 0.2f && currentDuration <= 0.3f) ? 2 : ((currentDuration >= 0.3f && currentDuration <= 0.4f) ? 3 : ((currentDuration >= 0.4f && currentDuration <= 0.5f) ? 4 : ((currentDuration >= 0.5f && currentDuration <= 0.6f) ? 5 : ((currentDuration >= 0.6f && currentDuration <= 0.7f) ? 6 : ((currentDuration >= 0.7f && currentDuration <= 0.8f) ? 7 : ((!(currentDuration >= 0.8f) || !(currentDuration <= 0.9f)) ? 9 : 8)))))))) : 0);
		}
		return result;
	}

	public void GetDebugInformation()
	{
		float num = ConvertTimeOfDay();
		if (DebugSettings.m_roundUp)
		{
			Debug.Log("Animation Curve time is ranged from 0-1 and the current value at " + TimeOfDay + " Time Of Day is " + num.ToString("n2"));
			Debug.Log("Gradients time is ranged from 0-100% and the current value at " + TimeOfDay + " Time Of Day is " + Mathf.FloorToInt(num * 100f) + "%");
		}
		else
		{
			Debug.Log("Animation Curve time is ranged from 0-1 and the current value at " + TimeOfDay + " Time Of Day is " + num);
			Debug.Log("Gradients time is ranged from 0-100% and the current value at " + TimeOfDay + " Time Of Day is " + num * 100f + "%");
		}
	}

	public bool HasBeenSetup()
	{
		return m_hasBeenSetupCorrectly;
	}

	public void SetHasBeenSetup(bool value)
	{
		m_hasBeenSetupCorrectly = value;
	}

	public void RefreshTimeOfDay(bool checkSetup = false, bool refreshCameraSettings = true)
	{
		if (checkSetup)
		{
			m_hasBeenSetupCorrectly = SetupHDRPTimeOfDay();
		}
		if (m_hasBeenSetupCorrectly)
		{
			if (refreshCameraSettings)
			{
				ApplyCameraSettings();
			}
			ProcessTimeOfDay();
		}
	}

	public bool IsDayTime()
	{
		return CalculateHorizon();
	}

	public void SetupVisualEnvironment()
	{
		if (!(Components.m_timeOfDayVolumeComponenets.m_visualEnvironment != null))
		{
			return;
		}
		Components.m_timeOfDayVolumeComponenets.m_visualEnvironment.skyAmbientMode.value = SkyAmbientMode.Dynamic;
		if (Components.m_timeOfDayVolumeComponenets.m_volumetricClouds != null && Components.m_timeOfDayVolumeComponenets.m_cloudLayer != null)
		{
			switch (m_timeOfDayProfile.TimeOfDayData.m_globalCloudType)
			{
			case GlobalCloudType.Volumetric:
				Components.m_timeOfDayVolumeComponenets.m_visualEnvironment.cloudType.value = 0;
				Components.m_timeOfDayVolumeComponenets.m_volumetricClouds.enable.value = true;
				Components.m_timeOfDayVolumeComponenets.m_cloudLayer.opacity.value = 0f;
				break;
			case GlobalCloudType.Procedural:
				Components.m_timeOfDayVolumeComponenets.m_visualEnvironment.cloudType.value = 1;
				Components.m_timeOfDayVolumeComponenets.m_volumetricClouds.enable.value = false;
				Components.m_timeOfDayVolumeComponenets.m_cloudLayer.opacity.value = m_lastCloudLayerOpacity;
				break;
			case GlobalCloudType.Both:
				Components.m_timeOfDayVolumeComponenets.m_visualEnvironment.cloudType.value = 1;
				Components.m_timeOfDayVolumeComponenets.m_volumetricClouds.enable.value = true;
				Components.m_timeOfDayVolumeComponenets.m_cloudLayer.opacity.value = m_lastCloudLayerOpacity;
				break;
			case GlobalCloudType.None:
				Components.m_timeOfDayVolumeComponenets.m_visualEnvironment.cloudType.value = 0;
				Components.m_timeOfDayVolumeComponenets.m_volumetricClouds.enable.value = false;
				Components.m_timeOfDayVolumeComponenets.m_cloudLayer.opacity.value = 0f;
				break;
			}
		}
		if (Components.m_timeOfDayVolumeComponenets.m_physicallyBasedSky != null && m_timeOfDayProfile.TimeOfDayData.m_skyMode == TimeOfDaySkyMode.PhysicallyBased)
		{
			Components.m_timeOfDayVolumeComponenets.m_visualEnvironment.skyType.value = 4;
			Components.m_timeOfDayVolumeComponenets.m_physicallyBasedSky.active = true;
		}
	}

	public void SetSkySettings(float value, Color color)
	{
		if (Components.m_timeOfDayVolumeComponenets.m_physicallyBasedSky != null)
		{
			Components.m_timeOfDayVolumeComponenets.m_physicallyBasedSky.exposure.value = value;
			Components.m_timeOfDayVolumeComponenets.m_physicallyBasedSky.groundTint.value = color;
		}
	}

	public void SetRefreshMode()
	{
		Components.m_timeOfDayVolumeComponenets.m_physicallyBasedSky.updateMode.value = EnvironmentUpdateMode.OnChanged;
	}

	public void SetStaticInstance(HDRPTimeOfDay timeOfDay)
	{
		m_instance = timeOfDay;
	}

	public bool AddDisabledItem(GameObject disableObject)
	{
		if (!m_disableItems.Contains(disableObject) && IsNotTODVolume(disableObject))
		{
			m_disableItems.Add(disableObject);
			return true;
		}
		return false;
	}

	public void EnableAllDisabledItems()
	{
		if (m_disableItems.Count <= 0)
		{
			return;
		}
		foreach (GameObject disableItem in m_disableItems)
		{
			if (disableItem != null)
			{
				disableItem.SetActive(value: true);
			}
		}
	}

	public bool AddOverrideVolume(int id, HDRPTimeOfDayOverrideVolume volume)
	{
		if (!m_overrideVolumes.ContainsKey(id))
		{
			m_overrideVolumes.Add(id, volume);
		}
		return true;
	}

	public bool RemoveOverrideVolume(int id)
	{
		if (m_overrideVolumes.ContainsKey(id))
		{
			m_overrideVolumes.Remove(id);
		}
		return false;
	}

	public void SetupAllOverrideVolumes()
	{
		HDRPTimeOfDayOverrideVolume[] array = UnityEngine.Object.FindObjectsOfType<HDRPTimeOfDayOverrideVolume>();
		if (array.Length != 0)
		{
			m_overrideVolumeData.m_isInVolue = false;
			m_overrideVolumeData.m_settings = null;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Setup(i);
				array[i].SetupVolumeTypeToController();
				array[i].ApplyLocalFogVolume(runTimeSyncOnly: false);
			}
		}
	}

	public OverrideDataInfo GetCurrentOverrideData()
	{
		return m_overrideVolumeData;
	}

	public void OverrideLightSource(float temperature, Color tint, float intensity, LightShadows shadows, bool reset = true, bool resetOnly = false)
	{
		if (resetOnly && reset)
		{
			m_lightSourceOverride = false;
			if (m_weatherIsActive)
			{
				ProcessWeather();
			}
			else
			{
				ProcessTimeOfDay();
			}
			return;
		}
		m_lightSourceOverride = true;
		if (IsDayTime())
		{
			if (Components.m_sunLightData != null)
			{
				Components.m_sunLightData.SetColor(tint, temperature);
				Components.m_sunLightData.SetIntensity(intensity);
				Components.m_sunLight.shadows = shadows;
			}
		}
		else if (Components.m_moonLightData != null)
		{
			Components.m_moonLightData.SetColor(tint, temperature);
			Components.m_moonLightData.SetIntensity(intensity);
			Components.m_moonLight.shadows = shadows;
		}
		if (reset)
		{
			m_lightSourceOverride = false;
			if (m_weatherIsActive)
			{
				ProcessWeather();
			}
			else
			{
				ProcessTimeOfDay();
			}
		}
	}

	public float ConvertTimeOfDay()
	{
		return TimeOfDay / 24f;
	}

	public void PlaySoundFX(AudioClip clip, AudioSource source, bool oneShot, float volume)
	{
		if (source != null && clip != null)
		{
			source.clip = clip;
			source.volume = volume;
			if (oneShot)
			{
				source.PlayOneShot(clip, volume);
			}
			else if (!source.isPlaying)
			{
				source.Play();
			}
		}
	}

	public void StopCurrentWeatherVFX(bool isDay, float currentTime, bool instant = false)
	{
		m_weatherVFXStillPlaying = false;
		if (m_resetDuration)
		{
			if (m_currentWeatherTransitionDuration >= 1f)
			{
				m_currentWeatherTransitionDuration = 0f;
			}
			else
			{
				m_currentWeatherTransitionDuration = 1f - m_currentWeatherTransitionDuration;
			}
			m_resetDuration = false;
			TimeOfDayProfileData timeOfDayProfileData = new TimeOfDayProfileData();
			TimeOfDayProfileData.CopySettings(timeOfDayProfileData, m_selectedWeatherProfileAsset.WeatherData.m_weatherData);
			m_timeOfDayProfile.TimeOfDayData.SetupStartingSettings(timeOfDayProfileData, ConvertTimeOfDay());
			if (m_weatherVFX != null)
			{
				m_weatherVFX.StopWeatherFX(m_currentWeatherTransitionDuration);
				m_weatherVFX.SetVFXPlayState(state: false);
			}
			if (m_additionalWeatherVFX.Count > 0)
			{
				foreach (IHDRPWeatherVFX item in m_additionalWeatherVFX)
				{
					if (item != null)
					{
						item.StopWeatherFX(m_currentWeatherTransitionDuration);
						item.SetVFXPlayState(state: false);
					}
				}
			}
		}
		bool flag = false;
		if (instant)
		{
			if (m_weatherVFX != null)
			{
				m_weatherVFX.SetDuration(1f);
			}
			m_currentWeatherTransitionDuration = 1f;
			flag = true;
		}
		float currentWeatherTransitionDuration = m_currentWeatherTransitionDuration;
		if (m_weatherVFX != null)
		{
			m_weatherVFX.GetCurrentDuration();
		}
		if (!m_timeOfDayProfile.TimeOfDayData.ReturnFromWeather(Components, isDay, m_lightSourceOverride, currentTime, currentWeatherTransitionDuration))
		{
			return;
		}
		m_selectedWeatherProfileAsset.WeatherData.Reset();
		if (flag)
		{
			if (m_weatherVFX != null)
			{
				m_weatherVFX.DestroyInstantly();
			}
			if (m_additionalWeatherVFX.Count > 0)
			{
				foreach (IHDRPWeatherVFX item2 in m_additionalWeatherVFX)
				{
					item2?.DestroyInstantly();
				}
			}
		}
		else
		{
			if (m_weatherVFX != null)
			{
				m_weatherVFX.DestroyVFX();
			}
			if (m_additionalWeatherVFX.Count > 0)
			{
				foreach (IHDRPWeatherVFX item3 in m_additionalWeatherVFX)
				{
					item3?.DestroyVFX();
				}
			}
		}
		m_currentRandomWeatherTimer = UnityEngine.Random.Range(m_randomWeatherTimer.x, m_randomWeatherTimer.y);
		m_weatherIsActive = false;
		if (!m_enableTimeOfDaySystem)
		{
			ProcessTimeOfDay();
		}
	}

	public void FixCameraRenderDistance()
	{
		if ((!(m_timeOfDayProfile != null) || m_timeOfDayProfile.TimeOfDayData.m_useLocalClouds) && false)
		{
			ShowDebugLog("Camera render distance was set to " + m_cameraSettings.m_farClipPlane + " as you are using local clouds", DebugLogType.Log);
		}
	}

	public void RefreshExposure()
	{
		StopCoroutine(ExposureRefreshFunction());
		StartCoroutine(ExposureRefreshFunction());
	}

	public void RefreshTimeOfDayComponents()
	{
		if (Components.m_componentsObject != null)
		{
			UnityEngine.Object.DestroyImmediate(Components.m_componentsObject);
			m_hasBeenSetupCorrectly = SetupHDRPTimeOfDay();
			ProcessTimeOfDay();
		}
	}

	public void StopSimulate()
	{
		TimeOfDay = m_savedTODTime;
		DebugSettings.m_simulate = false;
	}

	public void StartSimulate()
	{
		m_savedTODTime = TimeOfDay;
		DebugSettings.m_simulate = true;
	}

	private void Enable()
	{
		if (m_lightProbeVolumes.Count > 0)
		{
			m_lightProbeVolumes.Clear();
		}
		m_lightProbeVolumes.AddRange(UnityEngine.Object.FindObjectsOfType<HDRPTimeOfDayLightProbeVolume>());
		m_lightProbeIncludeVolumes.Clear();
		m_lightProbeIncludeVolumes.AddRange(UnityEngine.Object.FindObjectsOfType<HDRPTimeOfDayLightProbeIncludeVolume>());
		m_resetAdditionalSystems = false;
		m_lastIsNightValue = !m_lastIsNightValue;
		m_currentWeatherTransitionDuration = 0f;
		m_hasBeenSetupCorrectly = false;
		m_instance = this;
		HDRPTimeOfDayRayTracingUtils.CheckRayTracingQualityExists(this);
		StopSimulate();
		FixCameraRenderDistance();
		SetupAmbientAudio();
		ResetShaderSettings();
		BuildCinemachine();
		ApplyPresetProfile(PresetProfile);
		m_lightSourceOverride = false;
		m_hasBeenSetupCorrectly = SetupHDRPTimeOfDay();
		BuildMaterialSync(forceUpdate: true);
		if (UseRayTracing)
		{
			m_rayTracingSetup = SetupRayTracing(UseRayTracing);
			HDRPTimeOfDayRayTracingUtils.ApplyRayTracingSettings(Components, TimeOfDayProfile.RayTracingSettings, this);
		}
		else
		{
			DisableRayTraceVolume();
		}
		if (UseOverrideVolumes)
		{
			SetupAllOverrideVolumes();
		}
		if (m_hasBeenSetupCorrectly)
		{
			m_cameraSettings.ApplyCameraSettings(Components.m_cameraData, Components.m_camera);
			ResetStarsRotaion(m_timeOfDayProfile.TimeOfDayData);
			SetRefreshMode();
			ProcessTimeOfDay();
		}
		if (TimeOfDayPostFxProfile != null)
		{
			TimeOfDayPostFxProfile.TimeOfDayPostFXData.SetDepthOfFieldQuality(Components.m_depthOfField);
		}
		if (m_seasonProfile != null)
		{
			m_seasonProfile.Setup();
		}
		SetPlanetPosition(Vector3.zero);
		SetupInteriorSystems();
		ProcessLightSyncComponenets(overrideApply: true);
		m_additionalProbes.Clear();
		m_additionalProbes.AddRange(UnityEngine.Object.FindObjectsOfType<HDRPTimeOfDayAdditionalProbe>());
	}

	private void Disable()
	{
		if (m_seasonProfile != null)
		{
			m_seasonProfile.Reset();
		}
		ResetShaderSettings();
	}

	private void OnUpdate()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		if (!m_hasBeenSetupCorrectly && !m_validating)
		{
			m_currentValidateCheckerFrames = 0;
			m_hasBeenSetupCorrectly = SetupHDRPTimeOfDay();
			StartCoroutine(ValidationChecker());
		}
		IsDay = IsDayTime();
		if (m_enableTimeOfDaySystem)
		{
			UpdateTime(IsDay, m_timeOfDayProfile.TimeOfDayData);
		}
		CurrentTime = ConvertTimeOfDay();
		if (UseAmbientAudio && m_audioProfile != null)
		{
			if (m_audioBlendTimer < 1f && m_audioInitilized)
			{
				m_audioBlendTimer += Time.deltaTime / 3f;
			}
			else
			{
				m_audioBlendTimer = 1f;
			}
			if (m_audioProfile.ProcessAmbientAudio(m_ambientSourceA, m_ambientSourceB, CurrentTime, m_audioBlendTimer, m_audioInitilized, this))
			{
				m_audioBlendTimer = 0f;
			}
			m_audioInitilized = true;
		}
		if (m_weatherIsActive)
		{
			ProcessWeather();
			if (m_weatherVFX != null)
			{
				m_currentWeatherTransitionDuration = m_weatherVFX.GetCurrentDuration();
			}
			else
			{
				m_currentWeatherTransitionDuration += Time.deltaTime / m_selectedWeatherProfileAsset.WeatherData.m_transitionDuration;
			}
		}
		else
		{
			if (UseWeatherFX)
			{
				CheckAutoWeather();
			}
			if (UseOverrideVolumes)
			{
				m_overrideVolumeData.m_isInVolue = CheckOverrideVolumes();
				if (m_overrideVolumeData.m_transitionTime < 1f)
				{
					if (m_lastOverrideVolume != null)
					{
						m_overrideVolumeData.m_transitionTime += Time.deltaTime / m_lastOverrideVolume.m_volumeSettings.m_blendTime;
					}
					else
					{
						m_overrideVolumeData.m_transitionTime += Time.deltaTime / 3f;
					}
				}
			}
			else if (m_overrideVolumeData.m_transitionTime < 1f)
			{
				m_overrideVolumeData.m_transitionTime += Time.deltaTime / 3f;
			}
			if (m_overrideVolumeData.m_transitionTime < 1f)
			{
				ProcessTimeOfDay();
			}
		}
		UpdateUnderwater();
		UpdateSeasons();
		CheckInteriorControllers();
		ProcessLightSyncOcclusion();
		LerpAutoExposureMin();
	}

	private void LerpAutoExposureMin()
	{
		if (m_autoExposureLerpEnabled)
		{
			m_autoExposureLerpTimer += Time.deltaTime / m_autoExposureTransitionDuration;
			if (m_autoExposureLerpTimer >= 1f)
			{
				m_autoExposureLerpTimer = 1f;
			}
			Components.m_timeOfDayVolumeComponenets.m_exposure.limitMin.value = Mathf.Lerp(m_autoExposureStartMinValue, m_autoExposureEndMinValue, m_autoExposureLerpTimer);
			Components.m_timeOfDayVolumeComponenets.m_exposure.limitMax.value = Mathf.Lerp(m_autoExposureStartMaxValue, m_autoExposureEndMaxValue, m_autoExposureLerpTimer);
			if (Components.m_timeOfDayVolumeComponenets.m_exposure.limitMin.value == m_autoExposureEndMinValue && Components.m_timeOfDayVolumeComponenets.m_exposure.limitMax.value == m_autoExposureEndMaxValue)
			{
				m_autoExposureLerpEnabled = false;
			}
		}
	}

	private void ApplyPresetProfile(HDRPTimeOfDayPresetProfile profile)
	{
		if (HDRPTimeOfDayPresetManager.Instance != null && profile != null)
		{
			HDRPTimeOfDayPresetManager.Instance.PresetProfile = profile;
		}
	}

	private void SetCameraFrameSettings()
	{
		if (m_hasBeenSetupCorrectly)
		{
			SetCameraFrameOverride(FrameSettingsField.SSGI, m_timeOfDayProfile.TimeOfDayData.m_useSSGI);
			SetCameraFrameOverride(FrameSettingsField.SSR, m_timeOfDayProfile.TimeOfDayData.m_useSSR);
			SetCameraFrameOverride(FrameSettingsField.SubsurfaceScattering, m_timeOfDayProfile.TimeOfDayData.m_useSSS);
			SetCameraFrameOverride(FrameSettingsField.ContactShadows, m_timeOfDayProfile.TimeOfDayData.m_useContactShadows);
			SetCameraFrameOverride(FrameSettingsField.Transmission, m_timeOfDayProfile.TimeOfDayData.m_useSSS);
			SetCameraFrameOverride(FrameSettingsField.Volumetrics, m_timeOfDayProfile.TimeOfDayData.m_enableVolumetricFog);
			SetCameraFrameOverride(FrameSettingsField.AtmosphericScattering, m_timeOfDayProfile.TimeOfDayData.m_useFog);
			SetCameraFrameOverride(FrameSettingsField.SSAO, m_timeOfDayPostFxProfile.TimeOfDayPostFXData.m_useAmbientOcclusion);
		}
	}

	private void BuildMaterialSync(bool forceUpdate)
	{
		m_materialSyncs.Clear();
		HDRPTimeOfDayMaterialSync[] array = UnityEngine.Object.FindObjectsOfType<HDRPTimeOfDayMaterialSync>();
		if (array.Length != 0)
		{
			m_materialSyncs.AddRange(array);
		}
		if (m_materialSyncs.Count <= 0)
		{
			return;
		}
		foreach (HDRPTimeOfDayMaterialSync materialSync in m_materialSyncs)
		{
			materialSync.Process(IsDayTime(), forceUpdate);
		}
	}

	private void BuildCinemachine()
	{
		CinemachineBrain cinemachineBrain = UnityEngine.Object.FindObjectOfType<CinemachineBrain>();
		UsingCinemachine = cinemachineBrain != null;
		if (UsingCinemachine)
		{
			CinemachineVirtualCamera[] array = UnityEngine.Object.FindObjectsOfType<CinemachineVirtualCamera>();
			if (array.Length != 0)
			{
				Components.m_cinemachineVirtualCameras.Clear();
				Components.m_cinemachineVirtualCameras.AddRange(array);
			}
		}
	}

	private void ProcessLightSyncComponenets(bool overrideApply)
	{
		if (!m_useLightSync || !m_hasBeenSetupCorrectly)
		{
			return;
		}
		if (overrideApply)
		{
			m_lastIsNightValue = IsDayTime();
			{
				foreach (HDRPTimeOfDayLightComponent lightComponenet in m_lightComponenets)
				{
					if (lightComponenet != null)
					{
						lightComponenet.SetRenderState(!m_lastIsNightValue);
					}
				}
				return;
			}
		}
		bool flag = IsDayTime();
		if (flag == m_lastIsNightValue)
		{
			return;
		}
		m_lastIsNightValue = flag;
		foreach (HDRPTimeOfDayLightComponent lightComponenet2 in m_lightComponenets)
		{
			if (lightComponenet2 != null)
			{
				lightComponenet2.SetRenderState(!flag);
			}
		}
	}

	private IEnumerator ExposureRefreshFunction()
	{
		if (!m_enableReflectionProbeSync && Components.m_timeOfDayVolumeComponenets.m_exposure != null && TimeOfDayProfile != null)
		{
			for (int i = 0; i < 10; i++)
			{
				Components.m_timeOfDayVolumeComponenets.m_exposure.fixedExposure.value = TimeOfDayProfile.TimeOfDayData.m_generalExposure.Evaluate(m_timeOfDay) - 0.1f;
				yield return new WaitForEndOfFrame();
				Components.m_timeOfDayVolumeComponenets.m_exposure.fixedExposure.value = TimeOfDayProfile.TimeOfDayData.m_generalExposure.Evaluate(m_timeOfDay);
			}
		}
		StopCoroutine(ExposureRefreshFunction());
	}

	private void SetupInteriorSystems()
	{
		m_interiorControllerData.GetAllControllers();
		m_interiorControllerData.SetupAudioReverb(Player);
		if (m_timeOfDayProfile != null)
		{
			m_interiorControllerData.SetReverbFilter(value: false, m_currentInteriorController, m_timeOfDayProfile.UnderwaterOverrideData, isUnderwater: false);
		}
	}

	private bool CheckInteriorControllers()
	{
		if (m_interiorControllerData.Apply(m_interiorControllerData.CheckControllers(out var inMainBounds, out m_currentInteriorController), inMainBounds, m_currentInteriorController, Components, m_weatherIsActive, m_weatherIsActive ? m_selectedWeatherProfileAsset.UnderwaterOverrideData : m_timeOfDayProfile.UnderwaterOverrideData, m_isUnderwater))
		{
			_ = m_currentInteriorController != null;
		}
		return false;
	}

	private bool IsNotTODVolume(GameObject volume)
	{
		if ((bool)volume.GetComponent<HDRPTimeOfDayComponentType>())
		{
			return false;
		}
		return true;
	}

	private void UpdateSeasons()
	{
		if (m_seasonProfile != null)
		{
			m_seasonProfile.Apply(m_enableSeasons, Application.isPlaying);
		}
	}

	private void SetupOverrideVolumeOrganize()
	{
		if (m_volumeMasterParent == null)
		{
			m_volumeMasterParent = GameObject.Find("Override Volumes");
			if (m_volumeMasterParent == null)
			{
				m_volumeMasterParent = new GameObject("Override Volumes");
			}
		}
		if (m_volumeDayParent == null)
		{
			m_volumeDayParent = GameObject.Find("Day Volumes");
			if (m_volumeDayParent == null)
			{
				m_volumeDayParent = new GameObject("Day Volumes");
			}
		}
		if (m_volumeNightParent == null)
		{
			m_volumeNightParent = GameObject.Find("Night Volumes");
			if (m_volumeNightParent == null)
			{
				m_volumeNightParent = new GameObject("Night Volumes");
			}
		}
		m_volumeDayParent.transform.SetParent(m_volumeMasterParent.transform);
		m_volumeNightParent.transform.SetParent(m_volumeMasterParent.transform);
	}

	private void SetReflectionProbeSystem()
	{
		if (Components.m_reflectionProbeManager.Profile != null)
		{
			if (m_enableReflectionProbeSync)
			{
				Components.m_reflectionProbeManager.Profile.m_renderMode = ProbeRenderMode;
				Components.m_reflectionProbeManager.RenderDistance = ProbeRenderDistance;
			}
			else
			{
				Components.m_reflectionProbeManager.Profile.m_renderMode = ProbeRenderMode.None;
			}
			Components.m_reflectionProbeManager.Refresh(HDRPTimeOfDayAPI.RayTracingSSGIActive());
		}
	}

	private bool CalculateHorizon()
	{
		if (Components.m_sunRotationObject != null && m_timeOfDayProfile.TimeOfDayData != null)
		{
			return Components.m_sunLightData.AtmosphereDir.y < -0.01f;
		}
		return true;
	}

	private void SetupAmbientAudio()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		if (UseAmbientAudio)
		{
			if (m_ambientSourceA == null)
			{
				GameObject gameObject = new GameObject("Ambient Audio Source A");
				m_ambientSourceA = gameObject.AddComponent<AudioSource>();
				m_ambientSourceA.loop = true;
				m_ambientSourceA.volume = 0f;
				m_ambientSourceA.playOnAwake = false;
				m_ambientSourceA.maxDistance = 10000f;
				m_ambientSourceA.transform.SetParent(base.transform);
			}
			if (m_ambientSourceB == null)
			{
				GameObject gameObject2 = new GameObject("Ambient Audio Source B");
				m_ambientSourceB = gameObject2.AddComponent<AudioSource>();
				m_ambientSourceB.loop = true;
				m_ambientSourceB.volume = 0f;
				m_ambientSourceB.playOnAwake = false;
				m_ambientSourceB.maxDistance = 10000f;
				m_ambientSourceB.transform.SetParent(base.transform);
			}
		}
		else
		{
			if (m_ambientSourceA != null)
			{
				UnityEngine.Object.DestroyImmediate(m_ambientSourceA.gameObject);
			}
			if (m_ambientSourceB != null)
			{
				UnityEngine.Object.DestroyImmediate(m_ambientSourceB.gameObject);
			}
		}
	}

	private void ResetShaderSettings()
	{
		if (m_weatherProfiles.Count <= 0 || !m_resetWeatherShaderProperty)
		{
			return;
		}
		foreach (HDRPTimeOfDayWeatherProfile weatherProfile in m_weatherProfiles)
		{
			WeatherShaderManager.ResetAllWeatherPowerValues(weatherProfile.WeatherShaderData);
		}
	}

	private IEnumerator ValidationChecker()
	{
		while (true)
		{
			m_validating = true;
			yield return new WaitForEndOfFrame();
			m_currentValidateCheckerFrames++;
			if (m_hasBeenSetupCorrectly)
			{
				m_validating = false;
				StopAllCoroutines();
			}
			m_hasBeenSetupCorrectly = SetupHDRPTimeOfDay();
			if (m_currentValidateCheckerFrames >= 500 || m_hasBeenSetupCorrectly)
			{
				ProcessTimeOfDay();
				m_validating = false;
				StopAllCoroutines();
			}
		}
	}

	private void EditorUpdate()
	{
		if (!m_hasBeenSetupCorrectly || Application.isPlaying)
		{
			return;
		}
		if (!m_resetAdditionalSystems)
		{
			m_lightComponenets.Clear();
			HDRPTimeOfDayLightComponent[] array = UnityEngine.Object.FindObjectsOfType<HDRPTimeOfDayLightComponent>();
			foreach (HDRPTimeOfDayLightComponent obj in array)
			{
				obj.OnEnable();
				obj.SetRenderState(!IsDayTime());
			}
			m_additionalProbes.Clear();
			HDRPTimeOfDayAdditionalProbe[] array2 = UnityEngine.Object.FindObjectsOfType<HDRPTimeOfDayAdditionalProbe>();
			foreach (HDRPTimeOfDayAdditionalProbe obj2 in array2)
			{
				obj2.OnEnable();
				obj2.Refresh(HDRPTimeOfDayAPI.RayTracingSSGIActive());
			}
			m_resetAdditionalSystems = true;
		}
		string failedObject2;
		if (UseOverrideVolumes)
		{
			m_overrideVolumeData.m_isInVolue = CheckOverrideVolumes();
			if (m_overrideVolumeData.m_transitionTime < 1f && Components.Validated(out var _))
			{
				if (m_lastOverrideVolume != null)
				{
					m_overrideVolumeData.m_transitionTime += Time.deltaTime / m_lastOverrideVolume.m_volumeSettings.m_blendTime;
				}
				else
				{
					m_overrideVolumeData.m_transitionTime += Time.deltaTime / 3f;
				}
				ProcessTimeOfDay();
			}
		}
		else if (m_overrideVolumeData.m_transitionTime < 1f && Components.Validated(out failedObject2))
		{
			m_overrideVolumeData.m_transitionTime += Time.deltaTime / 3f;
			ProcessTimeOfDay();
		}
		UpdateUnderwater();
		UpdateSeasons();
		ProcessLightSyncOcclusion();
		LerpAutoExposureMin();
	}

	private void ProcessLightSyncOcclusion()
	{
		if (!m_useLightSync)
		{
			return;
		}
		Transform player = Player;
		_ = Application.isPlaying;
		m_rtLightOptimizations.Clear();
		bool flag = TimeOfDayProfile.RayTracingSettings.IsRTActive();
		foreach (HDRPTimeOfDayLightComponent lightComponenet in m_lightComponenets)
		{
			if (!(lightComponenet == null))
			{
				RTLightOptimization rTLightOptimization = lightComponenet.SetCullingState(IsDay, player);
				if (flag && rTLightOptimization != null)
				{
					m_rtLightOptimizations.Add(rTLightOptimization);
				}
			}
		}
		RTGlobalQualitySettings rTGlobalQualitySettings = TimeOfDayProfile.RayTracingSettings.RTGlobalQualitySettings;
		if (rTGlobalQualitySettings.UseRTAdditionalLightOptimization && flag)
		{
			HDRPTimeOfDayLightComponent.UpdateRTOptimization(m_rtLightOptimizations, rTGlobalQualitySettings);
		}
	}

	private IEnumerator RefreshSunSettings()
	{
		Light light = Components.m_sunLight;
		HDAdditionalLightData data = Components.m_sunLightData;
		if (!IsDay)
		{
			light = Components.m_moonLight;
			data = Components.m_moonLightData;
		}
		Vector3 rotation = light.transform.eulerAngles;
		rotation.z += 1f;
		light.transform.eulerAngles = rotation;
		yield return new WaitForSeconds(0.1f);
		rotation.z -= 1f;
		light.transform.eulerAngles = rotation;
		data.UpdateAllLightValues();
		StopCoroutine(RefreshSunSettings());
	}

	private void CheckCloudSettingsForWeather()
	{
		if (m_timeOfDayProfile != null)
		{
			_ = m_timeOfDayProfile.TimeOfDayData.m_useLocalClouds;
		}
	}

	private bool CheckOverrideVolumes()
	{
		if (m_overrideVolumes.Count < 1)
		{
			if (m_lastOverrideVolume != null)
			{
				m_overrideVolumeData.m_transitionTime = 0f;
				m_lastOverrideVolume = null;
			}
			return false;
		}
		HDRPTimeOfDayOverrideVolume hDRPTimeOfDayOverrideVolume = m_overrideVolumes.Values.Last();
		if (hDRPTimeOfDayOverrideVolume != null)
		{
			if (!hDRPTimeOfDayOverrideVolume.enabled || !hDRPTimeOfDayOverrideVolume.gameObject.activeInHierarchy)
			{
				return false;
			}
			if (WeatherActive() && !hDRPTimeOfDayOverrideVolume.m_volumeSettings.m_volumeActiveInWeather)
			{
				return false;
			}
			if (m_lastOverrideVolume == null || hDRPTimeOfDayOverrideVolume != m_lastOverrideVolume)
			{
				m_lastOverrideVolume = hDRPTimeOfDayOverrideVolume;
				m_overrideVolumeData = new OverrideDataInfo
				{
					m_isInVolue = hDRPTimeOfDayOverrideVolume.m_volumeSettings.IsAnyOverrideEnabled(),
					m_transitionTime = 0f,
					m_settings = hDRPTimeOfDayOverrideVolume.m_volumeSettings
				};
				return true;
			}
			return hDRPTimeOfDayOverrideVolume.m_volumeSettings.IsAnyOverrideEnabled();
		}
		if (m_lastOverrideVolume != null)
		{
			m_overrideVolumeData.m_transitionTime = 0f;
			m_lastOverrideVolume = null;
		}
		return false;
	}

	private bool SetupRayTracing(bool value)
	{
		return false;
	}

	private void DisableRayTraceVolume()
	{
		if (Components.m_rayTracingVolume == null)
		{
			HDRPTimeOfDayComponentType[] componentsInChildren = base.gameObject.GetComponentsInChildren<HDRPTimeOfDayComponentType>();
			foreach (HDRPTimeOfDayComponentType hDRPTimeOfDayComponentType in componentsInChildren)
			{
				if (hDRPTimeOfDayComponentType.m_componentType == TimeOfDayComponentType.RayTracedVolume)
				{
					Components.m_rayTracingVolume = hDRPTimeOfDayComponentType.GetVolume();
				}
			}
		}
		if (Components.m_rayTracingVolume != null)
		{
			Components.m_rayTracingVolume.weight = 0f;
		}
	}

	private void UpdateTime(bool isDay, TimeOfDayProfileData data)
	{
		if (Application.isPlaying && m_enableTimeOfDaySystem)
		{
			if (isDay)
			{
				TimeOfDay += Time.deltaTime * m_timeOfDayMultiplier / data.m_dayDuration;
			}
			else
			{
				TimeOfDay += Time.deltaTime * m_timeOfDayMultiplier / data.m_nightDuration;
			}
			if (TimeOfDay >= 24f)
			{
				TimeOfDay = 0f;
			}
		}
	}

	private void UpdateSun(float time, bool isDay, bool overrideSource, TimeOfDayProfileData data)
	{
		if (data.ValidateSun())
		{
			Components.SetSunMoonState(isDay);
			HDAdditionalLightData lightData = Components.m_sunLightData;
			if (!isDay)
			{
				lightData = Components.m_moonLightData;
			}
			data.ApplySunSettings(lightData, time, isDay, overrideSource, m_overrideVolumeData);
		}
	}

	private void UpdateRotation(float time)
	{
		if ((bool)Components.m_moonRotationObject)
		{
			Components.m_moonRotationObject.transform.rotation = Quaternion.Euler(m_timeOfDayProfile.TimeOfDayData.m_moonRotation.Evaluate(time) * 360f, DirectionY, 0f);
		}
		if ((bool)Components.m_sunRotationObject)
		{
			float num = m_timeOfDayProfile.TimeOfDayData.m_sunRotation.Evaluate(time) * 360f;
			num -= (float)((int)(num / 360f) * 360);
			Components.m_sunLightData.isOverrideSceneLightDir = true;
			Quaternion quaternion = Quaternion.Euler(num, DirectionY, 0f);
			Components.m_sunLightData.AtmosphereDir = quaternion * Vector3.forward;
			LensFlareComponentSRP component = Components.m_sunLight.GetComponent<LensFlareComponentSRP>();
			component.IsAtmosphere = true;
			component.AtmosphereForward = Components.m_sunLightData.AtmosphereDir;
			if (0f - Components.m_sunLightData.AtmosphereDir.y < Mathf.Sin(MathF.PI / 180f * m_timeOfDayProfile.TimeOfDayData.m_horizonOffset))
			{
				num = ((num < 90f) ? m_timeOfDayProfile.TimeOfDayData.m_horizonOffset : (180f - m_timeOfDayProfile.TimeOfDayData.m_horizonOffset));
				Components.m_sunRotationObject.transform.rotation = Quaternion.Euler(num, DirectionY, 0f);
			}
			else
			{
				Components.m_sunRotationObject.transform.rotation = quaternion;
			}
		}
	}

	private void UpdateStars(bool isDay, float time, TimeOfDayProfileData data)
	{
		if (data.ValidateStars())
		{
			data.ApplyStarSettings(Components, time);
		}
	}

	private void UpdateUnderwater()
	{
		if (m_weatherIsActive)
		{
			m_isUnderwater = m_selectedWeatherProfileAsset.UnderwaterOverrideData.ApplySettings(CurrentTime, Player, m_underwaterVisualEffects);
		}
		else
		{
			m_isUnderwater = m_timeOfDayProfile.UnderwaterOverrideData.ApplySettings(CurrentTime, Player, m_underwaterVisualEffects);
		}
	}

	private void ResetStarsRotaion(TimeOfDayProfileData data)
	{
		if (data.m_resetStarsRotationOnEnable)
		{
			Components.m_timeOfDayVolumeComponenets.m_physicallyBasedSky.spaceRotation.value = Vector3.zero;
		}
	}

	private void UpdateFog(float time, TimeOfDayProfileData data)
	{
		data.ValidateFog();
	}

	private void UpdateShadows(bool isDay, float time, TimeOfDayProfileData data)
	{
		if (data.ValidateShadows())
		{
			data.ApplyShadowSettings(Components, time, m_overrideVolumeData, isDay);
		}
	}

	private void UpdateAdvancedLighting(float time, bool isDay, TimeOfDayProfileData data)
	{
		if (data.ValidateAdvancedLighting())
		{
			data.ApplyAdvancedLighting(Components, UseRayTracing, TimeOfDayProfile.RayTracingSettings, isDay, time, m_overrideVolumeData);
		}
	}

	private void UpdateClouds(float time, TimeOfDayProfileData data)
	{
		if (data.ValidateClouds())
		{
			m_lastCloudLayerOpacity = data.ApplyCloudSettings(Components, time);
		}
	}

	private void UpdateAmbientOcclusion(float time, TimeOfDayPostFXProfileData data)
	{
		if (data.ValidateAmbientOcclusion())
		{
			data.ApplyAmbientOcclusion(Components.m_ambientOcclusion, time);
		}
	}

	private void UpdateColorGrading(float time, TimeOfDayPostFXProfileData data)
	{
		if (data.ValidateColorGrading())
		{
			data.ApplyColorGradingSettings(Components.m_colorAdjustments, Components.m_whiteBalance, time);
		}
	}

	private void UpdateBloom(float time, TimeOfDayPostFXProfileData data)
	{
		if (data.ValidateBloom())
		{
			data.ApplyBloomSettings(Components.m_bloom, time);
		}
	}

	private void UpdateShadowToning(float time, TimeOfDayPostFXProfileData data)
	{
		if (data.ValidateShadowToning())
		{
			data.ApplyShadowToningSettings(Components.m_splitToning, time);
		}
	}

	private void UpdateVignette(float time, TimeOfDayPostFXProfileData data)
	{
		if (data.ValidateVignette())
		{
			data.ApplyVignetteSettings(Components.m_vignette, time);
		}
	}

	private void UpdateDepthOfField(float time, TimeOfDayPostFXProfileData data)
	{
		if (data.ValidateDepthOfField())
		{
			data.ApplyDepthOfField(Components.m_depthOfField, time);
		}
	}

	private void UpdateLensFlare(float time, TimeOfDayProfileData data, bool isDay)
	{
		if (data.ValidateSunLensFlare() && data.ValidateMoonLensFlare())
		{
			data.ApplyLensFlare(Components, time, isDay);
		}
	}

	private void SetPostProcessingActive(bool isActive)
	{
		if (Components.m_timeOfDayPostFXVolume != null)
		{
			Components.m_timeOfDayPostFXVolume.gameObject.SetActive(isActive);
		}
	}

	private void CheckAutoWeather()
	{
		if (!m_useWeatherFX || m_weatherIsActive || !Application.isPlaying)
		{
			return;
		}
		m_currentRandomWeatherTimer -= Time.deltaTime;
		if (!(m_currentRandomWeatherTimer <= 0f))
		{
			return;
		}
		m_selectedActiveWeatherProfile = UnityEngine.Random.Range(0, m_weatherProfiles.Count - 1);
		if (m_avoidSameRandomWeather)
		{
			if (m_lastSelectedWeatherProfile == -1)
			{
				m_lastSelectedWeatherProfile = m_selectedActiveWeatherProfile;
			}
			else
			{
				if (m_selectedActiveWeatherProfile == m_lastSelectedWeatherProfile)
				{
					m_selectedActiveWeatherProfile++;
					if (m_selectedActiveWeatherProfile > m_weatherProfiles.Count - 1)
					{
						m_selectedActiveWeatherProfile = 0;
					}
				}
				m_lastSelectedWeatherProfile = m_selectedActiveWeatherProfile;
			}
		}
		StartWeather(m_selectedActiveWeatherProfile);
	}

	private bool BuildVolumesAndCollectComponents()
	{
		if (!base.gameObject.activeInHierarchy)
		{
			return false;
		}
		if (!SetupComponentsPrefab())
		{
			return false;
		}
		if (Components.Validated(out var _))
		{
			return true;
		}
		if (Components.m_reflectionProbeManager == null)
		{
			Components.m_reflectionProbeManager = HDRPTimeOfDayReflectionProbeManager.Instance;
			if (Components.m_reflectionProbeManager == null)
			{
				Components.m_reflectionProbeManager = UnityEngine.Object.FindObjectOfType<HDRPTimeOfDayReflectionProbeManager>();
			}
		}
		HDRPTimeOfDayComponentType[] array = UnityEngine.Object.FindObjectsOfType<HDRPTimeOfDayComponentType>();
		if (Components.m_weatherBlendVolume == null && array.Length != 0)
		{
			HDRPTimeOfDayComponentType[] array2 = array;
			foreach (HDRPTimeOfDayComponentType hDRPTimeOfDayComponentType in array2)
			{
				if (hDRPTimeOfDayComponentType.m_componentType != TimeOfDayComponentType.WeatherBlendVolume)
				{
					continue;
				}
				if (Components.m_weatherBlendVolume == null || Components.m_weatherBlendProfile == null)
				{
					Components.m_weatherBlendVolume = hDRPTimeOfDayComponentType.GetComponent<Volume>();
					if (Components.m_weatherBlendVolume != null)
					{
						Components.m_weatherBlendProfile = Components.m_weatherBlendVolume.sharedProfile;
					}
				}
				break;
			}
		}
		if (Components.m_weatherBlendVolume == null)
		{
			return false;
		}
		if (Components.m_camera == null)
		{
			Transform camera = HDRPTimeOfDayAPI.GetCamera();
			Camera camera2 = null;
			HDAdditionalCameraData hDAdditionalCameraData = null;
			if (camera != null)
			{
				camera2 = camera.GetComponent<Camera>();
				if (camera2 != null)
				{
					hDAdditionalCameraData = camera2.GetComponent<HDAdditionalCameraData>();
					if (hDAdditionalCameraData == null)
					{
						hDAdditionalCameraData = camera2.gameObject.AddComponent<HDAdditionalCameraData>();
					}
				}
			}
			Components.m_camera = camera2;
			Components.m_cameraData = hDAdditionalCameraData;
		}
		if (Components.m_cameraData == null && Components.m_camera != null)
		{
			HDAdditionalCameraData hDAdditionalCameraData2 = Components.m_camera.GetComponent<HDAdditionalCameraData>();
			if (hDAdditionalCameraData2 == null)
			{
				hDAdditionalCameraData2 = Components.m_camera.gameObject.AddComponent<HDAdditionalCameraData>();
			}
			Components.m_cameraData = hDAdditionalCameraData2;
		}
		if (array.Length != 0)
		{
			HDRPTimeOfDayComponentType[] array2 = array;
			foreach (HDRPTimeOfDayComponentType hDRPTimeOfDayComponentType2 in array2)
			{
				if (hDRPTimeOfDayComponentType2.m_componentType == TimeOfDayComponentType.PostProcessing)
				{
					if (Components.m_timeOfDayPostFXVolumeProfile == null || Components.m_timeOfDayPostFXVolume == null)
					{
						Components.m_timeOfDayPostFXVolume = hDRPTimeOfDayComponentType2.GetComponent<Volume>();
						if (Components.m_timeOfDayPostFXVolume != null)
						{
							Components.m_timeOfDayPostFXVolumeProfile = Components.m_timeOfDayPostFXVolume.sharedProfile;
						}
					}
				}
				else if (hDRPTimeOfDayComponentType2.m_componentType == TimeOfDayComponentType.SunRotationObject)
				{
					Components.m_sunRotationObject = hDRPTimeOfDayComponentType2.gameObject;
				}
				else if (hDRPTimeOfDayComponentType2.m_componentType == TimeOfDayComponentType.MoonRotationObject)
				{
					Components.m_moonRotationObject = hDRPTimeOfDayComponentType2.gameObject;
				}
				else if (hDRPTimeOfDayComponentType2.m_componentType == TimeOfDayComponentType.WindZone)
				{
					Components.m_windZone = hDRPTimeOfDayComponentType2.GetComponent<WindZone>();
				}
			}
		}
		if (m_player == null || !m_player.gameObject.activeSelf)
		{
			m_player = HDRPTimeOfDayAPI.GetCamera();
		}
		if (m_usePostFX && Components.m_timeOfDayPostFXVolume != null)
		{
			Components.m_timeOfDayPostFXVolume.isGlobal = true;
			Components.m_timeOfDayPostFXVolume.priority = 50f;
			if (TimeOfDayPostFxProfile == null)
			{
				Components.m_timeOfDayPostFXVolume.weight = 0f;
			}
			else
			{
				Components.m_timeOfDayPostFXVolume.weight = 1f;
			}
		}
		if (UsePostFX)
		{
			if (Components.m_timeOfDayPostFXVolumeProfile == null)
			{
				return false;
			}
			if (!Components.m_timeOfDayPostFXVolumeProfile.TryGet<ColorAdjustments>(out Components.m_colorAdjustments))
			{
				return false;
			}
			if (!Components.m_timeOfDayPostFXVolumeProfile.TryGet<WhiteBalance>(out Components.m_whiteBalance))
			{
				return false;
			}
			if (!Components.m_timeOfDayPostFXVolumeProfile.TryGet<UnityEngine.Rendering.HighDefinition.Bloom>(out Components.m_bloom))
			{
				return false;
			}
			if (!Components.m_timeOfDayPostFXVolumeProfile.TryGet<SplitToning>(out Components.m_splitToning))
			{
				return false;
			}
			if (!Components.m_timeOfDayPostFXVolumeProfile.TryGet<Vignette>(out Components.m_vignette))
			{
				return false;
			}
			if (!Components.m_timeOfDayPostFXVolumeProfile.TryGet<AmbientOcclusion>(out Components.m_ambientOcclusion))
			{
				return false;
			}
			if (!Components.m_timeOfDayPostFXVolumeProfile.TryGet<UnityEngine.Rendering.HighDefinition.DepthOfField>(out Components.m_depthOfField))
			{
				return false;
			}
		}
		if (Components.m_timeOfDayVolume == null)
		{
			return false;
		}
		Components.m_timeOfDayVolume.isGlobal = true;
		Components.m_timeOfDayVolume.priority = 50f;
		Components.m_timeOfDayVolumeProfile = Components.m_timeOfDayVolume.sharedProfile;
		if (Components.m_timeOfDayVolumeProfile == null)
		{
			return false;
		}
		Components.m_timeOfDayVolumeComponenets.AssignComponents(Components.m_timeOfDayVolumeProfile);
		Components.m_localVolumetricFog = Components.m_timeOfDayVolume.gameObject.GetComponentInChildren<LocalVolumetricFog>();
		if (Components.m_localVolumetricFog == null)
		{
			return false;
		}
		Light[] componentsInChildren = Components.m_timeOfDayVolume.gameObject.GetComponentsInChildren<Light>();
		if (componentsInChildren.Length < 1)
		{
			ShowDebugLog("Sun and moon light could not be found", DebugLogType.Error);
			return false;
		}
		Light[] array3 = componentsInChildren;
		foreach (Light light in array3)
		{
			HDRPTimeOfDayComponentType component = light.GetComponent<HDRPTimeOfDayComponentType>();
			if (component != null)
			{
				if (component.m_componentType == TimeOfDayComponentType.Sun)
				{
					Components.m_sunLight = light;
				}
				else if (component.m_componentType == TimeOfDayComponentType.Moon)
				{
					Components.m_moonLight = light;
				}
			}
		}
		if (Components.m_sunLight == null)
		{
			return false;
		}
		if (Components.m_sunLightData == null)
		{
			Components.m_sunLightData = Components.m_sunLight.GetComponent<HDAdditionalLightData>();
			if (Components.m_sunLightData == null)
			{
				Components.m_sunLightData = Components.m_sunLight.gameObject.AddComponent<HDAdditionalLightData>();
			}
		}
		if (Components.m_moonLight == null)
		{
			return false;
		}
		if (Components.m_moonLightData == null)
		{
			Components.m_moonLightData = Components.m_moonLight.GetComponent<HDAdditionalLightData>();
			if (Components.m_moonLightData == null)
			{
				Components.m_moonLightData = Components.m_moonLight.gameObject.AddComponent<HDAdditionalLightData>();
			}
		}
		Light[] array4 = UnityEngine.Object.FindObjectsOfType<Light>();
		if (array4.Length != 0)
		{
			array3 = array4;
			foreach (Light light2 in array3)
			{
				if (light2.type == LightType.Directional && light2 != Components.m_sunLight && light2 != Components.m_moonLight && light2.enabled)
				{
					if (AddDisabledItem(light2.gameObject) && light2.gameObject.name != "CameraLight")
					{
						light2.gameObject.SetActive(value: false);
					}
					Debug.Log(light2.name + " was disabled as it conflicts with HDRP Time Of Day. If you ever remove time of day system you can just re-enable this light source.");
				}
			}
		}
		Components.m_sunLensFlare = Components.m_sunLight.GetComponent<LensFlareComponentSRP>();
		if (Components.m_sunLensFlare == null)
		{
			Components.m_sunLensFlare = Components.m_sunLight.gameObject.AddComponent<LensFlareComponentSRP>();
		}
		if (Components.m_sunLensFlare == null)
		{
			return false;
		}
		Components.m_moonLensFlare = Components.m_moonLight.GetComponent<LensFlareComponentSRP>();
		if (Components.m_moonLensFlare == null)
		{
			Components.m_moonLensFlare = Components.m_moonLight.gameObject.AddComponent<LensFlareComponentSRP>();
		}
		if (Components.m_moonLensFlare == null)
		{
			return false;
		}
		if (Components.m_sunRotationObject == null)
		{
			return false;
		}
		SetSkySettings(m_timeOfDayProfile.TimeOfDayData.m_skyboxExposure, m_timeOfDayProfile.TimeOfDayData.m_skyboxGroundColor);
		SetupRayTracing(UseRayTracing);
		return true;
	}

	private bool SetupComponentsPrefab()
	{
		if (Components.m_timeOfDayVolume == null || Components.m_componentsObject == null)
		{
			GameObject gameObject = GameObject.Find("Time Of Day Components");
			_ = gameObject == null;
			gameObject.transform.SetParent(base.transform);
			Components.m_timeOfDayVolume = gameObject.GetComponent<Volume>();
			Components.m_componentsObject = gameObject;
		}
		return true;
	}

	private void UpdatePlayerTransform()
	{
		if (Player == null)
		{
			return;
		}
		HDRPTimeOfDayTransformTracker[] array = UnityEngine.Object.FindObjectsOfType<HDRPTimeOfDayTransformTracker>();
		if (array.Length != 0)
		{
			HDRPTimeOfDayTransformTracker[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i].SetNewPlayer(Player);
			}
		}
	}

	public static void CreateTimeOfDay(GameObject parent, bool selection = true, bool removeExisting = false)
	{
		if (removeExisting)
		{
			RemoveTimeOfDay(isCreatingTOD: true);
		}
		HDRPTimeOfDay instance = Instance;
		if (!(instance == null))
		{
			return;
		}
		instance = new GameObject("HDRP Time Of Day").AddComponent<HDRPTimeOfDay>();
		instance.SetHasBeenSetup(instance.SetupHDRPTimeOfDay());
		instance.SetStaticInstance(instance);
		SetupDefaultWeatherProfiles(instance);
		Volume[] array = UnityEngine.Object.FindObjectsOfType<Volume>();
		if (array.Length != 0)
		{
			List<Volume> list = new List<Volume>();
			Volume[] array2 = array;
			foreach (Volume item in array2)
			{
				list.Add(item);
			}
			if (parent != null)
			{
				instance.transform.SetParent(parent.transform);
			}
			instance.SetReflectionProbeProfile();
		}
	}

	public static void RemoveTimeOfDay(bool isCreatingTOD = false)
	{
		HDRPTimeOfDay instance = Instance;
		if (instance != null)
		{
			UnityEngine.Object.DestroyImmediate(instance.gameObject);
			return;
		}
		GameObject gameObject = GameObject.Find("HDRP Time Of Day");
		if (gameObject != null)
		{
			UnityEngine.Object.DestroyImmediate(gameObject);
		}
	}

	public static string GetAssetPath(string fileName)
	{
		return "";
	}

	public static void SetupDefaultWeatherProfiles(HDRPTimeOfDay timeOfDay)
	{
		_ = timeOfDay != null;
	}

	private static void CleanGaiaHDRP()
	{
	}

	private static void ProcessGaiaSetup(ref GameObject parent)
	{
	}
}
