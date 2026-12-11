using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

namespace ProceduralWorlds.HDRPTOD;

[ExecuteAlways]
public class HDRPTimeOfDayOverrideVolume : MonoBehaviour
{
	public OverrideVolumeSettings m_volumeSettings = new OverrideVolumeSettings();

	public OverrideVolumeLocalFog m_localFogSettings = new OverrideVolumeLocalFog();

	[SerializeField]
	private LocalVolumetricFog m_localFog;

	[SerializeField]
	private int m_id;

	[SerializeField]
	private Bounds m_bounds;

	[SerializeField]
	private bool m_isInBounds;

	[SerializeField]
	private Vector3 m_lastScale = Vector3.zero;

	[SerializeField]
	private Vector3 m_lastPosition = Vector3.zero;

	private void OnEnable()
	{
		Setup();
		m_bounds = BuildAndGetBounds();
	}

	private void OnDestroy()
	{
		if (HDRPTimeOfDay.Instance != null)
		{
			m_isInBounds = HDRPTimeOfDay.Instance.RemoveOverrideVolume(m_id);
		}
		HDRPTimeOfDayOverrideVolumeController instance = HDRPTimeOfDayOverrideVolumeController.Instance;
		if (instance != null)
		{
			instance.RemoveOverrideVolume(this, m_volumeSettings.m_volumeType);
		}
	}

	private void OnDisable()
	{
		if (HDRPTimeOfDay.Instance != null)
		{
			m_isInBounds = HDRPTimeOfDay.Instance.RemoveOverrideVolume(m_id);
		}
	}

	private void OnDrawGizmos()
	{
		if (m_volumeSettings.m_drawGimzo && !m_volumeSettings.m_drawGizmoSelectedOnly)
		{
			Gizmos.color = m_volumeSettings.m_gizmoColor;
			Gizmos.matrix = Matrix4x4.TRS(base.transform.position, base.transform.rotation, m_bounds.size);
			Gizmos.DrawCube(Vector3.zero, Vector3.one);
		}
	}

	private void OnDrawGizmosSelected()
	{
		if (m_volumeSettings.m_drawGimzo || m_volumeSettings.m_drawGizmoSelectedOnly)
		{
			Gizmos.color = m_volumeSettings.m_gizmoColor;
			Gizmos.matrix = Matrix4x4.TRS(base.transform.position, base.transform.rotation, m_bounds.size);
			Gizmos.DrawCube(Vector3.zero, Vector3.one);
			if (m_lastScale != base.transform.localScale || m_lastPosition != base.transform.position)
			{
				m_bounds = BuildAndGetBounds();
				ApplyLocalFogVolume(runTimeSyncOnly: true);
				m_lastScale = base.transform.localScale;
				m_lastPosition = base.transform.position;
			}
		}
	}

	private void Update()
	{
		if (!(HDRPTimeOfDay.Instance == null) && HDRPTimeOfDay.Instance.UseOverrideVolumes && Application.isPlaying)
		{
			IsInBounds(HDRPTimeOfDay.Instance.GetOverrideVolumeTransform());
			if (m_localFogSettings.m_enabled)
			{
				ApplyLocalFogVolume(runTimeSyncOnly: true);
			}
		}
	}

	public void Setup(int ID = -1)
	{
		if (ID != -1)
		{
			m_id = ID;
		}
		LoadVolume();
	}

	public void LoadVolume()
	{
		m_isInBounds = false;
	}

	public void IsInBounds(Transform player)
	{
		if (base.enabled && player != null)
		{
			if (m_bounds.Contains(player.position))
			{
				m_isInBounds = HDRPTimeOfDay.Instance.AddOverrideVolume(m_id, this);
			}
			else if (m_isInBounds)
			{
				m_isInBounds = HDRPTimeOfDay.Instance.RemoveOverrideVolume(m_id);
			}
		}
	}

	public void SetupVolumeTypeToController()
	{
		HDRPTimeOfDayOverrideVolumeController instance = HDRPTimeOfDayOverrideVolumeController.Instance;
		if (!m_volumeSettings.m_addOverrideVolumeType)
		{
			if (instance != null && m_volumeSettings.m_removeFromController)
			{
				instance.RemoveOverrideVolume(this, m_volumeSettings.m_volumeType);
			}
		}
		else if (instance != null)
		{
			instance.AddOverrideVolume(this, m_volumeSettings.m_volumeType);
		}
	}

	public void ApplyLocalFogVolume(bool runTimeSyncOnly)
	{
		if (m_localFogSettings.m_enabled)
		{
			HDRPTimeOfDay instance = HDRPTimeOfDay.Instance;
			if (instance == null)
			{
				return;
			}
			if (m_localFog == null)
			{
				m_localFog = GetComponent<LocalVolumetricFog>();
				if (m_localFog == null)
				{
					m_localFog = base.gameObject.AddComponent<LocalVolumetricFog>();
				}
			}
			if (m_localFog != null)
			{
				m_localFog.enabled = base.enabled;
				if (m_localFogSettings.m_useTODParameters)
				{
					m_localFog.parameters.albedo = instance.GetCurrentFogColor() * m_localFogSettings.m_scatteringAlbedoMultiplier;
					m_localFog.parameters.meanFreePath = instance.GetCurrentLocalFogDistance() / m_localFogSettings.m_fogDistanceMultiplier;
				}
				else
				{
					m_localFog.parameters.albedo = m_localFogSettings.m_scatteringAlbedo;
					m_localFog.parameters.meanFreePath = m_localFogSettings.m_fogDistance * m_localFogSettings.m_fogDistanceMultiplier;
				}
				m_localFog.parameters.size = base.transform.localScale * m_localFogSettings.m_scaleMultiplier;
				if (!runTimeSyncOnly)
				{
					m_localFog.parameters.volumeMask = m_localFogSettings.m_densityMask;
					m_localFog.parameters.textureScrollingSpeed = m_localFogSettings.m_scrollSpeed;
					m_localFog.parameters.textureTiling = m_localFogSettings.m_tiling;
					m_localFog.parameters.distanceFadeStart = m_localFogSettings.m_renderDistance;
					m_localFog.parameters.distanceFadeEnd = m_localFogSettings.m_renderDistance;
				}
			}
		}
		else if (m_localFog != null)
		{
			Object.DestroyImmediate(m_localFog);
		}
	}

	public void RemoveLocalFogVolume()
	{
		if (m_localFog != null)
		{
			Object.DestroyImmediate(m_localFog);
		}
	}

	public Bounds BuildAndGetBounds()
	{
		m_lastScale = base.transform.localScale;
		return new Bounds(base.transform.position, new Vector3(base.transform.localScale.x, base.transform.localScale.y, base.transform.localScale.z));
	}

	private void EditorUpdate()
	{
	}
}
