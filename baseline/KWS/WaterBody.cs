using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Common;
using UnityEngine;

namespace KWS;

[Serializable]
[ExecuteAlways]
public class WaterBody : MonoBehaviour
{
	public enum QualityEnum
	{
		High,
		Medium,
		Low
	}

	public enum RefractionModeEnum
	{
		Simple,
		PhysicalAproximationIOR
	}

	public enum FoamShadowMode
	{
		None,
		CastOnly,
		CastAndReceive
	}

	public enum WaterMeshTypeEnum
	{
		Infinite,
		Finite,
		CustomMesh,
		CustomParent
	}

	public enum VolumetricLightFilterEnum
	{
		Bilateral,
		Gaussian
	}

	public enum VolumetricLightResolutionQualityEnum
	{
		Ultra = 75,
		High = 50,
		Medium = 35,
		Low = 25,
		VeryLow = 15
	}

	public enum FlowmapTextureResolutionEnum
	{
		_512 = 0x200,
		_1024 = 0x400,
		_2048 = 0x800,
		_4096 = 0x1000,
		_8192 = 0x2000
	}

	public enum UnderwaterResolutionQualityEnum
	{
		High = 50,
		Medium = 35,
		Low = 25,
		VeryLow = 15
	}

	public bool ShowColorSettings = true;

	public float Transparent = 10f;

	public Color WaterColor = new Color(35f / 51f, 0.88235295f, 0.9411765f);

	public Color TurbidityColor = new Color(2f / 51f, 22f / 51f, 20f / 51f);

	public float Turbidity = 0.08f;

	public bool useCull = true;

	public bool useReflection = true;

	public bool UseGlobalWave = true;

	public bool ShowWaves;

	public FFT_GPU.SizeSetting FFT_SimulationSize = FFT_GPU.SizeSetting.Size_256;

	public bool UseMultipleSimulations;

	public float WindSpeed = 1.5f;

	public float WindRotation;

	public float WindTurbulence = 0.75f;

	public float TimeScale = 1f;

	public bool ShowRefractionSettings;

	public RefractionModeEnum RefractionMode = RefractionModeEnum.PhysicalAproximationIOR;

	public float RefractionAproximatedDepth = 2f;

	public float RefractionSimpleStrength = 0.25f;

	public bool UseRefractionDispersion = true;

	public float RefractionDispersionStrength = 0.35f;

	public bool UseVolumetricLight;

	public bool ShowVolumetricLightSettings;

	public VolumetricLightResolutionQualityEnum VolumetricLightResolutionQuality = VolumetricLightResolutionQualityEnum.High;

	public int VolumetricLightIteration = 4;

	public float VolumetricLightBlurRadius = 2f;

	public VolumetricLightFilterEnum VolumetricLightFilter;

	public bool UseFlow;

	public bool ShowFlowMap;

	public bool UseFlowVertex;

	public float FlowMapSpeed = 1f;

	public bool FlowMapInEditMode;

	public Vector3 FlowMapAreaPosition = new Vector3(0f, 0f, 0f);

	public int FlowMapAreaSize = 200;

	public FlowmapTextureResolutionEnum FlowMapTextureResolution = FlowmapTextureResolutionEnum._2048;

	public float FlowMapBrushStrength = 0.75f;

	public bool UseFluidsSimulation;

	public int FluidsAreaSize = 40;

	public int FluidsSimulationIterrations = 2;

	public int FluidsTextureSize = 1024;

	public int FluidsSimulationFPS = 60;

	public float FluidsSpeed = 1f;

	public float FluidsFoamStrength = 0.5f;

	public bool UseDynamicWaves = true;

	public bool ShowDynamicWaves;

	public bool UseShorelineRendering;

	public bool ShowShorelineMap;

	public QualityEnum FoamLodQuality = QualityEnum.Medium;

	public bool FoamCastShadows = true;

	public bool FoamReceiveShadows;

	public bool ShorelineInEditMode;

	public Vector3 ShorelineAreaPosition;

	public int ShorelineAreaSize = 512;

	public QualityEnum ShorelineCurvedSurfacesQuality = QualityEnum.Medium;

	public bool UseCausticEffect;

	public bool ShowCausticEffectSettings;

	public bool UseDepthCausticScale;

	public bool CausticDepthScaleInEditMode;

	public Vector3 CausticOrthoDepthPosition = Vector3.positiveInfinity;

	public int CausticOrthoDepthAreaSize = 512;

	public int CausticOrthoDepthTextureResolution = 2048;

	public bool UseUnderwaterEffect;

	public bool ShowUnderwaterEffectSettings;

	public bool UseUnderwaterBlur = true;

	public UnderwaterResolutionQualityEnum UnderwaterResolutionQuality = UnderwaterResolutionQualityEnum.High;

	public float UnderwaterBlurRadius = 1f;

	public bool ShowReflectionSettings;

	public WaterSystem.ReflectionModeEnum ReflectionMode = WaterSystem.ReflectionModeEnum.ReflectionModeGlobal;

	public bool ShowRendering;

	public WaterMeshTypeEnum WaterMeshType;

	public bool UseFiltering = true;

	public bool UseAnisotropicFiltering;

