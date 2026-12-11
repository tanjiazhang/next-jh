using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace KWS;

public class KWS_OffscreenRendering_CommandPass
{
	private Material sceneCombineMaterial;

	private KWS_RTHandle _waterRT;

	private const string waterDepthShaderName = "Hidden/KriptoFX/KWS/OffscreenRendering";

	private RenderTargetIdentifier _colorBuffer;

	private bool _isTexturesInitialized;

	private KWS_RTHandleSystem handleSystem;

	private WaterSystem.OffscreenResolutionQualityEnum _lastResolutionQuality;

	private WaterSystem.AntialiasingEnum _lastOffscreenRenderingAntialiasing;

	private void UpdateRTHandlesSize(Camera cam)
	{
		if (WaterSystem.Instance.OffscreenResolutionQuality != _lastResolutionQuality)
		{
			_lastResolutionQuality = WaterSystem.Instance.OffscreenResolutionQuality;
			Vector2Int cameraScreenSizeLimited = KWS_CoreUtils.GetCameraScreenSizeLimited(cam);
			handleSystem.ResetReferenceSize(cameraScreenSizeLimited.x, cameraScreenSizeLimited.y);
			ToString().WaterLog("Reset RTHandle Reference Size");
		}
		if (WaterSystem.Instance.OffscreenRenderingAntialiasing != _lastOffscreenRenderingAntialiasing)
		{
			_lastOffscreenRenderingAntialiasing = WaterSystem.Instance.OffscreenRenderingAntialiasing;
			ReleaseTextures();
			InitializeTextures();
			ToString().WaterLog("Reset RTAlloc");
		}
	}

	private Vector2Int ComputeRTHandleSize(Vector2Int screenSize)
	{
		float num = (float)WaterSystem.Instance.OffscreenResolutionQuality / 100f;
		return new Vector2Int((int)((float)screenSize.x * num), (int)((float)screenSize.y * num));
	}

	private void InitializeTextures()
	{
		if (!_isTexturesInitialized)
		{
			if (handleSystem == null)
			{
				handleSystem = new KWS_RTHandleSystem();
				handleSystem.Initialize(Screen.width, Screen.height);
			}
			_waterRT = new KWS_RTHandle(handleSystem);
			_waterRT = handleSystem.Alloc(ComputeRTHandleSize, 1, DepthBits.None, useDepthOnlyFormat: false, GraphicsFormat.R16G16B16A16_SFloat, FilterMode.Point, TextureWrapMode.Repeat, TextureDimension.Tex2D, enableRandomWrite: false, useMipMap: false, autoGenerateMips: true, 0, isShadowMap: false, 1, 0f, (MSAASamples)WaterSystem.Instance.OffscreenRenderingAntialiasing, bindTextureMS: false, useDynamicScale: false, RenderTextureMemoryless.None, "_WaterOffscreenRT");
			_lastOffscreenRenderingAntialiasing = WaterSystem.Instance.OffscreenRenderingAntialiasing;
			_lastResolutionQuality = WaterSystem.Instance.OffscreenResolutionQuality;
			_isTexturesInitialized = true;
			this.WaterLog(_waterRT);
		}
	}

	public RenderTargetIdentifier GetTargetColorTexture()
	{
		return _waterRT;
	}

	public void InitializeMaterials()
	{
		if (sceneCombineMaterial == null)
		{
			sceneCombineMaterial = KWS_CoreUtils.CreateMaterial(KWS_CoreUtils.GetShaderNameForPipeline("Hidden/KriptoFX/KWS/OffscreenRendering"));
		}
	}

	public void Initialize()
	{
		InitializeMaterials();
		InitializeTextures();
	}

	public void SetColorBuffer(RenderTargetIdentifier buffer)
	{
		_colorBuffer = buffer;
	}

	public void Execute(Camera cam, CommandBuffer cmd)
	{
		UpdateRTHandlesSize(cam);
		handleSystem.SetReferenceSize(cam.scaledPixelWidth, cam.scaledPixelHeight);
		cmd.SetViewportAndClear(_waterRT, ClearFlag.Color, Color.clear);
		foreach (WaterBody activeWaterInstance in WaterSystem.ActiveWaterInstances)
		{
			cmd.DrawMesh(activeWaterInstance.WaterMesh, activeWaterInstance.WaterMeshTransform.localToWorldMatrix, activeWaterInstance.WaterMaterial);
		}
	}

	public void Execute_DrawToCameraBuffer(Camera cam, CommandBuffer cmd)
	{
		cmd.BlitTriangle(_waterRT, _waterRT.rtHandleProperties.rtHandleScale, _colorBuffer, sceneCombineMaterial);
	}

	private void ReleaseTextures()
	{
		_waterRT?.Release();
		_isTexturesInitialized = false;
	}

	public void Release()
	{
		ReleaseTextures();
		KW_Extensions.SafeDestroy(sceneCombineMaterial);
		this.WaterLog("Release", KW_Extensions.WaterLogMessageType.Release);
	}
}
