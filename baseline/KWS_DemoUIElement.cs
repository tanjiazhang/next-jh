using System;
using UnityEngine;
using UnityEngine.UI;

public class KWS_DemoUIElement : MonoBehaviour
{
	public Text TextLabel;

	public RectTransform Rect;

	public Slider Slider;

	public Button Button;

	private Action currentButtonAction;

	private Action<float> currentSliderAction;

	private string initializedText;

	private Color enabledColor = new Color(0.9f, 1f, 0.9f);

	private Color disabledColor = new Color(0.75f, 0.75f, 0.75f);

	private bool isActive;

	private int currentClickCount;

	private string[] buttonPrefixStatus;

	public void Initialize(string text, Action buttonAction, bool currentActive, params string[] prefixStatus)
	{
		initializedText = text;
		TextLabel.text = initializedText + ((prefixStatus.Length != 0) ? prefixStatus[0] : string.Empty);
		currentButtonAction = buttonAction;
		isActive = currentActive;
		buttonPrefixStatus = prefixStatus;
		UpdateButtonStatus(prefixStatus);
	}

	public void Initialize(string text, Action<float> sliderAction)
	{
		TextLabel.text = text;
		currentSliderAction = sliderAction;
	}

	private void UpdateButtonStatus(params string[] prefixStatus)
	{
		if (prefixStatus.Length == 2)
		{
			GetComponent<Image>().color = (isActive ? enabledColor : disabledColor);
			TextLabel.text = initializedText + " " + (isActive ? prefixStatus[0] : prefixStatus[1]);
		}
		if (prefixStatus.Length == 3)
		{
			GetComponent<Image>().color = enabledColor;
			string text = prefixStatus[currentClickCount % prefixStatus.Length];
			TextLabel.text = initializedText + " " + text;
		}
	}

	public void OnButtonClick()
	{
		if (currentButtonAction != null)
		{
			currentClickCount++;
			isActive = !isActive;
			UpdateButtonStatus(buttonPrefixStatus);
			currentButtonAction();
		}
	}

	public void OnSliderValueChanged()
	{
		if (currentSliderAction != null)
		{
			currentSliderAction(Slider.value);
		}
	}
}
