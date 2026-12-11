using System;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AcceptWTXSTip : MonoBehaviour
{
	public TextMeshProUGUI tiptext;

	public Button m_ConfirmBtn;

	public Button m_CancleBtn;

	public Vector2 originpos;

	private Vector2 m_ConfirmBtnOriginPos;

	private Vector2 m_CancleBtnOriginPos;

	private void Awake()
	{
		originpos = GetComponent<RectTransform>().anchoredPosition;
		m_ConfirmBtnOriginPos = m_ConfirmBtn.GetComponent<RectTransform>().anchoredPosition;
		m_CancleBtnOriginPos = m_CancleBtn.GetComponent<RectTransform>().anchoredPosition;
	}

	public void ShowTip(string msg, Action confirm = null, Action cancle = null, bool onlyConfirmBtn = false)
	{
		base.gameObject.SetActivate(active: true);
		tiptext.SetLocalText(msg);
		m_ConfirmBtn.onClick.RemoveAllListeners();
		m_ConfirmBtn.onClick.AddListener(delegate
		{
			confirm?.Invoke();
			Close();
		});
		m_CancleBtn.onClick.RemoveAllListeners();
		m_CancleBtn.onClick.AddListener(delegate
		{
			cancle?.Invoke();
			Close();
		});
		m_CancleBtn.SetActivate(!onlyConfirmBtn);
		if (onlyConfirmBtn)
		{
			m_ConfirmBtn.GetComponent<RectTransform>().anchoredPosition = (m_ConfirmBtnOriginPos + m_CancleBtnOriginPos) / 2f;
		}
		else
		{
			m_ConfirmBtn.GetComponent<RectTransform>().anchoredPosition = m_ConfirmBtnOriginPos;
		}
	}

	public void SetAnchoredPos(Vector2 pos)
	{
		GetComponent<RectTransform>().anchoredPosition = pos;
	}

	public void Close()
	{
		base.gameObject.SetActivate(active: false);
		GetComponent<RectTransform>().anchoredPosition = originpos;
	}
}
