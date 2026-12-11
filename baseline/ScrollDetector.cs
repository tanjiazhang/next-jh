using UnityEngine;
using UnityEngine.EventSystems;

public class ScrollDetector : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IEndDragHandler
{
	public bool isDragging;

	public void OnBeginDrag(PointerEventData eventData)
	{
		isDragging = true;
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		isDragging = false;
	}
}
