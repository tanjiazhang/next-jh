using UnityEngine;

public class STMContinue : MonoBehaviour
{
	public SuperTextMesh stm;

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Space))
		{
			stm.Continue();
		}
	}
}
