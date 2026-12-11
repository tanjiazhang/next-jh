using UnityEngine;

namespace Runemark.DeadlyDungeonTraps;

[RequireComponent(typeof(Rigidbody))]
[AddComponentMenu("Deadly Dungeon Traps/Mechanisms/Physics")]
[HelpURL("https://traps.runemarkstudio.com/traps/trap-mechanism/physics")]
public class TrapPhysics : TrapMechanism
{
	[Min(0f)]
	public float duration;

	private Rigidbody _rigidbody;

	private float finishTime;

	private Vector3 originalPos;

	private Quaternion originalRot;

	private void OnEnable()
	{
		_rigidbody = GetComponent<Rigidbody>();
		_rigidbody.isKinematic = true;
		originalPos = base.transform.position;
		originalRot = base.transform.rotation;
	}

	protected override bool Process()
	{
		if (_rigidbody.isKinematic)
		{
			_rigidbody.isKinematic = false;
			finishTime = duration;
		}
		if (duration == 0f)
		{
			return true;
		}
		finishTime -= Time.deltaTime;
		if (finishTime <= 0f)
		{
			if (playMode == PlayMode.Loop)
			{
				ResetMechanism();
			}
			return true;
		}
		return false;
	}

	protected override void ResetMechanism()
	{
		_rigidbody.isKinematic = true;
		base.transform.position = originalPos;
		base.transform.rotation = originalRot;
	}
}
