using System.Collections.Generic;
using UnityEngine;

namespace Runemark.DeadlyDungeonTraps;

[AddComponentMenu("Deadly Dungeon Traps/Mechanisms/Animator")]
[HelpURL("https://traps.runemarkstudio.com/traps/trap-mechanism/trap-animator")]
public class TrapAnimator : TrapMechanism
{
	public enum LoopMode
	{
		PingPong,
		Repeat
	}

	public enum AnimatorMode
	{
		Translate,
		Rotate
	}

	public LoopMode loopMode;

	public AnimatorMode mode;

	[Min(0f)]
	public float duration = 1f;

	public AnimationCurve curve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 1f));

	public bool differentReverse;

	[Min(0f)]
	public float reverseDuration;

	public AnimationCurve reverseCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 1f));

	public List<ParticleElement> ReverseParticles = new List<ParticleElement>();

	public List<AudioElement> ReverseSounds = new List<AudioElement>();

	private bool reverse;

	private float time;

	private float position;

	private Rigidbody rb;

	public Transform anchor;

	public Vector3 start;

	public Vector3 end;

	public Vector3 eulerAngles = Vector3.up * 90f;

	private Vector3 startAngle;

	private Vector3 endAngle;

	private void OnEnable()
	{
		rb = GetComponent<Rigidbody>();
		switch (mode)
		{
		case AnimatorMode.Translate:
			InitTranslate();
			break;
		case AnimatorMode.Rotate:
			InitRotate();
			break;
		}
	}

	protected override void OnLoopStart()
	{
		if (loopMode == LoopMode.PingPong && reverse)
		{
			HandleEffect(MechanismEvents.LoopReverseStart);
		}
		else
		{
			base.OnLoopStart();
		}
	}

	protected override void OnLoopEnd()
	{
		if (loopMode == LoopMode.PingPong && !reverse)
		{
			HandleEffect(MechanismEvents.LoopReverseEnd);
		}
		else
		{
			base.OnLoopEnd();
		}
	}

	public override bool ValidateMechanicsmEvent(MechanismEvents e)
	{
		if (playMode == PlayMode.Loop && loopMode == LoopMode.PingPong && differentReverse && (e == MechanismEvents.LoopReverseStart || e == MechanismEvents.LoopReverseEnd))
		{
			return true;
		}
		return base.ValidateMechanicsmEvent(e);
	}

	protected override bool Process()
	{
		float num = duration;
		AnimationCurve animationCurve = curve;
		if (differentReverse && reverse)
		{
			num = ((reverseDuration != 0f) ? reverseDuration : duration);
			animationCurve = reverseCurve;
		}
		time += Time.deltaTime;
		bool result = false;
		switch (loopMode)
		{
		case LoopMode.PingPong:
			position = time / num;
			if (reverse)
			{
				position = 1f - position;
			}
			if (!reverse && position > 1f)
			{
				position = 1f;
				time = 0f;
				reverse = true;
				result = true;
			}
			else if (reverse && position < 0f)
			{
				position = 0f;
				time = 0f;
				reverse = false;
				result = true;
			}
			break;
		case LoopMode.Repeat:
			position = time / num;
			if (position > 1f)
			{
				position -= 1f;
				time = position;
				result = true;
			}
			break;
		}
		float num2 = animationCurve.Evaluate(position);
		switch (mode)
		{
		case AnimatorMode.Translate:
			ProcessTranslate(num2);
			break;
		case AnimatorMode.Rotate:
			ProcessRotate(num2);
			break;
		}
		return result;
	}

	private void OnDrawGizmosSelected()
	{
		if (mode == AnimatorMode.Translate)
		{
			DrawGizmosForTranslate();
		}
	}

	private void InitTranslate()
	{
		base.transform.position = anchor.TransformPoint(start);
	}

	private void ProcessTranslate(float position)
	{
		Vector3 vector = anchor.TransformPoint(Vector3.Lerp(start, end, position));
		if (rb != null)
		{
			rb.MovePosition(vector);
		}
		else
		{
			base.transform.position = vector;
		}
	}

	private void DrawGizmosForTranslate()
	{
	}

	private void InitRotate()
	{
		startAngle = base.transform.localEulerAngles;
		endAngle = eulerAngles;
	}

	private bool ProcessRotate(float position)
	{
		float x = Mathf.Lerp(startAngle.x, endAngle.x, position);
		float y = Mathf.Lerp(startAngle.y, endAngle.y, position);
		float z = Mathf.Lerp(startAngle.z, endAngle.z, position);
		Quaternion quaternion = Quaternion.Euler(x, y, z);
		if (rb != null)
		{
			rb.MoveRotation(quaternion);
		}
		else
		{
			base.transform.localRotation = quaternion;
		}
		return true;
	}

	protected override void ResetMechanism()
	{
		switch (mode)
		{
		case AnimatorMode.Translate:
			ProcessTranslate(0f);
			break;
		case AnimatorMode.Rotate:
			ProcessRotate(0f);
			break;
		}
	}
}
