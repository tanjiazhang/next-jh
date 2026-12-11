using System;
using UnityEngine;

namespace SweetPotato.Event_CaiDian;

public class EventCaiDian_Dian : MonoBehaviour
{
	public Transform m_CheackTarget;

	public Action m_OnDianEnter;

	private long sfxId = -1L;

	public void Awake()
	{
		sfxId = EffectManager.Instance.PlayEffect(this, "sfx_tongyong_lizi", base.gameObject, follow: true);
	}

	public void SetTarget(Transform transform)
	{
		m_CheackTarget = transform;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.TryGetComponent<UnitController>(out var component) && component.transform == m_CheackTarget)
		{
			m_OnDianEnter?.Invoke();
		}
	}

	private void OnDestroy()
	{
		if (sfxId != -1)
		{
			EffectManager.Instance.RemoveEffect(sfxId);
		}
	}
}
