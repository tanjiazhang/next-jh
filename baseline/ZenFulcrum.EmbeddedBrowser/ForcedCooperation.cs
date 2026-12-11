using System.Collections;
using UnityEngine;

namespace ZenFulcrum.EmbeddedBrowser;

public class ForcedCooperation : MonoBehaviour
{
	public Transform whoWillComply;

	public float howLongWillTheyComply;

	public void Comply()
	{
		StartCoroutine(_Comply());
	}

	protected IEnumerator _Comply()
	{
		float t0 = Time.time;
		do
		{
			Vector3 position = base.transform.InverseTransformPoint(whoWillComply.position);
			if (position.z > 0f)
			{
				position.z = 0f;
				whoWillComply.position = base.transform.TransformPoint(position);
			}
			yield return null;
		}
		while (Time.time - t0 < howLongWillTheyComply);
	}
}
