using System;
using UnityEngine;

namespace ProceduralWorlds.HDRPTOD;

[Serializable]
public class InteriorControllerGizmoSettings
{
	public bool m_drawGizmo = true;

	public bool m_drawGizmoSelectedOnly = true;

	public Color m_gizmoColor = new Color(0f, 1f, 0f, 0.25f);

	public Color m_gizmoColorFog = new Color(0f, 0f, 1f, 0.25f);

	public GizmoRenderShapeMode m_gizmoRenderMode;

	public void SetGizmoRenderMode(Collider collider)
	{
		if (collider == null)
		{
			m_gizmoRenderMode = GizmoRenderShapeMode.None;
		}
		else if (collider.GetType() == typeof(CapsuleCollider) || collider.GetType() == typeof(SphereCollider))
		{
			m_gizmoRenderMode = GizmoRenderShapeMode.Sphere;
		}
		else if (collider.GetType() == typeof(BoxCollider))
		{
			m_gizmoRenderMode = GizmoRenderShapeMode.Box;
		}
		else
		{
			m_gizmoRenderMode = GizmoRenderShapeMode.None;
		}
	}

	public void DrawGizmo(Transform objectTransform, Bounds bounds, bool isEnabled, bool isWireFrame = false, bool isFogBounds = false)
	{
		if (!m_drawGizmo || !(objectTransform != null))
		{
			return;
		}
		Gizmos.matrix = Matrix4x4.TRS(objectTransform.position, objectTransform.rotation, bounds.size);
		if (!isFogBounds)
		{
			Gizmos.color = (isEnabled ? m_gizmoColor : (m_gizmoColor / 2.5f));
		}
		else
		{
			Gizmos.color = (isEnabled ? m_gizmoColorFog : (m_gizmoColorFog / 2.5f));
		}
		switch (m_gizmoRenderMode)
		{
		case GizmoRenderShapeMode.Sphere:
			if (isWireFrame)
			{
				Gizmos.DrawWireSphere(Vector3.zero, 1f);
			}
			else
			{
				Gizmos.DrawSphere(Vector3.zero, 1f);
			}
			break;
		case GizmoRenderShapeMode.Box:
			if (isWireFrame)
			{
				Gizmos.DrawWireCube(Vector3.zero, Vector3.one);
			}
			else
			{
				Gizmos.DrawCube(Vector3.zero, Vector3.one);
			}
			break;
		}
	}
}
