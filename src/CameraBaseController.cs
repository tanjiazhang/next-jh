using UnityEngine;

public class CameraBaseController : MonoBehaviour
{
	public Camera m_postContortCamera;

	protected virtual void Awake()
	{
	}

	public void SetCameraPos(Vector3 pos)
	{
		if (!float.IsInfinity(pos.x) && !float.IsNaN(pos.x) && !float.IsInfinity(pos.y) && !float.IsNaN(pos.y) && !float.IsInfinity(pos.z) && !float.IsNaN(pos.z))
		{
			base.transform.position = pos - Vector3.up;
		}
	}

	public void SetCameraRot(Transform obj, Vector3 offset)
	{
		if (obj != null)
		{
			if (Physics.Raycast(new Ray(base.transform.position, obj.position + offset), out var hitInfo, Vector3.Distance(base.transform.position, obj.position + offset), 0))
			{
				base.transform.position = hitInfo.point;
			}
			base.transform.LookAt(obj.position + offset);
		}
	}
}
