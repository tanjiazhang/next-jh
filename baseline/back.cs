using UnityEngine;
using UnityEngine.EventSystems;

public class back : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	public void OnPointerClick(PointerEventData eventData)
	{
		base.transform.parent.gameObject.SetActive(value: false);
	}

	private void Start()
	{
	}

	private void Update()
	{
	}
}
