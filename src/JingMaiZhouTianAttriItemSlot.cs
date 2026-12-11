using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class JingMaiZhouTianAttriItemSlot : UIItemSlot, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public Transform hoverTipPos;

	public TextMeshProUGUI valueText;

	public WordEntryItem itemDataWordEntry;

	public bool mbUseAttriColor = true;

	public void OnPointerEnter(PointerEventData eventData)
	{
	}

	public void OnPointerExit(PointerEventData eventData)
	{
	}

	protected override void Awake()
	{
		base.Awake();
	}

	protected override void OnReset()
	{
		base.OnReset();
		if (GetItemData<WordEntryItem>() != null)
		{
			itemDataWordEntry = GetItemData<WordEntryItem>();
			valueText.SetLocalText(Tools.GetQualityDes(itemDataWordEntry.Quality_NOS(), itemDataWordEntry.Name_NOS()) + "    " + itemDataWordEntry.Description_NOS());
			_ = GetComponent<RectTransform>().sizeDelta;
			GetComponent<RectTransform>().sizeDelta = new Vector2(218f, 41f);
			LayoutRebuilder.ForceRebuildLayoutImmediate(base.transform.parent.GetComponent<RectTransform>());
		}
	}
}
