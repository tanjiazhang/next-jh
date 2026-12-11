using UnityEngine;
using UnityEngine.Events;

namespace Runemark.DeadlyDungeonTraps;

[AddComponentMenu("Deadly Dungeon Traps/Raycast", -1)]
[HelpURL("https://traps.runemarkstudio.com/traps/raycast-triggers")]
public class TrapRaycast : MonoBehaviour
{
	public Trap trap;

	public TrapTrigger.Action action;

	public float maxDistance;

	public LayerMask layerMask;

	public string[] tagMask = new string[0];

	[SerializeField]
	private UnityEvent onRaycastHit;

	[SerializeField]
	private UnityEvent onActivate;

	[SerializeField]
	private UnityEvent onDeactivate;

	[Min(0f)]
	public float cooldown;

	private float nextSendTime;

	private void Update()
	{
		if (Physics.Raycast(new Ray(base.transform.position, base.transform.forward), out var hitInfo, maxDistance, layerMask, QueryTriggerInteraction.Ignore) && CheckTag(hitInfo.collider.gameObject))
		{
			onRaycastHit.Invoke();
			DoAction();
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
		case TrapTrigger.Action.Activate:
			if (trap != null)
			{
				trap.Activate();
			}
			onActivate.Invoke();
			break;
		case TrapTrigger.Action.Deactivate:
			if (trap != null)
			{
				trap.Deactivate();
			}
			onDeactivate.Invoke();
			break;
		case TrapTrigger.Action.Toggle:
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
