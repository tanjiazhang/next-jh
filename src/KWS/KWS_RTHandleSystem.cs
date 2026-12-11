using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace KWS;

public class KWS_RTHandleSystem : IDisposable
{
	internal enum ResizeMode
	{
		Auto,
		OnDemand
	}

	private HashSet<KWS_RTHandle> m_AutoSizedRTs;

	private KWS_RTHandle[] m_AutoSizedRTsArray;

	private HashSet<KWS_RTHandle> m_ResizeOnDemandRTs;

	private RTHandleProperties m_RTHandleProperties;

	private int m_MaxWidths;

	private int m_MaxHeights;

	public RTHandleProperties rtHandleProperties => m_RTHandleProperties;

	public KWS_RTHandleSystem()
	{
		m_AutoSizedRTs = new HashSet<KWS_RTHandle>();
		m_ResizeOnDemandRTs = new HashSet<KWS_RTHandle>();
		m_MaxWidths = 1;
		m_MaxHeights = 1;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}

	public void Initialize(int width, int height)
	{
		if (m_AutoSizedRTs.Count != 0)
		{
			string arg = "Unreleased RTHandles:";
			foreach (KWS_RTHandle autoSizedRT in m_AutoSizedRTs)
			{
				arg = $"{arg}\n    {autoSizedRT.name}";
			}
			Debug.LogError($"RTHandle.Initialize should only be called once before allocating any Render Texture. This may be caused by an unreleased RTHandle resource.\n{arg}\n");
		}
		m_MaxWidths = width;
		m_MaxHeights = height;
	}

	public void Release(KWS_RTHandle rth)
	{
		rth?.Release();
	}

	internal void Remove(KWS_RTHandle rth)
	{
		m_AutoSizedRTs.Remove(rth);
	}

	public void ResetReferenceSize(int width, int height)
	{
		m_MaxWidths = width;
		m_MaxHeights = height;
		SetReferenceSize(width, height, reset: true);
	}

	public void SetReferenceSize(int width, int height)
	{
		SetReferenceSize(width, height, reset: false);
	}

	public void SetReferenceSize(int width, int height, bool reset)
	{
		m_RTHandleProperties.previousViewportSize = m_RTHandleProperties.currentViewportSize;
		m_RTHandleProperties.previousRenderTargetSize = m_RTHandleProperties.currentRenderTargetSize;
		Vector2 vector = new Vector2(GetMaxWidth(), GetMaxHeight());
		width = Mathf.Max(width, 1);
		height = Mathf.Max(height, 1);
		bool flag = width > GetMaxWidth() || height > GetMaxHeight() || reset;
		if (flag)
		{
			Resize(width, height, flag);
		}
		m_RTHandleProperties.currentViewportSize = new Vector2Int(width, height);
		m_RTHandleProperties.currentRenderTargetSize = new Vector2Int(GetMaxWidth(), GetMaxHeight());
		if (m_RTHandleProperties.previousViewportSize.x == 0)
		{
			m_RTHandleProperties.previousViewportSize = m_RTHandleProperties.currentViewportSize;
			m_RTHandleProperties.previousRenderTargetSize = m_RTHandleProperties.currentRenderTargetSize;
			vector = new Vector2(GetMaxWidth(), GetMaxHeight());
		}
		Vector2 vector2 = CalculateRatioAgainstMaxSize(in m_RTHandleProperties.currentViewportSize);
		Vector2 vector3 = m_RTHandleProperties.previousViewportSize / vector;
		m_RTHandleProperties.rtHandleScale = new Vector4(vector2.x, vector2.y, vector3.x, vector3.y);
	}

	internal Vector2 CalculateRatioAgainstMaxSize(in Vector2Int viewportSize)
	{
		Vector2 vector = new Vector2(GetMaxWidth(), GetMaxHeight());
		return new Vector2((float)viewportSize.x / vector.x, (float)viewportSize.y / vector.y);
	}

	internal void SwitchResizeMode(KWS_RTHandle rth, ResizeMode mode)
	{
		if (!rth.useScaling)
		{
			return;
		}
		switch (mode)
		{
		case ResizeMode.OnDemand:
			m_AutoSizedRTs.Remove(rth);
			m_ResizeOnDemandRTs.Add(rth);
			break;
		case ResizeMode.Auto:
			if (m_ResizeOnDemandRTs.Contains(rth))
			{
				DemandResize(rth);
			}
			m_ResizeOnDemandRTs.Remove(rth);
			m_AutoSizedRTs.Add(rth);
			break;
		}
	}

