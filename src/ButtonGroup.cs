using System.Collections;
using DG.Tweening;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ButtonGroup : MonoBehaviour, ISelectableListener
{
	public class ButtonGroupClickedEvent : UnityEvent
	{
	}

	public bool m_AllowSwitchOff;

	[SerializeField]
	private Transform m_ClickEffect;

	[SerializeField]
	private bool m_AnimEnable = true;

	[SerializeField]
	private bool m_CotrolByScript = true;

	[SerializeField]
	public ButtonGroupElement[] m_Elements;

	[HideInInspector]
	public int m_LastClickIndex;

	[HideInInspector]
	public int m_ClickIndex;

	private bool interactable = true;

	private ButtonGroupClickedEvent m_OnClick = new ButtonGroupClickedEvent();

	[HideInInspector]
	public bool Interactable
	{
		get
		{
			return interactable;
		}
		set
		{
			interactable = value;
			if (!value && m_AllowSwitchOff)
			{
				m_ClickEffect.SetActivate(active: false);
			}
		}
	}

	public ButtonGroupClickedEvent onClick => m_OnClick;

	private void Awake()
	{
		if (!m_CotrolByScript && m_Elements != null && m_Elements.Length != 0)
		{
			ButtonOffer(m_Elements);
		}
	}

	public void OnButtonClickEvent()
	{
		if (!interactable)
		{
			return;
		}
		AudioController.PlayBtn("system_tongyongdj");
		onClick?.Invoke();
		if (m_AllowSwitchOff && m_LastClickIndex == m_ClickIndex)
		{
			m_LastClickIndex = -1;
			if (m_ClickEffect != null)
			{
				m_ClickEffect.SetActivate(active: false);
			}
			return;
		}
		Color color = default(Color);
		if (m_LastClickIndex != -1 && m_AnimEnable)
		{
			ColorUtility.TryParseHtmlString("#b8b8b8", out color);
			TextMeshProUGUI text = m_Elements[m_LastClickIndex].text;
			if (text != null)
			{
				text.color = color;
			}
		}
		m_LastClickIndex = m_ClickIndex;
		if (m_LastClickIndex != -1 && m_AnimEnable)
		{
			ColorUtility.TryParseHtmlString("#dbb06a", out color);
			TextMeshProUGUI text2 = m_Elements[m_LastClickIndex].text;
			if (text2 != null)
			{
				text2.color = color;
			}
		}
		if (m_ClickEffect != null)
		{
			if (m_AnimEnable)
			{
				StartCoroutine(DoEffectMove());
			}
			else
			{
				m_ClickEffect.localPosition = m_Elements[m_ClickIndex].transform.localPosition;
			}
			m_ClickEffect.SetActivate(active: true);
		}
	}

	private IEnumerator DoEffectMove()
	{
		m_ClickEffect.DOKill();
		yield return new WaitForEndOfFrame();
		m_ClickEffect.DOLocalMove(m_Elements[m_ClickIndex].transform.localPosition, 0.35f).SetUpdate(isIndependentUpdate: true);
	}

	public void SetEffectPosition(int index)
	{
		if (index >= 0 && index < m_Elements.Length && m_ClickEffect != null)
		{
			if (m_AnimEnable)
			{
				m_ClickEffect.DOLocalMove(m_Elements[index].transform.localPosition, 0.35f).SetUpdate(isIndependentUpdate: true);
			}
			else
			{
				m_ClickEffect.localPosition = m_Elements[index].transform.localPosition;
			}
		}
	}

	public void SetEffectState(bool active)
	{
		if (m_ClickEffect != null)
		{
			m_ClickEffect.SetActivate(active);
		}
	}

	public void ButtonOffer(ButtonGroupElement[] buttons)
	{
		m_LastClickIndex = -1;
		m_Elements = buttons;
		for (int i = 0; i < m_Elements.Length; i++)
		{
			m_Elements[i].m_Index = i;
			m_Elements[i].GroupOffer(this);
		}
		if (!m_AllowSwitchOff)
		{
			m_ClickIndex = 0;
			m_Elements[0].Invoke();
		}
		else if (m_ClickEffect != null)
		{
			m_ClickEffect.SetActivate(active: false);
		}
	}

	public void TextsOffer(string[] texts)
	{
		for (int i = 0; i < m_Elements.Length; i++)
		{
			m_Elements[i].TextOffer(texts[i]);
		}
	}

	public bool MoveToggle(int MoveDir)
	{
		int num = m_LastClickIndex;
		for (int i = 1; i < m_Elements.Length; i++)
		{
			num = (num + MoveDir * i + m_Elements.Length) % m_Elements.Length;
			if (m_Elements[num].gameObject.activeInHierarchy)
			{
				m_Elements[num].Invoke();
				return true;
			}
		}
		return false;
	}

	public void OnFocus(bool focus, bool isForceFocus)
	{
	}
}
