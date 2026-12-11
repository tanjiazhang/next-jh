using UnityEngine;

public class ShakeCurve : MonoBehaviour
{
	public AnimationCurve shakeCurveX = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(5f, 0f));

	public AnimationCurve shakeCurveY = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(5f, 0f));

	public AnimationCurve shakeCurveZ = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(5f, 0f));

	public float duration = 2f;
}
