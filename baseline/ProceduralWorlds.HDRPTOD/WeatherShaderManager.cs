using UnityEngine;

namespace ProceduralWorlds.HDRPTOD;

[ExecuteAlways]
public class WeatherShaderManager : MonoBehaviour
{
	[SerializeField]
	private static WeatherShaderManager m_instance;

	public static bool AllowGlobalShaderUpdates;

	public WeatherShaderData m_shaderData = new WeatherShaderData();

	public static WeatherShaderManager Instance => m_instance;

	private void OnEnable()
	{
		m_instance = this;
		AllowGlobalShaderUpdates = false;
	}

	public static void ApplyAllShaderValues(WeatherShaderData shaderData)
	{
		if (shaderData != null && AllowGlobalShaderUpdates)
		{
			ApplyRainShaderValues(shaderData.m_rainShaderData);
			ApplySnowShaderValues(shaderData.m_snowShaderData);
			ApplySandShaderValues(shaderData.m_sandShaderData);
			AllowGlobalShaderUpdates = false;
		}
	}

	public static WeatherShaderData GetAllShaderValues()
	{
		return new WeatherShaderData
		{
			m_rainShaderData = GetRainShaderValues(),
			m_snowShaderData = GetSnowShaderValues(),
			m_sandShaderData = GetSandShaderValues()
		};
	}

	public static RainShaderData GetRainShaderValues()
	{
		RainShaderData rainShaderData = new RainShaderData();
		rainShaderData.SetRainDataA(Shader.GetGlobalVector(WeatherShaderID.m_TOD_RainDataA));
		rainShaderData.SetRainDataB(Shader.GetGlobalVector(WeatherShaderID.m_TOD_RainDataB));
		rainShaderData.SetRainTexture((Texture2D)Shader.GetGlobalTexture(WeatherShaderID.m_TOD_RainMap));
		return rainShaderData;
	}

	public static SnowShaderData GetSnowShaderValues()
	{
		SnowShaderData snowShaderData = new SnowShaderData();
		snowShaderData.SetSnowDataA(Shader.GetGlobalVector(WeatherShaderID.m_TOD_SnowDataA));
		snowShaderData.SetSnowDataB(Shader.GetGlobalVector(WeatherShaderID.m_TOD_SnowDataB));
		snowShaderData.SetSnowTextures((Texture2D)Shader.GetGlobalTexture(WeatherShaderID.m_TOD_SnowAlbedo), (Texture2D)Shader.GetGlobalTexture(WeatherShaderID.m_TOD_SnowNormal), (Texture2D)Shader.GetGlobalTexture(WeatherShaderID.m_TOD_SnowMask));
		snowShaderData.SetSnowColor(Shader.GetGlobalColor(WeatherShaderID.m_TOD_SnowColor));
		return snowShaderData;
	}

	public static SandShaderData GetSandShaderValues()
	{
		SandShaderData sandShaderData = new SandShaderData();
		sandShaderData.SetSandDataA(Shader.GetGlobalVector(WeatherShaderID.m_TOD_SandDataA));
		sandShaderData.SetSandTextures((Texture2D)Shader.GetGlobalTexture(WeatherShaderID.m_TOD_SandAlbedo), (Texture2D)Shader.GetGlobalTexture(WeatherShaderID.m_TOD_SandNormal), (Texture2D)Shader.GetGlobalTexture(WeatherShaderID.m_TOD_SandMask));
		return sandShaderData;
	}

	public static MiscShaderData GetMiscShaderValues()
	{
		MiscShaderData miscShaderData = new MiscShaderData();
		miscShaderData.SetMiscDataA(Shader.GetGlobalVector(WeatherShaderID.m_TOD_WeatherDataA));
		miscShaderData.SetWeatherMask((Texture2D)Shader.GetGlobalTexture(WeatherShaderID.m_TOD_WeatherMask));
		return miscShaderData;
	}

	public static void ResetAllWeatherPowerValues(WeatherShaderData shaderData)
	{
		if (shaderData != null)
		{
			if (shaderData.m_rainShaderData.m_applyShaderSettings)
			{
				ResetRainPower(value: false, RainShaderData.Copy(shaderData.m_rainShaderData));
			}
			if (shaderData.m_snowShaderData.m_applyShaderSettings)
			{
				ResetSnowPower(value: false, SnowShaderData.Copy(shaderData.m_snowShaderData));
			}
			if (shaderData.m_sandShaderData.m_applyShaderSettings)
			{
				ResetSandPower(value: false, SandShaderData.Copy(shaderData.m_sandShaderData));
			}
		}
	}

