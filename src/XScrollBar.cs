using Com.TheFallenGames.OSA.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class XScrollBar : MonoBehaviour, IDragHandler, IEventSystemHandler
{
	public Object scrollRect;

	public Scrollbar scrollbar;

	public Image handle;

	public Sprite[] sprites;

	private IOSA osa;

	private ScrollRect scroll;

	private void Awake()
	{
		PointerInOutClickComponnet orAddComponent = scrollbar.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent.On_MouseIn = MouseIn;
		orAddComponent.On_MouseOut = MouseOut;
		orAddComponent.On_MouseDown = MouseDown;
		orAddComponent.On_MouseUp = MouseUp;
		GameObject gameObject = scrollRect as GameObject;
		if (gameObject != null)
		{
			osa = gameObject.GetComponent<IOSA>();
			scroll = gameObject.GetComponent<ScrollRect>();
		}
	}

	private void MouseUp(PointerEventData data)
	{
		handle.sprite = sprites[0];
	}

	private void MouseDown(PointerEventData data)
	{
		handle.sprite = sprites[1];
	}

	private void MouseOut(PointerEventData data)
	{
	}

	private void MouseIn(PointerEventData data)
	{
	}

	public void OnDrag(PointerEventData eventData)
	{
		scrollbar.OnDrag(eventData);
		handle.sprite = sprites[1];
		if (scroll != null)
		{
			scroll.verticalNormalizedPosition = scrollbar.value;
		}
		if (osa != null)
		{
			osa.SetNormalizedPosition(scrollbar.value);
		}
	}
}
