using UnityEngine;

[DisallowMultipleComponent]
[ExecuteInEditMode]
[RequireComponent(typeof(MeshRenderer))]
public class AGGlobalSnowHeight : MonoBehaviour
{
	[Header("Global Snow Height")]
	public float SnowMinimumHeight = -100f;

	[Range(0f, 30f)]
	public float SnowFadeHeight = 1f;

	private void Awake()
	{
		if (Application.isPlaying)
		{
			base.gameObject.GetComponent<MeshRenderer>().enabled = false;
		}
		else
		{
			base.gameObject.GetComponent<MeshRenderer>().enabled = true;
		}
	}

	private void Update()
	{
		Shader.SetGlobalFloat("AGH_SnowMinimumHeight", SnowMinimumHeight);
		Shader.SetGlobalFloat("AGH_SnowFadeHeight", SnowFadeHeight);
	}
}
