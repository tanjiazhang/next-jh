using UnityEngine;

namespace Runemark.DeadlyDungeonTraps;

[RequireComponent(typeof(AudioSource))]
[AddComponentMenu("Deadly Dungeon Traps/Effect Handlers/Audio", 0)]
[HelpURL("https://traps.runemarkstudio.com/traps/effect-handlers/audio-handler")]
public class AudioHandler : EffectHandler
{
	public AudioClip clip;

	private AudioSource source;

	private void Awake()
	{
		source = GetComponent<AudioSource>();
	}

	public override void PlayOnce()
	{
		if (!(source == null))
		{
			source.PlayOneShot(clip);
		}
	}

	public override void Play()
	{
		if (source != null)
		{
			source.clip = clip;
			source.Play();
		}
	}

	public override void Pause()
	{
		if (!(source == null))
		{
			source.Pause();
		}
	}

	public override void Stop()
	{
		if (!(source == null))
		{
			source.Stop();
		}
	}
}
