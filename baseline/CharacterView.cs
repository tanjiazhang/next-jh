using System;
using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class CharacterView : Form
{
	public Transform btnClose;

	public GameObject gb_ItemPart;

	public UIItemGrid gridUnEquip;

	public UIItemGrid gridEquip;

	public Image iconGang;

	public Text txtTitle;

	public Text txtName;

	private List<UIItemData> m_equipItemList = new List<UIItemData>();

	private List<UIItemData> m_NotEquipItemList = new List<UIItemData>();

	private List<UIItemData> m_attrLst = new List<UIItemData>();

	public ToggleEx togBase;

	public ToggleEx togJinjie;

	public ToggleEx togTaolu;

	public ToggleEx togXinfa;

	public ToggleEx togTalent;

	public GameObject gbEquip;

	public GameObject gbSpell;

	public GameObject gbCurEquip;

	public Image curEquipIcon;

	public Text[] txtEquipAtt;

	public Transform _TaoluPart;

	public ToggleEx togTaoluJian;

	public ToggleEx togTaoluDao;

	public ToggleEx togTaoluQianggun;

	public ToggleEx togTaoluBoji;

	public ToggleEx togTaoluYinlv;

	public ToggleEx togTaoluAnqi;

	private TAOLU_TYPE curClickType;

	private Item firstWeapon;

	public Transform _TalentPart;

	public UIItemGrid gridTalent;

	public Transform _Attri;

	public Text hp;

	public Text mp;

	public Text wuxing;

	public Text gengu;

	public Text neili;

	public Text liliang;

	public Text shenfa;

	public Text jingjue;

	public Text zhijue;

	public Text genguDesc;

	public Text neiliDesc;

	public Text liliangDesc;

	public Text shenfaDesc;

	public Text jingjueDesc;

	public Text zhijueDesc;

	public Transform _Jinjie;

	public Text jiuyi;

	public Text qingyi;

	public Text qiyi;

	public Text gongjiang;

	public Text yishu;

	public Text dushu;

	public Text jian;

	public Text dao;

	public Text qianggun;

	public Text boji;

	public Text yinlv;

	public Text anqi;

	public Text jiuyiDesc;

	public Text qingyiDesc;

	public Text qiyiDesc;

	public Text gongjiangDesc;

	public Text yishuDesc;

	public Text dushuDesc;

	public Text jianDesc;

	public Text daoDesc;

	public Text qianggunDesc;

	public Text bojiDesc;

	public Text yinlvDesc;

	public Text anqiDesc;

	public Image nanduImage;

	private Dictionary<string, string> attriDic = new Dictionary<string, string>();

	private int m_DebugCount;

	protected override void Awake()
	{
		base.Awake();
		InitAttriIdNameDic();
		gridEquip.AutoSelect = true;
		ShowObj(_TaoluPart, isShow: false);
		ShowObj(_TalentPart, isShow: false);
		ShowObj(_Attri, isShow: false);
		m_DebugCount = 0;
	}

	private new void Start()
	{
		m_DebugCount = 0;
	}

	protected override bool OnMPEventHandler(MPEventArgs args)
	{
		if (base.OnMPEventHandler(args))
		{
			switch (args.Type)
			{
			case MPETypes.UPDATE_TAOLU_TYPE:
				ReadData();
				OnClickCloseEquip();
				OnShowTaoluPart();
				break;
			case MPETypes.UPDATE_ATTRI:
				UpdateBaseAttri();
				UpdateJinjieAttri();
				break;
			}
			return true;
		}
		return false;
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_CHARACTER;
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		OnShowBasePart();
		gridEquip._OnSelect = null;
		UIItemGrid uIItemGrid = gridEquip;
		uIItemGrid._OnSelect = (UIItemGrid.OnSelect)Delegate.Combine(uIItemGrid._OnSelect, new UIItemGrid.OnSelect(EquipChangeSelect));
		gridEquip.AutoSelect = false;
		OnClickCloseEquip();
		gbSpell.SetActive(value: true);
		togBase.group.SetAllToggleExsOff();
		togBase.isOn = true;
		ShowNanDu();
	}

	private void ShowNanDu()
	{
	}

	protected override void OnReset()
	{
		ReadData();
		Image image = iconGang;
		int gang = (int)WorldManager.Instance.m_PlayerEntity.m_gang;
		image.sprite = Tools.GetIconSprite(IconType.IT_GANG_NEW, "gang" + gang);
		txtName.text = WorldManager.Instance.m_PlayerEntity.m_name;
		string text = "";
		switch (WorldManager.Instance.m_PlayerEntity.m_gang)
		{
		case GangType.None:
		case GangType.GT_HAO_XIA:
			text = LocalString.gangdesc;
			break;
		case GangType.GT_MING_JIAO:
			text = LocalString.gangdesc2;
			break;
		case GangType.GT_HUA_SHAN_PAI:
			text = LocalString.gangdesc3;
			break;
		case GangType.GT_XIAO_YAO_GU:
			text = LocalString.gangdesc3;
			break;
		case GangType.GT_XING_XIU_GONG:
			text = LocalString.gangdesc4;
			break;
		case GangType.GT_XI_CHANG:
			text = LocalString.gangdesc5;
			break;
		}
		txtTitle.text = text;
	}

	protected override void OnClose()
	{
		base.OnClose();
		UIItemGrid uIItemGrid = gridEquip;
		uIItemGrid._OnSelect = (UIItemGrid.OnSelect)Delegate.Remove(uIItemGrid._OnSelect, new UIItemGrid.OnSelect(EquipChangeSelect));
	}

	public void OnClickDebug()
	{
		m_DebugCount++;
		if (m_DebugCount > 15)
		{
			AppGame.Instance.debug = true;
		}
	}

	public void OnClickClose()
	{
		OnCloseTips();
		Form.SafeClose(FormType.FORM_TYPE_CHARACTER);
	}

	public void OnClickScreen()
	{
		OnCloseTips();
	}

	private void OnCloseTips()
	{
		Form.SafeClose(FormType.FORM_TYPE_SPELL_TIP);
		gbCurEquip.SetActive(value: false);
	}

	public void OnShowTaoluPart()
	{
		if (togTaolu.isOn)
		{
			OnCloseTips();
			CloseAllPart();
			ShowObj(_TaoluPart, isShow: true);
			ShowSomePart(mbShow: false);
			ShowCurTaoluInfo();
		}
	}

	public void CloseTaoluInfo()
	{
		OnCloseTips();
	}

	private void ShowCurTaoluInfo()
	{
	}

	public void OnShowTaoluJian()
	{
		_ = togTaoluJian.isOn;
	}

	public void OnShowTaoluDao()
	{
		_ = togTaoluDao.isOn;
	}

	public void OnShowTaoluQiangGun()
	{
		_ = togTaoluQianggun.isOn;
	}

	public void OnShowTaoluBoJi()
	{
		_ = togTaoluBoji.isOn;
	}

	public void OnShowTaoluYinlv()
	{
		_ = togTaoluYinlv.isOn;
	}

	public void OnShowTaoluAnqi()
	{
		_ = togTaoluAnqi.isOn;
	}

	private void ShowTaoluSpell(TAOLU_TYPE taoluType)
	{
	}

	public void OnExchangeTaolu()
	{
	}

	public void OnShowTalentPart()
	{
		if (togTalent.isOn)
		{
			OnCloseTips();
			CloseAllPart();
			ShowSomePart(mbShow: false);
			List<UIItemData> dataProvider = new List<UIItemData>();
			gridTalent.DataProvider = dataProvider;
			ShowObj(_TalentPart, isShow: true);
		}
	}

	public void OnShowBasePart()
	{
		if (togBase.isOn)
		{
			OnCloseTips();
			CloseAllPart();
			ShowSomePart(mbShow: true);
			ShowObj(_Attri, isShow: true);
			UpdateBaseAttri();
		}
	}

	private void UpdateBaseAttri()
	{
	}

	public void OnShowJinjiePart()
	{
		if (togJinjie.isOn)
		{
			OnCloseTips();
			CloseAllPart();
			ShowSomePart(mbShow: true);
			ShowObj(_Jinjie, isShow: true);
			UpdateJinjieAttri();
		}
	}

	private void UpdateJinjieAttri()
	{
	}

	private void ReadData()
	{
		m_equipItemList.Clear();
		int itemSlotIndex = 0;
		if (gridEquip.SelectItem != null)
		{
			itemSlotIndex = gridEquip.SelectItem.nIndex;
		}
		for (int i = 0; i <= 11; i++)
		{
			EquipedItemData equipedItemData = new EquipedItemData();
			Item item = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItem(i);
			equipedItemData.guid = WorldManager.Instance.m_PlayerEntity.guid;
			equipedItemData.item = item;
			m_equipItemList.Add(equipedItemData);
		}
		gridEquip.DataProvider = m_equipItemList;
		gridEquip.SelectItemSlot(itemSlotIndex);
	}

	private void EquipChangeSelect(UIItemSlot selected)
	{
	}

	private void RefreshUnEquip(ItemEquip.EQUIP_PART equipPartType)
	{
		m_NotEquipItemList.Clear();
		ItemStorage itemStorage = WorldManager.Instance.m_PlayerEntity.m_itemStorage;
		for (int i = itemStorage.SubSlotBagBegin; i < itemStorage.SlotCount; i++)
		{
			Item item = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItem(i);
			if (item != null && item.GetEquip() != null && (long)item.GetItemPro().type == 1 && item.GetEquip().partTypeId == (uint)equipPartType)
			{
				m_NotEquipItemList.Add(item);
			}
		}
		gridUnEquip.DataProvider = m_NotEquipItemList;
		int maxViewCount = gridUnEquip.maxViewCount;
		if (m_NotEquipItemList.Count < maxViewCount)
		{
			for (int j = m_NotEquipItemList.Count; j < maxViewCount; j++)
			{
				Item item2 = null;
				m_NotEquipItemList.Add(item2);
			}
		}
		gridUnEquip.AutoSelect = false;
		gridUnEquip.DataProvider = m_NotEquipItemList;
	}

	public void UnEquipChangeSelect(UIItemSlot selected)
	{
		if (selected == null)
		{
			return;
		}
		Item itemData = selected.GetItemData<Item>();
		if (itemData == null || itemData.GetEquip() == null || itemData.GetSlot() < 12)
		{
			return;
		}
		ItemNotEquipedItemSlot itemNotEquipedItemSlot = selected as ItemNotEquipedItemSlot;
		if (!(itemNotEquipedItemSlot == null))
		{
			if (!itemNotEquipedItemSlot.canEquiped)
			{
				HintUILayer.Instance.PopMsgBox(LocalString.cantequip);
			}
			else if (WorldManager.Instance.m_PlayerEntity.m_itemStorage.EquipItem(itemData, bOn: true, (int)WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetEquipSlotByPart((ItemEquip.EQUIP_PART)itemData.GetEquip().partTypeId), mbRemove: false, 0L))
			{
				_ = gridEquip.SelectItem.nIndex;
				ReadData();
				RefreshUnEquip((ItemEquip.EQUIP_PART)itemData.GetEquip().partTypeId);
			}
		}
	}

	public void OnClickUnEquip()
	{
		OnCloseTips();
		if (gridEquip.SelectItem != null)
		{
			Item item = gridEquip.SelectItem.GetComponentInChildren<EquipItemSlot>().m_item;
			if (item != null)
			{
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.EquipItem(item, bOn: false, -1, mbRemove: false, 0L);
				int nIndex = gridEquip.SelectItem.nIndex;
				gridEquip.SelectIndex = nIndex;
				ReadData();
			}
		}
	}

	public void OnClickCloseEquip()
	{
		OnCloseTips();
		gbEquip.SetActive(value: false);
	}

	private string GetSpellEffectDesc(int guid, int spellId)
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

	private void CloseAllPart()
	{
		ShowObj(_Attri, isShow: false);
		ShowObj(_Jinjie, isShow: false);
		ShowObj(_TaoluPart, isShow: false);
		ShowObj(_TalentPart, isShow: false);
	}

	private void InitAttriIdNameDic()
	{
		attriDic = new Dictionary<string, string>();
		string key = "";
		string text = "";
		for (int i = 0; i < 21; i++)
		{
			text = DataManager.GetStringLangById(50000 + i);
			if (!attriDic.ContainsKey(key))
			{
				attriDic.Add(key, text);
			}
			else
			{
				attriDic[text] = text;
			}
		}
		foreach (KeyValuePair<int, Talentprotype> mTemplate in Talentprotype.mTemplateList)
		{
			key = Talentprotype.GetName(mTemplate.Key);
			text = Talentprotype.GetDesc(mTemplate.Key);
			if (!attriDic.ContainsKey(key))
			{
				attriDic.Add(key, text);
			}
			else
			{
				attriDic[text] = text;
			}
		}
	}

	public string GetSearchAttriIdByStr(string str)
	{
		string result = null;
		foreach (KeyValuePair<string, string> item in attriDic)
		{
			if (item.Key == str)
			{
				result = item.Value;
				break;
			}
		}
		return result;
	}

	private void ShowSomePart(bool mbShow)
	{
		iconGang.gameObject.SetActive(mbShow);
		gb_ItemPart.SetActive(mbShow);
	}
}
