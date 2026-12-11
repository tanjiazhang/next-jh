using System;
using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using SweetPotato.SpellEdit.Combo;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SpellItemSlotNew : UIItemSlot, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public SpellItemDataNew itemData;

	public Image img_Hover;

	public Image icon;

	public Image pianxiangIcon;

	public TextMeshProUGUI spellName;

	public TextMeshProUGUI keyName;

	public bool mbHover;

	public long npcid;

	public Image imageLock;

	public Image imageHave;

	public Image fll_Mask;

	public TextMeshProUGUI type;

	public TextMeshProUGUI conditionText;

	public TextMeshProUGUI conditionTitle;

	public TextMeshProUGUI mijiName;

	private ComboChainItem m_Chain;

	private long equipSpellId;

	private SpellEditView EditView => LearnViewNew.Instance.m_spellEditView;

	private NpcEntity m_Entity
	{
		get
		{
			if (LearnViewNew.Instance != null && LearnViewNew.Instance.isShowNpc)
			{
				return LearnViewNew.Instance.npcEntity;
			}
			return WorldManager.Instance.m_PlayerEntity;
		}
	}

	private new void Awake()
	{
		base.Awake();
		base.transform.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = OnPointerClick;
	}

	private void OnEnable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEventHandler));
	}

	private void OnDisable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEventHandler));
	}

	private bool OnEventHandler(MPEventArgs args)
	{
		if (args.Type == MPETypes.EQUIP_SPELLFROMTIP)
		{
			long num = (long)args.Params[0];
			equipSpellId = num;
			if (IsValid())
			{
				Select();
			}
			else
			{
				Deselected();
			}
		}
		else if (args.Type == MPETypes.UNEQUIP_SPELLFROMTIP)
		{
			if ((long)args.Params[0] != itemData.spellId)
			{
				return true;
			}
			UnEquip();
		}
		else if (args.Type == MPETypes.SpellClick)
		{
			equipSpellId = 0L;
		}
		return true;
	}

	private bool IsValid()
	{
		SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(itemData.spellId);
		SpellPrototype spellProtype2 = SpellPrototype.GetSpellProtype(equipSpellId);
		if (spellProtype2 == null)
		{
			return false;
		}
		if (itemData.spellType != (SpellType)spellProtype2.spellType)
		{
			return false;
		}
		switch ((SpellType)spellProtype2.spellType)
		{
		case SpellType.ST_ZHAOSHI:
			if (spellProtype2.taoluType != (int)itemData.taoluType)
			{
				return false;
			}
			break;
		}
		if (itemData.spellType == SpellType.ST_ZHAOSHI)
		{
			if (!EditView.IsComboPanel && nIndex == 3 && !LearnViewNew.Instance.isShowNpc && (!(PlayerController.Instance != null) || PlayerController.Instance.GetSpellAuraById(10530) == null) && AppGame.Instance.CurGameType != GameSaving.GAME_TYPE.GT_DANGMO)
			{
				return false;
			}
			if (m_Entity.m_SpellManager.GetSpellCDLeft(itemData.spellId) > 0f)
			{
				return false;
			}
			if (m_Entity.m_SpellManager.GetSpellCDLeft(equipSpellId) > 0f)
			{
				return false;
			}
			if (m_Entity.m_SpellManager.HasSameSpellProto(itemData.spellType, itemData.taoluType, SpellPrototype.GetSpellProtype(equipSpellId)) != null)
			{
				return false;
			}
			if (EditView.IsComboPanel && imageLock.gameObject.activeSelf)
			{
				return false;
			}
			if (m_Entity is PlayerEntity)
			{
				if (!EditView.IsComboPanel && m_Entity.m_SpellManager.IsSpellInLianZhao((int)itemData.taoluType, equipSpellId))
				{
					CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.skillyipeizhi);
					return false;
				}
				if (m_Entity.m_SpellManager.IsEquipSpell(itemData.taoluType, spellProtype2))
				{
					List<long> equipSpell = m_Entity.m_SpellManager.GetEquipSpell(SpellType.ST_ZHAOSHI, itemData.taoluType);
					int index = 0;
					for (int i = 0; i < equipSpell.Count; i++)
					{
						if (equipSpellId == equipSpell[i])
						{
							index = i;
							break;
						}
					}
					if (!EditView.IsComboPanel)
					{
						_ = nIndex;
					}
					else
					{
						_ = m_Chain.Index;
					}
					List<List<long>> lianZhaoInfo = m_Entity.m_SpellManager.GetLianZhaoInfo((int)itemData.taoluType);
					if (lianZhaoInfo != null)
					{
						equipSpell = lianZhaoInfo[index];
						if (equipSpell != null && equipSpell.Count > 0)
						{
							foreach (long item in equipSpell)
							{
								if (m_Entity.m_SpellManager.GetSpellCDLeft(item) > 0f)
								{
									return false;
								}
							}
						}
					}
				}
			}
		}
		else if (itemData.spellType == SpellType.ST_GONGTI)
		{
			if (spellProtype != null && spellProtype.xinfaSpell != 0 && m_Entity.m_SpellManager.GetSpellCDLeft(itemData.spellId) > 0f)
			{
				return false;
			}
			if (spellProtype2 != null && spellProtype2.xinfaSpell != 0 && m_Entity.m_SpellManager.GetSpellCDLeft(equipSpellId) > 0f)
			{
				return false;
			}
		}
		if (spellProtype2.equipcondtion != null)
		{
			int[] equipcondtion = spellProtype2.equipcondtion;
			for (int j = 0; j < equipcondtion.Length; j++)
			{
				SpellPrototype spellProtype3 = SpellPrototype.GetSpellProtype(equipcondtion[j]);
				if (spellProtype3 != null && !m_Entity.m_SpellManager.IsEquipSpell(itemData.taoluType, spellProtype3))
				{
					return false;
				}
			}
		}
		return true;
	}

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<SpellItemDataNew>();
		equipSpellId = 0L;
		Deselected();
		if (itemData == null)
		{
			return;
		}
		if (imageLock != null)
		{
			imageLock.gameObject.SetActive(value: false);
		}
		npcid = itemData.guid;
		SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(itemData.spellId);
		fll_Mask.SetActivate(active: false);
		if (spellProtype != null)
		{
			if (fll_Mask != null && (itemData.spellType == SpellType.ST_ZHAOSHI || (itemData.spellType == SpellType.ST_GONGTI && spellProtype.xinfaSpell != 0)))
			{
				float spellCDLeft = m_Entity.m_SpellManager.GetSpellCDLeft(itemData.spellId);
				fll_Mask.SetActivate(spellCDLeft > 0f);
				fll_Mask.fillAmount = 1f;
			}
			icon.gameObject.SetActive(value: true);
			icon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, spellProtype.icon);
			if (pianxiangIcon != null)
			{
				pianxiangIcon.gameObject.SetActive(value: true);
				pianxiangIcon.SetActivate(active: true);
				switch ((PIANXIANG_STATE)spellProtype.pianxiang)
				{
				case PIANXIANG_STATE.PV_NULL:
					pianxiangIcon.SetActivate(active: false);
					break;
				case PIANXIANG_STATE.PV_YANG:
					pianxiangIcon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, "yang");
					break;
				case PIANXIANG_STATE.PV_YIN:
					pianxiangIcon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, "yin");
					break;
				case PIANXIANG_STATE.PV_ROU:
					pianxiangIcon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, "rou");
					break;
				case PIANXIANG_STATE.PV_GANG:
					pianxiangIcon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, "gang");
					break;
				case PIANXIANG_STATE.PV_DU:
					pianxiangIcon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, "du");
					break;
				}
			}
			if (spellName != null)
			{
				spellName.gameObject.SetActive(value: true);
				spellName.SetLocalText(SpellPrototype.GetNameStr(spellProtype.id));
				if (spellName.transform.FindChildCustom<Image>() != null)
				{
					if (spellProtype.m_Quality == 6)
					{
						spellName.enableVertexGradient = true;
						spellName.overrideColorTags = true;
					}
					else
					{
						spellName.enableVertexGradient = false;
						spellName.overrideColorTags = false;
					}
				}
			}
			if (GetComponentInParent<NpcInformationView>() == null && LearnViewNew.Instance.m_spellEditView.canWuToggle.isOn)
			{
				type.SetActivate(active: true);
				conditionText.SetActivate(active: true);
				conditionTitle.SetActivate(active: true);
				if (conditionText != null)
				{
					imageLock.SetActivate(!m_Entity.m_SpellManager.IsLearntSpell(itemData.spellId));
					if (spellProtype.spellType == 1)
					{
						conditionText.SetActivate(active: false);
						conditionTitle.SetActivate(active: false);
					}
					else
					{
						conditionText.SetActivate(active: true);
						conditionTitle.SetActivate(active: true);
						int num = 0;
						int num2 = 0;
						if (MiJi_graph.allNodeInfoDic.ContainsKey(itemData.spellId))
						{
							MiJiGraphMgr graphMgr = m_Entity.m_MiJiMgr.m_graphMgr;
							if (graphMgr != null)
							{
								foreach (MiJiNodeInfo item in MiJi_graph.allNodeInfoDic[itemData.spellId])
								{
									if (item != null)
									{
										long nodeId = m_Entity.m_MiJiMgr.m_graphMgr.GetNodeId(item.nodeGroupId);
										num2++;
										if (graphMgr.IsNodeActive(nodeId))
										{
											num++;
										}
									}
								}
							}
						}
						if (!m_Entity.m_SpellManager.IsLearntSpell(itemData.spellId))
						{
							num = 0;
						}
						string text = num2 switch
						{
							1 => LocalString.rumen, 
							2 => LocalString.shulian, 
							3 => LocalString.jingtong, 
							4 => LocalString.huajing, 
							_ => "", 
						};
						if (num != num2)
						{
							conditionText.SetLocalText("<color=#d05959>" + text + "</color>");
						}
						else
						{
							conditionText.SetLocalText("<color=#f0f0f0>" + text + "</color>");
						}
					}
				}
				if (type != null)
				{
					switch (spellProtype.spellType)
					{
					case 0:
						type.SetLocalText(LocalString.zhaoshi);
						break;
					case 1:
						type.SetLocalText(LocalString.beidong);
						break;
					case 2:
						type.SetLocalText(LocalString.xinfa);
						break;
					default:
						type.SetLocalText(LocalString.tags_other);
						break;
					}
				}
				if (mijiName != null)
				{
					mijiName.SetLocalText("");
					ItemPrototype itemBySpellId = ItemPrototype.GetItemBySpellId(itemData.spellId);
					if (spellProtype.spellType == 1 && itemBySpellId != null)
					{
						mijiName.SetLocalText("<color=#919191>[" + ItemPrototype.GetNameStr(itemBySpellId.itemId, mbUseQuaColor: false) + "]</color>");
					}
					else
					{
						MiJiPage infoBySpellId = MiJiPage.GetInfoBySpellId(itemData.spellId);
						if (infoBySpellId != null)
						{
							long groupId = infoBySpellId.groupId;
							foreach (ItemPrototype item2 in ItemPrototype.GetItem(4, 15))
							{
								if (item2.miscvalue1 == groupId.ToString())
								{
									mijiName.SetLocalText("<color=#919191>[" + ItemPrototype.GetNameStr(item2, mbUseQuaColor: false) + "]</color>");
									break;
								}
							}
						}
					}
				}
			}
		}
		else
		{
			type.SetActivate(active: false);
			conditionText.SetActivate(active: false);
			conditionTitle.SetActivate(active: false);
			if (pianxiangIcon != null)
			{
				pianxiangIcon.gameObject.SetActive(value: false);
			}
			spellName.SetActivate(active: false);
			icon.gameObject.SetActive(value: false);
			if (imageHave != null)
			{
				imageHave.SetActivate(active: false);
			}
			if (imageLock != null && itemData.spellType == SpellType.ST_ZHAOSHI && !EditView.IsComboPanel && (LearnViewNew.Instance.isShowNpc ? (nIndex > 3) : (nIndex >= 3)))
			{
				bool flag = (PlayerController.Instance != null && PlayerController.Instance.GetSpellAuraById(10530) != null) || AppGame.Instance.CurGameType == GameSaving.GAME_TYPE.GT_DANGMO;
				imageLock.gameObject.SetActive(!flag);
			}
		}
		if (EditView != null && EditView.IsComboPanel)
		{
			if (m_Chain == null)
			{
				m_Chain = GetComponentInParent<ComboChainItem>();
			}
			if (m_Chain == null)
			{
				return;
			}
			if (m_Chain.Index == 3 && PlayerController.Instance != null && PlayerController.Instance.GetSpellAuraById(10530) == null && AppGame.Instance.CurGameType != GameSaving.GAME_TYPE.GT_DANGMO)
			{
				imageLock.SetActivate(active: true);
			}
			if (base.transform.GetSiblingIndex() == 0)
			{
				keyName?.transform.parent.SetActivate(active: true);
				KeyValue value = ((m_Chain.Index == 0) ? KeyValue.Skillfast1 : ((m_Chain.Index == 1) ? KeyValue.Skillfast2 : ((m_Chain.Index == 2) ? KeyValue.Skillfast3 : KeyValue.Skillfast4)));
				if (!AppGame.Instance.m_MobileTest)
				{
					keyName.SetLocalText(Singleton<InputKit>.Instance.GetKeyDes(value));
				}
			}
			else
			{
				keyName?.transform.parent.SetActivate(active: false);
			}
			return;
		}
		if (LearnViewNew.Instance.isShowNpc)
		{
			keyName?.transform.parent.SetActivate(active: false);
			return;
		}
		keyName?.transform.parent.SetActivate(active: true);
		if (!(keyName != null) || AppGame.Instance.m_MobileTest)
		{
			return;
		}
		switch (itemData.spellType)
		{
		case SpellType.ST_ZHAOSHI:
			switch (nIndex)
			{
			case 0:
				keyName.SetLocalText(Singleton<InputKit>.Instance.GetKeyDes(KeyValue.Skillfast1));
				break;
			case 1:
				keyName.SetLocalText(Singleton<InputKit>.Instance.GetKeyDes(KeyValue.Skillfast2));
				break;
			case 2:
				keyName.SetLocalText(Singleton<InputKit>.Instance.GetKeyDes(KeyValue.Skillfast3));
				break;
			case 3:
				keyName.SetLocalText(Singleton<InputKit>.Instance.GetKeyDes(KeyValue.Skillfast4));
				break;
			}
			break;
		case SpellType.ST_GONGTI:
			keyName.SetLocalText(Singleton<InputKit>.Instance.GetKeyDes(KeyValue.MentalSkill));
			break;
		}
	}

	protected override void OnSelected()
	{
		if (!(imageLock == null) && !imageLock.gameObject.activeSelf && itemData != null)
		{
			base.OnSelected();
		}
	}

	public void OnDragFinish(long spellId)
	{
		if (EditView.IsComboPanel)
		{
			EditView.panel_Combo.ShowOrHideMobileMask(isShow: false);
			EditView.panel_Combo.OnEquipFinish();
		}
		SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(itemData.spellId);
		SpellPrototype spellProtype2 = SpellPrototype.GetSpellProtype(spellId);
		if (spellProtype2 == null)
		{
			return;
		}
		if (itemData.spellType == SpellType.ST_ZHAOSHI)
		{
			if (!EditView.IsComboPanel && nIndex == 3 && !LearnViewNew.Instance.isShowNpc && (!(PlayerController.Instance != null) || PlayerController.Instance.GetSpellAuraById(10530) == null) && AppGame.Instance.CurGameType != GameSaving.GAME_TYPE.GT_DANGMO)
			{
				return;
			}
			if (m_Entity.m_SpellManager.GetSpellCDLeft(itemData.spellId) > 0f)
			{
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.skillcd);
				return;
			}
			if (m_Entity.m_SpellManager.GetSpellCDLeft(spellId) > 0f)
			{
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.skillcd2);
				return;
			}
			SpellPrototype spellPrototype = m_Entity.m_SpellManager.HasSameSpellProto(itemData.spellType, itemData.taoluType, SpellPrototype.GetSpellProtype(spellId));
			if (spellPrototype != null)
			{
				CommonTipView.Instance.ItemUseResultPop.ShowPop(string.Format(LocalString.sametypeEquip, SpellPrototype.GetNameStr(spellPrototype.id)));
				return;
			}
			if (EditView.IsComboPanel && imageLock.gameObject.activeSelf)
			{
				return;
			}
			if (m_Entity is PlayerEntity)
			{
				if (!EditView.IsComboPanel && m_Entity.m_SpellManager.IsSpellInLianZhao((int)itemData.taoluType, spellId))
				{
					CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.skillyipeizhi);
					return;
				}
				if (m_Entity.m_SpellManager.IsEquipSpell(itemData.taoluType, spellProtype2))
				{
					List<long> equipSpell = m_Entity.m_SpellManager.GetEquipSpell(SpellType.ST_ZHAOSHI, itemData.taoluType);
					int num = 0;
					for (int i = 0; i < equipSpell.Count; i++)
					{
						if (spellId == equipSpell[i])
						{
							num = i;
							break;
						}
					}
					int num2 = (EditView.IsComboPanel ? m_Chain.Index : nIndex);
					if (num == num2)
					{
						return;
					}
					List<List<long>> lianZhaoInfo = m_Entity.m_SpellManager.GetLianZhaoInfo((int)itemData.taoluType);
					if (lianZhaoInfo != null)
					{
						equipSpell = lianZhaoInfo[num];
						if (equipSpell != null && equipSpell.Count > 0)
						{
							foreach (long item in equipSpell)
							{
								if (m_Entity.m_SpellManager.GetSpellCDLeft(item) > 0f)
								{
									CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.skillcd3);
									return;
								}
							}
						}
					}
				}
			}
		}
		else if (itemData.spellType == SpellType.ST_GONGTI)
		{
			if (spellProtype != null && spellProtype.xinfaSpell != 0 && m_Entity.m_SpellManager.GetSpellCDLeft(itemData.spellId) > 0f)
			{
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.skillcd);
				return;
			}
			if (spellProtype2 != null && spellProtype2.xinfaSpell != 0 && m_Entity.m_SpellManager.GetSpellCDLeft(spellId) > 0f)
			{
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.skillcd2);
				return;
			}
		}
		if (spellProtype2.equipcondtion != null)
		{
			int[] equipcondtion = spellProtype2.equipcondtion;
			foreach (int num3 in equipcondtion)
			{
				SpellPrototype spellProtype3 = SpellPrototype.GetSpellProtype(num3);
				if (spellProtype3 != null && !m_Entity.m_SpellManager.IsEquipSpell(itemData.taoluType, spellProtype3))
				{
					CommonTipView.Instance.ItemUseResultPop.ShowPop(string.Format(LocalString.needEquip, SpellPrototype.GetNameStr(num3)));
					return;
				}
			}
		}
		bool flag = false;
		if (EditView.IsComboPanel)
		{
			flag = m_Chain.EquipSpell(base.transform.GetSiblingIndex(), spellId);
			if (flag)
			{
				itemData.spellId = spellId;
				Dirty(isRightNow: true);
			}
		}
		else
		{
			flag = m_Entity.m_SpellManager.EquipSpell(itemData.spellType, itemData.taoluType, nIndex, spellId, isUiOperate: true);
		}
		if (flag)
		{
			AudioController.PlayBtn("system_wuxuezhaoshi");
			Tools.ShowItemUsedPop(LocalString.skillsuccessequip);
			EditView.RefreshSpellEquipState();
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (mbHover && !AppGame.Instance.m_MobileTest && SpellPrototype.GetSpellProtype(itemData.spellId) != null)
		{
			if (npcid == WorldManager.Instance.m_PlayerEntity.guid)
			{
				CommonTipView.Instance.ShowSpellHoverTipMainBySelf(itemData.spellId, WorldManager.Instance.m_PlayerEntity.guid, 1);
			}
			else
			{
				CommonTipView.Instance.ShowSpellHoverTipMainByNpc(itemData.spellId, npcid);
			}
			if (mSelectSprite != null && !mSelectSprite.gameObject.activeSelf)
			{
				img_Hover.SetActivate(active: true);
			}
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (mbHover && !AppGame.Instance.m_MobileTest)
		{
			if (npcid == WorldManager.Instance.m_PlayerEntity.guid)
			{
				CommonTipView.Instance.ShowSpellHoverTipMainBySelf(-1L, WorldManager.Instance.m_PlayerEntity.guid);
			}
			else
			{
				CommonTipView.Instance.ShowSpellHoverTipMainByNpc(-1L, npcid);
			}
			img_Hover.SetActivate(active: false);
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (GetComponentInParent<NpcInformationView>() != null)
		{
			CommonTipView.Instance?.ShowSpellHoverTipMainByNpc(itemData.spellId, npcid);
		}
		else if (AppGame.Instance.m_MobileTest)
		{
			if (itemData.isFromCanwu)
			{
				if (SpellPrototype.GetSpellProtype(itemData.spellId) != null)
				{
					if (npcid == WorldManager.Instance.m_PlayerEntity.guid)
					{
						CommonTipView.Instance.ShowSpellHoverTipMainBySelf(itemData.spellId, WorldManager.Instance.m_PlayerEntity.guid, 1);
					}
					else
					{
						CommonTipView.Instance.ShowSpellHoverTipMainByNpc(itemData.spellId, npcid);
					}
				}
			}
			else
			{
				if (imageLock != null && imageLock.gameObject.activeSelf)
				{
					return;
				}
				Select();
				MPEventArgs e = new MPEventArgs(MPETypes.SpellClick);
				e.Params.Add(this);
				MPEventManager.Instance.AddNewEvent(e);
				if (itemData.spellId == 0L)
				{
					if (equipSpellId != 0L)
					{
						OnDragFinish(equipSpellId);
					}
					equipSpellId = 0L;
					EditView.RefreshSpellEquipState();
					EditView.RefreshGrid(itemData.spellType, itemData.taoluType);
					return;
				}
				if (equipSpellId != 0L)
				{
					OnDragFinish(equipSpellId);
					equipSpellId = 0L;
					EditView.RefreshSpellEquipState();
					EditView.RefreshGrid(itemData.spellType, itemData.taoluType);
					return;
				}
				equipSpellId = 0L;
				if (itemData.spellId != 0L && SpellPrototype.GetSpellProtype(itemData.spellId) != null)
				{
					if (m_Entity.guid == WorldManager.Instance.m_PlayerEntity.guid)
					{
						CommonTipView.Instance.ShowSpellHoverTipMainBySelf(itemData.spellId, WorldManager.Instance.m_PlayerEntity.guid, 1);
					}
					else
					{
						CommonTipView.Instance.ShowSpellHoverTipMainByNpc(itemData.spellId, m_Entity.guid);
					}
					if (m_Entity.m_SpellManager.IsLearntSpell(itemData.spellId))
					{
						CommonTipView.Instance.ShowEquipBtn(isEquip: false);
					}
				}
			}
		}
		else if (eventData.button == PointerEventData.InputButton.Right)
		{
			if (!itemData.isFromCanwu)
			{
				UnEquip();
			}
		}
		else
		{
			_ = eventData.button;
		}
	}

	private void UnEquip()
	{
		if (itemData.spellId == 0L)
		{
			return;
		}
		if (m_Entity.m_SpellManager.GetSpellCDLeft(itemData.spellId) > 0f)
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.skillcd4);
			return;
		}
		if (m_Entity is PlayerEntity)
		{
			if (EditView.IsComboPanel)
			{
				if (m_Chain != null)
				{
					m_Chain.EquipSpell(base.transform.GetSiblingIndex(), -1L, isEquip: false);
				}
			}
			else if (itemData.spellType == SpellType.ST_ZHAOSHI)
			{
				List<List<long>> lianZhaoInfo = m_Entity.m_SpellManager.GetLianZhaoInfo((int)itemData.taoluType);
				if (lianZhaoInfo != null && lianZhaoInfo[nIndex] != null && lianZhaoInfo[nIndex].Count > 0)
				{
					foreach (long item in lianZhaoInfo[nIndex])
					{
						if (m_Entity.m_SpellManager.GetSpellCDLeft(item) > 0f)
						{
							CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.skillcd5);
							return;
						}
					}
				}
				m_Entity.m_SpellManager.SetLianZhaoInfo((int)itemData.taoluType, nIndex, new List<long> { -1L });
			}
			else
			{
				m_Entity.m_SpellManager.EquipSpell(itemData.spellType, itemData.taoluType, nIndex, -1L, isUiOperate: true);
			}
		}
		else
		{
			m_Entity.m_SpellManager.EquipSpell(itemData.spellType, itemData.taoluType, nIndex, -1L, isUiOperate: true);
		}
		EditView.RefreshSpellEquipState();
	}

	public void Select()
	{
		base.OnSelected();
	}

	public void Deselected()
	{
		base.OnDeselected();
	}
}
