using System.Collections.Generic;
using UnityEngine;

namespace ProceduralWorlds.HDRPTOD;

[ExecuteAlways]
public class HDRPTimeOfDayLightProbeVolume : MonoBehaviour
{
	public bool m_isEnabled = true;

	[SerializeField]
	private int m_densityX = 16;

	[SerializeField]
	private int m_densityY = 8;

	[SerializeField]
	private int m_densityZ = 16;

	public bool m_useJitter = true;

	public float m_jitterAmount = 1f;

	public bool m_excludeMeshRendererBounds = true;

	public bool m_useIncludeVolumes = true;

	public bool m_testSeaLevel = true;

	public float m_seaLevel;

	public bool m_drawGizmos = true;

	public bool m_drawProbePositionGizmos;

	public Color m_boundsGizmoColor = new Color(0f, 0f, 1f, 0.25f);

	public Color m_probePositionGizmoColor = new Color(1f, 0f, 0f, 1f);

	public float m_probeGizmoSize = 0.1f;

	[SerializeField]
	private GameObject m_lastGeneratedProbes;

	[SerializeField]
	private float m_jitterValue;

	[SerializeField]
	private List<Vector3> m_probePositions = new List<Vector3>();

	[SerializeField]
	private List<HDRPTimeOfDayLightProbeIncludeVolume> m_includeVolumes = new List<HDRPTimeOfDayLightProbeIncludeVolume>();

	private List<MeshRenderer> m_renderers = new List<MeshRenderer>();

	private Vector3 m_lastPosition;

	public int DensityX
	{
		get
		{
			return m_densityX;
		}
		set
		{
			if (m_densityX != value)
			{
				m_densityX = Mathf.Clamp(value, 2, int.MaxValue);
			}
		}
	}

	public int DensityY
	{
		get
		{
			return m_densityY;
		}
		set
		{
			if (m_densityY != value)
			{
				m_densityY = Mathf.Clamp(value, 2, int.MaxValue);
			}
		}
	}

	public int DensityZ
	{
		get
		{
			return m_densityZ;
		}
		set
		{
			if (m_densityZ != value)
			{
				m_densityZ = Mathf.Clamp(value, 2, int.MaxValue);
			}
		}
	}

	private void OnEnable()
	{
		if (HDRPTimeOfDay.Instance != null)
		{
			HDRPTimeOfDay.Instance.AddLightProbeVolume(this);
		}
	}

	private void OnDisable()
	{
		if (HDRPTimeOfDay.Instance != null)
		{
			HDRPTimeOfDay.Instance.RemoveLightProbeVolume(this);
		}
	}

	private void OnDrawGizmosSelected()
	{
		if (!m_isEnabled || !m_drawGizmos)
		{
			return;
		}
		if (m_lastPosition != base.transform.position)
		{
			m_lastPosition = base.transform.position;
			BuildCachedPosition();
		}
		GetTransformSettings(out var pos, out var scale, out var rot);
		Gizmos.color = m_boundsGizmoColor;
		Gizmos.matrix = Matrix4x4.TRS(pos, rot, scale);
		Gizmos.DrawCube(Vector3.zero, Vector3.one);
		if (!m_drawProbePositionGizmos)
		{
			return;
		}
		Gizmos.color = m_probePositionGizmoColor;
		if (m_useIncludeVolumes && m_includeVolumes.Count > 0)
		{
			foreach (HDRPTimeOfDayLightProbeIncludeVolume includeVolume in m_includeVolumes)
			{
				if (!(includeVolume == null))
				{
					includeVolume.RefreshBounds();
				}
			}
		}
		foreach (Vector3 probePosition in m_probePositions)
		{
			DrawGizmoProbePosition(probePosition, scale, rot, m_probeGizmoSize);
		}
	}

	public void BuildVolumeProbes()
	{
	}

	public void Refresh()
	{
		BuildMeshRenderersInVolume();
		BuildCachedPosition();
	}

	public void BuildCachedPosition()
	{
		RefreshIncludeVolumes();
		GetTransformSettings(out var pos, out var scale, out var _);
		m_jitterValue = Random.Range(0f, m_jitterAmount);
		m_probePositions.Clear();
		m_probePositions = BuildProbePositions(pos, scale, processJitter: true);
	}

	public void AddIncludeVolume(HDRPTimeOfDayLightProbeIncludeVolume volume)
	{
		m_includeVolumes.Add(volume);
		Refresh();
	}

	public void RemoveIncludeVolume(HDRPTimeOfDayLightProbeIncludeVolume volume)
	{
		m_includeVolumes.Remove(volume);
		Refresh();
	}

	public static void RefreshAllVolumes()
	{
		HDRPTimeOfDayLightProbeVolume[] array = Object.FindObjectsOfType<HDRPTimeOfDayLightProbeVolume>();
		foreach (HDRPTimeOfDayLightProbeVolume hDRPTimeOfDayLightProbeVolume in array)
		{
			if (!(hDRPTimeOfDayLightProbeVolume == null))
			{
				hDRPTimeOfDayLightProbeVolume.Refresh();
			}
		}
	}

