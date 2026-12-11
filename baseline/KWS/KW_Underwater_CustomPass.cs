using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace KWS;

internal class KW_Underwater_CustomPass : CustomPass
{
	public bool IsInitialized;

	private KWS_Underwater_CommandPass pass = new KWS_Underwater_CommandPass();

	private Vector4[] nearPlane = new Vector4[4];

	protected override void Setup(ScriptableRenderContext renderContext, CommandBuffer cmd)
	{
		base.name = "Water.Underwater_Pass";
	}

	protected override void Execute(CustomPassContext ctx)
	{
		Camera camera = ctx.hdCamera.camera;
		foreach (WaterBody activeWaterInstance in WaterSystem.ActiveWaterInstances)
		{
			if (activeWaterInstance.UseUnderwaterEffect && IsUnderwaterVisible(camera, activeWaterInstance.GetWorldSpaceBounds()))
			{
				CommandBuffer cmd = ctx.cmd;
				cmd.Clear();
				IsInitialized = true;
				pass.Initialize(activeWaterInstance);
				pass.SetColorBuffer(ctx.cameraColorBuffer);
				KWS_SPR_CoreUtils.SetRenderTarget(cmd, pass.GetTargetColorBuffer());
				pass.Execute(camera, cmd, activeWaterInstance);
			}
		}
	}

	public void Release()
	{
		pass.Release();
		IsInitialized = false;
	}

	private bool IsUnderwaterVisible(Camera cam, Bounds waterBounds)
	{
		nearPlane[0] = cam.ViewportToWorldPoint(new Vector3(0f, 0f, cam.nearClipPlane));
		nearPlane[1] = cam.ViewportToWorldPoint(new Vector3(1f, 0f, cam.nearClipPlane));
		nearPlane[2] = cam.ViewportToWorldPoint(new Vector3(0f, 1f, cam.nearClipPlane));
		nearPlane[3] = cam.ViewportToWorldPoint(new Vector3(1f, 1f, cam.nearClipPlane));
		if (IsPointInsideAABB(nearPlane[0], waterBounds) || IsPointInsideAABB(nearPlane[1], waterBounds) || IsPointInsideAABB(nearPlane[2], waterBounds) || IsPointInsideAABB(nearPlane[3], waterBounds))
		{
			return true;
		}
		return false;
	}

	private bool IsPointInsideAABB(Vector3 point, Bounds box)
	{
		if (point.x >= box.min.x && point.x <= box.max.x && point.y >= box.min.y && point.y <= box.max.y)
		{
			if (point.z >= box.min.z)
			{
				return point.z <= box.max.x;
			}
			return false;
		}
		return false;
	}
}
