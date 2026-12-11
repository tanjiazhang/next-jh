using System;
using UnityEngine;

namespace ProceduralWorlds.HDRPTOD;

[Serializable]
public class SandShaderData
{
	public bool m_applyShaderSettings = true;

	[Range(0f, 1f)]
	public float m_sandPower;

	[Range(0f, 1f)]
	public float m_sandPowerOnTerrain;

	public float m_sandContrast = 2f;

	public float m_sandWorldScale = 0.1f;

	public float m_sandMaxHeight = 3000f;

	public Texture2D m_sandAlbedo;

	public Texture2D m_sandNormal;

	public Texture2D m_sandMask;

	public static SandShaderData Copy(SandShaderData data)
	{
		if (data == null)
		{
			return new SandShaderData();
		}
		return new SandShaderData
		{
			m_applyShaderSettings = data.m_applyShaderSettings,
			m_sandAlbedo = data.m_sandAlbedo,
			m_sandContrast = data.m_sandContrast,
			m_sandMask = data.m_sandMask,
			m_sandMaxHeight = data.m_sandMaxHeight,
			m_sandNormal = data.m_sandNormal,
			m_sandPower = data.m_sandPower,
			m_sandPowerOnTerrain = data.m_sandPowerOnTerrain,
			m_sandWorldScale = data.m_sandWorldScale
		};
	}

	public Vector4 GetSandDataA()
	{
		return new Vector4(m_sandPower, m_sandMaxHeight, m_sandContrast, m_sandWorldScale);
	}

	public void SetSandDataA(Vector4 data)
	{
		m_sandPower = data.x;
		m_sandMaxHeight = data.y;
		m_sandContrast = data.z;
		m_sandWorldScale = data.w;
	}

	public Texture2D GetSandAlbedo()
	{
		return m_sandAlbedo;
	}

	public Texture2D GetSandNormal()
	{
		return m_sandNormal;
	}

	public Texture2D GetSandMask()
	{
		return m_sandMask;
	}

	public void SetSandTextures(Texture2D albedo, Texture2D normal, Texture2D mask)
	{
		m_sandAlbedo = albedo;
		m_sandNormal = normal;
		m_sandMask = mask;
	}
}
