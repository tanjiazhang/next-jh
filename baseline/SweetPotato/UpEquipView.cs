using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class UpEquipView : Form
{
	private struct tcUiList
	{
		public Transform listBtnDown;

		public ScrollRect listRect;

		public UIItemGrid listGrid;
	}

	private struct tcUiCombineDetail
	{
		public Transform btnSure;

		public Transform enhanceScrollView;

		public UIItemGrid gridEnhance;

		public Transform materialDetail;

		public UIItemGrid gridMaterial;

		public Transform line1;

		public Transform line2;

		public Transform line3;

		public Transform line4;

		public Transform equip;

		public Transform hp;

		public Transform liLiang;

		public Transform shenFa;

		public Transform genGu;

		public Transform neiLi;

		public Transform weiliMin;

		public Transform weiliMax;

		public Transform combineName;

		public Transform spellName;

		public Transform descDetail;
	}

	private struct tcUiJinglianDetail
	{
		public Transform btnSure;

		public Transform enhanceScrollView;

		public UIItemGrid gridEnhance;

		public Transform materialDetail;

		public UIItemGrid gridMaterial;

		public Transform line1;

		public Transform line2;

		public Transform line3;

		public Transform line4;

		public Transform curDesc;

		public Transform curSpellName;

		public Transform newDesc;

		public Transform newSpellName;
	}

	public ToggleEx toggleCombine;

	public ToggleEx toggleJinlian;

	public GameObject gbBagEmpty;

	public Text textBagEmpty;

	public float listClickDownDist = 100f;

	public int curTuzhiIdCombine;

	public Item curWeaponItem;

	public int curTuzhiIdJinglian;

	public EquipParttypeItemSlot SelectEquip;

	public bool isShowCombine;

	public int curCombineEquipParttypeId;

	private float origHeightPartSlot;

	private float origHeightContent;

	private Transform btnClose;

	private Transform combineNormal;

	private Transform combineChoosed;

	private Transform jinglianNormal;

	private Transform jinglianChoosed;

	private Transform _List;

	private Transform _CombineDetail;

	private Transform _JinglianDetail;

	private Transform _XiangqianDetail;

	private Transform _ChongzhuDetail;

	private Transform _XilianDetail;

	private tcUiList uiList;

	private tcUiCombineDetail uiCombineDetail;

	private tcUiJinglianDetail uiJinglianDetail;

	protected override void Awake()
	{
		base.Awake();
		curCombineEquipParttypeId = 0;
		isShowCombine = false;
		btnClose = base.transform.Find("btnClose");
		btnClose.GetComponent<Button>().onClick.AddListener(delegate
		{
			OnClickClose();
		});
		combineNormal = base.transform.Find("toggleGroup/togglecombine/combinenormal");
		combineChoosed = base.transform.Find("toggleGroup/togglecombine/combinechoosed");
		jinglianNormal = base.transform.Find("toggleGroup/togglejinglian/jingliannormal");
		jinglianChoosed = base.transform.Find("toggleGroup/togglejinglian/jinglianchoosed");
		_XiangqianDetail = base.transform.Find("xiangqianDetail");
		_XilianDetail = base.transform.Find("xilianDetail");
		_ChongzhuDetail = base.transform.Find("chongzhuDetail");
		_List = base.transform.Find("list");
		_CombineDetail = base.transform.Find("combineDetail");
		_JinglianDetail = base.transform.Find("jinglianDetail");
		uiList = default(tcUiList);
		uiCombineDetail = default(tcUiCombineDetail);
		uiJinglianDetail = default(tcUiJinglianDetail);
		InitList();
		InitCombineDetail();
		InitJinglianDetail();
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		curCombineEquipParttypeId = 1;
		isShowCombine = false;
		toggleCombine.group.SetAllToggleExsOff();
		toggleCombine.isOn = true;
		OnClickShowCombine();
	}

	protected override bool OnMPEventHandler(MPEventArgs args)
	{
		if (base.OnMPEventHandler(args))
		{
			if (args.Type == MPETypes.DAZAO_RESULT)
			{
				bool flag = (int)args.Params[1] != 0;
				switch ((DaZaoType)args.Params[0])
				{
				case DaZaoType.DZT_DUAN_ZAO:
					if (flag)
					{
						OnFinishCombine(flag, (int)args.Params[2]);
					}
					else
					{
						OnFinishCombine(flag);
					}
					break;
				case DaZaoType.DZT_JING_LIAN:
					OnFinishJinglian(flag);
					break;
				}
			}
			return true;
		}
		return false;
	}

	public void ShowEquipCombineSubtype(int parttypeId, bool mbShow)
	{
		EquipParttypeItemSlot equipParttype = GetEquipParttype(parttypeId);
		if (!(equipParttype == null))
		{
			curCombineEquipParttypeId = parttypeId;
			equipParttype.itemData.mbexpand = mbShow;
			UIItemGrid component = equipParttype.transform.Find("subgrid").GetComponent<UIItemGrid>();
			RectTransform component2 = component.GetComponent<RectTransform>();
			RectTransform component3 = equipParttype.GetComponent<RectTransform>();
			RectTransform component4 = uiList.listGrid.GetComponent<RectTransform>();
			if (mbShow)
			{
				float y = 0f - component2.anchoredPosition.y + component2.rect.height;
				component3.sizeDelta = new Vector2(component3.sizeDelta.x, y);
				component4.sizeDelta = new Vector2(component4.sizeDelta.x, component4.sizeDelta.y + component2.rect.height);
			}
			else
			{
				component3.sizeDelta = new Vector2(component3.sizeDelta.x, origHeightPartSlot);
				component4.sizeDelta = new Vector2(component4.sizeDelta.x, origHeightContent);
			}
			ShowObj(component.transform, mbShow);
		}
	}

	private void HideEquipJinglianSubtype(Item weaponItem)
	{
		EquipParttypeItemSlot weapon = GetWeapon(weaponItem);
		if (!(weapon == null))
		{
			UIItemGrid component = weapon.transform.Find("subgrid").GetComponent<UIItemGrid>();
			RectTransform component2 = weapon.GetComponent<RectTransform>();
			uiList.listGrid.GetComponent<RectTransform>();
			component2.sizeDelta = new Vector2(component2.sizeDelta.x, origHeightPartSlot);
			ShowObj(component.transform, isShow: false);
		}
	}

	private EquipParttypeItemSlot GetEquipParttype(int parttypeId)
	{
		EquipParttypeItemSlot result = null;
		EquipParttypeItemSlot[] componentsInChildren = uiList.listGrid.GetComponentsInChildren<EquipParttypeItemSlot>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i].itemData.equipParttypeId == parttypeId)
			{
				result = componentsInChildren[i];
				break;
			}
		}
		return result;
	}

	private EquipSubtypeItemSlot GetEquipSubtype(int parttypeId, int subtypeId)
	{
		EquipParttypeItemSlot equipParttypeItemSlot = null;
		EquipSubtypeItemSlot result = null;
		equipParttypeItemSlot = GetEquipParttype(parttypeId);
		if (equipParttypeItemSlot == null)
		{
			return result;
		}
		EquipSubtypeItemSlot[] componentsInChildren = equipParttypeItemSlot.transform.Find("subgrid").GetComponent<UIItemGrid>().GetComponentsInChildren<EquipSubtypeItemSlot>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i].itemData.equipSubtypeId == subtypeId)
			{
				result = componentsInChildren[i];
				break;
			}
		}
		return result;
	}

	private EquipParttypeItemSlot GetWeapon(Item weaponItem)
	{
		EquipParttypeItemSlot result = null;
		EquipParttypeItemSlot[] componentsInChildren = uiList.listGrid.GetComponentsInChildren<EquipParttypeItemSlot>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i].itemData.weaponItem.GetSlot() == weaponItem.GetSlot())
			{
				result = componentsInChildren[i];
				break;
			}
		}
		return result;
	}

	private EquipUpEnhanceItemSlot GetTuzhi(int tuzhiId)
	{
		EquipUpEnhanceItemSlot result = null;
		EquipUpEnhanceItemSlot[] array = ((!isShowCombine) ? uiJinglianDetail.gridEnhance.GetComponentsInChildren<EquipUpEnhanceItemSlot>() : uiCombineDetail.gridEnhance.GetComponentsInChildren<EquipUpEnhanceItemSlot>());
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].itemData.tuzhiId == tuzhiId)
			{
				result = array[i];
				break;
			}
		}
		return result;
	}

	private void ClickEquipParttype(int parttypeId)
	{
		EquipParttypeItemSlot equipParttype = GetEquipParttype(parttypeId);
		if (!(equipParttype == null))
		{
			equipParttype.OnClickItemWithoutSound();
		}
	}

	public void ClickEquipSubtype(int parttypeId, int subtypeId)
	{
		EquipSubtypeItemSlot equipSubtype = GetEquipSubtype(parttypeId, subtypeId);
		if (!(equipSubtype == null))
		{
			equipSubtype.OnClickItemWithoutSound();
		}
	}

	private void ClickWeapon(Item weaponItem)
	{
		EquipParttypeItemSlot weapon = GetWeapon(weaponItem);
		if (!(weapon == null))
		{
			SetCurClickWeapon(weaponItem);
			weapon.OnClickItemWithoutSound();
		}
	}

	public void SetCurClickWeapon(Item weaponItem)
	{
		curWeaponItem = weaponItem;
	}

	public void UpdateCombineTuzhi(int tuzhiId, bool mbShadow)
	{
	}

	public void UpdateJinglianTuzhi(int tuzhiId, bool mbShadow)
	{
	}

	private void RefreshJinglianDesc()
	{
	}

	private void RefreshCombineMaterial(int tuzhiId, bool mbShow = true)
	{
	}

	private void RefreshJinglianMaterial(int tuzhiId, bool mbShow = true)
	{
	}

	private void InitList()
	{
		uiList.listBtnDown = base.transform.Find("list/downBtn");
		uiList.listBtnDown.GetComponent<Button>().onClick.AddListener(delegate
		{
			OnClickListBtnDown();
		});
		uiList.listRect = base.transform.Find("list/ScrollView").GetComponent<ScrollRect>();
		uiList.listGrid = base.transform.Find("list/ScrollView/Viewport/Content").GetComponent<UIItemGrid>();
		origHeightContent = uiList.listGrid.GetComponent<RectTransform>().sizeDelta.y;
		ShowObj(_List, isShow: false);
	}

	private void InitCombineDetail()
	{
		uiCombineDetail.btnSure = _CombineDetail.Find("btnSure");
		uiCombineDetail.btnSure.GetComponent<Button>().onClick.AddListener(delegate
		{
			OnStartCombine();
		});
		uiCombineDetail.enhanceScrollView = _CombineDetail.Find("EnhanceScrollView");
		uiCombineDetail.gridEnhance = uiCombineDetail.enhanceScrollView.Find("viewMask/Content").GetComponent<UIItemGrid>();
		uiCombineDetail.materialDetail = _CombineDetail.Find("materialDetail");
		uiCombineDetail.gridMaterial = uiCombineDetail.materialDetail.Find("materialgrid").GetComponent<UIItemGrid>();
		uiCombineDetail.line1 = uiCombineDetail.materialDetail.Find("line1");
		uiCombineDetail.line2 = uiCombineDetail.materialDetail.Find("line2");
		uiCombineDetail.line3 = uiCombineDetail.materialDetail.Find("line3");
		uiCombineDetail.line4 = uiCombineDetail.materialDetail.Find("line4");
		uiCombineDetail.equip = _CombineDetail.Find("equip");
		uiCombineDetail.hp = uiCombineDetail.equip.Find("attri/grid/hp");
		uiCombineDetail.liLiang = uiCombineDetail.equip.Find("attri/grid/liLiang");
		uiCombineDetail.shenFa = uiCombineDetail.equip.Find("attri/grid/shenFa");
		uiCombineDetail.genGu = uiCombineDetail.equip.Find("attri/grid/genGu");
		uiCombineDetail.neiLi = uiCombineDetail.equip.Find("attri/grid/neiLi");
		uiCombineDetail.weiliMin = uiCombineDetail.equip.Find("attri/grid/weiliMin");
		uiCombineDetail.weiliMax = uiCombineDetail.equip.Find("attri/grid/weiliMax");
		uiCombineDetail.combineName = uiCombineDetail.equip.Find("name");
		uiCombineDetail.spellName = uiCombineDetail.equip.Find("spell/spellname");
		uiCombineDetail.descDetail = uiCombineDetail.equip.Find("desc/descdetail");
		ShowObj(_CombineDetail, isShow: false);
	}

	private void InitJinglianDetail()
	{
		uiJinglianDetail.btnSure = _JinglianDetail.Find("btnSure");
		uiJinglianDetail.btnSure.GetComponent<Button>().onClick.AddListener(delegate
		{
			OnStartJinglian();
		});
		uiJinglianDetail.enhanceScrollView = _JinglianDetail.Find("EnhanceScrollView");
		uiJinglianDetail.gridEnhance = uiJinglianDetail.enhanceScrollView.Find("viewMask/Content").GetComponent<UIItemGrid>();
		uiJinglianDetail.materialDetail = _JinglianDetail.Find("materialDetail");
		uiJinglianDetail.gridMaterial = uiJinglianDetail.materialDetail.Find("materialgrid").GetComponent<UIItemGrid>();
		uiJinglianDetail.line1 = uiJinglianDetail.materialDetail.Find("line1");
		uiJinglianDetail.line2 = uiJinglianDetail.materialDetail.Find("line2");
		uiJinglianDetail.line3 = uiJinglianDetail.materialDetail.Find("line3");
		uiJinglianDetail.line4 = uiJinglianDetail.materialDetail.Find("line4");
		uiJinglianDetail.curDesc = _JinglianDetail.Find("curDesc");
		uiJinglianDetail.curSpellName = uiJinglianDetail.curDesc.Find("spell/spellname");
		uiJinglianDetail.newDesc = _JinglianDetail.Find("newDesc");
		uiJinglianDetail.newSpellName = uiJinglianDetail.newDesc.Find("spell/spellname");
		ShowObj(_JinglianDetail, isShow: false);
	}

	public void OnClickShowCombine()
	{
	}

	public void OnClickShowJinglian()
	{
		ShowEquipCombineSubtype(curCombineEquipParttypeId, mbShow: false);
		isShowCombine = false;
		ShowObj(combineNormal, isShow: true);
		ShowObj(combineChoosed, isShow: false);
		ShowObj(jinglianNormal, isShow: false);
		ShowObj(jinglianChoosed, isShow: true);
		ShowObj(_List, isShow: true);
		ShowObj(_CombineDetail, isShow: false);
		ShowObj(_XiangqianDetail, isShow: false);
		ShowObj(_ChongzhuDetail, isShow: false);
		ShowObj(gbBagEmpty.transform, isShow: false);
		ShowObj(_XilianDetail, isShow: false);
		List<Item> weaponItemList = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetWeaponItemList();
		if (weaponItemList.Count == 0)
		{
			ShowObj(_List, isShow: false);
			ShowObj(_JinglianDetail, isShow: false);
			return;
		}
		List<UIItemData> list = new List<UIItemData>();
		for (int i = 0; i < weaponItemList.Count; i++)
		{
			EquipParttypeItemData equipParttypeItemData = new EquipParttypeItemData();
			equipParttypeItemData.weaponItem = weaponItemList[i];
			equipParttypeItemData.name = ItemPrototype.GetNameStr(equipParttypeItemData.weaponItem.GetItemPro());
			list.Add(equipParttypeItemData);
		}
		uiList.listGrid.DataProvider = list;
		for (int j = 0; j < weaponItemList.Count; j++)
		{
			HideEquipJinglianSubtype(weaponItemList[j]);
		}
		ShowObj(_JinglianDetail, isShow: true);
		ClickWeapon(weaponItemList[0]);
		OnUpdateJinglian();
	}

	public void OnClickShowXiangQian()
	{
		isShowCombine = false;
		ShowEquipCombineSubtype(curCombineEquipParttypeId, mbShow: false);
		ShowObj(gbBagEmpty.transform, isShow: false);
		ShowObj(combineNormal, isShow: true);
		ShowObj(combineChoosed, isShow: false);
		ShowObj(jinglianNormal, isShow: true);
		ShowObj(jinglianChoosed, isShow: false);
		ShowObj(_List, isShow: true);
		ShowObj(_CombineDetail, isShow: false);
		ShowObj(_JinglianDetail, isShow: false);
		ShowObj(_XiangqianDetail, isShow: true);
		ShowObj(_ChongzhuDetail, isShow: false);
		ShowObj(_XilianDetail, isShow: false);
		List<Item> equipItemList = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetEquipItemList();
		if (equipItemList.Count == 0)
		{
			ShowObj(_List, isShow: false);
			ShowObj(_XiangqianDetail, isShow: false);
			return;
		}
		List<UIItemData> list = new List<UIItemData>();
		for (int i = 0; i < equipItemList.Count; i++)
		{
			EquipParttypeItemData equipParttypeItemData = new EquipParttypeItemData();
			equipParttypeItemData.weaponItem = equipItemList[i];
			equipParttypeItemData.name = ItemPrototype.GetNameStr(equipParttypeItemData.weaponItem.GetItemPro());
			list.Add(equipParttypeItemData);
		}
		uiList.listGrid.DataProvider = list;
		for (int j = 0; j < equipItemList.Count; j++)
		{
			HideEquipJinglianSubtype(equipItemList[j]);
		}
		ShowObj(_XiangqianDetail, isShow: true);
		ClickWeapon(equipItemList[0]);
	}

	public void OnClickShowChongZhu()
	{
		isShowCombine = false;
		ShowObj(gbBagEmpty.transform, isShow: false);
		ShowEquipCombineSubtype(curCombineEquipParttypeId, mbShow: false);
		ShowObj(gbBagEmpty.transform, isShow: false);
		ShowObj(combineNormal, isShow: true);
		ShowObj(combineChoosed, isShow: false);
		ShowObj(jinglianNormal, isShow: true);
		ShowObj(jinglianChoosed, isShow: false);
		ShowObj(_List, isShow: true);
		ShowObj(_CombineDetail, isShow: false);
		ShowObj(_JinglianDetail, isShow: false);
		ShowObj(_XiangqianDetail, isShow: false);
		ShowObj(_XilianDetail, isShow: false);
		ShowObj(_ChongzhuDetail, isShow: true);
		List<UIItemData> list = new List<UIItemData>();
		EquipParttypeItemData equipParttypeItemData = new EquipParttypeItemData();
		EquipParttypeItemData equipParttypeItemData2 = new EquipParttypeItemData();
		equipParttypeItemData.name = "武器";
		equipParttypeItemData2.name = "其他装备";
		list.Add(equipParttypeItemData);
		list.Add(equipParttypeItemData2);
		uiList.listGrid.DataProvider = list;
		base.transform.Find("list/ScrollView/Viewport/Content").GetChild(0).GetComponent<EquipParttypeItemSlot>()
			.OnClickItemWithoutSound();
	}

	public void OnClickShowXiLian()
	{
		isShowCombine = false;
		ShowEquipCombineSubtype(curCombineEquipParttypeId, mbShow: false);
		ShowObj(gbBagEmpty.transform, isShow: false);
		ShowObj(combineNormal, isShow: true);
		ShowObj(combineChoosed, isShow: false);
		ShowObj(jinglianNormal, isShow: true);
		ShowObj(jinglianChoosed, isShow: false);
		ShowObj(_List, isShow: true);
		ShowObj(_CombineDetail, isShow: false);
		ShowObj(_JinglianDetail, isShow: false);
		ShowObj(_XiangqianDetail, isShow: false);
		ShowObj(_ChongzhuDetail, isShow: false);
		ShowObj(_XilianDetail, isShow: true);
		List<UIItemData> list = new List<UIItemData>();
		EquipParttypeItemData equipParttypeItemData = new EquipParttypeItemData();
		EquipParttypeItemData equipParttypeItemData2 = new EquipParttypeItemData();
		equipParttypeItemData.name = "武器";
		equipParttypeItemData2.name = "防具";
		list.Add(equipParttypeItemData);
		list.Add(equipParttypeItemData2);
		uiList.listGrid.DataProvider = list;
		base.transform.Find("list/ScrollView/Viewport/Content").GetChild(0).GetComponent<EquipParttypeItemSlot>()
			.OnClickItemWithoutSound();
	}

	private void OnClickListBtnDown()
	{
		float verticalNormalizedPosition = uiList.listRect.verticalNormalizedPosition;
		verticalNormalizedPosition = Mathf.Min(Mathf.Max(0f, verticalNormalizedPosition), 1f);
		float y = uiList.listGrid.GetComponent<RectTransform>().sizeDelta.y;
		verticalNormalizedPosition -= listClickDownDist / y;
		verticalNormalizedPosition = Mathf.Min(Mathf.Max(0f, verticalNormalizedPosition), 1f);
		uiList.listRect.verticalNormalizedPosition = verticalNormalizedPosition;
	}

	public void OnUpdateCombine(int parttypeId, int subtypeId)
	{
	}

	private void OnStartCombine()
	{
		if (WorldManager.Instance.m_PlayerEntity.m_itemStorage.CheckCombineCondition(curTuzhiIdCombine))
		{
			DaZaoViewNew obj = MainUILayer.Instance.PushForm("DaZaoViewNew") as DaZaoViewNew;
			obj.curTuzhiId = curTuzhiIdCombine;
			obj.DaZao = DaZaoType.DZT_DUAN_ZAO;
		}
		else
		{
			HintUILayer.Instance.PopMsgBox(LocalString.nomaterial);
		}
	}

	public void OnFinishCombine(bool mbSuccess, int weili = 0)
	{
	}

	public void OnUpdateJinglian()
	{
	}

	private void OnStartJinglian()
	{
		if (curWeaponItem != null)
		{
			if (WorldManager.Instance.m_PlayerEntity.m_itemStorage.CheckJinglianCondition(curWeaponItem.GetSlot(), curTuzhiIdJinglian))
			{
				DaZaoViewNew obj = MainUILayer.Instance.PushForm("DaZaoViewNew") as DaZaoViewNew;
				obj.curTuzhiId = curTuzhiIdJinglian;
				obj.curJinglianWeaponItem = curWeaponItem;
				obj.DaZao = DaZaoType.DZT_JING_LIAN;
			}
			else
			{
				HintUILayer.Instance.PopMsgBox(LocalString.nomaterial);
			}
		}
		else
		{
			HintUILayer.Instance.PopMsgBox(LocalString.selectweapon2);
		}
	}

	public void OnFinishJinglian(bool mbSuccess)
	{
	}

	public void OnCloseCombineDetail()
	{
		ShowObj(_CombineDetail, isShow: false);
	}

	public void OnCloseJinglianDetail()
	{
		ShowObj(_JinglianDetail, isShow: false);
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_UP_EQUIP;
	}

	private void OnClickClose()
	{
		SafeClose();
	}

	public override bool SafeClose()
	{
		SpellTip spellTip = HintUILayer.Instance.GetFormFromStack(FormType.FORM_TYPE_SPELL_TIP) as SpellTip;
		if (spellTip != null && !spellTip.IsClosed())
		{
			SpellTip.Instance.OnClickClose();
		}
		ShowEquipCombineSubtype(curCombineEquipParttypeId, mbShow: false);
		return base.SafeClose();
	}

	public void OnClickScreen()
	{
		SpellTip spellTip = HintUILayer.Instance.GetFormFromStack(FormType.FORM_TYPE_SPELL_TIP) as SpellTip;
		if (spellTip != null && !spellTip.IsClosed())
		{
			SpellTip.Instance.OnClickClose();
		}
	}
}
