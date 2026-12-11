using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

namespace ProceduralWorlds.HDRPTOD;

[ExecuteAlways]
public class HDRPTimeOfDayLightComponent : MonoBehaviour
{
	public LightSyncRenderMode m_renderMode;

	public bool m_useRenderDistance = true;

	public float m_renderDistance = 150f;

	public bool m_turnOffDelay = true;

	public bool m_includeForRTOptimizationCheck = true;

	public float m_delayTimer = 2f;

	public Light m_lightSource;

	public HDAdditionalLightData m_lightData;

	public HDRPTimeOfDay m_timeOfDay;

	private bool m_validated;

	public void OnEnable()
	{
		if (m_lightSource == null)
		{
			m_lightSource = GetComponent<Light>();
		}
		if (m_lightSource != null)
		{
			if (m_lightData == null)
			{
				m_lightData = m_lightSource.GetComponent<HDAdditionalLightData>();
			}
			if (m_lightData != null)
			{
				m_validated = true;
			}
			else
			{
				m_validated = false;
			}
		}
		else
		{
			m_validated = false;
		}
		m_timeOfDay = HDRPTimeOfDay.Instance;
		if (m_timeOfDay != null)
		{
			m_timeOfDay.AddLightSyncComponent(this);
			SetRenderState(!m_timeOfDay.IsDayTime());
		}
	}

	public void OnDisable()
	{
		if (m_timeOfDay != null)
		{
			m_timeOfDay.RemoveLightSyncComponent(this);
		}
	}

	public void Refresh()
	{
		if (m_timeOfDay != null)
		{
			SetRenderState(!m_timeOfDay.IsDayTime());
		}
	}

	public void RefreshLightSource()
	{
		m_lightData = null;
		OnEnable();
	}

	public void SetRenderState(bool value)
	{
		if (!m_validated)
		{
			return;
		}
		switch (m_renderMode)
		{
		case LightSyncRenderMode.NightOnly:
			if (!m_turnOffDelay)
			{
				m_lightSource.enabled = value;
				m_lightData.enabled = value;
			}
			else if (!value)
			{
				StopCoroutine(TurnOffDelay(value));
				if (Application.isPlaying)
				{
					StartCoroutine(TurnOffDelay(value));
					break;
				}
				m_lightSource.enabled = value;
				m_lightData.enabled = value;
			}
			else
			{
				StopCoroutine(TurnOffDelay(value));
				m_lightSource.enabled = value;
				m_lightData.enabled = value;
			}
			break;
		case LightSyncRenderMode.AlwaysOnOptimized:
			m_lightSource.enabled = true;
			m_lightData.enabled = true;
			break;
		default:
			m_lightSource.enabled = true;
			m_lightData.enabled = true;
			break;
		}
	}

	public RTLightOptimization SetCullingState(bool value, Transform player)
	{
		if ((m_useRenderDistance && m_validated) || (m_renderMode == LightSyncRenderMode.AlwaysOnOptimized && m_validated))
		{
			if (m_renderMode == LightSyncRenderMode.NightOnly && value)
			{
				m_lightSource.enabled = false;
				m_lightData.enabled = false;
				return null;
			}
			if (player != null)
			{
				float num = Vector3.Distance(base.transform.position, player.position);
				if (num > m_renderDistance)
				{
					m_lightSource.enabled = false;
					m_lightData.enabled = false;
					return null;
				}
				m_lightSource.enabled = true;
				m_lightData.enabled = true;
				if (m_includeForRTOptimizationCheck)
				{
					return new RTLightOptimization
					{
						Component = this,
						Distance = num,
						RTCheckEnabled = m_includeForRTOptimizationCheck
					};
				}
			}
		}
		return null;
	}

	public void SetLightIncludeForRT(bool value)
	{
		if (m_lightData != null)
		{
			m_lightData.includeForRayTracing = value;
		}
	}

	public static void UpdateRTOptimization(List<RTLightOptimization> optimizationProcesses, RTGlobalQualitySettings rtSettings)
	{
		if (optimizationProcesses.Count > 0)
		{
			optimizationProcesses.RemoveAll((RTLightOptimization x) => x.Distance > rtSettings.MaxRenderDistanceCheck);
			if (rtSettings.SortClosesLightSources)
			{
				optimizationProcesses.Sort();
			}
			int count = optimizationProcesses.Count;
			while (count-- > 0)
			{
				optimizationProcesses[count].Component.SetLightIncludeForRT(count < rtSettings.MaxRTAdditionalLightSources);
			}
		}
	}

	private IEnumerator TurnOffDelay(bool value)
	{
		yield return new WaitForSeconds(m_delayTimer);
		m_lightSource.enabled = value;
		m_lightData.enabled = value;
	}
}
