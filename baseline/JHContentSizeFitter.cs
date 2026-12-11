using System.Collections;
using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class JHContentSizeFitter : MonoBehaviour
{
	public float tick = 0.2f;

	public bool fitWidth = true;

	public bool fitHeight = true;

	public float minWidth;

	public float minHeight;

	public float resizeTolerance = 2f;

	private float width;

	private float height;

	private RectTransform thisRect;

	private Vector2 widthHeight;

	private float m_timer;

	private void Awake()
	{
		thisRect = GetComponent<RectTransform>();
	}

	private void Update()
	{
		if (thisRect != null)
		{
			if (m_timer > 0f)
			{
				m_timer -= Time.deltaTime;
				return;
			}
			m_timer = tick;
			CalculateSize();
		}
	}

	private void CalculateSize()
	{
		width = 0f;
		height = 0f;
		for (int i = 0; i < base.transform.childCount; i++)
		{
			RectTransform rectTransform = base.transform.GetChild(i) as RectTransform;
			if (!(rectTransform == null) && rectTransform.gameObject.activeInHierarchy)
			{
				width += rectTransform.sizeDelta.x;
				height += rectTransform.sizeDelta.y;
			}
		}
		widthHeight.x = (fitWidth ? Mathf.Max(width, minWidth) : thisRect.sizeDelta.x);
		widthHeight.y = (fitHeight ? Mathf.Max(height, minHeight) : thisRect.sizeDelta.y);
		if (Mathf.Abs(widthHeight.x - thisRect.sizeDelta.x) > resizeTolerance || Mathf.Abs(widthHeight.y - thisRect.sizeDelta.y) > resizeTolerance)
		{
			thisRect.sizeDelta = widthHeight;
		}
	}

	private IEnumerator CoroutineForCalculate()
	{
		while (true)
		{
			yield return new WaitForSecondsRealtime(tick);
			if (thisRect == null)
			{
				break;
			}
			width = 0f;
			height = 0f;
			for (int i = 0; i < base.transform.childCount; i++)
			{
				RectTransform rectTransform = base.transform.GetChild(i) as RectTransform;
				if (!(rectTransform == null) && rectTransform.gameObject.activeInHierarchy)
				{
					width += rectTransform.sizeDelta.x;
					height += rectTransform.sizeDelta.y;
				}
			}
			widthHeight.x = (fitWidth ? Mathf.Max(width, minWidth) : thisRect.sizeDelta.x);
			widthHeight.y = (fitHeight ? Mathf.Max(height, minHeight) : thisRect.sizeDelta.y);
			if (!Mathf.Approximately(widthHeight.x, thisRect.sizeDelta.x) || !Mathf.Approximately(widthHeight.y, thisRect.sizeDelta.y))
			{
				thisRect.sizeDelta = widthHeight;
			}
		}
	}
}
