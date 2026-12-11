using UnityEngine;

namespace SweetPotato;

public class FlowLine : MonoBehaviour
{
	private LineRenderer line;

	private Vector3 nowPos;

	private void Update()
	{
		if (Input.GetMouseButtonDown(0))
		{
			GameObject gameObject = new GameObject();
			line = gameObject.AddComponent<LineRenderer>();
			line.loop = false;
			line.startWidth = 0.05f;
			line.endWidth = 0.05f;
			line.positionCount = 0;
		}
		if (Input.GetMouseButton(0))
		{
			line.positionCount++;
			nowPos = Input.mousePosition;
			nowPos.z = 10f;
			line.SetPosition(line.positionCount - 1, Camera.main.ScreenToWorldPoint(nowPos));
		}
	}
}
