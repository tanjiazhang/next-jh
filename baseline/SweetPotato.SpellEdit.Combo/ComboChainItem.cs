using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SweetPotato.SpellEdit.Combo;

public class ComboChainItem : MonoBehaviour
{
	public UIItemGrid grid_Item;

	private List<long> m_SpellList = new List<long>();

	private CustomSkillComboPanel m_BasePanel;

	public int Index => base.transform.GetSiblingIndex();

	public void InitItem(List<long> spellList, TAOLU_TYPE taoLu)
	{
		m_SpellList.Clear();
		if (m_BasePanel == null)
		{
			m_BasePanel = GetComponentInParent<CustomSkillComboPanel>();
		}
		List<UIItemData> list = new List<UIItemData>();
		SpellItemDataNew spellItemDataNew = new SpellItemDataNew();
		for (int i = 0; i < 5; i++)
		{
			spellItemDataNew = new SpellItemDataNew();
			spellItemDataNew.taoluType = taoLu;
			spellItemDataNew.spellType = SpellType.ST_ZHAOSHI;
			if (i < spellList.Count)
			{
				spellItemDataNew.spellId = spellList[i];
			}
			else
			{
				spellItemDataNew.spellId = 0L;
			}
			spellItemDataNew.guid = m_BasePanel.m_Entity.guid;
			list.Add(spellItemDataNew);
			m_SpellList.Add(spellItemDataNew.spellId);
		}
		grid_Item.DataProvider = list;
	}

	private void RefreshGrid()
	{
		new SpellItemDataNew();
		for (int i = 0; i < m_SpellList.Count; i++)
		{
			(grid_Item.DataProvider[i] as SpellItemDataNew).spellId = m_SpellList[i];
		}
		grid_Item.RefreshSlots(grid_Item.DataProvider.Count);
	}

	public bool EquipSpell(int index, long spellId, bool isEquip = true)
	{
		List<long> list = new List<long>();
		if (!isEquip)
		{
			for (int i = index; i < 5 && m_SpellList[i] != 0L; i++)
			{
				if (m_BasePanel.m_Entity.m_SpellManager.GetSpellCDLeft(m_SpellList[i]) > 0f)
				{
					CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.cantunequipincd);
					return false;
				}
			}
			if (index == 0)
			{
				list.Add(-1L);
				m_BasePanel.EquipSpell(Index, list);
			}
			else
			{
				for (int j = 0; j < index; j++)
				{
					list.Add(m_SpellList[j]);
				}
				m_BasePanel.EquipSpell(Index, list);
				for (int k = index; k < m_SpellList.Count; k++)
				{
					m_SpellList[k] = 0L;
				}
				RefreshGrid();
			}
			return true;
		}
		if (index > 0 && m_SpellList[index - 1] == 0L)
		{
			return false;
		}
		list.AddRange(m_SpellList);
		list[index] = spellId;
		while (list.Last() == 0L)
		{
			list.RemoveAt(list.Count - 1);
		}
		bool num = m_BasePanel.EquipSpell(Index, list);
		if (num)
		{
			m_SpellList[index] = spellId;
		}
		return num;
	}

	public void OnEquipFinish()
	{
		grid_Item.RefreshSlots(grid_Item.DataProvider.Count);
	}
}
