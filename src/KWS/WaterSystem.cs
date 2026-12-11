using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace KWS;

[Serializable]
[ExecuteAlways]
public class WaterSystem : MonoBehaviour
{
	public enum ReflectionModeEnum
	{
		CubemapReflection,
		PlanarReflection,
		ScreenSpaceReflection,
		ReflectionModeGlobal
	}

	public enum PlanarReflectionResolutionQualityEnum
	{
		Ultra = 768,
		High = 512,
		Medium = 368,
		Low = 256,
		VeryLow = 128
	}

	public enum ScreenSpaceReflectionResolutionQualityEnum
	{
		Ultra = 75,
		High = 50,
		Medium = 35,
		Low = 25,
		VeryLow = 15
	}

	public enum CubemapReflectionResolutionQualityEnum
	{
		Ultra = 512,
		High = 256,
		Medium = 128,
		Low = 64
	}

	public enum ReflectionClearFlagEnum
	{
		Skybox,
		Color
	}

	public enum AntialiasingEnum
	{
		None = 1,
		MSAA2x = 2,
		MSAA4x = 4,
		MSAA8x = 8
	}

	public enum OffscreenResolutionQualityEnum
	{
		Ultra = 85,
		High = 75,
		Medium = 65,
		Low = 50,
		VeryLow = 40
	}

	private GameObject _tempGameObject;

	public bool ShowWaves;

	public FFT_GPU.SizeSetting FFT_SimulationSize = FFT_GPU.SizeSetting.Size_256;

	public bool UseMultipleSimulations;

	public float WindSpeed = 1.5f;

	public float WindRotation;

	public float WindTurbulence = 0.75f;

	public float TimeScale = 1f;

	public bool UseAnisotropicFiltering;

	public bool UseDynamicWaves;

	public bool ShowDynamicWaves;

	public int DynamicWavesAreaSize = 25;

	public int DynamicWavesSimulationFPS = 60;

	public int DynamicWavesResolutionPerMeter = 40;

	public float DynamicWavesPropagationSpeed = 0.5f;

	public bool UseDynamicWavesRainEffect;

	public float DynamicWavesRainStrength = 0.2f;

	public bool UseCausticEffect;

	public bool ShowCausticEffectSettings;

	public bool UseCausticBicubicInterpolation = true;

	public bool UseCausticDispersion = true;

	public int CausticTextureSize = 768;

	public int CausticMeshResolution = 320;

	public int CausticActiveLods = 4;

	public float CausticStrength = 1f;

	public float CausticDepthScale = 1f;

	public int MaxWaterDistance = 300;

	public bool ShowWaterCount;

	public bool ShowReflectionSettings;

	public ReflectionModeEnum ReflectionMode = ReflectionModeEnum.ScreenSpaceReflection;

	public float CubemapUpdateInterval = 6f;

	public int CubemapCullingMask;

	public CubemapReflectionResolutionQualityEnum CubemapReflectionResolutionQuality = CubemapReflectionResolutionQualityEnum.High;

	public PlanarReflectionResolutionQualityEnum PlanarReflectionResolutionQuality = PlanarReflectionResolutionQualityEnum.Medium;

	public ScreenSpaceReflectionResolutionQualityEnum ScreenSpaceReflectionResolutionQuality = ScreenSpaceReflectionResolutionQualityEnum.High;

	public ReflectionClearFlagEnum ReflectionClearFlag;

	public Color ReflectionClearColor = Color.black;

	public float ReflectionClipPlaneOffset = 0.002f;

	public int ReflectioDepthHolesFillDistance = 5;

	public bool UseAnisotropicReflections;

	public bool AnisotropicReflectionsHighQuality;

	public float AnisotropicReflectionsScale = 1f;

	public bool ReflectSun = true;

	public float ReflectedSunCloudinessStrength = 0.04f;

	public float ReflectedSunStrength = 1f;

	public bool ShowRendering;

	public bool UseOffscreenRendering;

	public AntialiasingEnum OffscreenRenderingAntialiasing = AntialiasingEnum.None;

	public OffscreenResolutionQualityEnum OffscreenResolutionQuality = OffscreenResolutionQualityEnum.High;

	private FFTGPURender _fftGPURender;

