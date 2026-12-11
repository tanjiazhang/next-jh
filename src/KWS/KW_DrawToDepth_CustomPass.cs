using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace KWS;

internal class KW_DrawToDepth_CustomPass : CustomPass
{
	public bool IsInitialized;

	private KWS_DrawToDepth_CommandPass pass = new KWS_DrawToDepth_CommandPass();

	protected override void Setup(ScriptableRenderContext renderContext, CommandBuffer cmd)
	{
		base.name = "Water.DrawToDepth_Pass";
	}

	protected override void Execute(CustomPassContext ctx)
	{
		Camera camera = ctx.hdCamera.camera;
		CommandBuffer cmd = ctx.cmd;
		cmd.Clear();
		IsInitialized = true;
		pass.Initialize(ctx.cameraDepthBuffer);
		pass.Execute(camera, cmd);
	}

	public void Release()
	{
		pass.Release();
		IsInitialized = false;
	}
}
