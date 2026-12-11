using System;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace KWS;

public class KWS_VolumetricLighting_CommandPass
{
	private Vector4[] _nearPlaneWorldPos = new Vector4[4];

	public KWS_RTHandle volumeLightRT_Blured;

	public KWS_RTHandle volumeLightRT;

	private Material volumeLightMat;

	private Material volumeLightBlurMat;

	private KW_PyramidBlur pyramidBlur = new KW_PyramidBlur();

	private WaterBody _waterInstance;

	private bool _isTexturesInitialized;

	private WaterBody.VolumetricLightResolutionQualityEnum _lastResolutionQuality;

	private WaterBody.VolumetricLightFilterEnum _lastVolumetricLightFilterMode;

	private int _SourceRTHandleScaleID = Shader.PropertyToID("_SourceRTHandleScale");

	private Vector4 ComputeMieVector(float MieG)
	{
		return new Vector4(1f - MieG * MieG, 1f + MieG * MieG, 2f * MieG, 1f / (4f * MathF.PI));
	}

	private void CheckAndResetRTHandleSize(Camera cam)
	{
		if (_waterInstance.VolumetricLightResolutionQuality != _lastResolutionQuality || _waterInstance.VolumetricLightFilter != _lastVolumetricLightFilterMode)
		{
			_lastResolutionQuality = _waterInstance.VolumetricLightResolutionQuality;
			_lastVolumetricLightFilterMode = _waterInstance.VolumetricLightFilter;
			Vector2Int cameraScreenSizeLimited = KWS_CoreUtils.GetCameraScreenSizeLimited(cam);
			KWS_RTHandles.ResetReferenceSize(cameraScreenSizeLimited.x, cameraScreenSizeLimited.y);
			this.WaterLog(volumeLightRT, volumeLightRT_Blured);
		}
	}

	private Vector2Int ComputeRTHandleSize(Vector2Int screenSize)
	{
		float num = (float)_waterInstance.VolumetricLightResolutionQuality / 100f;
		return new Vector2Int((int)((float)screenSize.x * num), (int)((float)screenSize.y * num));
	}

	private Vector2Int ComputeRTHandleSizeBlured(Vector2Int screenSize)
	{
		if (_waterInstance.VolumetricLightFilter == WaterBody.VolumetricLightFilterEnum.Bilateral)
		{
			return screenSize;
		}
		return ComputeRTHandleSize(screenSize);
	}

	public void InitializeTextures()
	{
		if (!_isTexturesInitialized)
		{
			volumeLightRT = KWS_RTHandles.Alloc(ComputeRTHandleSize, 1, DepthBits.None, useDepthOnlyFormat: false, GraphicsFormat.R16G16B16A16_SFloat, FilterMode.Point, TextureWrapMode.Repeat, TextureDimension.Tex2D, enableRandomWrite: false, useMipMap: false, autoGenerateMips: true, isShadowMap: false, 1, 0f, 0, MSAASamples.None, bindTextureMS: false, useDynamicScale: false, RenderTextureMemoryless.None, "_volumeLightRT");
			volumeLightRT_Blured = KWS_RTHandles.Alloc(ComputeRTHandleSizeBlured, 1, DepthBits.None, useDepthOnlyFormat: false, GraphicsFormat.R16G16B16A16_SFloat, FilterMode.Point, TextureWrapMode.Repeat, TextureDimension.Tex2D, enableRandomWrite: false, useMipMap: false, autoGenerateMips: true, isShadowMap: false, 1, 0f, 0, MSAASamples.None, bindTextureMS: false, useDynamicScale: false, RenderTextureMemoryless.None, "_volumeLightRT_Blured");
			_isTexturesInitialized = true;
			this.WaterLog(volumeLightRT, volumeLightRT_Blured);
		}
	}

	public RenderTargetIdentifier GetTargetColorBuffer()
	{
		return volumeLightRT.rt;
	}

	private void InitializeMaterials()
	{
		if (volumeLightMat == null)
		{
			volumeLightMat = KWS_CoreUtils.CreateMaterial(KWS_CoreUtils.GetShaderNameForPipeline(KWS_ShaderConstants.ShaderNames.VolumetricLightingShaderName));
			_waterInstance.AddMaterialToWaterRendering(volumeLightMat);
		}
		if (volumeLightBlurMat == null)
		{
			volumeLightBlurMat = KWS_CoreUtils.CreateMaterial(KWS_CoreUtils.GetShaderNameForPipeline(KWS_ShaderConstants.ShaderNames.BlurBilateralName));
		}
	}

	public void Initialize(WaterBody currentWater)
	{
		_waterInstance = currentWater;
		InitializeTextures();
		InitializeMaterials();
	}

