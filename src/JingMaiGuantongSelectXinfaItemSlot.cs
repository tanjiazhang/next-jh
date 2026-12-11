using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class JingMaiGuantongSelectXinfaItemSlot : UIItemSlot, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public JingMaiGraphView m_JingMaiGraphView;

	public JingMaiRenDuView m_JingMaiRenDuView;

	public JingMaiGuantongXinfaItemData itemData;

	public Image icon;

	public TextMeshProUGUI nameText;

	public GameObject gbHoverIcon;

	public GameObject gbbgzhu;

	public GameObject gbbgfu;

	public TextMeshProUGUI zhenlivalueText;

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (gbHoverIcon != null)
		{
			gbHoverIcon.SetActivate(active: true);
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (gbHoverIcon != null)
		{
			gbHoverIcon.SetActivate(active: false);
		}
	}

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<JingMaiGuantongXinfaItemData>();
		if (itemData == null)
		{
			return;
		}
		SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(itemData.xinfaId);
		if (spellProtype == null)
		{
			return;
		}
		gbHoverIcon.SetActive(value: false);
		icon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, spellProtype.icon);
		nameText.SetLocalText(SpellPrototype.GetNameStr(spellProtype.id));
		if (zhenlivalueText != null)
		{
			zhenlivalueText.gameObject.SetActive(value: false);
			if (m_JingMaiRenDuView != null)
			{
				zhenlivalueText.gameObject.SetActive(value: true);
				int num = ((m_JingMaiRenDuView.curSelectedXinfaIndex == 0) ? spellProtype.equipaddzhenli : ((int)((float)spellProtype.equipaddzhenli * 0.3f)));
				zhenlivalueText.SetLocalText(num.ToString());
			}
		}
		gbbgzhu.SetActive(value: false);
		gbbgfu.SetActive(value: false);
		switch (WorldManager.Instance.m_PlayerEntity.m_GuanTongManager.GetEquipSpell(WorldManager.Instance.m_PlayerEntity.m_GuanTongManager.curEditPlanId).IndexOf(itemData.xinfaId))
		{
		case 0:
			gbbgzhu.SetActive(value: true);
			break;
		default:
			gbbgfu.SetActive(value: true);
			break;
		case -1:
			break;
		}
	}

	public override void OnClickItem()
	{
		base.OnClickItem();
		if (itemData != null && !(m_JingMaiRenDuView == null))
		{
			m_JingMaiRenDuView.SelectedXinfa(itemData.xinfaId);
			m_JingMaiGraphView.yindaoView?.OnNext(7, delegate
			{
				m_JingMaiGraphView.yindaoView?.AddUICanvas(m_JingMaiRenDuView.backBtn.gameObject);
			});
		}
	}

	protected override void OnSelected()
	{
		base.OnSelected();
	}
}
