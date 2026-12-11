using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ModSpace;

public class DBDataSlot : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	[SerializeField]
	private ShowDbDataForm _Parent;

	[SerializeField]
	private TextMeshProUGUI txt_Name;

	[SerializeField]
	private TextMeshProUGUI txt_ID;

	[SerializeField]
	private TextMeshProUGUI txt_Desc;

	[SerializeField]
	private Button btn_Del;

	[SerializeField]
	private Button btn_Set;

	public Button btn_Select;

	[SerializeField]
	private Image img_Select;

	public UIItemData _Data;

	private void Awake()
	{
		ShowOrHide(_show: false);
		img_Select.gameObject.SetActive(value: false);
		btn_Select.onClick.AddListener(OnSelect);
	}

	public void Init(UIItemData _data)
	{
		_Data = _data;
		Refresh();
	}

	public void Refresh()
	{
		img_Select.gameObject.SetActive(_Parent.IsSelected(this));
		txt_Name.SetLocalText(_Data.GetName());
		txt_ID.SetLocalText(_Data.GetId().ToString());
		if (_Data is WordEntryType wordEntryType)
		{
			txt_Desc.SetLocalText(Stringlang.GetStr(wordEntryType.desId));
		}
		else
		{
			txt_Desc.SetLocalText("");
		}
	}

	public void OnDeselect()
	{
		_Parent.OnDeselect(this);
		img_Select.gameObject.SetActive(_Parent.IsSelected(this));
	}

	public void OnSelect()
	{
		_Parent.OnSelect(this);
		img_Select.gameObject.SetActive(_Parent.IsSelected(this));
	}

	private void ShowOrHide(bool _show)
	{
		btn_Del.gameObject.SetActive(_show);
		btn_Set.gameObject.SetActive(_show);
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
