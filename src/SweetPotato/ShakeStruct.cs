using UnityEngine;

namespace SweetPotato;

public class ShakeStruct
{
	public ShakeCurve shakeCurve;

	public float curDuration;

	public bool active;

	public float x;

	public float y;

	public float z;

	public void UpdateShake()
	{
		curDuration += Time.deltaTime;
		if (curDuration > shakeCurve.duration)
		{
			active = false;
			return;
		}
		x = shakeCurve.shakeCurveX.Evaluate(curDuration);
		y = shakeCurve.shakeCurveY.Evaluate(curDuration);
		z = shakeCurve.shakeCurveZ.Evaluate(curDuration);
	}
}
