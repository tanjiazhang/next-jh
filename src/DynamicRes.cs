using UnityEngine;
using UnityEngine.Rendering;

public class DynamicRes : MonoBehaviour
{
	public float secondsToNextChange = 0.2f;

	public float fractionDeltaStep = 0.1f;

	private float currentScale = 1f;

	private float directionOfChange = -1f;

	private float elapsedTimeSinceChange;

	public float SetDynamicResolutionScale()
	{
		elapsedTimeSinceChange += Time.deltaTime;
		if (elapsedTimeSinceChange >= secondsToNextChange)
		{
			if (AppGame.Instance.m_FPS < 30f)
			{
				currentScale += directionOfChange * fractionDeltaStep;
			}
			else
			{
				currentScale -= directionOfChange * fractionDeltaStep;
			}
			currentScale = Mathf.Clamp(currentScale, 0f, 1f);
			elapsedTimeSinceChange = 0f;
		}
		return currentScale;
	}

	private void Start()
	{
		DynamicResolutionHandler.SetDynamicResScaler(SetDynamicResolutionScale);
	}
}
