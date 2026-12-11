using SweetPotato;
using UnityEngine;

public class Hehua : MonoBehaviour
{
	private Rigidbody rb;

	private BoxCollider BoxCollider;

	private void FixedUpdate()
	{
		if (BoxCollider == null)
		{
			BoxCollider = GetComponent<BoxCollider>();
		}
		if (rb == null)
		{
			rb = GetComponent<Rigidbody>();
		}
		if (!(rb == null) && !(WorldManager.Instance.m_PlayerEntity.m_UnitController == null))
		{
			if ((WorldManager.Instance.m_PlayerEntity.m_UnitController as PlayerController).m_PlayerStateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_RUN_WATER)
			{
				rb.isKinematic = true;
				rb.constraints = RigidbodyConstraints.FreezeAll;
				BoxCollider.enabled = false;
			}
			else if (rb.isKinematic)
			{
				rb.isKinematic = false;
				rb.constraints = (RigidbodyConstraints)116;
				BoxCollider.enabled = true;
			}
			if (rb.velocity.magnitude > 1f)
			{
				rb.velocity = Vector3.one;
			}
		}
	}

	private void OnDestroy()
	{
		rb = GetComponent<Rigidbody>();
		if (rb != null)
		{
			Object.Destroy(rb);
		}
		BoxCollider = GetComponent<BoxCollider>();
		if (BoxCollider != null)
		{
			Object.Destroy(BoxCollider);
		}
	}
}
