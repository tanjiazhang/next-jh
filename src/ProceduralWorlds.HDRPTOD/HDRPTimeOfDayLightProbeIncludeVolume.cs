using UnityEngine;

namespace ProceduralWorlds.HDRPTOD;

[ExecuteAlways]
public class HDRPTimeOfDayLightProbeIncludeVolume : MonoBehaviour
{
	public bool m_useAsIgnoreVolume;

	public Color m_gizmoColor = new Color(0f, 1f, 0f, 0.5f);

	private Bounds m_bounds;

	private void OnEnable()
	{
		if (HDRPTimeOfDay.Instance != null)
		{
			HDRPTimeOfDay.Instance.AddLightProbeIncludeVolume(this);
		}
	}

	private void OnDisable()
	{
		if (HDRPTimeOfDay.Instance != null)
		{
			HDRPTimeOfDay.Instance.RemoveLightProbeIncludeVolume(this);
		}
	}

	private void OnDrawGizmosSelected()
	{
		RefreshBounds();
		Gizmos.color = m_gizmoColor;
		Gizmos.matrix = Matrix4x4.TRS(base.transform.position, base.transform.rotation, base.transform.localScale);
		Gizmos.DrawCube(Vector3.zero, Vector3.one);
	}

	public bool PositionInBounds(Vector3 position, out bool isIgnore, bool refreshBounds = false)
	{
		isIgnore = m_useAsIgnoreVolume;
		if (refreshBounds)
		{
			RefreshBounds();
		}
		Vector3 point = base.transform.InverseTransformPoint(position);
		return m_bounds.Contains(point);
	}

	public void RefreshBounds()
	{
		m_bounds = new Bounds(Vector3.zero, Vector3.one);
	}
}
