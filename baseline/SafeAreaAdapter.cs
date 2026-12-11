using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SafeAreaAdapter : MonoBehaviour
{
	private CanvasScaler scaler;

	public List<RectTransform> rectTransforms;

	private Rect safeAreaRect;

	private float offset = 90f;

	private ScreenOrientation lastOrientation;

	private Vector2 offsetMin;

	private Vector2 offsetMax;

	private void Awake()
	{
		scaler = GetComponent<CanvasScaler>();
		safeAreaRect = new Rect(offset, 0f, (float)Screen.width - 2f * offset, Screen.height);
		lastOrientation = Screen.orientation;
		AdaterUI();
	}

	private void Update()
	{
		lastOrientation = Screen.orientation;
		AdaterUI();
	}

	private void AdaterUI()
	{
	}

	private bool IsTablet()
	{
		if (Mathf.Sqrt(Screen.width * Screen.width + Screen.height * Screen.height) / Screen.dpi >= 7f)
		{
			return Screen.dpi < 300f;
		}
		return false;
	}
}
