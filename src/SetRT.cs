using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

public class SetRT : MonoBehaviour
{
	[SerializeField]
	private List<Material> materialsWithBlur = new List<Material>();

	[SerializeField]
	private CustomPassVolume cpVolume;

	private FullScreenBlur fullScreenBlur;

	public RenderTexture RenderTexture;

	private void Start()
	{
		List<CustomPass> customPasses = cpVolume.customPasses;
		fullScreenBlur = customPasses[0] as FullScreenBlur;
		Invoke("SetTexture", 2f);
	}

	private void SetTexture()
	{
		if (fullScreenBlur.renderTexture == null && Debuger.EnableLog)
		{
			Debuger.Log("Null, so not assigned yet in the custom pass Setup function.");
		}
		for (int i = 0; i < materialsWithBlur.Count; i++)
		{
			materialsWithBlur[i].SetTexture("_BlurRenderTexture", fullScreenBlur.renderTexture);
		}
	}
}
