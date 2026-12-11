using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace KWS;

public class KWS_VolumetricLightRTing_CustomPass : CustomPass
{
	public WaterBody WaterInstance;

	public bool IsInitialized;

	private KWS_VolumetricLighting_CommandPass pass = new KWS_VolumetricLighting_CommandPass();

	protected override void Setup(ScriptableRenderContext renderContext, CommandBuffer cmd)
	{
		base.name = "Water.VolumetricLighting_Pass";
	}

	protected override void Execute(CustomPassContext ctx)
	{
		Camera camera = ctx.hdCamera.camera;
		CommandBuffer cmd = ctx.cmd;
		cmd.Clear();
		IsInitialized = true;
		pass.Initialize(WaterInstance);
		CoreUtils.SetRenderTarget(cmd, pass.GetTargetColorBuffer());
		pass.Execute(camera, cmd);
	}

	public void Release()
	{
		pass.Release();
		IsInitialized = false;
	}
}
