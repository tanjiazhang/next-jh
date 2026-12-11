using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ModSpace;

public class ReflectListGridInnerSlot : MonoBehaviour
{
	[SerializeField]
	public ReflectListObjectForm _Parent;

	[SerializeField]
	private TextMeshProUGUI txt_ID;

	[SerializeField]
	private ReflectListGridInnerGrid rowItemGrid;

	public Button btn_Select;

	[SerializeField]
	private Image img_Select;

	public ItemDataObject _Data;

	public RectTransform _Content;

	private void Awake()
	{
		ShowOrHide(_show: false);
		img_Select.gameObject.SetActive(value: false);
		btn_Select.onClick.AddListener(OnSelect);
	}

	public void Init(UIItemData _data)
	{
		_Data = _data as ItemDataObject;
		rowItemGrid._Data = _Data;
		rowItemGrid._Parent = this;
		rowItemGrid.Refresh();
		Refresh();
	}

	public void Refresh()
	{
		img_Select.gameObject.SetActive(_Parent.IsSelected(this));
	}

	public void OnSelect()
	{
		_Parent.OnSelect(this);
		img_Select.gameObject.SetActive(_Parent.IsSelected(this));
	}

	private void ShowOrHide(bool _show)
	{
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		ShowOrHide(_show: false);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		ShowOrHide(_show: false);
	}
}
