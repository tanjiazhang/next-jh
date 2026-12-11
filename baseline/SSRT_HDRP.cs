using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

[Serializable]
[VolumeComponentMenu("Post-processing/Custom/SSRT")]
public sealed class SSRT_HDRP : CustomPostProcessVolumeComponent, IPostProcessComponent
{
	public enum DebugMode
	{
		AO = 4,
		GI = 6,
		None = 7
	}

	public enum RenderPass
	{
		SSRT,
		Upsample,
		SampleReuse,
		TemporalReproj,
		DebugModeAO,
		DebugModeBentNormal,
		DebugModeGI,
		DebugModeCombined,
		GetDepth,
		GetLightmask,
		GetNormals
	}

	public enum Fallback
	{
		None,
		AdaptiveProbeVolume,
		ReflectionProbe
	}

	public enum FallbackSampleCount
	{
		_2 = 2,
		_4 = 4,
		_8 = 8,
		_16 = 0x10,
		_32 = 0x20
	}

	[Serializable]
	public sealed class DebugModeParameter : VolumeParameter<DebugMode>
	{
		public DebugModeParameter(DebugMode value, bool overrideState = false)
			: base(value, overrideState)
		{
		}
	}

	[Serializable]
	public sealed class RenderPassParameter : VolumeParameter<RenderPass>
	{
		public RenderPassParameter(RenderPass value, bool overrideState = false)
			: base(value, overrideState)
		{
		}
	}

	[Serializable]
	public sealed class FallbackParameter : VolumeParameter<Fallback>
	{
		public FallbackParameter(Fallback value, bool overrideState = false)
			: base(value, overrideState)
		{
		}
	}

	[Serializable]
	public sealed class FallbackSampleCountParameter : VolumeParameter<FallbackSampleCount>
	{
		public FallbackSampleCountParameter(FallbackSampleCount value, bool overrideState = false)
			: base(value, overrideState)
		{
		}
	}

	public BoolParameter enabled = new BoolParameter(value: false);

	[Header("Sampling")]
	[Tooltip("Number of per-pixel hemisphere slices. This has a big performance cost and should be kept as low as possible.")]
	public ClampedIntParameter rotationCount = new ClampedIntParameter(1, 1, 4);

	[Tooltip("Number of samples taken along one side of a given hemisphere slice. The total number of samples taken per pixel is rotationCount * stepCount * 2. This has a big performance cost and should be kept as low as possible.")]
	public ClampedIntParameter stepCount = new ClampedIntParameter(12, 1, 32);

	[Tooltip("Effective sampling radius in world space. AO and GI can only have influence within that radius.")]
	public ClampedFloatParameter radius = new ClampedFloatParameter(5f, 1f, 25f);

	[Tooltip("Controls samples distribution. Exp Factor is an exponent applied at each step get increasing step size over the distance.")]
	public ClampedFloatParameter expFactor = new ClampedFloatParameter(1f, 1f, 3f);

	[Tooltip("Applies some noise on sample positions to hide the banding artifacts that can occur when there is undersampling.")]
	public BoolParameter jitterSamples = new BoolParameter(value: true);

	[Tooltip("Makes the sample distance in view space instead of world-space (helps having more detail up close).")]
	public BoolParameter screenSpaceSampling = new BoolParameter(value: false);

	[Tooltip("Use lower mip maps over the distance to use less GPU bandwidth.")]
	public BoolParameter mipOptimization = new BoolParameter(value: true);

	[Header("GI")]
	[Tooltip("Intensity of the indirect diffuse light.")]
	public ClampedFloatParameter GIIntensity = new ClampedFloatParameter(10f, 0f, 100f);

	[Tooltip("Intensity of the light for second and subsequent bounces.")]
	public ClampedFloatParameter multiBounceGI = new ClampedFloatParameter(0f, 0f, 1f);

	[Tooltip("Guess what normal should be based on sample position. This avoids reading normals from the G-Buffer for every sample and saves some GPU bandwidth.")]
	public BoolParameter normalApproximation = new BoolParameter(value: false);

	[Tooltip("How much light backface surfaces emit.")]
	public ClampedFloatParameter backfaceLighting = new ClampedFloatParameter(0f, 0f, 1f);

	[Header("Occlusion")]
	[Tooltip("Power function applied to AO to make it appear darker/lighter.")]
	public ClampedFloatParameter AOIntensity = new ClampedFloatParameter(1f, 0f, 4f);

	[Tooltip("Constant thickness value of objects on the screen in world space. Allows light to pass behind surfaces past that thickness value.")]
	public ClampedFloatParameter thickness = new ClampedFloatParameter(1f, 0.01f, 10f);

