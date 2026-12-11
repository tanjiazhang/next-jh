using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace KWS;

public static class KWS_CoreUtils
{
	public class TemporaryRenderTexture
	{
		public RenderTextureDescriptor descriptor;

		public RenderTexture rt;

		private string _name;

		public bool isInitialized;

		public TemporaryRenderTexture()
		{
		}

		public TemporaryRenderTexture(string name, TemporaryRenderTexture source)
		{
			descriptor = source.descriptor;
			rt = RenderTexture.GetTemporary(descriptor);
			rt.name = name;
			_name = name;
			if (!rt.IsCreated())
			{
				rt.Create();
			}
			isInitialized = true;
		}

		public void Alloc(string name, int width, int height, int depth, GraphicsFormat format)
		{
			if (rt == null)
			{
				descriptor = new RenderTextureDescriptor(width, height, format, depth);
				descriptor.sRGB = false;
				descriptor.useMipMap = false;
				descriptor.autoGenerateMips = false;
				rt = RenderTexture.GetTemporary(descriptor);
				rt.name = name;
				_name = name;
				if (!rt.IsCreated())
				{
					rt.Create();
				}
				isInitialized = true;
			}
			else if (rt.width != width || rt.height != height || !isInitialized || _name != name)
			{
				if (isInitialized)
				{
					Release();
				}
				descriptor.width = width;
				descriptor.height = height;
				rt = RenderTexture.GetTemporary(descriptor);
				rt.name = name;
				_name = name;
				if (!rt.IsCreated())
				{
					rt.Create();
				}
				isInitialized = true;
			}
		}

		public void Alloc(string name, int width, int height, int depth, GraphicsFormat format, bool useMipMap, bool useRandomWrite = false, TextureDimension dimension = TextureDimension.Tex2D, bool autoGenerateMips = false, int mipMapCount = 0, int msaaSamples = 1, VRTextureUsage vrUsage = VRTextureUsage.None, FilterMode filterMode = FilterMode.Bilinear, ShadowSamplingMode shadowSamplingMode = ShadowSamplingMode.None)
		{
			if (rt == null)
			{
				descriptor = new RenderTextureDescriptor(width, height, format, depth);
				descriptor.sRGB = false;
				descriptor.enableRandomWrite = useRandomWrite;
				descriptor.dimension = dimension;
				descriptor.useMipMap = useMipMap;
				descriptor.autoGenerateMips = autoGenerateMips;
				descriptor.shadowSamplingMode = shadowSamplingMode;
				descriptor.mipCount = mipMapCount;
				descriptor.msaaSamples = msaaSamples;
				descriptor.vrUsage = vrUsage;
				rt = RenderTexture.GetTemporary(descriptor);
				rt.name = name;
				_name = name;
				if (!rt.IsCreated())
				{
					rt.Create();
				}
				isInitialized = true;
			}
			else if (rt.width != width || rt.height != height || rt.dimension != dimension || rt.useMipMap != useMipMap || !isInitialized || _name != name)
			{
				if (isInitialized)
				{
					Release();
				}
				descriptor.width = width;
				descriptor.height = height;
				descriptor.dimension = dimension;
				descriptor.useMipMap = useMipMap;
				rt = RenderTexture.GetTemporary(descriptor);
				rt.name = name;
				_name = name;
				if (!rt.IsCreated())
				{
					rt.Create();
				}
				isInitialized = true;
			}
		}

		public void Alloc(string name, int width, int height, int depth, GraphicsFormat format, ClearFlag clearFlag, Color clearColor, bool useRandomWrite = false, TextureDimension dimension = TextureDimension.Tex2D, bool useMipMap = false, bool autoGenerateMips = false, int mipMapCount = 0, int msaaSamples = 1, VRTextureUsage vrUsage = VRTextureUsage.None, FilterMode filterMode = FilterMode.Bilinear, ShadowSamplingMode shadowSamplingMode = ShadowSamplingMode.None)
		{
			if (rt == null)
			{
				descriptor = new RenderTextureDescriptor(width, height, format, depth);
				descriptor.sRGB = false;
				descriptor.enableRandomWrite = useRandomWrite;
				descriptor.dimension = dimension;
				descriptor.useMipMap = useMipMap;
				descriptor.autoGenerateMips = autoGenerateMips;
				descriptor.shadowSamplingMode = shadowSamplingMode;
				descriptor.mipCount = mipMapCount;
				descriptor.msaaSamples = msaaSamples;
				descriptor.vrUsage = vrUsage;
				rt = RenderTexture.GetTemporary(descriptor);
				rt.name = name;
				_name = name;
				if (!rt.IsCreated())
				{
					rt.Create();
				}
				ClearRenderTexture(rt, clearFlag, clearColor);
				isInitialized = true;
			}
			else if (rt.width != width || rt.height != height || rt.dimension != dimension || rt.useMipMap != useMipMap || !isInitialized || _name != name)
			{
				if (isInitialized)
				{
					Release();
				}
				descriptor.width = width;
				descriptor.height = height;
				descriptor.dimension = dimension;
				descriptor.useMipMap = useMipMap;
				rt = RenderTexture.GetTemporary(descriptor);
				rt.name = name;
				_name = name;
				if (!rt.IsCreated())
				{
					rt.Create();
				}
				ClearRenderTexture(rt, clearFlag, clearColor);
				isInitialized = true;
			}
		}

