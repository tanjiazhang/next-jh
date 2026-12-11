using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Runemark.DeadlyDungeonTraps;

[AddComponentMenu("Deadly Dungeon Traps/Trap", -10)]
[HelpURL("https://traps.runemarkstudio.com/traps/introduction")]
public class Trap : MonoBehaviour
{
	public enum StartMode
	{
		OnAwake,
		OnEvent
	}

	public StartMode startMode;

	public bool Sync = true;

	public List<TrapMechanismElement> Mechanisms = new List<TrapMechanismElement>();

	public bool isActive { get; private set; }

	private void Awake()
	{
		if (startMode == StartMode.OnAwake)
		{
			DoActivate();
		}
	}

	public void Activate()
	{
		if (startMode == StartMode.OnEvent)
		{
			DoActivate();
		}
	}

	public void Deactivate()
	{
		isActive = false;
		foreach (TrapMechanismElement mechanism in Mechanisms)
		{
			mechanism.Element.Deactivate();
		}
	}

	public void Toggle()
	{
		if (isActive)
		{
			Deactivate();
		}
		else
		{
			Activate();
		}
	}

	private void DoActivate()
	{
		isActive = true;
		foreach (TrapMechanismElement mechanism in Mechanisms)
		{
			if (!(mechanism.Element == null))
			{
				if (Sync || mechanism.Delay == 0f)
				{
					mechanism.Element.Activate();
				}
				else
				{
					StartCoroutine(ActivateMechanism(mechanism.Element, mechanism.Delay));
				}
			}
		}
	}

	private IEnumerator ActivateMechanism(TrapMechanism m, float time)
	{
		yield return new WaitForSeconds(time);
		m.Activate();
	}
}
