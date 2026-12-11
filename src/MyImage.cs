using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CircleCollider2D))]
public class MyImage : Image
{
	private CircleCollider2D _cur;

	private RectTransform _rect;

	private new void Awake()
	{
		_rect = GetComponent<RectTransform>();
		_cur = GetComponent<CircleCollider2D>();
		float width = _rect.rect.width;
		float height = _rect.rect.height;
		float num = (width + height) / 2f;
		_cur.radius = num * 0.9f / 2f;
	}

	private void Update()
	{
	}

	private bool Oncirleiner(Vector2 sp)
	{
		float num = _rect.anchoredPosition.x + (float)Screen.width;
		float y = _rect.anchoredPosition.y;
		return Mathf.Pow(num - sp.x, 2f) + Mathf.Pow(y - sp.y, 2f) <= Mathf.Pow(_cur.radius, 2f);
	}

	public override bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
	{
		return Oncirleiner(screenPoint);
	}
}