	public static void ResetRainPower(bool value, RainShaderData rainShaderData)
	{
		if (rainShaderData != null)
		{
			if (value)
			{
				rainShaderData.m_rainPower = 1f;
				rainShaderData.m_rainPowerOnTerrain = 1f;
			}
			else
			{
				rainShaderData.m_rainPower = 0f;
				rainShaderData.m_rainPowerOnTerrain = 0f;
			}
			rainShaderData.m_applyShaderSettings = true;
			ApplyRainShaderValues(rainShaderData);
		}
	}

	public static void ResetSnowPower(bool value, SnowShaderData snowShaderData)
	{
		if (snowShaderData != null)
		{
			if (value)
			{
				snowShaderData.m_snowPower = 1f;
				snowShaderData.m_snowPowerOnTerrain = 1f;
			}
			else
			{
				snowShaderData.m_snowPower = 0f;
				snowShaderData.m_snowPowerOnTerrain = 0f;
			}
			snowShaderData.m_applyShaderSettings = true;
			ApplySnowShaderValues(snowShaderData);
		}
	}

	public static void ResetSandPower(bool value, SandShaderData sandShaderData)
	{
		if (sandShaderData != null)
		{
			if (value)
			{
				sandShaderData.m_sandPower = 1f;
				sandShaderData.m_sandPowerOnTerrain = 1f;
			}
			else
			{
				sandShaderData.m_sandPower = 0f;
				sandShaderData.m_sandPowerOnTerrain = 0f;
			}
			sandShaderData.m_applyShaderSettings = true;
			ApplySandShaderValues(sandShaderData);
		}
	}

	public static void ApplyRainShaderValues(RainShaderData rainShaderData)
	{
		if (rainShaderData != null && rainShaderData.m_applyShaderSettings)
		{
			Shader.SetGlobalVector(WeatherShaderID.m_TOD_RainDataA, rainShaderData.GetRainDataA());
			Shader.SetGlobalVector(WeatherShaderID.m_TOD_RainDataB, rainShaderData.GetRainDataB());
			Shader.SetGlobalTexture(WeatherShaderID.m_TOD_RainMap, rainShaderData.GetRainTexture());
		}
	}

	public static void ApplySnowShaderValues(SnowShaderData snowShaderData)
	{
		if (snowShaderData != null && snowShaderData.m_applyShaderSettings)
		{
			Shader.SetGlobalVector(WeatherShaderID.m_TOD_SnowDataA, snowShaderData.GetSnowDataA());
			Shader.SetGlobalVector(WeatherShaderID.m_TOD_SnowDataB, snowShaderData.GetSnowDataB());
			Shader.SetGlobalTexture(WeatherShaderID.m_TOD_SnowAlbedo, snowShaderData.GetSnowAlbedo());
			Shader.SetGlobalTexture(WeatherShaderID.m_TOD_SnowNormal, snowShaderData.GetSnowNormal());
			Shader.SetGlobalTexture(WeatherShaderID.m_TOD_SnowMask, snowShaderData.GetSnowMask());
			Shader.SetGlobalFloat(WeatherShaderID.m_TOD_Legacy_Snow_Power, snowShaderData.GetSnowDataA().x);
			Shader.SetGlobalFloat(WeatherShaderID.m_TOD_Legacy_Snow_MinHeight, snowShaderData.GetSnowDataA().z);
			Shader.SetGlobalFloat(WeatherShaderID.m_TOD_Legacy_Snow_Blend, snowShaderData.GetSnowDataB().y);
			Shader.SetGlobalColor(WeatherShaderID.m_TOD_SnowColor, snowShaderData.GetSnowColor());
		}
	}

	public static void ApplySandShaderValues(SandShaderData sandShaderData)
	{
		if (sandShaderData != null && sandShaderData.m_applyShaderSettings)
		{
			Shader.SetGlobalVector(WeatherShaderID.m_TOD_SandDataA, sandShaderData.GetSandDataA());
			Shader.SetGlobalTexture(WeatherShaderID.m_TOD_SandAlbedo, sandShaderData.GetSandAlbedo());
			Shader.SetGlobalTexture(WeatherShaderID.m_TOD_SandNormal, sandShaderData.GetSandNormal());
			Shader.SetGlobalTexture(WeatherShaderID.m_TOD_SandMask, sandShaderData.GetSandMask());
		}
	}

	public static void ApplyMiscShaderValues(MiscShaderData miscShaderData)
	{
		if (miscShaderData != null && miscShaderData.m_applyShaderSettings)
		{
			Shader.SetGlobalVector(WeatherShaderID.m_TOD_WeatherDataA, miscShaderData.GetMiscDataA());
			Shader.SetGlobalTexture(WeatherShaderID.m_TOD_WeatherMask, miscShaderData.GetWeatherMask());
		}
	}
}
