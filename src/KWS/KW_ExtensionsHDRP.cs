using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

namespace KWS;

public static class KW_ExtensionsHDRP
{
	public static void SetCameraFrameSetting(this Camera cam, FrameSettingsField setting, bool enabled)
	{
		cam.GetComponent<HDAdditionalCameraData>().SetCameraFrameSetting(setting, enabled);
	}

	public static void SetCameraFrameSetting(this HDAdditionalCameraData cameraData, FrameSettingsField setting, bool enabled)
	{
		FrameSettings renderingPathCustomFrameSettings = cameraData.renderingPathCustomFrameSettings;
		FrameSettingsOverrideMask renderingPathCustomFrameSettingsOverrideMask = cameraData.renderingPathCustomFrameSettingsOverrideMask;
		renderingPathCustomFrameSettingsOverrideMask.mask[(uint)setting] = true;
		renderingPathCustomFrameSettings.SetEnabled(setting, enabled);
		cameraData.renderingPathCustomFrameSettings = renderingPathCustomFrameSettings;
		cameraData.renderingPathCustomFrameSettingsOverrideMask = renderingPathCustomFrameSettingsOverrideMask;
	}
}
