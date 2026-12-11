using UnityEngine;

namespace ProceduralWorlds.HDRPTOD;

public class HDRPTimeOfDaySeasonProfile : ScriptableObject
{
	public float m_seasonTransitionDuration = 2000f;

	[Range(0f, 3.99f)]
	public float m_season;

	public Color m_seasonWinterTint = Color.white;

	public Color m_seasonSpringTint = Color.white;

	public Color m_seasonSummerTint = Color.white;

	public Color m_seasonAutumnTint = Color.white;

	[SerializeField]
	[HideInInspector]
	private float m_savedSeason;

	public const string m_globalSeasonTint = "_PW_Global_SeasonalTint";

	public const string m_shaderSeasonColorShift = "_PW_SeasonalTintAmount";

	public void Reset()
	{
		Shader.SetGlobalFloat("_PW_SeasonalTintAmount", 0f);
		m_season = m_savedSeason;
	}

	public void Setup()
	{
		m_savedSeason = m_season;
	}

	public void Apply(bool active, bool applicationPlaying)
	{
		ApplySeasons(active, applicationPlaying);
	}

	public string GetCurrentSeason()
	{
		string text = "";
		if (m_season > 0f && m_season < 1f)
		{
			return "Winter";
		}
		if (m_season > 1f && m_season < 2f)
		{
			return "Spring";
		}
		if (m_season > 2f && m_season < 3f)
		{
			return "Summer";
		}
		return "Autumn";
	}

	private void ApplySeasons(bool active, bool applicationPlaying)
	{
		if (active)
		{
			if (applicationPlaying)
			{
				UpdateSeasonValue();
			}
			Color color = GetActualSeasonalTintColor();
			if (color == Color.black)
			{
				color = Color.white;
			}
			Shader.SetGlobalColor("_PW_Global_SeasonalTint", ColorInvert(color));
		}
		else
		{
			Shader.SetGlobalColor("_PW_Global_SeasonalTint", ColorInvert(Color.white));
		}
	}

	private Color GetActualSeasonalTintColor()
	{
		Color color = Color.white;
		if (m_season < 1f)
		{
			if (color != m_seasonWinterTint)
			{
				color = Color.Lerp(m_seasonWinterTint, m_seasonSpringTint, m_season);
			}
		}
		else if (m_season < 2f)
		{
			if (color != m_seasonSpringTint)
			{
				color = Color.Lerp(m_seasonSpringTint, m_seasonSummerTint, m_season - 1f);
			}
		}
		else if (m_season < 3f)
		{
			if (color != m_seasonSummerTint)
			{
				color = Color.Lerp(m_seasonSummerTint, m_seasonAutumnTint, m_season - 2f);
			}
		}
		else if (color != m_seasonAutumnTint)
		{
			color = Color.Lerp(m_seasonAutumnTint, m_seasonWinterTint, m_season - 3f);
		}
		return color;
	}

	private void UpdateSeasonValue()
	{
		m_season = Mathf.Lerp(m_season, 3.9999f, Time.deltaTime / m_seasonTransitionDuration);
		if (m_season > 3.98f)
		{
			m_season = 0f;
		}
	}

	public static Color ColorInvert(Color color)
	{
		Color result = default(Color);
		result.r = 1f - color.r;
		result.g = 1f - color.g;
		result.b = 1f - color.b;
		result.a = 1f - color.a;
		return result;
	}
}
