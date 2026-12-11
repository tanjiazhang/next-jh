using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

namespace ProceduralWorlds.HDRPTOD;

[ExecuteAlways]
public class HDRPTimeOfDayAdditionalProbe : MonoBehaviour
{
	[SerializeField]
	private HDRPTimeOfDayReflectionProbeProfile m_profile;

	[SerializeField]
	private HDAdditionalReflectionData m_globalHDProbeData;

	public ReflectionProbeTODData m_currentData;

	public ReflectionProbe m_globalProbe;

	public float m_globalMultiplier = 1f;

	public bool m_allowInRayTracing;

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
			}
		}
	}

	public void OnEnable()
	{
		if (m_globalProbe == null)
		{
			m_globalProbe = GetComponent<ReflectionProbe>();
			if (m_globalProbe == null)
			{
				m_globalProbe = base.gameObject.AddComponent<ReflectionProbe>();
				m_globalHDProbeData = GetComponent<HDAdditionalReflectionData>();
				if (m_globalHDProbeData == null)
				{
					m_globalHDProbeData = base.gameObject.AddComponent<HDAdditionalReflectionData>();
				}
			}
		}
		if (m_globalProbe != null)
		{
			m_globalHDProbeData = GetComponent<HDAdditionalReflectionData>();
			m_globalProbe.enabled = base.enabled;
			UpdateProbeSystem(HDRPTimeOfDayAPI.RayTracingSSGIActive());
			if (HDRPTimeOfDay.Instance != null)
			{
				HDRPTimeOfDay.Instance.AddAdditionalProbe(this);
			}
		}
	}

	private void Start()
	{
		OnDisable();
		OnEnable();
	}

	public void OnDisable()
	{
		if (m_globalProbe != null)
		{
			m_globalProbe.enabled = false;
			if (HDRPTimeOfDay.Instance != null)
			{
				HDRPTimeOfDay.Instance.RemoveAdditionalProbe(this);
			}
		}
	}

	public void Refresh(bool rayTracing)
	{
		UpdateProbeSystem(rayTracing);
	}

	public void DisableProbe()
	{
		if (m_globalProbe != null)
		{
			m_globalProbe.enabled = false;
			m_globalProbe.enabled = false;
		}
	}

	public void EnableProbe()
	{
		if (m_globalProbe != null)
		{
			m_globalProbe.enabled = true;
			m_globalProbe.enabled = true;
			m_globalHDProbeData = GetComponent<HDAdditionalReflectionData>();
			m_globalProbe.enabled = base.enabled;
			UpdateProbeSystem(HDRPTimeOfDayAPI.RayTracingSSGIActive());
		}
	}

	public void SetProbeSize(Vector3 size)
	{
		if (m_globalHDProbeData != null)
		{
			m_globalHDProbeData.settings.influence.boxSize = size;
		}
	}

	public void SetProbeSize(float size)
	{
		if (m_globalHDProbeData != null)
		{
			m_globalHDProbeData.settings.influence.sphereRadius = size;
		}
	}

	private bool SetNewData(ReflectionProbeTODData data, bool rayTracing)
	{
		if (data.Validate(HDRPTimeOfDay.Instance, Profile.m_probeTimeMode))
		{
			m_currentData = data;
			if (Profile.m_probeTimeMode == ProbeTimeMode.TimeTransition)
			{
				if (data.m_enableSSGIMultiplier)
				{
					if (HDRPTimeOfDay.Instance.IsSSGIEnabled())
					{
						if (m_allowInRayTracing && rayTracing)
						{
							m_globalHDProbeData.settingsRaw.lighting.multiplier = Profile.m_transitionIntensityCurveRT.Evaluate(HDRPTimeOfDay.Instance.ConvertTimeOfDay() * m_globalMultiplier);
						}
						else
						{
							m_globalHDProbeData.settingsRaw.lighting.multiplier = Profile.m_transitionIntensityCurve.Evaluate(HDRPTimeOfDay.Instance.ConvertTimeOfDay() * GetMultiplier(data)) * (m_globalMultiplier * data.m_ssgiMultiplier);
						}
					}
					else
					{
						m_globalHDProbeData.settingsRaw.lighting.multiplier = Profile.m_transitionIntensityCurve.Evaluate(HDRPTimeOfDay.Instance.ConvertTimeOfDay()) * GetMultiplier(data) * m_globalMultiplier;
					}
				}
				else
				{
					m_globalHDProbeData.settingsRaw.lighting.multiplier = Profile.m_transitionIntensityCurve.Evaluate(HDRPTimeOfDay.Instance.ConvertTimeOfDay()) * GetMultiplier(data) * m_globalMultiplier;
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
		if (m_profile == null || m_globalProbe == null)
		{
			if (m_globalProbe == null)
			{
				m_globalProbe = GetComponent<ReflectionProbe>();
			}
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
