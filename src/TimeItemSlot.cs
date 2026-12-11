using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class TimeItemSlot : UIItemSlot, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
{
	[SerializeField]
	private GameObject go_Hover;

	[SerializeField]
	private TextMeshProUGUI txt_Content;

	[SerializeField]
	private InstantiateView view;

	private TimeItemData data;

	public TimeItemData Data => data;

	public void OnPointerEnter(PointerEventData eventData)
	{
		view.SetUnselected();
		go_Hover.SetActive(value: true);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		go_Hover.SetActive(value: false);
	}

	protected override void OnReset()
	{
		base.OnReset();
		data = GetItemData<TimeItemData>();
		if (data != null)
		{
			go_Hover.SetActive(value: false);
			txt_Content.SetLocalText(data.content);
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		OnClickItem();
		view.OnItemSelected(this);
		view.OnBtnSelectClicked();
	}

	public void SetSelected(bool selected)
	{
		go_Hover.gameObject.SetActive(selected);
	}
}
