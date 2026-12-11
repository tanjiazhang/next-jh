using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChuZhengNpcSkillItemSlot : UIItemSlot
{
	[SerializeField]
	private Image img_Icon;

	[SerializeField]
	private TextMeshProUGUI txt_Name;

	[SerializeField]
	private TextMeshProUGUI txt_Type;

	private ChuZhengNpcSkillItemData m_Data;

	protected override void OnReset()
	{
		base.OnReset();
		m_Data = GetItemData<ChuZhengNpcSkillItemData>();
		if (m_Data == null)
		{
			_ = base.gameObject.name;
			_ = base.transform.parent.name;
			_ = base.transform.parent.parent.name;
			return;
		}
		SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(m_Data.spellId);
		img_Icon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, spellProtype.icon);
		txt_Name.SetLocalText(SpellPrototype.GetNameStr(spellProtype.id));
		string empty = string.Empty;
		if (spellProtype.spellType == 0)
		{
			string text = LocalStringArray.taoluDes[(TAOLU_TYPE)spellProtype.taoluType];
			empty = LocalString.zhaoshi;
			txt_Type.SetLocalText(text + "·" + empty);
		}
		else
		{
			empty = LocalString.beidong;
			txt_Type.SetLocalText(empty);
		}
	}
}
