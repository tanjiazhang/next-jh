using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

internal class FullScreenBlur : CustomPass
{
	public float radius = 8f;

	public int sampleCount = 9;

	public RenderTexture renderTexture;

	private RTHandle halfResTarget;

	private RTHandle extraBuffer;

	protected override void Setup(ScriptableRenderContext renderContext, CommandBuffer cmd)
	{
		halfResTarget = RTHandles.Alloc(Vector2.one * 0.5f, TextureXR.slices, DepthBits.None, GraphicsFormat.B10G11R11_UFloatPack32, FilterMode.Point, TextureWrapMode.Repeat, TextureXR.dimension, enableRandomWrite: false, useMipMap: false, autoGenerateMips: true, isShadowMap: false, 1, 0f, MSAASamples.None, bindTextureMS: false, useDynamicScale: true, RenderTextureMemoryless.None, "Half Res Custom Pass");
		extraBuffer = RTHandles.Alloc(Vector2.one * 0.5f, TextureXR.slices, DepthBits.None, GraphicsFormat.B10G11R11_UFloatPack32, FilterMode.Point, TextureWrapMode.Repeat, TextureXR.dimension, enableRandomWrite: false, useMipMap: false, autoGenerateMips: true, isShadowMap: false, 1, 0f, MSAASamples.None, bindTextureMS: false, useDynamicScale: true, RenderTextureMemoryless.None, "Extra Buffer");
		renderTexture = extraBuffer.rt;
	}

	protected override void Execute(CustomPassContext ctx)
	{
		float num = radius;
		num *= ctx.cameraColorBuffer.rtHandleProperties.rtHandleScale.x;
		CustomPassUtils.GaussianBlur(in ctx, ctx.cameraColorBuffer, extraBuffer, halfResTarget, sampleCount, num);
	}

	protected override void Cleanup()
	{
		halfResTarget.Release();
		extraBuffer.Release();
	}
}