		public void AllocDepth(string name, int width, int height, TextureDimension dimension = TextureDimension.Tex2D, ShadowSamplingMode shadowSamplingMode = ShadowSamplingMode.None)
		{
			if (rt == null)
			{
				descriptor = new RenderTextureDescriptor(width, height, SystemInfo.GetGraphicsFormat(DefaultFormat.LDR), SystemInfo.GetGraphicsFormat(DefaultFormat.DepthStencil));
				descriptor.dimension = dimension;
				descriptor.shadowSamplingMode = shadowSamplingMode;
				rt = RenderTexture.GetTemporary(descriptor);
				rt.name = name;
				_name = name;
				if (!rt.IsCreated())
				{
					rt.Create();
				}
				isInitialized = true;
			}
			else if (rt.width != width || rt.height != height || rt.dimension != dimension || !isInitialized || _name != name)
			{
				if (isInitialized)
				{
					Release();
				}
				descriptor.width = width;
				descriptor.height = height;
				descriptor.dimension = dimension;
				rt = RenderTexture.GetTemporary(descriptor);
				rt.name = name;
				_name = name;
				isInitialized = true;
				if (!rt.IsCreated())
				{
					rt.Create();
				}
			}
		}

		public static implicit operator RenderTexture(TemporaryRenderTexture temporaryRT)
		{
			return temporaryRT?.rt;
		}

		public static implicit operator RenderTargetIdentifier(TemporaryRenderTexture temporaryRT)
		{
			return temporaryRT?.rt;
		}

		public void Release(bool unlink = false)
		{
			if (rt != null)
			{
				RenderTexture.ReleaseTemporary(rt);
				isInitialized = false;
				if (unlink)
				{
					rt = null;
				}
			}
		}
	}

	public static string ShaderPrefixStandard = "standard";

	public static string ShaderPrefixURP = "URP";

	public static string ShaderPrefixHDRP = "HDRP";

	public static string FolderStandard = "Standard";

	public static string FolderURP = "URP";

	public static string FolderHDRP = "HDRP";

	private static int _sourceRT_id = Shader.PropertyToID("_SourceRT");

	private static int _sourceRTHandleScale_id = Shader.PropertyToID("_SourceRTHandleScale");

	private const int MaxHeight = 1080;

	public static string GetShaderNameForPipeline(string shaderName)
	{
		return $"{shaderName}_{ShaderPrefixHDRP}";
	}

	public static string GetPlatformSpecificFolder()
	{
		return FolderHDRP;
	}

	public static GraphicsFormat GetGraphicsFormatHDR()
	{
		if (SystemInfo.IsFormatSupported(GraphicsFormat.B10G11R11_UFloatPack32, FormatUsage.Render))
		{
			return GraphicsFormat.B10G11R11_UFloatPack32;
		}
		return GraphicsFormat.R16G16B16A16_SFloat;
	}

	public static void ConcatAndSetKeywords(string key1, bool value1, string key2, bool value2, string key3, bool value3, string key1_key2_key3)
	{
		if (!value1)
		{
			SetKeyword(key1, state: false);
			SetKeyword(key2, state: false);
			SetKeyword(key3, state: false);
			SetKeyword(key1_key2_key3, state: false);
		}
		else if (!value2 && !value3)
		{
			SetKeyword(key1, state: true);
			SetKeyword(key2, state: false);
			SetKeyword(key3, state: false);
			SetKeyword(key1_key2_key3, state: false);
		}
		else if (value2 && !value3)
		{
			SetKeyword(key1, state: false);
			SetKeyword(key2, state: true);
			SetKeyword(key3, state: false);
			SetKeyword(key1_key2_key3, state: false);
		}
		else if (!value2 && value3)
		{
			SetKeyword(key1, state: false);
			SetKeyword(key2, state: false);
			SetKeyword(key3, state: true);
			SetKeyword(key1_key2_key3, state: false);
		}
		else
		{
			SetKeyword(key1, state: false);
			SetKeyword(key2, state: false);
			SetKeyword(key3, state: false);
			SetKeyword(key1_key2_key3, state: true);
		}
	}