	private void DemandResize(KWS_RTHandle rth)
	{
		RenderTexture rT = rth.m_RT;
		rth.referenceSize = new Vector2Int(m_MaxWidths, m_MaxHeights);
		Vector2Int scaledSize = rth.GetScaledSize(rth.referenceSize);
		scaledSize = Vector2Int.Max(Vector2Int.one, scaledSize);
		if (rT.width != scaledSize.x || rT.height != scaledSize.y)
		{
			rT.Release();
			rT.width = scaledSize.x;
			rT.height = scaledSize.y;
			rT.name = KWS_SPR_CoreUtils.GetRenderTargetAutoName(rT.width, rT.height, rT.volumeDepth, GraphicsFormatUtility.GetGraphicsFormat(rT.format, isSRGB: false), rT.dimension, rth.m_Name, rT.useMipMap, rth.m_EnableMSAA, (MSAASamples)rT.antiAliasing, rT.useDynamicScale);
			rT.Create();
		}
	}

	public int GetMaxWidth()
	{
		return m_MaxWidths;
	}

	public int GetMaxHeight()
	{
		return m_MaxHeights;
	}

	private void Dispose(bool disposing)
	{
		if (disposing)
		{
			Array.Resize(ref m_AutoSizedRTsArray, m_AutoSizedRTs.Count);
			m_AutoSizedRTs.CopyTo(m_AutoSizedRTsArray);
			int i = 0;
			for (int num = m_AutoSizedRTsArray.Length; i < num; i++)
			{
				KWS_RTHandle rth = m_AutoSizedRTsArray[i];
				Release(rth);
			}
			m_AutoSizedRTs.Clear();
			Array.Resize(ref m_AutoSizedRTsArray, m_ResizeOnDemandRTs.Count);
			m_ResizeOnDemandRTs.CopyTo(m_AutoSizedRTsArray);
			int j = 0;
			for (int num2 = m_AutoSizedRTsArray.Length; j < num2; j++)
			{
				KWS_RTHandle rth2 = m_AutoSizedRTsArray[j];
				Release(rth2);
			}
			m_ResizeOnDemandRTs.Clear();
			m_AutoSizedRTsArray = null;
		}
	}

	private void Resize(int width, int height, bool sizeChanged)
	{
		m_MaxWidths = Math.Max(width, m_MaxWidths);
		m_MaxHeights = Math.Max(height, m_MaxHeights);
		Vector2Int vector2Int = new Vector2Int(m_MaxWidths, m_MaxHeights);
		Array.Resize(ref m_AutoSizedRTsArray, m_AutoSizedRTs.Count);
		m_AutoSizedRTs.CopyTo(m_AutoSizedRTsArray);
		int i = 0;
		for (int num = m_AutoSizedRTsArray.Length; i < num; i++)
		{
			KWS_RTHandle kWS_RTHandle = m_AutoSizedRTsArray[i];
			kWS_RTHandle.referenceSize = vector2Int;
			RenderTexture rT = kWS_RTHandle.m_RT;
			rT.Release();
			Vector2Int scaledSize = kWS_RTHandle.GetScaledSize(vector2Int);
			rT.width = Mathf.Max(scaledSize.x, 1);
			rT.height = Mathf.Max(scaledSize.y, 1);
			GraphicsFormat graphicsFormat = rT.graphicsFormat;
			rT.name = KWS_SPR_CoreUtils.GetRenderTargetAutoName(rT.width, rT.height, rT.volumeDepth, graphicsFormat, rT.dimension, kWS_RTHandle.m_Name, rT.useMipMap, kWS_RTHandle.m_EnableMSAA, (MSAASamples)rT.antiAliasing, rT.useDynamicScale);
			rT.Create();
		}
	}

