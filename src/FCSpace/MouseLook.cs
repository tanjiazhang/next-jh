using System.Collections;
using UnityEngine;

namespace FCSpace;

public class MouseLook : MonoBehaviour
{
	public float mouseSensitivity = 100f;

	public float clampAngle = 80f;

	private float rotY;

	private float rotX;

	private bool canLook;

	private void Start()
	{
		Cursor.visible = false;
		Cursor.lockState = CursorLockMode.Locked;
		Vector3 eulerAngles = base.transform.localRotation.eulerAngles;
		rotY = eulerAngles.y;
		rotX = eulerAngles.x;
		StartCoroutine(StartLooking());
	}

	private IEnumerator StartLooking()
	{
		yield return new WaitForSeconds(0.3f);
		canLook = true;
	}

	private void LateUpdate()
	{
		if (canLook)
		{
			float axis = Input.GetAxis("Mouse X");
			float num = 0f - Input.GetAxis("Mouse Y");
			rotY += axis * mouseSensitivity * Time.deltaTime;
			rotX += num * mouseSensitivity * Time.deltaTime;
			rotX = Mathf.Clamp(rotX, 0f - clampAngle, clampAngle);
			Quaternion rotation = Quaternion.Euler(rotX, rotY, 0f);
			base.transform.rotation = rotation;
		}
	}
}
