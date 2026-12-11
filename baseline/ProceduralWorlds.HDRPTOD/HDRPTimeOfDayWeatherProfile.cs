using UnityEngine;

namespace ProceduralWorlds.HDRPTOD;

public class HDRPTimeOfDayWeatherProfile : ScriptableObject
{
	[SerializeField]
	private HDRPTimeOfDayWeatherProfileData m_weatherData = new HDRPTimeOfDayWeatherProfileData();

	[SerializeField]
	private UnderwaterOverrideData m_underwaterOverrideData = new UnderwaterOverrideData();

	[SerializeField]
	private WeatherEffectsData m_weatherFXData = new WeatherEffectsData();

	[SerializeField]
	private WeatherShaderData m_weatherShaderData = new WeatherShaderData();

	public HDRPTimeOfDayWeatherProfileData WeatherData
	{
		get
		{
			return m_weatherData;
		}
		set
		{
			if (m_weatherData != value)
			{
				m_weatherData = value;
			}
		}
	}

	public UnderwaterOverrideData UnderwaterOverrideData
	{
		get
		{
			return m_underwaterOverrideData;
		}
		set
		{
			if (m_underwaterOverrideData != value)
			{
				m_underwaterOverrideData = value;
			}
		}
	}

	public WeatherEffectsData WeatherFXData
	{
		get
		{
			return m_weatherFXData;
		}
		set
		{
			if (m_weatherFXData != value)
			{
				m_weatherFXData = value;
			}
		}
	}

	public WeatherShaderData WeatherShaderData
	{
		get
		{
			return m_weatherShaderData;
		}
		set
		{
			if (m_weatherShaderData != value)
			{
				m_weatherShaderData = value;
			}
		}
	}

	public static IHDRPWeatherVFX GetInterface(GameObject weatherVFX)
	{
		if (weatherVFX != null)
		{
			IHDRPWeatherVFX iHDRPWeatherVFX = weatherVFX.GetComponent<IHDRPWeatherVFX>();
			if (iHDRPWeatherVFX == null)
			{
				iHDRPWeatherVFX = weatherVFX.GetComponentInChildren<IHDRPWeatherVFX>();
			}
			return iHDRPWeatherVFX;
		}
		return null;
	}
}
