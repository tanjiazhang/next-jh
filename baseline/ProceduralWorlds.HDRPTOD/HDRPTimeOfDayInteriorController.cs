using UnityEngine;

namespace ProceduralWorlds.HDRPTOD;

[ExecuteAlways]
public class HDRPTimeOfDayInteriorController : MonoBehaviour
{
	[SerializeField]
	private Bounds m_bounds;

	[SerializeField]
	private Bounds m_blendBounds;

	[SerializeField]
	private Collider m_collider;

	[SerializeField]
	private Transform m_mainCamera;

	[SerializeField]
	private int m_priority;

	public InteriorControllerData m_controllerData = new InteriorControllerData();

	public InteriorControllerGizmoSettings m_gizmoSettings = new InteriorControllerGizmoSettings();

	public string m_colliderLayer = "Ignore Raycast";

	[SerializeField]
	private bool m_validated;

	public Bounds Bounds => m_bounds;

	public Collider Collider
	{
		get
		{
			return m_collider;
		}
		set
		{
			if (m_collider != value)
			{
				m_collider = value;
				Refresh();
			}
		}
	}

	public Transform MainCamera
	{
		get
		{
			return m_mainCamera;
		}
		set
		{
			if (m_mainCamera != value)
			{
				m_mainCamera = value;
				Refresh();
			}
		}
	}

	public int Priority
	{
		get
		{
			return m_priority;
		}
		set
		{
			if (m_priority != value)
			{
				m_priority = Mathf.Clamp(value, 0, int.MaxValue);
			}
		}
	}

	private void OnEnable()
	{
		Refresh(updateBoundsOnly: false);
		AssignController(add: true);
	}

	private void OnDestroy()
	{
		AssignController(add: false);
	}

	private void OnDrawGizmos()
	{
		if (!m_gizmoSettings.m_drawGizmoSelectedOnly)
		{
			m_gizmoSettings.DrawGizmo(base.transform, Bounds, m_controllerData.m_isEnabled);
			m_gizmoSettings.DrawGizmo(base.transform, m_blendBounds, m_controllerData.m_isEnabled, isWireFrame: true);
			if (HDRPTimeOfDay.Instance != null)
			{
				m_gizmoSettings.DrawGizmo(m_mainCamera, new Bounds(m_mainCamera.position, HDRPTimeOfDayAPI.CreateVector3FromFloat(Mathf.Lerp(0f, HDRPTimeOfDay.Instance.GetLocalFogSize() / 2f, m_controllerData.m_fogFadeAmount))), m_controllerData.m_isEnabled, isWireFrame: true, isFogBounds: true);
			}
		}
	}

	private void OnDrawGizmosSelected()
	{
		if (m_gizmoSettings.m_drawGizmoSelectedOnly)
		{
			m_gizmoSettings.DrawGizmo(base.transform, Bounds, m_controllerData.m_isEnabled);
			m_gizmoSettings.DrawGizmo(base.transform, m_blendBounds, m_controllerData.m_isEnabled, isWireFrame: true);
			if (HDRPTimeOfDay.Instance != null)
			{
				m_gizmoSettings.DrawGizmo(m_mainCamera, new Bounds(m_mainCamera.position, HDRPTimeOfDayAPI.CreateVector3FromFloat(Mathf.Lerp(0f, HDRPTimeOfDay.Instance.GetLocalFogSize() / 2f, m_controllerData.m_fogFadeAmount))), m_controllerData.m_isEnabled, isWireFrame: true, isFogBounds: true);
			}
		}
	}

	public bool IsInBounds(bool checkMainBounds = false)
	{
		if (checkMainBounds)
		{
			return CheckIfInMainBounds(m_mainCamera);
		}
		return CheckIfInBounds(m_mainCamera);
	}

	public void Refresh(bool updateBoundsOnly = true)
	{
		if (updateBoundsOnly)
		{
			UpdateBounds();
			m_gizmoSettings.SetGizmoRenderMode(m_collider);
			return;
		}
		UpdateBounds();
		m_gizmoSettings.SetGizmoRenderMode(m_collider);
		if (m_mainCamera == null)
		{
			m_mainCamera = HDRPTimeOfDayAPI.GetCamera();
		}
		if (m_mainCamera != null && Collider != null)
		{
			_ = Bounds;
			m_validated = true;
		}
		else
		{
			m_validated = false;
		}
	}

	private void AssignController(bool add)
	{
		HDRPTimeOfDay instance = HDRPTimeOfDay.Instance;
		if (instance != null)
		{
			if (add)
			{
				instance.AddInteriorController(this);
			}
			else
			{
				instance.RemoveInteriorController(this);
			}
		}
	}

	private bool CheckIfInMainBounds(Transform player)
	{
		if (m_validated && m_controllerData.m_isEnabled)
		{
			return m_bounds.Contains(player.position);
		}
		return false;
	}

	private bool CheckIfInBounds(Transform player)
	{
		if (m_validated && m_controllerData.m_isEnabled)
		{
			switch (m_controllerData.m_onEnterRenderMode)
			{
			case InteriorParticleRenderMode.BoxCollision:
				if (m_controllerData.m_useBoundsSettings)
				{
					return m_blendBounds.Contains(player.position);
				}
				return m_bounds.Contains(player.position);
			case InteriorParticleRenderMode.Disable:
				return m_bounds.Contains(player.position);
			}
		}
		return false;
	}

	private void UpdateBounds()
	{
		if (m_collider == null)
		{
			m_collider = GetComponent<Collider>();
		}
		if (m_collider != null)
		{
			m_collider.gameObject.layer = LayerMask.NameToLayer(m_colliderLayer);
		}
		m_bounds = GetBounds(m_collider);
		m_blendBounds = new Bounds(base.transform.position, m_bounds.size * m_controllerData.m_boundsMultiplier);
	}

	private Bounds GetBounds(Collider collider)
	{
		if (m_controllerData.m_useBoundsSettings)
		{
			if (collider == null)
			{
				return new Bounds(base.transform.position, Vector3.zero);
			}
			collider.isTrigger = true;
			BoxCollider component = collider.GetComponent<BoxCollider>();
			if (component != null)
			{
				return new Bounds(base.transform.position, new Vector3(component.size.x * base.transform.lossyScale.x, component.size.y * base.transform.lossyScale.y, component.size.z * base.transform.lossyScale.z));
			}
			SphereCollider component2 = collider.GetComponent<SphereCollider>();
			if (component2 != null)
			{
				return new Bounds(base.transform.position, new Vector3(component2.radius * base.transform.lossyScale.x, component2.radius * base.transform.lossyScale.y, component2.radius * base.transform.lossyScale.z));
			}
			CapsuleCollider component3 = collider.GetComponent<CapsuleCollider>();
			if (component3 != null)
			{
				return new Bounds(base.transform.position, new Vector3(component3.radius * base.transform.lossyScale.x, component3.height * base.transform.lossyScale.y, component3.radius * base.transform.lossyScale.z));
			}
			MeshCollider component4 = collider.GetComponent<MeshCollider>();
			if (component4 != null)
			{
				return new Bounds(component4.bounds.center, component4.bounds.size);
			}
			return new Bounds(base.transform.position, Vector3.zero);
		}
		return new Bounds(base.transform.position, new Vector3(m_controllerData.m_particleCollisionSettings.x * base.transform.lossyScale.x, m_controllerData.m_particleCollisionSettings.y * base.transform.lossyScale.y, m_controllerData.m_particleCollisionSettings.z * base.transform.lossyScale.z));
	}
}
