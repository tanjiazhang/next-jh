using UnityEngine;

namespace KWS;

[ExecuteInEditMode]
public class KW_InteractWithWater : MonoBehaviour
{
	[Range(0.025f, 10f)]
	public float Size = 0.15f;

	[Range(0.05f, 1f)]
	public float Strength = 1f;

	[Range(-1f, 1f)]
	public float Pressure;

	public Vector3 Offset = Vector3.zero;

	[HideInInspector]
	private Transform _t;

	private float force;

	private float sizeRelativeToHeight;

	private Vector3 startScale;

	private Vector3 transformPointPos;

	private Vector3 lastPos;

	public Transform t
	{
		get
		{
			if (_t == null)
			{
				_t = base.transform;
			}
			return _t;
		}
	}

	private void Awake()
	{
		lastPos = t.position;
	}

	private void Update()
	{
		transformPointPos = t.TransformPoint(Offset);
		force = Vector3.Distance(transformPointPos, lastPos);
		force = Mathf.Min(force, 1f) * Strength;
		if (Size > 1f)
		{
			force = Mathf.Lerp(force * 1f, force * 0.25f, Size / 10f);
		}
		force -= Pressure;
		lastPos = transformPointPos;
		Ray ray = new Ray
		{
			origin = transformPointPos,
			direction = -Vector3.up
		};
		if (Physics.Raycast(transformPointPos, -Vector3.up, out var hitInfo, float.PositiveInfinity))
		{
			if (hitInfo.collider.gameObject.GetComponent<WaterBody>() != null)
			{
				float num = 1f - Mathf.Clamp01(Mathf.Abs(transformPointPos.y - hitInfo.point.y) / (Size * 0.5f));
				sizeRelativeToHeight = num * Size;
			}
			else
			{
				sizeRelativeToHeight = 0f;
			}
		}
		else
		{
			sizeRelativeToHeight = 0f;
		}
	}

	public float GetForce()
	{
		return force;
	}

	public float GetIntersectionSize()
	{
		return sizeRelativeToHeight;
	}

	private void OnEnable()
	{
		KW_WaterDynamicScripts.AddInteractScript(this);
		lastPos = t.TransformPoint(Offset);
	}

	private void OnDisable()
	{
		KW_WaterDynamicScripts.RemoveInteractScript(this);
	}

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.yellow;
		Gizmos.DrawWireSphere(t.TransformPoint(Offset), Size * 0.5f);
	}
}
