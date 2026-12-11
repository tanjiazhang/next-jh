using UnityEngine;

namespace Runemark.DeadlyDungeonTraps;

[AddComponentMenu("Deadly Dungeon Traps/Damage System/Projectile")]
[HelpURL("https://traps.runemarkstudio.com/traps/trap-mechanism/trap-launcher#trap-projectile")]
public class TrapProjectile : DamageSource
{
	public bool sticky;

	public float force;

	public float distanceLeft;

	private void OnEnable()
	{
		mode = Mode.Contact;
		duration = Duration.Once;
		ResetCollisionLog();
	}

	private void Update()
	{
		float num = force * Time.deltaTime;
		base.transform.position += base.transform.forward * num;
		distanceLeft -= num;
		if (distanceLeft <= 0f)
		{
			base.gameObject.SetActive(value: false);
		}
	}

	protected override void ApplyDamage(IDamageable target, DamageResult result)
	{
		base.ApplyDamage(target, result);
		if (sticky)
		{
			base.transform.parent = target.transform;
			base.enabled = false;
		}
	}
}
