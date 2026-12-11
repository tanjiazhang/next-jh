using System;
using System.Runtime.CompilerServices;
using Runemark.DeadlyDungeonTraps;
using UnityEngine;
using UnityEngine.Events;

public class DamageableExample : MonoBehaviour, IDamageable
{
	[Serializable]
	public class DamageEvent : UnityEvent<float>
	{
	}

	public int MaxHP = 100;

	private int currHP = 100;

	public DamageEvent OnDamage;

	public UnityEvent OnDeath;

	private void OnEnable()
	{
		currHP = MaxHP;
		OnDamage.Invoke(currHP);
	}

	public void TakeDamage(DamageResult result)
	{
		currHP -= result.damage;
		OnDamage.Invoke(currHP);
		if (currHP <= 0)
		{
			OnDeath.Invoke();
		}
	}

	[SpecialName]
	Transform IDamageable.get_transform()
	{
		return base.transform;
	}
}
