using System;
using System.Collections.Generic;
using SweetPotato;
using SweetPotato.SpellEdit.Combo;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SpellItemSlotNew_mobile : UIItemSlot
{
	public SpellItemDataNew itemData;

	public Image img_Hover;

	public Image icon;

	public Image pianxiangIcon;

	public TextMeshProUGUI spellName;

	public bool mbHover;

	public long npcid;

	public Image imageLock;

	public Image imageHave;

	public TextMeshProUGUI type;

	public TextMeshProUGUI conditionText;

	public TextMeshProUGUI conditionTitle;

	public TextMeshProUGUI mijiName;

	public List<Sprite> sprites;

	public Image bgMask;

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
		PointerInOutClickComponnet orAddComponent = base.transform.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent.On_MouseIn = OnPointerEnter;
		orAddComponent.On_MouseOut = OnPointerExit;
		orAddComponent.On_MouseClick = OnPointerClick;
	}

	private void OnPointerClick(PointerEventData data)
	{
		if (AppGame.Instance.m_MobileTest)
		{
			base.OnClickItem();
		}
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
		return true;
	}

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<SpellItemDataNew>();
		equipSpellId = 0L;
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
		if (spellProtype != null)
		{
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
				spellName.SetLocalText(SpellPrototype.GetNameStr(spellProtype.id, mbUseQualityColor: false));
				Image image = spellName.transform.FindChildCustom<Image>();
				if (image != null)
				{
					if (spellProtype.m_Quality == 6)
					{
						image.SetActivate(active: true);
					}
					else
					{
						image.SetActivate(active: false);
					}
				}
			}
			if (LearnViewNew.Instance.m_spellEditView.canWuToggle.isOn)
			{
				type.SetActivate(active: true);
				conditionText.SetActivate(active: true);
				conditionTitle.SetActivate(active: true);
				bool flag = !m_Entity.m_SpellManager.IsLearntSpell(itemData.spellId);
				if (conditionText != null)
				{
					imageLock.SetActivate(flag);
					if (spellProtype.spellType == 1)
					{
						conditionText.SetActivate(active: false);
						conditionTitle.SetActivate(active: false);
					}
					else
					{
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
						string text = "";
						switch (num2)
						{
						case 1:
							text = LocalString.rumen;
							break;
						case 2:
							text = LocalString.shulian;
							break;
						case 3:
							text = LocalString.jingtong;
							break;
						case 4:
							text = LocalString.huajing;
							break;
						}
						if (num != num2)
						{
							conditionText.SetLocalText("<color=#d05959>" + text + "</color>");
							bgMask.SetActivate(active: true);
							if (AppGame.Instance.m_MobileTest)
							{
								bgMask.sprite = sprites[1];
							}
						}
						else
						{
							conditionText.SetLocalText("<color=#f0f0f0>" + text + "</color>");
							bgMask.SetActivate(active: false);
						}
					}
					if (AppGame.Instance.m_MobileTest)
					{
						SetAlpha(flag);
						if (flag)
						{
							bgMask.SetActivate(active: true);
							bgMask.sprite = sprites[0];
						}
						conditionText.SetActivate(!flag && spellProtype.spellType != 1);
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
						type.SetLocalText(LocalString.gongti);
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
				imageLock.gameObject.SetActive(!(PlayerController.Instance != null) || PlayerController.Instance.GetSpellAuraById(10530) == null);
			}
		}
		if (EditView.IsComboPanel)
		{
			if (m_Chain == null)
			{
				m_Chain = GetComponentInParent<ComboChainItem>();
			}
			if (!(m_Chain == null) && m_Chain.Index == 3 && PlayerController.Instance != null && PlayerController.Instance.GetSpellAuraById(10530) == null)
			{
				imageLock.SetActivate(active: true);
			}
		}
	}

	protected override void OnSelected()
	{
		if (itemData == null)
		{
			return;
		}
		base.OnSelected();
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

	public void SetAlpha(bool isLock)
	{
		float num = (isLock ? 0.6f : 1f);
		spellName.alpha = num;
		mijiName.alpha = num;
		Color color = icon.color;
		color.a = num;
		icon.color = color;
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
}
