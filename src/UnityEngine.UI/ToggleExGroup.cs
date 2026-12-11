using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using SweetPotato;
using UnityEngine.EventSystems;

namespace UnityEngine.UI;

[AddComponentMenu("UI/ToggleEx Group", 32)]
[DisallowMultipleComponent]
[RequireComponent(typeof(GamePadBigSmallKeyImageTip))]
public class ToggleExGroup : UIBehaviour, ISelectableListener
{
	[SerializeField]
	private bool m_AllowSwitchOff;

	private List<ToggleEx> m_ToggleExs = new List<ToggleEx>();

	private GamePadBigSmallKeyImageTip m_GamePadBigSmallKeyImageTip;

	private Coroutine m_CoroutineForGamePadKeyTip;

	private bool isForceFocus;

	public bool allowSwitchOff
	{
		get
		{
			return m_AllowSwitchOff;
		}
		set
		{
			m_AllowSwitchOff = value;
		}
	}

	protected ToggleExGroup()
	{
	}

	protected override void Awake()
	{
		base.Awake();
		foreach (ToggleEx toggleEx in m_ToggleExs)
		{
			Navigation navigation = toggleEx.navigation;
			navigation.mode = Navigation.Mode.None;
			toggleEx.navigation = navigation;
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

	protected override void OnEnable()
	{
		base.OnEnable();
		m_CoroutineForGamePadKeyTip = StartCoroutine(CoroutineForGamePadKeyTip());
	}

	protected override void OnDisable()
	{
		StopCoroutine(m_CoroutineForGamePadKeyTip);
		m_CoroutineForGamePadKeyTip = null;
	}

	private void SetGamePadKeyTipPos()
	{
		if (m_ToggleExs.Count > 1)
		{
			m_GamePadBigSmallKeyImageTip.SetKeyTipPosition(m_ToggleExs[0].GetComponent<RectTransform>(), m_ToggleExs[m_ToggleExs.Count - 1].GetComponent<RectTransform>());
		}
	}

	private void ValidateToggleExIsInGroup(ToggleEx ToggleEx)
	{
		if (ToggleEx == null || !m_ToggleExs.Contains(ToggleEx))
		{
			throw new ArgumentException(string.Format("ToggleEx {0} is not part of ToggleExGroup {1}", new object[2] { ToggleEx, this }));
		}
	}

	public void NotifyToggleExOn(ToggleEx ToggleEx)
	{
		ValidateToggleExIsInGroup(ToggleEx);
		for (int i = 0; i < m_ToggleExs.Count; i++)
		{
			if (!(m_ToggleExs[i] == ToggleEx))
			{
				m_ToggleExs[i].isOn = false;
			}
		}
	}

	public void UnregisterToggleEx(ToggleEx ToggleEx)
	{
		if (m_ToggleExs.Contains(ToggleEx))
		{
			m_ToggleExs.Remove(ToggleEx);
		}
	}

	public void RegisterToggleEx(ToggleEx ToggleEx)
	{
		if (!m_ToggleExs.Contains(ToggleEx))
		{
			m_ToggleExs.Add(ToggleEx);
			Navigation navigation = ToggleEx.navigation;
			navigation.mode = Navigation.Mode.None;
			ToggleEx.navigation = navigation;
		}
	}

	public bool AnyToggleExsOn()
	{
		return m_ToggleExs.Find((ToggleEx x) => x.isOn) != null;
	}

	public IEnumerable<ToggleEx> ActiveToggleExs()
	{
		return m_ToggleExs.Where((ToggleEx x) => x.isOn);
	}

	public void SetAllToggleExsOff()
	{
		bool flag = m_AllowSwitchOff;
		m_AllowSwitchOff = true;
		for (int i = 0; i < m_ToggleExs.Count; i++)
		{
			m_ToggleExs[i].isOn = false;
		}
		m_AllowSwitchOff = flag;
	}

	public void SetAllToggleExsAllowClick(bool mbAllowClick)
	{
		for (int i = 0; i < m_ToggleExs.Count; i++)
		{
			m_ToggleExs[i].AllowClick = mbAllowClick;
		}
	}

	public bool MoveToggle(int MoveDir)
	{
		int num = 0;
		for (int i = 0; i < m_ToggleExs.Count; i++)
		{
			if (m_ToggleExs[i].isOn)
			{
				num = i;
				break;
			}
		}
		for (int j = 1; j < m_ToggleExs.Count; j++)
		{
			num = (num + MoveDir * j + m_ToggleExs.Count) % m_ToggleExs.Count;
			if (m_ToggleExs[num].gameObject.activeInHierarchy)
			{
				m_ToggleExs[num].isOn = true;
				break;
			}
		}
		return true;
	}

	public void OnFocus(bool focus, bool isForceFocus)
	{
		if (m_GamePadBigSmallKeyImageTip != null)
		{
			this.isForceFocus = isForceFocus;
			focus = focus && (isForceFocus || SelectablePanel.ShowMenuShortcutKey(base.gameObject.GetComponent<SelectableMenuKey>()));
			m_GamePadBigSmallKeyImageTip.OnFocus(focus);
		}
	}
}