	public KWS_RTHandle Alloc(int width, int height, int slices = 1, DepthBits depthBufferBits = DepthBits.None, bool useDepthOnlyFormat = false, GraphicsFormat colorFormat = GraphicsFormat.R8G8B8A8_SRGB, FilterMode filterMode = FilterMode.Point, TextureWrapMode wrapMode = TextureWrapMode.Repeat, TextureDimension dimension = TextureDimension.Tex2D, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, int mipMapCount = 0, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, MSAASamples msaaSamples = MSAASamples.None, bool bindTextureMS = false, bool useDynamicScale = false, RenderTextureMemoryless memoryless = RenderTextureMemoryless.None, string name = "")
	{
		bool flag = msaaSamples != MSAASamples.None;
		if (!flag && bindTextureMS)
		{
			Debug.LogWarning("RTHandle allocated without MSAA but with bindMS set to true, forcing bindMS to false.");
			bindTextureMS = false;
		}
		RenderTexture renderTexture;
		if (isShadowMap || useDepthOnlyFormat)
		{
			RenderTextureFormat format = ((!isShadowMap) ? RenderTextureFormat.Depth : RenderTextureFormat.Shadowmap);
			renderTexture = new RenderTexture(width, height, (int)depthBufferBits, format, RenderTextureReadWrite.Linear)
			{
				hideFlags = HideFlags.HideAndDontSave,
				volumeDepth = slices,
				filterMode = filterMode,
				wrapMode = wrapMode,
				dimension = dimension,
				enableRandomWrite = enableRandomWrite,
				useMipMap = useMipMap,
				autoGenerateMips = autoGenerateMips,
				anisoLevel = anisoLevel,
				mipMapBias = mipMapBias,
				antiAliasing = (int)msaaSamples,
				bindTextureMS = bindTextureMS,
				useDynamicScale = false,
				memorylessMode = memoryless,
				name = KWS_SPR_CoreUtils.GetRenderTargetAutoName(width, height, slices, format, name, useMipMap, flag, msaaSamples)
			};
		}
		else
		{
			renderTexture = new RenderTexture(width, height, (int)depthBufferBits, colorFormat, mipMapCount)
			{
				hideFlags = HideFlags.HideAndDontSave,
				volumeDepth = slices,
				filterMode = filterMode,
				wrapMode = wrapMode,
				dimension = dimension,
				enableRandomWrite = enableRandomWrite,
				useMipMap = useMipMap,
				autoGenerateMips = autoGenerateMips,
				anisoLevel = anisoLevel,
				mipMapBias = mipMapBias,
				antiAliasing = (int)msaaSamples,
				bindTextureMS = bindTextureMS,
				useDynamicScale = false,
				memorylessMode = memoryless,
				name = KWS_SPR_CoreUtils.GetRenderTargetAutoName(width, height, slices, colorFormat, dimension, name, useMipMap, flag, msaaSamples, useDynamicScale)
			};
		}
		renderTexture.Create();
		KWS_RTHandle kWS_RTHandle = new KWS_RTHandle(this);
		kWS_RTHandle.SetRenderTexture(renderTexture);
		kWS_RTHandle.useScaling = false;
		kWS_RTHandle.m_EnableRandomWrite = enableRandomWrite;
		kWS_RTHandle.m_EnableMSAA = flag;
		kWS_RTHandle.m_EnableHWDynamicScale = useDynamicScale;
		kWS_RTHandle.m_Name = name;
		kWS_RTHandle.referenceSize = new Vector2Int(width, height);
		return kWS_RTHandle;
	}

	public KWS_RTHandle Alloc(Vector2 scaleFactor, int slices = 1, DepthBits depthBufferBits = DepthBits.None, bool useDepthOnlyFormat = false, GraphicsFormat colorFormat = GraphicsFormat.R8G8B8A8_SRGB, FilterMode filterMode = FilterMode.Point, TextureWrapMode wrapMode = TextureWrapMode.Repeat, TextureDimension dimension = TextureDimension.Tex2D, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, int mipMapCount = 0, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, MSAASamples msaaSamples = MSAASamples.None, bool bindTextureMS = false, bool useDynamicScale = false, RenderTextureMemoryless memoryless = RenderTextureMemoryless.None, string name = "")
	{
		int num = Mathf.Max(Mathf.RoundToInt(scaleFactor.x * (float)GetMaxWidth()), 1);
		int num2 = Mathf.Max(Mathf.RoundToInt(scaleFactor.y * (float)GetMaxHeight()), 1);
		KWS_RTHandle kWS_RTHandle = AllocAutoSizedRenderTexture(num, num2, slices, depthBufferBits, useDepthOnlyFormat, colorFormat, filterMode, wrapMode, dimension, enableRandomWrite, useMipMap, autoGenerateMips, mipMapCount, isShadowMap, anisoLevel, mipMapBias, msaaSamples, bindTextureMS, useDynamicScale, memoryless, name);
		kWS_RTHandle.referenceSize = new Vector2Int(num, num2);
		kWS_RTHandle.scaleFactor = scaleFactor;
		return kWS_RTHandle;
	}