	private KW_ShorelineWaves _shorelineWaves;

	private KW_FlowMap _flowMap;

	private KW_FluidsSimulation2D _fluidsSimulation;

	private KW_DynamicWaves _dynamicWaves;

	public List<Material> waterSharedMaterials = new List<Material>();

	public static WaterSystem Instance = null;

	private KW_Extensions.AsyncInitializingStatusEnum shoreLineInitializingStatus;

	private KW_Extensions.AsyncInitializingStatusEnum flowmapInitializingStatus;

	private KW_Extensions.AsyncInitializingStatusEnum fluidsSimInitializingStatus;

	private const int waterLayer = 4;

	private const float MaxTesselationFactor = 10f;

	private const int BakeFluidsLimitFrames = 200;

	private int currentBakeFluidsFrames;

	private const int DepthMaskTextureHeightLimit = 540;

	private KW_CustomFixedUpdate fixedUpdateFluids;

	private KW_CustomFixedUpdate fixedUpdateBakingFluids;

	private KW_CustomFixedUpdate fixedUpdateDynamicWaves;

	private bool _lastWaterVisible;

	public static Camera _currentCamera;

	private WaterBody oldWaterBody;

	private RaycastHit[] hit = new RaycastHit[5];

	private float m_UpdateTime = 1f;

	private int m_UpdateCount;

	private KWS_WaterPassHandler waterPassHandler;

	private KWS_CameraReflection reflection;

	private bool isWaterPlatformSpecificResourcesInitialized;

	public FFTGPURender fftGPURender
	{
		get
		{
			if (_fftGPURender == null)
			{
				_fftGPURender = _tempGameObject.AddComponent<FFTGPURender>();
			}
			return _fftGPURender;
		}
	}

	private KW_ShorelineWaves shorelineWaves
	{
		get
		{
			if (_shorelineWaves == null)
			{
				_shorelineWaves = _tempGameObject.AddComponent<KW_ShorelineWaves>();
			}
			return _shorelineWaves;
		}
	}

	private KW_FlowMap flowMap
	{
		get
		{
			if (_flowMap == null)
			{
				_flowMap = _tempGameObject.AddComponent<KW_FlowMap>();
			}
			return _flowMap;
		}
	}

	private KW_FluidsSimulation2D fluidsSimulation
	{
		get
		{
			if (_fluidsSimulation == null)
			{
				_fluidsSimulation = _tempGameObject.AddComponent<KW_FluidsSimulation2D>();
			}
			return _fluidsSimulation;
		}
	}

	private KW_DynamicWaves dynamicWaves
	{
		get
		{
			if (_dynamicWaves == null)
			{
				_dynamicWaves = _tempGameObject.AddComponent<KW_DynamicWaves>();
			}
			return _dynamicWaves;
		}
	}

	public static List<WaterBody> ActiveWaterInstances { get; private set; } = new List<WaterBody>();

	public static List<WaterBody> AllWaterInstances { get; private set; } = new List<WaterBody>();

	public WaterBody ImportWaterBody { get; private set; }

	public void AddMaterialToWaterRendering(Material additionalMaterial)
	{
		if (!(additionalMaterial == null) && !waterSharedMaterials.Contains(additionalMaterial))
		{
			waterSharedMaterials.Add(additionalMaterial);
		}
	}

	public void RemoveMaterialFromWaterRendering(Material additionalMaterial)
	{
		if (!(additionalMaterial == null) && waterSharedMaterials.Contains(additionalMaterial))
		{
			waterSharedMaterials.Remove(additionalMaterial);
		}
	}

	public List<Material> GetWaterRenderingMaterials()
	{
		return waterSharedMaterials;
	}

	public static bool IsCanRendererForCurrentCamera()
	{
		if (Application.isPlaying)
		{
			return _currentCamera.cameraType == CameraType.Game;
		}
		return _currentCamera.cameraType == CameraType.SceneView;
	}

	private GameObject CreateTempGameobject(string name, Transform parent)
	{
		GameObject obj = new GameObject(name);
		obj.hideFlags = HideFlags.HideAndDontSave;
		obj.transform.parent = parent;
		obj.transform.localPosition = Vector3.zero;
		return obj;
	}

