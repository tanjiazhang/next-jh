using System.Runtime.CompilerServices;
using Runemark.DeadlyDungeonTraps;
using UnityEngine;

public class ExampleDamageable : MonoBehaviour, IDamageable
{
	public int Health = 100;

	public void TakeDamage(DamageResult result)
	{
		Health -= result.damage;
		_ = Health;
		_ = 0;
	}

	[SpecialName]
	Transform IDamageable.get_transform()
	{
		return base.transform;
	}
}