	public KWS_RTHandle Alloc(ScaleFunc scaleFunc, int slices = 1, DepthBits depthBufferBits = DepthBits.None, bool useDepthOnlyFormat = false, GraphicsFormat colorFormat = GraphicsFormat.R8G8B8A8_SRGB, FilterMode filterMode = FilterMode.Point, TextureWrapMode wrapMode = TextureWrapMode.Repeat, TextureDimension dimension = TextureDimension.Tex2D, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, int mipMapCount = 0, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0f, MSAASamples msaaSamples = MSAASamples.None, bool bindTextureMS = false, bool useDynamicScale = false, RenderTextureMemoryless memoryless = RenderTextureMemoryless.None, string name = "")
	{
		Vector2Int vector2Int = scaleFunc(new Vector2Int(GetMaxWidth(), GetMaxHeight()));
		int num = Mathf.Max(vector2Int.x, 1);
		int num2 = Mathf.Max(vector2Int.y, 1);
		KWS_RTHandle kWS_RTHandle = AllocAutoSizedRenderTexture(num, num2, slices, depthBufferBits, useDepthOnlyFormat, colorFormat, filterMode, wrapMode, dimension, enableRandomWrite, useMipMap, autoGenerateMips, mipMapCount, isShadowMap, anisoLevel, mipMapBias, msaaSamples, bindTextureMS, useDynamicScale, memoryless, name);
		kWS_RTHandle.referenceSize = new Vector2Int(num, num2);
		kWS_RTHandle.scaleFunc = scaleFunc;
		return kWS_RTHandle;
	}

	private KWS_RTHandle AllocAutoSizedRenderTexture(int width, int height, int slices, DepthBits depthBufferBits, bool useDepthOnlyFormat, GraphicsFormat colorFormat, FilterMode filterMode, TextureWrapMode wrapMode, TextureDimension dimension, bool enableRandomWrite, bool useMipMap, bool autoGenerateMips, int mipMapCount, bool isShadowMap, int anisoLevel, float mipMapBias, MSAASamples msaaSamples, bool bindTextureMS, bool useDynamicScale, RenderTextureMemoryless memoryless, string name)
	{
		bool flag = msaaSamples != MSAASamples.None;
		if (!flag && bindTextureMS)
		{
			Debug.LogWarning("RTHandle allocated without MSAA but with bindMS set to true, forcing bindMS to false.");
			bindTextureMS = false;
		}
		if (flag && enableRandomWrite)
		{
			Debug.LogWarning("RTHandle that is MSAA-enabled cannot allocate MSAA RT with 'enableRandomWrite = true'.");
			enableRandomWrite = false;
		}
		RenderTexture renderTexture;
		if (isShadowMap || useDepthOnlyFormat)
		{
			RenderTextureFormat format = ((!isShadowMap) ? RenderTextureFormat.Depth : RenderTextureFormat.Shadowmap);
			renderTexture = new RenderTexture(width, height, (int)depthBufferBits, format, RenderTextureReadWrite.Linear)
			{
				hideFlags = HideFlags.HideAndDontSave,
				volumeDepth = slices,
				filterMode = filterMode,
				wrapMode = wrapMode,
				dimension = dimension,
				enableRandomWrite = enableRandomWrite,
				useMipMap = useMipMap,
				autoGenerateMips = autoGenerateMips,
				anisoLevel = anisoLevel,
				mipMapBias = mipMapBias,
				antiAliasing = (int)msaaSamples,
				bindTextureMS = bindTextureMS,
				useDynamicScale = false,
				memorylessMode = memoryless,
				name = KWS_SPR_CoreUtils.GetRenderTargetAutoName(width, height, slices, colorFormat, dimension, name, useMipMap, flag, msaaSamples, useDynamicScale)
			};
		}
		else
		{
			renderTexture = new RenderTexture(width, height, (int)depthBufferBits, colorFormat, mipMapCount)
			{
				hideFlags = HideFlags.HideAndDontSave,
				volumeDepth = slices,
				filterMode = filterMode,
				wrapMode = wrapMode,
				dimension = dimension,
				enableRandomWrite = enableRandomWrite,
				useMipMap = useMipMap,
				autoGenerateMips = autoGenerateMips,
				anisoLevel = anisoLevel,
				mipMapBias = mipMapBias,
				antiAliasing = (int)msaaSamples,
				bindTextureMS = bindTextureMS,
				useDynamicScale = false,
				memorylessMode = memoryless,
				name = KWS_SPR_CoreUtils.GetRenderTargetAutoName(width, height, slices, colorFormat, dimension, name, useMipMap, flag, msaaSamples, useDynamicScale)
			};
		}
		renderTexture.Create();
		KWS_RTHandle kWS_RTHandle = new KWS_RTHandle(this);
		kWS_RTHandle.SetRenderTexture(renderTexture);
		kWS_RTHandle.m_EnableMSAA = flag;
		kWS_RTHandle.m_EnableRandomWrite = enableRandomWrite;
		kWS_RTHandle.useScaling = true;
		kWS_RTHandle.m_EnableHWDynamicScale = useDynamicScale;
		kWS_RTHandle.m_Name = name;
		m_AutoSizedRTs.Add(kWS_RTHandle);
		return kWS_RTHandle;
	}

