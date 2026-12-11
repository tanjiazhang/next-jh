using UnityEngine;
using UnityEngine.Events;

namespace Runemark.DeadlyDungeonTraps;

[AddComponentMenu("Deadly Dungeon Traps/Trigger", -1)]
[HelpURL("https://traps.runemarkstudio.com/traps/triggering-a-trap")]
[RequireComponent(typeof(BoxCollider))]
public class TrapTrigger : MonoBehaviour
{
	public enum Action
	{
		Activate,
		Deactivate,
		Toggle
	}

	public enum Interaction
	{
		None,
		KeyCode,
		UnityInput
	}

	public Trap trap;

	public Action action;

	[Min(0f)]
	public float cooldown;

	public string[] tagMask = new string[0];

	public Interaction interaction;

	public KeyCode key;

	public string input;

	public UnityEvent onTriggerEnter;

	public UnityEvent onTriggerExit;

	public UnityEvent onActivate;

	public UnityEvent onDeactivate;

	private float nextSendTime;

	public float Temperature => Mathf.Clamp01(nextSendTime);

	private void OnEnable()
	{
		GetComponent<BoxCollider>().isTrigger = true;
	}

	private void Update()
	{
		if (nextSendTime > 0f)
		{
			nextSendTime -= Time.deltaTime;
		}
	}

	protected void DoAction()
	{
		if (nextSendTime > 0f)
		{
			return;
		}
		switch (action)
		{
		case Action.Activate:
			if (trap != null)
			{
				trap.Activate();
			}
			onActivate.Invoke();
			break;
		case Action.Deactivate:
			if (trap != null)
			{
				trap.Deactivate();
			}
			onDeactivate.Invoke();
			break;
		case Action.Toggle:
			if (trap != null)
			{
				trap.Toggle();
				if (trap.isActive)
				{
					onActivate.Invoke();
				}
				else
				{
					onDeactivate.Invoke();
				}
			}
			break;
		}
		nextSendTime = cooldown;
	}

	private void OnTriggerEnter(Collider other)
	{
		GameObject otherGO = other.gameObject;
		if (CheckTag(otherGO))
		{
			onTriggerEnter.Invoke();
			if (interaction == Interaction.None)
			{
				DoAction();
			}
		}
	}

	private void OnTriggerStay(Collider other)
	{
		GameObject otherGO = other.gameObject;
		if (CheckTag(otherGO))
		{
			bool num = interaction == Interaction.KeyCode && Input.GetKey(key);
			bool flag = interaction == Interaction.UnityInput && Input.GetButton(input);
			if (num || flag)
			{
				DoAction();
			}
		}
	}

	private void OnTriggerExit(Collider other)
	{
		GameObject otherGO = other.gameObject;
		if (CheckTag(otherGO))
		{
			onTriggerExit.Invoke();
		}
	}

	private bool CheckTag(GameObject otherGO)
	{
		if (otherGO == null)
		{
			return false;
		}
		string[] array = tagMask;
		foreach (string text in array)
		{
			if (otherGO.CompareTag(text))
			{
				return true;
			}
		}
		return false;
	}
}
