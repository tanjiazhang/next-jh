using System.Linq;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(PolygonCollider2D))]
public class MyImageEx : Image
{
	private PolygonCollider2D _cur;

	private RectTransform _rect;

	private new void Awake()
	{
		_rect = GetComponent<RectTransform>();
		_cur = GetComponent<PolygonCollider2D>();
	}

	public override bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
	{
		if (_cur.OverlapPoint(screenPoint))
		{
			return true;
		}
		RectTransformUtility.ScreenPointToLocalPointInRectangle(_rect, screenPoint, eventCamera, out var localPoint);
		bool flag = _cur.OverlapPoint(screenPoint);
		if (!flag)
		{
			flag = Tools.IsPointInPolygon(localPoint, _cur.points.ToList());
		}
		return flag;
	}
}
