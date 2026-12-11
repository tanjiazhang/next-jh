using System;
using UnityEngine;

namespace SweetPotato;

public class ColliderTriggerHook : MonoBehaviour
{
	public Action<Collider> mOnTriggerEnter;

	public Action<Collider> mOnTriggerStay;

	public Action<Collider> mOnTriggerExit;

	private void OnTriggerEnter(Collider other)
	{
		mOnTriggerEnter?.Invoke(other);
	}

	private void OnTriggerStay(Collider other)
	{
		mOnTriggerStay?.Invoke(other);
	}

	private void OnTriggerExit(Collider other)
	{
		mOnTriggerExit?.Invoke(other);
	}
}
