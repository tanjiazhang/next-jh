using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace KWS;

public class KW_PyramidBlur
{
	public class BufferSize
	{
		public int Width;

		public int Height;
	}

	private string BlurShaderName = "Hidden/KriptoFX/KWS/BlurGaussian";

	private const int kMaxIterations = 8;

	public Material blurMaterial;

	private KWS_CoreUtils.TemporaryRenderTexture[] tempBuffers1 = new KWS_CoreUtils.TemporaryRenderTexture[8];

	private KWS_CoreUtils.TemporaryRenderTexture[] tempBuffers2 = new KWS_CoreUtils.TemporaryRenderTexture[8];

	private readonly int _BlurRTHandleScale = Shader.PropertyToID("_BlurRTHandleScale");

	private readonly int _SourceRT = Shader.PropertyToID("_SourceRT");

	private readonly int _SampleScale = Shader.PropertyToID("_SampleScale");

	public void Release()
	{
		KW_Extensions.SafeDestroy(blurMaterial);
	}

	public void ComputeBlurPyramid(float blurRadius, KWS_CoreUtils.TemporaryRenderTexture source, KWS_CoreUtils.TemporaryRenderTexture target, CommandBuffer cmd)
	{
		if (blurMaterial == null)
		{
			blurMaterial = KWS_CoreUtils.CreateMaterial(BlurShaderName);
		}
		GraphicsFormat graphicsFormat = source.descriptor.graphicsFormat;
		KWS_CoreUtils.TemporaryRenderTexture temporaryRenderTexture = null;
		float num = Mathf.Log(Mathf.Max(target.descriptor.width, target.descriptor.height), 2f) + blurRadius - 8f;
		int num2 = (int)num;
		int num3 = Mathf.Clamp(num2, 1, 8);
		blurMaterial.SetFloat("_SampleScale", 0.5f + num - (float)num2);
		cmd.SetGlobalVector("_BlurRTHandleScale", Vector4.one);
		int num4 = target.descriptor.width;
		int num5 = target.descriptor.height;
		for (int i = 0; i < num3; i++)
		{
			if (tempBuffers1[i] == null)
			{
				tempBuffers1[i] = new KWS_CoreUtils.TemporaryRenderTexture();
			}
			tempBuffers1[i].Alloc("_blurPassDown", num4, num5, 0, graphicsFormat);
			KWS_CoreUtils.TemporaryRenderTexture temporaryRenderTexture2 = ((num3 == 1) ? target : tempBuffers1[i]);
			cmd.Blit((i == 0) ? source.rt : temporaryRenderTexture.rt, temporaryRenderTexture2.rt, blurMaterial, 0);
			num4 /= 2;
			num5 /= 2;
			temporaryRenderTexture = tempBuffers1[i];
		}
		for (int num6 = num3 - 2; num6 >= 0; num6--)
		{
			if (tempBuffers2[num6] == null)
			{
				tempBuffers2[num6] = new KWS_CoreUtils.TemporaryRenderTexture();
			}
			tempBuffers2[num6].Alloc("_blurPassUp", tempBuffers1[num6].rt.width, tempBuffers1[num6].rt.height, 0, graphicsFormat);
			cmd.Blit(temporaryRenderTexture.rt, (num6 == 0) ? target.rt : tempBuffers2[num6].rt, blurMaterial, 1);
			temporaryRenderTexture = tempBuffers2[num6];
		}
		KWS_CoreUtils.TemporaryRenderTexture[] array = tempBuffers1;
		for (int j = 0; j < array.Length; j++)
		{
			array[j]?.Release();
		}
		array = tempBuffers2;
		for (int j = 0; j < array.Length; j++)
		{
			array[j]?.Release();
		}
	}

	public void ComputeBlurPyramid(float blurRadius, KWS_RTHandle source, KWS_RTHandle target, CommandBuffer cmd)
	{
		RenderTexture[] array = new RenderTexture[8];
		RenderTexture[] array2 = new RenderTexture[8];
		if (blurMaterial == null)
		{
			blurMaterial = KWS_CoreUtils.CreateMaterial(BlurShaderName);
		}
		RenderTexture rt = target.rt;
		RenderTexture renderTexture = null;
		_ = source.rt.width;
		_ = source.rt.height;
		_ = target.rt.width;
		_ = target.rt.height;
		Vector2Int scaledSize = source.GetScaledSize(source.rtHandleProperties.currentViewportSize);
		float num = Mathf.Log(Mathf.Max(scaledSize.x, scaledSize.y), 2f) + blurRadius - 8f;
		int num2 = (int)num;
		int num3 = Mathf.Clamp(num2, 2, 8);
		cmd.SetGlobalFloat(_SampleScale, 0.5f + num - (float)num2);
		int num4 = scaledSize.x;
		int num5 = scaledSize.y;
		for (int i = 0; i < num3; i++)
		{
			array[i] = RenderTexture.GetTemporary(num4, num5, rt.depth, rt.format);
			RenderTexture renderTexture2 = ((num3 == 1) ? ((RenderTexture)target) : array[i]);
			Vector4 sourceRTHandleScale = ((i == 0) ? source.rtHandleProperties.rtHandleScale : Vector4.one);
			cmd.BlitTriangle((i == 0) ? source.rt : renderTexture, sourceRTHandleScale, renderTexture2, blurMaterial);
			num4 /= 2;
			num5 /= 2;
			renderTexture = array[i];
		}
		for (int num6 = num3 - 2; num6 >= 0; num6--)
		{
			array2[num6] = RenderTexture.GetTemporary(array[num6].width, array[num6].height, 0, rt.format);
			if (num6 != 0)
			{
				cmd.BlitTriangle(renderTexture, array2[num6], blurMaterial, 1);
				renderTexture = array2[num6];
			}
			else
			{
				cmd.BlitTriangleRTHandle(renderTexture, Vector4.one, target, blurMaterial, ClearFlag.None, Color.clear, 1);
			}
		}
		RenderTexture[] array3 = array;
		foreach (RenderTexture renderTexture3 in array3)
		{
			if (renderTexture3 != null)
			{
				RenderTexture.ReleaseTemporary(renderTexture3);
			}
		}
		array3 = array2;
		foreach (RenderTexture renderTexture4 in array3)
		{
			if (renderTexture4 != null)
			{
				RenderTexture.ReleaseTemporary(renderTexture4);
			}
		}
	}
}
