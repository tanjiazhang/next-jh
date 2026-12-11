using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class MyBtnEvent : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public Action onMouseIn;

	public Action onMouseOut;

	public void OnPointerEnter(PointerEventData eventData)
	{
		onMouseIn?.Invoke();
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		onMouseOut?.Invoke();
	}
}
