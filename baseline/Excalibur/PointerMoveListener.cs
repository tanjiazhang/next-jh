using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Excalibur;

[RequireComponent(typeof(GraphicRaycaster))]
public class PointerMoveListener : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
{
	private PointerDown _PointerDown;

	private PointerMove _PointerMove;

	private PointerUp _PointerUp;

	public event PointerDown OnPointerDown
	{
		add
		{
			_PointerDown = (PointerDown)Delegate.Combine(_PointerDown, value);
		}
		remove
		{
			_PointerDown = (PointerDown)Delegate.Remove(_PointerDown, value);
		}
	}

	public event PointerMove OnPointerMove
	{
		add
		{
			_PointerMove = (PointerMove)Delegate.Combine(_PointerMove, value);
		}
		remove
		{
			_PointerMove = (PointerMove)Delegate.Remove(_PointerMove, value);
		}
	}

	public event PointerUp OnPointerUp
	{
		add
		{
			_PointerUp = (PointerUp)Delegate.Combine(_PointerUp, value);
		}
		remove
		{
			_PointerUp = (PointerUp)Delegate.Remove(_PointerUp, value);
		}
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
		_PointerDown?.Invoke(eventData.position);
	}

	public void OnDrag(PointerEventData eventData)
	{
		_PointerMove?.Invoke(eventData.position);
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		_PointerUp?.Invoke(eventData.position);
	}
}