	public static void SetKeyword(string keyword, bool state)
	{
		if (state)
		{
			Shader.EnableKeyword(keyword);
		}
		else
		{
			Shader.DisableKeyword(keyword);
		}
	}

	public static void SetKeyword(this Material mat, string keyword, bool state)
	{
		if (state)
		{
			mat.EnableKeyword(keyword);
		}
		else
		{
			mat.DisableKeyword(keyword);
		}
	}

	public static void SetKeyword(this CommandBuffer buffer, string keyword, bool state)
	{
		if (state)
		{
			buffer.EnableShaderKeyword(keyword);
		}
		else
		{
			buffer.DisableShaderKeyword(keyword);
		}
	}

	public static void SetFloats(this WaterBody waterInstance, params (int key, float value)[] waterParams)
	{
		waterInstance.SetFloats(null, waterParams);
	}

	public static void SetFloats(this List<Material> waterMaterials, params (int key, float value)[] waterParams)
	{
		for (int i = 0; i < waterMaterials.Count; i++)
		{
			if (!(waterMaterials[i] == null))
			{
				for (int j = 0; j < waterParams.Length; j++)
				{
					(int, float) tuple = waterParams[j];
					waterMaterials[i].SetFloat(tuple.Item1, tuple.Item2);
				}
			}
		}
	}

	public static void SetFloats(this WaterBody waterInstance, CommandBuffer cmd, params (int key, float value)[] waterParams)
	{
		if (WaterSystem.ActiveWaterInstances.Count > 1)
		{
			waterInstance.GetWaterRenderingMaterials().SetFloats(waterParams);
		}
		else if (cmd != null)
		{
			for (int i = 0; i < waterParams.Length; i++)
			{
				(int, float) tuple = waterParams[i];
				cmd.SetGlobalFloat(tuple.Item1, tuple.Item2);
			}
		}
		else
		{
			for (int j = 0; j < waterParams.Length; j++)
			{
				(int, float) tuple2 = waterParams[j];
				Shader.SetGlobalFloat(tuple2.Item1, tuple2.Item2);
			}
		}
	}

	public static void SetVectors(this WaterBody waterInstance, params (int key, Vector4 value)[] waterParams)
	{
		waterInstance.SetVectors(null, waterParams);
	}

	public static void SetVectors(this List<Material> waterMaterials, params (int key, Vector4 value)[] waterParams)
	{
		for (int i = 0; i < waterMaterials.Count; i++)
		{
			if (!(waterMaterials[i] == null))
			{
				for (int j = 0; j < waterParams.Length; j++)
				{
					(int, Vector4) tuple = waterParams[j];
					waterMaterials[i].SetVector(tuple.Item1, tuple.Item2);
				}
			}
		}
	}

	public static void SetVectors(this WaterBody waterInstance, CommandBuffer cmd, params (int key, Vector4 value)[] waterParams)
	{
		if (WaterSystem.ActiveWaterInstances.Count > 1)
		{
			waterInstance.GetWaterRenderingMaterials().SetVectors(waterParams);
		}
		else if (cmd != null)
		{
			for (int i = 0; i < waterParams.Length; i++)
			{
				(int, Vector4) tuple = waterParams[i];
				cmd.SetGlobalVector(tuple.Item1, tuple.Item2);
			}
		}
		else
		{
			for (int j = 0; j < waterParams.Length; j++)
			{
				(int, Vector4) tuple2 = waterParams[j];
				Shader.SetGlobalVector(tuple2.Item1, tuple2.Item2);
			}
		}
	}

	public static void SetTextures(this WaterBody waterInstance, params (int key, Texture value)[] waterParams)
	{
		waterInstance.SetTextures(null, waterParams);
	}

	public static void SetTextures(this WaterBody waterInstance, int key, Texture waterParams)
	{
		waterInstance.SetTextures(null, key, waterParams);
	}

