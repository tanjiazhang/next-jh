using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace KWS;

[ExecuteAlways]
public class KWS_CameraReflection : MonoBehaviour
{
	private class PlanarReflectionSettingData
	{
		private readonly bool _fog;

		private readonly int _maxLod;

		private readonly float _lodBias;

		public PlanarReflectionSettingData()
		{
			_fog = RenderSettings.fog;
			_maxLod = QualitySettings.maximumLODLevel;
			_lodBias = QualitySettings.lodBias;
		}

		public void Set()
		{
			GL.invertCulling = true;
			RenderSettings.fog = false;
			QualitySettings.maximumLODLevel++;
			QualitySettings.lodBias = _lodBias * 0.5f;
		}

		public void Restore()
		{
			GL.invertCulling = false;
			RenderSettings.fog = _fog;
			QualitySettings.maximumLODLevel = _maxLod;
			QualitySettings.lodBias = _lodBias;
		}
	}

	private bool _isCanUpdate;

	private GameObject _reflCameraGo;

	private Camera _reflectionCamera;

	private RenderTexture _planarRT;

	private RenderTexture _planarRT_MipOrFiltered;

	private RenderTexture _cubemapRT_Side;

	private Dictionary<Camera, RenderTexture> _cubemapRTBuffers = new Dictionary<Camera, RenderTexture>();

	private Material _filteringMaterial;

	private CommandBuffer cmd;

	private const float m_ClipPlaneOffset = -0.025f;

	private const float m_planeOffset = -0.025f;

	private float currentInterval;

	private int sideIdx;

	private int[] cubeMapSides = new int[5] { 0, 1, 2, 4, 5 };

	private bool requiredUpdateAllFaces = true;

	private int waterCullingMask = -17;

	private bool _isPlanarTextureInitialized;

	private bool _isCubemapTextureInitialized;

	private WaterSystem.PlanarReflectionResolutionQualityEnum _lastPlanarQuality;

	private WaterSystem.CubemapReflectionResolutionQualityEnum _lastCubemapQuality;

	private bool _lastUseAnisotropicReflections;

	private int _lastCubemapLayers;

	private HDAdditionalCameraData hdData;

	private WaterSystem.ReflectionClearFlagEnum lastClearFlag;

	private void OnEnable()
	{
		_isCanUpdate = true;
		SubscribeBeforeCameraRendering();
		SubscribeAfterCameraRendering();
	}

	private void OnDisable()
	{
		_isCanUpdate = false;
		UnsubscribeBeforeCameraRendering();
		UnsubscribeAfterCameraRendering();
		Release();
	}

	private void OnBeforeCameraRendering(Camera cam)
	{
		if ((cam.cameraType == CameraType.Game || cam.cameraType == CameraType.SceneView) && _isCanUpdate)
		{
			if (WaterSystem.Instance.ReflectionMode == WaterSystem.ReflectionModeEnum.PlanarReflection)
			{
				RenderPlanar(cam, base.transform.position, WaterSystem.Instance.ReflectionClearFlag, WaterSystem.Instance.ReflectionClearColor);
			}
			if (WaterSystem.Instance.ReflectionMode == WaterSystem.ReflectionModeEnum.CubemapReflection || WaterSystem.Instance.ReflectionMode == WaterSystem.ReflectionModeEnum.ScreenSpaceReflection)
			{
				RenderCubemap(cam, base.transform.position, WaterSystem.Instance.CubemapUpdateInterval, WaterSystem.Instance.CubemapCullingMask, WaterSystem.Instance.ReflectionClearFlag, WaterSystem.Instance.ReflectionClearColor);
			}
		}
	}

	private void OnAfterCameraRendering(Camera cam)
	{
	}

	private void ReleaseTextures()
	{
		if (_isPlanarTextureInitialized)
		{
			_planarRT?.Release();
			_planarRT_MipOrFiltered?.Release();
			_cubemapRT_Side?.Release();
			KW_Extensions.SafeDestroy(_planarRT, _planarRT_MipOrFiltered, _cubemapRT_Side);
			_planarRT = (_planarRT_MipOrFiltered = (_cubemapRT_Side = null));
		}
		foreach (RenderTexture value in _cubemapRTBuffers.Values)
		{
			value?.Release();
			KW_Extensions.SafeDestroy(value);
		}
		_cubemapRTBuffers.Clear();
		_isPlanarTextureInitialized = false;
		_isCubemapTextureInitialized = false;
		this.WaterLog("Release", KW_Extensions.WaterLogMessageType.Release);
	}