	public KW_WaterSurfaceData GetWaterSurfaceData(Vector3 worldPosition)
	{
		return fftGPURender.GetWaterSurfaceData(worldPosition);
	}

	private void Awake()
	{
		Vector2Int screenSizeLimited = KWS_CoreUtils.GetScreenSizeLimited();
		if (!WaterBody.IsRTHandleInitialized)
		{
			KWS_RTHandles.Initialize(screenSizeLimited.x, screenSizeLimited.y, scaledRTsupportsMSAA: false, MSAASamples.None);
		}
		SetWaterDistance();
	}

	public void SetWaterDistance()
	{
		float[] array = new float[32];
		array[LayerMask.NameToLayer("Water")] = MaxWaterDistance;
		if (Camera.main != null)
		{
			Camera.main.layerCullDistances = array;
		}
	}

	private void OnEnable()
	{
		if (_tempGameObject == null)
		{
			_tempGameObject = CreateTempGameobject("TemporaryWaterGlobalResources", base.gameObject.transform);
		}
		SubscribeBeforeCameraRendering();
		SubscribeAfterCameraRendering();
		Instance = this;
	}

	public void CalcImportantWaterBody()
	{
		int layerMask = 17;
		Physics.Raycast(_currentCamera.ScreenPointToRay(_currentCamera.ViewportToScreenPoint(new Vector3(0.5f, 0.5f, _currentCamera.nearClipPlane))), out hit[0], float.MaxValue, layerMask);
		Physics.Raycast(_currentCamera.ScreenPointToRay(_currentCamera.ViewportToScreenPoint(new Vector3(0.25f, 0.5f, _currentCamera.nearClipPlane))), out hit[1], float.MaxValue, layerMask);
		Physics.Raycast(_currentCamera.ScreenPointToRay(_currentCamera.ViewportToScreenPoint(new Vector3(0.5f, 0.25f, _currentCamera.nearClipPlane))), out hit[2], float.MaxValue, layerMask);
		Physics.Raycast(_currentCamera.ScreenPointToRay(_currentCamera.ViewportToScreenPoint(new Vector3(0.75f, 0.5f, _currentCamera.nearClipPlane))), out hit[3], float.MaxValue, layerMask);
		Physics.Raycast(_currentCamera.ScreenPointToRay(_currentCamera.ViewportToScreenPoint(new Vector3(0.5f, 0.75f, _currentCamera.nearClipPlane))), out hit[4], float.MaxValue, layerMask);
		WaterBody waterBody = null;
		float num = float.MaxValue;
		for (int i = 0; i < 5; i++)
		{
			if (!(hit[i].collider == null))
			{
				WaterBody component = hit[i].collider.gameObject.GetComponent<WaterBody>();
				if (component != null && component.ReflectionMode == ReflectionModeEnum.ScreenSpaceReflection && component != null && hit[i].distance < num)
				{
					waterBody = component;
					num = hit[i].distance;
				}
			}
		}
		if (ImportWaterBody == null && waterBody == null)
		{
			foreach (WaterBody activeWaterInstance in ActiveWaterInstances)
			{
				float num2 = Math.Abs(_currentCamera.transform.position.y - activeWaterInstance.transform.position.y);
				if (Math.Abs(_currentCamera.transform.position.y - activeWaterInstance.transform.position.y) < num && (activeWaterInstance.ReflectionMode == ReflectionModeEnum.ScreenSpaceReflection || activeWaterInstance.ReflectionMode == ReflectionModeEnum.ReflectionModeGlobal))
				{
					num = num2;
					waterBody = activeWaterInstance;
				}
			}
		}
		if (waterBody != null)
		{
			ImportWaterBody = waterBody;
		}
	}

	private void OnDisable()
	{
		_lastWaterVisible = false;
		ReleaseCommonResources();
		UnsubscribeBeforeCameraRendering();
		UnsubscribeAfterCameraRendering();
	}

