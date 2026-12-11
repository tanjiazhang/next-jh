using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class QingGongSkillItem : MonoBehaviour, ISelectHandler, IEventSystemHandler, IDeselectHandler
{
	public QingGongPartView m_QingGongPartView;

	public Image m_CenterBg;

	public Button m_Btn;

	public Image m_Selected;

	public Image m_ShuMingBg;

	public TextMeshProUGUI m_ShuMingText;

	public Image m_jihuobg;

	public Image m_weikaifang;

	public Sprite[] m_ShuLianIconPrefabs;

	public Sprite[] m_ShuMingBgSp;

	public Sprite[] m_BgSp;

	[HideInInspector]
	public QingGongNodeInfo m_QingGongNodeInfo;

	private void Awake()
	{
		m_Btn.onClick.RemoveAllListeners();
		m_Btn.onClick.AddListener(delegate
		{
			OnClick();
		});
	}

	public void SetData(QingGongNodeInfo qingGongNodeInfo)
	{
		m_QingGongNodeInfo = qingGongNodeInfo;
		Reset();
	}

	public void Reset()
	{
		if (m_QingGongNodeInfo != null)
		{
			GetComponent<RectTransform>().anchoredPosition = m_QingGongNodeInfo.pos;
			m_Selected.SetActivate(m_QingGongPartView.m_Selected == this);
			m_ShuMingText.SetLocalText(QingGong_node.GetNameStr(m_QingGongNodeInfo.nodeId));
			ColorUtility.TryParseHtmlString("#F5F0E0", out var color);
			m_ShuMingText.color = color;
			QingGong_node infoById = QingGong_node.GetInfoById(m_QingGongNodeInfo.nodeId);
			if (infoById != null && infoById.weijihuo == 1)
			{
				m_ShuMingBg.SetActivate(active: false);
				m_jihuobg.SetActivate(active: true);
				m_jihuobg.sprite = m_BgSp[1];
				m_weikaifang.SetActivate(active: true);
				ColorUtility.TryParseHtmlString("#424242", out color);
				m_ShuMingText.color = color;
			}
			else if (m_QingGongNodeInfo.isActive)
			{
				m_ShuMingBg.SetActivate(active: true);
				m_ShuMingBg.sprite = m_ShuMingBgSp[0];
				m_jihuobg.sprite = m_BgSp[0];
				m_jihuobg.SetActivate(active: true);
				m_weikaifang.SetActivate(active: false);
				ColorUtility.TryParseHtmlString("#141313", out color);
				m_ShuMingText.color = color;
			}
			else
			{
				m_ShuMingBg.SetActivate(active: true);
				m_ShuMingBg.sprite = m_ShuMingBgSp[1];
				m_jihuobg.sprite = m_BgSp[1];
				m_jihuobg.SetActivate(active: true);
				m_weikaifang.SetActivate(active: false);
				ColorUtility.TryParseHtmlString("#939393", out color);
				m_ShuMingText.color = color;
			}
			List<int> list = new List<int> { 29, 34, 33, 32 };
			if (infoById != null && list.Contains(infoById.type))
			{
				m_CenterBg.SetActivate(active: true);
			}
			else
			{
				m_CenterBg.SetActivate(active: false);
			}
		}
	}

	private void OnClick()
	{
		QingGong_node infoById = QingGong_node.GetInfoById(m_QingGongNodeInfo.nodeId);
		if (infoById == null || infoById.weijihuo != 1)
		{
			AudioController.PlayBtn("system_renwudian");
			m_QingGongPartView?.Select(this);
		}
	}

	public void OnDeselect(BaseEventData eventData)
	{
		m_Selected.SetActivate(active: false);
	}

	public void OnSelect(BaseEventData eventData)
	{
		m_Selected.SetActivate(active: true);
	}
}
