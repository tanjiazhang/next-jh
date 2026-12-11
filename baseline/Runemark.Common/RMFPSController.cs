using UnityEngine;

namespace Runemark.Common;

public class RMFPSController : RMBase
{
	public float mouseSensitivityX = 1f;

	public float mouseSensitivityY = 1f;

	public float walkSpeed = 10f;

	public float JumpForce = 250f;

	public LayerMask GroundedMask;

	private Vector3 _moveAmount;

	private Vector3 _smoothMoveVelocity;

	private Transform _cameraTransform;

	private float _verticalLookRotation;

	private Rigidbody _rigidbody;

	private bool _grounded;

	private bool _cursorVisible;

	public override string Title => "First Person Controller";

	public override string Description => "This is a simple FPS controller.";

	private void Start()
	{
		_cameraTransform = GetComponentInChildren<Camera>().transform;
		_rigidbody = GetComponent<Rigidbody>();
		LockMouse();
	}

	private void Update()
	{
		base.transform.Rotate(Vector3.up * Input.GetAxis("Mouse X") * mouseSensitivityX);
		_verticalLookRotation += Input.GetAxis("Mouse Y") * mouseSensitivityY;
		_verticalLookRotation = Mathf.Clamp(_verticalLookRotation, -60f, 60f);
		_cameraTransform.localEulerAngles = Vector3.left * _verticalLookRotation;
		Vector3 target = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical")).normalized * walkSpeed;
		_moveAmount = Vector3.SmoothDamp(_moveAmount, target, ref _smoothMoveVelocity, 0.15f);
		if (Input.GetButtonDown("Jump") && _grounded)
		{
			_rigidbody.AddForce(base.transform.up * JumpForce);
		}
		if (Physics.Raycast(new Ray(base.transform.position, -base.transform.up), out var _, 1.1f, GroundedMask))
		{
			_grounded = true;
		}
		else
		{
			_grounded = false;
		}
		if (Input.GetMouseButtonUp(0))
		{
			if (!_cursorVisible)
			{
				UnlockMouse();
			}
			else
			{
				LockMouse();
			}
		}
	}

	private void FixedUpdate()
	{
		_rigidbody.MovePosition(_rigidbody.position + base.transform.TransformDirection(_moveAmount) * Time.fixedDeltaTime);
	}

	private void UnlockMouse()
	{
		Cursor.lockState = CursorLockMode.None;
		Cursor.visible = true;
		_cursorVisible = true;
	}

	private void LockMouse()
	{
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
		_cursorVisible = false;
	}
}
