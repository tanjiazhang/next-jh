using UnityEngine;
using UnityEngine.EventSystems;

public class PointerEnterToShowAttri : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	[SerializeField]
	private GameObject[] gos_Show;

	private void Awake()
	{
		OnPointerExit(null);
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		for (int i = 0; i < gos_Show.Length; i++)
		{
			gos_Show[i].SetActive(value: true);
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		for (int i = 0; i < gos_Show.Length; i++)
		{
			gos_Show[i].SetActive(value: false);
		}
	}
}
