using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class MiFaSelectView : Form
{
	public Button btnClose;

	public Button btnSelect;

	public UIItemGrid mifaGrid;

	public UIItemGrid mifaCitiaoGrid;

	public AssisantXinfaItemData itemData;

	protected override void Awake()
	{
		base.Awake();
		btnSelect.onClick.AddListener(OnSelectMifa);
	}

	public void OnShowXinfaSelect(ChooseItemData chooseItemData, NpcEntity npcEntity)
	{
		int num = -1;
		List<UIItemData> list = new List<UIItemData>();
		List<long> learntSpellByType = npcEntity.m_SpellManager.GetLearntSpellByType(SpellType.ST_GONGTI);
		for (int i = 0; i < learntSpellByType.Count; i++)
		{
			SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(learntSpellByType[i]);
			if (spellProtype != null && spellProtype.wordentrygroup != 0)
			{
				AssisantXinfaItemData assisantXinfaItemData = new AssisantXinfaItemData();
				assisantXinfaItemData.xinfaId = learntSpellByType[i];
				assisantXinfaItemData.chooseItemData = chooseItemData;
				if (!chooseItemData.mbXinfaTiHuanInfoActive && chooseItemData.lastJingmaiDetailSelectXinfaId != 0L && learntSpellByType[i] == chooseItemData.lastJingmaiDetailSelectXinfaId)
				{
					num = i;
				}
				list.Add(assisantXinfaItemData);
			}
		}
		mifaGrid.AutoSelect = false;
		mifaGrid.DataProvider = list;
		if (num != -1)
		{
			mifaGrid.SelectItemSlot(num);
		}
	}

	private void OnSelectMifa()
	{
		if (!SafeClose())
		{
			Close();
		}
		if (itemData != null)
		{
			MPEventArgs e = new MPEventArgs(MPETypes.ON_ClickAssisantXinfa);
			long num = ((itemData.xinfaId == itemData.chooseItemData.xinfaId) ? 0 : itemData.xinfaId);
			e.Params.Add(num);
			MPEventManager.Instance.AddNewEvent(e);
		}
	}

	public void SelectXinFa(AssisantXinfaItemData itemData)
	{
		this.itemData = itemData;
		RefreshXinfaDetails();
	}

	public void RefreshXinfaDetails()
	{
		SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(itemData.xinfaId);
		if (spellProtype == null)
		{
			return;
		}
		int num = 0;
		List<UIItemData> list = new List<UIItemData>();
		if (MiJi_graph.allNodeInfoDic.ContainsKey(spellProtype.id))
		{
			foreach (MiJiNodeInfo item2 in MiJi_graph.allNodeInfoDic[spellProtype.id])
			{
				if (item2 != null)
				{
					item2.nodeId = WorldManager.Instance.m_PlayerEntity.m_MiJiMgr.m_graphMgr.GetNodeId(item2.nodeGroupId);
					if (WorldManager.Instance.m_PlayerEntity.m_MiJiMgr.m_graphMgr.IsNodeActive(item2.nodeId))
					{
						num++;
					}
				}
			}
		}
		if (num > 0)
		{
			foreach (WordEntry item3 in WordEntry.GetWordEntryByGroup(spellProtype.wordentrygroup))
			{
				string xjConditionSpecial = item3.xjConditionSpecial;
				if (!Tools.IsStrAvailable(xjConditionSpecial) || num == int.Parse(xjConditionSpecial))
				{
					WordEntry wordEntry = item3;
					WordEntryItem item = new WordEntryItem(wordEntry.id, Random.Range(wordEntry.min, wordEntry.max + 1));
					list.Add(item);
				}
			}
		}
		mifaCitiaoGrid.DataProvider = list;
	}
}
