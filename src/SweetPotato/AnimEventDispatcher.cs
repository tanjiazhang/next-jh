using System;
using UnityEngine;

namespace SweetPotato;

public class AnimEventDispatcher : MonoBehaviour
{
	public delegate void AnimEvent(string eventName);

	public AnimEvent OnEvent;

	public UnitController m_UnitController;

	private void Start()
	{
		UnitController[] componentsInParent = base.gameObject.GetComponentsInParent<UnitController>(includeInactive: true);
		if (componentsInParent.Length != 0)
		{
			m_UnitController = componentsInParent[0];
		}
	}

	private void Event(string eventName)
	{
		PraseEvent(eventName);
	}

	public void LinBoLeftFeet()
	{
		throw new Exception("left");
	}

	public void LinBoRightFeet()
	{
		throw new Exception("right");
	}

	public void OnDestroy()
	{
	}

	private void PraseEvent(string eventName)
	{
		EffectEventDelegate.ParseEvent(this, eventName);
		DebugManager.ExDebugLog("PraseEvent" + eventName);
	}
}
