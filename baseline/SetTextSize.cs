using UnityEngine;
using UnityEngine.UI;

public class SetTextSize : MonoBehaviour
{
	private Text text;

	public layoutdir layoutdir = layoutdir.w;

	private void Start()
	{
		text = GetComponent<Text>();
		SetSize();
	}

	private void Update()
	{
	}

	public void SetSize()
	{
		int fontSize = text.fontSize;
		int length = text.text.Length;
		int num = fontSize * length;
		if (layoutdir == layoutdir.w)
		{
			int num2 = num / (int)GetComponent<RectTransform>().rect.width;
			GetComponent<RectTransform>().sizeDelta = new Vector2(GetComponent<RectTransform>().rect.width, fontSize * num2);
		}
		else
		{
			int num3 = num / (int)GetComponent<RectTransform>().rect.height;
			GetComponent<RectTransform>().sizeDelta = new Vector2(fontSize * num3, GetComponent<RectTransform>().rect.height);
		}
	}
}
