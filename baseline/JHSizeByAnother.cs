using System.Collections;
using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class JHSizeByAnother : MonoBehaviour
{
	public float tick = 0.2f;

	public RectTransform another;

	public bool fitWidth = true;

	public bool fitHeight = true;

	public bool ignoreMinValue;

	public float minWidth;

	public float minHeight;

	public bool ignoreMaxValue;

	public float maxWidth;

	public float maxHeight;

	public float resizeTolerance = 2f;

	private RectTransform thisRect;

	private Vector2 widthHeight;

	private float m_timer;

	private void Awake()
	{
		thisRect = GetComponent<RectTransform>();
		if (another == null && Debuger.EnableLog)
		{
			Debuger.LogError("another is null!!  Expect: not null.");
		}
	}

	private void Start()
	{
		Calculate();
	}

	private void Update()
	{
		if (another != null)
		{
			if (m_timer > 0f)
			{
				m_timer -= Time.deltaTime;
				return;
			}
			m_timer = tick;
			Calculate();
		}
	}

	private void Calculate()
	{
		if (fitWidth)
		{
			widthHeight.x = Mathf.Clamp(another.sizeDelta.x, ignoreMinValue ? another.sizeDelta.x : minWidth, ignoreMaxValue ? another.sizeDelta.x : maxWidth);
		}
		else
		{
			widthHeight.x = thisRect.sizeDelta.x;
		}
		if (fitHeight)
		{
			widthHeight.y = Mathf.Clamp(another.sizeDelta.y, ignoreMinValue ? another.sizeDelta.y : minHeight, ignoreMaxValue ? another.sizeDelta.y : maxHeight);
		}
		else
		{
			widthHeight.y = thisRect.sizeDelta.y;
		}
		if ((fitWidth || fitHeight) && (Mathf.Abs(thisRect.sizeDelta.x - widthHeight.x) > resizeTolerance || Mathf.Abs(thisRect.sizeDelta.y - widthHeight.y) > resizeTolerance))
		{
			thisRect.sizeDelta = widthHeight;
		}
	}

	private IEnumerator CoroutineForSize()
	{
		while (true)
		{
			yield return new WaitForSecondsRealtime(tick);
			if (thisRect == null || another == null)
			{
				break;
			}
			thisRect.sizeDelta = new Vector2(Mathf.Clamp(another.sizeDelta.x, ignoreMinValue ? another.sizeDelta.x : minWidth, ignoreMaxValue ? another.sizeDelta.x : maxWidth), Mathf.Clamp(another.sizeDelta.y, ignoreMinValue ? another.sizeDelta.y : minHeight, ignoreMaxValue ? another.sizeDelta.y : maxHeight));
		}
	}

	private void OnDisable()
	{
		JHSizeFitterElement componentInParent = GetComponentInParent<JHSizeFitterElement>(includeInactive: true);
		if (componentInParent != null)
		{
			componentInParent.SetDirty();
		}
	}

	private void OnEnable()
	{
		JHSizeFitterElement componentInParent = GetComponentInParent<JHSizeFitterElement>(includeInactive: true);
		if (componentInParent != null)
		{
			componentInParent.SetDirty();
		}
	}
}
