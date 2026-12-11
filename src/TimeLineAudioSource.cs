using System;
using SweetPotato;
using UnityEngine;

public class TimeLineAudioSource : MonoBehaviour
{
	public AudioSource m_AudioSource;

	private void OnDisable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
	}

	private void OnEnable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
		if (m_AudioSource != null)
		{
			m_AudioSource.volume = (float)GameSaving.Instance.m_soundVolume;
		}
	}

	private void Awake()
	{
		if (m_AudioSource == null)
		{
			m_AudioSource = base.transform.Find("AudioSource")?.GetComponent<AudioSource>();
		}
	}

	private bool OnEvent(MPEventArgs args)
	{
		if (args.Type == MPETypes.SaveMuscSound && m_AudioSource != null)
		{
			m_AudioSource.volume = (float)GameSaving.Instance.m_soundVolume;
		}
		return true;
	}
}
