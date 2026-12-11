using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using SweetPotato;
using UnityEngine.EventSystems;

namespace UnityEngine.UI;

[AddComponentMenu("UI/MyButtons Group", 32)]
[DisallowMultipleComponent]
[RequireComponent(typeof(GamePadBigSmallKeyImageTip))]
public class MyButtonsGroup : UIBehaviour, ISelectableListener
{
	public List<Button> m_Buttons = new List<Button>();

	private int m_clickedButtonIndex;

	private bool isForceFocus;

	public Transform m_ClickEffect;

	private GamePadBigSmallKeyImageTip m_GamePadBigSmallKeyImageTip;

	private Coroutine m_CoroutineForGamePadKeyTip;

	private bool interactable = true;

	[HideInInspector]
	public int clickedButtonIndex
	{
		get
		{
			return m_clickedButtonIndex;
		}
		set
		{
			m_clickedButtonIndex = value;
			if (m_ClickEffect != null)
			{
				m_ClickEffect.SetActivate(active: true);
				m_ClickEffect.transform.parent = m_Buttons[m_clickedButtonIndex].transform;
				m_ClickEffect.localPosition = Vector3.zero;
				m_ClickEffect.SetAsFirstSibling();
			}
		}
	}

	public bool Interactable
	{
		get
		{
			return interactable;
		}
		set
		{
			interactable = value;
		}
	}

	protected override void Awake()
	{
		base.Awake();
		foreach (Button button in m_Buttons)
		{
			Navigation navigation = button.navigation;
			navigation.mode = Navigation.Mode.None;
			button.navigation = navigation;
		}
		m_GamePadBigSmallKeyImageTip = GetComponent<GamePadBigSmallKeyImageTip>();
	}

	private IEnumerator CoroutineForGamePadKeyTip()
	{
		yield return null;
		LayoutRebuilder.ForceRebuildLayoutImmediate(GetComponent<RectTransform>());
		yield return null;
		SetGamePadKeyTipPos();
		OnFocus(SelectablePanel.IsShouBingMode, isForceFocus);
	}

	protected override void OnDisable()
	{
		if (m_CoroutineForGamePadKeyTip != null)
		{
			StopCoroutine(m_CoroutineForGamePadKeyTip);
			m_CoroutineForGamePadKeyTip = null;
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		if (m_CoroutineForGamePadKeyTip == null)
		{
			m_CoroutineForGamePadKeyTip = StartCoroutine(CoroutineForGamePadKeyTip());
		}
	}

	private void SetGamePadKeyTipPos()
	{
		if (m_Buttons.Count > 1)
		{
			m_GamePadBigSmallKeyImageTip.SetKeyTipPosition(m_Buttons[0].GetComponent<RectTransform>(), m_Buttons[m_Buttons.Count - 1].GetComponent<RectTransform>());
		}
	}

	public void ReCalcButtons()
	{
		m_Buttons.Clear();
		Button[] componentsInChildren = GetComponentsInChildren<Button>(includeInactive: true);
		foreach (Button item in componentsInChildren)
		{
			m_Buttons.Add(item);
		}
		if (m_CoroutineForGamePadKeyTip != null)
		{
			StopCoroutine(m_CoroutineForGamePadKeyTip);
			m_CoroutineForGamePadKeyTip = null;
		}
		m_CoroutineForGamePadKeyTip = StartCoroutine(CoroutineForGamePadKeyTip());
	}

	public bool MoveToggle(int MoveDir)
	{
		int num = clickedButtonIndex;
		if (clickedButtonIndex == -1 && MoveDir == -1)
		{
			num = 0;
		}
		for (int i = 1; i < m_Buttons.Count; i++)
		{
			num = (num + MoveDir * i + m_Buttons.Count) % m_Buttons.Count;
			if (m_Buttons[num].gameObject.activeInHierarchy)
			{
				m_Buttons[num].onClick.Invoke();
				clickedButtonIndex = num;
				FormManager.Instance.MoveSelectedTip(m_Buttons[num].transform);
				break;
			}
		}
		return true;
	}

	public void ClickButton(int buttonId)
	{
		if (buttonId >= 0 && buttonId < m_Buttons.Count && m_Buttons[buttonId].gameObject.activeInHierarchy)
		{
			clickedButtonIndex = buttonId;
			m_Buttons[buttonId].onClick.Invoke();
		}
	}

	private IEnumerator DoEffectMove()
	{
		m_ClickEffect.DOKill();
		yield return new WaitForEndOfFrame();
		m_ClickEffect.DOLocalMove(m_Buttons[clickedButtonIndex].transform.localPosition, 0.35f).SetUpdate(isIndependentUpdate: true);
	}

	public void SetEffectPosition(int index)
	{
		if (index >= 0 && index < m_Buttons.Count && m_ClickEffect != null)
		{
			m_ClickEffect.localPosition = m_Buttons[index].transform.localPosition;
		}
	}

	public void SetEffectState(bool active)
	{
		if (m_ClickEffect != null)
		{
			m_ClickEffect.SetActivate(active);
		}
	}

	public void OnFocus(bool focus, bool isForceFocus)
	{
		if (m_GamePadBigSmallKeyImageTip != null)
		{
			this.isForceFocus = isForceFocus;
			focus = focus && (isForceFocus || SelectablePanel.ShowMenuShortcutKey(base.gameObject.GetComponent<SelectableMenuKey>()));
			if (focus)
			{
				SetGamePadKeyTipPos();
			}
			m_GamePadBigSmallKeyImageTip.OnFocus(focus);
		}
	}
}
