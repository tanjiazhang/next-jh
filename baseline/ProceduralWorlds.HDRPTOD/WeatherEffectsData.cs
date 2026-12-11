using System;
using System.Collections.Generic;
using UnityEngine;

namespace ProceduralWorlds.HDRPTOD;

[Serializable]
public class WeatherEffectsData
{
	public GameObject m_weatherEffect;

	public AudioClip m_weatherAudio;

	[Range(0f, 1f)]
	public float m_weatherEffectVolume = 1f;

	public bool m_randomizeAdditionalEffects;

	[Tooltip("-1 = unlimited additional effects")]
	public int m_maxAdditionalEffects = -1;

	[Range(0f, 100f)]
	public float m_randomizationSuccessRate = 70f;

	public List<HDRPWeatherAdditionalEffects> m_additionalEffects = new List<HDRPWeatherAdditionalEffects>();

	[HideInInspector]
	public List<HDRPWeatherAdditionalEffects> m_additionalEffectsCopy = new List<HDRPWeatherAdditionalEffects>();

	private int m_currentAdditionalEffects;

	public void SetupAdditionalEffectsCopy()
	{
		if (m_additionalEffects.Count <= 0)
		{
			return;
		}
		m_additionalEffectsCopy.Clear();
		foreach (HDRPWeatherAdditionalEffects additionalEffect in m_additionalEffects)
		{
			HDRPWeatherAdditionalEffects item = new HDRPWeatherAdditionalEffects
			{
				m_active = additionalEffect.m_active,
				m_loopAudio = additionalEffect.m_loopAudio,
				m_allowInRandomization = additionalEffect.m_allowInRandomization,
				m_effect = additionalEffect.m_effect,
				m_effectAudio = additionalEffect.m_effectAudio,
				m_effectVolume = additionalEffect.m_effectVolume,
				m_name = additionalEffect.m_name
			};
			m_additionalEffectsCopy.Add(item);
		}
	}

	public void RandomizeEffects()
	{
		if (!m_randomizeAdditionalEffects)
		{
			return;
		}
		m_currentAdditionalEffects = 0;
		if (m_additionalEffectsCopy.Count > 0)
		{
			foreach (HDRPWeatherAdditionalEffects item in m_additionalEffectsCopy)
			{
				if (item.m_allowInRandomization)
				{
					if (m_maxAdditionalEffects != -1 && m_currentAdditionalEffects == m_maxAdditionalEffects)
					{
						break;
					}
					if (UnityEngine.Random.Range(0f, 100f) > m_randomizationSuccessRate)
					{
						m_currentAdditionalEffects++;
						item.m_active = true;
					}
					else
					{
						item.m_active = false;
					}
				}
			}
			return;
		}
		if (m_additionalEffects.Count > 0)
		{
			Debug.LogWarning("Additional Effects Copy has not been setup, please call SetupAdditionalEffectsCopy() before calling this function");
		}
	}

	public bool ValidateAdditionalEffect(HDRPWeatherAdditionalEffects effect)
	{
		if (effect == null)
		{
			return false;
		}
		if (effect.m_effect == null)
		{
			return false;
		}
		return effect.m_active;
	}
}
