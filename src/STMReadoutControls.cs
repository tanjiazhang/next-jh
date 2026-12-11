using UnityEngine;

public class STMReadoutControls : MonoBehaviour
{
	public SuperTextMesh stm;

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Space))
		{
			stm.Read();
		}
	}
}
