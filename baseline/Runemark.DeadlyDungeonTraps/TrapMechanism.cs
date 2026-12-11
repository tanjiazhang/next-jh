using System;
using System.Collections.Generic;
using UnityEngine;

namespace Runemark.DeadlyDungeonTraps;

public abstract class TrapMechanism : MonoBehaviour
{
	public enum PlayMode
	{
		OnlyOnce,
		Loop
	}

	[Serializable]
	public class EffectElement
	{
		[EventFilter]
		public MechanismEvents onEvent;

		public EffectHandler effect;

		[CommandFilter]
		public EffectHandlerCommand command;

		public void SendCommand()
		{
			effect?.Execute(command);
		}
	}

	public PlayMode playMode;

	[Min(0f)]
	public float Cooldown;

	public bool ResetOnFinish;

	public List<EffectElement> Effects = new List<EffectElement>();

	protected bool isActive;

	private float nextActivate = -1f;

	protected bool justStarted;

	public void Activate()
	{
		isActive = true;
		justStarted = true;
		OnActivate();
	}

	public void Deactivate()
	{
		isActive = false;
		OnDeActivate();
	}

	public virtual bool ValidateMechanicsmEvent(MechanismEvents e)
	{
		bool result = true;
		switch (e)
		{
		case MechanismEvents.LoopStart:
		case MechanismEvents.LoopEnd:
			result = playMode == PlayMode.Loop;
			break;
		case MechanismEvents.LoopReverseStart:
		case MechanismEvents.LoopReverseEnd:
			result = false;
			break;
		}
		return result;
	}

	private void Update()
	{
		if (!isActive)
		{
			return;
		}
		nextActivate -= Time.deltaTime;
		if (nextActivate > 0f)
		{
			return;
		}
		if (justStarted)
		{
			if (playMode == PlayMode.Loop)
			{
				OnLoopStart();
			}
			justStarted = false;
		}
		if (!Process())
		{
			return;
		}
		switch (playMode)
		{
		case PlayMode.Loop:
			nextActivate = Cooldown;
			justStarted = true;
			OnLoopEnd();
			break;
		case PlayMode.OnlyOnce:
			Deactivate();
			if (ResetOnFinish)
			{
				ResetMechanism();
			}
			break;
		}
	}

	protected abstract bool Process();

	protected virtual void OnActivate()
	{
		HandleEffect(MechanismEvents.Activate);
	}

	protected virtual void OnDeActivate()
	{
		HandleEffect(MechanismEvents.Deactivate);
	}

	protected virtual void OnLoopStart()
	{
		HandleEffect(MechanismEvents.LoopStart);
	}

	protected virtual void OnLoopEnd()
	{
		HandleEffect(MechanismEvents.LoopEnd);
	}

	protected void HandleEffect(MechanismEvents e)
	{
		foreach (EffectElement effect in Effects)
		{
			if (effect.onEvent == e)
			{
				effect.SendCommand();
			}
		}
	}

	protected virtual void ResetMechanism()
	{
	}
}
