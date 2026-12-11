using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.VFX;

namespace ProceduralWorlds.HDRPTOD;

public class WeatherFXInstance : MonoBehaviour
{
	public HDRPWeatherBaseSettings BaseSettings = new HDRPWeatherBaseSettings();

	[FormerlySerializedAs("m_visualEffects")]
	public List<HDRPWeatherVisualEffect> VisualEffects = new List<HDRPWeatherVisualEffect>();

	public WindZone WindZone;

	public void SetVFXState(bool state)
	{
		if (!BaseSettings.m_allowVFXStateChange || VisualEffects.Count < 1)
		{
			return;
		}
		foreach (HDRPWeatherVisualEffect visualEffect in VisualEffects)
		{
			if (state)
			{
				visualEffect.m_visualEffect.Play();
			}
			else
			{
				visualEffect.m_visualEffect.Stop();
			}
		}
	}

	public bool GetWindZone(bool createWindZone, out float currentWindSpeed)
	{
		currentWindSpeed = 0f;
		WindZone = Object.FindObjectOfType<WindZone>();
		if (WindZone == null && createWindZone)
		{
			GameObject gameObject = new GameObject("Wind Zone");
			WindZone = gameObject.AddComponent<WindZone>();
			SetDefaultWindZoneSettings(WindZone);
			gameObject.transform.eulerAngles = new Vector3(25f, 0f, 0f);
			currentWindSpeed = WindZone.windMain;
		}
		if (WindZone != null)
		{
			currentWindSpeed = WindZone.windMain;
		}
		return WindZone != null;
	}

	public void SyncWithWind(bool addState)
	{
		if (addState)
		{
			if (BaseSettings.m_syncWind)
			{
				WeatherWindSyncController instance = WeatherWindSyncController.Instance;
				if (instance != null)
				{
					instance.AddVisualEffects(VisualEffects.ToArray());
				}
			}
		}
		else
		{
			WeatherWindSyncController instance2 = WeatherWindSyncController.Instance;
			if (instance2 != null)
			{
				instance2.RemoveVisualEffects(VisualEffects.ToArray());
			}
		}
	}

	public bool AllVisualEffectsDestroyed()
	{
		foreach (HDRPWeatherVisualEffect visualEffect in VisualEffects)
		{
			if (!visualEffect.ReadyToBeDestroyed())
			{
				return false;
			}
		}
		return true;
	}

	public List<VisualEffect> GetVFXThatUnderwaterCanInteractWith()
	{
		List<VisualEffect> list = new List<VisualEffect>();
		if (VisualEffects.Count > 0)
		{
			foreach (HDRPWeatherVisualEffect visualEffect in VisualEffects)
			{
				if (visualEffect.m_canUnderwaterControl)
				{
					list.Add(visualEffect.m_visualEffect);
				}
			}
		}
		return list;
	}

	private void SetDefaultWindZoneSettings(WindZone windZone)
	{
		if (windZone != null)
		{
			windZone.windMain = 0.15f;
			windZone.windTurbulence = 0.2f;
			windZone.windPulseMagnitude = 0.5f;
			windZone.windPulseFrequency = 0.1f;
		}
	}
}
