using UnityEngine;
using UnityEngine.Rendering;

namespace KWS;

public class KWS_CopyColor_CommandPass
{
	private KWS_RTHandle _colorRT;

	private RenderTargetIdentifier _colorBuffer;

	private bool _isTexturesInitialized;

	private WaterBody _waterInstance;

	private Material copyColorMaterial;

	public void InitializeMaterials()
	{
		if (copyColorMaterial == null)
		{
			copyColorMaterial = KWS_CoreUtils.CreateMaterial(KWS_CoreUtils.GetShaderNameForPipeline(KWS_ShaderConstants.ShaderNames.CopyColorShaderName));
		}
	}

	private void InitializeTextures()
	{
		if (!_isTexturesInitialized)
		{
			_colorRT = KWS_RTHandles.Alloc(Vector2.one, 1, DepthBits.None, useDepthOnlyFormat: false, KWS_CoreUtils.GetGraphicsFormatHDR(), FilterMode.Point, TextureWrapMode.Repeat, TextureDimension.Tex2D, enableRandomWrite: false, useMipMap: false, autoGenerateMips: true, 0, isShadowMap: false, 1, 0f, MSAASamples.None, bindTextureMS: false, useDynamicScale: false, RenderTextureMemoryless.None, "_CameraOpaqueTexture");
			_isTexturesInitialized = true;
			this.WaterLog(_colorRT);
		}
	}

	public void Initialize(WaterBody currentWater, RenderTargetIdentifier colorBuffer)
	{
		_waterInstance = currentWater;
		_colorBuffer = colorBuffer;
		InitializeTextures();
		InitializeMaterials();
	}

	public RenderTargetIdentifier GetTargetColorBuffer()
	{
		return _colorRT;
	}

	public void Execute(Camera cam, CommandBuffer cmd)
	{
		cmd.BlitTriangleRTHandle(_colorBuffer, Vector4.one, _colorRT, copyColorMaterial, ClearFlag.None, Color.clear);
		cmd.SetGlobalTexture(KWS_ShaderConstants_PlatformSpecific.CopyColorID._CameraOpaqueTexture, _colorRT);
		cmd.SetGlobalVector(KWS_ShaderConstants_PlatformSpecific.CopyColorID._CameraOpaqueTexture_RTHandleScale, _colorRT.rtHandleProperties.rtHandleScale);
	}

	public void Release()
	{
		_colorRT?.Release();
		KW_Extensions.SafeDestroy(copyColorMaterial);
		_isTexturesInitialized = false;
		this.WaterLog("Release", KW_Extensions.WaterLogMessageType.Release);
	}
}
