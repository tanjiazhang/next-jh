using UnityEngine;

namespace Runemark.DeadlyDungeonTraps;

public interface IDamageable
{
	Transform transform { get; }

	void TakeDamage(DamageResult result);
}
