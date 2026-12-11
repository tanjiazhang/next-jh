using UnityEngine;

public class SkyTimeline : MonoBehaviour
{
	public Material SkyMaterial;

	public AnimationCurve Curve1;

	public float TimeScale1 = 20f;

	public string ShaderProperty1;

	private float startValue;

	private float currentTime;

	private void OnEnable()
	{
		currentTime = 0f;
		startValue = SkyMaterial.GetFloat(ShaderProperty1);
	}

	private void OnDisable()
	{
		SkyMaterial.SetFloat(ShaderProperty1, startValue);
	}

	private void Update()
	{
		currentTime += Time.deltaTime;
		float value = Curve1.Evaluate(currentTime / TimeScale1);
		SkyMaterial.SetFloat(ShaderProperty1, value);
	}
}
