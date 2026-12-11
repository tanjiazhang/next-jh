using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

namespace ProceduralWorlds.HDRPTOD;

[ExecuteAlways]
public class HDRPTimeOfDayReflectionProbeManager : MonoBehaviour
{
	[SerializeField]
	private static HDRPTimeOfDayReflectionProbeManager m_instance;

	[SerializeField]
	private float m_renderDistance = 5000f;

	[SerializeField]
	private HDRPTimeOfDayReflectionProbeProfile m_profile;

	public Transform m_playerCamera;

	public ReflectionProbe m_globalProbe;

	public ReflectionProbeTODData m_currentData;

	public float m_globalMultiplier = 1f;

	public bool m_allowInRayTracing;

	private float m_currentTransitionValue;

	[SerializeField]
	private HDAdditionalReflectionData m_globalHDProbeData;

	public static HDRPTimeOfDayReflectionProbeManager Instance => m_instance;

	public float RenderDistance
	{
		get
		{
			return m_renderDistance;
		}
		set
		{
			if (m_renderDistance != value)
			{
				m_renderDistance = value;
				if (m_profile != null)
				{
					m_profile.m_renderDistance = value;
				}
				m_globalHDProbeData.settingsRaw.influence.boxSize = new Vector3(value, value, value);
			}
		}
	}

	public HDRPTimeOfDayReflectionProbeProfile Profile
	{
		get
		{
			return m_profile;
		}
		set
		{
			if (m_profile != value)
			{
				m_profile = value;
				RenderDistance = value.m_renderDistance;
			}
		}
	}

	private void OnEnable()
	{
		m_instance = this;
		if (m_globalProbe != null)
		{
			m_globalProbe.enabled = base.enabled;
		}
		if (m_playerCamera == null)
		{
			m_playerCamera = HDRPTimeOfDayAPI.GetCamera();
		}
		if (HDRPTimeOfDay.Instance != null)
		{
			UpdateProbeSystem(HDRPTimeOfDayAPI.RayTracingSSGIActive());
		}
	}

	private void OnDisable()
	{
		if (m_globalProbe != null)
		{
			m_globalProbe.enabled = false;
		}
	}

	private void LateUpdate()
	{
		FollowPlayer();
	}

	public float GetCurrentTransitionCurveValue()
	{
		return m_currentTransitionValue;
	}

	public void Refresh(bool rayTracing)
	{
		UpdateProbeSystem(rayTracing);
	}

	private bool SetNewData(ReflectionProbeTODData data, bool rayTracing)
	{
		HDRPTimeOfDay instance = HDRPTimeOfDay.Instance;
		if (data.Validate(instance, Profile.m_probeTimeMode))
		{
			m_currentData = data;
			if (Profile.m_probeTimeMode == ProbeTimeMode.TimeTransition)
			{
				if (data.m_enableSSGIMultiplier)
				{
					if (instance.IsSSGIEnabled() && !instance.WeatherActive())
					{
						if (m_allowInRayTracing && rayTracing)
						{
							m_globalHDProbeData.settingsRaw.lighting.multiplier = Profile.m_transitionIntensityCurveRT.Evaluate(instance.ConvertTimeOfDay() * m_globalMultiplier);
						}
						else
						{
							m_globalHDProbeData.settingsRaw.lighting.multiplier = Profile.m_transitionIntensityCurve.Evaluate(instance.ConvertTimeOfDay() * GetMultiplier(data)) * (m_globalMultiplier * data.m_ssgiMultiplier);
						}
					}
					else
					{
						m_globalHDProbeData.settingsRaw.lighting.multiplier = Profile.m_transitionIntensityCurve.Evaluate(instance.ConvertTimeOfDay()) * GetMultiplier(data) * m_globalMultiplier;
					}
				}
				else
				{
					m_globalHDProbeData.settingsRaw.lighting.multiplier = Profile.m_transitionIntensityCurve.Evaluate(instance.ConvertTimeOfDay()) * GetMultiplier(data) * m_globalMultiplier;
				}
			}
			else
			{
				m_globalHDProbeData.settingsRaw.lighting.multiplier = data.m_intensity * GetMultiplier(data) * m_globalMultiplier;
			}
			m_globalHDProbeData.settingsRaw.cameraSettings.probeLayerMask = data.m_renderLayers;
			m_globalHDProbeData.settingsRaw.cameraSettings.culling.cullingMask = data.m_renderLayers;
			m_globalHDProbeData.SetTexture(ProbeSettings.Mode.Custom, data.m_probeCubeMap);
			return true;
		}
		return false;
	}

