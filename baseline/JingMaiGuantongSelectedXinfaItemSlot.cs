using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class JingMaiGuantongSelectedXinfaItemSlot : UIItemSlot
{
	public JingMaiGraphView m_JingMaiGraphView;

	public JingMaiRenDuView m_JingMaiRenDuView;

	public JingMaiGuantongXinfaItemData itemData;

	public GameObject gbnullpart;

	public GameObject gbhaspart;

	public Image icon;

	public TextMeshProUGUI nameText;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<JingMaiGuantongXinfaItemData>();
		if (itemData != null)
		{
			SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(itemData.xinfaId);
			if (spellProtype == null)
			{
				gbnullpart.SetActive(value: true);
				gbhaspart.SetActive(value: false);
				return;
			}
			gbnullpart.SetActive(value: false);
			gbhaspart.SetActive(value: true);
			icon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, spellProtype.icon);
			nameText.SetLocalText(SpellPrototype.GetNameStr(spellProtype.id));
		}
	}

	protected override void OnSelected()
	{
		base.OnSelected();
	}

	public override void OnClickItem()
	{
		base.OnClickItem();
		if (itemData != null && !(m_JingMaiRenDuView == null))
		{
			m_JingMaiRenDuView.ShowXinfaSelectPanel(itemData.xinfaId, nIndex);
			m_JingMaiGraphView?.yindaoView?.OnNext(6, delegate
			{
				m_JingMaiGraphView?.yindaoView?.AddUICanvas(m_JingMaiRenDuView.xinfaSelectPanel);
			});
		}
	}
}
