using System.Collections;
using SweetPotato;

namespace UnityEngine.UI;

[RequireComponent(typeof(GamePadBigSmallKeyImageTip))]
public class MyToggleGroup : ToggleGroup, ISelectableListener
{
	public RectTransform viewport;

	private GamePadBigSmallKeyImageTip m_GamePadBigSmallKeyImageTip;

	private Coroutine m_CoroutineForGamePadKeyTip;

	private bool isForceFocus;

	public bool CanKeyEvent { get; set; }

	protected override void Awake()
	{
		base.Awake();
		CanKeyEvent = true;
		foreach (Toggle toggle in m_Toggles)
		{
			Navigation navigation = toggle.navigation;
			navigation.mode = Navigation.Mode.None;
			toggle.navigation = navigation;
		}
		m_GamePadBigSmallKeyImageTip = GetComponent<GamePadBigSmallKeyImageTip>();
	}

	public new void UnregisterToggle(Toggle toggle)
	{
		base.UnregisterToggle(toggle);
		Navigation navigation = toggle.navigation;
		navigation.mode = Navigation.Mode.None;
		toggle.navigation = navigation;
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
		if (m_CoroutineForGamePadKeyTip != null)
		{
			StopCoroutine(m_CoroutineForGamePadKeyTip);
			m_CoroutineForGamePadKeyTip = null;
		}
	}

	private void SetGamePadKeyTipPos()
	{
		if (viewport != null)
		{
			m_GamePadBigSmallKeyImageTip.SetKeyTipPosition(viewport, viewport);
		}
		else if (m_Toggles.Count > 1)
		{
			m_GamePadBigSmallKeyImageTip.SetKeyTipPosition(m_Toggles[0].GetComponent<RectTransform>(), m_Toggles[m_Toggles.Count - 1].GetComponent<RectTransform>());
		}
	}

	public bool MoveToggle(int MoveDir)
	{
		if (!CanKeyEvent)
		{
			return false;
		}
		int num = 0;
		for (int i = 0; i < m_Toggles.Count; i++)
		{
			if (m_Toggles[i].isOn)
			{
				num = i;
				break;
			}
		}
		for (int j = 1; j < m_Toggles.Count; j++)
		{
			num = (num + MoveDir * j + m_Toggles.Count) % m_Toggles.Count;
			if (m_Toggles[num].gameObject.activeInHierarchy)
			{
				m_Toggles[num].isOn = true;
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