	private void Release()
	{
		if (_reflectionCamera != null)
		{
			_reflectionCamera.targetTexture = null;
		}
		KW_Extensions.SafeDestroy(_reflCameraGo, _filteringMaterial);
		ReleaseTextures();
		currentInterval = 0f;
		requiredUpdateAllFaces = true;
		this.WaterLog("Release", KW_Extensions.WaterLogMessageType.Release);
	}

	private void UpdateWaterLocalVariables()
	{
		_lastPlanarQuality = WaterSystem.Instance.PlanarReflectionResolutionQuality;
		_lastCubemapQuality = WaterSystem.Instance.CubemapReflectionResolutionQuality;
		_lastUseAnisotropicReflections = WaterSystem.Instance.UseAnisotropicReflections;
		_lastCubemapLayers = WaterSystem.Instance.CubemapCullingMask;
	}

	private void UpdateRTHandlesSize()
	{
		if (WaterSystem.Instance.PlanarReflectionResolutionQuality != _lastPlanarQuality || WaterSystem.Instance.UseAnisotropicReflections != _lastUseAnisotropicReflections)
		{
			UpdateWaterLocalVariables();
			ReleaseTextures();
			ToString().WaterLog("Reset RTAlloc");
		}
	}

	private void InitializePlanarTextures()
	{
		if (!_isPlanarTextureInitialized)
		{
			GraphicsFormat format = GraphicsFormat.R16G16B16A16_SFloat;
			int planarReflectionResolutionQuality = (int)WaterSystem.Instance.PlanarReflectionResolutionQuality;
			int width = planarReflectionResolutionQuality * 2;
			if (WaterSystem.Instance.UseAnisotropicReflections)
			{
				_planarRT = new RenderTexture(width, planarReflectionResolutionQuality, 24, format)
				{
					name = "_planarRT",
					useMipMap = false,
					hideFlags = HideFlags.HideAndDontSave
				};
				_planarRT_MipOrFiltered = new RenderTexture(width, planarReflectionResolutionQuality, 0, format, 4)
				{
					name = "_planarRT_MipOrFiltered",
					useMipMap = true,
					autoGenerateMips = true,
					hideFlags = HideFlags.HideAndDontSave
				};
			}
			else
			{
				_planarRT = new RenderTexture(width, planarReflectionResolutionQuality, 24, format, 4)
				{
					name = "_planarRT",
					useMipMap = true,
					autoGenerateMips = true,
					hideFlags = HideFlags.HideAndDontSave
				};
			}
			UpdateWaterLocalVariables();
			_isPlanarTextureInitialized = true;
			this.WaterLog(_planarRT, _planarRT_MipOrFiltered);
		}
	}

	private void CreateCamera()
	{
		_reflCameraGo = new GameObject("WaterReflectionCamera");
		_reflCameraGo.hideFlags = HideFlags.HideAndDontSave;
		_reflCameraGo.transform.parent = base.transform;
		_reflectionCamera = _reflCameraGo.AddComponent<Camera>();
		_reflectionCamera.enabled = false;
		InitializeCameraParamsSRP();
	}

	private void CopyCameraParams(Camera currentCamera, int cullingMask, WaterSystem.ReflectionClearFlagEnum clearFlag, Color clearColor)
	{
		_reflectionCamera.CopyFrom(currentCamera);
		_reflectionCamera.cullingMask = cullingMask;
		_reflectionCamera.clearFlags = currentCamera.clearFlags;
		_reflectionCamera.backgroundColor = currentCamera.backgroundColor;
		_reflectionCamera.depth = currentCamera.depth - 100f;
		_reflectionCamera.cameraType = CameraType.Reflection;
		_reflectionCamera.allowMSAA = false;
		if (clearFlag == WaterSystem.ReflectionClearFlagEnum.Color)
		{
			_reflectionCamera.clearFlags = CameraClearFlags.Color;
			clearColor.a = 0f;
			_reflectionCamera.backgroundColor = clearColor;
		}
		else
		{
			_reflectionCamera.clearFlags = CameraClearFlags.Skybox;
		}
		CopyCameraParamsSRP(currentCamera, cullingMask, clearFlag, clearColor);
	}

