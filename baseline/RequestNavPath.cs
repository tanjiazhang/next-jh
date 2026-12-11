using System.Collections.Generic;
using UnityEngine;

public class RequestNavPath
{
	public Vector3 StartPosition;

	public Vector3 EndPosition;

	public float stoppingDistance;

	private float m_speed;

	public List<Vector3> paths = new List<Vector3>();

	private Vector3 currPos;

	private Vector3 curDir;

	private bool isUpdate;

	private int index;

	public float speed
	{
		get
		{
			return m_speed;
		}
		set
		{
			m_speed = value;
		}
	}

	public Vector3 nextPosition => currPos;

	public Vector3 dir => curDir;

	public bool isDone { get; set; }

	public RequestNavPath()
	{
		isUpdate = false;
		index = 1;
	}

	public void update()
	{
		if (!isUpdate)
		{
			isUpdate = true;
			currPos = StartPosition;
		}
		float num = speed * Time.deltaTime;
		while (num > 0f && index < paths.Count)
		{
			curDir = paths[index] - currPos;
			if (num > curDir.magnitude)
			{
				num -= curDir.magnitude;
				currPos = paths[index];
				index++;
			}
			else
			{
				curDir.Normalize();
				currPos += curDir * num;
				num = 0f;
			}
		}
	}

	public void Clear()
	{
		paths.Clear();
		isUpdate = false;
		index = 1;
	}
}
