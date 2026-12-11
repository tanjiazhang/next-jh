using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameAnnounceTitleItem : MonoBehaviour
{
	public TextMeshProUGUI defaultText;

	public TextMeshProUGUI selectedText;

	private void Start()
	{
		Toggle component = GetComponent<Toggle>();
		if (component != null)
		{
			component.onValueChanged.AddListener(OnValueChanged);
		}
		else if (Debuger.EnableLog)
		{
			Debuger.LogError("toggle is null.  Expect: not null");
		}
	}

	public void SetTitle(string title)
	{
		if (defaultText != null)
		{
			defaultText.SetLocalText(title);
		}
		else if (Debuger.EnableLog)
		{
			Debuger.LogError("defaultText is null.  Expect: not null");
		}
		if (selectedText != null)
		{
			selectedText.SetLocalText(title);
		}
		else if (Debuger.EnableLog)
		{
			Debuger.LogError("selectedText is null.  Expect: not null");
		}
	}

	private void OnValueChanged(bool isOn)
	{
		if (defaultText != null)
		{
			defaultText.gameObject.SetActive(!isOn);
		}
		if (selectedText != null)
		{
			selectedText.gameObject.SetActive(isOn);
		}
	}
}
