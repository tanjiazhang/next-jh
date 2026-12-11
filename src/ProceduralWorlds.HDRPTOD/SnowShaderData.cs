using System;
using UnityEngine;

namespace ProceduralWorlds.HDRPTOD;

[Serializable]
public class SnowShaderData
{
	public bool m_applyShaderSettings = true;

	[Range(0f, 1f)]
	public float m_snowPower;

	[Range(0f, 1f)]
	public float m_snowPowerOnTerrain;

	public float m_snowMinHeight;

	[Range(0f, 1f)]
	public float m_snowAge = 1f;

	public float m_snowContrast = 2f;

	public float m_snowWorldScale = 0.1f;

	public Texture2D m_snowAlbedo;

	public Texture2D m_snowNormal;

	public Texture2D m_snowMask;

	[ColorUsage(true, true)]
	public Color m_snowColor = new Color(1f, 1f, 1f, 1f);

	public static SnowShaderData Copy(SnowShaderData data)
	{
		if (data == null)
		{
			return new SnowShaderData();
		}
		return new SnowShaderData
		{
			m_applyShaderSettings = data.m_applyShaderSettings,
			m_snowAge = data.m_snowAge,
			m_snowAlbedo = data.m_snowAlbedo,
			m_snowContrast = data.m_snowContrast,
			m_snowMask = data.m_snowMask,
			m_snowMinHeight = data.m_snowMinHeight,
			m_snowNormal = data.m_snowNormal,
			m_snowPower = data.m_snowPower,
			m_snowWorldScale = data.m_snowWorldScale,
			m_snowPowerOnTerrain = data.m_snowPowerOnTerrain,
			m_snowColor = data.m_snowColor
		};
	}

	public Vector4 GetSnowDataA()
	{
		return new Vector4(m_snowPower, m_snowPowerOnTerrain, m_snowMinHeight, m_snowAge);
	}

	public void SetSnowDataA(Vector4 data)
	{
		m_snowPower = data.x;
		m_snowPowerOnTerrain = data.y;
		m_snowMinHeight = data.z;
		m_snowAge = data.w;
	}

	public Vector4 GetSnowDataB()
	{
		Vector4 globalVector = Shader.GetGlobalVector(WeatherShaderID.m_TOD_SnowDataB);
		return new Vector4(m_snowWorldScale, m_snowContrast, globalVector.z, globalVector.w);
	}

	public void SetSnowDataB(Vector4 data)
	{
		m_snowWorldScale = data.x;
		m_snowContrast = data.y;
	}

	public Texture2D GetSnowAlbedo()
	{
		return m_snowAlbedo;
	}

	public Texture2D GetSnowNormal()
	{
		return m_snowNormal;
	}

	public Texture2D GetSnowMask()
	{
		return m_snowMask;
	}

	public Color GetSnowColor()
	{
		return m_snowColor;
	}

	public void SetSnowColor(Color color)
	{
		m_snowColor = color;
	}

	public void SetSnowTextures(Texture2D albedo, Texture2D normal, Texture2D mask)
	{
		m_snowAlbedo = albedo;
		m_snowNormal = normal;
		m_snowMask = mask;
	}
}
