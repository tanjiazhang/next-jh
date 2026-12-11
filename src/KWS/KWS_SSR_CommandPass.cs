using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace KWS;

public class KWS_SSR_CommandPass
{
	private class PrevCameraData
	{
		public KWS_CoreUtils.TemporaryRenderTexture PrevReflectionRT = new KWS_CoreUtils.TemporaryRenderTexture();

		public Matrix4x4 matrix_VP;

		public Matrix4x4 matrix_I_VP;

		public Vector2 Jitter;

		public long FrameIdx;

		public Vector4 RTHandleSize;
	}

	private enum SSR_TargetApiEnum
	{
		None,
		dx11,
		AndroidMetal
	}

	private bool debugNonDx11Features;

	private KWS_RTHandle _reflectionRT;

	private KWS_RTHandle _reflectionRT_FilteredMip;

	private KWS_RTHandle _reflectionHash;

	private Material _filteringMaterial;

	private ComputeShader _cs;

	private const int SHADER_NUMTHREAD_X = 8;

	private const int SHADER_NUMTHREAD_Y = 8;

	private RenderTargetIdentifier _depthBuffer;

	private RenderTargetIdentifier _colorBuffer;

	private int _kernelClear;

	private int _kernelRenderHash;

	private int _kernelRenderColorFromHash;

	private int _kernelRenderSinglePassSsr;

	private int _kernelFillHoles;

	private bool _isTexturesInitialized;

	private Dictionary<Camera, PrevCameraData> prevCameraDatas = new Dictionary<Camera, PrevCameraData>();

	private SSR_TargetApiEnum _ssrAPI;

	private WaterSystem.ScreenSpaceReflectionResolutionQualityEnum _lastResolutionQuality;

	private bool _lastUseAnisotropicReflections;

	private void UpdateRTHandlesSize(Camera cam)
	{
		if (WaterSystem.Instance.ScreenSpaceReflectionResolutionQuality != _lastResolutionQuality)
		{
			_lastResolutionQuality = WaterSystem.Instance.ScreenSpaceReflectionResolutionQuality;
			Vector2Int cameraScreenSizeLimited = KWS_CoreUtils.GetCameraScreenSizeLimited(cam);
			KWS_RTHandles.ResetReferenceSize(cameraScreenSizeLimited.x, cameraScreenSizeLimited.y);
			ToString().WaterLog("Reset RTHandle Reference Size");
		}
		if (WaterSystem.Instance.UseAnisotropicReflections != _lastUseAnisotropicReflections)
		{
			_lastUseAnisotropicReflections = WaterSystem.Instance.UseAnisotropicReflections;
			ReleaseTextures();
			InitializeTextures();
			ToString().WaterLog("Reset RTAlloc");
		}
	}

