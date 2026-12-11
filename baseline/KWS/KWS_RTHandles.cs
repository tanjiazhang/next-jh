using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace KWS;

public static class KWS_RTHandles
{
	private static KWS_RTHandleSystem s_DefaultInstance = new KWS_RTHandleSystem();

	public static int maxWidth => s_DefaultInstance.GetMaxWidth();

	public static int maxHeight => s_DefaultInstance.GetMaxHeight();

	public static RTHandleProperties rtHandleProperties => s_DefaultInstance.rtHandleProperties;

	public static KWS_RTHandle Alloc(int width, int height, int slices = 1, DepthBits depthBufferBits = DepthBits.None, bool useDepthOnlyFormat = false, GraphicsFormat colorFormat = GraphicsFormat.R8G8B8A8_SRGB, FilterMode filterMode = FilterMode.Point, TextureWrapMode wrapMode = TextureWrapMode.Repeat, TextureDimension dimension = TextureDimension.Tex2D, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, int mipMapCount = 0, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, MSAASamples msaaSamples = MSAASamples.None, bool bindTextureMS = false, bool useDynamicScale = false, RenderTextureMemoryless memoryless = RenderTextureMemoryless.None, string name = "")
	{
		return s_DefaultInstance.Alloc(width, height, slices, depthBufferBits, useDepthOnlyFormat, colorFormat, filterMode, wrapMode, dimension, enableRandomWrite, useMipMap, autoGenerateMips, mipMapCount, isShadowMap, anisoLevel, mipMapBias, msaaSamples, bindTextureMS, useDynamicScale, memoryless, name);
	}

	public static KWS_RTHandle Alloc(Vector2 scaleFactor, int slices = 1, DepthBits depthBufferBits = DepthBits.None, bool useDepthOnlyFormat = false, GraphicsFormat colorFormat = GraphicsFormat.R8G8B8A8_SRGB, FilterMode filterMode = FilterMode.Point, TextureWrapMode wrapMode = TextureWrapMode.Repeat, TextureDimension dimension = TextureDimension.Tex2D, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, int mipMapCount = 0, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, MSAASamples msaaSamples = MSAASamples.None, bool bindTextureMS = false, bool useDynamicScale = false, RenderTextureMemoryless memoryless = RenderTextureMemoryless.None, string name = "")
	{
		return s_DefaultInstance.Alloc(scaleFactor, slices, depthBufferBits, useDepthOnlyFormat, colorFormat, filterMode, wrapMode, dimension, enableRandomWrite, useMipMap, autoGenerateMips, mipMapCount, isShadowMap, anisoLevel, mipMapBias, msaaSamples, bindTextureMS, useDynamicScale, memoryless, name);
	}

	public static KWS_RTHandle Alloc(ScaleFunc scaleFunc, int slices = 1, DepthBits depthBufferBits = DepthBits.None, bool useDepthOnlyFormat = false, GraphicsFormat colorFormat = GraphicsFormat.R8G8B8A8_SRGB, FilterMode filterMode = FilterMode.Point, TextureWrapMode wrapMode = TextureWrapMode.Repeat, TextureDimension dimension = TextureDimension.Tex2D, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, int mipMapCount = 0, MSAASamples msaaSamples = MSAASamples.None, bool bindTextureMS = false, bool useDynamicScale = false, RenderTextureMemoryless memoryless = RenderTextureMemoryless.None, string name = "")
	{
		return s_DefaultInstance.Alloc(scaleFunc, slices, depthBufferBits, useDepthOnlyFormat, colorFormat, filterMode, wrapMode, dimension, enableRandomWrite, useMipMap, autoGenerateMips, mipMapCount, isShadowMap, anisoLevel, mipMapBias, msaaSamples, bindTextureMS, useDynamicScale, memoryless, name);
	}

	public static KWS_RTHandle Alloc(Texture tex)
	{
		return s_DefaultInstance.Alloc(tex);
	}

	public static KWS_RTHandle Alloc(RenderTexture tex)
	{
		return s_DefaultInstance.Alloc(tex);
	}

	public static KWS_RTHandle Alloc(RenderTargetIdentifier tex)
	{
		return s_DefaultInstance.Alloc(tex);
	}

	public static KWS_RTHandle Alloc(RenderTargetIdentifier tex, string name)
	{
		return s_DefaultInstance.Alloc(tex, name);
	}

	private static KWS_RTHandle Alloc(KWS_RTHandle tex)
	{
		Debug.LogError("Allocation a RTHandle from another one is forbidden.");
		return null;
	}

	public static void Initialize(int width, int height, bool scaledRTsupportsMSAA, MSAASamples scaledRTMSAASamples)
	{
		s_DefaultInstance.Initialize(width, height);
	}

	public static void Release(KWS_RTHandle rth)
	{
		s_DefaultInstance.Release(rth);
	}

	public static void SetReferenceSize(int width, int height, MSAASamples msaaSamples)
	{
		s_DefaultInstance.SetReferenceSize(width, height);
	}

	public static void ResetReferenceSize(int width, int height)
	{
		s_DefaultInstance.ResetReferenceSize(width, height);
	}

	public static Vector2 CalculateRatioAgainstMaxSize(int width, int height)
	{
		return s_DefaultInstance.CalculateRatioAgainstMaxSize(new Vector2Int(width, height));
	}
}
