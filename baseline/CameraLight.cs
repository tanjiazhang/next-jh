using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

[ExecuteAlways]
public class CameraLight : MonoBehaviour
{
	public GameObject _MainLight;

	private float initintensity;

	public bool isBuild;

	private void Awake()
	{
		HDAdditionalLightData component = GetComponent<HDAdditionalLightData>();
		if (component != null)
		{
			initintensity = component.intensity;
		}
	}

	private void Start()
	{
		HDAdditionalLightData component = GetComponent<HDAdditionalLightData>();
		if (component != null)
		{
			initintensity = component.intensity;
			component.interactsWithSky = false;
		}
	}

	private void Update()
	{
		SetCameraDir();
	}

	private void OnDestroy()
	{
	}

	private void SetCameraDir()
	{
		Camera main = Camera.main;
		if (!(main == null))
		{
			base.gameObject.transform.forward = main.transform.forward;
			if (_MainLight != null)
			{
				Vector3 forward = base.gameObject.transform.forward;
				Vector3 forward2 = _MainLight.transform.forward;
				float num = Mathf.Clamp01(Vector3.Dot(forward, forward2));
				float intensity = initintensity * (1f - num);
				GetComponent<Light>().intensity = intensity;
			}
		}
	}
}
