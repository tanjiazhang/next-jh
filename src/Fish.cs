using System.Collections.Generic;
using UnityEngine;

public class Fish : MonoBehaviour
{
	public GlobalFlock GlobalFlock;

	public Transform fishZone;

	public Vector2 MinMaxSpeed = new Vector2(0.1f, 0.5f);

	public float ObstacleSensingDistance = 3f;

	public Vector3 tankSize;

	public float speed;

	public float turnSpeed = 1f;

	private Vector3 averageHeading;

	private Vector3 averagePosition;

	private float neighborDistance = 5f;

	private Vector3 lastPos;

	private bool turning;

	private void Start()
	{
		speed = Random.Range(MinMaxSpeed.x, MinMaxSpeed.y);
	}

	private void UpdateBoundary()
	{
	}

	private void Update()
	{
		ApplyTankBoundary();
		if (turning)
		{
			Vector3 forward = fishZone.position - base.transform.position;
			base.transform.rotation = Quaternion.Slerp(base.transform.rotation, Quaternion.LookRotation(forward), TurnSpeed() * Time.deltaTime);
			speed = Random.Range(MinMaxSpeed.x, MinMaxSpeed.y);
		}
		else if (Random.Range(0, 5) < 1)
		{
			ApplyRules();
		}
		base.transform.Translate(0f, 0f, Time.deltaTime * speed);
	}

	private void ApplyTankBoundary()
	{
		if (Mathf.Abs(base.transform.position.x - fishZone.position.x) >= tankSize.x || Mathf.Abs(base.transform.position.y - fishZone.position.y) >= tankSize.y || Mathf.Abs(base.transform.position.z - fishZone.position.z) >= tankSize.z)
		{
			turning = true;
		}
		else
		{
			turning = false;
		}
	}

	private void ApplyRules()
	{
		List<GameObject> allFish = GlobalFlock.allFish;
		Vector3 zero = Vector3.zero;
		Vector3 zero2 = Vector3.zero;
		float num = 0.1f;
		Vector3 goalPos = GlobalFlock.goalPos;
		int num2 = 0;
		foreach (GameObject item in allFish)
		{
			if (!(item != base.gameObject))
			{
				continue;
			}
			float num3 = Vector3.Distance(item.transform.position, base.transform.position);
			if (num3 <= neighborDistance)
			{
				zero += item.transform.position;
				num2++;
				if (num3 < 0.75f)
				{
					zero2 += base.transform.position - item.transform.position;
				}
				Fish component = item.GetComponent<Fish>();
				num += component.speed;
			}
		}
		if (num2 > 0)
		{
			zero = zero / num2 + (goalPos - base.transform.position);
			speed = num / (float)num2;
			Vector3 vector = zero + zero2 - base.transform.position;
			if (vector != Vector3.zero)
			{
				base.transform.rotation = Quaternion.Slerp(base.transform.rotation, Quaternion.LookRotation(vector), TurnSpeed() * Time.deltaTime);
			}
		}
	}

	private float TurnSpeed()
	{
		return Random.Range(0.2f, 0.6f) * turnSpeed;
	}
}
