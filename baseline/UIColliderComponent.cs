using System;
using UnityEngine;

public class UIColliderComponent : MonoBehaviour
{
	public Action<Collision2D> On_CollisionEnter2D;

	public Action<Collision2D> On_CollisionExit2D;

	public Action<Collision2D> On_CollisionStay2D;

	public Action<Collider2D> On_TriggerEnter2D;

	public Action<Collider2D> On_TriggerExit2D;

	public Action<Collider2D> On_TriggerStay2D;

	private void OnCollisionEnter2D(Collision2D collision)
	{
		On_CollisionEnter2D?.Invoke(collision);
	}

	private void OnCollisionExit2D(Collision2D collision)
	{
		On_CollisionExit2D?.Invoke(collision);
	}

	private void OnCollisionStay2D(Collision2D collision)
	{
		On_CollisionStay2D?.Invoke(collision);
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		On_TriggerEnter2D?.Invoke(collision);
	}

	private void OnTriggerStay2D(Collider2D collision)
	{
		On_TriggerStay2D?.Invoke(collision);
	}

	private void OnTriggerExit2D(Collider2D collision)
	{
		On_TriggerExit2D?.Invoke(collision);
	}
}
