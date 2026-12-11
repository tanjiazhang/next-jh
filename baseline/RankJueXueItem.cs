using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class RankJueXueItem : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerDownHandler, IPointerUpHandler
{
	public void OnPointerClick(PointerEventData eventData)
	{
	}

	private void Start()
	{
		GetComponent<Image>().alphaHitTestMinimumThreshold = 0.2f;
	}

	private void Update()
	{
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		base.transform.parent.parent.Find("EventCollector").GetComponent<SlidePage>().OnPointerDown(eventData);
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		base.transform.parent.parent.Find("EventCollector").GetComponent<SlidePage>().OnPointerUp(eventData);
	}
}
