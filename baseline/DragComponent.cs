using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class DragComponent : MonoBehaviour, IDragHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler
{
	public Action<PointerEventData> On_BeginDrag;

	public Action<PointerEventData> On_Drag;

	public Action<PointerEventData> On_EndDrag;

	public void OnBeginDrag(PointerEventData eventData)
	{
		On_BeginDrag?.Invoke(eventData);
	}

	public void OnDrag(PointerEventData eventData)
	{
		On_Drag?.Invoke(eventData);
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		On_EndDrag?.Invoke(eventData);
	}
}
