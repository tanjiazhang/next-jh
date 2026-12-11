using TMPro;
using UnityEngine.UI;

namespace SweetPotato.JingMai;

public class JingMaiXinFaSelectView : UIItemSlotHolder
{
	private JingMaiXinFaSelectModel m_Data;

	private JingMaiXinFaSelectPanel m_BasePanel;

	private JingMaiYunGongPanel m_YunGongPanel;

	private Button btn;

	private Image img_Icon;

	private Image img_Select;

	private Image img_TypeIcon;

	private TextMeshProUGUI txt_ZhenLi;

	private TextMeshProUGUI txt_Name;

	public override void CollectViews()
	{
		base.CollectViews();
		m_BasePanel = views.GetComponentInParent<JingMaiXinFaSelectPanel>();
		m_YunGongPanel = views.GetComponentInParent<JingMaiYunGongPanel>();
		btn = views.FindChildCustom("Btn").GetComponent<Button>();
		img_Icon = views.FindChildCustom("Icon").GetComponent<Image>();
		img_Select = views.FindChildCustom("Select").GetComponent<Image>();
		img_TypeIcon = views.FindChildCustom("TypeIcon").GetComponent<Image>();
		txt_ZhenLi = views.FindChildCustom("Txt_ZhenLi").GetComponent<TextMeshProUGUI>();
		txt_Name = views.FindChildCustom("Txt_Name").GetComponent<TextMeshProUGUI>();
		btn.onClick.AddListener(OnClickItem);
	}

	public override void UpdateFromModel(UIItemData model)
	{
		base.UpdateFromModel(model);
		m_Data = model as JingMaiXinFaSelectModel;
		SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(m_Data.xinFaId);
		img_Icon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, spellProtype.icon);
		img_Select.SetActivate(active: false);
		img_TypeIcon.SetActivate(active: false);
		if (m_YunGongPanel.IsYunGongXinFa(m_Data.xinFaId))
		{
			img_Select.SetActivate(active: true);
			img_TypeIcon.SetActivate(active: true);
			if (m_YunGongPanel.IsZhuXinFa(m_Data.xinFaId))
			{
				img_TypeIcon.sprite = m_BasePanel.sp_XinFaType[1];
			}
			else
			{
				img_TypeIcon.sprite = m_BasePanel.sp_XinFaType[0];
			}
		}
		int num = ((m_YunGongPanel.XinFaClickIndex == 0) ? spellProtype.equipaddzhenli : ((int)((float)spellProtype.equipaddzhenli * 0.3f)));
		txt_ZhenLi.SetLocalText(num.ToString());
		txt_Name.SetLocalText(SpellPrototype.GetNameStr(spellProtype.id));
	}

	public override void OnClickItem()
	{
		base.OnClickItem();
		m_YunGongPanel.OnXinFaSelect(m_Data.xinFaId);
	}
}