	public KWS_RTHandle Alloc(RenderTexture texture)
	{
		KWS_RTHandle kWS_RTHandle = new KWS_RTHandle(this);
		kWS_RTHandle.SetRenderTexture(texture);
		kWS_RTHandle.m_EnableMSAA = false;
		kWS_RTHandle.m_EnableRandomWrite = false;
		kWS_RTHandle.useScaling = false;
		kWS_RTHandle.m_EnableHWDynamicScale = false;
		kWS_RTHandle.m_Name = texture.name;
		return kWS_RTHandle;
	}

	public KWS_RTHandle Alloc(Texture texture)
	{
		KWS_RTHandle kWS_RTHandle = new KWS_RTHandle(this);
		kWS_RTHandle.SetTexture(texture);
		kWS_RTHandle.m_EnableMSAA = false;
		kWS_RTHandle.m_EnableRandomWrite = false;
		kWS_RTHandle.useScaling = false;
		kWS_RTHandle.m_EnableHWDynamicScale = false;
		kWS_RTHandle.m_Name = texture.name;
		return kWS_RTHandle;
	}

	public KWS_RTHandle Alloc(RenderTargetIdentifier texture)
	{
		return Alloc(texture, "");
	}

	public KWS_RTHandle Alloc(RenderTargetIdentifier texture, string name)
	{
		KWS_RTHandle kWS_RTHandle = new KWS_RTHandle(this);
		kWS_RTHandle.SetTexture(texture);
		kWS_RTHandle.m_EnableMSAA = false;
		kWS_RTHandle.m_EnableRandomWrite = false;
		kWS_RTHandle.useScaling = false;
		kWS_RTHandle.m_EnableHWDynamicScale = false;
		kWS_RTHandle.m_Name = name;
		return kWS_RTHandle;
	}

	private static KWS_RTHandle Alloc(KWS_RTHandle tex)
	{
		Debug.LogError("Allocation a RTHandle from another one is forbidden.");
		return null;
	}

	internal string DumpRTInfo()
	{
		string text = "";
		Array.Resize(ref m_AutoSizedRTsArray, m_AutoSizedRTs.Count);
		m_AutoSizedRTs.CopyTo(m_AutoSizedRTsArray);
		int i = 0;
		for (int num = m_AutoSizedRTsArray.Length; i < num; i++)
		{
			RenderTexture rt = m_AutoSizedRTsArray[i].rt;
			text = $"{text}\nRT ({i})\t Format: {rt.format} W: {rt.width} H {rt.height}\n";
		}
		return text;
	}
}