	private void OnBeforeCameraRendering(ScriptableRenderContext ctx, Camera cam)
	{
		if (cam.cameraType != CameraType.Game && cam.cameraType != CameraType.SceneView)
		{
			return;
		}
		_currentCamera = cam;
		CalcImportantWaterBody();
		if (!isWaterPlatformSpecificResourcesInitialized)
		{
			InitializeWaterPlatformSpecificResources();
		}
		waterPassHandler.OnBeginCameraRendering(ctx, cam);
		bool flag = false;
		foreach (WaterBody activeWaterInstance in ActiveWaterInstances)
		{
			if (activeWaterInstance.UseGlobalWave)
			{
				flag = true;
				break;
			}
		}
		m_UpdateCount++;
		if (m_UpdateCount % 3 == 0)
		{
			RenderGlobalWater(flag);
		}
		if (flag)
		{
			if (KW_WaterDynamicScripts.IsRequiredBuoyancyRendering())
			{
				fftGPURender.UpdateFFT_HeightData(UseMultipleSimulations);
			}
			else
			{
				fftGPURender.isBuoyancyDataReadCompleted = false;
			}
		}
		foreach (WaterBody activeWaterInstance2 in ActiveWaterInstances)
		{
			activeWaterInstance2.OnBeforeCameraRendering(cam);
		}
	}

	private void OnAfterCameraRendering(Camera cam)
	{
		if (cam.cameraType != CameraType.Game)
		{
			_ = cam.cameraType;
			_ = 2;
		}
	}

	private void SubscribeBeforeCameraRendering()
	{
		RenderPipelineManager.beginCameraRendering += RenderPipelineManagerOnbeginCameraRendering;
	}

	private void UnsubscribeBeforeCameraRendering()
	{
		RenderPipelineManager.beginCameraRendering -= RenderPipelineManagerOnbeginCameraRendering;
	}

	private void RenderPipelineManagerOnbeginCameraRendering(ScriptableRenderContext ctx, Camera cam)
	{
		OnBeforeCameraRendering(ctx, cam);
	}

	private void SubscribeAfterCameraRendering()
	{
		RenderPipelineManager.endCameraRendering += RenderPipelineManagerOnendCameraRendering;
	}

	private void UnsubscribeAfterCameraRendering()
	{
		RenderPipelineManager.endCameraRendering -= RenderPipelineManagerOnendCameraRendering;
	}

	private void RenderPipelineManagerOnendCameraRendering(ScriptableRenderContext ctx, Camera cam)
	{
		OnAfterCameraRendering(cam);
	}

	private void RenderDynamicWaves()
	{
		if (IsCanRendererForCurrentCamera())
		{
			dynamicWaves.RenderWaves(_currentCamera, DynamicWavesSimulationFPS, DynamicWavesAreaSize, DynamicWavesResolutionPerMeter, DynamicWavesPropagationSpeed, UseDynamicWavesRainEffect ? DynamicWavesRainStrength : 0f);
		}
	}

	private async void RenderGlobalWater(bool bUseGlobal)
	{
		float currentDeltaTime = KW_Extensions.DeltaTime();
		if (UseDynamicWaves)
		{
			if (fixedUpdateDynamicWaves == null)
			{
				fixedUpdateDynamicWaves = new KW_CustomFixedUpdate(RenderDynamicWaves, 2);
			}
			fixedUpdateDynamicWaves.Update(currentDeltaTime, 1f / (float)DynamicWavesSimulationFPS);
		}
		foreach (WaterBody activeWaterInstance in ActiveWaterInstances)
		{
			foreach (Material waterSharedMaterial in activeWaterInstance.waterSharedMaterials)
			{
				if (!(waterSharedMaterial == null))
				{
					waterSharedMaterial.SetKeyword(KWS_ShaderConstants.WaterKeywords.KW_DYNAMIC_WAVES, UseDynamicWaves);
				}
			}
			if (activeWaterInstance.UseGlobalWave)
			{
				activeWaterInstance.FFT_SimulationSize = FFT_SimulationSize;
				activeWaterInstance.WindSpeed = WindSpeed;
				activeWaterInstance.WindRotation = WindRotation;
				activeWaterInstance.WindTurbulence = WindTurbulence;
				activeWaterInstance.TimeScale = TimeScale;
				activeWaterInstance.UseMultipleSimulations = UseMultipleSimulations;
			}
		}
		foreach (Material waterSharedMaterial2 in waterSharedMaterials)
		{
			if (!(waterSharedMaterial2 == null))
			{
				waterSharedMaterial2.SetKeyword(KWS_ShaderConstants.WaterKeywords.KW_DYNAMIC_WAVES, UseDynamicWaves);
				waterSharedMaterial2.SetKeyword(KWS_ShaderConstants.WaterKeywords.USE_CAUSTIC, UseCausticEffect);
			}
		}
		if (bUseGlobal)
		{
			fftGPURender.TimeScale = TimeScale;
			fftGPURender.WindTurbulence = WindTurbulence;
			fftGPURender.FFT_SimulationSize = FFT_SimulationSize;
			fftGPURender.WindSpeed = WindSpeed;
			fftGPURender.WindRotation = WindRotation;
			fftGPURender.UseMultipleSimulations = UseMultipleSimulations;
			fftGPURender.UseAnisotropicFiltering = UseAnisotropicFiltering;
			fftGPURender.RenderFFT(UseMultipleSimulations, null);
		}
	}