	public void Execute(Camera cam, CommandBuffer cmd)
	{
		CheckAndResetRTHandleSize(cam);
		UpdateMaterialParams(cam);
		cmd.BlitTriangleRTHandle(volumeLightRT, volumeLightMat, ClearFlag.Color, Color.clear);
		if (_waterInstance.VolumetricLightFilter == WaterBody.VolumetricLightFilterEnum.Bilateral)
		{
			Vector4 rtHandleScale = volumeLightRT.rtHandleProperties.rtHandleScale;
			Vector2Int scaledSize = volumeLightRT.GetScaledSize(volumeLightRT.rtHandleProperties.currentViewportSize);
			RenderTexture temporary = RenderTexture.GetTemporary(scaledSize.x, scaledSize.y, 0, volumeLightRT.rt.format);
			RenderTexture temporary2 = RenderTexture.GetTemporary(scaledSize.x, scaledSize.y, 0, GraphicsFormatUtility.GetRenderTextureFormat(GraphicsFormat.R32_SFloat));
			volumeLightBlurMat.SetTexture(KWS_ShaderConstants.VolumetricLightConstantsID.KWS_CameraDepthTextureLowRes, temporary2);
			cmd.BlitTriangle(temporary2, volumeLightBlurMat, KWS_Settings.VolumetricLighting.UseFastBilateralMode ? 1 : 0);
			cmd.SetGlobalVector(_SourceRTHandleScaleID, rtHandleScale);
			cmd.BlitTriangle(volumeLightRT, temporary, volumeLightBlurMat, KWS_Settings.VolumetricLighting.UseFastBilateralMode ? 3 : 2);
			cmd.BlitTriangleRTHandle(temporary, Vector4.one, volumeLightRT, volumeLightBlurMat, ClearFlag.None, Color.clear, KWS_Settings.VolumetricLighting.UseFastBilateralMode ? 5 : 4);
			cmd.BlitTriangleRTHandle(volumeLightRT, rtHandleScale, volumeLightRT_Blured, volumeLightBlurMat, ClearFlag.None, Color.clear, 6);
			RenderTexture.ReleaseTemporary(temporary);
			RenderTexture.ReleaseTemporary(temporary2);
		}
		else
		{
			pyramidBlur.ComputeBlurPyramid(_waterInstance.VolumetricLightBlurRadius, volumeLightRT, volumeLightRT_Blured, cmd);
		}
		_waterInstance.SetTextures(cmd, KWS_ShaderConstants.VolumetricLightConstantsID.KWS_VolumetricLightRT, volumeLightRT_Blured.rt);
		_waterInstance.SetVectors(cmd, (KWS_ShaderConstants.VolumetricLightConstantsID.KWS_VolumetricLight_RTHandleScale, volumeLightRT_Blured.rtHandleProperties.rtHandleScale));
	}

	private void UpdateMaterialParams(Camera cam)
	{
		Vector4 value = ComputeMieVector(0.05f);
		float b = Mathf.Max(0.3f, _waterInstance.Transparent * 3f);
		b = Mathf.Min(40f, b);
		float value2 = Mathf.Clamp01(Mathf.Exp(-1f * (_waterInstance.transform.position.y - cam.transform.position.y) / _waterInstance.Transparent));
		Vector4 rtHandleScale = volumeLightRT.rtHandleProperties.rtHandleScale;
		Vector2 vector = new Vector2((float)volumeLightRT.rt.width * rtHandleScale.x, (float)volumeLightRT.rt.height * rtHandleScale.y);
		_nearPlaneWorldPos[0] = cam.ViewportToWorldPoint(new Vector3(0f, 0f, 0.3f));
		_nearPlaneWorldPos[1] = cam.ViewportToWorldPoint(new Vector3(2f, 0f, 0.3f));
		_nearPlaneWorldPos[2] = cam.ViewportToWorldPoint(new Vector3(0f, -2f, 0.3f));
		volumeLightMat.SetFloat(KWS_ShaderConstants.VolumetricLightConstantsID.KWS_Transparent, _waterInstance.Transparent);
		volumeLightMat.SetVector(KWS_ShaderConstants.VolumetricLightConstantsID.KWS_LightAnisotropy, value);
		volumeLightMat.SetFloat(KWS_ShaderConstants.VolumetricLightConstantsID.KWS_VolumeDepthFade, value2);
		volumeLightMat.SetFloat(KWS_ShaderConstants.VolumetricLightConstantsID.KWS_VolumeLightMaxDistance, b);
		volumeLightMat.SetFloat(KWS_ShaderConstants.VolumetricLightConstantsID.KWS_RayMarchSteps, _waterInstance.VolumetricLightIteration);
		volumeLightMat.SetFloat(KWS_ShaderConstants.VolumetricLightConstantsID.KWS_VolumeLightBlurRadius, _waterInstance.VolumetricLightBlurRadius);
		volumeLightMat.SetVector(KWS_ShaderConstants.VolumetricLightConstantsID.KWS_VolumeTexSceenSize, vector);
		volumeLightMat.SetVectorArray(KWS_ShaderConstants.VolumetricLightConstantsID.KWS_NearPlaneWorldPos, _nearPlaneWorldPos);
	}

	public void Release()
	{
		volumeLightRT_Blured?.Release();
		volumeLightRT?.Release();
		_isTexturesInitialized = false;
		KW_Extensions.SafeDestroy(volumeLightMat, volumeLightBlurMat);
		pyramidBlur?.Release();
		this.WaterLog("Release", KW_Extensions.WaterLogMessageType.Release);
	}
}
