using UnityEngine;

namespace SweetPotato;

public class PlayerLightComponent : MonoBehaviour
{
	private GameObject m_Light;

	public void Awake()
	{
		m_Light = new GameObject();
		m_Light.name = "PointLight";
		m_Light.transform.parent = base.gameObject.transform;
		m_Light.transform.localRotation = Quaternion.identity;
		m_Light.transform.localPosition = Vector3.zero;
		Light light = m_Light.AddComponent<Light>();
		light.type = LightType.Point;
		light.range = 3f;
		light.intensity = 1f;
		light.cullingMask = 1 << LayerMask.NameToLayer("PlayerLayer");
	}

	public void OnDestroy()
	{
		m_Light = null;
	}

	public void Update()
	{
		if (CameraController.Instance != null)
		{
			Vector3 position = PlayerController.Instance.Position - CameraController.Instance.gameObject.transform.rotation * Vector3.forward * 1f;
			position += new Vector3(0f, 1.5f, 0f);
			m_Light.transform.position = position;
		}
	}
}
