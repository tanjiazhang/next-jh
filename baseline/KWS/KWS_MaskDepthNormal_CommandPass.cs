using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace KWS;

public class KWS_MaskDepthNormal_CommandPass
{
	private KW_PyramidBlur _pyramidBlurMask;

	private KWS_RTHandle _waterMaskRT;

	private KWS_RTHandle _waterMaskRTBlured;

	private KWS_RTHandle _waterDepthRT;

	private bool _isTexturesInitialized;

	private void InitializeTextures()
	{
		if (!_isTexturesInitialized)
		{
			Vector2 scaleFactor = new Vector2(0.35f, 0.35f);
			_waterMaskRT = KWS_RTHandles.Alloc(scaleFactor, 1, DepthBits.None, useDepthOnlyFormat: false, GraphicsFormat.R16G16B16A16_SFloat, FilterMode.Point, TextureWrapMode.Repeat, TextureDimension.Tex2D, enableRandomWrite: false, useMipMap: false, autoGenerateMips: true, 0, isShadowMap: false, 1, 0f, MSAASamples.None, bindTextureMS: false, useDynamicScale: false, RenderTextureMemoryless.None, "_waterMaskRT");
			_waterDepthRT = KWS_RTHandles.Alloc(scaleFactor, 1, DepthBits.Depth24, useDepthOnlyFormat: true, GraphicsFormat.R8G8B8A8_SRGB, FilterMode.Point, TextureWrapMode.Repeat, TextureDimension.Tex2D, enableRandomWrite: false, useMipMap: false, autoGenerateMips: true, 0, isShadowMap: false, 1, 0f, MSAASamples.None, bindTextureMS: false, useDynamicScale: false, RenderTextureMemoryless.None, "_waterDepthRT");
			_waterMaskRTBlured = KWS_RTHandles.Alloc(scaleFactor, 1, DepthBits.None, useDepthOnlyFormat: false, GraphicsFormat.R16G16B16A16_SFloat, FilterMode.Point, TextureWrapMode.Repeat, TextureDimension.Tex2D, enableRandomWrite: false, useMipMap: false, autoGenerateMips: true, 0, isShadowMap: false, 1, 0f, MSAASamples.None, bindTextureMS: false, useDynamicScale: false, RenderTextureMemoryless.None, "_waterMaskRT");
			_isTexturesInitialized = true;
			this.WaterLog(_waterMaskRT, _waterDepthRT, _waterMaskRTBlured);
		}
	}

	public RenderTargetIdentifier GetTargetColorBuffer()
	{
		return _waterMaskRT;
	}

	public RenderTargetIdentifier GetTargetDepthBuffer()
	{
		return _waterDepthRT;
	}

	private void InitializeMaterials()
	{
		foreach (WaterBody activeWaterInstance in WaterSystem.ActiveWaterInstances)
		{
			if (KWS_WaterPassHandler.NeedDepthNormalCustomPass(activeWaterInstance) && activeWaterInstance.MaskDepthNormalMaterial == null)
			{
				activeWaterInstance.MaskDepthNormalMaterial = KWS_CoreUtils.CreateMaterial(KWS_CoreUtils.GetShaderNameForPipeline(KWS_ShaderConstants.ShaderNames.MaskDepthNormalShaderName));
				activeWaterInstance.AddMaterialToWaterRendering(activeWaterInstance.MaskDepthNormalMaterial);
			}
		}
	}

	public void Initialize()
	{
		InitializeTextures();
		InitializeMaterials();
	}

	public void Execute(Camera cam, CommandBuffer cmd)
	{
		KWS_SPR_CoreUtils.SetRenderTarget(cmd, _waterMaskRT, _waterDepthRT, ClearFlag.All);
		foreach (WaterBody activeWaterInstance in WaterSystem.ActiveWaterInstances)
		{
			if (!(activeWaterInstance.WaterMeshTransform == null) && !(activeWaterInstance.WaterMesh == null) && KWS_WaterPassHandler.NeedDepthNormalCustomPass(activeWaterInstance))
			{
				int shaderPass = ((!activeWaterInstance.UseTesselation || SystemInfo.graphicsShaderLevel < 46) ? 1 : 0);
				cmd.DrawMesh(activeWaterInstance.WaterMesh, activeWaterInstance.WaterMeshTransform.localToWorldMatrix, activeWaterInstance.MaskDepthNormalMaterial, 0, shaderPass);
			}
		}
		if (_pyramidBlurMask == null)
		{
			_pyramidBlurMask = new KW_PyramidBlur();
		}
		_pyramidBlurMask.ComputeBlurPyramid(2f, _waterMaskRT, _waterMaskRTBlured, cmd);
		foreach (WaterBody activeWaterInstance2 in WaterSystem.ActiveWaterInstances)
		{
			activeWaterInstance2.SetTextures(cmd, KWS_ShaderConstants.MaskPassID.KW_WaterDepth_ID, _waterDepthRT.rt);
			activeWaterInstance2.SetTextures(cmd, KWS_ShaderConstants.MaskPassID.KW_WaterMaskScatterNormals_ID, _waterMaskRT.rt);
			activeWaterInstance2.SetTextures(cmd, KWS_ShaderConstants.MaskPassID.KW_WaterMaskScatterNormals_Blured_ID, _waterMaskRTBlured.rt);
			activeWaterInstance2.SetVectors(cmd, (KWS_ShaderConstants.MaskPassID.KWS_WaterMask_RTHandleScale, _waterMaskRT.rtHandleProperties.rtHandleScale));
		}
		WaterSystem.Instance.GetWaterRenderingMaterials().SetTextures(KWS_ShaderConstants.MaskPassID.KW_WaterDepth_ID, _waterDepthRT.rt);
		WaterSystem.Instance.GetWaterRenderingMaterials().SetTextures(KWS_ShaderConstants.MaskPassID.KW_WaterMaskScatterNormals_ID, _waterMaskRT.rt);
		WaterSystem.Instance.GetWaterRenderingMaterials().SetTextures(KWS_ShaderConstants.MaskPassID.KW_WaterMaskScatterNormals_Blured_ID, _waterMaskRTBlured.rt);
		WaterSystem.Instance.GetWaterRenderingMaterials().SetVectors((KWS_ShaderConstants.MaskPassID.KWS_WaterMask_RTHandleScale, _waterMaskRT.rtHandleProperties.rtHandleScale));
	}

	public void Release()
	{
		_waterMaskRT?.Release();
		_waterMaskRTBlured?.Release();
		_waterDepthRT?.Release();
		_isTexturesInitialized = false;
		_pyramidBlurMask?.Release();
		this.WaterLog("Release", KW_Extensions.WaterLogMessageType.Release);
	}
}