	private void RenderCamera(RenderTexture target, Vector3 waterPosition, Matrix4x4 cameraMatrix, Matrix4x4 projectionMatrix, Vector3 currentCameraPos)
	{
		Vector3 vector = waterPosition + Vector3.up * -0.025f;
		Vector3 up = Vector3.up;
		float w = 0f - Vector3.Dot(up, vector) - -0.025f;
		Vector4 plane = new Vector4(up.x, up.y, up.z, w);
		Matrix4x4 reflectionMat = Matrix4x4.zero;
		CalculateReflectionMatrix(ref reflectionMat, plane);
		Vector3 vector2 = reflectionMat.MultiplyPoint(currentCameraPos);
		float x = Mathf.Clamp(vector2.x, float.MinValue, float.MaxValue) + float.Epsilon;
		float y = Mathf.Clamp(vector2.y, float.MinValue, float.MaxValue) + float.Epsilon;
		float z = Mathf.Clamp(vector2.z, float.MinValue, float.MaxValue) + float.Epsilon;
		_reflectionCamera.transform.position = new Vector3(x, y, z);
		_reflectionCamera.worldToCameraMatrix = cameraMatrix * reflectionMat;
		Vector4 clipPlane = CameraSpacePlane(_reflectionCamera, vector + up * 0.05f, up, 1f);
		CalculateObliqueMatrix(ref projectionMatrix, clipPlane);
		_reflectionCamera.projectionMatrix = projectionMatrix;
		PlanarReflectionSettingData planarReflectionSettingData = new PlanarReflectionSettingData();
		try
		{
			planarReflectionSettingData.Set();
			_reflectionCamera.targetTexture = target;
			CameraRender(_reflectionCamera);
		}
		finally
		{
			planarReflectionSettingData.Restore();
		}
	}

	private void CalculateObliqueMatrix(ref Matrix4x4 projection, Vector4 clipPlane)
	{
		Vector4 b = projection.inverse * new Vector4(Sgn(clipPlane.x), Sgn(clipPlane.y), 1f, 1f);
		Vector4 vector = clipPlane * (2f / Vector4.Dot(clipPlane, b));
		projection[2] = vector.x - projection[3];
		projection[6] = vector.y - projection[7];
		projection[10] = vector.z - projection[11];
		projection[14] = vector.w - projection[15];
	}

	public void RenderPlanar(Camera currentCamera, Vector3 waterPosition, WaterSystem.ReflectionClearFlagEnum clearFlag, Color clearColor)
	{
		if (_reflCameraGo == null)
		{
			CreateCamera();
		}
		CopyCameraParams(currentCamera, waterCullingMask, clearFlag, clearColor);
		UpdateRTHandlesSize();
		InitializePlanarTextures();
		RenderCamera(_planarRT, waterPosition, currentCamera.worldToCameraMatrix, currentCamera.projectionMatrix, currentCamera.transform.position);
		if (WaterSystem.Instance.UseAnisotropicReflections)
		{
			if (_filteringMaterial == null)
			{
				_filteringMaterial = KWS_CoreUtils.CreateMaterial(KWS_ShaderConstants.ShaderNames.ReflectionFiltering);
			}
			_filteringMaterial.SetFloat(KWS_ShaderConstants.ReflectionsID.KWS_AnisoReflectionsScale, WaterSystem.Instance.AnisotropicReflectionsScale);
			_filteringMaterial.SetFloat(KWS_ShaderConstants.ReflectionsID.KWS_NormalizedWind, Mathf.Clamp01(WaterSystem.Instance.WindSpeed * 0.5f));
			if (cmd == null)
			{
				cmd = new CommandBuffer
				{
					name = "KWS.CameraReflection.AnisotropicFiltering_Pass"
				};
			}
			cmd.Clear();
			cmd.BlitTriangle(_planarRT, Vector4.one, _planarRT_MipOrFiltered, _filteringMaterial, WaterSystem.Instance.AnisotropicReflectionsHighQuality ? 1 : 0);
			Graphics.ExecuteCommandBuffer(cmd);
		}
		RenderTexture waterParams = (WaterSystem.Instance.UseAnisotropicReflections ? _planarRT_MipOrFiltered : _planarRT);
		foreach (WaterBody activeWaterInstance in WaterSystem.ActiveWaterInstances)
		{
			activeWaterInstance.SetTextures(KWS_ShaderConstants.ReflectionsID.KWS_PlanarReflectionRT, waterParams);
		}
	}

