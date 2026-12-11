using System;
using System.Collections.Generic;
using UnityEngine;

namespace ProceduralWorlds.HDRPTOD;

[Serializable]
public class ThunderData
{
	public LightShadows m_shadows = LightShadows.Soft;

	public Color m_thunderLight = Color.cyan;

	public float m_temperature = 16000f;

	public float m_intesity = 40000f;

	public float m_nightTimeIntensityMultiplier = 0.005f;

	public Vector2Int m_thunderStrikeCountMinMax = new Vector2Int(1, 5);

	public float m_pauseBetweenStrike = 0.15f;

	[Range(0f, 1f)]
	public float m_volume = 0.5f;

	public List<AudioClip> m_thunderStrikeSounds = new List<AudioClip>();
}
