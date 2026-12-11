using ModSpace;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class InputStrPanel : Form
{
	[SerializeField]
	private TMP_InputField _TMP_InputField;

	[SerializeField]
	private Button btn_Sure;

	[SerializeField]
	private Button btn_close;

	public UnityAction<string> CallBack;

	[SerializeField]
	private TextMeshProUGUI txt_Title;

	[SerializeField]
	private RectTransform bg;

	private string _title;

	private new void Awake()
	{
		btn_Sure.onClick.AddListener(OnSure);
		btn_close.onClick.AddListener(Close);
	}

	public void OnShow(string title, string text, UnityAction<string> action, bool fromRename = false)
	{
		RectTransform component = _TMP_InputField.GetComponent<RectTransform>();
		if (fromRename)
		{
			bg.SetActivate(active: false);
			component.sizeDelta = new Vector2(750f, 330f);
		}
		else
		{
			bg.SetActivate(active: true);
			component.sizeDelta = new Vector2(1500f, 660f);
		}
		this.SetActivate(active: true);
		CallBack = action;
		_title = title;
		_TMP_InputField.text = text;
		Refresh();
	}

	public void Refresh()
	{
		txt_Title.SetLocalText(_title);
	}

	public void OnSure()
	{
		Close();
		CallBack?.Invoke(_TMP_InputField.text);
	}
}
