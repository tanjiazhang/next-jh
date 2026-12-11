using UnityEngine;

namespace ProceduralWorlds.HDRPTOD;

public class TODFreeCamera : MonoBehaviour
{
	public bool enableInputCapture = true;

	public bool lockAndHideCursor;

	public bool holdRightMouseCapture = true;

	public float lookSpeed = 5f;

	public float moveSpeed = 5f;

	public float sprintSpeed = 50f;

	public bool m_useScrollSpeedIncrease = true;

	public float m_speedIncreaseValue = 100f;

	public float m_cameraRoll;

	public bool m_allowMouseZoomn = true;

	public float m_zoomInOutSpeed = 100f;

	private bool m_inputCaptured;

	private float m_yaw;

	private float m_pitch;

	private const string m_scrollWheelKey = "Mouse ScrollWheel";

	private const string m_mouseXKey = "Mouse X";

	private const string m_mouseYKey = "Mouse Y";

	private const string m_verticalKey = "Vertical";

	private const string m_horizontalKey = "Horizontal";

	private void Awake()
	{
		base.enabled = enableInputCapture;
	}

	private void OnEnable()
	{
		if (enableInputCapture && !holdRightMouseCapture)
		{
			CaptureInput();
		}
	}

	private void OnDisable()
	{
		ReleaseInput();
	}

	private void OnValidate()
	{
		if (Application.isPlaying)
		{
			base.enabled = enableInputCapture;
		}
	}

	private void CaptureInput()
	{
		if (lockAndHideCursor)
		{
			Cursor.lockState = CursorLockMode.Locked;
			Cursor.visible = false;
		}
		m_inputCaptured = true;
		m_yaw = base.transform.eulerAngles.y;
		m_pitch = base.transform.eulerAngles.x;
	}

	private void ReleaseInput()
	{
		if (lockAndHideCursor)
		{
			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;
		}
		m_inputCaptured = false;
	}

	private void OnApplicationFocus(bool focus)
	{
		if (m_inputCaptured && !focus)
		{
			ReleaseInput();
		}
	}

	private void Update()
	{
		if (!enableInputCapture)
		{
			return;
		}
		if (!m_inputCaptured)
		{
			if (!holdRightMouseCapture && Input.GetMouseButtonDown(0))
			{
				CaptureInput();
			}
			else if (holdRightMouseCapture && Input.GetMouseButtonDown(1))
			{
				CaptureInput();
			}
		}
		if (!m_inputCaptured)
		{
			return;
		}
		float axis = Input.GetAxis("Vertical");
		float axis2 = Input.GetAxis("Horizontal");
		float num = Time.deltaTime * (Input.GetKey(KeyCode.LeftShift) ? sprintSpeed : moveSpeed);
		float num2 = num * axis;
		float num3 = num * axis2;
		float num4 = num * ((Input.GetKey(KeyCode.E) ? 1f : 0f) - (Input.GetKey(KeyCode.Q) ? 1f : 0f));
		if (m_inputCaptured)
		{
			if (m_useScrollSpeedIncrease)
			{
				float axis3 = Input.GetAxis("Mouse ScrollWheel");
				if (axis != 0f || axis2 != 0f)
				{
					sprintSpeed += axis3 * m_speedIncreaseValue;
					if (sprintSpeed < moveSpeed)
					{
						sprintSpeed = moveSpeed;
					}
				}
				else if (m_allowMouseZoomn)
				{
					float num5 = axis3 * m_zoomInOutSpeed;
					base.transform.position += base.transform.forward * num5;
				}
			}
			if (!holdRightMouseCapture && Input.GetKeyDown(KeyCode.Escape))
			{
				ReleaseInput();
			}
			else if (holdRightMouseCapture && Input.GetMouseButtonUp(1))
			{
				ReleaseInput();
			}
		}
		float axis4 = Input.GetAxis("Mouse X");
		float axis5 = Input.GetAxis("Mouse Y");
		m_yaw = (m_yaw + lookSpeed * axis4) % 360f;
		m_pitch = (m_pitch - lookSpeed * axis5) % 360f;
		base.transform.rotation = Quaternion.AngleAxis(m_yaw, Vector3.up) * Quaternion.AngleAxis(m_pitch, Vector3.right);
		base.transform.eulerAngles = new Vector3(base.transform.eulerAngles.x, base.transform.eulerAngles.y, m_cameraRoll);
		base.transform.position += base.transform.forward * num2 + base.transform.right * num3 + Vector3.up * num4;
	}

	public void RefreshCameraRoll(float roll)
	{
		m_cameraRoll = roll;
		base.transform.eulerAngles = new Vector3(base.transform.eulerAngles.x, base.transform.eulerAngles.y, m_cameraRoll);
	}
}
