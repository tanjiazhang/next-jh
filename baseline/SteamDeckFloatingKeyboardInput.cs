using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Text;
using Steamworks;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(TMP_InputField))]
public class SteamDeckFloatingKeyboardInput : MonoBehaviour, ISelectHandler, IEventSystemHandler
{
	public TMP_InputField inputField;

	public string keyboardTitle = "请输入内容";

	public int maxLength = 256;

	private TMP_InputField currentActiveInputField;

	private Callback<FloatingGamepadTextInputDismissed_t> floatingKeyboardCallback;

	private const uint WM_INPUTLANGCHANGEREQUEST = 80u;

	private const int INPUTLANGCHANGE_SYSCHARSET = 1;

	[DllImport("user32.dll")]
	private static extern IntPtr GetForegroundWindow();

	[DllImport("user32.dll")]
	private static extern bool PostMessage(IntPtr hWnd, uint Msg, int wParam, int lParam);

	private void Awake()
	{
		if (inputField == null)
		{
			inputField = GetComponent<TMP_InputField>();
		}
	}

	private void OnEnable()
	{
		if (AppGame.Instance.m_IsSteamTest && SteamManager.Initialized && SteamUtils.IsSteamRunningOnSteamDeck())
		{
			floatingKeyboardCallback = Callback<FloatingGamepadTextInputDismissed_t>.Create(OnFloatingKeyboardDismissed);
		}
	}

	private void OnDisable()
	{
		if (floatingKeyboardCallback != null)
		{
			floatingKeyboardCallback.Dispose();
			floatingKeyboardCallback = null;
		}
	}

	public void OnSelect(BaseEventData eventData)
	{
		if (inputField.enabled && inputField.interactable && AppGame.Instance.m_IsSteamTest && SteamManager.Initialized && SteamUtils.IsSteamRunningOnSteamDeck())
		{
			currentActiveInputField = inputField;
			RectTransform component = inputField.GetComponent<RectTransform>();
			Vector3[] array = new Vector3[4];
			component.GetWorldCorners(array);
			Vector2 vector = AppGame.WorldToScreenPoint(array[0]);
			float num = component.rect.width * component.lossyScale.x;
			float num2 = component.rect.height * component.lossyScale.y;
			SteamUtils.ShowFloatingGamepadTextInput(EFloatingGamepadTextInputMode.k_EFloatingGamepadTextInputModeModeSingleLine, (int)vector.x, (int)vector.y, (int)num, (int)num2);
		}
	}

	private IEnumerator DelaySwitchIME()
	{
		yield return new WaitForSeconds(0.5f);
		SwitchToChineseIME();
	}

	private void SwitchToChineseIME()
	{
		PostMessage(GetForegroundWindow(), 80u, 1, 2052);
	}

	private void OnFloatingKeyboardDismissed(FloatingGamepadTextInputDismissed_t callback)
	{
		if (AppGame.Instance.m_IsSteamTest && SteamManager.Initialized && currentActiveInputField != null)
		{
			uint enteredGamepadTextLength = SteamUtils.GetEnteredGamepadTextLength();
			uint num = enteredGamepadTextLength * 4 + 1;
			if (SteamUtils.GetEnteredGamepadTextInput(out var pchText, num))
			{
				byte[] bytes = Encoding.Default.GetBytes(pchText);
				string text = Encoding.UTF8.GetString(bytes);
				Debug.LogError($"OnKeyboardDismissed: text={pchText},{num},{enteredGamepadTextLength},{text}");
			}
			else
			{
				Debug.LogError("OnKeyboardDismissed: GetEnteredGamepadTextInput failed");
			}
			currentActiveInputField = null;
		}
	}
}
