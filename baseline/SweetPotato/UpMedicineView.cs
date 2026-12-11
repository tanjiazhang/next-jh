using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class UpMedicineView : Form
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

		public Transform detail;

		public Text nameText;

		public Text descText;

		public Text attriText;

		public UIItemGrid gridEffect;
	}

	public float listClickDownDist = 100f;

	public int curTuzhiIdCombine;

	public GameObject gbBagEmpty;

	public int curCombineEquipParttypeId;

	private float origHeightPartSlot;

	private float origHeightContent;

	private Transform btnClose;

	private Transform _List;

	private Transform _CombineDetail;

	private tcUiList uiList;

	private tcUiCombineDetail uiCombineDetail;

	protected override void Awake()
	{
		base.Awake();
		curCombineEquipParttypeId = 0;
		btnClose = base.transform.Find("btnClose");
		btnClose.GetComponent<Button>().onClick.AddListener(delegate
		{
			OnClickClose();
		});
		_List = base.transform.Find("list");
		_CombineDetail = base.transform.Find("combineDetail");
		uiList = default(tcUiList);
		uiCombineDetail = default(tcUiCombineDetail);
		InitList();
		InitCombineDetail();
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		curCombineEquipParttypeId = 0;
		OnClickShowCombine();
	}

	protected override bool OnMPEventHandler(MPEventArgs args)
	{
		if (base.OnMPEventHandler(args))
		{
			if (args.Type == MPETypes.DAZAO_RESULT && (DaZaoType)args.Params[0] == DaZaoType.DZT_MEDICINE)
			{
				bool mbSuccess = (int)args.Params[1] != 0;
				OnFinishCombine(mbSuccess);
			}
			return true;
		}
		return false;
	}

	public void ShowEquipCombineSubtype(int parttypeId, bool mbShow)
	{
		MedicineParttypeItemSlot equipParttype = GetEquipParttype(parttypeId);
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

	private MedicineParttypeItemSlot GetEquipParttype(int parttypeId)
	{
		MedicineParttypeItemSlot result = null;
		MedicineParttypeItemSlot[] componentsInChildren = uiList.listGrid.GetComponentsInChildren<MedicineParttypeItemSlot>();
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

	private MedicineSubtypeItemSlot GetEquipSubtype(int parttypeId, int subtypeId)
	{
		MedicineParttypeItemSlot medicineParttypeItemSlot = null;
		MedicineSubtypeItemSlot result = null;
		medicineParttypeItemSlot = GetEquipParttype(parttypeId);
		if (medicineParttypeItemSlot == null)
		{
			return result;
		}
		MedicineSubtypeItemSlot[] componentsInChildren = medicineParttypeItemSlot.transform.Find("subgrid").GetComponent<UIItemGrid>().GetComponentsInChildren<MedicineSubtypeItemSlot>();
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

	private MedicineUpEnhanceItemSlot GetTuzhi(int tuzhiId)
	{
		MedicineUpEnhanceItemSlot result = null;
		MedicineUpEnhanceItemSlot[] componentsInChildren = uiCombineDetail.gridEnhance.GetComponentsInChildren<MedicineUpEnhanceItemSlot>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i].itemData.tuzhiId == tuzhiId)
			{
				result = componentsInChildren[i];
				break;
			}
		}
		return result;
	}

	private void ClickEquipParttype(int parttypeId)
	{
		MedicineParttypeItemSlot equipParttype = GetEquipParttype(parttypeId);
		if (!(equipParttype == null))
		{
			equipParttype.OnClickItemWithoutSound();
		}
	}

	public void ClickEquipSubtype(int parttypeId, int subtypeId)
	{
		MedicineSubtypeItemSlot equipSubtype = GetEquipSubtype(parttypeId, subtypeId);
		if (!(equipSubtype == null))
		{
			equipSubtype.OnClickItemWithoutSound();
		}
	}

	public void UpdateCombineTuzhi(int tuzhiId, bool mbShadow)
	{
	}

	private void RefreshCombineMaterial(int tuzhiId, bool mbShow = true)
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
		uiCombineDetail.detail = _CombineDetail.Find("Righttop/gbItemAttri");
		uiCombineDetail.nameText = uiCombineDetail.detail.Find("name").GetComponent<Text>();
		uiCombineDetail.descText = uiCombineDetail.detail.Find("des").GetComponent<Text>();
		uiCombineDetail.attriText = uiCombineDetail.detail.Find("attri").GetComponent<Text>();
		uiCombineDetail.gridEffect = uiCombineDetail.detail.Find("spellUpDetail/grid/effectGrid").GetComponent<UIItemGrid>();
		ShowObj(_CombineDetail, isShow: false);
	}

	public void OnClickShowCombine()
	{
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
			obj.DaZao = DaZaoType.DZT_MEDICINE;
		}
		else
		{
			HintUILayer.Instance.PopMsgBox(LocalString.nodrug);
		}
	}

	public void OnFinishCombine(bool mbSuccess)
	{
	}

	public void OnCloseCombineDetail()
	{
		ShowObj(_CombineDetail, isShow: false);
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_UP_MEDICINE;
	}

	private void OnClickClose()
	{
		SpellTip spellTip = HintUILayer.Instance.GetFormFromStack(FormType.FORM_TYPE_SPELL_TIP) as SpellTip;
		if (spellTip != null && !spellTip.IsClosed())
		{
			SpellTip.Instance.OnClickClose();
		}
		ShowEquipCombineSubtype(curCombineEquipParttypeId, mbShow: false);
		Close();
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
