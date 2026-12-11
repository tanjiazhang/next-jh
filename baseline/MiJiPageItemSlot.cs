using SweetPotato;
using TMPro;
using UnityEngine;

public class MiJiPageItemSlot : MonoBehaviour
{
	public MiJiBookView bookView;

	public MiJiSpellView m_miJiSpellView;

	public MiJiSpellPassiveView m_miJiSpellPassiveView;

	public GraphNodeView m_graphNodeView;

	public MiJiStealXinfaView m_miJiStealXinfaView;

	public TextMeshProUGUI pageText;

	public void RefreshByPageNum(int pageNum, PageNameType curNodePageNameType = PageNameType.None, PageNameType targerNodeInfoPageNameType = PageNameType.None, bool isFromNpc = false)
	{
		base.gameObject.SetActive(value: true);
		pageText.SetLocalText(pageNum.ToString());
		if (m_miJiSpellView != null)
		{
			m_miJiSpellView.gameObject.SetActive(value: false);
		}
		if (m_miJiSpellPassiveView != null)
		{
			m_miJiSpellPassiveView.gameObject.SetActive(value: false);
		}
		if (m_graphNodeView != null)
		{
			m_graphNodeView.gameObject.SetActive(value: false);
		}
		if (m_miJiStealXinfaView != null)
		{
			m_miJiStealXinfaView.gameObject.SetActive(value: false);
		}
		if (pageNum <= 0 || pageNum > bookView.TotalPageCount)
		{
			return;
		}
		MiJiPage miJiPage = bookView.curPageProList[pageNum - 1];
		if (miJiPage == null)
		{
			return;
		}
		switch ((MiJiPageType)miJiPage.type)
		{
		case MiJiPageType.PT_Spell:
		case MiJiPageType.PT_SpellXinfa:
			if (m_miJiSpellView != null)
			{
				m_miJiSpellView.gameObject.SetActive(value: true);
				m_miJiSpellView.OnOpen(miJiPage, isFromNpc);
			}
			break;
		case MiJiPageType.PT_GraphNodeSpell:
		case MiJiPageType.PT_GraphNodeSpellXinfa:
			if (m_graphNodeView != null)
			{
				MiJiPage miJiPage2 = bookView.curPageProList[pageNum - 2];
				if (miJiPage2 != null)
				{
					m_graphNodeView.gameObject.SetActive(value: true);
					m_graphNodeView.OnOpen(miJiPage2, miJiPage, curNodePageNameType, targerNodeInfoPageNameType, isFromNpc);
				}
			}
			break;
		case MiJiPageType.PT_SpellPassive:
			if (m_miJiSpellPassiveView != null)
			{
				m_miJiSpellPassiveView.gameObject.SetActive(value: true);
				m_miJiSpellPassiveView.OnOpen(miJiPage);
			}
			break;
		case MiJiPageType.PT_XinfaSteal:
			if (m_miJiStealXinfaView != null)
			{
				m_miJiStealXinfaView.gameObject.SetActive(value: true);
				m_miJiStealXinfaView.OnOpen(miJiPage);
			}
			break;
		}
	}
}
