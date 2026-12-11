using System;
using UnityEngine;

namespace ProceduralWorlds.HDRPTOD;

[Serializable]
public class MiscShaderData
{
	public bool m_applyShaderSettings = true;

	public float m_seaLevel;

	public float m_temperature;

	public float m_humidity;

	public Texture2D m_weatherMask;

	public Vector4 GetMiscDataA()
	{
		return new Vector4(m_seaLevel, m_temperature, m_humidity, 0f);
	}

	public void SetMiscDataA(Vector4 data)
	{
		m_seaLevel = data.x;
		m_temperature = data.y;
		m_humidity = data.z;
	}

	public Texture2D GetWeatherMask()
	{
		return m_weatherMask;
	}

	public void SetWeatherMask(Texture2D weatherMask)
	{
		m_weatherMask = weatherMask;
	}
}
