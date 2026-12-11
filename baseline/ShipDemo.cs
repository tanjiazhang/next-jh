using UnityEngine;

public class ShipDemo : MonoBehaviour
{
	public Rigidbody RigidBody;

	public bool UseAutoPilot = true;

	public float ForwardSpeed = 15f;

	public float BackSpeed = 5f;

	public float LeftRightSpeed = 0.2f;

	public GameObject Steering;

	public float StreeringSpeed = 0.2f;

	private float wheelRotationSpeed;

	private Vector3 lastWheelRotation;

	private float currentRotationSpeed;

	private float currentForwardSpeed;

	private float currentBackSpeed;

	public void Update()
	{
		if (Input.GetKeyUp(KeyCode.A) || Input.GetKeyUp(KeyCode.D))
		{
			currentRotationSpeed = 0f;
		}
	}

	public void FixedUpdate()
	{
		if (Input.GetKey(KeyCode.W) || UseAutoPilot)
		{
			currentForwardSpeed += Time.deltaTime * 0.4f * ForwardSpeed;
			currentForwardSpeed = Mathf.Clamp(currentForwardSpeed, 0f - ForwardSpeed, ForwardSpeed);
		}
		else if (Input.GetKey(KeyCode.S))
		{
			currentForwardSpeed -= Time.deltaTime * 0.4f * BackSpeed;
			currentForwardSpeed = Mathf.Clamp(currentForwardSpeed, 0f - BackSpeed, BackSpeed);
		}
		else
		{
			currentForwardSpeed *= 0.991f;
		}
		if (Input.GetKey(KeyCode.A))
		{
			currentRotationSpeed -= Time.deltaTime * 0.25f;
			currentRotationSpeed = Mathf.Clamp(currentRotationSpeed, -1f, 1f);
			wheelRotationSpeed -= StreeringSpeed * Time.deltaTime;
			wheelRotationSpeed = Mathf.Clamp01(wheelRotationSpeed);
			lastWheelRotation = new Vector3(0f, 0f, Mathf.SmoothStep(-500f, 500f, wheelRotationSpeed));
			Steering.transform.localRotation = Quaternion.Euler(lastWheelRotation);
		}
		else if (Input.GetKey(KeyCode.D))
		{
			currentRotationSpeed += Time.deltaTime * 0.25f;
			currentRotationSpeed = Mathf.Clamp(currentRotationSpeed, -1f, 1f);
			wheelRotationSpeed += StreeringSpeed * Time.deltaTime;
			wheelRotationSpeed = Mathf.Clamp01(wheelRotationSpeed);
			lastWheelRotation = new Vector3(0f, 0f, Mathf.SmoothStep(-500f, 500f, wheelRotationSpeed));
			Steering.transform.localRotation = Quaternion.Euler(lastWheelRotation);
		}
		else
		{
			wheelRotationSpeed *= 0.991f;
		}
		RigidBody.AddRelativeForce(-Vector3.forward * currentForwardSpeed, ForceMode.Acceleration);
		RigidBody.AddTorque(Vector3.up * currentRotationSpeed * LeftRightSpeed, ForceMode.Acceleration);
	}
}