	private void UpdateShaderParameters()
	{
		float value = Mathf.Max(WindSpeed, 2f);
		int num = Mathf.RoundToInt(Mathf.Log((float)FFT_SimulationSize, 2f)) - 4;
		float value2 = Mathf.Lerp((float)num / 2f + 0.5f, (float)num / 2f + 1.5f, Mathf.Clamp01(WindSpeed / 3f));
		float value3 = (float)(Mathf.RoundToInt(Mathf.Log((float)FFT_SimulationSize, 2f)) - 5) / 4f;
		foreach (WaterBody activeWaterInstance in ActiveWaterInstances)
		{
			foreach (Material waterSharedMaterial in activeWaterInstance.waterSharedMaterials)
			{
				if (!(waterSharedMaterial == null))
				{
					waterSharedMaterial.SetFloat(KWS_ShaderConstants.WaterID.KW_FFT_Size_Normalized, value3);
					waterSharedMaterial.SetFloat(KWS_ShaderConstants.WaterID.KW_WindSpeed, WindSpeed);
					waterSharedMaterial.SetKeyword(KWS_ShaderConstants.WaterKeywords.USE_MULTIPLE_SIMULATIONS, UseMultipleSimulations);
					waterSharedMaterial.SetFloat(KWS_ShaderConstants.WaterID._TesselationMaxDisplace, value);
					waterSharedMaterial.SetFloat(KWS_ShaderConstants.WaterID.KW_NormalScattering_Lod, value2);
				}
			}
			if (activeWaterInstance.UseGlobalWave)
			{
				activeWaterInstance.FFT_SimulationSize = FFT_SimulationSize;
				activeWaterInstance.WindSpeed = WindSpeed;
				activeWaterInstance.WindRotation = WindRotation;
				activeWaterInstance.WindTurbulence = WindTurbulence;
				activeWaterInstance.TimeScale = TimeScale;
				activeWaterInstance.UseMultipleSimulations = UseMultipleSimulations;
			}
		}
		foreach (Material waterSharedMaterial2 in waterSharedMaterials)
		{
			if (!(waterSharedMaterial2 == null))
			{
				waterSharedMaterial2.SetFloat(KWS_ShaderConstants.WaterID.KW_FFT_Size_Normalized, value3);
				waterSharedMaterial2.SetFloat(KWS_ShaderConstants.WaterID.KW_WindSpeed, WindSpeed);
				waterSharedMaterial2.SetKeyword(KWS_ShaderConstants.WaterKeywords.USE_MULTIPLE_SIMULATIONS, UseMultipleSimulations);
				waterSharedMaterial2.SetFloat(KWS_ShaderConstants.WaterID._TesselationMaxDisplace, value);
				waterSharedMaterial2.SetFloat(KWS_ShaderConstants.WaterID.KW_NormalScattering_Lod, value2);
			}
		}
	}

	private void InitializeWaterPlatformSpecificResources()
	{
		if (waterPassHandler == null)
		{
			waterPassHandler = _tempGameObject.AddComponent<KWS_WaterPassHandler>();
		}
		if (reflection == null)
		{
			reflection = _tempGameObject.AddComponent<KWS_CameraReflection>();
		}
		isWaterPlatformSpecificResourcesInitialized = true;
	}

	private void ReleaseCommonResources()
	{
		fftGPURender.ReleaseCommonResources();
	}
}
