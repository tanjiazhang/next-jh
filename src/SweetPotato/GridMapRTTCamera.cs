using UnityEngine;

namespace SweetPotato;

public class GridMapRTTCamera : MonoBehaviour
{
	public Transform pivot;

	public Vector3 pivotOffset = Vector3.zero;

	public Transform target;

	public float distance = 32f;

	public float minDistance = 30f;

	public float maxDistance = 38f;

	public float zoomSpeed = 1f;

	public float xSpeed = 250f;

	public float ySpeed = 250f;

	public bool allowYTilt = true;

	public float yMinLimit = -90f;

	public float yMaxLimit = 90f;

	private float x;

	private float y;

	private float targetX;

	private float targetY;

	public float targetDistance;

	private float xVelocity = 1f;

	private float yVelocity = 1f;

	private float zoomVelocity = 1f;

	private void Start()
	{
		Vector3 localEulerAngles = base.transform.localEulerAngles;
		targetX = (x = localEulerAngles.x);
		targetY = (y = ClampAngle(localEulerAngles.y, yMinLimit, yMaxLimit));
		targetDistance = distance;
	}

	private void LateUpdate()
	{
		if (!pivot || (JingMaiGraphView.Instance != null && JingMaiGraphView.Instance.yindao))
		{
			return;
		}
		targetDistance = Mathf.Clamp(targetDistance, minDistance, maxDistance);
		if (Input.GetMouseButton(1) || (Input.GetMouseButton(0) && (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl))))
		{
			targetX += Input.GetAxis("Mouse X") * xSpeed * 0.01f;
			if (allowYTilt)
			{
				targetY -= Input.GetAxis("Mouse Y") * ySpeed * 0.01f;
				targetY = ClampAngle(targetY, yMinLimit, yMaxLimit);
			}
		}
		x = Mathf.SmoothDampAngle(x, targetX, ref xVelocity, 0.3f);
		y = (allowYTilt ? Mathf.SmoothDampAngle(y, targetY, ref yVelocity, 0.3f) : targetY);
		Quaternion quaternion = Quaternion.Euler(0f, 0f, 0f);
		distance = Mathf.SmoothDamp(distance, targetDistance, ref zoomVelocity, 0.5f);
		Vector3 localPosition = quaternion * new Vector3(0f, 0f, 0f - distance) + pivot.localPosition + pivotOffset;
		base.transform.localRotation = quaternion;
		base.transform.localPosition = localPosition;
	}

	private static float ClampAngle(float angle, float min, float max)
	{
		if (angle < -360f)
		{
			angle += 360f;
		}
		if (angle > 360f)
		{
			angle -= 360f;
		}
		return Mathf.Clamp(angle, min, max);
	}
}
