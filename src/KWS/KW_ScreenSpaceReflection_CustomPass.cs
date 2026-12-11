using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace KWS;

public class KW_ScreenSpaceReflection_CustomPass : CustomPass
{
	public WaterBody WaterInstance;

	public bool IsInitialized;

	private KWS_SSR_CommandPass pass = new KWS_SSR_CommandPass();

	protected override void Setup(ScriptableRenderContext renderContext, CommandBuffer cmd)
	{
		base.name = "Water.SSR_Pass";
	}

	protected override void Execute(CustomPassContext ctx)
	{
		Camera camera = ctx.hdCamera.camera;
		if ((camera.cullingMask & 0x10) != 0 && !(WaterSystem.Instance.ImportWaterBody == null))
		{
			CommandBuffer cmd = ctx.cmd;
			cmd.Clear();
			IsInitialized = true;
			pass.Initialize(WaterInstance, ctx.cameraDepthBuffer);
			KWS_SPR_CoreUtils.SetRenderTarget(cmd, pass.GetTargetColorBuffer());
			pass.Execute(camera, cmd);
		}
	}

	public void Release()
	{
		pass.Release();
		IsInitialized = false;
	}
}
