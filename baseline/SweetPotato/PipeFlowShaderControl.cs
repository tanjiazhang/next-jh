using UnityEngine;

namespace SweetPotato;

public class PipeFlowShaderControl : MonoBehaviour
{
	private Material material;

	private void Awake()
	{
		material = GetComponent<MeshRenderer>().material;
	}

	private void Update()
	{
		if (!(material == null))
		{
			material.SetFloat("_UnscaledTime", Time.unscaledTime);
		}
	}
}
