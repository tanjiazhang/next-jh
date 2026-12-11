using SweetPotato;
using UnityEngine.UI;

public class XinFaSelectItemslot : UIItemSlot
{
	public Image m_spellIcon;

	public Text m_spellName;

	public JingMaiXinFaData itemData;

	protected override void Awake()
	{
		base.Awake();
	}

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<JingMaiXinFaData>();
		if (itemData != null)
		{
			m_spellName.text = SpellPrototype.GetNameStr(itemData.m_SpellPrototype.id, mbUseQualityColor: true, mbShowSpellJingJie: true);
			m_spellIcon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, itemData.m_SpellPrototype.icon);
		}
	}
}
