using System.Collections.Generic;
using UnityEngine;

namespace Runemark.DeadlyDungeonTraps;

[AddComponentMenu("Deadly Dungeon Traps/Damage System/Damage Source")]
[HelpURL("https://traps.runemarkstudio.com/traps/damage-system/damage-source")]
public class DamageSource : EffectHandler
{
	public enum Mode
	{
		Volume,
		Contact,
		Particle,
		Ray
	}

	public enum Duration
	{
		Once,
		Continuos,
		ControlledByMechanism
	}

	public Mode mode;

	public Duration duration;

	public float maxDistance;

	public LayerMask layerMask;

	[Min(0f)]
	public float tickCooldown = 1f;

	public DamageResult damage;

	private float nextTick;

	private Dictionary<GameObject, float> collisionLog = new Dictionary<GameObject, float>();

	private void Update()
	{
		if (duration != Duration.ControlledByMechanism && nextTick > 0f)
		{
			nextTick -= Time.deltaTime;
		}
		if (mode == Mode.Contact && duration == Duration.Once)
		{
			List<GameObject> list = new List<GameObject>();
			foreach (KeyValuePair<GameObject, float> item in collisionLog)
			{
				if (item.Value + 0.5f <= Time.time)
				{
					list.Add(item.Key);
				}
			}
			foreach (GameObject item2 in list)
			{
				collisionLog.Remove(item2);
			}
		}
		if (mode == Mode.Ray && nextTick <= 0f && Physics.Raycast(new Ray(base.transform.position, base.transform.forward), out var hitInfo, maxDistance, layerMask, QueryTriggerInteraction.Ignore))
		{
			TryApplyDamage(hitInfo.collider.gameObject, new DamageResult(damage));
			nextTick = tickCooldown;
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (mode == Mode.Contact && duration != Duration.Continuos && duration != Duration.ControlledByMechanism)
		{
			GameObject gameObject = collision.gameObject;
			if (!collisionLog.ContainsKey(gameObject))
			{
				TryApplyDamage(gameObject, new DamageResult(damage)
				{
					point = collision.contacts[0].point,
					direction = collision.contacts[0].normal
				});
				collisionLog.Add(gameObject, Time.time);
			}
		}
	}

	private void OnCollisionStay(Collision collision)
	{
		if (mode == Mode.Contact && duration != Duration.Once && !(nextTick > 0f))
		{
			TryApplyDamage(collision.gameObject, new DamageResult(damage)
			{
				point = collision.contacts[0].point,
				direction = collision.contacts[0].normal
			});
			nextTick = tickCooldown;
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (mode == Mode.Volume && duration != Duration.Continuos && duration != Duration.ControlledByMechanism)
		{
			GameObject gameObject = other.gameObject;
			if (!collisionLog.ContainsKey(gameObject))
			{
				TryApplyDamage(gameObject, new DamageResult(damage)
				{
					direction = base.transform.position - gameObject.transform.position
				});
				collisionLog.Add(gameObject, 0f);
			}
		}
	}

	private void OnTriggerStay(Collider other)
	{
		if (mode == Mode.Volume && duration != Duration.Once && !(nextTick > 0f))
		{
			TryApplyDamage(other.gameObject, new DamageResult(damage)
			{
				direction = base.transform.position - other.transform.position
			});
			nextTick = tickCooldown;
		}
	}

	private void OnTriggerExit(Collider other)
	{
		GameObject key = other.gameObject;
		if (collisionLog.ContainsKey(key))
		{
			collisionLog.Remove(key);
		}
	}

	private void OnParticleCollision(GameObject other)
	{
		if (mode == Mode.Particle && !(nextTick > 0f))
		{
			TryApplyDamage(other.gameObject, new DamageResult(damage));
			nextTick = tickCooldown;
		}
	}

	private void TryApplyDamage(GameObject targetGO, DamageResult result)
	{
		if (!(targetGO == null))
		{
			IDamageable component = targetGO.GetComponent<IDamageable>();
			if (component != null)
			{
				ApplyDamage(component, result);
			}
		}
	}

	protected virtual void ApplyDamage(IDamageable target, DamageResult result)
	{
		result.source = this;
		target.TakeDamage(result);
	}

	protected void ResetCollisionLog()
	{
		collisionLog.Clear();
	}

	public override bool IsCommandValid(EffectHandlerCommand command, out string error)
	{
		error = "";
		if (duration != Duration.ControlledByMechanism)
		{
			error = "ERROR: set the duration of the Damage Source to 'ControlledByMechanism'";
			return false;
		}
		if (command != EffectHandlerCommand.PlayOnce)
		{
			error = "ERROR: Damage Source only can react to Play and Stop commands!";
			return false;
		}
		return base.IsCommandValid(command, out error);
	}

	public override void PlayOnce()
	{
		nextTick = 0f;
	}
}