	public static Transform GetParent(string parentName = "Generated Light Probes")
	{
		GameObject gameObject = GameObject.Find(parentName);
		if (gameObject == null)
		{
			gameObject = new GameObject(parentName);
		}
		return gameObject.transform;
	}

	private void DrawGizmoProbePosition(Vector3 position, Vector3 scale, Quaternion rotation, float radius = 1f)
	{
		Gizmos.matrix = Matrix4x4.TRS(position, rotation, Vector3.one);
		Gizmos.DrawSphere(Vector3.zero, radius);
	}

	private void BuildMeshRenderersInVolume()
	{
		m_renderers.Clear();
		if (!m_excludeMeshRendererBounds)
		{
			return;
		}
		Collider[] array = Physics.OverlapBox(base.transform.position, base.transform.localScale / 2f, base.transform.rotation);
		if (array.Length == 0)
		{
			return;
		}
		Collider[] array2 = array;
		foreach (Collider collider in array2)
		{
			if (!(collider == null))
			{
				MeshRenderer[] componentsInChildren = collider.GetComponentsInChildren<MeshRenderer>();
				if (componentsInChildren.Length != 0)
				{
					m_renderers.AddRange(componentsInChildren);
				}
			}
		}
	}

	private void RefreshIncludeVolumes()
	{
		m_includeVolumes.Clear();
		if (!m_useIncludeVolumes || !(HDRPTimeOfDay.Instance != null))
		{
			return;
		}
		m_includeVolumes.AddRange(HDRPTimeOfDay.Instance.m_lightProbeIncludeVolumes);
		foreach (HDRPTimeOfDayLightProbeIncludeVolume includeVolume in m_includeVolumes)
		{
			if (!(includeVolume == null))
			{
				includeVolume.RefreshBounds();
			}
		}
	}

	private List<Vector3> BuildProbePositions(Vector3 pos, Vector3 scale, bool processJitter = false)
	{
		Vector3 position = GetStartPosition();
		List<Vector3> list = new List<Vector3>();
		for (int i = 0; i < m_densityX; i++)
		{
			for (int j = 0; j < m_densityY; j++)
			{
				for (int k = 0; k < m_densityZ; k++)
				{
					position.x = (float)(i + 1) * scale.x / (float)m_densityX - scale.x / (float)m_densityX / 2f + pos.x - scale.x / 2f;
					position.y = (float)(j + 1) * scale.y / (float)m_densityY - scale.y / (float)m_densityY / 2f + pos.y - scale.y / 2f;
					position.z = (float)(k + 1) * scale.z / (float)m_densityZ - scale.z / (float)m_densityZ / 2f + pos.z - scale.z / 2f;
					if (processJitter)
					{
						ApplyJitter(ref position);
					}
					bool flag = true;
					if (m_testSeaLevel && position.y <= m_seaLevel)
					{
						flag = false;
					}
					if (m_excludeMeshRendererBounds)
					{
						foreach (MeshRenderer renderer in m_renderers)
						{
							if (!(renderer == null))
							{
								Vector3 point = renderer.transform.InverseTransformPoint(position);
								if (renderer.localBounds.Contains(point))
								{
									flag = false;
									break;
								}
							}
						}
					}
					if (m_useIncludeVolumes)
					{
						foreach (HDRPTimeOfDayLightProbeIncludeVolume includeVolume in m_includeVolumes)
						{
							if (!(includeVolume == null) && includeVolume.PositionInBounds(position, out var isIgnore, refreshBounds: true))
							{
								flag = !isIgnore;
								break;
							}
						}
					}
					if (flag)
					{
						list.Add(position);
					}
				}
			}
		}
		return list;
	}

	private void ApplyJitter(ref Vector3 position)
	{
		if (m_useJitter)
		{
			bool num = Random.Range(0f, 100f) > 60f;
			bool flag = Random.Range(0f, 100f) > 60f;
			if (num)
			{
				position.x += m_jitterValue;
			}
			else
			{
				position.x -= m_jitterValue;
			}
			if (flag)
			{
				position.z += m_jitterValue;
			}
			else
			{
				position.z -= m_jitterValue;
			}
		}
	}

	private void GetTransformSettings(out Vector3 pos, out Vector3 scale, out Quaternion rot)
	{
		pos = base.transform.position;
		scale = base.transform.localScale;
		rot = base.transform.rotation;
	}

	private Vector3 GetStartPosition()
	{
		GetTransformSettings(out var pos, out var scale, out var _);
		Vector3 result = pos;
		result.x = pos.x - scale.x / 2f;
		result.y = pos.y - scale.y / 2f;
		result.z = pos.z - scale.z / 2f;
		return result;
	}
}
