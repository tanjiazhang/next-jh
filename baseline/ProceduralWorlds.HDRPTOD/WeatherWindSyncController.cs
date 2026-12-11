using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.VFX;

namespace ProceduralWorlds.HDRPTOD;

public class WeatherWindSyncController : MonoBehaviour
{
	[SerializeField]
	private static WeatherWindSyncController m_instance;

	public WindSyncPropertySettings m_windPropertySettings = new WindSyncPropertySettings();

	[HideInInspector]
	public List<VisualEffect> m_visualEffects = new List<VisualEffect>();

	[SerializeField]
	[HideInInspector]
	private Volume m_volume;

	[SerializeField]
	[HideInInspector]
	private VisualEnvironment m_visualEnvironment;

	private bool m_setup;

	public static WeatherWindSyncController Instance => m_instance;

	private void Start()
	{
		m_instance = this;
		m_setup = Setup();
	}

	private void Update()
	{
		if (!m_setup || m_visualEffects.Count <= 0)
		{
			return;
		}
		foreach (VisualEffect visualEffect in m_visualEffects)
		{
			SyncWind(visualEffect);
		}
	}

	public void AddVisualEffect(HDRPWeatherVisualEffect vfx)
	{
		if (!m_visualEffects.Contains(vfx.m_visualEffect))
		{
			m_visualEffects.Add(vfx.m_visualEffect);
		}
	}

	public void AddVisualEffects(HDRPWeatherVisualEffect[] vfxs)
	{
		foreach (HDRPWeatherVisualEffect hDRPWeatherVisualEffect in vfxs)
		{
			if (!m_visualEffects.Contains(hDRPWeatherVisualEffect.m_visualEffect))
			{
				m_visualEffects.Add(hDRPWeatherVisualEffect.m_visualEffect);
			}
		}
	}

	public void RemoveVisualEffect(HDRPWeatherVisualEffect vfx)
	{
		if (m_visualEffects.Contains(vfx.m_visualEffect))
		{
			m_visualEffects.Remove(vfx.m_visualEffect);
		}
	}

	public void RemoveVisualEffects(HDRPWeatherVisualEffect[] vfxs)
	{
		foreach (HDRPWeatherVisualEffect hDRPWeatherVisualEffect in vfxs)
		{
			if (m_visualEffects.Contains(hDRPWeatherVisualEffect.m_visualEffect))
			{
				m_visualEffects.Remove(hDRPWeatherVisualEffect.m_visualEffect);
			}
		}
	}

	private void SyncWind(VisualEffect visualEffect)
	{
		if (visualEffect != null)
		{
			if (visualEffect.HasVector3(m_windPropertySettings.m_windDirectionProperty))
			{
				visualEffect.SetVector3(m_windPropertySettings.m_windDirectionProperty, new Vector3(Mathf.InverseLerp(m_windPropertySettings.m_windDirectionClamp.x, m_windPropertySettings.m_windDirectionClamp.y, m_visualEnvironment.windOrientation.value), 0f, 0f));
			}
			if (visualEffect.HasFloat(m_windPropertySettings.m_windSpeedProperty))
			{
				visualEffect.SetFloat(m_windPropertySettings.m_windSpeedProperty, Mathf.InverseLerp(m_windPropertySettings.m_windSpeedClamp.x, m_windPropertySettings.m_windSpeedClamp.y, m_visualEnvironment.windSpeed.value));
			}
		}
	}

	public void RemoveAllVisualEffects()
	{
		m_visualEffects.Clear();
	}

	private bool Setup()
	{
		if (m_volume == null || m_visualEnvironment == null)
		{
			Volume[] array = Object.FindObjectsOfType<Volume>();
			if (array.Length != 0)
			{
				Volume[] array2 = array;
				foreach (Volume volume in array2)
				{
					if (volume.isGlobal && volume.sharedProfile != null && volume.sharedProfile.TryGet<VisualEnvironment>(out var component))
					{
						m_volume = volume;
						m_visualEnvironment = component;
						return true;
					}
				}
			}
		}
		return false;
	}
}
