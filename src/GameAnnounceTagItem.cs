using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameAnnounceTagItem : MonoBehaviour
{
	public TextMeshProUGUI defaultText;

	public TextMeshProUGUI selectedText;

	public RectTransform redPoint;

	private bool bRedPoint;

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
		if (redPoint != null)
		{
			redPoint.gameObject.SetActive(bRedPoint);
		}
	}

	public void SetTag(string tag, bool bReddPoint)
	{
		bRedPoint = bReddPoint;
		if (defaultText != null)
		{
			defaultText.SetLocalText(tag);
		}
		else if (Debuger.EnableLog)
		{
			Debuger.LogError("defaultText is null.  Expect: not null");
		}
		if (selectedText != null)
		{
			selectedText.SetLocalText(tag);
		}
		else if (Debuger.EnableLog)
		{
			Debuger.LogError("selectedText is null.  Expect: not null");
		}
		if (redPoint != null)
		{
			redPoint.gameObject.SetActive(bRedPoint);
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
