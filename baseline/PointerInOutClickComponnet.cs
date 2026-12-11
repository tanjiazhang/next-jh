using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class PointerInOutClickComponnet : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler, IPointerDownHandler, IPointerUpHandler, IPointerMoveHandler, ISelectHandler, IDeselectHandler, ISubmitHandler
{
	public Action<PointerEventData> On_MouseIn;

	public Action<PointerEventData> On_MouseOut;

	public Action<PointerEventData> On_MouseClick;

	public Action<PointerEventData> On_MouseMove;

	public Action<PointerEventData> On_MouseDown;

	public Action<PointerEventData> On_MouseUp;

	public Action<PointerEventData> On_MouseClickLeft;

	public Action<PointerEventData> On_MouseClickRight;

	public bool playSound = true;

	public void OnPointerClick(PointerEventData eventData)
	{
		if (playSound)
		{
			AudioController.PlayBtn("system_renwudian");
		}
		On_MouseClick?.Invoke(eventData);
		if (eventData.button == PointerEventData.InputButton.Left)
		{
			On_MouseClickLeft?.Invoke(eventData);
		}
		else if (eventData.button == PointerEventData.InputButton.Right)
		{
			On_MouseClickRight?.Invoke(eventData);
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		On_MouseIn?.Invoke(eventData);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		On_MouseOut?.Invoke(eventData);
	}

	public void OnDisable()
	{
		On_MouseOut?.Invoke(null);
	}

	public void OnDestroy()
	{
		On_MouseOut?.Invoke(null);
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		On_MouseDown?.Invoke(eventData);
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		On_MouseUp?.Invoke(eventData);
	}

	public void OnPointerMove(PointerEventData eventData)
	{
		On_MouseMove?.Invoke(eventData);
	}

	public void OnSelect(BaseEventData eventData)
	{
		On_MouseIn?.Invoke(null);
	}

	public void OnDeselect(BaseEventData eventData)
	{
		On_MouseOut?.Invoke(null);
	}

	public void OnSubmit(BaseEventData eventData)
	{
		On_MouseClick?.Invoke(null);
	}
}