	private bool IsRequireUpdateAllSides(Camera cam)
	{
		if (!(_cubemapRT_Side == null) && _cubemapRTBuffers.ContainsKey(cam) && WaterSystem.Instance.CubemapReflectionResolutionQuality == _lastCubemapQuality && WaterSystem.Instance.UseAnisotropicReflections == _lastUseAnisotropicReflections)
		{
			return WaterSystem.Instance.CubemapCullingMask != _lastCubemapLayers;
		}
		return true;
	}

	private RenderTexture GetCameraRelativeCubemapTexture(Camera cam)
	{
		if (!_cubemapRTBuffers.ContainsKey(cam))
		{
			RenderTexture value = InitializeCubemapTexture();
			_cubemapRTBuffers.Add(cam, value);
			this.WaterLog(_cubemapRTBuffers[cam]);
		}
		else if (_cubemapRTBuffers[cam].width != (int)WaterSystem.Instance.CubemapReflectionResolutionQuality)
		{
			RenderTexture renderTexture = _cubemapRTBuffers[cam];
			renderTexture.Release();
			KW_Extensions.SafeDestroy(renderTexture);
			_cubemapRTBuffers[cam] = InitializeCubemapTexture();
		}
		if (_cubemapRT_Side == null || _cubemapRT_Side.width != (int)WaterSystem.Instance.CubemapReflectionResolutionQuality)
		{
			InitializeCubemapTextureSide();
			this.WaterLog(_cubemapRT_Side);
		}
		return _cubemapRTBuffers[cam];
	}

	private RenderTexture InitializeCubemapTexture()
	{
		WaterSystem.CubemapReflectionResolutionQualityEnum cubemapReflectionResolutionQuality = WaterSystem.Instance.CubemapReflectionResolutionQuality;
		return new RenderTexture((int)cubemapReflectionResolutionQuality, (int)cubemapReflectionResolutionQuality, 0, GraphicsFormat.R16G16B16A16_SFloat)
		{
			dimension = TextureDimension.Cube,
			hideFlags = HideFlags.HideAndDontSave
		};
	}

	private void InitializeCubemapTextureSide()
	{
		int cubemapReflectionResolutionQuality = (int)WaterSystem.Instance.CubemapReflectionResolutionQuality;
		if (_cubemapRT_Side != null)
		{
			_cubemapRT_Side.Release();
			KW_Extensions.SafeDestroy(_cubemapRT_Side);
		}
		_cubemapRT_Side = new RenderTexture(cubemapReflectionResolutionQuality, cubemapReflectionResolutionQuality, 24, GraphicsFormat.R16G16B16A16_SFloat)
		{
			name = "_cubemapRT_Side",
			useMipMap = false,
			hideFlags = HideFlags.HideAndDontSave
		};
	}

