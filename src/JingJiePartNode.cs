using System;
using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class JingJiePartNode : MonoBehaviour, ISelectHandler, IEventSystemHandler
{
	public JingJiePartView m_JingJiePartView;

	public Button m_Btn;

	public Image m_Selected;

	public Image m_Selected1;

	public Image m_Icon;

	public Sprite lockIcon;

	public Image lastIconBg;

	public TextMeshProUGUI m_NameText;

	public Image m_NameBg;

	public Sprite m_ActiveNameBg;

	public Sprite m_UnActiveNameBg;

	public Sprite[] m_SelectedSp;

	[HideInInspector]
	public JingJieNodeInfo m_JingJieNodeInfo;

	public List<Sprite> m_UnActiveSp = new List<Sprite>();

	public Sprite[] activeNameBgs;

	public RectTransform hoverImage;

	private void Awake()
	{
		m_Btn.onClick.AddListener(delegate
		{
			OnClick();
		});
		if (hoverImage != null)
		{
			hoverImage.gameObject.SetActive(value: false);
		}
		PointerInOutComponnet orAddComponent = base.transform.GetOrAddComponent<PointerInOutComponnet>();
		orAddComponent.On_MouseIn = (Action<PointerEventData>)Delegate.Combine(orAddComponent.On_MouseIn, (Action<PointerEventData>)delegate
		{
			if (hoverImage != null)
			{
				hoverImage.gameObject.SetActive(value: true);
			}
		});
		orAddComponent.On_MouseOut = (Action<PointerEventData>)Delegate.Combine(orAddComponent.On_MouseOut, (Action<PointerEventData>)delegate
		{
			if (hoverImage != null)
			{
				hoverImage.gameObject.SetActive(value: false);
			}
		});
	}

	public void SetData(JingJieNodeInfo jingJieNodeInfo)
	{
		m_JingJieNodeInfo = jingJieNodeInfo;
		Reset();
	}

	public void Reset()
	{
		if (m_JingJieNodeInfo != null)
		{
			GetComponent<RectTransform>().anchoredPosition = m_JingJieNodeInfo.pos;
			if (m_JingJiePartView.m_Selected != null && m_JingJiePartView.m_Selected.m_JingJieNodeInfo == m_JingJieNodeInfo)
			{
				m_Selected1.SetActivate(active: true);
			}
			else
			{
				m_Selected1.SetActivate(active: false);
			}
			m_NameText.SetLocalText(JingJie_node.GetNameStr(m_JingJieNodeInfo.nodeId));
			int num = m_JingJieNodeInfo.nodeGroupId % 100;
			if (num < m_JingJiePartView.m_LeftNodeIconSprites.Count)
			{
				m_Icon.sprite = m_JingJiePartView.m_LeftNodeIconSprites[num];
			}
			lastIconBg.gameObject.SetActive(num == 12);
			m_NameBg.sprite = activeNameBgs[num / 2];
			if (m_JingJieNodeInfo.isActive)
			{
				ColorUtility.TryParseHtmlString("#f0f0f0", out var color);
				m_NameText.color = color;
			}
			else
			{
				ColorUtility.TryParseHtmlString("#989898", out var color2);
				m_NameText.color = color2;
				m_Icon.sprite = lockIcon;
			}
		}
	}

	private void OnClick()
	{
		AudioController.PlayBtn("system_jingmaidian");
		m_JingJiePartView?.Select(this);
	}

	public void UnSelect()
	{
		m_Selected1.SetActivate(active: false);
	}

	public void OnSelect()
	{
		m_Selected1.SetActivate(active: true);
	}

	public void OnSelect(BaseEventData eventData)
	{
		if (WorldManager.Instance.IsShouBing())
		{
			OnClick();
		}
	}
}
