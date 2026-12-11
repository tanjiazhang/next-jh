using System;
using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MiJiItemSlot : UIItemSlot, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public Item itemData;

	public MiJiSpellItemData spellItemData;

	public Image img_BG;

	public TextMeshProUGUI txt_Name;

	public UIItemGrid gridSubType;

	public SpellEditView m_SpellEditView;

	public bool mbexpand;

	private List<long> subSpellIdList = new List<long>();

	private void OnEnable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.onMPEvent, new MPEventManager.OnEventHandler(MPEventHandler));
	}

	private void OnDisable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(MPEventHandler));
	}

	private bool MPEventHandler(MPEventArgs args)
	{
		if (args.Type == MPETypes.SpellClick)
		{
			SpellItemSlotNew spellItemSlotNew = args.Params[0] as SpellItemSlotNew;
			foreach (UIItemSlot itemSlot in gridSubType.GetItemSlots())
			{
				if (itemSlot is MiJiSpellItemSlot miJiSpellItemSlot)
				{
					miJiSpellItemSlot.SetSpellItemSlotNew(spellItemSlotNew);
				}
			}
		}
		else
		{
			_ = args.Type;
			_ = 165;
		}
		return true;
	}

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<Item>();
		if (itemData != null)
		{
			RefreshSubGrid();
			gridSubType.transform.gameObject.SetActive(value: false);
		}
	}

	private void RefreshSubGrid()
	{
		List<UIItemData> list = new List<UIItemData>();
		subSpellIdList.Clear();
		gridSubType.AutoSelect = false;
		txt_Name.SetLocalText(ItemPrototype.GetNameStr(itemData.GetItemPro(), mbUseQuaColor: false));
		if (itemData.GetItemPro().itemId == 34988)
		{
			List<UIItemData> list2 = LearnViewNew.Instance.npcEntity.m_SpellManager.GetNpcFightSpellByType(SpellType.ST_GONGTI);
			if (LearnViewNew.Instance.npcEntity.IsRandomNpc() || LearnViewNew.Instance.npcEntity.IsNotRandomNpcRandomSpellAndNoNpcFight())
			{
				list2 = LearnViewNew.Instance.npcEntity.m_SpellManager.GetNoFightNpcSpellByType(SpellType.ST_GONGTI);
			}
			if (list2.Count > 0)
			{
				List<long> list3 = NpcFight.GetNpcSpell(LearnViewNew.Instance.npcEntity.m_NpcFight, SpellType.ST_GONGTI);
				if (LearnViewNew.Instance.npcEntity.IsRandomNpc() || LearnViewNew.Instance.npcEntity.IsNotRandomNpcRandomSpellAndNoNpcFight())
				{
					list3 = LearnViewNew.Instance.npcEntity.m_SpellManager.GetNoFightNpcSpellId(SpellType.ST_GONGTI);
				}
				txt_Name.SetLocalText(ItemPrototype.GetNameStr(list3[0], mbUseQuaColor: false));
				MiJiSpellItemData miJiSpellItemData = list2[0] as MiJiSpellItemData;
				SpellPrototype.GetSpellProtype(miJiSpellItemData.spellId);
				miJiSpellItemData.item = itemData;
				miJiSpellItemData.curMiJiPage = null;
				subSpellIdList.Add(miJiSpellItemData.spellId);
				list.Add(miJiSpellItemData);
			}
		}
		else
		{
			if (LearnViewNew.Instance.isShowNpc && (m_SpellEditView.stealMiJiToggle.isOn || m_SpellEditView.skillMiJiToggle.isOn))
			{
				NpcEntity npcEntity = LearnViewNew.Instance.npcEntity;
				List<UIItemData> list4 = new List<UIItemData>();
				if (m_SpellEditView.skillMiJiToggle.isOn)
				{
					list4 = npcEntity.m_SpellManager.GetNpcFightSpellByType(SpellType.ST_ZHAOSHI);
					if (npcEntity.IsRandomNpc() || npcEntity.IsNotRandomNpcRandomSpellAndNoNpcFight())
					{
						list4 = npcEntity.m_SpellManager.GetNoFightNpcSpellByType(SpellType.ST_ZHAOSHI);
					}
				}
				else if (m_SpellEditView.stealMiJiToggle.isOn)
				{
					list4 = LearnViewNew.Instance.npcEntity.m_SpellManager.GetNpcFightSpellByType(SpellType.ST_AOYI);
					if (npcEntity.IsRandomNpc() || npcEntity.IsNotRandomNpcRandomSpellAndNoNpcFight())
					{
						list4 = npcEntity.m_SpellManager.GetNoFightNpcSpellByType(SpellType.ST_AOYI);
					}
				}
				if (list4.Count > 0)
				{
					foreach (UIItemData item in list4)
					{
						MiJiSpellItemData miJiSpellItemData2 = item as MiJiSpellItemData;
						SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(miJiSpellItemData2.spellId);
						if (int.TryParse(itemData.GetItemPro().miscvalue2, out var result) && (spellProtype.taoluType == 4 || result == spellProtype.taoluType))
						{
							miJiSpellItemData2.item = itemData;
							miJiSpellItemData2.curMiJiPage = null;
							subSpellIdList.Add(miJiSpellItemData2.spellId);
							list.Add(miJiSpellItemData2);
						}
					}
				}
			}
			List<MiJiPage> pageListByGroupId = MiJiPage.GetPageListByGroupId(itemData.GetItemPro().GetMijiGroupId());
			NpcEntity npcEntity2 = ((LearnViewNew.Instance != null && LearnViewNew.Instance.isShowNpc) ? LearnViewNew.Instance.npcEntity : WorldManager.Instance.m_PlayerEntity);
			foreach (MiJiPage item2 in pageListByGroupId)
			{
				switch ((MiJiPageType)item2.type)
				{
				case MiJiPageType.PT_Spell:
				case MiJiPageType.PT_SpellXinfa:
				case MiJiPageType.PT_SpellPassive:
				case MiJiPageType.PT_XinfaSteal:
				{
					SpellPrototype spellProtype2 = SpellPrototype.GetSpellProtype(item2.misvalue);
					if (spellProtype2 == null)
					{
						break;
					}
					if (IsStealPart())
					{
						int result2 = 0;
						if (int.TryParse(itemData.GetItemPro().miscvalue2, out result2) && (spellProtype2.taoluType == 4 || result2 == spellProtype2.taoluType) && npcEntity2.m_SpellManager.IsLearntSpell(item2.misvalue))
						{
							MiJiSpellItemData miJiSpellItemData3 = new MiJiSpellItemData();
							miJiSpellItemData3.item = itemData;
							miJiSpellItemData3.spellId = item2.misvalue;
							miJiSpellItemData3.npcid = npcEntity2.guid;
							miJiSpellItemData3.curMiJiPage = item2;
							subSpellIdList.Add(item2.misvalue);
							list.Add(miJiSpellItemData3);
						}
					}
					else
					{
						MiJiSpellItemData miJiSpellItemData4 = new MiJiSpellItemData();
						miJiSpellItemData4.item = itemData;
						miJiSpellItemData4.spellId = item2.misvalue;
						miJiSpellItemData4.curMiJiPage = item2;
						miJiSpellItemData4.npcid = npcEntity2.guid;
						subSpellIdList.Add(item2.misvalue);
						list.Add(miJiSpellItemData4);
					}
					break;
				}
				}
			}
		}
		gridSubType.DataProvider = list;
	}

	public void RefreshSubSlots()
	{
		foreach (UIItemSlot itemSlot in gridSubType.GetItemSlots())
		{
			MiJiSpellItemSlot miJiSpellItemSlot = itemSlot as MiJiSpellItemSlot;
			if (!(miJiSpellItemSlot == null))
			{
				miJiSpellItemSlot.Refresh();
			}
		}
	}

	protected override void OnSelected()
	{
		if (itemData == null && spellItemData == null)
		{
			return;
		}
		img_BG.SetActivate(active: false);
		ColorUtility.TryParseHtmlString("#F0F0F0", out var color);
		txt_Name.color = color;
		AudioController.PlayBtn("system_wuxuemiji");
		base.OnSelected();
		if (m_SpellEditView.IsComboPanel)
		{
			if (m_SpellEditView.panel_Combo.CurMiJiSpellItem == this)
			{
				if (!mbexpand)
				{
					if (subSpellIdList.Count > 0)
					{
						m_SpellEditView.panel_Combo.OnMiJiItemSelect(this, isShow: true);
					}
				}
				else
				{
					m_SpellEditView.panel_Combo.OnMiJiItemSelect(this, isShow: false);
					mSelectSprite.SetActivate(active: false);
					img_BG.SetActivate(active: true);
				}
			}
			else
			{
				m_SpellEditView.panel_Combo.OnMiJiItemSelect(m_SpellEditView.panel_Combo.CurMiJiSpellItem, isShow: false);
				if (subSpellIdList.Count > 0)
				{
					m_SpellEditView.panel_Combo.OnMiJiItemSelect(this, isShow: true);
				}
			}
			return;
		}
		if (m_SpellEditView.normalMiJiToggle.isOn)
		{
			_ = mItemGrid.LastSelectItem as MiJiItemSlot != this;
		}
		long num = ((itemData != null) ? itemData.GetItemPro().itemId : spellItemData.spellId);
		if ((m_SpellEditView.normalMiJiToggle.isOn && num == m_SpellEditView.curSelectedMiJiId) || (m_SpellEditView.stealMiJiToggle.isOn && num == m_SpellEditView.curSelectedMiJiIdSteal) || (m_SpellEditView.skillMiJiToggle.isOn && num == m_SpellEditView.curSelectedMiJiIdSkill))
		{
			if (!mbexpand)
			{
				if (subSpellIdList.Count > 0)
				{
					m_SpellEditView.ShowSubtype(num, mbShow: true);
				}
			}
			else
			{
				m_SpellEditView.ShowSubtype(num, mbShow: false);
				mSelectSprite.SetActivate(active: false);
				img_BG.SetActivate(active: true);
			}
		}
		else
		{
			if (m_SpellEditView.normalMiJiToggle.isOn)
			{
				m_SpellEditView.ShowSubtype(m_SpellEditView.curSelectedMiJiId, mbShow: false);
			}
			else if (m_SpellEditView.stealMiJiToggle.isOn)
			{
				m_SpellEditView.ShowSubtype(m_SpellEditView.curSelectedMiJiIdSteal, mbShow: false);
			}
			else
			{
				m_SpellEditView.ShowSubtype(m_SpellEditView.curSelectedMiJiIdSkill, mbShow: false);
			}
			if (subSpellIdList.Count > 0)
			{
				m_SpellEditView.ShowSubtype(num, mbShow: true);
			}
		}
		MiJiBookView miJiBookView = FormManager.Instance.GetForm(FormType.FORM_TYPE_MIJIBOOK) as MiJiBookView;
		if (miJiBookView != null)
		{
			miJiBookView.OnClickClose();
		}
	}

	protected override void OnDeselected()
	{
		if (itemData != null || spellItemData != null)
		{
			base.OnDeselected();
			img_BG.SetActivate(active: true);
			ColorUtility.TryParseHtmlString("#CECDCB", out var color);
			txt_Name.color = color;
		}
	}

	public void RefreshEquipState()
	{
		MiJiSpellItemSlot miJiSpellItemSlot = null;
		foreach (UIItemSlot itemSlot in gridSubType.GetItemSlots())
		{
			miJiSpellItemSlot = itemSlot as MiJiSpellItemSlot;
			if (!(miJiSpellItemSlot == null))
			{
				miJiSpellItemSlot.RefreshEquipState();
			}
		}
	}

	public void RefreshSpellLevel()
	{
		MiJiSpellItemSlot miJiSpellItemSlot = null;
		foreach (UIItemSlot itemSlot in gridSubType.GetItemSlots())
		{
			miJiSpellItemSlot = itemSlot as MiJiSpellItemSlot;
			if (!(miJiSpellItemSlot == null))
			{
				miJiSpellItemSlot.RefreshSpellLevel();
			}
		}
	}

	private bool IsStealPart()
	{
		int num = int.Parse(itemData.GetItemPro().miscvalue1);
		if (num != 999)
		{
			return num == 998;
		}
		return true;
	}

	public void OnClickOpen()
	{
		if (itemData == null || itemData.GetItemPro() == null)
		{
			return;
		}
		MiJiBookView miJiBookView = MainUILayer.Instance.PushForm("MiJiBookView") as MiJiBookView;
		if (!IsStealPart())
		{
			miJiBookView.ShowBook(itemData.GetItemPro().GetMijiGroupId());
			return;
		}
		List<MiJiPage> list = new List<MiJiPage>();
		foreach (UIItemData item in gridSubType.DataProvider)
		{
			if (item is MiJiSpellItemData miJiSpellItemData)
			{
				list.Add(miJiSpellItemData.curMiJiPage);
			}
		}
		miJiBookView.ShowStealBook(list);
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		img_BG.sprite = m_SpellEditView.sp_MiJiItem[1];
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		img_BG.sprite = m_SpellEditView.sp_MiJiItem[0];
	}
}
