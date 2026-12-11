using UnityEngine;

namespace ProceduralWorlds.HDRPTOD;

[ExecuteInEditMode]
public class TOD_WeatherShaderManager : MonoBehaviour
{
	[Header("Rain")]
	[Range(0f, 1f)]
	public float m_rainPower;

	[Range(0f, 1f)]
	public float m_rainPowerOnTerrain;

	public float m_rainMinHeight;

	public float m_rainMaxHeight = 3000f;

	public float m_rainSpeed;

	public float m_rainScale = 1f;

	public float m_rainDarkness;

	public float m_rainSmoothness = 2f;

	public Texture2D m_rainMap;

	[Header("Sand")]
	[Range(0f, 1f)]
	public float m_sandPower;

	public float m_sandMaxHeight = 3000f;

	public float m_sandContrast;

	public float m_sandWorldScale = 1f;

	public Texture2D m_sandAlbedoMap;

	public Texture2D m_sandNormalMap;

	public Texture2D m_sandMaskMap;

	[Header("Snow")]
	[Range(0f, 1f)]
	public float m_snowPower;

	[Range(0f, 1f)]
	public float m_snowPowerOnTerrain;

	public float m_snowMinHeight;

	[Range(0f, 1f)]
	public float m_snowAge;

	public float m_snowContrast;

	public float m_snowWorldScale = 1f;

	[Range(0f, 1f)]
	public float m_snowSubsurface = 1f;

	public float m_snowBuildUp = 1f;

	public Texture2D m_snowAlbedoMap;

	public Texture2D m_snowNormalMap;

	public Texture2D m_snowMaskMap;

	private void Start()
	{
	}

	private void Update()
	{
		Shader.SetGlobalTexture("_TOD_RainMap", m_rainMap);
		Shader.SetGlobalVector("_TOD_RainDataA", new Vector4(m_rainPower, m_rainPowerOnTerrain, m_rainMinHeight, m_rainMaxHeight));
		Shader.SetGlobalVector("_TOD_RainDataB", new Vector4(m_rainSpeed, m_rainDarkness, m_rainSmoothness, m_rainScale));
		Shader.SetGlobalVector("_TOD_SandDataA", new Vector4(m_sandPower, m_sandMaxHeight, m_sandContrast, m_sandWorldScale));
		Shader.SetGlobalTexture("_TOD_SandAlbedoMap", m_sandAlbedoMap);
		Shader.SetGlobalTexture("_TOD_SandNormalMap", m_sandNormalMap);
		Shader.SetGlobalTexture("_TOD_SandMaskMap", m_sandMaskMap);
		Shader.SetGlobalVector("_TOD_SnowDataA", new Vector4(m_snowPower, m_snowPowerOnTerrain, m_snowMinHeight, m_snowAge));
		Shader.SetGlobalVector("_TOD_SnowDataB", new Vector4(m_snowWorldScale, m_snowContrast, m_snowSubsurface, m_snowBuildUp));
		Shader.SetGlobalTexture("_TOD_SnowAlbedoMap", m_snowAlbedoMap);
		Shader.SetGlobalTexture("_TOD_SnowNormalMap", m_snowNormalMap);
		Shader.SetGlobalTexture("_TOD_SnowMaskMap", m_snowMaskMap);
	}
}