	public bool DrawToPosteffectsDepth;

	public int MeshQuality = 10;

	public Vector3 MeshSize = new Vector3(10f, 10f, 10f);

	public bool UseTesselation = true;

	public float TesselationFactor = 0.6f;

	public float TesselationMaxDistance = 1000f;

	public static bool IsRTHandleInitialized;

	[SerializeField]
	private string _waterGUID;

	private GameObject _tempGameObject;

	private Transform _waterTransform;

	public MeshRenderer _waterMeshRenderer;

	private MeshFilter _waterMeshFilter;

	private bool isWaterCommonResourcesInitialized;

	public List<Material> waterSharedMaterials = new List<Material>();

	public Bounds m_WaterBounds;

	public float m_WaterRadius;

	private FFTGPURender _fftGPURender;

	private KW_ShorelineWaves _shorelineWaves;

	private KW_FlowMap _flowMap;

	public int m_index = -1;

	private KW_FluidsSimulation2D _fluidsSimulation;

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

	public Mesh CustomMesh { get; set; }

	public string WaterGUID
	{
		get
		{
			if (string.IsNullOrEmpty(_waterGUID))
			{
				Debug.LogError("Water GUID is empty ");
			}
			Debug.Log("Water GUID is empty " + _waterGUID);
			return _waterGUID;
		}
	}

	public Vector3 WaterMeshWorldPosition
	{
		get
		{
			if (!(WaterMeshTransform != null))
			{
				return base.transform.position;
			}
			return WaterMeshTransform.position;
		}
	}

	public Vector3 WaterWorldPosition => _waterTransform.position;

	public Material WaterMaterial { get; private set; }

	public Mesh WaterMesh { get; private set; }

	public GameObject WaterMeshGameObject { get; private set; }

	public Transform WaterMeshTransform { get; private set; }

	public Material OldWaterMaterial { get; private set; }

