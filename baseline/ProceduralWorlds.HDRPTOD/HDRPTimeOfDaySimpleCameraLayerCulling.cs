using UnityEngine;

namespace ProceduralWorlds.HDRPTOD;

[ExecuteAlways]
public class HDRPTimeOfDaySimpleCameraLayerCulling : MonoBehaviour
{
	public HDRPTimeOfDaySceneCullingProfile m_profile;

	public bool m_applyToGameCamera = true;

	public bool m_applyToSceneCamera = true;

	public Camera m_mainCamera;

	public Light m_sunLight;

	public Light m_moonLight;

	public HDRPTimeOfDay m_timeOfDay;

	[SerializeField]
	private float m_LODBias = 1f;

	public float LODBias
	{
		get
		{
			return m_LODBias;
		}
		set
		{
			if (m_LODBias != value)
			{
				m_LODBias = value;
				ApplyAll();
			}
		}
	}

	private void OnEnable()
	{
		Initialize();
	}

	private void OnDestroy()
	{
	}

	public void Initialize()
	{
		if (m_timeOfDay == null)
		{
			m_timeOfDay = HDRPTimeOfDay.Instance;
			if (m_timeOfDay == null)
			{
				return;
			}
		}
		if (m_mainCamera == null)
		{
			m_mainCamera = m_timeOfDay.GetMainCamera();
		}
		if (m_sunLight == null || m_moonLight == null)
		{
			HDRPTimeOfDayComponentType[] array = Object.FindObjectsOfType<HDRPTimeOfDayComponentType>();
			if (array.Length != 0)
			{
				HDRPTimeOfDayComponentType[] array2 = array;
				foreach (HDRPTimeOfDayComponentType hDRPTimeOfDayComponentType in array2)
				{
					if (hDRPTimeOfDayComponentType.m_componentType == TimeOfDayComponentType.Sun)
					{
						if (m_sunLight == null)
						{
							m_sunLight = hDRPTimeOfDayComponentType.m_lightSource;
						}
					}
					else if (hDRPTimeOfDayComponentType.m_componentType == TimeOfDayComponentType.Moon && m_moonLight == null)
					{
						m_moonLight = hDRPTimeOfDayComponentType.m_lightSource;
					}
				}
			}
		}
		ApplyToGameCamera();
		ApplyToSceneCamera();
	}

	public void ApplyAll()
	{
		ApplyToGameCamera();
		ApplyToSceneCamera();
		ApplyShadowsToMainLights();
	}

	public void ApplyToGameCamera()
	{
		if (m_mainCamera == null || m_profile == null)
		{
			return;
		}
		if (m_applyToGameCamera)
		{
			float[] array = new float[32];
			if (array.Length == 32)
			{
				for (int i = 0; i < array.Length; i++)
				{
					float num = m_profile.m_layerDistances[i];
					array[i] = num * LODBias;
				}
			}
			m_mainCamera.layerCullDistances = array;
			ApplyShadowsToMainLights();
		}
		else
		{
			float[] array2 = new float[32];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = 0f;
			}
			m_mainCamera.layerCullDistances = array2;
		}
	}

	public void ApplyToSceneCamera()
	{
	}

	public void ApplyShadowsToMainLights()
	{
		if (m_profile == null)
		{
			return;
		}
		if (m_sunLight == null || m_moonLight == null)
		{
			if (m_timeOfDay != null)
			{
				m_timeOfDay.GetMainLightSources(out m_sunLight, out m_moonLight);
			}
			if (m_sunLight == null || m_moonLight == null)
			{
				return;
			}
		}
		float[] array = new float[32];
		if (array.Length == 32)
		{
			for (int i = 0; i < array.Length; i++)
			{
				float num = m_profile.m_shadowLayerDistances[i];
				array[i] = num * LODBias;
			}
		}
		m_sunLight.layerShadowCullDistances = array;
		m_moonLight.layerShadowCullDistances = array;
	}

	public void ResetShadowRenderDistance()
	{
		if (((!m_applyToGameCamera && Application.isPlaying) || (!m_applyToSceneCamera && !Application.isPlaying)) && m_sunLight != null)
		{
			float[] array = new float[32];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = 0f;
			}
			m_sunLight.layerShadowCullDistances = array;
		}
	}

	private void OnCompilationFinished(object obj)
	{
		Refresh();
	}

	public static void Refresh()
	{
		HDRPTimeOfDaySimpleCameraLayerCulling[] array = Object.FindObjectsOfType<HDRPTimeOfDaySimpleCameraLayerCulling>();
		foreach (HDRPTimeOfDaySimpleCameraLayerCulling obj in array)
		{
			obj.ApplyToGameCamera();
			obj.ApplyToSceneCamera();
		}
	}
}
