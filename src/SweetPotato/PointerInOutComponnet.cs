using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SweetPotato;

public class PointerInOutComponnet : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
	public Action<PointerEventData> On_MouseIn;

	public Action<PointerEventData> On_MouseOut;

	public void OnPointerEnter(PointerEventData eventData)
	{
		On_MouseIn?.Invoke(eventData);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		On_MouseOut?.Invoke(eventData);
	}

	public void OnSelect(BaseEventData eventData)
	{
		On_MouseIn?.Invoke(null);
	}

	public void OnDeselect(BaseEventData eventData)
	{
		On_MouseOut?.Invoke(null);
	}
}
