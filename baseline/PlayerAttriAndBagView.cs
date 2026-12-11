using System;
using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerAttriAndBagView : MonoBehaviour
{
	private static PlayerAttriAndBagView _instance;

	[HideInInspector]
	public AttriPart attriPart;

	[HideInInspector]
	public Transform bagInAttriObj;

	[HideInInspector]
	public Transform bagInBagObj;

	private bool showAttriPart;

	public Button transformBtn;

	public Button m_wuqiyusheBtn;

	public Button m_wuqiyusheCloseBtn;

	public RectTransform m_wuqiyusheBg;

	public Button mFullScreenCloseBtn;

	public Button mCloseBagTipViewBtn;

	public Button baoWuYuSheFullScreenCloseBtn;

	public Button baoWuYuSheCloseBagTipViewBtn;

	public List<RectTransform> m_WuQiYuSheWeaponTips;

	private ItemEquip.EQUIP_SUBTYPE m_WaitSelectWeaponType;

	public bool isShowYuShe;

	public Button m_baowuyusheBtn;

	public Button m_baowuyusheCloseBtn;

	public RectTransform m_baowuyusheBg;

	public List<RectTransform> m_BaoWuYuSheWeaponTips;

	public Image tip1;

	public Image tip2;

	public GameObject txt_tip;

	public List<Image> shoubingLRTip;

	private ItemEquip.EQUIP_SUBTYPE m_WaitSelectBaoWuType;

	private bool isSetWeapon = true;

	private RectTransform curSelectItem;

	[Header("移动端")]
	public TextMeshProUGUI title;

	public Button equipBtn;

	public Button wuxueBtn;

	public Button growthBtn;

	public Button shortcutsBtn;

	public RectTransform mainRect;

	public RectTransform equiPart;

	public RectTransform equipPrePart;

	public RectTransform equipPrePart2;

	public RectTransform growthPart;

	public RectTransform shortsPart;

	public RectTransform attriRight;

	public RectTransform nameAndchenghao;

	public static PlayerAttriAndBagView Instance => _instance;

	public bool isLearnViewNewOpen { get; set; }

	public bool ShowAttriPart => showAttriPart;

	private void Awake()
	{
		_instance = this;
		attriPart = base.transform.GetChildComponentRecursively<AttriPart>("Attri");
		bagInAttriObj = base.transform.FindChildGameObjectRecursively("PosAttr").transform;
		bagInBagObj = base.transform.FindChildGameObjectRecursively("PosBag").transform;
		Button[] componentsInChildren = base.transform.GetComponentsInChildren<Button>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].onClick.AddListener(OnClickBtnDianJi);
		}
		transformBtn.onClick.AddListener(delegate
		{
			MainUILayer.Instance.FindOrElsePushForm("WeaponTransformView");
		});
		m_wuqiyusheBtn.onClick.AddListener(delegate
		{
			isShowYuShe = true;
			m_wuqiyusheBg.SetActivate(active: true);
			RefreshWuQiYuShe();
			if (AppGame.Instance.m_MobileTest)
			{
				RefreshBaoWuYuShe();
			}
		});
		if (m_wuqiyusheCloseBtn != null)
		{
			m_wuqiyusheCloseBtn.onClick.AddListener(CloseWuQiYuShe);
		}
		if (mFullScreenCloseBtn != null)
		{
			mFullScreenCloseBtn.onClick.AddListener(delegate
			{
				CloseWuQiYuShe();
			});
		}
		if (mCloseBagTipViewBtn != null)
		{
			mCloseBagTipViewBtn.onClick.AddListener(delegate
			{
				mCloseBagTipViewBtn.gameObject.SetActive(value: false);
			});
		}
		if (baoWuYuSheFullScreenCloseBtn != null)
		{
			baoWuYuSheFullScreenCloseBtn.onClick.AddListener(delegate
			{
				isShowYuShe = false;
				m_baowuyusheBg.SetActivate(active: false);
			});
		}
		if (baoWuYuSheCloseBagTipViewBtn != null)
		{
			baoWuYuSheCloseBagTipViewBtn.onClick.AddListener(delegate
			{
				baoWuYuSheCloseBagTipViewBtn.gameObject.SetActive(value: false);
			});
		}
		m_baowuyusheBtn.onClick.AddListener(delegate
		{
			isShowYuShe = true;
			m_baowuyusheBg.SetActivate(active: true);
			RefreshBaoWuYuShe();
		});
		m_baowuyusheCloseBtn.onClick.AddListener(delegate
		{
			isShowYuShe = false;
			m_baowuyusheBg.SetActivate(active: false);
		});
		AddListenerEvent();
	}

	private void OnEnable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
		m_wuqiyusheBg.SetActivate(active: false);
		m_baowuyusheBg.SetActivate(active: false);
		if (mCloseBagTipViewBtn != null)
		{
			mCloseBagTipViewBtn.gameObject.SetActive(value: false);
		}
		if (baoWuYuSheCloseBagTipViewBtn != null)
		{
			baoWuYuSheCloseBagTipViewBtn.gameObject.SetActive(value: false);
		}
	}

	private void OnDisable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
		m_wuqiyusheBg.SetActivate(active: false);
		m_baowuyusheBg.SetActivate(active: false);
	}

	private bool OnEvent(MPEventArgs args)
	{
		if (args.Type == MPETypes.ON_STORAGE_ITEM_CLICKED || args.Type == MPETypes.EquipYuShe)
		{
			if (AppGame.Instance.m_MobileTest && args.Type == MPETypes.ON_STORAGE_ITEM_CLICKED)
			{
				return false;
			}
			if (m_wuqiyusheBg.gameObject.activeSelf)
			{
				if (args.Params[0] is Item item)
				{
					if (AppGame.Instance.m_MobileTest && !isSetWeapon)
					{
						List<Item> presetBaoWuItems = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetPresetBaoWuItems();
						Dictionary<int, Item> dictionary = new Dictionary<int, Item>();
						foreach (Item item3 in presetBaoWuItems)
						{
							int useConditionWeaponType = item3.Proto_NOS().GetUseConditionWeaponType();
							dictionary[useConditionWeaponType] = item3;
						}
						if (dictionary.TryGetValue((int)m_WaitSelectBaoWuType, out var value))
						{
							value.isSetPresetBaoWu = false;
						}
						item.isSetPresetBaoWu = true;
					}
					else
					{
						List<Item> presetWeaponItems = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetPresetWeaponItems();
						Dictionary<int, Item> dictionary2 = new Dictionary<int, Item>();
						foreach (Item item4 in presetWeaponItems)
						{
							dictionary2[(int)item4.GetEquip().subTypeId] = item4;
						}
						if (dictionary2.TryGetValue((int)m_WaitSelectWeaponType, out var value2))
						{
							value2.isSetPresetWeapon = false;
						}
						item.isSetPresetWeapon = true;
					}
				}
				RefreshWuQiYuShe();
				if (AppGame.Instance.m_MobileTest)
				{
					RefreshBaoWuYuShe();
				}
			}
			else if (m_baowuyusheBg.gameObject.activeSelf)
			{
				if (args.Params[0] is Item item2)
				{
					List<Item> presetBaoWuItems2 = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetPresetBaoWuItems();
					Dictionary<int, Item> dictionary3 = new Dictionary<int, Item>();
					foreach (Item item5 in presetBaoWuItems2)
					{
						int useConditionWeaponType2 = item5.Proto_NOS().GetUseConditionWeaponType();
						dictionary3[useConditionWeaponType2] = item5;
					}
					if (dictionary3.TryGetValue((int)m_WaitSelectBaoWuType, out var value3))
					{
						value3.isSetPresetBaoWu = false;
					}
					item2.isSetPresetBaoWu = true;
				}
				RefreshBaoWuYuShe();
			}
		}
		if (args.Type == MPETypes.Switch_Teammate)
		{
			SwitchTeammate();
		}
		else if (args.Type == MPETypes.ITEMDETIALEQUIPUSEBTNCLICK)
		{
			ShowShotcut();
		}
		else if (args.Type == MPETypes.On_REMOVE_ITEM)
		{
			ShowShotcut();
		}
		return true;
	}

	public void CloseWuQiYuShe()
	{
		isShowYuShe = false;
		m_wuqiyusheBg.SetActivate(active: false);
	}

	private void RefreshWuQiYuShe()
	{
		List<Item> presetWeaponItems = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetPresetWeaponItems();
		Dictionary<int, Item> dictionary = new Dictionary<int, Item>();
		foreach (Item item2 in presetWeaponItems)
		{
			if (item2.GetEquip() == null)
			{
				item2.isSetPresetWeapon = false;
			}
			else
			{
				dictionary[(int)item2.GetEquip().subTypeId] = item2;
			}
		}
		for (int i = 0; i <= 5; i++)
		{
			if (i == 4)
			{
				continue;
			}
			RectTransform parent = m_WuQiYuSheWeaponTips[i];
			parent.FindChildCustom<Image>("Select");
			Image component = parent.FindChildCustom<Image>("addIcon");
			Image image = parent.FindChildCustom<Image>("Icon");
			Image Equip0 = parent.FindChildCustom<Image>("Equip0");
			int index = i;
			Equip0.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
			{
				if (mCloseBagTipViewBtn != null)
				{
					mCloseBagTipViewBtn.gameObject.SetActive(value: true);
				}
				m_WaitSelectWeaponType = (ItemEquip.EQUIP_SUBTYPE)index;
				BagTipView bagTipView = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_BAG_TIP_VIEW, "BagTipView") as BagTipView;
				bagTipView.HideItemDetailCompare(alwaysHideItemCompare: true);
				bagTipView.SetFiltrate(Filtrate.Wuqi);
				bagTipView.SetEquipChooseData(ItemEquip.EQUIP_PART.EP_WEAPON, (ItemEquip.EQUIP_SUBTYPE)index);
				if (!AppGame.Instance.m_MobileTest)
				{
					bagTipView.SetHoverToSelectItem(hoverToSelectItem: true);
				}
				bagTipView.ShowBag(PlayerController.Instance.guid, Instance.bagInAttriObj);
				SetEquipState(Equip0.rectTransform);
				bagTipView.SetContentCast(flag: false);
				isSetWeapon = true;
			};
			if (dictionary.ContainsKey(i))
			{
				Item item = dictionary[i];
				component.SetActivate(active: false);
				image.SetActivate(active: true);
				image.sprite = item.Icon_NOS();
				if (!AppGame.Instance.m_MobileTest)
				{
					Equip0.sprite = item.IconBGEquip_NOS();
					continue;
				}
				image.transform.localEulerAngles = new Vector3(0f, 0f, 90f);
				(image.transform as RectTransform).sizeDelta = new Vector2(128f, 179.2f);
			}
			else
			{
				component.SetActivate(active: true);
				image.SetActivate(active: false);
				if (!AppGame.Instance.m_MobileTest)
				{
					Equip0.sprite = Tools.GetEquipBGByQua(0);
				}
			}
		}
	}

	private void RefreshBaoWuYuShe()
	{
		List<Item> presetBaoWuItems = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetPresetBaoWuItems();
		Dictionary<int, Item> dictionary = new Dictionary<int, Item>();
		foreach (Item item2 in presetBaoWuItems)
		{
			int useConditionWeaponType = item2.Proto_NOS().GetUseConditionWeaponType();
			dictionary[useConditionWeaponType] = item2;
		}
		for (int i = 0; i <= 5; i++)
		{
			if (i == 4)
			{
				continue;
			}
			RectTransform parent = m_BaoWuYuSheWeaponTips[i];
			parent.FindChildCustom<Image>("Select");
			Image component = parent.FindChildCustom<Image>("addIcon");
			Image image = parent.FindChildCustom<Image>("Icon");
			Image Equip0 = parent.FindChildCustom<Image>("Equip0");
			int index = i;
			Equip0.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
			{
				if (baoWuYuSheCloseBagTipViewBtn != null)
				{
					baoWuYuSheCloseBagTipViewBtn.gameObject.SetActive(value: true);
				}
				m_WaitSelectBaoWuType = (ItemEquip.EQUIP_SUBTYPE)index;
				BagTipView bagTipView = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_BAG_TIP_VIEW, "BagTipView") as BagTipView;
				bagTipView.HideItemDetailCompare(alwaysHideItemCompare: true);
				bagTipView.SetFiltrate(Filtrate.Wuqi, hasExtra: false, 2);
				bagTipView.SetBaoWuFiltrate(index);
				if (!AppGame.Instance.m_MobileTest)
				{
					bagTipView.SetHoverToSelectItem(hoverToSelectItem: true);
				}
				bagTipView.SetItemDetailLeft(left: true);
				bagTipView.ShowBag(PlayerController.Instance.guid, Instance.bagInAttriObj);
				SetEquipState(Equip0.rectTransform);
				bagTipView.SetContentCast(flag: false);
				isSetWeapon = false;
			};
			if (dictionary.ContainsKey(i))
			{
				Item item = dictionary[i];
				component.SetActivate(active: false);
				image.SetActivate(active: true);
				image.sprite = item.Icon_NOS();
				if (!AppGame.Instance.m_MobileTest)
				{
					Equip0.sprite = item.IconBGEquip_NOS();
				}
				else
				{
					(image.transform as RectTransform).sizeDelta = Vector2.one * 116f;
				}
			}
			else
			{
				component.SetActivate(active: true);
				image.SetActivate(active: false);
				if (!AppGame.Instance.m_MobileTest)
				{
					Equip0.sprite = Tools.GetEquipBGByQua(0);
				}
			}
		}
	}

	private void SetEquipState(RectTransform rect)
	{
		if (curSelectItem != null && rect != curSelectItem)
		{
			curSelectItem.FindChildCustom<Image>("Select").SetActivate(active: false);
		}
		curSelectItem = rect;
		if (curSelectItem != null)
		{
			curSelectItem.FindChildCustom<Image>("Select").SetActivate(active: true);
		}
	}

	public void OnInit(bool initializeAttri)
	{
		AudioController.PlayBtn("system_renwukai");
		base.gameObject.SetActivate(active: true);
		showAttriPart = initializeAttri;
		attriPart.SetActivate(initializeAttri);
		if (initializeAttri)
		{
			attriPart.OnInit(this);
			attriPart.CloseAllTog();
		}
	}

	private void OnClickBtnDianJi()
	{
		AudioController.PlayBtn("system_renwudian");
	}

	public void OnClose()
	{
		attriPart.SetActivate(active: false);
		m_wuqiyusheBg.SetActivate(active: false);
		m_baowuyusheBg.SetActivate(active: false);
		BagTipView bagTipView = MainUILayer.Instance.TopForm() as BagTipView;
		if (bagTipView != null)
		{
			bagTipView.SafeClose();
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}

	public static bool IsInitialized()
	{
		return _instance != null;
	}

	private void SwitchTeammate()
	{
		transformBtn.SetActivate(!LearnViewNew.Instance.isShowNpc);
		m_wuqiyusheBtn.SetActivate(!LearnViewNew.Instance.isShowNpc);
		m_baowuyusheBtn.SetActivate(!LearnViewNew.Instance.isShowNpc && !AppGame.Instance.m_MobileTest);
		isShowYuShe = false;
		m_wuqiyusheBg.SetActivate(active: false);
		m_baowuyusheBg.SetActivate(active: false);
		if (!AppGame.Instance.UseNewJingMaiSystem && LearnViewNew.Instance != null && LearnViewNew.Instance.m_jingmaiGraphView != null)
		{
			LearnViewNew.Instance?.m_jingmaiGraphView.m_JingmaiGraphDetailView.OnClose(mbUseAnim: false);
		}
		attriPart.OnInit(this);
	}

	public bool ProcessEscKey()
	{
		if (m_wuqiyusheBg.gameObject.activeInHierarchy)
		{
			m_wuqiyusheBg.SetActivate(active: false);
			return true;
		}
		if (m_baowuyusheBg.gameObject.activeInHierarchy)
		{
			m_baowuyusheBg.SetActivate(active: false);
			return true;
		}
		return false;
	}

	private void AddListenerEvent()
	{
		if (AppGame.Instance.m_MobileTest)
		{
			equipBtn.onClick.AddListener(delegate
			{
				OnClickForMobile(0);
			});
			wuxueBtn.onClick.AddListener(delegate
			{
				OnClickForMobile(1);
			});
			growthBtn.onClick.AddListener(delegate
			{
				OnClickForMobile(2);
			});
			shortcutsBtn.onClick.AddListener(delegate
			{
				OnClickForMobile(3);
			});
		}
	}

	private void OnClickForMobile(int index)
	{
		LearnViewNew.Instance?.ShowToggleGroup(show: false);
		mainRect.SetActivate(active: false);
		nameAndchenghao.SetActivate(active: false);
		ClosrAllParts();
		LearnViewNew.Instance?.MoveRole(index == 2);
		string text = "";
		switch (index)
		{
		case 0:
			attriRight.SetActivate(active: false);
			equiPart.SetActivate(active: true);
			LearnViewNew.Instance?.ShowRoleImg(show: false);
			equiPart.parent.SetActivate(active: true);
			attriPart.InitEquip();
			text = LocalString.zhuangbei3;
			break;
		case 1:
			LearnViewNew.Instance?.OpenSpellView();
			text = LocalString.wuxue;
			break;
		case 2:
			growthPart.SetActivate(active: true);
			LearnViewNew.Instance?.ShowRoleImg(show: true);
			attriRight.SetActivate(active: false);
			equiPart.parent.SetActivate(active: true);
			nameAndchenghao.SetActivate(active: true);
			attriPart.InitGrowth();
			text = LocalString.growth;
			break;
		case 3:
			shortsPart.SetActivate(active: true);
			LearnViewNew.Instance?.ShowRoleImg(show: false);
			equiPart.parent.SetActivate(active: true);
			text = LocalString.shortcut;
			attriPart.InitShortCut();
			break;
		}
		title.SetLocalText(text);
	}

	private void ClosrAllParts()
	{
		equiPart.SetActivate(active: false);
		equipPrePart.SetActivate(active: false);
		equipPrePart2.SetActivate(active: false);
		growthPart.SetActivate(active: false);
		shortsPart.SetActivate(active: false);
		attriRight.SetActivate(active: false);
	}

	public bool ExitSecondView()
	{
		if (!mainRect.gameObject.activeSelf)
		{
			OpenRoleMain();
			CloseWuQiYuShe();
			return true;
		}
		return false;
	}

	public void OpenRoleMain()
	{
		if (AppGame.Instance.m_MobileTest)
		{
			ShowShotcut();
			LearnViewNew.Instance?.ShowToggleGroup(show: true);
			mainRect.SetActivate(active: true);
			attriRight.SetActivate(active: true);
			LayoutRebuilder.ForceRebuildLayoutImmediate(attriRight.GetChild(0).GetChild(0) as RectTransform);
			equiPart.parent.SetActivate(active: false);
			LearnViewNew.Instance?.ShowRoleImg(show: true);
			LearnViewNew.Instance?.MoveRole(fromGrowth: false);
		}
	}

	private void ShowShotcut()
	{
		if (!AppGame.Instance.m_MobileTest)
		{
			return;
		}
		shortcutsBtn.SetActivate(!LearnViewNew.Instance.isShowNpc);
		if (LearnViewNew.Instance.isShowNpc)
		{
			return;
		}
		Transform transform = shortcutsBtn.transform.FindChildCustom("Shortcut");
		if (MonoSingleton<ShotcutExecuter>.Instance == null)
		{
			return;
		}
		long[][] manager = MonoSingleton<ShotcutExecuter>.Instance.Manager;
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			Transform component = child.FindChildCustom("kuang");
			Image image = child.FindChildCustom<Image>("Icon");
			TextMeshProUGUI textMeshProUGUI = child.FindChildCustom<TextMeshProUGUI>("Amount");
			if (manager[0] == null)
			{
				continue;
			}
			long num = manager[0][i];
			image.SetActivate(num > 0);
			component.SetActivate(num <= 0);
			if (num > 0)
			{
				Item firstItem = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetFirstItem(num, IncEqu: false);
				if (image != null && textMeshProUGUI != null && firstItem != null)
				{
					image.sprite = firstItem.Icon_NOS();
					int itemCount = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(num, IncEqu: false);
					textMeshProUGUI.SetLocalText((itemCount > 99) ? "99+" : itemCount.ToString());
				}
			}
			else
			{
				textMeshProUGUI.SetLocalText("");
			}
		}
	}

	public void CloseMain()
	{
		if (AppGame.Instance.m_MobileTest)
		{
			mainRect.SetActivate(active: false);
		}
	}

	private void Update()
	{
		SwitchTip(!WorldManager.Instance.IsShouBing());
	}

	private void SwitchTip(bool isKey = true)
	{
		if (!AppGame.Instance.m_MobileTest)
		{
			tip1.SetActivate(isKey);
			tip2.SetActivate(!isKey);
			txt_tip.SetActivate(!isKey);
			for (int i = 0; i < shoubingLRTip.Count; i++)
			{
				shoubingLRTip[i].SetActivate(active: false);
			}
		}
	}
}
