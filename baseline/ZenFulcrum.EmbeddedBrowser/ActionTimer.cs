using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace ZenFulcrum.EmbeddedBrowser;

public class ActionTimer : MonoBehaviour
{
	[Serializable]
	public class TimedAction
	{
		public float delay;

		public UnityEvent action;
	}

	public TimedAction[] thingsToDo;

	private bool triggered;

	public void OnTriggerEnter(Collider other)
	{
		if (!triggered && (bool)other.GetComponent<PlayerInventory>())
		{
			triggered = true;
			StartCoroutine(DoThings());
		}
	}

	private IEnumerator DoThings()
	{
		int idx = 0;
		while (idx < thingsToDo.Length)
		{
			yield return new WaitForSeconds(thingsToDo[idx].delay);
			thingsToDo[idx].action.Invoke();
			int num = idx + 1;
			idx = num;
		}
	}
}
