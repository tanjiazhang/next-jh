using UnityEngine;
using UnityEngine.EventSystems;

public class MailTypeItemSlot : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public GameObject gb0;

	public GameObject gb1;

	private void Awake()
	{
		Reset();
	}

	public void Reset()
	{
		gb0.SetActive(value: true);
		gb1.SetActive(value: false);
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		gb0.SetActive(value: false);
		gb1.SetActive(value: true);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		gb0.SetActive(value: true);
		gb1.SetActive(value: false);
	}
}
