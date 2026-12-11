using System;
using System.Collections.Generic;
using UnityEngine;

namespace SweetPotato;

public class ParticalColliderListener : MonoBehaviour
{
	public Action<Vector3> On_ParticleCollision;

	public ParticleSystem part;

	public List<ParticleCollisionEvent> collisionEvents = new List<ParticleCollisionEvent>();

	private void Awake()
	{
		part = GetComponent<ParticleSystem>();
	}

	private void OnParticleCollision(GameObject other)
	{
		if (other.GetComponent<PlayerController>() != null)
		{
			int num = part.GetCollisionEvents(other, collisionEvents);
			for (int i = 0; i < num; i++)
			{
				Vector3 intersection = collisionEvents[i].intersection;
				_ = collisionEvents[i].velocity * 10f;
				On_ParticleCollision?.Invoke(intersection);
			}
		}
	}
}