	public static void SetTextures(this List<Material> waterMaterials, params (int key, Texture value)[] waterParams)
	{
		for (int i = 0; i < waterMaterials.Count; i++)
		{
			if (!(waterMaterials[i] == null))
			{
				for (int j = 0; j < waterParams.Length; j++)
				{
					(int, Texture) tuple = waterParams[j];
					waterMaterials[i].SetTexture(tuple.Item1, tuple.Item2);
				}
			}
		}
	}

	public static void SetTextures(this List<Material> waterMaterials, int key, Texture waterParams)
	{
		for (int i = 0; i < waterMaterials.Count; i++)
		{
			if (!(waterMaterials[i] == null))
			{
				waterMaterials[i].SetTexture(key, waterParams);
			}
		}
	}

	public static void SetTextures(this WaterBody waterInstance, CommandBuffer cmd, params (int key, Texture value)[] waterParams)
	{
		if (WaterSystem.ActiveWaterInstances.Count > 1)
		{
			waterInstance.GetWaterRenderingMaterials().SetTextures(waterParams);
		}
		else if (cmd != null)
		{
			for (int i = 0; i < waterParams.Length; i++)
			{
				(int, Texture) tuple = waterParams[i];
				cmd.SetGlobalTexture(tuple.Item1, tuple.Item2);
			}
		}
		else
		{
			for (int j = 0; j < waterParams.Length; j++)
			{
				(int, Texture) tuple2 = waterParams[j];
				Shader.SetGlobalTexture(tuple2.Item1, tuple2.Item2);
			}
		}
	}

	public static void SetTextures(this WaterBody waterInstance, CommandBuffer cmd, int key, Texture waterParams)
	{
		if (WaterSystem.ActiveWaterInstances.Count > 1)
		{
			waterInstance.GetWaterRenderingMaterials().SetTextures(key, waterParams);
		}
		else if (cmd != null)
		{
			cmd.SetGlobalTexture(key, waterParams);
		}
		else
		{
			Shader.SetGlobalTexture(key, waterParams);
		}
	}

	public static void SetKeywords(this WaterBody waterInstance, params (string key, bool value)[] waterParams)
	{
		waterInstance.SetKeywords(null, waterParams);
	}

	public static void SetKeywords(this List<Material> waterMaterials, params (string key, bool value)[] waterParams)
	{
		for (int i = 0; i < waterMaterials.Count; i++)
		{
			if (!(waterMaterials[i] == null))
			{
				for (int j = 0; j < waterParams.Length; j++)
				{
					(string, bool) tuple = waterParams[j];
					waterMaterials[i].SetKeyword(tuple.Item1, tuple.Item2);
				}
			}
		}
	}

	public static void SetKeywords(this WaterBody waterInstance, CommandBuffer cmd, params (string key, bool value)[] waterParams)
	{
		if (WaterSystem.ActiveWaterInstances.Count > 1)
		{
			waterInstance.GetWaterRenderingMaterials().SetKeywords(waterParams);
		}
		else if (cmd != null)
		{
			for (int i = 0; i < waterParams.Length; i++)
			{
				(string, bool) tuple = waterParams[i];
				cmd.SetKeyword(tuple.Item1, tuple.Item2);
			}
		}
		else
		{
			for (int j = 0; j < waterParams.Length; j++)
			{
				(string, bool) tuple2 = waterParams[j];
				SetKeyword(tuple2.Item1, tuple2.Item2);
			}
		}
	}

	public static Material CreateMaterial(string shaderName, string prefix)
	{
		return CreateMaterial($"{shaderName}_{prefix}");
	}

	public static Material CreateMaterial(string shaderName)
	{
		Shader shader = Shader.Find(shaderName);
		if (shader == null)
		{
			Debug.LogError("Can't find the shader '" + shaderName + "' in the resources folder. Try to reimport the package.");
		}
		return new Material(shader)
		{
			hideFlags = HideFlags.HideAndDontSave
		};
	}

	public static ComputeBuffer GetOrUpdateBuffer<T>(ref ComputeBuffer buffer, int size) where T : struct
	{
		if (buffer == null)
		{
			buffer = new ComputeBuffer(size, Marshal.SizeOf<T>());
		}
		else if (size > buffer.count)
		{
			buffer.Dispose();
			buffer = new ComputeBuffer(size, Marshal.SizeOf<T>());
		}
		return buffer;
	}

	public static void BlitTriangle(this CommandBuffer cmd, RenderTargetIdentifier dest, Material mat, int pass = 0)
	{
		KWS_SPR_CoreUtils.SetRenderTarget(cmd, dest);
		cmd.DrawProcedural(Matrix4x4.identity, mat, pass, MeshTopology.Triangles, 3);
	}

