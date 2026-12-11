using UnityEngine;

[ExecuteInEditMode]
public class AudioStartTime : MonoBehaviour
{
	public float StartTime = 2f;

	private void OnEnable()
	{
		GetComponent<AudioSource>().time = StartTime;
	}
}