	public void RenderCubemap(Camera currentCamera, Vector3 waterPosition, float interval, int cullingMask, WaterSystem.ReflectionClearFlagEnum clearFlag, Color clearColor)
	{
		currentInterval += KW_Extensions.DeltaTime();
		if (IsRequireUpdateAllSides(currentCamera))
		{
			requiredUpdateAllFaces = true;
		}
		RenderTexture cameraRelativeCubemapTexture = GetCameraRelativeCubemapTexture(currentCamera);
		if (requiredUpdateAllFaces || !(currentInterval < interval / 5f))
		{
			currentInterval = 0f;
			if (_reflCameraGo == null)
			{
				CreateCamera();
			}
			CopyCameraParams(currentCamera, cullingMask, clearFlag, clearColor);
			_reflectionCamera.fieldOfView = 90f;
			_reflectionCamera.aspect = 1f;
			Matrix4x4 projectionMatrix = Matrix4x4.Perspective(90f, 1f, currentCamera.nearClipPlane, currentCamera.farClipPlane);
			if (requiredUpdateAllFaces)
			{
				RenderToCubemapFace(cameraRelativeCubemapTexture, currentCamera, waterPosition, CubemapFace.NegativeX, projectionMatrix);
				RenderToCubemapFace(cameraRelativeCubemapTexture, currentCamera, waterPosition, CubemapFace.NegativeZ, projectionMatrix);
				RenderToCubemapFace(cameraRelativeCubemapTexture, currentCamera, waterPosition, CubemapFace.PositiveX, projectionMatrix);
				RenderToCubemapFace(cameraRelativeCubemapTexture, currentCamera, waterPosition, CubemapFace.PositiveY, projectionMatrix);
				RenderToCubemapFace(cameraRelativeCubemapTexture, currentCamera, waterPosition, CubemapFace.PositiveZ, projectionMatrix);
			}
			else
			{
				int face = cubeMapSides[sideIdx];
				sideIdx = ((sideIdx < 4) ? (sideIdx + 1) : 0);
				RenderToCubemapFace(cameraRelativeCubemapTexture, currentCamera, waterPosition, (CubemapFace)face, projectionMatrix);
			}
			requiredUpdateAllFaces = false;
			UpdateWaterLocalVariables();
		}
		foreach (WaterBody activeWaterInstance in WaterSystem.ActiveWaterInstances)
		{
			activeWaterInstance.SetTextures(KWS_ShaderConstants.ReflectionsID.KWS_CubemapReflectionRT, cameraRelativeCubemapTexture);
		}
	}

	private void RenderToCubemapFace(RenderTexture targetCubemap, Camera currentCamera, Vector3 waterPosition, CubemapFace face, Matrix4x4 projectionMatrix)
	{
		Vector3 position = currentCamera.transform.position;
		Matrix4x4 cameraMatrix = Matrix4x4.Inverse(Matrix4x4.TRS(position, GetRotationByCubeFace(face), new Vector3(1f, 1f, -1f)));
		RenderCamera(_cubemapRT_Side, waterPosition, cameraMatrix, projectionMatrix, position);
		Graphics.CopyTexture(_cubemapRT_Side, 0, targetCubemap, (int)face);
	}

	private Quaternion GetRotationByCubeFace(CubemapFace face)
	{
		return face switch
		{
			CubemapFace.NegativeX => Quaternion.Euler(0f, -90f, 0f), 
			CubemapFace.PositiveX => Quaternion.Euler(0f, 90f, 0f), 
			CubemapFace.PositiveY => Quaternion.Euler(90f, 0f, 0f), 
			CubemapFace.NegativeY => Quaternion.Euler(-90f, 0f, 0f), 
			CubemapFace.PositiveZ => Quaternion.Euler(0f, 0f, 0f), 
			CubemapFace.NegativeZ => Quaternion.Euler(0f, -180f, 0f), 
			_ => Quaternion.identity, 
		};
	}

	private static float Sgn(float a)
	{
		if (a > 0f)
		{
			return 1f;
		}
		if (a < 0f)
		{
			return -1f;
		}
		return 0f;
	}

	private Vector4 CameraSpacePlane(Camera cam, Vector3 pos, Vector3 normal, float sideSign)
	{
		Vector3 point = pos + normal * -0.025f;
		Matrix4x4 worldToCameraMatrix = cam.worldToCameraMatrix;
		Vector3 lhs = worldToCameraMatrix.MultiplyPoint(point);
		Vector3 rhs = worldToCameraMatrix.MultiplyVector(normal).normalized * sideSign;
		return new Vector4(rhs.x, rhs.y, rhs.z, 0f - Vector3.Dot(lhs, rhs));
	}