	public static void BlitTriangle(this CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier dest, Material mat, int pass = 0)
	{
		cmd.SetGlobalTexture(_sourceRT_id, source);
		cmd.BlitTriangle(dest, mat, pass);
	}

	public static void BlitTriangle(this CommandBuffer cmd, RenderTargetIdentifier source, Vector4 sourceRTHandleScale, RenderTargetIdentifier dest, Material mat, int pass = 0)
	{
		cmd.SetGlobalVector(_sourceRTHandleScale_id, sourceRTHandleScale);
		cmd.SetGlobalTexture(_sourceRT_id, source);
		cmd.BlitTriangle(dest, mat, pass);
	}

	public static void SetViewport(this CommandBuffer cmd, KWS_RTHandle target)
	{
		if (target.useScaling)
		{
			Vector2Int scaledSize = target.GetScaledSize(target.rtHandleProperties.currentViewportSize);
			cmd.SetViewport(new Rect(0f, 0f, scaledSize.x, scaledSize.y));
		}
	}

	public static void SetViewportAndClear(this CommandBuffer cmd, KWS_RTHandle target, ClearFlag clearFlag, Color clearColor)
	{
		cmd.SetViewport(target);
		KWS_SPR_CoreUtils.ClearRenderTarget(cmd, clearFlag, clearColor);
	}

	public static void BlitTriangleRTHandle(this CommandBuffer cmd, KWS_RTHandle target, Material mat, ClearFlag clearFlag, Color clearColor, int pass = 0)
	{
		cmd.SetRenderTarget(target);
		cmd.SetViewportAndClear(target, clearFlag, clearColor);
		cmd.DrawProcedural(Matrix4x4.identity, mat, pass, MeshTopology.Triangles, 3);
	}

	public static void BlitTriangleRTHandle(this CommandBuffer cmd, RenderTargetIdentifier source, Vector4 sourceRTHandleScale, KWS_RTHandle target, Material mat, ClearFlag clearFlag, Color clearColor, int pass = 0)
	{
		cmd.SetGlobalVector(_sourceRTHandleScale_id, sourceRTHandleScale);
		cmd.SetGlobalTexture(_sourceRT_id, source);
		cmd.SetRenderTarget(target);
		cmd.SetViewportAndClear(target, clearFlag, clearColor);
		cmd.DrawProcedural(Matrix4x4.identity, mat, pass, MeshTopology.Triangles, 3);
	}

	public static Vector2Int GetScreenSizeLimited()
	{
		int num = Screen.width;
		int num2 = Screen.height;
		if (num2 > 1080)
		{
			num = (int)((float)(1080 * num) / (float)num2);
			num2 = 1080;
		}
		return new Vector2Int(num, num2);
	}

	public static Vector2Int GetCameraScreenSizeLimited(Camera cam)
	{
		int num = cam.scaledPixelWidth;
		int num2 = cam.scaledPixelHeight;
		if (num2 > 1080)
		{
			num = (int)((float)(1080 * num) / (float)num2);
			num2 = 1080;
		}
		return new Vector2Int(num, num2);
	}

	public static void ReleaseTemporaryRenderTextures(bool unlink = false, params TemporaryRenderTexture[] tempTenderTextures)
	{
		for (int i = 0; i < tempTenderTextures.Length; i++)
		{
			if (tempTenderTextures[i] != null)
			{
				tempTenderTextures[i].Release(unlink);
			}
		}
	}

	public static void ReleaseComputeBuffers(params ComputeBuffer[] computeBuffers)
	{
		for (int i = 0; i < computeBuffers.Length; i++)
		{
			if (computeBuffers[i] != null)
			{
				computeBuffers[i].Release();
			}
		}
	}

	public static void ReleaseRenderTextures(params RenderTexture[] renderTextures)
	{
		for (int i = 0; i < renderTextures.Length; i++)
		{
			if (!(renderTextures[i] == null))
			{
				renderTextures[i].Release();
			}
		}
	}

	public static void ClearRenderTexture(RenderTexture rt, ClearFlag clearFlag, Color clearColor)
	{
		RenderTexture active = RenderTexture.active;
		RenderTexture.active = rt;
		GL.Clear((clearFlag & ClearFlag.Depth) != 0, (clearFlag & ClearFlag.Color) != 0, clearColor);
		RenderTexture.active = active;
	}
}
