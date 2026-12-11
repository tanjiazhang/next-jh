using System.Collections.Generic;
using UnityEngine;

public class BuildTrigger : MonoBehaviour
{
	public List<MeshCollider> meshList = new List<MeshCollider>();

	public int enterCount;

	public bool isEnter => enterCount > 0;

	private void Awake()
	{
	}
}
