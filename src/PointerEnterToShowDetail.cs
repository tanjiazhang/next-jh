using SweetPotato;
using UnityEngine;
using UnityEngine.EventSystems;

public class PointerEnterToShowDetail : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	private UIItemData data;

	private RectTransform rtf_Self;

	private void Awake()
	{
		rtf_Self = GetComponent<RectTransform>();
	}

	public void SetData(UIItemData data)
	{
		this.data = data;
	}

	private void OnMouseEnter()
	{
	}

	private void OnMouseExit()
	{
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		CommonTipView commonTipView = HintUILayer.Instance?.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView;
		if (commonTipView != null)
		{
			commonTipView.ShowItemDetail(null, new Vector2(-700f, 40f));
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (data != null)
		{
			CommonTipView commonTipView = HintUILayer.Instance?.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView;
			if (commonTipView != null)
			{
				commonTipView.ShowItemDetail(data as Item, new Vector2(-700f, 40f));
			}
		}
	}
}
