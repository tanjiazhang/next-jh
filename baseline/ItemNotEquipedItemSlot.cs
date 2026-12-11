using System.Collections.Generic;
using SweetPotato;
using UnityEngine.UI;

public class ItemNotEquipedItemSlot : UIItemSlot
{
	public Text txtName;

	public Image icon;

	public Text[] textAttr;

	public Item m_item;

	public Text txtSpellName;

	public Text txtTip;

	public bool canEquiped = true;

	public CharacterView m_characterView;

	public Button btnEquip;

	protected override void OnReset()
	{
		canEquiped = true;
		base.OnReset();
		m_item = GetItemData<Item>();
	}

	public void OnClickEquipButton()
	{
		if (m_item != null && m_characterView != null)
		{
			m_characterView.UnEquipChangeSelect(this);
		}
	}

	public static string GetSpellEffectDesc(int guid, int spellId)
	{
		if (!(WorldManager.Instance.GetEntity(guid) is NpcEntity))
		{
			return null;
		}
		List<int> sM_EffectIdList = Tools.GetSM_EffectIdList(guid, spellId, mbIncoudZero: true);
		for (int i = 0; i < sM_EffectIdList.Count; i++)
		{
			_ = sM_EffectIdList[i];
		}
		return null;
	}
}