	private SSR_TargetApiEnum GetSupportedAPI()
	{
		if (debugNonDx11Features)
		{
			return SSR_TargetApiEnum.AndroidMetal;
		}
		if (!SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.RInt))
		{
			return SSR_TargetApiEnum.AndroidMetal;
		}
		if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Metal)
		{
			return SSR_TargetApiEnum.AndroidMetal;
		}
		if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Direct3D11 || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Direct3D12)
		{
			return SSR_TargetApiEnum.dx11;
		}
		return SSR_TargetApiEnum.AndroidMetal;
	}

	private Vector2Int GetReflectionResolution(int width, int height)
	{
		float num = (float)WaterSystem.Instance.ScreenSpaceReflectionResolutionQuality / 100f;
		return new Vector2Int((int)((float)width * num), (int)((float)height * num));
	}

	private Vector2Int ComputeRTHandleSize(Vector2Int screenSize)
	{
		return GetReflectionResolution(screenSize.x, screenSize.y);
	}

	private void InitializeTextures()
	{
		if (!_isTexturesInitialized)
		{
			GraphicsFormat colorFormat = GraphicsFormat.R16G16B16A16_SFloat;
			if (_ssrAPI == SSR_TargetApiEnum.None)
			{
				_ssrAPI = GetSupportedAPI();
			}
			if (WaterSystem.Instance.UseAnisotropicReflections)
			{
				_reflectionRT = KWS_RTHandles.Alloc(ComputeRTHandleSize, 1, DepthBits.None, useDepthOnlyFormat: false, colorFormat, FilterMode.Point, TextureWrapMode.Repeat, TextureDimension.Tex2D, enableRandomWrite: true, useMipMap: false, autoGenerateMips: true, isShadowMap: false, 1, 0f, 0, MSAASamples.None, bindTextureMS: false, useDynamicScale: false, RenderTextureMemoryless.None, "_reflectionRT");
				_reflectionRT_FilteredMip = KWS_RTHandles.Alloc(ComputeRTHandleSize, 1, DepthBits.None, useDepthOnlyFormat: false, colorFormat, FilterMode.Point, TextureWrapMode.Repeat, TextureDimension.Tex2D, enableRandomWrite: false, useMipMap: true, autoGenerateMips: true, isShadowMap: false, 1, 0f, 4, MSAASamples.None, bindTextureMS: false, useDynamicScale: false, RenderTextureMemoryless.None, "_reflectionRT_Mip");
			}
			else
			{
				_reflectionRT = KWS_RTHandles.Alloc(ComputeRTHandleSize, 1, DepthBits.None, useDepthOnlyFormat: false, colorFormat, FilterMode.Point, TextureWrapMode.Repeat, TextureDimension.Tex2D, enableRandomWrite: true, useMipMap: true, autoGenerateMips: false, isShadowMap: false, 1, 0f, 4, MSAASamples.None, bindTextureMS: false, useDynamicScale: false, RenderTextureMemoryless.None, "_reflectionRT");
			}
			_reflectionHash = KWS_RTHandles.Alloc(ComputeRTHandleSize, 1, DepthBits.None, useDepthOnlyFormat: false, (_ssrAPI == SSR_TargetApiEnum.dx11) ? GraphicsFormat.R32_SInt : GraphicsFormat.R32_SFloat, FilterMode.Point, TextureWrapMode.Repeat, TextureDimension.Tex2D, enableRandomWrite: true, useMipMap: false, autoGenerateMips: true, isShadowMap: false, 1, 0f, 0, MSAASamples.None, bindTextureMS: false, useDynamicScale: false, RenderTextureMemoryless.None, "_reflectionHash");
			_lastResolutionQuality = WaterSystem.Instance.ScreenSpaceReflectionResolutionQuality;
			_lastUseAnisotropicReflections = WaterSystem.Instance.UseAnisotropicReflections;
			_isTexturesInitialized = true;
			this.WaterLog(_reflectionRT, _reflectionHash, _reflectionRT_FilteredMip);
		}
	}

	public RenderTargetIdentifier GetTargetColorBuffer()
	{
		return _reflectionRT;
	}

	private void InitializeMaterials()
	{
		if (_cs == null)
		{
			_cs = (ComputeShader)Resources.Load("PlatformSpecific/" + KWS_CoreUtils.GetShaderNameForPipeline("KWS_SSR"));
			_kernelClear = _cs.FindKernel(KWS_ShaderConstants.SSR_Kernels.Clear_kernel);
			_kernelRenderHash = _cs.FindKernel(KWS_ShaderConstants.SSR_Kernels.RenderHash_kernel);
			_kernelRenderColorFromHash = _cs.FindKernel(KWS_ShaderConstants.SSR_Kernels.RenderColorFromHash_kernel);
			_kernelRenderSinglePassSsr = _cs.FindKernel(KWS_ShaderConstants.SSR_Kernels.RenderSinglePassSSR_kernel);
			_kernelFillHoles = _cs.FindKernel(KWS_ShaderConstants.SSR_Kernels.FillHoles_kernel);
		}
		if (_filteringMaterial == null)
		{
			_filteringMaterial = KWS_CoreUtils.CreateMaterial(KWS_ShaderConstants.ShaderNames.ReflectionFiltering);
		}
	}

	public void Initialize(WaterBody currentWater, RenderTargetIdentifier depthBuffer)
	{
		_depthBuffer = depthBuffer;
		InitializeTextures();
		InitializeMaterials();
	}

	public void Execute(Camera cam, CommandBuffer cmd)
	{
		UpdateRTHandlesSize(cam);
		Vector2Int reflectionResolution = GetReflectionResolution(cam.scaledPixelWidth, cam.scaledPixelHeight);
		int num = Mathf.CeilToInt((float)reflectionResolution.x / 8f);
		int num2 = Mathf.CeilToInt((float)reflectionResolution.y / 8f);
		int threadGroupsZ = 1;
		float num3 = (float)_reflectionRT.rt.width * _reflectionRT.rtHandleProperties.rtHandleScale.x;
		float num4 = (float)_reflectionRT.rt.height * _reflectionRT.rtHandleProperties.rtHandleScale.y;
		cmd.SetComputeVectorParam(_cs, KWS_ShaderConstants.SSR_ID._RTSize, new Vector4(num3, num4, 1f / num3, 1f / num4));
		WaterBody importWaterBody = WaterSystem.Instance.ImportWaterBody;
		if (importWaterBody != null)
		{
			cmd.SetComputeFloatParam(_cs, KWS_ShaderConstants.SSR_ID._HorizontalPlaneHeightWS, importWaterBody.transform.position.y);
		}
		else
		{
			cmd.SetComputeFloatParam(_cs, KWS_ShaderConstants.SSR_ID._HorizontalPlaneHeightWS, WaterSystem.Instance.transform.position.y);
		}
		cmd.SetComputeFloatParam(_cs, KWS_ShaderConstants.SSR_ID._DepthHolesFillDistance, WaterSystem.Instance.ReflectioDepthHolesFillDistance);
		Matrix4x4 gPUProjectionMatrix = GL.GetGPUProjectionMatrix(cam.projectionMatrix, renderIntoTexture: true);
		Matrix4x4 worldToCameraMatrix = cam.worldToCameraMatrix;
		Matrix4x4 matrix4x = gPUProjectionMatrix * worldToCameraMatrix;
		cmd.SetComputeMatrixParam(_cs, KWS_ShaderConstants.SSR_ID.KW_MATRIX_VP, matrix4x);
		cmd.SetComputeMatrixParam(_cs, KWS_ShaderConstants.SSR_ID.KW_MATRIX_I_VP, matrix4x.inverse);
		if (_ssrAPI == SSR_TargetApiEnum.dx11)
		{
			cmd.SetComputeTextureParam(_cs, _kernelClear, KWS_ShaderConstants.SSR_ID.HashRT, _reflectionHash.rt);
			cmd.SetComputeTextureParam(_cs, _kernelClear, KWS_ShaderConstants.SSR_ID.ColorRT, _reflectionRT.rt);
			cmd.DispatchCompute(_cs, _kernelClear, num, num2, threadGroupsZ);
			cmd.SetComputeTextureParam(_cs, _kernelRenderHash, KWS_ShaderConstants.SSR_ID.HashRT, _reflectionHash.rt);
			cmd.SetComputeTextureParam(_cs, _kernelRenderHash, KWS_ShaderConstants.SSR_ID.ColorRT, _reflectionRT.rt);
			cmd.SetComputeTextureParam(_cs, _kernelRenderHash, KWS_ShaderConstants.SSR_ID._CameraDepthTexture, _depthBuffer);
			cmd.DispatchCompute(_cs, _kernelRenderHash, num, num2, threadGroupsZ);
			cmd.SetComputeTextureParam(_cs, _kernelRenderColorFromHash, KWS_ShaderConstants.SSR_ID.HashRT, _reflectionHash.rt);
			cmd.SetComputeTextureParam(_cs, _kernelRenderColorFromHash, KWS_ShaderConstants.SSR_ID.ColorRT, _reflectionRT.rt);
			cmd.DispatchCompute(_cs, _kernelRenderColorFromHash, num, num2, threadGroupsZ);
		}
		else
		{
			if (_ssrAPI != SSR_TargetApiEnum.AndroidMetal)
			{
				Debug.LogError("Not initialized Water SSR API");
				return;
			}
			if (!prevCameraDatas.ContainsKey(cam))
			{
				prevCameraDatas.Add(cam, new PrevCameraData());
			}
			PrevCameraData prevCameraData = prevCameraDatas[cam];
			cmd.SetComputeMatrixParam(_cs, KWS_ShaderConstants.SSR_ID.KW_PREV_MATRIX_VP, prevCameraData.matrix_VP);
			cmd.SetComputeMatrixParam(_cs, KWS_ShaderConstants.SSR_ID.KW_PREV_MATRIX_I_VP, prevCameraData.matrix_I_VP);
			cmd.SetComputeTextureParam(_cs, _kernelRenderSinglePassSsr, KWS_ShaderConstants.SSR_ID._PrevReflectionRT, prevCameraData.PrevReflectionRT.rt);
			cmd.SetComputeVectorParam(_cs, KWS_ShaderConstants.SSR_ID._PrevReflectionRTHandleSize, prevCameraData.RTHandleSize);
			cmd.SetComputeTextureParam(_cs, _kernelRenderSinglePassSsr, KWS_ShaderConstants.SSR_ID.ColorRT, _reflectionRT.rt);
			cmd.SetComputeTextureParam(_cs, _kernelRenderSinglePassSsr, KWS_ShaderConstants.SSR_ID.PosWSyRT, _reflectionHash.rt);
			cmd.SetComputeTextureParam(_cs, _kernelRenderSinglePassSsr, KWS_ShaderConstants.SSR_ID._CameraDepthTexture, _depthBuffer);
			cmd.DispatchCompute(_cs, _kernelRenderSinglePassSsr, num, num2, threadGroupsZ);
			cmd.SetComputeTextureParam(_cs, _kernelFillHoles, KWS_ShaderConstants.SSR_ID.ColorRT, _reflectionRT.rt);
			cmd.SetComputeTextureParam(_cs, _kernelFillHoles, KWS_ShaderConstants.SSR_ID.PackedDataRT, _reflectionHash.rt);
			cmd.DispatchCompute(_cs, _kernelFillHoles, Mathf.CeilToInt((float)num / 2f), Mathf.CeilToInt((float)num2 / 2f), threadGroupsZ);
			prevCameraData.matrix_VP = matrix4x;
			prevCameraData.matrix_I_VP = matrix4x.inverse;
			RenderTexture rt = _reflectionRT.rt;
			prevCameraData.PrevReflectionRT.Alloc("_PrevReflectionRT", rt.width, rt.height, rt.depth, GraphicsFormat.R16G16B16A16_SFloat);
			prevCameraData.RTHandleSize = _reflectionRT.rtHandleProperties.rtHandleScale;
			cmd.Blit(rt, prevCameraData.PrevReflectionRT.rt);
		}
		if (WaterSystem.Instance.UseAnisotropicReflections)
		{
			_filteringMaterial.SetFloat(KWS_ShaderConstants.ReflectionsID.KWS_AnisoReflectionsScale, WaterSystem.Instance.AnisotropicReflectionsScale);
			_filteringMaterial.SetFloat(KWS_ShaderConstants.ReflectionsID.KWS_NormalizedWind, Mathf.Clamp01(WaterSystem.Instance.WindSpeed * 0.5f));
			cmd.BlitTriangleRTHandle(_reflectionRT, _reflectionRT.rtHandleProperties.rtHandleScale, _reflectionRT_FilteredMip, _filteringMaterial, ClearFlag.None, Color.clear, WaterSystem.Instance.AnisotropicReflectionsHighQuality ? 1 : 0);
		}
		else
		{
			_reflectionRT.rt.GenerateMips();
		}
		KWS_RTHandle kWS_RTHandle = (WaterSystem.Instance.UseAnisotropicReflections ? _reflectionRT_FilteredMip : _reflectionRT);
		Vector4 rtHandleScale = kWS_RTHandle.rtHandleProperties.rtHandleScale;
		foreach (WaterBody activeWaterInstance in WaterSystem.ActiveWaterInstances)
		{
			activeWaterInstance.SetTextures(cmd, KWS_ShaderConstants.SSR_ID.KWS_ScreenSpaceReflectionRT, kWS_RTHandle);
			activeWaterInstance.SetVectors(cmd, (KWS_ShaderConstants.SSR_ID.KWS_ScreenSpaceReflection_RTHandleScale, rtHandleScale));
		}
	}

	public void ReleaseTextures()
	{
		_reflectionRT?.Release();
		_reflectionRT_FilteredMip?.Release();
		_reflectionHash?.Release();
		_isTexturesInitialized = false;
	}

	public void Release()
	{
		ReleaseTextures();
		Resources.UnloadAsset(_cs);
		_ssrAPI = SSR_TargetApiEnum.None;
		KW_Extensions.SafeDestroy(_filteringMaterial);
		prevCameraDatas.Clear();
		this.WaterLog("Release", KW_Extensions.WaterLogMessageType.Release);
	}
}
