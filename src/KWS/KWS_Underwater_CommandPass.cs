using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace KWS;

public class KWS_Underwater_CommandPass
{
	private KW_PyramidBlur _pyramidBlur;

	private Material _underwaterMaterial;

	private KWS_RTHandle _underwaterRT;

	private KWS_RTHandle _underwaterRTBlured;

	private RenderTargetIdentifier _colorBuffer;

	private bool _isTexturesInitialized;

	private WaterBody _waterInstance;

	private WaterBody.UnderwaterResolutionQualityEnum lastResolutionQuality;

	private void CheckAndResetRTHandleSize(Camera cam)
	{
		if (_waterInstance.UnderwaterResolutionQuality != lastResolutionQuality)
		{
			lastResolutionQuality = _waterInstance.UnderwaterResolutionQuality;
			Vector2Int cameraScreenSizeLimited = KWS_CoreUtils.GetCameraScreenSizeLimited(cam);
			KWS_RTHandles.ResetReferenceSize(cameraScreenSizeLimited.x, cameraScreenSizeLimited.y);
		}
	}

	private Vector2Int ComputeRTHandleSize(Vector2Int screenSize)
	{
		float num = (float)_waterInstance.UnderwaterResolutionQuality / 100f;
		return new Vector2Int((int)((float)screenSize.x * num), (int)((float)screenSize.y * num));
	}

	private void InitializeTextures()
	{
		if (!_isTexturesInitialized)
		{
			GraphicsFormat graphicsFormatHDR = KWS_CoreUtils.GetGraphicsFormatHDR();
			_underwaterRT = KWS_RTHandles.Alloc(ComputeRTHandleSize, 1, DepthBits.None, useDepthOnlyFormat: false, graphicsFormatHDR, FilterMode.Point, TextureWrapMode.Repeat, TextureDimension.Tex2D, enableRandomWrite: false, useMipMap: false, autoGenerateMips: true, isShadowMap: false, 1, 0f, 0, MSAASamples.None, bindTextureMS: false, useDynamicScale: false, RenderTextureMemoryless.None, "_underwaterRT");
			_underwaterRTBlured = KWS_RTHandles.Alloc(ComputeRTHandleSize, 1, DepthBits.None, useDepthOnlyFormat: false, graphicsFormatHDR, FilterMode.Point, TextureWrapMode.Repeat, TextureDimension.Tex2D, enableRandomWrite: false, useMipMap: false, autoGenerateMips: true, isShadowMap: false, 1, 0f, 0, MSAASamples.None, bindTextureMS: false, useDynamicScale: false, RenderTextureMemoryless.None, "_underwaterRT_Blured");
			_isTexturesInitialized = true;
			this.WaterLog(_underwaterRT, _underwaterRTBlured);
		}
	}

	private void InitializeMaterials()
	{
		if (_underwaterMaterial == null)
		{
			_underwaterMaterial = KWS_CoreUtils.CreateMaterial(KWS_CoreUtils.GetShaderNameForPipeline(KWS_ShaderConstants.ShaderNames.UnderwaterShaderName));
			_waterInstance.AddMaterialToWaterRendering(_underwaterMaterial);
		}
	}

	public void Initialize(WaterBody currentWater)
	{
		_waterInstance = currentWater;
		if (_waterInstance.UseUnderwaterBlur)
		{
			InitializeTextures();
		}
		InitializeMaterials();
	}

	public RenderTargetIdentifier SetColorBuffer(RenderTargetIdentifier colorBuffer)
	{
		return _colorBuffer = colorBuffer;
	}

	public RenderTargetIdentifier GetTargetColorBuffer()
	{
		return _underwaterRT;
	}

	public void Execute(Camera cam, CommandBuffer cmd, WaterBody currentWater)
	{
		if (currentWater.UseUnderwaterBlur)
		{
			CheckAndResetRTHandleSize(cam);
			cmd.BlitTriangleRTHandle(_underwaterRT, _underwaterMaterial, ClearFlag.None, Color.clear);
			if (_pyramidBlur == null)
			{
				_pyramidBlur = new KW_PyramidBlur();
			}
			_pyramidBlur.ComputeBlurPyramid(currentWater.UnderwaterBlurRadius, _underwaterRT, _underwaterRTBlured, cmd);
			cmd.SetGlobalVector(KWS_ShaderConstants.UnderwaterID.KWS_Underwater_RTHandleScale, _underwaterRTBlured.rtHandleProperties.rtHandleScale);
			cmd.BlitTriangle(_underwaterRTBlured, _colorBuffer, _underwaterMaterial, 1);
		}
		else
		{
			cmd.BlitTriangle(_colorBuffer, _underwaterMaterial);
		}
	}

	public void Release()
	{
		_underwaterRT?.Release();
		_underwaterRTBlured?.Release();
		_pyramidBlur?.Release();
		KW_Extensions.SafeDestroy(_underwaterMaterial);
		_isTexturesInitialized = false;
		this.WaterLog("Release", KW_Extensions.WaterLogMessageType.Release);
	}
}
