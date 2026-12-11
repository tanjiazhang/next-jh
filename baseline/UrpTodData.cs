using UnityEngine;

[ExecuteAlways]
public class UrpTodData : MonoBehaviour
{
	public Color FogColor;

	public Material material;

	public float FogStart;

	public float FogEnd;

	public float EmbientIntensity = 1f;

	public float reflectionIntensity = 0.5f;

	public ReflectionProbe reflectionProbe;

	private void Start()
	{
	}

	public void OnEnable()
	{
		UpdateSetting();
	}

	private void UpdateSetting()
	{
		RenderSettings.ambientIntensity = EmbientIntensity;
		RenderSettings.fogStartDistance = FogStart;
		RenderSettings.fogEndDistance = FogEnd;
		RenderSettings.fogColor = FogColor;
		RenderSettings.sun = GetComponentInChildren<Light>();
		RenderSettings.reflectionIntensity = reflectionIntensity;
		reflectionProbe = GetComponentInChildren<ReflectionProbe>();
		reflectionProbe.enabled = true;
		if (material != null)
		{
			RenderSettings.skybox = material;
		}
	}
}
