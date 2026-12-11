using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ModSpace;

public class MessageBox : Form
{
	[SerializeField]
	private TextMeshProUGUI txt_Desc;

	public Button btn_Sure;

	public TextMeshProUGUI txt_sure;

	public Button btn_Cancle;

	public TextMeshProUGUI txt_cancle;

	private UnityAction SureAction;

	private UnityAction CancelAction;

	private string m_Desc;

	private new void Awake()
	{
		btn_Sure.onClick.AddListener(OnSureClick);
		btn_Cancle.onClick.AddListener(OnCancelClick);
	}

	public void OpenBox(string desc, UnityAction sureAction, UnityAction cancelAction = null, string sureText = "", string cancelText = "")
	{
		sureText = (string.IsNullOrEmpty(sureText) ? LocalString.ok : sureText);
		cancelText = (string.IsNullOrEmpty(cancelText) ? LocalString.cancel : cancelText);
		this.SetActivate(active: true);
		SureAction = sureAction;
		CancelAction = cancelAction;
		m_Desc = desc;
		txt_sure.SetLocalText(sureText);
		txt_cancle.SetLocalText(cancelText);
		Refresh();
	}

	public void Refresh()
	{
		txt_Desc.SetLocalText(m_Desc);
	}

	public void OnSureClick()
	{
		SureAction?.Invoke();
		OnHide();
	}

	public void OnCancelClick()
	{
		CancelAction?.Invoke();
		OnHide();
	}

	public void OnHide()
	{
		this.SetActivate(active: false);
	}
}
