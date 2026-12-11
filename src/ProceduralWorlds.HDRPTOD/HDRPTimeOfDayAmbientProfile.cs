using UnityEngine;
using UnityEngine.Audio;

namespace ProceduralWorlds.HDRPTOD;

public class HDRPTimeOfDayAmbientProfile : ScriptableObject
{
	public AudioMixerGroup m_audioMixer;

	public AudioClip m_morningAmbient;

	public AudioClip m_afternoonAmbient;

	public AudioClip m_eveningAmbient;

	public AudioClip m_nightAmbient;

	public float m_masterVolume = 0.55f;

	public float m_weatherVolumeMultiplier = 0.25f;

	public Vector4 m_timeOfDayIntervals = new Vector4(0f, 0.25f, 0.5f, 0.75f);

	private bool m_validated;

	public bool ProcessAmbientAudio(AudioSource sourceActive, AudioSource sourceBlend, float time, float blendTime, bool initilized, HDRPTimeOfDay timeOfDay)
	{
		if (!m_validated)
		{
			m_validated = Validate();
		}
		sourceActive.outputAudioMixerGroup = m_audioMixer;
		sourceBlend.outputAudioMixerGroup = m_audioMixer;
		bool result = false;
		if (m_validated)
		{
			GetCurrentClips(time, out var clipA, out var clipB);
			if (sourceActive.clip != clipA)
			{
				sourceActive.Stop();
				sourceActive.clip = clipA;
				sourceActive.Play();
				if (!initilized)
				{
					sourceActive.volume = m_masterVolume;
				}
				else
				{
					sourceActive.volume = 0f;
					result = true;
				}
			}
			if (timeOfDay.WeatherActive())
			{
				sourceActive.volume = Mathf.Lerp(0f, m_masterVolume * m_weatherVolumeMultiplier, blendTime);
			}
			else
			{
				sourceActive.volume = Mathf.Lerp(0f, m_masterVolume, blendTime);
			}
			if (sourceBlend.clip != clipB)
			{
				sourceBlend.Stop();
				sourceBlend.clip = clipB;
				sourceBlend.Play();
				if (!initilized)
				{
					sourceActive.volume = 0f;
				}
				else
				{
					sourceActive.volume = m_masterVolume;
					result = true;
				}
			}
			if (timeOfDay.WeatherActive())
			{
				sourceBlend.volume = Mathf.Lerp(m_masterVolume * m_weatherVolumeMultiplier, 0f, blendTime);
			}
			else
			{
				sourceBlend.volume = Mathf.Lerp(m_masterVolume, 0f, blendTime);
			}
		}
		return result;
	}

	private void GetCurrentClips(float time, out AudioClip clipA, out AudioClip clipB)
	{
		if (time >= m_timeOfDayIntervals.x && time < m_timeOfDayIntervals.y)
		{
			clipA = m_morningAmbient;
			clipB = m_nightAmbient;
		}
		else if (time >= m_timeOfDayIntervals.y && time < m_timeOfDayIntervals.z)
		{
			clipA = m_afternoonAmbient;
			clipB = m_morningAmbient;
		}
		else if (time >= m_timeOfDayIntervals.z && time < m_timeOfDayIntervals.w)
		{
			clipA = m_eveningAmbient;
			clipB = m_afternoonAmbient;
		}
		else
		{
			clipA = m_nightAmbient;
			clipB = m_eveningAmbient;
		}
	}

	private bool Validate()
	{
		if (m_audioMixer == null)
		{
			Debug.LogWarning("audio mixer is null, this can be left null but it's recommended to use a audio mixer to control the volume independently.");
		}
		if (m_morningAmbient == null)
		{
			Debug.LogWarning("Morning clip is null");
			return false;
		}
		if (m_afternoonAmbient == null)
		{
			Debug.LogWarning("Afternoon clip is null");
			return false;
		}
		if (m_eveningAmbient == null)
		{
			Debug.LogWarning("Evening clip is null");
			return false;
		}
		if (m_nightAmbient == null)
		{
			Debug.LogWarning("Night clip is null");
			return false;
		}
		return true;
	}
}
