using System;
using UnityEngine;

namespace ProceduralWorlds.HDRPTOD;

[Serializable]
public class WeatherShaderData
{
	[HideInInspector]
	public bool m_isUsingGTS;

	public RainShaderData m_rainShaderData = new RainShaderData();

	public SnowShaderData m_snowShaderData = new SnowShaderData();

	public SandShaderData m_sandShaderData = new SandShaderData();
}
