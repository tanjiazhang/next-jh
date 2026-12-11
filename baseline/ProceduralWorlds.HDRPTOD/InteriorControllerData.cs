using System;
using UnityEngine;

namespace ProceduralWorlds.HDRPTOD;

[Serializable]
public class InteriorControllerData
{
	public bool m_isEnabled = true;

	public InteriorParticleRenderMode m_onEnterRenderMode;

	public AudioReverbPreset m_interiorReverbPreset = AudioReverbPreset.Room;

	public bool m_useBoundsSettings = true;

	public float m_boundsMultiplier = 2.5f;

	public Vector4 m_particleCollisionSettings = new Vector4(1f, 1f, 1f, 0f);

	public bool m_blendFog;

	public float m_fogFadeAmount = 0.05f;
}
