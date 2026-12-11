using System;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class LianZhaoCenterNode : MonoBehaviour
{
	public LianZhaoPartView m_LianZhaoPartView;

	public Image m_Bg;

	public Image m_SpellIcon;

	public Button m_Btn;

	public Image m_Choose;

	public Image m_UnActive;

	private Action<LianZhaoCenterNode> m_OnChoose;

	public LianZhaoNodeInfo m_LianZhaoNodeInfo;

	private void Awake()
	{
		m_Btn.onClick.RemoveAllListeners();
		m_Btn.onClick.AddListener(OnClick);
		m_Choose.SetActivate(active: false);
		m_UnActive.SetActivate(active: false);
	}

	public void SetData(LianZhaoNodeInfo lianZhaoNodeInfo)
	{
		m_LianZhaoNodeInfo = lianZhaoNodeInfo;
		LianZhao_node infoById = LianZhao_node.GetInfoById(lianZhaoNodeInfo.nodeId);
		GetComponent<RectTransform>().anchoredPosition = lianZhaoNodeInfo.pos;
		int type = infoById.type;
		if (type < m_LianZhaoPartView.m_BgSprites.Count)
		{
			m_Bg.sprite = m_LianZhaoPartView.m_BgSprites[type];
		}
		if (lianZhaoNodeInfo.isActive)
		{
			m_UnActive.SetActivate(active: false);
			ExUtils.SetUIGray(m_SpellIcon.gameObject, isGrey: false);
		}
		else
		{
			m_UnActive.SetActivate(active: true);
			ExUtils.SetUIGray(m_SpellIcon.gameObject);
		}
		m_SpellIcon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, infoById.icon);
	}

	public void OnSelect()
	{
		int type = LianZhao_node.GetInfoById(m_LianZhaoNodeInfo.nodeId).type;
		m_Bg.sprite = m_LianZhaoPartView.m_BgActiveSprites[type];
	}

	public void OnUnSelect()
	{
		int type = LianZhao_node.GetInfoById(m_LianZhaoNodeInfo.nodeId).type;
		m_Bg.sprite = m_LianZhaoPartView.m_BgSprites[type];
	}

	public void OnClick()
	{
		if (m_OnChoose != null)
		{
			m_OnChoose(this);
			return;
		}
		AudioController.PlayBtn("system_tongyongdj");
		m_LianZhaoPartView.Select(this);
	}

	public void StartChoose(Action<LianZhaoCenterNode> onChoose)
	{
		m_OnChoose = onChoose;
		m_Choose.SetActivate(active: true);
	}

	public void FinishChoose()
	{
		m_OnChoose = null;
		m_Choose.SetActivate(active: false);
		if (m_LianZhaoNodeInfo.isActive)
		{
			m_UnActive.SetActivate(active: false);
			ExUtils.SetUIGray(m_SpellIcon.gameObject, isGrey: false);
		}
		else
		{
			m_UnActive.SetActivate(active: true);
			ExUtils.SetUIGray(m_SpellIcon.gameObject);
		}
	}

	public void SetCantChoose()
	{
		m_UnActive.SetActivate(active: true);
		ExUtils.SetUIGray(m_SpellIcon.gameObject);
	}
}
