using System;
using System.Collections.Generic;
using SweetPotato;
using SweetPotato.BagView;
using TMPro;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MiJiSpellItemSlot : UIItemSlot, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public SpellEditView spellEditView;

	public MiJiSpellItemData itemData;

	public Image img_Quality;

	public Image img_Hover;

	public Image img_Equip;

	public Image icon;

	public TextMeshProUGUI nameText;

	public Image iconSpellType;

	public TextMeshProUGUI txt_SpellType;

	public Image iconPianXiang;

	public TextMeshProUGUI txt_Level;

	public Image img_Lock;

	public Button btn_Equip;

	private RectTransform rectTransform;

	private GameObject iconDrag;

	private SpellPrototype spellPrototype;

	public Action OnDragSuccess;

	public bool SetIconDragCanvas;

	private bool m_CanShowLevel;

	private SpellItemSlotNew spellItemSlotNew;

	private static readonly ProfilerMarker mijispellitemslot = new ProfilerMarker("mijispellitemslot");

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

	protected override void Awake()
	{
		base.Awake();
		if (btn_Equip != null)
		{
			btn_Equip.onClick.AddListener(OnBtnEquipClick);
		}
		if (!AppGame.Instance.m_MobileTest)
		{
			DragComponent orAddComponent = base.transform.GetOrAddComponent<DragComponent>();
			orAddComponent.On_BeginDrag = OnBeginDrag;
			orAddComponent.On_Drag = OnDrag;
			orAddComponent.On_EndDrag = OnEndDrag;
			return;
		}
		DragComponent component = base.transform.GetComponent<DragComponent>();
		if (component != null)
		{
			component.On_BeginDrag = OnBeginDrag;
			component.On_Drag = OnDrag;
			component.On_EndDrag = OnEndDrag;
		}
	}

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

	public void SetSpellItemSlotNew(SpellItemSlotNew spellItemSlotNew)
	{
		this.spellItemSlotNew = spellItemSlotNew;
		if (IsValid())
		{
			btn_Equip.SetActivate(active: true);
			base.OnSelected();
			ChangeFontColor(isSelect: true);
		}
		else
		{
			btn_Equip.SetActivate(active: false);
			base.OnDeselected();
			ChangeFontColor(isSelect: false);
		}
	}

	private bool MPEventHandler(MPEventArgs args)
	{
		if (args.Type == MPETypes.SpellClick)
		{
			spellItemSlotNew = args.Params[0] as SpellItemSlotNew;
			if (IsValid())
			{
				btn_Equip.SetActivate(active: true);
				base.OnSelected();
				ChangeFontColor(isSelect: true);
			}
			else
			{
				btn_Equip.SetActivate(active: false);
				base.OnDeselected();
				ChangeFontColor(isSelect: false);
			}
		}
		return true;
	}

	private bool IsValid()
	{
		if (spellItemSlotNew == null || itemData == null || !img_Lock.isActiveAndEnabled)
		{
			return false;
		}
		if (spellPrototype.spellType != (int)spellItemSlotNew.itemData.spellType)
		{
			return false;
		}
		if (!spellEditView.m_Entity.m_SpellManager.IsLearntSpell(spellPrototype.id))
		{
			return false;
		}
		if (spellEditView.IsComboPanel && spellPrototype.spellType != 0)
		{
			return false;
		}
		switch ((SpellType)spellPrototype.spellType)
		{
		case SpellType.ST_ZHAOSHI:
			if (spellPrototype.taoluType != (int)spellItemSlotNew.itemData.taoluType)
			{
				return false;
			}
			if (spellItemSlotNew.itemData.spellId == itemData.spellId)
			{
				return false;
			}
			break;
		case SpellType.ST_AOYI:
		case SpellType.ST_GONGTI:
			if (spellItemSlotNew.itemData.spellId == itemData.spellId)
			{
				return false;
			}
			break;
		}
		return true;
	}

	private void OnBtnEquipClick()
	{
		spellItemSlotNew.OnDragFinish(itemData.spellId);
	}

	protected override void OnReset()
	{
		using (mijispellitemslot.Auto())
		{
			base.OnReset();
			rectTransform = GetComponent<RectTransform>();
			btn_Equip.SetActivate(active: false);
			base.OnDeselected();
			itemData = GetItemData<MiJiSpellItemData>();
			if (itemData == null)
			{
				return;
			}
			spellPrototype = SpellPrototype.GetSpellProtype(itemData.spellId);
			if (spellPrototype == null)
			{
				return;
			}
			img_Hover.SetActivate(active: false);
			img_Quality.sprite = Tools.GetIconSprite(IconType.IT_SPELL, "SkillQuality_" + spellPrototype.m_Quality);
			RefreshEquipState();
			icon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, spellPrototype.icon);
			nameText.SetLocalText(SpellPrototype.GetNameStr(itemData.spellId, mbUseQualityColor: false));
			txt_Level.SetActivate(active: false);
			Image image = nameText.transform.FindChildCustom<Image>("Image");
			if (image != null)
			{
				if (spellPrototype.m_Quality == 6)
				{
					image.SetActivate(active: true);
				}
				else
				{
					image.SetActivate(active: false);
				}
			}
			switch ((SpellType)spellPrototype.spellType)
			{
			case SpellType.ST_ZHAOSHI:
				iconSpellType.sprite = Tools.GetIconSprite(IconType.IT_SPELL, "Tag_ZhaoShi");
				txt_SpellType.SetLocalText(LocalString.zhaoshi);
				break;
			case SpellType.ST_AOYI:
				iconSpellType.sprite = Tools.GetIconSprite(IconType.IT_SPELL, "Tag_AoYi");
				txt_SpellType.SetLocalText(LocalString.beidong);
				break;
			case SpellType.ST_GONGTI:
				iconSpellType.sprite = Tools.GetIconSprite(IconType.IT_SPELL, "Tag_XinFa");
				txt_SpellType.SetLocalText(LocalString.xinfa);
				break;
			}
			if (iconPianXiang != null)
			{
				iconPianXiang.SetActivate(active: true);
				switch ((PIANXIANG_STATE)spellPrototype.pianxiang)
				{
				case PIANXIANG_STATE.PV_NULL:
					iconPianXiang.SetActivate(active: false);
					break;
				case PIANXIANG_STATE.PV_YANG:
					iconPianXiang.sprite = Tools.GetIconSprite(IconType.IT_SPELL, "yang");
					break;
				case PIANXIANG_STATE.PV_YIN:
					iconPianXiang.sprite = Tools.GetIconSprite(IconType.IT_SPELL, "yin");
					break;
				case PIANXIANG_STATE.PV_ROU:
					iconPianXiang.sprite = Tools.GetIconSprite(IconType.IT_SPELL, "rou");
					break;
				case PIANXIANG_STATE.PV_GANG:
					iconPianXiang.sprite = Tools.GetIconSprite(IconType.IT_SPELL, "gang");
					break;
				case PIANXIANG_STATE.PV_DU:
					iconPianXiang.sprite = Tools.GetIconSprite(IconType.IT_SPELL, "du");
					break;
				}
			}
			Refresh();
		}
	}

	public void RefreshEquipState()
	{
		if (spellPrototype != null)
		{
			if (!LearnViewNew.Instance.isShowNpc && spellPrototype.spellType == 0)
			{
				img_Equip.SetActivate(spellEditView.m_Entity.m_SpellManager.IsEquipSpell((TAOLU_TYPE)spellPrototype.taoluType, spellPrototype) || spellEditView.m_Entity.m_SpellManager.IsSpellInLianZhao(spellPrototype.taoluType, itemData.spellId));
			}
			else
			{
				img_Equip.SetActivate(spellEditView.m_Entity.m_SpellManager.IsEquipSpell((TAOLU_TYPE)spellPrototype.taoluType, spellPrototype));
			}
		}
	}

	public void Refresh()
	{
		if (itemData != null)
		{
			bool flag = false;
			flag = ((!LearnViewNew.Instance.isShowNpc) ? WorldManager.Instance.m_PlayerEntity.m_SpellManager.IsLearntSpell(itemData.spellId) : LearnViewNew.Instance.npcEntity.m_SpellManager.IsLearntSpell(itemData.spellId));
			img_Quality.sprite = Tools.GetIconSprite(IconType.IT_SPELL, "SkillQuality_" + spellPrototype.m_Quality);
			img_Lock.SetActivate(!flag);
			if (flag)
			{
				CanShowLevelText();
				SetLevelText();
			}
			SetAlphaRecursive(base.transform, flag ? 1f : 0.5f);
		}
	}

	private void SetAlphaRecursive(Transform parent, float alpha)
	{
		Stack<Transform> stack = new Stack<Transform>();
		stack.Push(parent);
		List<Graphic> list = new List<Graphic>(8);
		while (stack.Count > 0)
		{
			Transform transform = stack.Pop();
			if (!transform.gameObject.activeInHierarchy)
			{
				continue;
			}
			if (transform != parent)
			{
				transform.GetComponents(list);
				foreach (Graphic item in list)
				{
					Color color = item.color;
					color.a = alpha;
					item.color = color;
				}
			}
			for (int num = transform.childCount - 1; num >= 0; num--)
			{
				stack.Push(transform.GetChild(num));
			}
		}
	}

	private void SetGray(bool mbSetGray)
	{
		Image[] componentsInChildren = GetComponentsInChildren<Image>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (i != 0)
			{
				componentsInChildren[i].color = (mbSetGray ? new Color(0.33f, 0.33f, 0.33f) : Color.white);
			}
		}
		nameText.color = (mbSetGray ? new Color(0.33f, 0.33f, 0.33f) : new Color(0.94509804f, 0.9843137f, 73f / 85f));
	}

	protected override void OnSelected()
	{
		if (itemData == null)
		{
			return;
		}
		ChangeFontColor(isSelect: true);
		AudioController.PlayBtn("system_wuxuemiji");
		base.OnSelected();
		CommonTipView commonTipView = HintUILayer.Instance.FindOrElsePushForm("CommonTipView") as CommonTipView;
		if (commonTipView != null)
		{
			commonTipView.CommonButtonGroup.Close();
		}
		if (spellEditView.IsComboPanel)
		{
			if (AppGame.Instance.m_MobileTest)
			{
				ShowTip();
			}
			return;
		}
		spellEditView.m_CurSelectMiJiItemSlot = this;
		spellEditView.nIndex = nIndex;
		if (AppGame.Instance.m_MobileTest)
		{
			if (FormManager.Instance.FindStack("MiJiBookView") as MijiBookView_mobile != null)
			{
				spellEditView.Xiulian();
			}
			else
			{
				ShowTip();
			}
			return;
		}
		MiJiBookView miJiBookView = MainUILayer.Instance.PushForm("MiJiBookView") as MiJiBookView;
		if (spellEditView.skillMiJiToggle.isOn)
		{
			List<MiJiPage> list = new List<MiJiPage>();
			int currentPage = (nIndex + 1) * 2;
			foreach (UIItemData item in mItemGrid.DataProvider)
			{
				if (item is MiJiSpellItemData miJiSpellItemData)
				{
					MiJiPage miJiPage = null;
					if (LearnViewNew.Instance.isShowNpc)
					{
						miJiPage = new MiJiPage();
						miJiPage.misvalue = miJiSpellItemData.spellId;
						miJiPage.type = 1;
					}
					else
					{
						miJiPage = new MiJiPage
						{
							id = miJiSpellItemData.curMiJiPage.id,
							groupId = miJiSpellItemData.curMiJiPage.groupId,
							pageId = miJiSpellItemData.curMiJiPage.pageId,
							misvalue = miJiSpellItemData.spellId,
							type = 1
						};
					}
					list.Add(miJiPage);
					list.Add(new MiJiPage
					{
						type = 2
					});
				}
			}
			miJiBookView.ShowStealBook(list, currentPage, isFromNpc: true);
			return;
		}
		if ((!LearnViewNew.Instance.isShowNpc && !MiJiPage.IsVirtualMiJiPage(itemData.curMiJiPage.id)) || (LearnViewNew.Instance.isShowNpc && !spellEditView.stealMiJiToggle.isOn && itemData.item.GetItemPro().itemId != 34988))
		{
			int currentPage2 = (nIndex + 1) * 2;
			MiJiPageType type = (MiJiPageType)itemData.curMiJiPage.type;
			if ((uint)(type - 5) <= 1u)
			{
				currentPage2 = ((itemData.curMiJiPage.pageId % 2 != 0) ? (itemData.curMiJiPage.pageId + 1) : itemData.curMiJiPage.pageId);
			}
			miJiBookView.ShowBook(itemData.item.GetItemPro().GetMijiGroupId(), currentPage2);
		}
		else
		{
			int currentPage3 = (nIndex / 2 + 1) * 2;
			List<MiJiPage> list2 = new List<MiJiPage>();
			foreach (UIItemData item2 in mItemGrid.DataProvider)
			{
				if (!(item2 is MiJiSpellItemData miJiSpellItemData2))
				{
					continue;
				}
				if (LearnViewNew.Instance.isShowNpc && (spellEditView.stealMiJiToggle.isOn || itemData.item.GetItemPro().itemId == 34988))
				{
					MiJiPage miJiPage2 = new MiJiPage();
					miJiPage2.misvalue = miJiSpellItemData2.spellId;
					if (itemData.item.GetItemPro().itemId == 34988)
					{
						miJiPage2.type = 3;
					}
					else
					{
						miJiPage2.type = 5;
					}
					miJiSpellItemData2.curMiJiPage = miJiPage2;
				}
				list2.Add(miJiSpellItemData2.curMiJiPage);
			}
			if (LearnViewNew.Instance.isShowNpc && (spellEditView.stealMiJiToggle.isOn || itemData.item.GetItemPro().itemId == 34988))
			{
				miJiBookView.ShowStealBook(list2, currentPage3, isFromNpc: true);
			}
			else
			{
				miJiBookView.ShowStealBook(list2, currentPage3);
			}
		}
		if (spellEditView.yindao)
		{
			miJiBookView.gameObject.transform.SetParent(spellEditView.mijibookRoot);
			spellEditView.yindaoView.OnNext(2);
			miJiBookView.yindaoMask.SetActive(value: true);
		}
	}

	protected override void OnDeselected()
	{
		base.OnDeselected();
		ChangeFontColor(isSelect: false);
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
		if (spellEditView.m_Entity.m_SpellManager.IsLearntSpell(spellPrototype.id) && spellEditView.IsComboPanel)
		{
			_ = spellPrototype.spellType;
		}
	}

	public void OnDrag(PointerEventData eventData)
	{
		if (!spellEditView.m_Entity.m_SpellManager.IsLearntSpell(spellPrototype.id) || (spellEditView.IsComboPanel && spellPrototype.spellType != 0))
		{
			return;
		}
		RectTransformUtility.ScreenPointToWorldPointInRectangle(rectTransform, eventData.position, eventData.enterEventCamera, out var worldPoint);
		if (!(spellEditView != null) || !spellEditView.gbRightPart.activeInHierarchy)
		{
			return;
		}
		if (iconDrag == null)
		{
			GameObject parent = spellEditView.gameObject;
			if (spellEditView.IsComboPanel)
			{
				parent = spellEditView.panel_Combo.gameObject;
			}
			iconDrag = UnityHelper.AddChild(parent, icon.gameObject);
			switch ((SpellType)spellPrototype.spellType)
			{
			case SpellType.ST_ZHAOSHI:
			case SpellType.ST_AOYI:
				iconDrag.GetComponent<RectTransform>().sizeDelta = new Vector2(120f, 120f);
				break;
			case SpellType.ST_GONGTI:
				iconDrag.GetComponent<RectTransform>().sizeDelta = new Vector2(135f, 135f);
				break;
			}
		}
		iconDrag.gameObject.SetActive(value: true);
		iconDrag.transform.position = worldPoint;
		if (SetIconDragCanvas)
		{
			BagYinDaoTip.AddCanvasAndGraphicRaycaster(iconDrag.transform, 10000);
		}
		else
		{
			BagYinDaoTip.RemoveCanvasAndGraphicRaycaster(iconDrag.transform);
		}
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		if (!spellEditView.m_Entity.m_SpellManager.IsLearntSpell(spellPrototype.id) || (spellEditView.IsComboPanel && spellPrototype.spellType != 0))
		{
			return;
		}
		PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
		pointerEventData.position = new Vector2(eventData.position.x, eventData.position.y);
		List<RaycastResult> list = new List<RaycastResult>();
		if (EventSystem.current != null)
		{
			EventSystem.current.RaycastAll(pointerEventData, list);
			foreach (RaycastResult item in list)
			{
				spellItemSlotNew = item.gameObject.GetComponent<SpellItemSlotNew>();
				if (!(spellItemSlotNew != null))
				{
					continue;
				}
				if (spellPrototype.spellType != (int)spellItemSlotNew.itemData.spellType)
				{
					spellItemSlotNew = null;
					break;
				}
				switch ((SpellType)spellPrototype.spellType)
				{
				case SpellType.ST_ZHAOSHI:
					if (spellPrototype.taoluType != (int)spellItemSlotNew.itemData.taoluType)
					{
						spellItemSlotNew = null;
					}
					else if (spellItemSlotNew.itemData.spellId == itemData.spellId)
					{
						spellItemSlotNew = null;
					}
					break;
				case SpellType.ST_AOYI:
				case SpellType.ST_GONGTI:
					if (spellItemSlotNew.itemData.spellId == itemData.spellId)
					{
						spellItemSlotNew = null;
					}
					break;
				}
				break;
			}
		}
		if (spellItemSlotNew != null)
		{
			spellItemSlotNew.OnDragFinish(itemData.spellId);
			OnDragSuccess?.Invoke();
			OnDragSuccess = null;
		}
		UnityEngine.Object.DestroyImmediate(iconDrag);
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (!mSelectSprite.gameObject.activeSelf)
		{
			img_Hover.SetActivate(active: true);
		}
		if (!AppGame.Instance.m_MobileTest && SpellPrototype.GetSpellProtype(itemData.spellId) != null)
		{
			if (itemData.npcid == WorldManager.Instance.m_PlayerEntity.guid)
			{
				CommonTipView.Instance.ShowSpellHoverTipMainBySelf(itemData.spellId, WorldManager.Instance.m_PlayerEntity.guid, 2);
			}
			else
			{
				CommonTipView.Instance.ShowSpellHoverTipMainByNpc(itemData.spellId, itemData.npcid);
			}
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		img_Hover.SetActivate(active: false);
		if (!AppGame.Instance.m_MobileTest)
		{
			if (itemData.npcid == WorldManager.Instance.m_PlayerEntity.guid)
			{
				CommonTipView.Instance.ShowSpellHoverTipMainBySelf(-1L, WorldManager.Instance.m_PlayerEntity.guid);
			}
			else
			{
				CommonTipView.Instance.ShowSpellHoverTipMainByNpc(-1L, itemData.npcid);
			}
		}
	}

	private void CanShowLevelText()
	{
		if (!spellEditView.normalMiJiToggle.isOn)
		{
			m_CanShowLevel = false;
			return;
		}
		if ((!LearnViewNew.Instance.isShowNpc && !MiJiPage.IsVirtualMiJiPage(itemData.curMiJiPage.id)) || (LearnViewNew.Instance.isShowNpc && !spellEditView.stealMiJiToggle.isOn && itemData.item.GetItemPro().itemId != 34988))
		{
			MiJiPageType type = (MiJiPageType)itemData.curMiJiPage.type;
			if (type == MiJiPageType.PT_SpellXinfa || type == MiJiPageType.PT_SpellPassive)
			{
				m_CanShowLevel = false;
				return;
			}
		}
		m_CanShowLevel = true;
	}

	private void SetLevelText()
	{
		if (!m_CanShowLevel)
		{
			txt_Level.SetActivate(active: false);
			return;
		}
		List<MiJiPage> pageListByGroupId = MiJiPage.GetPageListByGroupId(itemData.item.GetItemPro().GetMijiGroupId());
		int num = (nIndex + 1) * 2;
		if (num <= 0 || num > pageListByGroupId.Count)
		{
			return;
		}
		MiJiPage miJiPage = pageListByGroupId[num - 1];
		if (miJiPage == null)
		{
			return;
		}
		long misvalue = miJiPage.misvalue;
		if (!MiJi_graph.allNodeInfoDic.ContainsKey(misvalue))
		{
			return;
		}
		MiJiNodeInfo miJiNodeInfo = null;
		MiJiNodeInfo miJiNodeInfo2 = null;
		List<MiJiNodeInfo> list = MiJi_graph.allNodeInfoDic[misvalue];
		_ = string.Empty;
		MiJi_node miJi_node = null;
		for (int i = 0; i < list.Count; i++)
		{
			list[i].nodeId = spellEditView.m_Entity.m_MiJiMgr.m_graphMgr.GetNodeId(list[i].nodeGroupId);
			spellEditView.m_Entity.m_MiJiMgr.m_graphMgr.IsNodeActive(list[i].nodeId);
			miJi_node = MiJi_node.GetInfoById(list[i].nodeId);
			if (miJi_node != null)
			{
				MiJi_node.GetNameStr(miJi_node.id);
			}
		}
		foreach (MiJiNodeInfo item in MiJi_graph.allNodeInfoDic[misvalue])
		{
			if (item != null)
			{
				if (!spellEditView.m_Entity.m_MiJiMgr.m_graphMgr.IsNodeActive(item.nodeId))
				{
					break;
				}
				miJiNodeInfo = item;
			}
		}
		if (miJiNodeInfo != null)
		{
			MiJi_node infoById = MiJi_node.GetInfoById(miJiNodeInfo.nodeId);
			if (infoById != null)
			{
				txt_Level.SetActivate(active: true);
				txt_Level.SetLocalText(MiJi_node.GetNameStr(infoById.id));
			}
		}
	}

	private void ChangeFontColor(bool isSelect)
	{
		Color color = Color.white;
		if (AppGame.Instance.m_MobileTest)
		{
			ColorUtility.TryParseHtmlString(isSelect ? "#141313" : "#F0F0F0", out color);
			nameText.color = color;
			ColorUtility.TryParseHtmlString(isSelect ? "#141313" : "#a0a0a0", out color);
			txt_Level.color = color;
			ColorUtility.TryParseHtmlString(isSelect ? "#cdd2d4" : "#a0a0a0", out color);
			txt_SpellType.color = color;
		}
		else
		{
			ColorUtility.TryParseHtmlString(isSelect ? "#141313" : "#F0F0F0", out color);
			nameText.color = color;
			ColorUtility.TryParseHtmlString(isSelect ? "#141313" : "#A3A3A3", out color);
			txt_Level.color = color;
		}
	}

	private void ShowTip()
	{
		SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(itemData.spellId);
		if (spellProtype == null)
		{
			return;
		}
		bool flag = m_Entity.m_SpellManager.IsLearntSpell(itemData.spellId);
		if (spellEditView.IsComboPanel)
		{
			CommonTipView.Instance.ShowSpellHoverTipMainBySelf(itemData.spellId, WorldManager.Instance.m_PlayerEntity.guid, 1);
			if (spellProtype.spellType == 0 && flag)
			{
				CommonTipView.Instance.ShowEquipBtn(!m_Entity.m_SpellManager.IsEquipSpell((TAOLU_TYPE)spellProtype.taoluType, spellProtype));
			}
			return;
		}
		if (m_Entity.guid == WorldManager.Instance.m_PlayerEntity.guid)
		{
			CommonTipView.Instance.ShowSpellHoverTipMainBySelf(itemData.spellId, WorldManager.Instance.m_PlayerEntity.guid, 1);
		}
		else
		{
			CommonTipView.Instance.ShowSpellHoverTipMainByNpc(itemData.spellId, m_Entity.guid);
		}
		if (flag)
		{
			CommonTipView.Instance.ShowEquipBtn(!m_Entity.m_SpellManager.IsEquipSpell((TAOLU_TYPE)spellProtype.taoluType, spellProtype));
		}
	}

	public void RefreshSpellLevel()
	{
		SetLevelText();
	}
}
