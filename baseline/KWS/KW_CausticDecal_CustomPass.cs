using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace KWS;

public class KW_CausticDecal_CustomPass : CustomPass
{
	public bool IsInitialized;

	private KWS_Caustic_CommandPass pass = new KWS_Caustic_CommandPass();

	protected override void Setup(ScriptableRenderContext renderContext, CommandBuffer cmd)
	{
		base.name = "Water.Caustic_Pass";
	}

	protected override void Execute(CustomPassContext ctx)
	{
		Camera camera = ctx.hdCamera.camera;
		CommandBuffer cmd = ctx.cmd;
		cmd.Clear();
		IsInitialized = true;
		pass.Initialize(ctx.cameraColorBuffer);
		KWS_SPR_CoreUtils.SetRenderTarget(cmd, pass.GetTargetColorBuffer());
		pass.Execute(camera, cmd);
	}

	public void Release()
	{
		pass.Release();
		IsInitialized = false;
	}
}
