using TMPro;
using UnityEngine.UI;

namespace SweetPotato.JingMai;

public class JingMaiYunGongSelectItemSlot : UIItemSlot
{
	public Button btn;

	public Image img_Select;

	public Image img_Icon;

	public TextMeshProUGUI txt_Name;

	private JingMaiYunGongSelectItemData m_Data;

	private bool m_IsMain;

	private JingMaiYunGongPanel m_BasePanel;

	private new void Awake()
	{
		base.Awake();
		img_Icon.SetActivate(active: false);
		img_Select.SetActivate(active: false);
		btn.onClick.AddListener(OnClickItem);
	}

	protected override void OnReset()
	{
		base.OnReset();
		if (m_BasePanel == null)
		{
			m_BasePanel = GetComponentInParent<JingMaiYunGongPanel>();
			m_IsMain = base.transform.GetSiblingIndex() == 0;
		}
		img_Select.SetActivate(base.transform.GetSiblingIndex() == m_BasePanel.XinFaClickIndex);
		JingMaiYunGongSelectItemData itemData = GetItemData<JingMaiYunGongSelectItemData>();
		if (m_Data == null || m_Data.xinFaId != itemData.xinFaId)
		{
			m_Data = itemData;
			img_Icon.SetActivate(m_Data.xinFaId != 0);
			if (m_Data.xinFaId == 0L)
			{
				txt_Name.SetLocalText(m_IsMain ? LocalString.mainxinfa : LocalString.minorxinfa);
				return;
			}
			SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(m_Data.xinFaId);
			txt_Name.SetLocalText(SpellPrototype.GetNameStr(spellProtype.id));
			img_Icon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, spellProtype.icon);
		}
	}

	public override void OnClickItem()
	{
		base.OnClickItem();
		m_BasePanel.OnYunGongXinFaSelect(base.transform.GetSiblingIndex(), m_Data.xinFaId);
	}
}
