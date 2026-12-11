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

	// 还原补丁：反编译器将显式接口属性 getter 输出成了方法，改为属性
	Transform IDamageable.transform => base.transform;
}
