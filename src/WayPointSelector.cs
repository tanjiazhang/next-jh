using UnityEngine;

public class WayPointSelector
{
	public float Xmin;

	public float Xmax;

	public float Ymin;

	public float Ymax;

	public WayPointSelector(Vector3 start, Vector3 end)
	{
		Xmin = Mathf.Min(start.x, end.x);
		Xmax = Mathf.Max(start.x, end.x);
		Ymin = Mathf.Min(start.y, end.y);
		Ymax = Mathf.Max(start.y, end.y);
	}
}
