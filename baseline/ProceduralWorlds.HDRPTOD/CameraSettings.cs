using System;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

namespace ProceduralWorlds.HDRPTOD;

[Serializable]
public class CameraSettings
{
	public bool m_showSettings;

	public float m_nearClipPlane = 0.1f;

	public float m_farClipPlane = 20000f;

	public bool m_dynamicResolution;

	public bool m_dlss = true;

	public HDAdditionalCameraData.AntialiasingMode m_antialiasingMode = HDAdditionalCameraData.AntialiasingMode.TemporalAntialiasing;

	public AntiAliasingQuality m_antiAliasingQuality = AntiAliasingQuality.High;

	public bool m_stopNan;

	public bool m_dithering;

	public void CopySettings(ref CameraSettings settings)
	{
		settings.m_nearClipPlane = m_nearClipPlane;
		settings.m_farClipPlane = m_farClipPlane;
		settings.m_dynamicResolution = m_dynamicResolution;
		settings.m_dlss = m_dlss;
		settings.m_antialiasingMode = m_antialiasingMode;
		settings.m_antiAliasingQuality = m_antiAliasingQuality;
		settings.m_stopNan = m_stopNan;
		settings.m_dithering = m_dithering;
	}

	public void ApplyCameraSettings(HDAdditionalCameraData cameraData, Camera camera)
	{
		if (!(camera == null) && !(cameraData == null))
		{
			float nearClipPlane = Mathf.Clamp(m_nearClipPlane, 0.01f, float.PositiveInfinity);
			float farClipPlane = Mathf.Clamp(m_farClipPlane, 0.31f, float.PositiveInfinity);
			camera.nearClipPlane = nearClipPlane;
			camera.farClipPlane = farClipPlane;
			cameraData.allowDynamicResolution = m_dynamicResolution;
			cameraData.allowDeepLearningSuperSampling = m_dlss;
			cameraData.antialiasing = m_antialiasingMode;
			cameraData.stopNaNs = m_stopNan;
			cameraData.dithering = m_dithering;
			switch (m_antiAliasingQuality)
			{
			case AntiAliasingQuality.Low:
				cameraData.TAAQuality = HDAdditionalCameraData.TAAQualityLevel.Low;
				cameraData.SMAAQuality = HDAdditionalCameraData.SMAAQualityLevel.Low;
				break;
			case AntiAliasingQuality.Medium:
				cameraData.TAAQuality = HDAdditionalCameraData.TAAQualityLevel.Medium;
				cameraData.SMAAQuality = HDAdditionalCameraData.SMAAQualityLevel.Medium;
				break;
			case AntiAliasingQuality.High:
				cameraData.TAAQuality = HDAdditionalCameraData.TAAQualityLevel.High;
				cameraData.SMAAQuality = HDAdditionalCameraData.SMAAQualityLevel.High;
				break;
			}
		}
	}
}
