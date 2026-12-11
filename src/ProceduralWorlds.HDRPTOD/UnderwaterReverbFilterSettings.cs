using System;
using UnityEngine;

namespace ProceduralWorlds.HDRPTOD;

[Serializable]
public class UnderwaterReverbFilterSettings
{
	public float m_dryLevel = -2500f;

	public float m_room = -1000f;

	public float m_roomHF = -4000f;

	public float m_roomLF;

	public float m_decayTime = 1.49f;

	public float m_decayHFRatio = 0.1f;

	public float m_reflectionsLevel = -449f;

	public float m_reflectionsDelay;

	public float m_reverbLevel = 1700f;

	public float m_reverbDelay = 0.011f;

	public float m_hFReference = 5000f;

	public float m_lFReference = 250f;

	public float m_diffusion = 100f;

	public float m_density = 100f;

	public AudioReverbFilter ApplyReverb(AudioReverbFilter filter, Camera camera, bool underwater)
	{
		if (filter == null && camera != null)
		{
			filter = camera.gameObject.GetComponent<AudioReverbFilter>();
			if (underwater)
			{
				if (filter == null)
				{
					filter = camera.gameObject.AddComponent<AudioReverbFilter>();
				}
			}
			else if (filter != null)
			{
				UnityEngine.Object.DestroyImmediate(filter, allowDestroyingAssets: true);
				return null;
			}
		}
		if (filter != null)
		{
			filter.reverbPreset = AudioReverbPreset.User;
			filter.dryLevel = m_dryLevel;
			filter.room = m_room;
			filter.roomHF = m_roomHF;
			filter.roomLF = m_roomLF;
			filter.decayTime = m_decayTime;
			filter.decayHFRatio = m_decayHFRatio;
			filter.reflectionsLevel = m_reflectionsLevel;
			filter.reflectionsDelay = m_reflectionsDelay;
			filter.reverbLevel = m_reverbLevel;
			filter.reverbDelay = m_reverbDelay;
			filter.hfReference = m_hFReference;
			filter.lfReference = m_lFReference;
			filter.diffusion = m_diffusion;
			filter.density = m_density;
		}
		return filter;
	}

	public AudioReverbFilter ApplyReverb(AudioReverbFilter filter, Transform camera, bool underwater)
	{
		if (filter == null && camera != null)
		{
			filter = camera.gameObject.GetComponent<AudioReverbFilter>();
			if (underwater)
			{
				if (filter == null)
				{
					filter = camera.gameObject.AddComponent<AudioReverbFilter>();
				}
			}
			else if (filter != null)
			{
				UnityEngine.Object.DestroyImmediate(filter, allowDestroyingAssets: true);
				return null;
			}
		}
		if (filter != null)
		{
			filter.reverbPreset = AudioReverbPreset.User;
			filter.dryLevel = m_dryLevel;
			filter.room = m_room;
			filter.roomHF = m_roomHF;
			filter.roomLF = m_roomLF;
			filter.decayTime = m_decayTime;
			filter.decayHFRatio = m_decayHFRatio;
			filter.reflectionsLevel = m_reflectionsLevel;
			filter.reflectionsDelay = m_reflectionsDelay;
			filter.reverbLevel = m_reverbLevel;
			filter.reverbDelay = m_reverbDelay;
			filter.hfReference = m_hFReference;
			filter.lfReference = m_lFReference;
			filter.diffusion = m_diffusion;
			filter.density = m_density;
		}
		return filter;
	}
}
