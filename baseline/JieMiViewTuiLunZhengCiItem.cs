using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class JieMiViewTuiLunZhengCiItem : MonoBehaviour, IDragHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler, IPointerEnterHandler, IPointerExitHandler
{
	public Image m_Bg;

	public TextMeshProUGUI m_Title;

	public TextMeshProUGUI m_Des;

	public TextMeshProUGUI m_WenHao;

	public Image m_Image;

	public QuestJieMi m_QuestJieMi;

	public bool m_CanDrag = true;

	private bool draging;

	private Image dragItem;

	private void Awake()
	{
		this.GetOrAddComponent<Button>().onClick.AddListener(OnClick);
	}

	private void OnClick()
	{
		JieMiViewZhengHePart.Instance.OnZhengCiClick(this);
	}

	public void Select()
	{
		m_Bg.sprite = JieMiView.Instance.m_ZhengCiItemSprites[0];
		m_Title.color = new Color(4f / 51f, 0.07450981f, 0.07450981f, 1f);
		m_Des.color = new Color(0.2784314f, 14f / 51f, 14f / 51f, 1f);
		JieMiViewZhengHePart.Instance.ShowZhengCiTip(this);
	}

	public void UnSelect()
	{
		m_Bg.sprite = JieMiView.Instance.m_ZhengCiItemSprites[1];
		m_Title.color = new Color(0.9411765f, 0.9411765f, 0.9411765f, 1f);
		m_Des.color = new Color(0.6156863f, 0.6156863f, 0.6156863f, 1f);
		JieMiViewZhengHePart.Instance.HideTip();
	}

	public void SetData(QuestJieMi questJieMi)
	{
		m_QuestJieMi = questJieMi;
		m_Title.SetLocalText(Stringlang.GetStr(questJieMi.nameId));
		m_Des.SetLocalText(Stringlang.GetStr(questJieMi.descId));
		if (!QuestJieMi.CheckStrShowCondition(questJieMi.Id))
		{
			m_WenHao.SetActivate(active: true);
			m_Des.SetLocalText("");
			m_Title.SetLocalText(LocalString.unknownzhengci);
			m_CanDrag = false;
			m_Image.SetActivate(active: false);
			base.transform.SetAsLastSibling();
		}
		else
		{
			m_WenHao.SetActivate(active: false);
			m_CanDrag = true;
			m_Image.SetActivate(active: true);
		}
		UnSelect();
	}

	public void OnDrag(PointerEventData eventData)
	{
		if (m_CanDrag && draging)
		{
			Vector2 vector = AppGame.Instance.uiCamera.ScreenToViewportPoint(Input.mousePosition);
			Vector2 zero = Vector2.zero;
			RectTransform component = JieMiView.Instance.GetComponent<RectTransform>();
			zero.x = (vector.x - 0.5f) * component.rect.width;
			zero.y = (vector.y - 0.5f) * component.rect.height;
			dragItem.GetComponent<RectTransform>().anchoredPosition = zero;
		}
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
		if (m_CanDrag && m_CanDrag)
		{
			draging = true;
			RectTransform orCreateDragItem = JieMiViewZhengHePart.Instance.GetOrCreateDragItem();
			orCreateDragItem.SetActivate(active: true);
			dragItem = orCreateDragItem.GetComponent<Image>();
			dragItem.GetComponent<JieMiViewTuiLunDragImg>().SetData(m_QuestJieMi);
			base.transform.GetOrAddComponent<CanvasGroup>().alpha = 0f;
			if (m_QuestJieMi.type == 1)
			{
				dragItem.sprite = JieMiViewZhengHePart.Instance.m_ZhengCiSprite;
			}
			else if (m_QuestJieMi.type == 2)
			{
				dragItem.sprite = ItemPrototype.GetIcon(m_QuestJieMi.roleItemId);
			}
			JieMiViewZhengHePart.Instance.HideTip();
			JieMiViewZhengHePart.Instance.UnSelectAll();
		}
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		if (!m_CanDrag)
		{
			return;
		}
		draging = false;
		dragItem.SetActivate(active: false);
		base.transform.GetOrAddComponent<CanvasGroup>().alpha = 1f;
		List<RaycastResult> list = new List<RaycastResult>();
		eventData.position = Input.mousePosition;
		EventSystem.current.RaycastAll(eventData, list);
		bool flag = false;
		foreach (RaycastResult item in list)
		{
			if (item.gameObject.name.Equals("leftjiemipan") || item.gameObject.name.Equals("rightjiemipan"))
			{
				JieMiView.Instance.GetComponent<RectTransform>();
				dragItem.GetComponent<RectTransform>().localPosition = item.gameObject.GetComponent<RectTransform>().localPosition;
				dragItem.SetActivate(active: true);
				JieMiViewZhengHePart.Instance.ReplaceChoosedItem(dragItem.GetComponent<JieMiViewTuiLunDragImg>());
				if (m_QuestJieMi.type == 1)
				{
					JieMiViewZhengHePart.Instance.AddChooseId(m_QuestJieMi.Id);
				}
				else if (m_QuestJieMi.type == 2)
				{
					JieMiViewZhengHePart.Instance.AddChooseId(m_QuestJieMi.Id);
				}
				JieMiViewZhengHePart.Instance.RefreshZhengCiList();
				JieMiViewZhengHePart.Instance.RefreshXianSuoList();
				JieMiViewZhengHePart.Instance.CheckTuiLun();
				flag = true;
				AudioController.PlayBtn("system_jiemifang");
				JieMiQuestView.Instance.m_Yindao.OnNextYindao();
			}
		}
		if (!flag)
		{
			if (m_QuestJieMi.type == 1)
			{
				JieMiViewZhengHePart.Instance.RemoveChooseId(m_QuestJieMi.Id);
			}
			else if (m_QuestJieMi.type == 2)
			{
				JieMiViewZhengHePart.Instance.RemoveChooseId(m_QuestJieMi.Id);
			}
			JieMiViewZhengHePart.Instance.RefreshZhengCiList();
			JieMiViewZhengHePart.Instance.RefreshXianSuoList();
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		JieMiViewZhengHePart.Instance.ShowZhengCiTip(this);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		JieMiViewZhengHePart.Instance.HideTip();
	}
}
