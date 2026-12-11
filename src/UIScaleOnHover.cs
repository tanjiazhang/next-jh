using UnityEngine;

public class UIScaleOnHover : MonoBehaviour
{
	[Header("吸附范围设置")]
	public float attractionRange = 100f;

	public float maxScale = 1.2f;

	public float scaleSpeed = 5f;

	private Camera uiCamera;

	private RectTransform rectTransform;

	private Vector2 centerScreenPos;

	private Vector3 originalScale;

	private bool isMax;

	private void Start()
	{
		rectTransform = GetComponent<RectTransform>();
		originalScale = rectTransform.localScale;
		uiCamera = GameObject.Find("UICamera")?.GetComponent<Camera>();
		if (uiCamera == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogWarning("未通过 Canvas 获取到摄像机，使用主摄像机替代！");
			}
			uiCamera = Camera.main;
		}
	}

	private void Update()
	{
		UpdateUICenterPosition();
		if (Vector2.Distance(Input.mousePosition, centerScreenPos) <= attractionRange)
		{
			Vector3 b = originalScale * maxScale;
			rectTransform.localScale = Vector3.Lerp(rectTransform.localScale, b, Time.unscaledDeltaTime * scaleSpeed);
		}
		else
		{
			rectTransform.localScale = Vector3.Lerp(rectTransform.localScale, originalScale, Time.unscaledDeltaTime * scaleSpeed);
		}
	}

	private void UpdateUICenterPosition()
	{
		Vector3[] array = new Vector3[4];
		rectTransform.GetWorldCorners(array);
		Vector3 worldPoint = (array[0] + array[2]) * 0.5f;
		if (uiCamera.orthographic)
		{
			worldPoint.z = uiCamera.transform.position.z + 100f;
		}
		else
		{
			worldPoint.z = 100f;
		}
		centerScreenPos = RectTransformUtility.WorldToScreenPoint(uiCamera, worldPoint);
	}

	private void OnDrawGizmosSelected()
	{
		if (rectTransform == null)
		{
			rectTransform = GetComponent<RectTransform>();
		}
		if (uiCamera == null)
		{
			uiCamera = Camera.main;
		}
		Vector3[] array = new Vector3[4];
		rectTransform.GetWorldCorners(array);
		Vector3 center = (array[0] + array[2]) * 0.5f;
		float z = (uiCamera.orthographic ? (uiCamera.transform.position.z + 100f) : 100f);
		center.z = z;
		float num = (uiCamera.orthographic ? (uiCamera.orthographicSize * 2f / (float)Screen.height) : 0.002f);
		float radius = attractionRange * num;
		Gizmos.color = new Color(1f, 0.5f, 0f, 0.5f);
		Gizmos.DrawWireSphere(center, radius);
	}
}
