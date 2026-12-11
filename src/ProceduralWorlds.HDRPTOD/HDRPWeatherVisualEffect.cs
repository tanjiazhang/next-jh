using System;
using System.Collections;
using UnityEngine;
using UnityEngine.VFX;

namespace ProceduralWorlds.HDRPTOD;

[Serializable]
public class HDRPWeatherVisualEffect
{
	public string m_name;

	public bool m_followPlayer;

	public bool m_setPlayerYPosition;

	public bool m_canUnderwaterControl = true;

	public float m_offset;

	public bool m_mainEffect;

	public VisualEffectAsset m_overrideAsset;

	public VisualEffect m_visualEffect;

	public float m_stopWaitTime = 15f;

	private bool m_readyToBeDestroyed;

	public void SetOverrideAsset()
	{
		if (m_overrideAsset != null)
		{
			m_visualEffect.visualEffectAsset = m_overrideAsset;
		}
	}

	public IEnumerator StopVFX()
	{
		m_readyToBeDestroyed = false;
		yield return new WaitForEndOfFrame();
		if (m_visualEffect != null)
		{
			m_visualEffect.Stop();
			yield return new WaitForSeconds(m_stopWaitTime);
		}
		m_readyToBeDestroyed = true;
	}

	public bool ReadyToBeDestroyed()
	{
		return m_readyToBeDestroyed;
	}
}
