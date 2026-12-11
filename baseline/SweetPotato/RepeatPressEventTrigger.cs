using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace SweetPotato;

public class RepeatPressEventTrigger : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerExitHandler
{
	private float interval = 0.4f;

	private float intervalKeep = 0.1f;

	public UnityEvent m_OnLongpress = new UnityEvent();

	public UnityEvent m_OnKeepLongpress = new UnityEvent();

	private bool isPointDown;

	private float lastInvokeTime;

	private float lastInvokeKeepTime;

	public bool mbInvokeLongPress;

	private void Start()
	{
		ResetData();
	}

	private void ResetData()
	{
		isPointDown = false;
		mbInvokeLongPress = false;
		lastInvokeTime = 0f;
		lastInvokeKeepTime = 0f;
	}

	public void StopKeepLongPress()
	{
		ResetData();
	}

	private void Update()
	{
		if (!isPointDown)
		{
			return;
		}
		if (!mbInvokeLongPress)
		{
			if (Time.time - lastInvokeTime > interval)
			{
				m_OnLongpress.Invoke();
				lastInvokeTime = Time.time;
				mbInvokeLongPress = true;
			}
		}
		else if (Time.time - lastInvokeKeepTime > intervalKeep)
		{
			m_OnKeepLongpress.Invoke();
			lastInvokeKeepTime = Time.time;
		}
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		isPointDown = true;
		lastInvokeTime = Time.time;
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		ResetData();
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		ResetData();
	}
}
