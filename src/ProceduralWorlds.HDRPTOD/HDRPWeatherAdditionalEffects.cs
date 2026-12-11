using System;
using UnityEngine;

namespace ProceduralWorlds.HDRPTOD;

[Serializable]
public class HDRPWeatherAdditionalEffects
{
	public string m_name;

	public bool m_active;

	public bool m_allowInRandomization = true;

	public GameObject m_effect;

	public AudioClip m_effectAudio;

	public bool m_loopAudio = true;

	[Range(0f, 1f)]
	public float m_effectVolume = 0.6f;

	public void ApplyGlobalAudioEffect(GameObject audioObject)
	{
		if (!(m_effectAudio == null) && audioObject != null)
		{
			AudioSource audioSource = audioObject.GetComponent<AudioSource>();
			if (audioSource == null)
			{
				audioSource = audioObject.AddComponent<AudioSource>();
			}
			audioSource.loop = m_loopAudio;
			audioSource.volume = m_effectVolume;
			audioSource.clip = m_effectAudio;
			if (!audioSource.isPlaying)
			{
				audioSource.Play();
			}
		}
	}
}
