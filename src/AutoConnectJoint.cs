using UnityEngine;

public class AutoConnectJoint : MonoBehaviour
{
	[ContextMenu("Connect Joints Upward")]
	private void ConnectUpInHierarchy()
	{
		CharacterJoint component = GetComponent<CharacterJoint>();
		while (component != null)
		{
			Rigidbody rigidbody = (component.connectedBody = component.transform.parent.GetComponent<Rigidbody>());
			component = rigidbody.GetComponent<CharacterJoint>();
		}
	}
}