	public bool IsWaterVisible { get; private set; }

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
				_shorelineWaves.WaterInstance = this;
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
				_flowMap.WaterInstance = this;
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
				_fluidsSimulation.WaterInstance = this;
			}
			return _fluidsSimulation;
		}
	}

	public Material MaskDepthNormalMaterial { get; set; }

	public bool IsVisableInCamera { get; private set; }

	public bool IsVisableInCamera2
	{
		get
		{
			Bounds worldSpaceBounds = GetWorldSpaceBounds();
			Camera main = Camera.main;
			_ = base.transform.position;
			bool flag = false;
			Vector3 vector = main.WorldToViewportPoint(worldSpaceBounds.min);
			if (vector.z < 0f)
			{
				flag = false;
			}
			if (vector.z > main.farClipPlane)
			{
				flag = false;
			}
			if (vector.x < 0f || vector.y < 0f || vector.x > 1f || vector.y > 1f)
			{
				flag = false;
			}
			bool flag2 = false;
			Vector3 vector2 = main.WorldToViewportPoint(worldSpaceBounds.max);
			if (vector2.z < 0f)
			{
				flag2 = false;
			}
			if (vector2.z > main.farClipPlane)
			{
				flag2 = false;
			}
			if (vector2.x < 0f || vector2.y < 0f || vector2.x > 1f || vector2.y > 1f)
			{
				flag2 = false;
			}
			return flag2 || flag;
		}
	}

	public int BakedFluidsSimPercentPassed { get; private set; }

	public event Action OnWaterRelease;

	public Bounds GetWorldSpaceBounds()
	{
		if (!(_waterMeshRenderer != null))
		{
			return new Bounds(_waterTransform.position, Vector3.one);
		}
		return _waterMeshRenderer.bounds;
	}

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

	private void Awake()
	{
		_waterTransform = base.transform;
		if (!WaterSystem.AllWaterInstances.Contains(this))
		{
			WaterSystem.AllWaterInstances.Add(this);
		}
		Vector2Int screenSizeLimited = KWS_CoreUtils.GetScreenSizeLimited();
		if (!IsRTHandleInitialized)
		{
			KWS_RTHandles.Initialize(screenSizeLimited.x, screenSizeLimited.y, scaledRTsupportsMSAA: false, MSAASamples.None);
		}
		MeshRenderer[] componentsInChildren = base.gameObject.GetComponentsInChildren<MeshRenderer>();
		if (componentsInChildren.Length != 0)
		{
			m_WaterBounds = componentsInChildren[0].bounds;
			for (int i = 1; i < componentsInChildren.Length; i++)
			{
				m_WaterBounds.Encapsulate(componentsInChildren[i].bounds);
			}
		}
		m_WaterRadius = m_WaterBounds.extents.magnitude;
	}

	private void OnEnable()
	{
		if (!Application.isPlaying && !WaterSystem.AllWaterInstances.Contains(this))
		{
			WaterSystem.AllWaterInstances.Add(this);
		}
		if (!WaterSystem.ActiveWaterInstances.Contains(this))
		{
			WaterSystem.ActiveWaterInstances.Add(this);
		}
		WorldServices.RefreshCullInfo();
	}

	private void OnDestroy()
	{
		if (WaterSystem.AllWaterInstances.Contains(this))
		{
			WaterSystem.AllWaterInstances.Remove(this);
		}
		if (WaterSystem.ActiveWaterInstances.Contains(this))
		{
			WaterSystem.ActiveWaterInstances.Remove(this);
		}
		WorldServices.RefreshCullInfo();
	}

	private void OnDisable()
	{
		if (!Application.isPlaying && WaterSystem.AllWaterInstances.Contains(this))
		{
			WaterSystem.AllWaterInstances.Remove(this);
		}
		if (WaterSystem.ActiveWaterInstances.Contains(this))
		{
			WaterSystem.ActiveWaterInstances.Remove(this);
		}
		WorldServices.RefreshCullInfo();
	}

	public void OnBeforeCameraRendering(Camera cam)
	{
		RenderWater();
	}

	private GameObject CreateTempGameobject(string name, Transform parent)
	{
		GameObject obj = new GameObject(name);
		obj.hideFlags = HideFlags.HideAndDontSave;
		obj.transform.parent = parent;
		obj.transform.localPosition = Vector3.zero;
		return obj;
	}

	private GameObject InitializeWaterMeshGameObject(string name, int waterLayer, Transform parent)
	{
		GameObject obj = new GameObject(name);
		obj.hideFlags = HideFlags.DontSave;
		obj.layer = waterLayer;
		obj.transform.parent = parent;
		obj.transform.localPosition = Vector3.zero;
		return obj;
	}

	private Mesh InitializeInfiniteMesh(int meshQuality, float domainSize)
	{
		float maxSizeMeters = 1000f;
		Camera main = Camera.main;
		if (main != null)
		{
			maxSizeMeters = main.farClipPlane;
		}
		int quadsPerStartSize = (meshQuality + 1) * 4;
		return KW_MeshGenerator.GeneratePlane(domainSize * 2f, quadsPerStartSize, maxSizeMeters);
	}

	public static Mesh InitializeFiniteMesh(int meshQuality, Vector3 size)
	{
		return KW_MeshGenerator.GenerateFinitePlane((meshQuality + 1) * 4, size);
	}

	public void InitializeOrUpdateMesh()
	{
		if (WaterMesh != null && (WaterMeshType == WaterMeshTypeEnum.Infinite || WaterMeshType == WaterMeshTypeEnum.Finite))
		{
			KW_Extensions.SafeDestroy(WaterMesh);
		}
		if (WaterMeshType == WaterMeshTypeEnum.Infinite)
		{
			WaterMesh = InitializeInfiniteMesh(MeshQuality, 10f);
		}
		if (WaterMeshType == WaterMeshTypeEnum.Finite)
		{
			WaterMesh = InitializeFiniteMesh(MeshQuality, MeshSize);
		}
		if (WaterMeshType == WaterMeshTypeEnum.CustomMesh && CustomMesh == null)
		{
			WaterMesh = null;
		}
		if (WaterMeshTransform != null && WaterMeshGameObject != base.gameObject)
		{
			WaterMeshTransform.localPosition = Vector3.zero;
		}
		if (_waterMeshFilter != null && WaterMeshGameObject != base.gameObject)
		{
			_waterMeshFilter.sharedMesh = WaterMesh;
		}
		if (WaterMesh != null && WaterMeshType == WaterMeshTypeEnum.CustomParent)
		{
			OldWaterMaterial = base.gameObject.GetComponent<MeshRenderer>().sharedMaterial;
		}
	}

	public void InitializeOrUpdateCustomMesh()
	{
		if (CustomMesh != null)
		{
			WaterMesh = CustomMesh;
			if (WaterMeshTransform != null && WaterMeshGameObject != base.gameObject)
			{
				WaterMeshTransform.localPosition = Vector3.zero;
			}
			if (_waterMeshFilter != null)
			{
				_waterMeshFilter.sharedMesh = WaterMesh;
			}
		}
	}

	public static void UpdateInfiniteWaterMeshPosition(Camera cam, Transform waterMeshTransform)
	{
		if (cam != null && waterMeshTransform != null)
		{
			Vector3 position = waterMeshTransform.position;
			Vector3 position2 = cam.transform.position;
			Vector3 vector = new Vector3(position2.x, position.y, position2.z);
			if (Vector3.Distance(position, vector) >= KWS_Settings.Water.UpdatePositionEveryMeters)
			{
				waterMeshTransform.position = vector;
			}
		}
	}

	public void InitializeWaterCommonResources()
	{
		if (_tempGameObject == null)
		{
			_tempGameObject = CreateTempGameobject("TemporaryWaterResources", _waterTransform);
		}
		waterSharedMaterials.Clear();
		if (WaterMeshType != WaterMeshTypeEnum.CustomParent)
		{
			WaterMeshGameObject = InitializeWaterMeshGameObject("WaterMesh", 4, _tempGameObject.transform);
			WaterMeshTransform = WaterMeshGameObject.transform;
			_waterMeshRenderer = WaterMeshGameObject.AddComponent<MeshRenderer>();
			_waterMeshFilter = WaterMeshGameObject.AddComponent<MeshFilter>();
		}
		else
		{
			WaterMeshGameObject = base.gameObject;
			WaterMeshTransform = WaterMeshGameObject.transform;
			_waterMeshRenderer = WaterMeshGameObject.GetComponent<MeshRenderer>();
			_waterMeshFilter = WaterMeshGameObject.GetComponent<MeshFilter>();
		}
		InitializeOrUpdateCustomMesh();
		InitializeWaterMaterial(UseTesselation);
		InitializeOrUpdateMesh();
		isWaterCommonResourcesInitialized = true;
	}

	public void InitializeWaterMaterial(bool useTesselation)
	{
		RemoveMaterialFromWaterRendering(WaterMaterial);
		KW_Extensions.SafeDestroy(WaterMaterial);
		string shaderName = ((useTesselation && SystemInfo.graphicsShaderLevel >= 46) ? KWS_ShaderConstants.ShaderNames.WaterTesselatedShaderName : KWS_ShaderConstants.ShaderNames.WaterShaderName);
		WaterMaterial = KWS_CoreUtils.CreateMaterial(shaderName);
		AddMaterialToWaterRendering(WaterMaterial);
		if (_waterMeshRenderer != null)
		{
			_waterMeshRenderer.sharedMaterial = WaterMaterial;
		}
	}

	private bool IsWaterVisibleForCamera(Camera cam)
	{
		Plane[] planes = GeometryUtility.CalculateFrustumPlanes(cam);
		Bounds worldSpaceBounds = GetWorldSpaceBounds();
		return GeometryUtility.TestPlanesAABB(planes, worldSpaceBounds);
	}

	private void OnBecameVisible()
	{
		IsVisableInCamera = true;
	}

	private void OnBecameInvisible()
	{
		IsVisableInCamera = false;
	}

	private void UpdateActiveWaterInstancesInfo()
	{
		if (IsWaterVisible == _lastWaterVisible)
		{
			return;
		}
		_lastWaterVisible = IsWaterVisible;
		if (IsWaterVisible)
		{
			if (!WaterSystem.ActiveWaterInstances.Contains(this))
			{
				WaterSystem.ActiveWaterInstances.Add(this);
			}
		}
		else if (WaterSystem.ActiveWaterInstances.Contains(this))
		{
			WaterSystem.ActiveWaterInstances.Remove(this);
		}
	}

	public async void RenderWater()
	{
		if (WaterSystem._currentCamera == null)
		{
			return;
		}
		_waterTransform.localScale = Vector3.one;
		if (!isWaterCommonResourcesInitialized)
		{
			InitializeWaterCommonResources();
		}
		float currentDeltaTime = KW_Extensions.DeltaTime();
		if (WaterMeshType == WaterMeshTypeEnum.Infinite)
		{
			UpdateInfiniteWaterMeshPosition(WaterSystem._currentCamera, WaterMeshTransform);
		}
		if (!UseGlobalWave)
		{
			fftGPURender.RenderFFT(UseMultipleSimulations, this);
		}
		if (!UseGlobalWave)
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
		if (UseShorelineRendering)
		{
			if (shoreLineInitializingStatus == KW_Extensions.AsyncInitializingStatusEnum.NonInitialized)
			{
				shoreLineInitializingStatus = KW_Extensions.AsyncInitializingStatusEnum.StartedInitialize;
				RenderShorelineWavesWithFoam();
			}
			UpdateShorelineLods();
		}
		else if (shoreLineInitializingStatus == KW_Extensions.AsyncInitializingStatusEnum.Initialized)
		{
			shorelineWaves.Release();
			shoreLineInitializingStatus = KW_Extensions.AsyncInitializingStatusEnum.NonInitialized;
		}
		if (UseFlow && !UseFlowVertex)
		{
			if (flowmapInitializingStatus == KW_Extensions.AsyncInitializingStatusEnum.NonInitialized)
			{
				flowmapInitializingStatus = KW_Extensions.AsyncInitializingStatusEnum.StartedInitialize;
				await ReadFlowMap();
			}
		}
		else if (flowmapInitializingStatus == KW_Extensions.AsyncInitializingStatusEnum.Initialized)
		{
			flowMap.Release();
			flowmapInitializingStatus = KW_Extensions.AsyncInitializingStatusEnum.NonInitialized;
		}
		if (UseFlow && !UseFlowVertex && UseFluidsSimulation && fluidsSimInitializingStatus == KW_Extensions.AsyncInitializingStatusEnum.NonInitialized)
		{
			fluidsSimInitializingStatus = KW_Extensions.AsyncInitializingStatusEnum.StartedInitialize;
			await ReadPrebakedFluidsSimulation();
		}
		if (UseFlow && UseFluidsSimulation && !UseFlowVertex)
		{
			if (fixedUpdateFluids == null)
			{
				fixedUpdateFluids = new KW_CustomFixedUpdate(RenderFluidsSimulation, 1);
			}
			fixedUpdateFluids.Update(currentDeltaTime, 1f / (float)FluidsSimulationFPS);
		}
		else if (fluidsSimInitializingStatus == KW_Extensions.AsyncInitializingStatusEnum.Initialized)
		{
			fluidsSimulation.Release();
			fluidsSimInitializingStatus = KW_Extensions.AsyncInitializingStatusEnum.NonInitialized;
		}
		if (fluidsSimInitializingStatus == KW_Extensions.AsyncInitializingStatusEnum.BakingStarted)
		{
			if (fixedUpdateBakingFluids == null)
			{
				fixedUpdateBakingFluids = new KW_CustomFixedUpdate(BakeFluidSimulationFrame, 2);
			}
			fixedUpdateBakingFluids.Update(currentDeltaTime, 1f / 60f);
		}
		_waterMeshRenderer.enabled = !WaterSystem.Instance.UseOffscreenRendering;
		UpdateShaderParameters();
	}

	private void RenderFluidsSimulation()
	{
		if (fluidsSimInitializingStatus == KW_Extensions.AsyncInitializingStatusEnum.Initialized && WaterSystem.IsCanRendererForCurrentCamera())
		{
			fluidsSimulation.AddMaterialsToWaterRendering(waterSharedMaterials);
			for (int i = 0; i < FluidsSimulationIterrations; i++)
			{
				fluidsSimulation.RenderFluids(WaterSystem._currentCamera, base.transform.position, FluidsAreaSize, FluidsTextureSize, FluidsSpeed, FluidsFoamStrength, WaterGUID);
			}
		}
	}

	public async void RenderShorelineWavesWithFoam()
	{
		shoreLineInitializingStatus = ((await shorelineWaves.RenderShorelineWavesWithFoam(ShorelineAreaSize, ShorelineAreaPosition, WaterGUID)) ? KW_Extensions.AsyncInitializingStatusEnum.Initialized : KW_Extensions.AsyncInitializingStatusEnum.Failed);
	}

	public void UpdateShaderParameters()
	{
		Shader.SetGlobalFloat("KW_CameraRotation", WaterSystem._currentCamera.transform.eulerAngles.y / 360f);
		Shader.SetGlobalFloat(KWS_ShaderConstants.WaterID.KW_Time, KW_Extensions.TotalTime());
		Shader.SetGlobalFloat(KWS_ShaderConstants.WaterID.KWS_SunMaxValue, KWS_Settings.Reflection.MaxSunStrength);
		float value = (UseTesselation ? Mathf.Lerp(2f, 10f, TesselationFactor) : 0f);
		float value2 = Mathf.Max(WindSpeed, 2f);
		int num = Mathf.RoundToInt(Mathf.Log((float)FFT_SimulationSize, 2f)) - 4;
		float value3 = Mathf.Lerp((float)num / 2f + 0.5f, (float)num / 2f + 1.5f, Mathf.Clamp01(WindSpeed / 3f));
		Matrix4x4 projectionMatrix = WaterSystem._currentCamera.projectionMatrix;
		Matrix4x4 inverse = GL.GetGPUProjectionMatrix(projectionMatrix, renderIntoTexture: true).inverse;
		inverse[1, 1] *= -1f;
		Matrix4x4 value4 = WaterSystem._currentCamera.nonJitteredProjectionMatrix * WaterSystem._currentCamera.transform.worldToLocalMatrix;
		Matrix4x4 cameraToWorldMatrix = WaterSystem._currentCamera.cameraToWorldMatrix;
		float value5 = 500f;
		Camera main = Camera.main;
		if (main != null)
		{
			value5 = main.farClipPlane * 0.5f;
		}
		Vector3 position = base.transform.position;
		float value6 = (float)(Mathf.RoundToInt(Mathf.Log((float)FFT_SimulationSize, 2f)) - 5) / 4f;
		Shader.SetGlobalMatrix(KWS_ShaderConstants.WaterID.KW_ViewToWorld, cameraToWorldMatrix);
		Shader.SetGlobalMatrix(KWS_ShaderConstants.WaterID.KW_ProjToView, inverse);
		Shader.SetGlobalMatrix(KWS_ShaderConstants.WaterID.KW_CameraMatrix, value4);
		Shader.SetGlobalMatrix(KWS_ShaderConstants.WaterID.KWS_CameraProjectionMatrix, projectionMatrix);
		Matrix4x4 gPUProjectionMatrix = GL.GetGPUProjectionMatrix(projectionMatrix, renderIntoTexture: true);
		Matrix4x4 worldToCameraMatrix = WaterSystem._currentCamera.worldToCameraMatrix;
		Matrix4x4 value7 = gPUProjectionMatrix * worldToCameraMatrix;
		Shader.SetGlobalMatrix("KWS_MATRIX_VP", value7);
		Shader.SetGlobalMatrix("KWS_MATRIX_I_VP", value7.inverse);
		float value8 = FlowMapSpeed;
		if (UseFluidsSimulation && !FlowMapInEditMode)
		{
			value8 = FluidsSpeed * Mathf.Lerp(0.125f, 1f, (float)FluidsSimulationIterrations / 4f);
		}
		bool state = UseFlow && !UseFlowVertex && !UseFluidsSimulation && (flowmapInitializingStatus == KW_Extensions.AsyncInitializingStatusEnum.Initialized || flowmapInitializingStatus == KW_Extensions.AsyncInitializingStatusEnum.BakingStarted);
		bool flag = UseFlow && !UseFlowVertex && UseFluidsSimulation && (fluidsSimInitializingStatus == KW_Extensions.AsyncInitializingStatusEnum.Initialized || fluidsSimInitializingStatus == KW_Extensions.AsyncInitializingStatusEnum.BakingStarted);
		bool state2 = UseFlow && UseFlowVertex;
		bool state3 = UseShorelineRendering && shoreLineInitializingStatus == KW_Extensions.AsyncInitializingStatusEnum.Initialized;
		float value9 = RefractionDispersionStrength * (float)KWS_Settings.Water.MaxRefractionDispersion;
		foreach (Material waterSharedMaterial in waterSharedMaterials)
		{
			if (!(waterSharedMaterial == null))
			{
				waterSharedMaterial.SetMatrix(KWS_ShaderConstants.WaterID.KW_ViewToWorld, cameraToWorldMatrix);
				waterSharedMaterial.SetMatrix(KWS_ShaderConstants.WaterID.KW_ProjToView, inverse);
				waterSharedMaterial.SetMatrix(KWS_ShaderConstants.WaterID.KW_CameraMatrix, value4);
				waterSharedMaterial.SetVector(KWS_ShaderConstants.WaterID.KW_WaterPosition, position);
				waterSharedMaterial.SetColor(KWS_ShaderConstants.WaterID.KW_TurbidityColor, TurbidityColor);
				waterSharedMaterial.SetColor(KWS_ShaderConstants.WaterID.KW_WaterColor, WaterColor);
				waterSharedMaterial.SetFloat(KWS_ShaderConstants.WaterID.KW_FFT_Size_Normalized, value6);
				waterSharedMaterial.SetFloat(KWS_ShaderConstants.WaterID.KW_WindSpeed, WindSpeed);
				waterSharedMaterial.SetFloat(KWS_ShaderConstants.WaterID.KW_NormalScattering_Lod, value3);
				waterSharedMaterial.SetFloat(KWS_ShaderConstants.WaterID.KW_WaterFarDistance, value5);
				waterSharedMaterial.SetFloat(KWS_ShaderConstants.WaterID.KW_Transparent, Transparent);
				waterSharedMaterial.SetFloat(KWS_ShaderConstants.WaterID.KW_Turbidity, Turbidity);
				waterSharedMaterial.SetFloat(KWS_ShaderConstants.WaterID.KWS_SunCloudiness, WaterSystem.Instance.ReflectedSunCloudinessStrength);
				waterSharedMaterial.SetFloat(KWS_ShaderConstants.WaterID.KWS_SunStrength, WaterSystem.Instance.ReflectedSunStrength);
				waterSharedMaterial.SetFloat(KWS_ShaderConstants.WaterID.KWS_RefractionAproximatedDepth, RefractionAproximatedDepth);
				waterSharedMaterial.SetFloat(KWS_ShaderConstants.WaterID.KWS_RefractionSimpleStrength, RefractionSimpleStrength);
				waterSharedMaterial.SetFloat(KWS_ShaderConstants.WaterID.KWS_RefractionDispersionStrength, value9);
				waterSharedMaterial.SetFloat(KWS_ShaderConstants.WaterID._TesselationFactor, value);
				waterSharedMaterial.SetFloat(KWS_ShaderConstants.WaterID._TesselationMaxDistance, TesselationMaxDistance);
				waterSharedMaterial.SetFloat(KWS_ShaderConstants.WaterID._TesselationMaxDisplace, value2);
				waterSharedMaterial.SetFloat(KWS_ShaderConstants.WaterID.KW_ReflectionClipOffset, WaterSystem.Instance.ReflectionClipPlaneOffset);
				if (flag)
				{
					waterSharedMaterial.SetFloat(KWS_ShaderConstants.WaterID.KW_FlowMapFluidsStrength, FluidsFoamStrength);
				}
				if (UseFlow)
				{
					waterSharedMaterial.SetFloat(KWS_ShaderConstants.WaterID.KW_FlowMapSize, FlowMapAreaSize);
					waterSharedMaterial.SetVector(KWS_ShaderConstants.WaterID.KW_FlowMapOffset, FlowMapAreaPosition);
					waterSharedMaterial.SetFloat(KWS_ShaderConstants.WaterID.KW_FlowMapSpeed, value8);
				}
				waterSharedMaterial.SetKeyword(KWS_ShaderConstants.WaterKeywords.REFLECT_SUN, WaterSystem.Instance.ReflectSun);
				waterSharedMaterial.SetKeyword(KWS_ShaderConstants.WaterKeywords.USE_VOLUMETRIC_LIGHT, UseVolumetricLight);
				waterSharedMaterial.SetKeyword(KWS_ShaderConstants.WaterKeywords.USE_CAUSTIC, UseCausticEffect);
				waterSharedMaterial.SetKeyword(KWS_ShaderConstants.WaterKeywords.USE_MULTIPLE_SIMULATIONS, UseMultipleSimulations);
				waterSharedMaterial.SetKeyword(KWS_ShaderConstants.WaterKeywords.KW_FLOW_MAP_EDIT_MODE, FlowMapInEditMode);
				waterSharedMaterial.SetKeyword(KWS_ShaderConstants.WaterKeywords.KW_FLOW_MAP, state);
				waterSharedMaterial.SetKeyword(KWS_ShaderConstants.WaterKeywords.KW_FLOW_VERTEX, state2);
				waterSharedMaterial.SetKeyword(KWS_ShaderConstants.WaterKeywords.KW_FLOW_MAP_FLUIDS, flag);
				waterSharedMaterial.SetKeyword(KWS_ShaderConstants.WaterKeywords.USE_SHORELINE, state3);
				if (useReflection)
				{
					waterSharedMaterial.SetKeyword(KWS_ShaderConstants.WaterKeywords.USE_REFLECTION, state: true);
				}
				else
				{
					waterSharedMaterial.SetKeyword(KWS_ShaderConstants.WaterKeywords.USE_REFLECTION, state: false);
				}
				if (ReflectionMode == WaterSystem.ReflectionModeEnum.ReflectionModeGlobal)
				{
					waterSharedMaterial.SetKeyword(KWS_ShaderConstants.WaterKeywords.PLANAR_REFLECTION, WaterSystem.Instance.ReflectionMode == WaterSystem.ReflectionModeEnum.PlanarReflection);
					waterSharedMaterial.SetKeyword(KWS_ShaderConstants.WaterKeywords.SSPR_REFLECTION, WaterSystem.Instance.ReflectionMode == WaterSystem.ReflectionModeEnum.ScreenSpaceReflection);
				}
				else
				{
					waterSharedMaterial.SetKeyword(KWS_ShaderConstants.WaterKeywords.PLANAR_REFLECTION, ReflectionMode == WaterSystem.ReflectionModeEnum.PlanarReflection);
					waterSharedMaterial.SetKeyword(KWS_ShaderConstants.WaterKeywords.SSPR_REFLECTION, ReflectionMode == WaterSystem.ReflectionModeEnum.ScreenSpaceReflection);
				}
				waterSharedMaterial.SetKeyword(KWS_ShaderConstants.WaterKeywords.USE_FILTERING, UseFiltering);
				waterSharedMaterial.SetKeyword(KWS_ShaderConstants.WaterKeywords.USE_REFRACTION_IOR, RefractionMode == RefractionModeEnum.PhysicalAproximationIOR);
				waterSharedMaterial.SetKeyword(KWS_ShaderConstants.WaterKeywords.USE_REFRACTION_DISPERSION, UseRefractionDispersion);
			}
		}
	}

	private void ReleaseCommonResources()
	{
		if (_shorelineWaves != null)
		{
			_shorelineWaves.Release();
		}
		if (_flowMap != null)
		{
			_flowMap.Release();
		}
		if (_fluidsSimulation != null)
		{
			_fluidsSimulation.Release();
		}
		KW_Extensions.SafeDestroy(WaterMaterial);
		if (WaterMeshType == WaterMeshTypeEnum.Infinite || WaterMeshType == WaterMeshTypeEnum.Finite)
		{
			KW_Extensions.SafeDestroy(WaterMesh);
		}
		if (WaterMeshType != WaterMeshTypeEnum.CustomParent)
		{
			KW_Extensions.SafeDestroy(WaterMeshGameObject);
		}
		if (WaterMeshType == WaterMeshTypeEnum.CustomParent)
		{
			_waterMeshRenderer.sharedMaterial = OldWaterMaterial;
		}
		if (_fftGPURender != null)
		{
			_fftGPURender.ReleaseCommonResources();
		}
		KW_Extensions.SafeDestroy(_tempGameObject);
		waterSharedMaterials.Clear();
		shoreLineInitializingStatus = KW_Extensions.AsyncInitializingStatusEnum.NonInitialized;
		flowmapInitializingStatus = KW_Extensions.AsyncInitializingStatusEnum.NonInitialized;
		fluidsSimInitializingStatus = KW_Extensions.AsyncInitializingStatusEnum.NonInitialized;
		isWaterCommonResourcesInitialized = false;
		Resources.UnloadUnusedAssets();
	}

	public void BakeFluidSimulation()
	{
		fluidsSimInitializingStatus = KW_Extensions.AsyncInitializingStatusEnum.BakingStarted;
		currentBakeFluidsFrames = 0;
	}

	private void BakeFluidSimulationFrame()
	{
		if (currentBakeFluidsFrames < 200)
		{
			currentBakeFluidsFrames++;
			BakedFluidsSimPercentPassed = (int)(0.5f * (float)currentBakeFluidsFrames);
			for (int i = 0; i < 10; i++)
			{
				fluidsSimulation.PrebakeSimulation(base.transform.position, FlowMapAreaSize, FluidsTextureSize * 2, FluidsSpeed, 0.1f, WaterGUID);
			}
		}
		else
		{
			fluidsSimulation.SavePrebakedSimulation(WaterGUID);
			BakedFluidsSimPercentPassed = 0;
			ReadPrebakedFluidsSimulation();
			fluidsSimInitializingStatus = KW_Extensions.AsyncInitializingStatusEnum.Initialized;
			Debug.Log("Fluids obstacles saved!");
		}
	}

	public async Task ReadPrebakedFluidsSimulation()
	{
		await fluidsSimulation.ReadPrebakedSimulation(WaterGUID);
		fluidsSimInitializingStatus = KW_Extensions.AsyncInitializingStatusEnum.Initialized;
	}

	public bool IsEditorAllowed()
	{
		if (_tempGameObject == null)
		{
			return false;
		}
		return true;
	}

	public void Editor_RenderShorelineWavesWithFoam()
	{
		RenderShorelineWavesWithFoam();
	}

	private void UpdateShorelineLods()
	{
		if (WaterSystem.IsCanRendererForCurrentCamera())
		{
			shorelineWaves.UpdateLodLevels(WaterSystem._currentCamera.transform.position, (int)FoamLodQuality, FoamCastShadows, FoamReceiveShadows);
		}
	}

	public async Task BakeWavesToTexture()
	{
		float curvedSurfacesQualityScale = ((ShorelineCurvedSurfacesQuality == QualityEnum.High) ? 20f : ((ShorelineCurvedSurfacesQuality == QualityEnum.Medium) ? 2f : 0.25f));
		await shorelineWaves.BakeWavesToTexture(ShorelineAreaSize, ShorelineAreaPosition, curvedSurfacesQualityScale, base.transform.position, WaterGUID);
	}

	public async Task InitialiseShorelineEditorResources()
	{
		await shorelineWaves.InitializeShorelineResources(WaterGUID);
	}

	public void SaveShorelineWavesParamsToDataFolder()
	{
		shorelineWaves.SavesWavesParamsToDataFolder(WaterGUID);
	}

	public void SaveShorelineToDataFolder()
	{
		shorelineWaves.SaveWavesToDataFolder(WaterGUID);
	}

	public void SaveShorelineDepth()
	{
		shorelineWaves.SaveOrthoDepth(WaterGUID);
	}

	public void ClearShorelineFoam()
	{
		shorelineWaves.ClearFoam();
	}

	public void ClearShorelineWavesWithFoam()
	{
		shorelineWaves.ClearShorelineWavesWithFoam(WaterGUID);
	}

	public async Task<List<KW_ShorelineWaves.ShorelineWaveInfo>> GetShorelineWavesData()
	{
		return (await shorelineWaves.GetShorelineData(WaterGUID)).ShorelineWaves;
	}

	private void InitializeFlowMapEditorResources()
	{
		flowMap.InitializeFlowMapEditorResources((int)FlowMapTextureResolution, FlowMapAreaSize);
		shoreLineInitializingStatus = KW_Extensions.AsyncInitializingStatusEnum.Initialized;
	}

	public void DrawOnFlowMap(Vector3 brushPosition, Vector3 brushMoveDirection, float circleRadius, float brushStrength, bool eraseMode = false)
	{
		InitializeFlowMapEditorResources();
		flowMap.DrawOnFlowMap(brushPosition, brushMoveDirection, circleRadius, brushStrength, eraseMode);
		flowmapInitializingStatus = KW_Extensions.AsyncInitializingStatusEnum.BakingStarted;
	}

	public void RedrawFlowMap(int newAreaSize)
	{
		InitializeFlowMapEditorResources();
		flowMap.RedrawFlowMap(newAreaSize);
	}

	public void SaveFlowMap()
	{
		InitializeFlowMapEditorResources();
		flowMap.SaveFlowMap(FlowMapAreaSize, WaterGUID);
	}

	public async Task ReadFlowMap()
	{
		bool flag = await flowMap.ReadFlowMap(WaterGUID);
		KW_FlowMap.FlowMapData flowMapDataFromFile = flowMap.GetFlowMapDataFromFile();
		flowmapInitializingStatus = ((flag && flowMapDataFromFile != null) ? KW_Extensions.AsyncInitializingStatusEnum.Initialized : KW_Extensions.AsyncInitializingStatusEnum.Failed);
		if (flowMapDataFromFile != null)
		{
			FlowMapTextureResolution = (FlowmapTextureResolutionEnum)flowMapDataFromFile.TextureSize;
			FlowMapAreaSize = flowMapDataFromFile.AreaSize;
		}
	}

	public void ClearFlowMap()
	{
		flowMap.ClearFlowMap(WaterGUID);
	}

	public void Editor_SaveCausticDepth()
	{
		string pathToStreamingAssetsFolder = KW_Extensions.GetPathToStreamingAssetsFolder();
		string pathToTexture = Path.Combine(pathToStreamingAssetsFolder, KWS_Settings.DataPaths.CausticFolder, WaterGUID, KWS_Settings.DataPaths.CausticDepthTexture);
		string pathToData = Path.Combine(pathToStreamingAssetsFolder, KWS_Settings.DataPaths.CausticFolder, WaterGUID, KWS_Settings.DataPaths.CausticDepthData);
		KW_WaterOrthoDepth.RenderAndSaveDepth(base.transform, CausticOrthoDepthPosition, CausticOrthoDepthAreaSize, CausticOrthoDepthTextureResolution, KWS_Settings.Caustic.CausticCameraDepth_Near, KWS_Settings.Caustic.CausticCameraDepth_Far, pathToTexture, pathToData);
		Debug.Log("Caustic depth texture saved");
	}

	public void Editor_SaveFluidsDepth()
	{
		fluidsSimulation.SaveOrthoDepth(WaterGUID, base.transform.position, FlowMapAreaSize, (int)FlowMapTextureResolution);
	}
}
