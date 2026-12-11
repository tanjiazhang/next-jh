using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace KWS;

internal class KW_MaskDepthNormalCustomPass : CustomPass
{
	public bool IsInitialized;

	private KWS_MaskDepthNormal_CommandPass pass = new KWS_MaskDepthNormal_CommandPass();

	protected override void Setup(ScriptableRenderContext renderContext, CommandBuffer cmd)
	{
		base.name = "Water.MaskDepthNormal_Pass";
	}

	protected override void Execute(CustomPassContext ctx)
	{
		Camera camera = ctx.hdCamera.camera;
		CommandBuffer cmd = ctx.cmd;
		cmd.Clear();
		if ((camera.cullingMask & 0x10) != 0)
		{
			IsInitialized = true;
			pass.Initialize();
			KWS_SPR_CoreUtils.SetRenderTarget(cmd, pass.GetTargetColorBuffer(), pass.GetTargetDepthBuffer());
			pass.Execute(camera, cmd);
		}
	}

	public void Release()
	{
		pass.Release();
		IsInitialized = false;
	}
}
