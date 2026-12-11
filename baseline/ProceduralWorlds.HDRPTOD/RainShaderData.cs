using System;
using UnityEngine;

namespace ProceduralWorlds.HDRPTOD;

[Serializable]
public class RainShaderData
{
	public bool m_applyShaderSettings = true;

	[Range(0f, 1f)]
	public float m_rainPower;

	[Range(0f, 1f)]
	public float m_rainPowerOnTerrain;

	public float m_rainMinHeight;

	public float m_rainMaxHeight = 3000f;

	public float m_rainSpeed = 1f;

	[Range(0f, 1f)]
	public float m_rainDarkness = 0.2f;

	[Range(0f, 1f)]
	public float m_rainSmoothness = 0.9f;

	public float m_rainScale = 2f;

	public Texture2D m_rainTexture;

	public static RainShaderData Copy(RainShaderData data)
	{
		if (data == null)
		{
			return new RainShaderData();
		}
		return new RainShaderData
		{
			m_applyShaderSettings = data.m_applyShaderSettings,
			m_rainDarkness = data.m_rainDarkness,
			m_rainMaxHeight = data.m_rainMaxHeight,
			m_rainMinHeight = data.m_rainMinHeight,
			m_rainPower = data.m_rainPower,
			m_rainSpeed = data.m_rainSpeed,
			m_rainScale = data.m_rainScale,
			m_rainTexture = data.m_rainTexture,
			m_rainPowerOnTerrain = data.m_rainPowerOnTerrain,
			m_rainSmoothness = data.m_rainSmoothness
		};
	}

	public Vector4 GetRainDataA()
	{
		return new Vector4(m_rainPower, m_rainPowerOnTerrain, m_rainMinHeight, m_rainMaxHeight);
	}

	public void SetRainDataA(Vector4 dataA)
	{
		m_rainPower = dataA.x;
		m_rainPowerOnTerrain = dataA.y;
		m_rainMinHeight = dataA.z;
		m_rainMaxHeight = dataA.w;
	}

	public Vector4 GetRainDataB()
	{
		return new Vector4(m_rainSpeed, 1f - m_rainDarkness, m_rainSmoothness, m_rainScale);
	}

	public void SetRainDataB(Vector4 dataA)
	{
		m_rainSpeed = dataA.x;
		m_rainDarkness = 1f - Mathf.Abs(dataA.y);
		m_rainSmoothness = dataA.z;
		m_rainScale = dataA.w;
	}

	public Texture2D GetRainTexture()
	{
		return m_rainTexture;
	}

	public void SetRainTexture(Texture2D rainMap)
	{
		m_rainTexture = rainMap;
	}
}
