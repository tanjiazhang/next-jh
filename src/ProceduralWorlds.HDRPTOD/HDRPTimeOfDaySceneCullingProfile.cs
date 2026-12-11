using UnityEngine;

namespace ProceduralWorlds.HDRPTOD;

public class HDRPTimeOfDaySceneCullingProfile : ScriptableObject
{
	public enum ShadowCullingType
	{
		Small,
		Medium,
		Large
	}

	[Header("Global Settings")]
	public bool m_applyToEditorCamera;

	public bool m_realtimeUpdate;

	public float[] m_layerDistances = new float[32];

	public string[] m_layerNames = new string[32];

	public float[] m_shadowLayerDistances = new float[32];

	public float m_additionalCullingDistance;

	public void UpdateCulling(HDRPTimeOfDay timeOfDay)
	{
		if (timeOfDay == null || timeOfDay.GetMainCamera() == null)
		{
			return;
		}
		Terrain activeTerrain = Terrain.activeTerrain;
		m_layerDistances = new float[32];
		for (int i = 0; i < m_layerDistances.Length; i++)
		{
			switch (LayerMask.LayerToName(i))
			{
			case "Default":
			case "Water":
			case "PW_VFX":
				m_layerDistances[i] = 0f;
				break;
			case "PW_Object_Small":
				m_layerDistances[i] = CalculateCameraCullingLayerValue(activeTerrain, GeneralQuality.Low, 5f);
				break;
			case "PW_Object_Medium":
				m_layerDistances[i] = CalculateCameraCullingLayerValue(activeTerrain, GeneralQuality.Medium, 3f);
				break;
			case "PW_Object_Large":
				m_layerDistances[i] = CalculateCameraCullingLayerValue(activeTerrain, GeneralQuality.High);
				break;
			default:
				m_layerDistances[i] = 0f;
				break;
			}
		}
	}

	public void UpdateShadow()
	{
		m_shadowLayerDistances = new float[32];
		for (int i = 0; i < m_shadowLayerDistances.Length; i++)
		{
			switch (LayerMask.LayerToName(i))
			{
			case "Default":
			case "Water":
			case "PW_VFX":
				m_shadowLayerDistances[i] = 0f;
				break;
			case "PW_Object_Small":
				m_shadowLayerDistances[i] = CalculateShadowCullingLayerValue(ShadowCullingType.Small, QualitySettings.shadowDistance, 0f, 0f, 5f);
				break;
			case "PW_Object_Medium":
				m_shadowLayerDistances[i] = CalculateShadowCullingLayerValue(ShadowCullingType.Medium, QualitySettings.shadowDistance, 0f, 3f, 0f);
				break;
			case "PW_Object_Large":
				m_shadowLayerDistances[i] = CalculateShadowCullingLayerValue(ShadowCullingType.Large, QualitySettings.shadowDistance, 1f, 0f, 0f);
				break;
			default:
				m_shadowLayerDistances[i] = 0f;
				break;
			}
		}
	}

	public static float CalculateCameraCullingLayerValue(Terrain terrain, GeneralQuality targetQuality, float extraValue = 1f, float maxValue = 2000f)
	{
		float num = maxValue;
		if (terrain == null)
		{
			return num;
		}
		switch (targetQuality)
		{
		case GeneralQuality.Low:
			num = terrain.terrainData.size.x / (8f * extraValue);
			break;
		case GeneralQuality.Medium:
			num = terrain.terrainData.size.x / (5f * extraValue);
			break;
		case GeneralQuality.High:
			num = terrain.terrainData.size.x / (1f * extraValue);
			break;
		}
		return Mathf.Round(num);
	}

	public static float CalculateShadowCullingLayerValue(ShadowCullingType type, float qualityShadowDistance, float largeLayer, float mediumLayer, float smallLayer)
	{
		float f = qualityShadowDistance;
		switch (type)
		{
		case ShadowCullingType.Large:
			f = qualityShadowDistance / largeLayer;
			break;
		case ShadowCullingType.Medium:
			f = qualityShadowDistance / mediumLayer;
			break;
		case ShadowCullingType.Small:
			f = qualityShadowDistance / smallLayer;
			break;
		}
		return Mathf.Round(f);
	}
}
