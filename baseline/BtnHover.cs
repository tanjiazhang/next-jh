using SweetPotato;
using UnityEngine;
using UnityEngine.EventSystems;

public class BtnHover : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
	public GameObject gbHover;

	private void Awake()
	{
		gbHover.gameObject.SetActive(value: false);
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (gbHover != null)
		{
			gbHover.gameObject.SetActive(value: true);
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (!(gbHover != null))
		{
			return;
		}
		bool active = false;
		BagTipView bagTipView = FormManager.Instance.Find("BagTipView") as BagTipView;
		if (bagTipView != null)
		{
			active = bagTipView.m_JingMaiGraphDetailView != null;
		}
		else
		{
			CommonTipView commonTipView = FormManager.Instance.FindStack("CommonTipView") as CommonTipView;
			if (commonTipView != null && commonTipView.gbXinfaPart.activeInHierarchy)
			{
				active = commonTipView.m_jingMaiGraphDetailView != null;
			}
		}
		gbHover.gameObject.SetActive(active);
	}

	public void HideHover()
	{
		if (gbHover != null)
		{
			gbHover.gameObject.SetActive(value: false);
		}
	}

	public void OnSelect(BaseEventData eventData)
	{
		if (gbHover != null)
		{
			gbHover.gameObject.SetActive(value: true);
		}
	}

	public void OnDeselect(BaseEventData eventData)
	{
		if (gbHover != null)
		{
			gbHover.gameObject.SetActive(value: false);
		}
	}
}
