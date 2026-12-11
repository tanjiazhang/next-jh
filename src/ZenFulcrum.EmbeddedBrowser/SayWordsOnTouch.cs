using System;
using System.Collections;
using UnityEngine;

namespace ZenFulcrum.EmbeddedBrowser;

public class SayWordsOnTouch : MonoBehaviour
{
	[Serializable]
	public class Verse
	{
		public float delay;

		[Multiline]
		public string textHTML;

		public float dwellTime = 5f;
	}

	public Verse[] thingsToSay;

	private bool triggered;

	private bool stillTriggered;

	public float extraLeaveRange;

	public static int ActiveSpeakers { get; private set; }

	public void OnTriggerEnter(Collider other)
	{
		if (!triggered && (bool)other.GetComponent<PlayerInventory>())
		{
			triggered = true;
			stillTriggered = true;
			ActiveSpeakers++;
			StartCoroutine(SayStuff());
			BoxCollider component = GetComponent<BoxCollider>();
			if ((bool)component)
			{
				Vector3 size = component.size;
				size.x += extraLeaveRange * 2f;
				size.y += extraLeaveRange * 2f;
				size.z += extraLeaveRange * 2f;
				component.size = size;
			}
		}
	}

	private IEnumerator SayStuff()
	{
		int idx = 0;
		while (idx < thingsToSay.Length && stillTriggered)
		{
			yield return new WaitForSeconds(thingsToSay[idx].delay);
			if (!stillTriggered)
			{
				break;
			}
			HUDManager.Instance.Say(thingsToSay[idx].textHTML, thingsToSay[idx].dwellTime);
			int num = idx + 1;
			idx = num;
		}
		ActiveSpeakers--;
		UnityEngine.Object.Destroy(base.gameObject);
	}

	public void OnTriggerExit(Collider other)
	{
		if ((bool)other.GetComponent<PlayerInventory>())
		{
			stillTriggered = false;
		}
	}
}
