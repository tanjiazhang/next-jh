using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ToggleText : MonoBehaviour
{
	public Toggle m_toggle;

	public TextMeshProUGUI labelText;

	public Color selectedColor;

	public Color unselectedColor;

	private void Awake()
	{
		if (!(m_toggle != null))
		{
			return;
		}
		m_toggle.onValueChanged.AddListener(delegate(bool isOn)
		{
			if (labelText != null)
			{
				labelText.color = (isOn ? selectedColor : unselectedColor);
			}
		});
	}
}