	private static void CalculateReflectionMatrix(ref Matrix4x4 reflectionMat, Vector4 plane)
	{
		reflectionMat.m00 = 1f - 2f * plane[0] * plane[0];
		reflectionMat.m01 = -2f * plane[0] * plane[1];
		reflectionMat.m02 = -2f * plane[0] * plane[2];
		reflectionMat.m03 = -2f * plane[3] * plane[0];
		reflectionMat.m10 = -2f * plane[1] * plane[0];
		reflectionMat.m11 = 1f - 2f * plane[1] * plane[1];
		reflectionMat.m12 = -2f * plane[1] * plane[2];
		reflectionMat.m13 = -2f * plane[3] * plane[1];
		reflectionMat.m20 = -2f * plane[2] * plane[0];
		reflectionMat.m21 = -2f * plane[2] * plane[1];
		reflectionMat.m22 = 1f - 2f * plane[2] * plane[2];
		reflectionMat.m23 = -2f * plane[3] * plane[2];
		reflectionMat.m30 = 0f;
		reflectionMat.m31 = 0f;
		reflectionMat.m32 = 0f;
		reflectionMat.m33 = 1f;
	}

	private Camera GetCurrentCamera(Camera[] cameras)
	{
		if (Application.isPlaying)
		{
			foreach (Camera camera in cameras)
			{
				if (camera != null && camera.cameraType == CameraType.Game)
				{
					return camera;
				}
			}
		}
		return cameras[0];
	}

	private void SubscribeBeforeCameraRendering()
	{
		RenderPipelineManager.beginFrameRendering += RenderPipelineManagerOnbeginFrameRendering;
	}

	private void UnsubscribeBeforeCameraRendering()
	{
		RenderPipelineManager.beginFrameRendering -= RenderPipelineManagerOnbeginFrameRendering;
	}

	private void CameraRender(Camera cam)
	{
		cam.Render();
	}

	private void RenderPipelineManagerOnbeginFrameRendering(ScriptableRenderContext ctx, Camera[] cameras)
	{
	}

	private void Update()
	{
		Camera currentCamera = GetCurrentCamera(Camera.allCameras);
		if (!(currentCamera == null))
		{
			OnBeforeCameraRendering(currentCamera);
		}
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

	private void InitializeCameraParamsSRP()
	{
		if (hdData == null)
		{
			hdData = _reflCameraGo.AddComponent<HDAdditionalCameraData>();
		}
		hdData.defaultFrameSettings = FrameSettingsRenderType.RealtimeReflection;
		hdData.customRenderingSettings = true;
		hdData.hasPersistentHistory = true;
		hdData.invertFaceCulling = true;
	}

	private void ChangeClearColorMode(Camera currentCamera, WaterSystem.ReflectionClearFlagEnum clearFlag, Color clearColor)
	{
		if (clearFlag == WaterSystem.ReflectionClearFlagEnum.Color)
		{
			hdData.clearColorMode = HDAdditionalCameraData.ClearColorMode.Color;
			hdData.backgroundColorHDR = clearColor;
			hdData.SetCameraFrameSetting(FrameSettingsField.AtmosphericScattering, enabled: false);
			hdData.SetCameraFrameSetting(FrameSettingsField.VolumetricClouds, enabled: false);
		}
		else
		{
			HDAdditionalCameraData component = currentCamera.GetComponent<HDAdditionalCameraData>();
			if (component != null)
			{
				hdData.clearColorMode = component.clearColorMode;
				hdData.backgroundColorHDR = component.backgroundColorHDR;
			}
			else
			{
				hdData.clearColorMode = HDAdditionalCameraData.ClearColorMode.Sky;
			}
			hdData.SetCameraFrameSetting(FrameSettingsField.AtmosphericScattering, enabled: true);
			hdData.SetCameraFrameSetting(FrameSettingsField.VolumetricClouds, enabled: true);
		}
		lastClearFlag = clearFlag;
	}

	private void CopyCameraParamsSRP(Camera currentCamera, int cullingMask, WaterSystem.ReflectionClearFlagEnum clearFlag, Color clearColor)
	{
		if (lastClearFlag != clearFlag)
		{
			ChangeClearColorMode(currentCamera, clearFlag, clearColor);
		}
	}
}
