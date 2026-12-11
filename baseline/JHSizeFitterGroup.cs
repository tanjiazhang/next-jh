using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class JHSizeFitterGroup : MonoBehaviour
{
	public bool fitWidth;

	public float minWidth = 100f;

	public bool fitHeight;

	public float minHeight = 100f;

	public float resizeTolerance = 2f;

	private RectTransform thisRect;

	private bool m_NeedResize;

	private float width;

	private float height;

	private Vector2 widthHeight;

	private void Awake()
	{
		thisRect = GetComponent<RectTransform>();
	}

	private void OnEnable()
	{
		m_NeedResize = true;
	}

	private void LateUpdate()
	{
		if (m_NeedResize)
		{
			m_NeedResize = false;
			StopAllCoroutines();
			StartCoroutine(Resize());
		}
	}

	public void MarkDirty()
	{
		m_NeedResize = true;
	}

	private IEnumerator Resize()
	{
		if (!base.gameObject.activeInHierarchy)
		{
			yield break;
		}
		yield return null;
		JHSizeFitterElement[] componentsInChilds = GetComponentsInChilds<JHSizeFitterElement>(base.transform);
		if (componentsInChilds.Length != 0)
		{
			IteratorResize(componentsInChilds);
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
		if (Mathf.Abs(widthHeight.x - thisRect.sizeDelta.x) > resizeTolerance || Mathf.Abs(widthHeight.y - thisRect.sizeDelta.y) > resizeTolerance)
		{
			thisRect.sizeDelta = widthHeight;
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(thisRect);
	}

	private void IteratorResize(JHSizeFitterElement[] sizeFitterElements)
	{
		for (int i = 0; i < sizeFitterElements.Length; i++)
		{
			if (!sizeFitterElements[i].gameObject.activeInHierarchy)
			{
				continue;
			}
			JHSizeFitterElement[] componentsInChilds = GetComponentsInChilds<JHSizeFitterElement>(sizeFitterElements[i].transform);
			if (componentsInChilds.Length != 0)
			{
				IteratorResize(componentsInChilds);
			}
			width = 0f;
			height = 0f;
			for (int j = 0; j < sizeFitterElements[i].transform.childCount; j++)
			{
				RectTransform rectTransform = sizeFitterElements[i].transform.GetChild(j) as RectTransform;
				if (!(rectTransform == null) && rectTransform.gameObject.activeInHierarchy)
				{
					width += rectTransform.sizeDelta.x;
					height += rectTransform.sizeDelta.y;
				}
			}
			widthHeight.x = (sizeFitterElements[i].fitWidth ? Mathf.Max(width, sizeFitterElements[i].minWidth) : sizeFitterElements[i].rect.sizeDelta.x);
			widthHeight.y = (sizeFitterElements[i].fitHeight ? Mathf.Max(height, sizeFitterElements[i].minHeight) : sizeFitterElements[i].rect.sizeDelta.y);
			if (Mathf.Abs(widthHeight.x - sizeFitterElements[i].rect.sizeDelta.x) > resizeTolerance || Mathf.Abs(widthHeight.y - sizeFitterElements[i].rect.sizeDelta.y) > resizeTolerance)
			{
				sizeFitterElements[i].rect.sizeDelta = widthHeight;
			}
		}
	}

	private T[] GetComponentsInChilds<T>(Transform trans)
	{
		List<T> list = new List<T>();
		foreach (Transform tran in trans)
		{
			if (tran.gameObject.activeInHierarchy)
			{
				T component = tran.GetComponent<T>();
				if (component != null)
				{
					list.Add(component);
				}
			}
		}
		return list.ToArray();
	}
}