	[Tooltip("Increase thickness linearly over distance (avoid losing detail over the distance)")]
	public BoolParameter linearThickness = new BoolParameter(value: false);

	[Tooltip("Multi-Bounce analytic approximation from GTAO.")]
	public BoolParameter multiBounceAO = new BoolParameter(value: false);

	[Header("Off-screen Fallback")]
	[Tooltip("Source for off-screen lighting.")]
	public FallbackParameter fallback = new FallbackParameter(Fallback.None);

	[Tooltip("Power function applied to ambient source to make it appear darker/lighter.")]
	public ClampedFloatParameter fallbackPower = new ClampedFloatParameter(1f, 1f, 4f);

	[Tooltip("Intensity of the ambient light coming from a fallback source.")]
	public ClampedFloatParameter fallbackIntensity = new ClampedFloatParameter(1f, 0f, 10f);

	[Tooltip("Number of samples per rotation taken in the ambient source. Higer number can give more correct ambient estimation, but is more taxing on performance.")]
	public FallbackSampleCountParameter fallbackSampleCount = new FallbackSampleCountParameter(FallbackSampleCount._4);

	[Tooltip("If enabled, ambient sampling done outside of the influence shape of the reflection probes will use the sky light instead (Used only when using reflection probe fallback).")]
	public BoolParameter reflectSky = new BoolParameter(value: false);

	[Header("Filters")]
	[Tooltip("Enable/Disable temporal reprojection")]
	public BoolParameter temporalAccumulation = new BoolParameter(value: true);

	[Tooltip("Controls the speed of the accumulation, slower accumulation is more effective at removing noise but can introduce ghosting.")]
	public ClampedFloatParameter temporalResponse = new ClampedFloatParameter(0.35f, 0f, 1f);

	[Tooltip("Enable/Disable diffuse denoiser.")]
	public BoolParameter denoising = new BoolParameter(value: true);

	[Tooltip("Controls the radius of the GI denoiser.")]
	public ClampedFloatParameter denoisingRadius = new ClampedFloatParameter(0.5f, 0f, 1f);

	[Header("Debug")]
	[Tooltip("View of the different SSRT buffers for debug purposes.")]
	public DebugModeParameter debugMode = new DebugModeParameter(DebugMode.None);

	[Tooltip("If enabled only the radiance that affects the surface will be displayed, if unchecked radiance will be multiplied by surface albedo.")]
	public BoolParameter lightOnly = new BoolParameter(value: false);

	private Material material;

	private Texture2D owenScrambledNoise;

	public ComputeShader ssrtCS;

	public ComputeShader diffuseDenoiserCS;

	private Matrix4x4 lastFrameViewProjectionMatrix;

	private Matrix4x4 viewProjectionMatrix;

	private Matrix4x4 lastFrameInverseViewProjectionMatrix;

	private RTHandle filterTexture1;

	private RTHandle filterTexture2;

	private RTHandle previousFrameTexture;

	private RTHandle previousDepthTexture;

	private RTHandle lightPyramidTexture;

	private RTHandle depthPyramidTexture;

	private RTHandle normalPyramidTexture;

	private ComputeBuffer pointDistributionBuffer;

	private static readonly float[] temporalRotations = new float[6] { 60f, 300f, 180f, 240f, 120f, 0f };

	private static readonly float[] spatialOffsets = new float[4] { 0f, 0.5f, 0.25f, 0.75f };

	public override CustomPostProcessInjectionPoint injectionPoint => CustomPostProcessInjectionPoint.AfterOpaqueAndSky;

	public bool IsActive()
	{
		if (material != null)
		{
			return enabled.value;
		}
		return false;
	}

	public override void Setup()
	{
	}

	public override void Render(CommandBuffer cmd, HDCamera camera, RTHandle source, RTHandle destination)
	{
	}

	public override void Cleanup()
	{
		CoreUtils.Destroy(material);
		RTHandles.Release(filterTexture1);
		RTHandles.Release(filterTexture2);
		RTHandles.Release(previousFrameTexture);
		RTHandles.Release(previousDepthTexture);
		RTHandles.Release(lightPyramidTexture);
		RTHandles.Release(depthPyramidTexture);
		RTHandles.Release(normalPyramidTexture);
		if (pointDistributionBuffer != null)
		{
			pointDistributionBuffer.Release();
			pointDistributionBuffer = null;
		}
	}

	internal static float GetPixelSpreadTangent(float fov, int width, int height)
	{
		return Mathf.Tan(fov * (MathF.PI / 180f) * 0.5f) * 2f / (float)Mathf.Min(width, height);
	}
}
