using System;
using UnityEngine;

namespace ProceduralWorlds.HDRPTOD;

[Serializable]
public class OverrideVolumeLocalFog
{
	public bool m_enabled;

	public bool m_useTODParameters = true;

	public float m_scaleMultiplier = 1f;

	public Color m_scatteringAlbedo = Color.white;

	public Color m_scatteringAlbedoMultiplier = Color.white;

	public float m_fogDistance = 150f;

	public float m_fogDistanceMultiplier = 1f;

	public float m_renderDistance = 1000f;

	public Texture m_densityMask;

	public Vector3 m_scrollSpeed = Vector3.zero;

	public Vector3 m_tiling = Vector3.one;
}
