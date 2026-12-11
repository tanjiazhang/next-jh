using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine.UI;

public class SynthesisItemSlot : UIItemSlot
{
	public SynthesisItemType spellItemData;

	public TextMeshProUGUI nameTextUnSelected;

	public TextMeshProUGUI nameTextSelected;

	public Image icon;

	public Image iconXiu;

	public UIItemGrid gridSubType;

	public SpellEditView m_SpellEditView;

	public bool mbexpand;

	private List<long> subSpellIdList = new List<long>();

	protected override void OnReset()
	{
		base.OnReset();
		List<UIItemData> list = new List<UIItemData>();
		spellItemData = GetItemData<SynthesisItemType>();
		if (spellItemData == null)
		{
			return;
		}
		subSpellIdList.Clear();
		gridSubType.AutoSelect = false;
		string text = spellItemData.type switch
		{
			15 => LocalString.dijie, 
			16 => LocalString.tianjie, 
			_ => LocalString.renjie, 
		};
		nameTextUnSelected.SetLocalText(text);
		nameTextSelected.SetLocalText(text);
		foreach (KeyValuePair<long, SpellSynthesis> datum in SpellSynthesis.GetData())
		{
			ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(datum.Value.itemId);
			if (itemPrototype != null && AnswerViewNew.IsMatchMultCondition(datum.Value.showCondition, null))
			{
				if (spellItemData.type == 14 && itemPrototype.quality <= 14)
				{
					list.Add(itemPrototype);
				}
				else if (itemPrototype.quality == spellItemData.type)
				{
					list.Add(itemPrototype);
				}
			}
		}
		list.Sort(delegate(UIItemData a, UIItemData b)
		{
			string nameStr = ItemPrototype.GetNameStr(a as ItemPrototype, mbUseQuaColor: false);
			string nameStr2 = ItemPrototype.GetNameStr(b as ItemPrototype, mbUseQuaColor: false);
			return (nameStr.Length >= nameStr2.Length) ? 1 : (-1);
		});
		for (int num = 0; num < list.Count; num++)
		{
			ItemPrototype itemPrototype2 = list[num] as ItemPrototype;
			subSpellIdList.Add(itemPrototype2.itemId);
		}
		gridSubType.DataProvider = list;
		gridSubType.transform.gameObject.SetActive(value: false);
	}

	public void RefreshSubSlots()
	{
	}

	protected override void OnSelected()
	{
		if (spellItemData == null)
		{
			return;
		}
		AudioController.PlayBtn("system_wuxuemiji");
		base.OnSelected();
		if (m_SpellEditView.canWuToggle.isOn)
		{
			_ = mItemGrid.LastSelectItem as SynthesisItemSlot != this;
		}
		int num = ((spellItemData != null) ? spellItemData.type : 0);
		if (m_SpellEditView.canWuToggle.isOn && num == m_SpellEditView.curSelectedConfigId)
		{
			if (!mbexpand)
			{
				if (subSpellIdList.Count > 0)
				{
					m_SpellEditView.ShowSubtype2(num, mbShow: true);
				}
			}
			else
			{
				m_SpellEditView.ShowSubtype2(num, mbShow: false);
			}
		}
		else
		{
			m_SpellEditView.ShowSubtype2(m_SpellEditView.curSelectedConfigId, mbShow: false);
			if (subSpellIdList.Count > 0)
			{
				m_SpellEditView.ShowSubtype2(num, mbShow: true);
			}
		}
	}
}
