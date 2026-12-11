using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.EventSystems;

public class JieMiViewTuiLunDragImg : MonoBehaviour, IDragHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler, IPointerClickHandler
{
	private bool draging;

	public QuestJieMi m_QuestJieMi;

	public void SetData(QuestJieMi questJieMi)
	{
		m_QuestJieMi = questJieMi;
	}

	public void OnDrag(PointerEventData eventData)
	{
		if (draging)
		{
			Vector2 vector = AppGame.Instance.uiCamera.ScreenToViewportPoint(Input.mousePosition);
			Vector2 zero = Vector2.zero;
			RectTransform component = JieMiView.Instance.GetComponent<RectTransform>();
			zero.x = (vector.x - 0.5f) * component.sizeDelta.x;
			zero.y = (vector.y - 0.5f) * component.sizeDelta.y;
			GetComponent<RectTransform>().anchoredPosition = zero;
		}
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
		draging = true;
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		draging = false;
		AudioController.PlayBtn("system_jiemifang");
		bool flag = false;
		foreach (RaycastResult item in new List<RaycastResult>())
		{
			if (item.gameObject.name.Equals("leftjiemipan") || item.gameObject.name.Equals("rightjiemipan"))
			{
				JieMiView.Instance.GetComponent<RectTransform>();
				GetComponent<RectTransform>().anchoredPosition = item.gameObject.GetComponent<RectTransform>().anchoredPosition;
				JieMiViewZhengHePart.Instance.CheckTuiLun();
				flag = true;
			}
		}
		if (!flag)
		{
			if (m_QuestJieMi.type == 1)
			{
				JieMiViewZhengHePart.Instance.RemoveChooseId(m_QuestJieMi.Id);
				JieMiViewZhengHePart.Instance.RefreshZhengCiList();
			}
			else if (m_QuestJieMi.type == 2)
			{
				JieMiViewZhengHePart.Instance.RemoveChooseId(m_QuestJieMi.Id);
				JieMiViewZhengHePart.Instance.RefreshXianSuoList();
			}
			this.SetActivate(active: false);
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
	}
}
