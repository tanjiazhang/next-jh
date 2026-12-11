using RayFire;
using UnityEngine;

public class ApplyDamageScript : MonoBehaviour
{
	public RayfireRigid rigid;

	public float damageValue = 50f;

	public Transform damagePoint;

	public float damageRadius = 2f;

	public Collider coll;

	private void Update()
	{
		if (Input.GetKeyDown("space") && rigid != null)
		{
			Vector3 vector = Vector3.zero;
			if (damagePoint != null)
			{
				vector = damagePoint.position;
			}
			rigid.ApplyDamage(damageValue, vector, damageRadius, coll);
		}
	}
}
