using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;

namespace ProceduralWorlds.HDRPTOD;

[Serializable]
public class UnderwaterOverrideData
{
	public UnderwaterOverrideSystemType m_systemType = UnderwaterOverrideSystemType.HDRPTimeOfDay;

	public bool m_useOverrides = true;

	public float m_seaLevel;

	public Gradient m_underwaterFogColor;

	public AnimationCurve m_underwaterFogColorMultiplier;

	public Color m_multiplyColor = Color.white;

	public bool m_useUnderwaterReverb = true;

	public UnderwaterReverbFilterSettings m_reverbFilterSettings = new UnderwaterReverbFilterSettings();

	public bool ApplySettings(float timeOfDay, Transform playerCamera, List<VisualEffect> visualEffects)
	{
		if (m_systemType != UnderwaterOverrideSystemType.Gaia && m_systemType == UnderwaterOverrideSystemType.HDRPTimeOfDay && playerCamera != null)
		{
			bool flag = playerCamera.transform.position.y < m_seaLevel;
			if (visualEffects.Count > 0)
			{
				foreach (VisualEffect visualEffect in visualEffects)
				{
					if (visualEffect != null)
					{
						if (flag)
						{
							visualEffect.enabled = false;
							visualEffect.Stop();
						}
						else
						{
							visualEffect.enabled = true;
							visualEffect.Play();
						}
					}
				}
			}
			return flag;
		}
		return false;
	}
}