	private void UpdateProbeSystem(bool rayTracing)
	{
		if (m_profile == null)
		{
			return;
		}
		bool flag = m_profile.m_renderMode == ProbeRenderMode.Sky;
		if (rayTracing && !m_allowInRayTracing)
		{
			flag = false;
		}
		m_globalProbe.enabled = flag;
		if (!flag || !CanProcess())
		{
			return;
		}
		foreach (ReflectionProbeTODData probeTODDatum in m_profile.m_probeTODData)
		{
			if (SetNewData(probeTODDatum, rayTracing))
			{
				break;
			}
		}
	}

	private float GetMultiplier(ReflectionProbeTODData data)
	{
		if (HDRPTimeOfDay.Instance != null && HDRPTimeOfDay.Instance.WeatherActive())
		{
			bool isPlayingVFX;
			int num = HDRPTimeOfDay.Instance.HasWeatherTransitionCompletedSteps(out isPlayingVFX);
			if (isPlayingVFX)
			{
				return num switch
				{
					0 => Mathf.Lerp(1f, data.m_weatherIntensityMultiplier, 0.1f), 
					1 => Mathf.Lerp(1f, data.m_weatherIntensityMultiplier, 0.2f), 
					2 => Mathf.Lerp(1f, data.m_weatherIntensityMultiplier, 0.3f), 
					3 => Mathf.Lerp(1f, data.m_weatherIntensityMultiplier, 0.4f), 
					4 => Mathf.Lerp(1f, data.m_weatherIntensityMultiplier, 0.5f), 
					5 => Mathf.Lerp(1f, data.m_weatherIntensityMultiplier, 0.6f), 
					6 => Mathf.Lerp(1f, data.m_weatherIntensityMultiplier, 0.7f), 
					7 => Mathf.Lerp(1f, data.m_weatherIntensityMultiplier, 0.8f), 
					8 => Mathf.Lerp(1f, data.m_weatherIntensityMultiplier, 0.9f), 
					_ => Mathf.Lerp(1f, data.m_weatherIntensityMultiplier, 1f), 
				};
			}
			return num switch
			{
				0 => Mathf.Lerp(data.m_weatherIntensityMultiplier, 1f, 0.1f), 
				1 => Mathf.Lerp(data.m_weatherIntensityMultiplier, 1f, 0.2f), 
				2 => Mathf.Lerp(data.m_weatherIntensityMultiplier, 1f, 0.3f), 
				3 => Mathf.Lerp(data.m_weatherIntensityMultiplier, 1f, 0.4f), 
				4 => Mathf.Lerp(data.m_weatherIntensityMultiplier, 1f, 0.5f), 
				5 => Mathf.Lerp(data.m_weatherIntensityMultiplier, 1f, 0.6f), 
				6 => Mathf.Lerp(data.m_weatherIntensityMultiplier, 1f, 0.7f), 
				7 => Mathf.Lerp(data.m_weatherIntensityMultiplier, 1f, 0.8f), 
				8 => Mathf.Lerp(data.m_weatherIntensityMultiplier, 1f, 0.9f), 
				_ => Mathf.Lerp(data.m_weatherIntensityMultiplier, 1f, 1f), 
			};
		}
		return 1f;
	}

	private void FollowPlayer()
	{
		if (m_profile.m_followPlayer && m_playerCamera != null && m_globalProbe != null)
		{
			Vector3 position = m_playerCamera.position;
			position.y = GetYPlayerPosition();
			m_globalProbe.transform.position = position;
		}
	}

	private float GetYPlayerPosition()
	{
		float num = m_globalHDProbeData.settings.influence.boxSize.y / 2f;
		HDRPTimeOfDay instance = HDRPTimeOfDay.Instance;
		if (instance != null)
		{
			float seaLevel = instance.TimeOfDayProfile.UnderwaterOverrideData.m_seaLevel;
			num = ((!(seaLevel >= 0f)) ? (num - Mathf.Abs(seaLevel * 4f)) : (num + seaLevel * 4f));
		}
		if (m_profile != null)
		{
			num = ((!(m_profile.m_seaLevelOffset >= 0f)) ? (num - Mathf.Abs(m_profile.m_seaLevelOffset)) : (num + m_profile.m_seaLevelOffset));
		}
		return num;
	}

	private bool CanProcess()
	{
		if (m_profile.m_renderMode != ProbeRenderMode.Sky)
		{
			return false;
		}
		if (m_globalProbe == null)
		{
			m_globalProbe = GetComponent<ReflectionProbe>();
			if (m_globalProbe == null)
			{
				return false;
			}
		}
		if (m_globalHDProbeData == null && m_globalProbe != null)
		{
			m_globalHDProbeData = m_globalProbe.GetComponent<HDAdditionalReflectionData>();
			if (m_globalHDProbeData == null)
			{
				m_globalHDProbeData = m_globalProbe.gameObject.AddComponent<HDAdditionalReflectionData>();
			}
		}
		return true;
	}
}
