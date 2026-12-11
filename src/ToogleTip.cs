using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ToogleTip : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	private Toggle toggle;

	public TextMeshProUGUI lockDes;

	private void Awake()
	{
		toggle = GetComponent<Toggle>();
		lockDes.SetActivate(active: false);
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (!toggle.enabled)
		{
			lockDes.SetActivate(active: true);
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (!toggle.enabled)
		{
			lockDes.SetActivate(active: false);
		}
	}
}
