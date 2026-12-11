using UnityEngine;

namespace FrustumCullingSpace;

public class FrustumCullingEdge : MonoBehaviour
{
	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.yellow;
		Gizmos.DrawWireSphere(base.transform.position, 0.1f);
	}
}
