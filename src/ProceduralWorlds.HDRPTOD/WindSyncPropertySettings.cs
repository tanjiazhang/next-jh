using System;
using UnityEngine;

namespace ProceduralWorlds.HDRPTOD;

[Serializable]
public class WindSyncPropertySettings
{
	public string m_windDirectionProperty = "WindDirection";

	public Vector2 m_windDirectionClamp = new Vector2(0f, 1f);

	public string m_windSpeedProperty = "WindIntensity";

	public Vector2 m_windSpeedClamp = new Vector2(0f, 5f);
}
