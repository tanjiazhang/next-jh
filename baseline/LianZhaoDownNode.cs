using System;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class LianZhaoDownNode : MonoBehaviour
{
	public LianZhaoPartView m_LianZhaoPartView;

	public Image m_Bg;

	public Image m_SpellIcon;

	public Button m_Btn;

	public Sprite m_SelectBg;

	public Sprite m_UnSelectBg;

	private Action<LianZhaoDownNode> m_OnChoose;

	public LianZhaoNodeInfo m_LianZhaoNodeInfo;

	private void Awake()
	{
		m_Btn.onClick.RemoveAllListeners();
		m_Btn.onClick.AddListener(OnClick);
	}

	public void SetData(LianZhaoNodeInfo lianZhaoNodeInfo)
	{
		int num = m_LianZhaoPartView.m_LianZhaoDownNodes.IndexOf(this);
		if (num < m_LianZhaoPartView.m_LianZhaoDownNodes.Count)
		{
			m_Bg.sprite = m_LianZhaoPartView.m_BgSprites[num];
		}
		if (lianZhaoNodeInfo == null)
		{
			m_Bg.sprite = m_UnSelectBg;
			m_SpellIcon.sprite = null;
			m_SpellIcon.SetActivate(active: false);
			m_LianZhaoNodeInfo = null;
		}
		else
		{
			m_SpellIcon.SetActivate(active: true);
			m_LianZhaoNodeInfo = lianZhaoNodeInfo;
			LianZhao_node infoById = LianZhao_node.GetInfoById(lianZhaoNodeInfo.nodeId);
			m_SpellIcon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, infoById.icon);
		}
	}

	public void OnSelect()
	{
		m_Bg.sprite = m_SelectBg;
		if (m_LianZhaoNodeInfo != null)
		{
			int num = m_LianZhaoPartView.m_LianZhaoDownNodes.IndexOf(this);
			if (num < m_LianZhaoPartView.m_LianZhaoDownNodes.Count)
			{
				m_Bg.sprite = m_LianZhaoPartView.m_BgActiveSprites[num];
			}
		}
	}

	public void OnUnSelect()
	{
		m_Bg.sprite = m_UnSelectBg;
		if (m_LianZhaoNodeInfo != null)
		{
			int num = m_LianZhaoPartView.m_LianZhaoDownNodes.IndexOf(this);
			if (num < m_LianZhaoPartView.m_LianZhaoDownNodes.Count)
			{
				m_Bg.sprite = m_LianZhaoPartView.m_BgSprites[num];
			}
		}
	}

	public void OnClick()
	{
		AudioController.PlayBtn("system_tongyongdj");
		m_LianZhaoPartView.StartChooseSelect(this);
	}
}
