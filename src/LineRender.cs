using System.Collections.Generic;
using UnityEngine;

public class LineRender : MonoBehaviour
{
	public LineRender Instance;

	private LineRenderer line;

	private Vector3[] path;

	private float time;

	private List<Vector3> pos = new List<Vector3>();

	private void Awake()
	{
	}

	private void Update()
	{
	}
}
