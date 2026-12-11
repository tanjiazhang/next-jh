using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace KWS;

public class KW_OffscreenRendering_CustomPass : CustomPass
{
	public bool IsInitialized;

	private KWS_OffscreenRendering_CommandPass pass = new KWS_OffscreenRendering_CommandPass();

	protected override void Setup(ScriptableRenderContext renderContext, CommandBuffer cmd)
	{
		base.name = "Water.OffscreenRendering_Pass";
	}

	protected override void Execute(CustomPassContext ctx)
	{
		Camera camera = ctx.hdCamera.camera;
		CommandBuffer cmd = ctx.cmd;
		cmd.Clear();
		IsInitialized = true;
		pass.Initialize();
		pass.SetColorBuffer(ctx.cameraColorBuffer);
		CoreUtils.SetRenderTarget(cmd, pass.GetTargetColorTexture());
		pass.Execute(camera, cmd);
		CoreUtils.SetRenderTarget(cmd, ctx.cameraColorBuffer);
		pass.Execute_DrawToCameraBuffer(camera, cmd);
	}

	public void Release()
	{
		pass.Release();
		IsInitialized = false;
	}
}
