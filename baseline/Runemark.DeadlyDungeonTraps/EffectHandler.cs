using System.Collections;
using UnityEngine;

namespace Runemark.DeadlyDungeonTraps;

public class EffectHandler : MonoBehaviour
{
	[Min(0f)]
	public float delay;

	private Coroutine waiting;

	public virtual bool IsCommandValid(EffectHandlerCommand command, out string error)
	{
		error = "";
		return true;
	}

	public void Execute(EffectHandlerCommand command)
	{
		if (delay > 0f)
		{
			if (waiting == null)
			{
				waiting = StartCoroutine(ExecuteWithDelay(command));
			}
		}
		else
		{
			ExecuteImmediatelly(command);
		}
	}

	public void ExecuteImmediatelly(EffectHandlerCommand command)
	{
		switch (command)
		{
		case EffectHandlerCommand.PlayOnce:
			PlayOnce();
			break;
		case EffectHandlerCommand.Play:
			Play();
			break;
		case EffectHandlerCommand.Pause:
			Pause();
			break;
		case EffectHandlerCommand.Stop:
			Stop();
			break;
		}
	}

	private IEnumerator ExecuteWithDelay(EffectHandlerCommand command)
	{
		yield return new WaitForSeconds(delay);
		ExecuteImmediatelly(command);
		StopCoroutine(waiting);
		waiting = null;
	}

	public virtual void PlayOnce()
	{
	}

	public virtual void Play()
	{
	}

	public virtual void Pause()
	{
	}

	public virtual void Stop()
	{
	}
}
