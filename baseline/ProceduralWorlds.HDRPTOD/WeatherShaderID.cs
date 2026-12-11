using UnityEngine;

namespace ProceduralWorlds.HDRPTOD;

public static class WeatherShaderID
{
	public static readonly int m_TOD_RainDataA;

	public static readonly int m_TOD_RainDataB;

	public static readonly int m_TOD_RainMap;

	public static readonly int m_TOD_SnowDataA;

	public static readonly int m_TOD_SnowDataB;

	public static readonly int m_TOD_SnowAlbedo;

	public static readonly int m_TOD_SnowNormal;

	public static readonly int m_TOD_SnowMask;

	public static readonly int m_TOD_SnowColor;

	public static readonly int m_TOD_SandDataA;

	public static readonly int m_TOD_SandAlbedo;

	public static readonly int m_TOD_SandNormal;

	public static readonly int m_TOD_SandMask;

	public static readonly int m_TOD_WeatherDataA;

	public static readonly int m_TOD_WeatherMask;

	public static readonly int m_TOD_Legacy_Snow_Power;

	public static readonly int m_TOD_Legacy_Snow_MinHeight;

	public static readonly int m_TOD_Legacy_Snow_Blend;

	static WeatherShaderID()
	{
		m_TOD_RainDataA = Shader.PropertyToID("_PW_RainDataA");
		m_TOD_RainDataB = Shader.PropertyToID("_PW_RainDataB");
		m_TOD_RainMap = Shader.PropertyToID("_PW_RainMap");
		m_TOD_SnowDataA = Shader.PropertyToID("_PW_SnowDataA");
		m_TOD_SnowDataB = Shader.PropertyToID("_PW_SnowDataB");
		m_TOD_SnowAlbedo = Shader.PropertyToID("_PW_SnowAlbedoMap");
		m_TOD_SnowNormal = Shader.PropertyToID("_PW_SnowNormalMap");
		m_TOD_SnowMask = Shader.PropertyToID("_PW_SnowMaskMap");
		m_TOD_SnowColor = Shader.PropertyToID("_PW_SnowColor");
		m_TOD_SandDataA = Shader.PropertyToID("_PW_SandDataA");
		m_TOD_SandAlbedo = Shader.PropertyToID("_PW_SandAlbedoMap");
		m_TOD_SandNormal = Shader.PropertyToID("_PW_SandNormalMap");
		m_TOD_SandMask = Shader.PropertyToID("_PW_SandMaskMap");
		m_TOD_WeatherDataA = Shader.PropertyToID("_PW_WeatherDataA");
		m_TOD_WeatherMask = Shader.PropertyToID("_PW_WeatherMask");
		m_TOD_Legacy_Snow_Power = Shader.PropertyToID("_PW_Global_CoverLayer1Progress");
		m_TOD_Legacy_Snow_MinHeight = Shader.PropertyToID("_PW_Global_CoverLayer1FadeStart");
		m_TOD_Legacy_Snow_Blend = Shader.PropertyToID("_PW_Global_CoverLayer1FadeDist");
	}
}
