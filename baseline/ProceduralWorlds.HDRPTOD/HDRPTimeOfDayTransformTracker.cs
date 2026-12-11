using UnityEngine;

namespace ProceduralWorlds.HDRPTOD;

[ExecuteAlways]
public class HDRPTimeOfDayTransformTracker : MonoBehaviour
{
	[SerializeField]
	[HideInInspector]
	private Transform Player;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnDestroy()
	{
	}

	private void LateUpdate()
	{
		if (Application.isPlaying)
		{
			UpdateTransform(Player);
		}
	}

	private void EditorUpdate()
	{
	}

	private void UpdateTransform(Transform player)
	{
		if (player != null)
		{
			base.gameObject.transform.SetPositionAndRotation(player.position, Quaternion.identity);
		}
	}

	public void SetNewPlayer(Transform player)
	{
		Player = player;
	}
}
