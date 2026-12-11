using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ModSpace;

public class DataPanel : Form
{
	[SerializeField]
	private SetDataInfoPrefab _DataInfo;

	[SerializeField]
	private Button btn_close;

	[SerializeField]
	private TMP_InputField _InputField;

	public PropertyDescription _Data;

	private Action<UIItemData> callback;

	private string title = "";

	private bool isIcon;

	protected override void Awake()
	{
		base.Awake();
		btn_close.onClick.AddListener(Close);
		_InputField.onEndEdit.AddListener(onEndEdit);
	}

	private void onEndEdit(string arg0)
	{
		_DataInfo.OnInit(title, _Data, isIcon, arg0);
	}

	public void OnInit(PropertyDescription _data, string title = "", bool isIcon = false)
	{
		_Data = _data;
		this.title = title;
		this.isIcon = isIcon;
		_InputField.SetTextWithoutNotify("");
		_DataInfo.OnInit(title, _Data, isIcon);
		callback = null;
	}

	public void SetCallback(Action<UIItemData> callback = null)
	{
		this.callback = callback;
	}

	public void CloseCallback(UIItemData data)
	{
		Close();
		callback?.Invoke(data);
	}
}
