using UnityEngine;

public class EditorCamera : MonoBehaviour
{
	private float speed = 0.6f;

	private void Start()
	{
	}

	private void Update()
	{
		if (Input.GetKey(KeyCode.LeftShift))
		{
			speed = 1f;
		}
		else
		{
			speed = 0.6f;
		}
		if (Input.GetKey(KeyCode.W))
		{
			base.transform.Translate(Vector3.forward * speed, Space.Self);
		}
		if (Input.GetKey(KeyCode.A))
		{
			base.transform.Translate(-Vector3.right * speed, Space.Self);
		}
		if (Input.GetKey(KeyCode.S))
		{
			base.transform.Translate(-Vector3.forward * speed, Space.Self);
		}
		if (Input.GetKey(KeyCode.D))
		{
			base.transform.Translate(Vector3.right * speed, Space.Self);
		}
		if (Input.GetKey(KeyCode.Space))
		{
			base.transform.Translate(Vector3.up * speed, Space.World);
		}
		if (Input.GetMouseButton(1))
		{
			base.transform.Rotate(0f, Input.GetAxis("Mouse X") * 2f, 0f, Space.World);
			base.transform.Rotate((0f - Input.GetAxis("Mouse Y")) * 2f, 0f, 0f);
		}
	}
}
