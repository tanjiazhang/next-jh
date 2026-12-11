using UnityEngine;

namespace Runemark.DeadlyDungeonTraps;

[AddComponentMenu("Deadly Dungeon Traps/Mechanisms/Particle")]
[HelpURL("https://traps.runemarkstudio.com/traps/trap-mechanism/particle")]
public class TrapParticle : TrapMechanism
{
	public ParticleSystem particle;

	private ParticleSystem.MainModule psMain;

	private float duration;

	private float pauseTime;

	private void OnEnable()
	{
		psMain = particle.main;
		duration = psMain.duration;
	}

	protected override bool Process()
	{
		if (particle.isPaused || particle.isStopped)
		{
			particle.Play();
			pauseTime = duration;
		}
		else if (Cooldown > 0f)
		{
			pauseTime -= Time.deltaTime;
			if (pauseTime <= 0f)
			{
				particle.Stop();
				return true;
			}
		}
		return false;
	}
}
