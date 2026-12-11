using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class JHSizeFitterElement : MonoBehaviour
{
	public JHSizeFitterGroup sizeFitterGroup;

	public bool fitWidth;

	public float minWidth;

	public bool fitHeight;

	public float minHeight;

	private RectTransform thisRect;

	public RectTransform rect
	{
		get
		{
			return thisRect;
		}
		private set
		{
		}
	}

	private void Awake()
	{
		thisRect = GetComponent<RectTransform>();
	}

	private void OnEnable()
	{
		if (sizeFitterGroup != null)
		{
			sizeFitterGroup.MarkDirty();
		}
	}

	private void OnDisable()
	{
		if (sizeFitterGroup != null)
		{
			sizeFitterGroup.MarkDirty();
		}
	}

	private void OnDestroy()
	{
		if (sizeFitterGroup != null)
		{
			sizeFitterGroup.MarkDirty();
		}
	}

	public void SetDirty()
	{
		if (sizeFitterGroup != null)
		{
			sizeFitterGroup.MarkDirty();
		}
	}
}
