using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace VisualDesignCafe.Rendering.Nature;

public static class NatureRendererSrp
{
	[RuntimeInitializeOnLoadMethod]
	private static void Initialize()
	{
		RenderPipelineManager.beginFrameRendering -= OnBeginFrameRendering;
		RenderPipelineManager.beginFrameRendering += OnBeginFrameRendering;
	}

	private static void OnBeginFrameRendering(ScriptableRenderContext context, Camera[] cameras)
	{
		try
		{
			foreach (NatureRenderer renderer in NatureRenderer.Renderers)
			{
				foreach (Camera camera in cameras)
				{
					if (renderer.isActiveAndEnabled)
					{
						renderer.Render(camera);
					}
				}
			}
		}
		catch (InvalidOperationException)
		{
		}
	}
}
