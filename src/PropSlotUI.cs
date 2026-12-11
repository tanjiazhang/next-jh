using System;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PropSlotUI : MonoBehaviour
{
	public Button btn_Self;

	public Image img_Itembg;

	public Image img_Item;

	public TextMeshProUGUI txt_Count;

	public AssisantType AssisantType;

	public FishArtistry fishArtistry;

	public bool useOldBag;

	private int selfIndex;

	public Item item;

	private Transform go_Add;

	public bool m_IsXingFa;

	public long m_XinFaId;

	public bool m_IsFish;

	public bool m_IsYuGan;

	public Item Item
	{
		get
		{
			return item;
		}
		set
		{
			if (item != null || item != value)
			{
				item = value;
				CheckItemChange();
			}
		}
	}

	private void Awake()
	{
		go_Add = base.transform.Find("Img_Add");
	}

	private void Start()
	{
		btn_Self.onClick.AddListener(OnClicked);
	}

	private void CheckItemChange()
	{
		if (m_IsFish)
		{
			if (fishArtistry.xYindao.m_yindaoIndex == 2)
			{
				fishArtistry.xYindao.OnNextYindao();
			}
		}
		else if (m_IsYuGan && fishArtistry.xYindao.m_yindaoIndex == 1)
		{
			fishArtistry.xYindao.OnNextYindao();
		}
	}

	public void SetItem(Item SetItem)
	{
		Item = SetItem;
		RefreshUI(item, fish: false);
	}

	public void OnClicked()
	{
		if (m_IsXingFa)
		{
			CommonTipView obj = HintUILayer.Instance.FindOrElsePushForm("CommonTipView") as CommonTipView;
			obj.OnShowXinfaSelect(new ChooseItemData
			{
				chooseItemFromType = ChooseItemFromType.MiJi
			}, base.transform.position);
			obj.gbXinfaPart.GetComponent<RectTransform>().anchoredPosition = new Vector2(-405f, -40f);
			MPEventManager instance = MPEventManager.Instance;
			instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
			MPEventManager instance2 = MPEventManager.Instance;
			instance2.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance2.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
			return;
		}
		ChooseItemData chooseItemData = new ChooseItemData();
		chooseItemData.assisantType = AssisantType;
		if (useOldBag)
		{
			BagTipView bagTipView = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_BAG_TIP_VIEW, "BagTipView") as BagTipView;
			bagTipView.SetJingMaiChooseData(chooseItemData);
			int subtype = 0;
			Filtrate filtrate = Filtrate.Cailiao;
			if (AssisantType == AssisantType.XiLian)
			{
				bagTipView.SetItemTypeChooseData(ItemPrototype._CLASS.C_MATERIAL, ItemPrototype._SUB_CLASS.SC_SPECIAL_ADDWORD);
				filtrate = Filtrate.Xiulian;
			}
			else if (AssisantType == AssisantType.XiLianOther)
			{
				bagTipView.SetItemTypeChooseData(ItemPrototype._CLASS.C_MATERIAL, ItemPrototype._SUB_CLASS.SC_CHENGHAO);
			}
			if (m_IsFish)
			{
				if (MonoSingleton<PropSlotUIKit>.Instance.Props[1].Item == null)
				{
					Tools.ShowItemUsedPop(LocalString.xianrod3);
					bagTipView.CloseBag();
					return;
				}
				subtype = 2;
				filtrate = Filtrate.Renwudaoju;
				chooseItemData = new ChooseItemData();
				chooseItemData.assisantType = AssisantType;
				bagTipView.SetFishChooseData(chooseItemData);
			}
			if (m_IsYuGan)
			{
				chooseItemData = new ChooseItemData();
				filtrate = Filtrate.Cailiao;
				chooseItemData.assisantType = AssisantType;
				bagTipView.SetFishRodChooseData(chooseItemData);
				subtype = 1;
			}
			if (MonoSingleton<PropSlotUIKit>.Instance.showBag)
			{
				bagTipView.CloseBag();
				MonoSingleton<PropSlotUIKit>.Instance.showBag = false;
				MonoSingleton<PropSlotUIKit>.Instance.ClearAllEvent();
				return;
			}
			MonoSingleton<PropSlotUIKit>.Instance.showBag = true;
			MPEventManager instance3 = MPEventManager.Instance;
			instance3.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance3.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
			MPEventManager instance4 = MPEventManager.Instance;
			instance4.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance4.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
			CommonTipView commonTipView = FormManager.Instance.FindStack("CommonTipView") as CommonTipView;
			if (commonTipView != null)
			{
				commonTipView.CloseXinfaSelect();
				commonTipView.Close();
			}
			bagTipView.SetFiltrate(filtrate, hasExtra: false, subtype);
			bagTipView.SetHoverToSelectItem(hoverToSelectItem: true);
			bagTipView.ShowBag(PlayerController.Instance.guid, Vector2.zero, autoSelect: false);
			bagTipView.SetContentPos(new Vector2(-343f, -50f));
			bagTipView.OnChooseItemCallBack = delegate(BagNewNewItemUI item)
			{
				Item = item.data;
				ClearEvent();
				RefreshUI(this.item);
				bagTipView.SafeClose();
			};
			return;
		}
		MaterialSelectView selectView = MainUILayer.Instance.FindOrElsePushForm("MaterialSelectView") as MaterialSelectView;
		selectView.SetJingMaiChooseData(chooseItemData);
		int subtype2 = 0;
		Filtrate filtrate2 = Filtrate.Cailiao;
		if (AssisantType == AssisantType.XiLian)
		{
			selectView.SetItemTypeChooseData(ItemPrototype._CLASS.C_MATERIAL, ItemPrototype._SUB_CLASS.SC_SPECIAL_ADDWORD);
			filtrate2 = Filtrate.Xiulian;
		}
		else if (AssisantType == AssisantType.XiLianOther)
		{
			selectView.SetItemTypeChooseData(ItemPrototype._CLASS.C_MATERIAL, ItemPrototype._SUB_CLASS.SC_CHENGHAO);
		}
		if (m_IsFish)
		{
			if (MonoSingleton<PropSlotUIKit>.Instance.Props[1].Item == null)
			{
				Tools.ShowItemUsedPop(LocalString.xianrod3);
				selectView.OnClickClose();
				return;
			}
			subtype2 = 2;
			filtrate2 = Filtrate.Renwudaoju;
			chooseItemData = new ChooseItemData();
			chooseItemData.assisantType = AssisantType;
			selectView.SetFishChooseData(chooseItemData);
		}
		if (m_IsYuGan)
		{
			chooseItemData = new ChooseItemData();
			filtrate2 = Filtrate.Cailiao;
			chooseItemData.assisantType = AssisantType;
			selectView.SetFishRodChooseData(chooseItemData);
			subtype2 = 1;
		}
		MPEventManager instance5 = MPEventManager.Instance;
		instance5.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance5.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
		MPEventManager instance6 = MPEventManager.Instance;
		instance6.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance6.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
		CommonTipView commonTipView2 = FormManager.Instance.FindStack("CommonTipView") as CommonTipView;
		if (commonTipView2 != null)
		{
			commonTipView2.CloseXinfaSelect();
			commonTipView2.Close();
		}
		selectView.SetFiltrate(filtrate2, hasExtra: false, subtype2);
		selectView.SetShowType();
		selectView.ShowBag();
		selectView.OnChooseItemCallBack = delegate(Item item, int num)
		{
			Item = item;
			ClearEvent();
			RefreshUI(this.item);
			selectView.SafeClose();
		};
	}

	private bool OnEvent(MPEventArgs args)
	{
		if (args.Type == MPETypes.ON_ClickAssisantXinfa)
		{
			m_XinFaId = (long)args.Params[0];
			ClearEvent();
			RefreshUI(item);
			(HintUILayer.Instance.FindOrElsePushForm("CommonTipView") as CommonTipView).Close();
		}
		return true;
	}

	public void SetIndex(int index)
	{
		selfIndex = index;
	}

	public void RefreshUI(UIItemData data = null, bool fish = true)
	{
		if (m_IsXingFa)
		{
			if (m_XinFaId > 0)
			{
				img_Item.SetActivate(active: true);
				SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(m_XinFaId);
				img_Item.sprite = Tools.GetIconSprite(IconType.IT_SPELL, spellProtype.icon);
			}
			else
			{
				img_Item.SetActivate(active: false);
			}
			return;
		}
		if (data != null)
		{
			Item = data as Item;
			img_Itembg.sprite = item.IconBGNotEquip_NOS();
			img_Item.sprite = item.Icon_NOS();
			txt_Count.SetLocalText(item.Name_NOS);
		}
		else
		{
			Item = null;
		}
		img_Itembg.gameObject.SetActive(data != null);
		go_Add.SetActivate(data == null);
		Singleton<EventManager>.Instance.DispatchEvent(EventName.OnCommonPropSlotUIRefresh, item);
		bool yugan = false;
		if (item != null && item.Proto_NOS().type == 4 && item.Proto_NOS().subType == 10)
		{
			yugan = true;
		}
		if (fish)
		{
			fishArtistry?.OnRefreshItem();
			fishArtistry?.OnRefreshBaitsCount(isInit: true, yugan);
		}
		MonoSingleton<PropSlotUIKit>.Instance.showBag = false;
	}

	public void ClearEvent()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
	}
}
