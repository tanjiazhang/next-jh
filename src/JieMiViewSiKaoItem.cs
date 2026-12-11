using System;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class JieMiViewSiKaoItem : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
{
	public Image m_Bg;

	public TextMeshProUGUI m_TextMeshProUGUI;

	public Sprite m_PointerEnterSprite;

	public Sprite m_PointerExitSprite;

	private int strId;

	private Action m_Action;

	public void SetData(string str, Action action = null)
	{
		strId = -1;
		m_TextMeshProUGUI.SetLocalText(str);
		m_Bg.sprite = m_PointerExitSprite;
		m_TextMeshProUGUI.color = new Color(0.79607844f, 0.79607844f, 0.79607844f);
		m_Action = action;
	}

	public void SetData(int stringLangId)
	{
		strId = stringLangId;
		m_TextMeshProUGUI.SetLocalText(Stringlang.GetStr(stringLangId));
		m_Bg.sprite = m_PointerExitSprite;
		m_TextMeshProUGUI.color = new Color(0.79607844f, 0.79607844f, 0.79607844f);
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		m_Bg.sprite = m_PointerEnterSprite;
		m_TextMeshProUGUI.color = new Color(0.08627451f, 0.07450981f, 0.07450981f);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		m_Bg.sprite = m_PointerExitSprite;
		m_TextMeshProUGUI.color = new Color(0.79607844f, 0.79607844f, 0.79607844f);
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (strId == -1)
		{
			m_Action?.Invoke();
			return;
		}
		JieMiViewZhengHePart.Instance.OnSelectSiKaoItem(strId);
		JieMiQuestView.Instance.m_Yindao.OnNextYindao();
	}
}
