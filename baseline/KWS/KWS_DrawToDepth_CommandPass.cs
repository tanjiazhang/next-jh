using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace KWS;

public class KWS_DrawToDepth_CommandPass
{
	private KWS_RTHandle _sceneDepthRT;

	private Material _drawToDepthMaterial;

	private Material _copyDepthMaterial;

	private RenderTargetIdentifier _depthBuffer;

	private bool _isTexturesInitialized;

	private void InitializeTextures()
	{
		if (!_isTexturesInitialized)
		{
			_sceneDepthRT = KWS_RTHandles.Alloc(Vector2.one, 1, DepthBits.None, useDepthOnlyFormat: false, GraphicsFormat.R32_SFloat, FilterMode.Point, TextureWrapMode.Repeat, TextureDimension.Tex2D, enableRandomWrite: false, useMipMap: false, autoGenerateMips: true, 0, isShadowMap: false, 1, 0f, MSAASamples.None, bindTextureMS: false, useDynamicScale: false, RenderTextureMemoryless.None, "_depthRT");
			_isTexturesInitialized = true;
			this.WaterLog(_sceneDepthRT);
		}
	}

	public RenderTargetIdentifier GetTargetColorBuffer()
	{
		return _sceneDepthRT;
	}

	private void InitializeMaterials()
	{
		if (_drawToDepthMaterial == null)
		{
			_drawToDepthMaterial = KWS_CoreUtils.CreateMaterial(KWS_ShaderConstants.ShaderNames.DrawToDepthShaderName);
			WaterSystem.Instance.AddMaterialToWaterRendering(_drawToDepthMaterial);
		}
		if (_copyDepthMaterial == null)
		{
			_copyDepthMaterial = KWS_CoreUtils.CreateMaterial(KWS_CoreUtils.GetShaderNameForPipeline(KWS_ShaderConstants.ShaderNames.CopyDepthShaderName));
		}
	}

	public void Initialize(RenderTargetIdentifier depthBuffer)
	{
		_depthBuffer = depthBuffer;
		InitializeMaterials();
		InitializeTextures();
	}

	public void Execute(Camera cam, CommandBuffer cmd)
	{
		cmd.BlitTriangleRTHandle(_sceneDepthRT, _copyDepthMaterial, ClearFlag.None, Color.clear);
		cmd.BlitTriangle(_sceneDepthRT, _sceneDepthRT.rtHandleProperties.rtHandleScale, _depthBuffer, _drawToDepthMaterial);
	}

	public void Release()
	{
		_sceneDepthRT?.Release();
		_isTexturesInitialized = false;
		KW_Extensions.SafeDestroy(_drawToDepthMaterial, _copyDepthMaterial);
		this.WaterLog("Release", KW_Extensions.WaterLogMessageType.Release);
	}
}
