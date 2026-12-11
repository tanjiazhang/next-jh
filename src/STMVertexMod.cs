using UnityEngine;

public class STMVertexMod : MonoBehaviour
{
	[Header("Curve")]
	public Vector3 positionOffset;

	public float angleOffset = -1f;

	public Vector3 pivot;

	public float letterRotation = 1f;

	[Header("Sketchify")]
	[Range(0.001f, 8f)]
	public float sketchDelay = 0.25f;

	private float sketchLastTime = -1f;

	private Random.State thisState;

	public float sketchAmount = 0.025f;

	public void SketchifyVerts(Vector3[] verts, Vector3[] middles, Vector3[] positions)
	{
		float num = Mathf.Floor(Time.time / sketchDelay) * sketchDelay;
		if (num != sketchLastTime)
		{
			thisState = Random.state;
			sketchLastTime = num;
		}
		Random.state = thisState;
		int i = 0;
		for (int num2 = verts.Length; i < num2; i++)
		{
			verts[i].x += Random.Range(0f - sketchAmount, sketchAmount);
			verts[i].y += Random.Range(0f - sketchAmount, sketchAmount);
			verts[i].z += Random.Range(0f - sketchAmount, sketchAmount);
		}
	}

	public void AlignToGrid(Vector3[] verts, Vector3[] middles, Vector3[] positions)
	{
		int num = 0;
		Vector3 vector = RoundDifference(positions[0]);
		int i = 0;
		for (int num2 = positions.Length; i < num2; i++)
		{
			if (positions[i].y != positions[num].y)
			{
				num = i;
				vector = RoundDifference(positions[num]);
			}
			verts[4 * i] += vector;
			verts[4 * i + 1] += vector;
			verts[4 * i + 2] += vector;
			verts[4 * i + 3] += vector;
		}
	}

	private Vector3 RoundDifference(Vector3 original)
	{
		Vector3 vector = new Vector3(Mathf.Round(original.x), Mathf.Round(original.y), Mathf.Round(original.z));
		return original - vector;
	}

	public void ApplyCurveToVertices(Vector3[] verts, Vector3[] middles, Vector3[] positions)
	{
		int i = 0;
		for (int num = verts.Length / 4; i < num; i++)
		{
			verts[4 * i] -= new Vector3(positionOffset.x, verts[4 * i].x * positionOffset.y, positionOffset.z);
			verts[4 * i + 1] -= new Vector3(positionOffset.x, verts[4 * i].x * positionOffset.y, positionOffset.z);
			verts[4 * i + 2] -= new Vector3(positionOffset.x, verts[4 * i].x * positionOffset.y, positionOffset.z);
			verts[4 * i + 3] -= new Vector3(positionOffset.x, verts[4 * i].x * positionOffset.y, positionOffset.z);
			Vector3 myPivot = new Vector3(middles[i].x, positions[i].y, middles[i].z);
			Vector3 angles = new Vector3(0f, 0f, angleOffset * middles[i].x);
			if (float.IsNaN(angles.z))
			{
				angles = Vector3.zero;
			}
			verts[4 * i] = RotatePointAroundPivot(verts[4 * i], myPivot, angles);
			verts[4 * i + 1] = RotatePointAroundPivot(verts[4 * i + 1], myPivot, angles);
			verts[4 * i + 2] = RotatePointAroundPivot(verts[4 * i + 2], myPivot, angles);
			verts[4 * i + 3] = RotatePointAroundPivot(verts[4 * i + 3], myPivot, angles);
			angles.z += positions[i].y * letterRotation;
			verts[4 * i] = RotatePointAroundPivot(verts[4 * i], pivot, angles);
			verts[4 * i + 1] = RotatePointAroundPivot(verts[4 * i + 1], pivot, angles);
			verts[4 * i + 2] = RotatePointAroundPivot(verts[4 * i + 2], pivot, angles);
			verts[4 * i + 3] = RotatePointAroundPivot(verts[4 * i + 3], pivot, angles);
		}
	}

	private Vector3 RotatePointAroundPivot(Vector3 point, Vector3 myPivot, Vector3 angles)
	{
		Vector3 vector = point - myPivot;
		vector = Quaternion.Euler(angles) * vector;
		point = vector + myPivot;
		return point;
	}
}
