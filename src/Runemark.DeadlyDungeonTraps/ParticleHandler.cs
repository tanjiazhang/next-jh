using System.Collections;
using UnityEngine;

namespace Runemark.DeadlyDungeonTraps;

[AddComponentMenu("Deadly Dungeon Traps/Effect Handlers/Particle", 1)]
[HelpURL("https://traps.runemarkstudio.com/traps/effect-handlers/particle-handler")]
public class ParticleHandler : EffectHandler
{
	public enum Mode
	{
		Normal,
		Instantiate
	}

	public ParticleSystem particle;

	public Mode mode;

	private Coroutine stop;

	public override bool IsCommandValid(EffectHandlerCommand command, out string error)
	{
		error = "";
		if (mode == Mode.Instantiate && command != EffectHandlerCommand.PlayOnce)
		{
			error = "ERROR: Particle Handler only can react to PlayOnce command when it's set to Instantiate mode!";
			return false;
		}
		return base.IsCommandValid(command, out error);
	}

	public override void PlayOnce()
	{
		switch (mode)
		{
		case Mode.Normal:
			particle.Play();
			stop = StartCoroutine(StopWithDelay(particle.main.duration));
			break;
		case Mode.Instantiate:
		{
			ParticleSystem particleSystem = Object.Instantiate(particle, base.transform.position, base.transform.rotation);
			Object.Destroy(particleSystem.gameObject, particleSystem.main.duration);
			break;
		}
		}
	}

	public override void Play()
	{
		if (mode == Mode.Normal)
		{
			particle.Play();
		}
	}

	public override void Pause()
	{
		if (mode == Mode.Normal)
		{
			particle.Pause();
		}
	}

	public override void Stop()
	{
		if (mode == Mode.Normal)
		{
			particle.Stop();
		}
	}

	private IEnumerator StopWithDelay(float time)
	{
		yield return new WaitForSeconds(time);
		Stop();
		if (stop != null)
		{
			StopCoroutine(stop);
			stop = null;
		}
	}
}
