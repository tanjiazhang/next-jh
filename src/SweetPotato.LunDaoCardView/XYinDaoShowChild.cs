using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SweetPotato.LunDaoCardView;

public class XYinDaoShowChild : MonoBehaviour
{
	public List<RectTransform> parentsRect = new List<RectTransform>();

	public List<RectTransform> childRect = new List<RectTransform>();

	public List<RectTransform> childRect1 = new List<RectTransform>();

	public List<RectTransform> childRectNotGoNext = new List<RectTransform>();

	public bool m_IFHaveButton_GoNext;

	public float m_WaitSetTime;

	public bool m_YingDaoHideMask;

	private float m_Timer;

	[HideInInspector]
	public bool m_TimerTrigger;

	private XYindao _xYindao;

	private void Update()
	{
		if (m_WaitSetTime > 0f && !m_TimerTrigger)
		{
			m_Timer += Time.unscaledDeltaTime;
			if (m_Timer > m_WaitSetTime)
			{
				EnableAction();
				m_TimerTrigger = true;
			}
		}
	}

	private void OnEnable()
	{
		m_Timer = 0f;
		if (_xYindao == null)
		{
			_xYindao = GetComponentInParent<XYindao>();
		}
		if (m_YingDaoHideMask && (bool)_xYindao)
		{
			_xYindao.GetOrAddComponent<CanvasGroup>().alpha = 0f;
		}
		if (m_WaitSetTime <= 0f)
		{
			EnableAction();
		}
	}

	private void EnableAction()
	{
		if (!_xYindao)
		{
			return;
		}
		if (m_YingDaoHideMask && (bool)_xYindao)
		{
			_xYindao.GetOrAddComponent<CanvasGroup>().alpha = 1f;
		}
		foreach (RectTransform item in parentsRect)
		{
			for (int i = 0; i < item.childCount; i++)
			{
				Transform child = item.GetChild(i);
				SetChildRectAddUICanvas(child);
			}
		}
		foreach (RectTransform item2 in childRect)
		{
			if (item2 != null && item2.gameObject.activeSelf)
			{
				SetChildRectAddUICanvas(item2);
			}
		}
		foreach (RectTransform item3 in childRect1)
		{
			if (item3 != null && item3.gameObject.activeSelf)
			{
				SetChildRectAddUICanvas(item3, 101);
			}
		}
		foreach (RectTransform item4 in childRectNotGoNext)
		{
			if (item4 != null && item4.gameObject.activeSelf)
			{
				SetChildRectAddUICanvas(item4, 100, notGoNext: true);
			}
		}
	}

	private void OnDisable()
	{
		if (_xYindao == null)
		{
			_xYindao = GetComponentInParent<XYindao>();
		}
		if (!_xYindao)
		{
			return;
		}
		foreach (RectTransform item in parentsRect)
		{
			for (int i = 0; i < item.childCount; i++)
			{
				Transform child = item.GetChild(i);
				if (child.gameObject.activeSelf)
				{
					SetChildRectRemoveUICanvas(child);
				}
			}
		}
		foreach (RectTransform item2 in childRect)
		{
			if (item2 != null && item2.gameObject.activeSelf)
			{
				SetChildRectRemoveUICanvas(item2);
			}
		}
		foreach (RectTransform item3 in childRect1)
		{
			if (item3 != null && item3.gameObject.activeSelf)
			{
				SetChildRectRemoveUICanvas(item3);
			}
		}
		foreach (RectTransform item4 in childRectNotGoNext)
		{
			if (item4 != null && item4.gameObject.activeSelf)
			{
				SetChildRectRemoveUICanvas(item4, notGoNext: true);
			}
		}
	}

	private void SetChildRectAddUICanvas(Transform child, int sortOrder = 100, bool notGoNext = false)
	{
		if (!child.gameObject.activeSelf)
		{
			return;
		}
		_xYindao.AddUICanvas(child.gameObject, sortOrder, !notGoNext);
		if (m_IFHaveButton_GoNext && !notGoNext)
		{
			Button button = child.GetComponent<Button>();
			if (button == null)
			{
				button = child.GetComponentInChildren<Button>();
			}
			if ((bool)button)
			{
				button.onClick.AddListener(ClickToNext);
			}
			PointerInOutClickComponnet pointerInOutClickComponnet = child.GetComponent<PointerInOutClickComponnet>();
			if (pointerInOutClickComponnet == null)
			{
				pointerInOutClickComponnet = child.GetComponentInChildren<PointerInOutClickComponnet>();
			}
			if ((bool)pointerInOutClickComponnet)
			{
				PointerInOutClickComponnet pointerInOutClickComponnet2 = pointerInOutClickComponnet;
				pointerInOutClickComponnet2.On_MouseClick = (Action<PointerEventData>)Delegate.Combine(pointerInOutClickComponnet2.On_MouseClick, new Action<PointerEventData>(ClickToNext));
			}
		}
	}

	private void SetChildRectRemoveUICanvas(Transform child, bool notGoNext = false)
	{
		if (!child.gameObject.activeSelf)
		{
			return;
		}
		_xYindao.RemoveUICanvas(child.gameObject, !notGoNext);
		if (m_IFHaveButton_GoNext && !notGoNext)
		{
			Button button = child.GetComponent<Button>();
			if (button == null)
			{
				button = child.GetComponentInChildren<Button>();
			}
			if ((bool)button)
			{
				button.onClick.RemoveListener(ClickToNext);
			}
			PointerInOutClickComponnet pointerInOutClickComponnet = child.GetComponent<PointerInOutClickComponnet>();
			if (pointerInOutClickComponnet == null)
			{
				pointerInOutClickComponnet = child.GetComponentInChildren<PointerInOutClickComponnet>();
			}
			if ((bool)pointerInOutClickComponnet)
			{
				PointerInOutClickComponnet pointerInOutClickComponnet2 = pointerInOutClickComponnet;
				pointerInOutClickComponnet2.On_MouseClick = (Action<PointerEventData>)Delegate.Remove(pointerInOutClickComponnet2.On_MouseClick, new Action<PointerEventData>(ClickToNext));
			}
		}
	}

	private void ClickToNext(PointerEventData obj)
	{
		ClickToNext();
	}

	private void ClickToNext()
	{
		_xYindao?.OnNextYindao();
	}
}
