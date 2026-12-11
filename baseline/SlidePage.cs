using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SlidePage : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerClickHandler
{
	public List<RectTransform> dragitems;

	public bool IsVerticalDir;

	public List<Toggle> toggles;

	private bool isdrag;

	private RectTransform OnSelectItem;

	private int selectkey;

	private float lastmouseposx;

	private bool isdotween;

	public void OnPointerClick(PointerEventData eventData)
	{
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		isdrag = true;
		lastmouseposx = Input.mousePosition.x;
		if (selectkey < dragitems.Count - 1)
		{
			dragitems[selectkey + 1].gameObject.SetActive(value: true);
			dragitems[selectkey + 1].anchoredPosition = new Vector2(GetComponent<RectTransform>().anchoredPosition.x + GetComponent<RectTransform>().rect.width, OnSelectItem.anchoredPosition.y);
		}
		if (selectkey > 0)
		{
			dragitems[selectkey - 1].gameObject.SetActive(value: true);
			dragitems[selectkey - 1].anchoredPosition = new Vector2(GetComponent<RectTransform>().anchoredPosition.x - GetComponent<RectTransform>().rect.width, OnSelectItem.anchoredPosition.y);
		}
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		if (isdotween)
		{
			return;
		}
		isdrag = false;
		if (selectkey > 0)
		{
			dragitems[selectkey - 1].DOAnchorPosX(GetComponent<RectTransform>().anchoredPosition.x - GetComponent<RectTransform>().rect.width, 0.5f);
		}
		if (selectkey < dragitems.Count - 1)
		{
			dragitems[selectkey + 1].DOAnchorPosX(GetComponent<RectTransform>().anchoredPosition.x + GetComponent<RectTransform>().rect.width, 0.5f);
		}
		if (Mathf.Abs(OnSelectItem.anchoredPosition.x - GetComponent<RectTransform>().anchoredPosition.x) < GetComponent<RectTransform>().rect.width / 3f)
		{
			OnSelectItem.DOMove(base.transform.position, 0.5f);
		}
		else if (OnSelectItem.position.x - base.transform.position.x > 0f)
		{
			if (selectkey > 0)
			{
				dragitems[selectkey - 1].DOMove(base.transform.position, 0.5f);
				isdotween = true;
				OnSelectItem.DOAnchorPosX(GetComponent<RectTransform>().anchoredPosition.x + GetComponent<RectTransform>().rect.width, 0.5f).OnComplete(delegate
				{
					isdotween = false;
					refresh(dragitems[selectkey - 1]);
				});
			}
			else
			{
				OnSelectItem.DOMove(base.transform.position, 0.5f);
			}
		}
		else if (selectkey < dragitems.Count - 1)
		{
			isdotween = true;
			dragitems[selectkey + 1].DOMove(base.transform.position, 0.5f);
			OnSelectItem.DOAnchorPosX(GetComponent<RectTransform>().anchoredPosition.x - GetComponent<RectTransform>().rect.width, 0.5f).OnComplete(delegate
			{
				isdotween = false;
				refresh(dragitems[selectkey + 1]);
			});
		}
		else
		{
			OnSelectItem.DOMove(base.transform.position, 0.5f);
		}
	}

	private void Start()
	{
		refresh(dragitems[0]);
	}

	private void refresh(RectTransform SelectedItem)
	{
		OnSelectItem = SelectedItem;
		int num = 0;
		foreach (RectTransform dragitem in dragitems)
		{
			if (!(dragitem != SelectedItem))
			{
				dragitem.gameObject.SetActive(value: true);
				selectkey = num;
			}
			num++;
		}
		toggles[selectkey].isOn = true;
	}

	private void Update()
	{
		Drag();
	}

	private void Drag()
	{
		if (isdrag && !IsVerticalDir)
		{
			if (selectkey < dragitems.Count - 1)
			{
				dragitems[selectkey + 1].anchoredPosition += new Vector2(Input.mousePosition.x - lastmouseposx, 0f);
			}
			if (selectkey > 0)
			{
				dragitems[selectkey - 1].anchoredPosition += new Vector2(Input.mousePosition.x - lastmouseposx, 0f);
			}
			OnSelectItem.anchoredPosition += new Vector2(Input.mousePosition.x - lastmouseposx, 0f);
			lastmouseposx = Input.mousePosition.x;
		}
	}
}
