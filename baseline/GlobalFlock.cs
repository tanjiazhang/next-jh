using System.Collections.Generic;
using UnityEngine;

public class GlobalFlock : MonoBehaviour
{
	public GameObject AttachedCameraFollow;

	public GameObject AttachedCameraTarget;

	public Vector3 CameraFollowOffset = new Vector3(0f, 1f, 0f);

	public GameObject[] fishPrefabs;

	public GameObject fishArea;

	public Vector3 tankSize = new Vector3(7f, 3f, 7f);

	public Vector2 MinMaxSpeed = new Vector2(5.1f, 5.5f);

	public float TurnSpeed = 1f;

	public Vector2 MinMaxScale = new Vector2(0.5f, 2f);

	public int numFish = 30;

	public List<GameObject> allFish;

	public Vector3 goalPos = Vector3.zero;

	private void Start()
	{
		for (int i = 0; i < numFish; i++)
		{
			Vector3 localPosition = new Vector3(Random.Range(0f - tankSize.x, tankSize.x), Random.Range(0f - tankSize.y, tankSize.y), Random.Range(0f - tankSize.z, tankSize.z));
			GameObject gameObject = Object.Instantiate(fishPrefabs[Random.Range(0, fishPrefabs.Length)]);
			gameObject.transform.parent = fishArea.transform;
			gameObject.transform.localPosition = localPosition;
			gameObject.transform.localScale = Vector3.one * Random.Range(MinMaxScale.x, MinMaxScale.y);
			allFish.Add(gameObject);
			Fish fish = gameObject.AddComponent<Fish>();
			fish.fishZone = fishArea.transform;
			fish.GlobalFlock = this;
			fish.MinMaxSpeed = MinMaxSpeed;
			fish.turnSpeed = TurnSpeed;
			fish.tankSize = tankSize * Random.Range(MinMaxScale.x, MinMaxScale.y);
			if (i == 0 && AttachedCameraFollow != null)
			{
				AttachedCameraFollow.transform.parent = gameObject.transform;
				AttachedCameraFollow.transform.localPosition = CameraFollowOffset;
				AttachedCameraTarget.transform.parent = gameObject.transform;
				AttachedCameraTarget.transform.localPosition = Vector3.zero;
			}
		}
	}

	private void Update()
	{
		HandleGoalPos();
	}

	private void HandleGoalPos()
	{
		if (Random.Range(1, 10000) < 50)
		{
			goalPos = new Vector3(Random.Range(0f - tankSize.x, tankSize.x), Random.Range(0f - tankSize.y, tankSize.y), Random.Range(0f - tankSize.z, tankSize.z));
		}
	}

	private void OnDrawGizmos()
	{
		Gizmos.DrawWireCube(base.transform.position, tankSize * 2f);
	}
}
