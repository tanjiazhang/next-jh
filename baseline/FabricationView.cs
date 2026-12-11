using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FabricationView : Form
{
	public enum Fabrication
	{
		Delegate,
		SelfMake
	}

	public class FabricateMaterialData : UIItemData
	{
		public long itemid;

		public int amount;

		public bool isMain;

		public bool isFixed;

		public FabricateMaterialData()
		{
		}

		public FabricateMaterialData(int itemid)
		{
			this.itemid = itemid;
			amount = 0;
		}

		public FabricateMaterialData(int itemid, int amount)
			: this(itemid)
		{
			this.amount = amount;
		}

		public void Change(int change)
		{
			amount = Mathf.Max(0, amount + change);
		}

		public void Reset()
		{
			itemid = 0L;
			amount = 0;
			ResetBool();
		}

		public void Reset(long itemid)
		{
			this.itemid = itemid;
			amount = 0;
		}

		public void Reset(long itemid, int amount)
		{
			this.itemid = itemid;
			this.amount = amount;
		}

		public void Reset(long itemid, int amount, bool isMain, bool isFixed)
		{
			this.itemid = itemid;
			this.amount = amount;
			this.isMain = isMain;
			this.isFixed = isFixed;
		}

		public void Reset(FabricateMaterialData data)
		{
			itemid = data.itemid;
			amount = data.amount;
			isFixed = data.isFixed;
			isMain = data.isMain;
		}

		private void ResetBool()
		{
			isFixed = false;
			isMain = false;
		}
	}

	private static FabricationView instance;

	private static FabricationView m_instance;

	[Header("公共")]
	[SerializeField]
	private GameObject delegateGO;

	[SerializeField]
	private GameObject selfMakeGO;

	[SerializeField]
	private Image fabricationImg;

	[SerializeField]
	private Image fabricationTypeImg;

	[SerializeField]
	private Image progressImg;

	[SerializeField]
	private Image iconBGImg;

	[SerializeField]
	private Image iconImg;

	[SerializeField]
	private Button closeBtn;

	[SerializeField]
	private TextMeshProUGUI nameText;

	[SerializeField]
	private MyButtonsGroup selectBtnGroup;

	[SerializeField]
	private RectTransform selectBtnParent;

	[SerializeField]
	private UIItemGrid selectGrid;

	[SerializeField]
	private RectTransform nodeRect;

	public TextMeshProUGUI titleText;

	public TextMeshProUGUI maxLevelText;

	[SerializeField]
	private FabricationResult fabricationResult;

	[Header("委托打造")]
	[SerializeField]
	private Button fabricationBtn1;

	[SerializeField]
	private GameObject reasonGO1;

	[Header("自己打造")]
	public RectTransform selfMakeMaterialItemRect;

	public RectTransform mifaMaterialsSlotRect;

	[SerializeField]
	private Button mishuBtn2;

	[SerializeField]
	private Image mishuIcon2;

	public Sprite sp_MiShu;

	public Sprite sp_MiFa;

	[SerializeField]
	private TextMeshProUGUI mishuNameText2;

	[SerializeField]
	private Button mifaBtn2;

	[SerializeField]
	private Image mifaIcon2;

	[SerializeField]
	private TextMeshProUGUI mifaNameText2;

	public Button cailiaoBtn;

	public Image cailiaoIcon;

	public TextMeshProUGUI cailiaoNumText;

	[SerializeField]
	private TMP_InputField inputField;

	[SerializeField]
	private TextMeshProUGUI amountText2;

	[SerializeField]
	private Button decreaseBtn;

	[SerializeField]
	private Button increaseBtn;

	[SerializeField]
	private TextMeshProUGUI costTimeText2;

	[SerializeField]
	private RectTransform costMoney2;

	[SerializeField]
	private TextMeshProUGUI costMoneyText2;

	[SerializeField]
	private RectTransform costVigur2;

	[SerializeField]
	private TextMeshProUGUI costVigurText2;

	[SerializeField]
	private Button fabricationBtn2;

	public TextMeshProUGUI Text_ChengGongRatio;

	[SerializeField]
	private RectTransform qualityRatio2;

	[SerializeField]
	private RectTransform levelRatio2;

	[SerializeField]
	private GameObject reasonGO2;

	[SerializeField]
	private Transform bagPos;

	public MystiqueSelectPanel selectPanel;

	[Header("默认数据")]
	[SerializeField]
	private Sprite[] itemQualityBGs;

	[SerializeField]
	private Sprite[] fabricationBGs;

	[SerializeField]
	private Sprite[] fabricationTypeBGs;

	[SerializeField]
	private Sprite[] delateFabricationTypeBGs;

	[SerializeField]
	public Sprite[] squareBG;

	public Sprite mainSquareBG;

	public Sprite[] seletctSlotBG;

	public TMP_InputField _InputField;

	public const int DELEGATE_MATERIAL_CTN = 3;

	public bool m_IsDoingFabrication;

	private NpcEntity npcEntity;

	private Fabrication fabrication;

	public LivingType livingType;

	private bool fabricating;

	private List<AssemblyData> assemblyDatas = new List<AssemblyData>();

	private AssemblyData assemblyData;

	private int assemblyAmount;

	private int assemblyMaxAmount;

	private Dictionary<int, int> qualityRatioDic = new Dictionary<int, int>();

	private Dictionary<int, int> levelRatioDic = new Dictionary<int, int>();

	private int qualityRatioSum;

	private int levelRatioSum;

	private int successRatio;

	private int sucRatio;

	private float costTime;

	private float costMoney;

	private float costVigor;

	private int currentMaterialTenacityRequest;

	private int requestTenacity;

	private int finalRequestMinTenacity;

	private List<long> recipes = new List<long>();

	private ItemPrototype itemPrototype;

	private List<UIItemData> delegateRequestMaterials = new List<UIItemData>();

	private List<UIItemData> selfMakeRequestMaterialsDatas = new List<UIItemData>();

	private List<FabricateMaterialData> mifaRequestMaterialDatas = new List<FabricateMaterialData>();

	private long mifa;

	private long mishu;

	private long itemId;

	private int itemNum;

	private List<Item> createItems = new List<Item>();

	private List<bool> createItemsRet = new List<bool>();

	private int selfMakeMaxTenacity;

	private bool reduceMaterial;

	public XYindao cur_Yindao;

	public XYindao m_YindaoTongYong;

	public XYindao m_YindaoByTiangong;

	public bool dontAddYindao;

	public List<GameObject> go_Tips;

	public int m_FixedID;

	public int m_FixedCount;

	private List<int> sucList = new List<int> { 100, 95, 90, 85, 80, 75, 70 };

	private FabricateMaterialData selectData;

	private FabicationMaterialSlot m_CurrentSelectFabicationMaterialSlot;

	public static FabricationView Instance
	{
		get
		{
			if (instance == null)
			{
				instance = (FabricationView)MainUILayer.Instance.PushForm("FabricationView");
			}
			return instance;
		}
	}

	public static FabricationView m_Instance => m_instance;

	public RectTransform NodeRect => nodeRect;

	public Fabrication CurrentFabrication => fabrication;

	public LivingType LivingType => livingType;

	public bool Fabricating => fabricating;

	public int AssemblyAmount => assemblyAmount;

	public List<long> Recipes => recipes;

	public ItemStorage Storage => WorldManager.Instance.m_PlayerEntity.m_itemStorage;

	public List<Item> CreateItems => createItems;

	public List<bool> CreateItemsRet => createItemsRet;

	private new void OnEnable()
	{
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.Fabrication);
	}

	private new void OnDisable()
	{
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.Fabrication);
		MystiquePanel.Instance?.Close();
	}

	public override bool ProcessEscKey()
	{
		if (selectPanel.gameObject.activeSelf)
		{
			selectPanel.Close();
			return true;
		}
		if (fabricationResult.gameObject.activeInHierarchy || fabricationResult.gameObject.activeSelf)
		{
			fabricationResult.OnCloseResult();
			return true;
		}
		return base.ProcessEscKey();
	}

	protected override void Awake()
	{
		base.Awake();
		instance = this;
		m_instance = this;
		closeBtn.onClick.AddListener(OnClickClose);
		increaseBtn.onClick.AddListener(OnIncreaseClick);
		decreaseBtn.onClick.AddListener(OnDereaseClick);
		mishuBtn2.onClick.AddListener(OnMiShuClick);
		mifaBtn2.onClick.AddListener(OnMiFaClick);
		cailiaoBtn.onClick.AddListener(OnCailiaoClick);
		fabricationBtn1.onClick.AddListener(OnFabricationClick);
		fabricationBtn2.onClick.AddListener(OnFabricationClick);
		inputField.onEndEdit.AddListener(OnEditAmountEnd);
		_InputField.onValueChanged.AddListener(delegate
		{
			OnClickFilter();
		});
	}

	private void InputOnEndEdit(string arg0)
	{
	}

	public void OnAddMaterials()
	{
		if (m_CurrentSelectFabicationMaterialSlot == null)
		{
			return;
		}
		FabricateMaterialData itemData = m_CurrentSelectFabicationMaterialSlot.GetItemData<FabricateMaterialData>();
		if (itemData.itemid == 0L)
		{
			return;
		}
		int itemCount = Storage.GetItemCount(itemData.itemid);
		if (itemData.amount >= itemCount)
		{
			return;
		}
		AudioController.PlayBtn("system_duanzaocl", mbOverlap: true);
		int num = itemData.amount + 1;
		reduceMaterial = false;
		if (num <= Storage.GetItemCount(itemData.itemid))
		{
			Refresh();
			if (assemblyAmount == 0 && CanAssembly(1))
			{
				assemblyAmount = 1;
				amountText2.SetLocalText(assemblyAmount.ToString());
				RefreshReason();
			}
		}
		if (cur_Yindao != null && cur_Yindao.yindao && cur_Yindao.m_yindaoIndex <= 5)
		{
			CanAssembly(1);
		}
	}

	public void OnReduceMaterials()
	{
		if (m_CurrentSelectFabicationMaterialSlot == null)
		{
			return;
		}
		FabricateMaterialData itemData = m_CurrentSelectFabicationMaterialSlot.GetItemData<FabricateMaterialData>();
		if (itemData.itemid != 0L)
		{
			AudioController.PlayBtn("system_duanzaocl", mbOverlap: true);
			int num = itemData.amount - 1;
			reduceMaterial = true;
			if (num > 0)
			{
				itemData.amount = num;
			}
			else
			{
				itemData.Reset(0L);
			}
			Refresh();
			if (!CanAssembly(assemblyAmount))
			{
				assemblyAmount = 0;
				amountText2.SetLocalText(assemblyAmount.ToString());
			}
		}
	}

	public void OpenFabrication(long guid, LivingType type)
	{
		_InputField.SetTextWithoutNotify("");
		this.livingType = type;
		NpcEntity npcEntity = WorldManager.Instance.GetEntity(guid) as NpcEntity;
		fabricationResult.Close();
		selectPanel.Close();
		if (npcEntity == null)
		{
			OnClickClose();
			return;
		}
		NpcPrototype npcPrototype = npcEntity.m_NpcPrototype;
		if (assemblyDatas.Count > 0)
		{
			assemblyDatas.Clear();
		}
		if (recipes.Count > 0)
		{
			recipes.Clear();
		}
		delegateGO.SetActivate(active: false);
		selfMakeGO.SetActivate(active: false);
		switch (this.livingType)
		{
		case LivingType.L_ELIXIR:
			AudioController.PlayBtn("system_pengrenkai");
			break;
		case LivingType.L_WINE:
			AudioController.PlayBtn("system_pengrenkai");
			break;
		case LivingType.L_COOK:
			AudioController.PlayBtn("system_pengrenkai");
			break;
		case LivingType.L_SMELT:
			AudioController.PlayBtn("system_duanzaokai");
			break;
		case LivingType.L_DAB:
			AudioController.PlayBtn("system_duanzaokai");
			break;
		case LivingType.L_SEW:
			AudioController.PlayBtn("system_duanzaokai");
			break;
		case LivingType.L_ORE:
			AudioController.PlayBtn("system_duanzaokai");
			break;
		case LivingType.L_HERB:
			AudioController.PlayBtn("system_duanzaokai");
			break;
		case LivingType.L_WASH:
			AudioController.PlayBtn("system_duanzaokai");
			break;
		case LivingType.L_INTENSIFY:
			AudioController.PlayBtn("system_duanzaokai");
			break;
		}
		if (npcPrototype.NpcSubType == NpcPrototype.NPC_SUB_TYPE.NST_FUCTION)
		{
			AttriType attriType = AttriType.LianDan;
			LivingType livingType = this.livingType;
			if ((uint)(livingType - 1) <= 7u)
			{
				attriType = (AttriType)(50 + this.livingType - 1);
			}
			int miscValue3 = npcPrototype.miscValue3;
			if ((from e in IdentityPrototype.mTemplateList
				where e.Value.type == (int)attriType && e.Value.level == miscValue3
				select e.Value).FirstOrDefault() != null)
			{
				StuntPrototype stuntPrototype = (from e in StuntPrototype.GetByAttriType(attriType)
					where e.level == miscValue3
					select e).FirstOrDefault();
				if (stuntPrototype != null && !WorldManager.Instance.m_PlayerEntity.m_StuntManager.HaveStunt(stuntPrototype.id))
				{
					MessageBox.Instance.Show(string.Format(LocalString.shenfenbuzu, npcEntity.GetNpcName(), Stringlang.GetStr(stuntPrototype.name)), null, confirmBtnOnly: true);
					OnClickClose();
					return;
				}
			}
			this.npcEntity = WorldManager.Instance.m_PlayerEntity;
			int miscValue4 = npcPrototype.miscValue2;
			selfMakeMaxTenacity = miscValue4;
			List<long> list = WorldManager.Instance.m_PlayerEntity.GetRecipes();
			for (int num = 0; num < list?.Count; num++)
			{
				if (LivingAssemblyConfig.mTemplateList_Recipeid.TryGetValue(list[num], out var value) && value.skillType == this.livingType && (value.isshenbin != 1 || !AnswerViewNew.CheckPlayerCreatedShenBinItem(new string[2]
				{
					"67",
					value.itemId.ToString()
				})))
				{
					recipes.Add(list[num]);
				}
			}
			selfMakeGO.SetActivate(active: true);
			fabrication = Fabrication.SelfMake;
			if (Singleton<LivingSystem>.Instance.dic_TypeAss.TryGetValue(this.livingType, out var value2))
			{
				assemblyDatas = value2.Where((AssemblyData e) => recipes.Contains(e.recipeId) && LivingAssemblyConfig.mTemplateList_Recipeid.ContainsKey(e.recipeId) && LivingAssemblyConfig.mTemplateList_Recipeid[e.recipeId].skillType == this.livingType).ToList();
			}
		}
		else
		{
			for (int num2 = 0; num2 < go_Tips.Count; num2++)
			{
				go_Tips[num2].SetActivate(fabricating);
			}
			if (cur_Yindao != null)
			{
				cur_Yindao.yindao = false;
			}
			dontAddYindao = true;
			this.npcEntity = npcEntity;
			List<long> list2 = npcEntity.GetRecipes();
			for (int num3 = 0; num3 < list2?.Count; num3++)
			{
				if (LivingAssemblyConfig.mTemplateList_Recipeid.TryGetValue(list2[num3], out var value3) && value3.skillType == this.livingType)
				{
					recipes.Add(list2[num3]);
				}
			}
			delegateGO.SetActivate(active: true);
			fabrication = Fabrication.Delegate;
			int param = (from npcInteract in NpcInteract.GetNpcInteractsByNpcID(guid)
				where npcInteract.type == GetInteractTypeByLivingType(this.livingType)
				select npcInteract).FirstOrDefault().param2;
			if (Singleton<LivingSystem>.Instance.preSkillGroup.TryGetValue(this.livingType, out var value4))
			{
				if (value4.ContainsKey(0))
				{
					assemblyDatas.AddRange(value4[0]);
				}
				if (param != 0 && value4.ContainsKey(param))
				{
					assemblyDatas.AddRange(value4[param]);
				}
			}
		}
		recipes.ForEach(delegate(long e)
		{
			if (LivingAssemblyConfig.mTemplateList_Recipeid.TryGetValue(e, out var value5) && !assemblyDatas.Exists((AssemblyData assemblyData) => assemblyData.id == value5.id))
			{
				assemblyDatas.Add(value5);
			}
		});
		if (assemblyDatas.Count == 0)
		{
			OnClickClose();
			Tools.ShowItemUsedPop(string.Format(LocalString.nohavepeifang, LocalStringArray.FabricationDes[(int)(this.livingType - 1)], LocalStringArray.FabricationDes[(int)(this.livingType - 1)]), showDebug: true);
			return;
		}
		bool flag = this.livingType == LivingType.L_SMELT || this.livingType == LivingType.L_DAB || this.livingType == LivingType.L_SEW;
		selectBtnGroup.transform.parent.SetActivate(flag);
		if (AppGame.Instance.m_MobileTest)
		{
			titleText.SetActivate(active: false);
		}
		else
		{
			titleText.SetActivate(flag);
		}
		cailiaoBtn.transform.parent.SetActivate(flag);
		if (flag)
		{
			int num4 = 0;
			string[] array = null;
			switch (this.livingType)
			{
			case LivingType.L_SMELT:
				num4 = 5;
				array = LocalStringArray.WEAPON_DES;
				break;
			case LivingType.L_DAB:
				num4 = 4;
				array = LocalStringArray.BALDRIC_DES;
				break;
			case LivingType.L_SEW:
				num4 = 3;
				array = LocalStringArray.ARMOR_DES;
				break;
			}
			selectBtnGroup.ReCalcButtons();
			int num5 = num4 - selectBtnGroup.m_Buttons.Count;
			for (int num6 = 0; num6 < num5; num6++)
			{
				selectBtnGroup.m_Buttons.Add(UnityEngine.Object.Instantiate(selectBtnGroup.m_Buttons[0], selectBtnParent.transform));
			}
			for (int num7 = 0; num7 < selectBtnGroup.m_Buttons.Count; num7++)
			{
				selectBtnGroup.m_Buttons[num7].SetActivate(num7 < num4);
				if (num7 >= num4)
				{
					continue;
				}
				selectBtnGroup.m_Buttons[num7].GetComponentInChildren<TextMeshProUGUI>().SetLocalText(array[num7]);
				selectBtnGroup.m_Buttons[num7].onClick.RemoveAllListeners();
				int index = num7;
				selectBtnGroup.m_Buttons[num7].onClick.AddListener(delegate
				{
					_InputField.SetTextWithoutNotify("");
					Color color = Color.red;
					if (selectBtnGroup.clickedButtonIndex != -1 && selectBtnGroup.clickedButtonIndex != index)
					{
						ColorUtility.TryParseHtmlString("#999999", out color);
						TextMeshProUGUI componentInChildren = selectBtnGroup.m_Buttons[selectBtnGroup.clickedButtonIndex].GetComponentInChildren<TextMeshProUGUI>();
						componentInChildren.color = color;
						componentInChildren.fontSize = 44f;
					}
					selectBtnGroup.clickedButtonIndex = index;
					if (selectBtnGroup.clickedButtonIndex != -1)
					{
						ColorUtility.TryParseHtmlString("#141313", out color);
						TextMeshProUGUI componentInChildren2 = selectBtnGroup.m_Buttons[selectBtnGroup.clickedButtonIndex].GetComponentInChildren<TextMeshProUGUI>();
						componentInChildren2.color = color;
						componentInChildren2.fontSize = 46f;
					}
					OnEquipSelectClick();
				});
			}
			if (assemblyData == null)
			{
				FindHaveDataBtnAndSelect();
			}
		}
		else
		{
			List<AssemblyData> list3 = GetAssemblyDatas(-1, -1);
			if (list3.Count > 0)
			{
				assemblyData = list3[0];
			}
			list3.Sort(delegate(AssemblyData a, AssemblyData b)
			{
				if (a == null || b == null)
				{
					return -1;
				}
				ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(a.itemId);
				ItemPrototype itemPrototype2 = ItemPrototype.GetItemPrototype(b.itemId);
				if (itemPrototype == null || itemPrototype2 == null)
				{
					return -1;
				}
				int minimumValue = BaseProbability.GetMinimumValue(itemPrototype.quality);
				int minimumValue2 = BaseProbability.GetMinimumValue(itemPrototype2.quality);
				return (minimumValue <= minimumValue2) ? 1 : (-1);
			});
			RefreshItems(list3);
		}
		if (this.livingType == LivingType.L_DAB)
		{
			if (assemblyDatas.Count > 0)
			{
				cur_Yindao = m_YindaoByTiangong;
				m_YindaoTongYong.yindao = false;
			}
		}
		else if (assemblyDatas.Count > 0)
		{
			cur_Yindao = m_YindaoTongYong;
			m_YindaoByTiangong.yindao = false;
		}
		fabricationImg.sprite = fabricationBGs[(int)(this.livingType - 1)];
		switch (fabrication)
		{
		case Fabrication.Delegate:
			fabricationTypeImg.sprite = delateFabricationTypeBGs[(int)(this.livingType - 1)];
			break;
		case Fabrication.SelfMake:
			fabricationTypeImg.sprite = fabricationTypeBGs[(int)(this.livingType - 1)];
			break;
		}
	}

	private void OnClickFilter()
	{
		if (livingType == LivingType.L_SMELT || livingType == LivingType.L_DAB || livingType == LivingType.L_SEW)
		{
			OnEquipSelectClick();
			return;
		}
		List<AssemblyData> list = GetAssemblyDatas(-1, -1);
		if (list.Count > 0)
		{
			assemblyData = list[0];
		}
		list.Sort(delegate(AssemblyData a, AssemblyData b)
		{
			if (a == null || b == null)
			{
				return -1;
			}
			ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(a.itemId);
			ItemPrototype itemPrototype2 = ItemPrototype.GetItemPrototype(b.itemId);
			if (itemPrototype == null || itemPrototype2 == null)
			{
				return -1;
			}
			int minimumValue = BaseProbability.GetMinimumValue(itemPrototype.quality);
			int minimumValue2 = BaseProbability.GetMinimumValue(itemPrototype2.quality);
			return (minimumValue <= minimumValue2) ? 1 : (-1);
		});
		RefreshItems(list);
	}

	private void RefreshItems(List<AssemblyData> datas)
	{
		List<UIItemData> list = ((IEnumerable<AssemblyData>)datas).Select((Func<AssemblyData, UIItemData>)((AssemblyData e) => e)).ToList();
		selectGrid.AutoSelect = true;
		selectGrid.DataProvider = list;
		if (datas.Count > 0)
		{
			m_SelectablePanel.ReCalcSelectables();
			m_SelectablePanel.CurrentSelection(null);
			selectGrid.SelectItemSlot(0);
			m_SelectablePanel.FirstSelectable = selectGrid.SelectItem.gameObject.GetComponent<Selectable>();
			m_SelectablePanel.OnFocus();
		}
		delegateGO.transform.parent.SetActivate(list.Count > 0);
	}

	public void onAssemblyDataSelectedHander(UIItemSlot selectedSlot)
	{
		assemblyData = selectedSlot.GetItemData<AssemblyData>();
		fabricating = false;
		assemblyAmount = 1;
		ResetBase();
		int minimumValue = BaseProbability.GetMinimumValue(itemPrototype.quality);
		iconImg.sprite = ItemPrototype.GetIcon(assemblyData.itemId);
		iconBGImg.sprite = itemQualityBGs[minimumValue];
		nameText.SetLocalText(ItemPrototype.GetNameStr(assemblyData.itemId));
		maxLevelText.SetLocalText($"{LocalString.makemaxlevel}{levelRatioDic.Keys.Max() + 1}");
		mishu = (mifa = 0L);
		itemId = 0L;
		itemNum = 0;
		switch (fabrication)
		{
		case Fabrication.Delegate:
		{
			reasonGO1.SetActivate(active: false);
			for (int i = 0; i < 3; i++)
			{
				(delegateRequestMaterials[i] as FabricateMaterialData).Reset();
				if (i < assemblyData.elements.Count)
				{
					KeyValuePair<long, int> keyValuePair = assemblyData.elements.ElementAt(i);
					(delegateRequestMaterials[i] as FabricateMaterialData).Reset(keyValuePair.Key, keyValuePair.Value);
				}
			}
			break;
		}
		case Fabrication.SelfMake:
			reasonGO2.SetActivate(active: false);
			break;
		}
		Refresh();
	}

	public void Refresh(bool showPop = true, bool recal = true)
	{
		RefreshCount(showPop);
		RefreshMaterials();
		RefreshMaterials();
		RefreshMishu();
		RefreshMiFa();
		RefreshCailiao();
		if (recal)
		{
			RefreshMishuMifaEffect();
		}
		RefreshCost();
		RefreshMaterialsDes(showPop);
		RefreshRatio();
		RefreshReason();
		progressImg.fillAmount = 0f;
	}

	private void ResetBase()
	{
		costTime = assemblyData.time;
		costMoney = 0f;
		switch (fabrication)
		{
		case Fabrication.Delegate:
			costMoney = assemblyData.money;
			break;
		case Fabrication.SelfMake:
			costVigor = assemblyData.vigor;
			break;
		}
		itemPrototype = ItemPrototype.GetItemPrototype(assemblyData.itemId);
		requestTenacity = Mathf.CeilToInt((float)assemblyData.request / 0.8f);
		finalRequestMinTenacity = assemblyData.request;
		qualityRatioDic = new Dictionary<int, int>(BaseProbability.GetRatioDic(itemPrototype.quality));
		levelRatioDic = new Dictionary<int, int>(BaseProbability.GetRatioDic(itemPrototype.levelPro));
		sucRatio = sucList[levelRatioDic.Keys.Max()];
		if (assemblyData.successRate == -1)
		{
			sucRatio = 100;
		}
		foreach (UIItemData selfMakeRequestMaterialsData in selfMakeRequestMaterialsDatas)
		{
			(selfMakeRequestMaterialsData as FabricateMaterialData).Reset();
		}
		int num = 0;
		foreach (KeyValuePair<long, int> item in assemblyData.mainMaterial)
		{
			if (num < selfMakeRequestMaterialsDatas.Count)
			{
				(selfMakeRequestMaterialsDatas[num] as FabricateMaterialData).Reset(item.Key, item.Value, isMain: true, isFixed: false);
			}
			num++;
		}
		foreach (KeyValuePair<long, int> item2 in assemblyData.fixedMaterial)
		{
			if (num < selfMakeRequestMaterialsDatas.Count)
			{
				(selfMakeRequestMaterialsDatas[num] as FabricateMaterialData).Reset(item2.Key, item2.Value, isMain: false, isFixed: true);
			}
			num++;
		}
	}

	private void RefreshCount(bool showPop = true)
	{
		amountText2.SetLocalText(assemblyAmount.ToString());
	}

	private void RefreshMaterials(bool showPop = true)
	{
		switch (fabrication)
		{
		case Fabrication.Delegate:
			RefreshBasicMaterials(delegateRequestMaterials);
			break;
		case Fabrication.SelfMake:
			RefreshBasicMaterials(selfMakeRequestMaterialsDatas);
			break;
		}
	}

	private void RefreshBasicMaterials(List<UIItemData> datas)
	{
		int childCount = selfMakeMaterialItemRect.childCount;
		List<UIItemData> list = datas.Where((UIItemData x) => (x as FabricateMaterialData).itemid != 0).ToList();
		for (int num = 0; num < childCount; num++)
		{
			Transform child = selfMakeMaterialItemRect.GetChild(num);
			if (num >= list.Count)
			{
				child.SetActivate(active: false);
				continue;
			}
			child.SetActivate(active: true);
			Image image = child.FindChildCustom<Image>("Icon");
			TextMeshProUGUI text = child.FindChildCustom<TextMeshProUGUI>("Type");
			TextMeshProUGUI text2 = child.FindChildCustom<TextMeshProUGUI>("Num");
			FabricateMaterialData fabricateMaterialData = list[num] as FabricateMaterialData;
			int itemCount = Instance.Storage.GetItemCount(fabricateMaterialData.itemid);
			int num2 = ((Instance.AssemblyAmount > 0) ? (fabricateMaterialData.amount * Instance.AssemblyAmount) : fabricateMaterialData.amount);
			image.sprite = ItemPrototype.GetIcon(fabricateMaterialData.itemid);
			text.SetLocalText(ItemPrototype.GetNameStr(fabricateMaterialData.itemid, mbUseQuaColor: false));
			if (itemCount >= num2)
			{
				text2.SetLocalText($"<color=#f0f0f0>{itemCount}</color>/<color=#8d8d8d>{num2}</color>");
			}
			else
			{
				text2.SetLocalText($"<color=#b04e4e>{itemCount}/{num2}</color>");
			}
		}
	}

	private string GetMishuMiFaName(string _name, int level)
	{
		level = ((level > 2) ? ((level <= 4) ? 1 : ((level <= 5) ? 2 : ((level > 6) ? 4 : 3))) : 0);
		return Tools.GetQualityDes(level, _name);
	}

	private void RefreshMishu()
	{
		Mystique mystique = null;
		if (mishu > 0)
		{
			mystique = Mystique.GetInfo(mishu);
			if (cur_Yindao != null && cur_Yindao.yindao)
			{
				_ = cur_Yindao.m_yindaoIndex;
				_ = 2;
			}
		}
		mishuIcon2.SetActivate(mystique != null);
		mishuNameText2.SetLocalText((mystique != null) ? GetMishuMiFaName(Stringlang.GetStr(mystique.name), mystique.level) : string.Empty);
		if (mystique != null)
		{
			mishuIcon2.sprite = sp_MiShu;
		}
	}

	private void RefreshMiFa()
	{
		Mystique mystique = null;
		if (mifa > 0)
		{
			mystique = Mystique.GetInfo(mifa);
		}
		if (mystique != null)
		{
			if (cur_Yindao != null && cur_Yindao.yindao)
			{
				_ = cur_Yindao.m_yindaoIndex;
				_ = 3;
			}
			mifaRequestMaterialDatas = Mystique.GetCostMaterial(mystique);
			if (!Tools.IsStrAvailable(mystique.condition))
			{
				int num = Mathf.CeilToInt((float)requestTenacity * Mathf.Pow(1f + (float)mystique.level * 0.125f, 0.2f * (float)mystique.level));
				finalRequestMinTenacity = Mathf.CeilToInt((float)num * 0.8f);
			}
		}
		else
		{
			finalRequestMinTenacity = assemblyData.request;
			qualityRatioDic = new Dictionary<int, int>(BaseProbability.GetRatioDic(itemPrototype.quality));
			levelRatioDic = new Dictionary<int, int>(BaseProbability.GetRatioDic(itemPrototype.levelPro));
			mifaRequestMaterialDatas = null;
		}
		mifaIcon2.SetActivate(mystique != null);
		mifaNameText2.SetLocalText((mystique != null) ? GetMishuMiFaName(Stringlang.GetStr(mystique.name), mystique.level) : string.Empty);
		if (mystique != null)
		{
			mifaIcon2.sprite = sp_MiFa;
		}
		if (mifaRequestMaterialDatas == null || mifaRequestMaterialDatas.Count == 0)
		{
			mifaMaterialsSlotRect.SetActivate(active: false);
			return;
		}
		mifaMaterialsSlotRect.SetActivate(active: true);
		Transform child = mifaMaterialsSlotRect.GetChild(0);
		Image image = child.FindChildCustom<Image>("Icon");
		TextMeshProUGUI text = child.FindChildCustom<TextMeshProUGUI>("Type");
		TextMeshProUGUI text2 = child.FindChildCustom<TextMeshProUGUI>("Num");
		FabricateMaterialData fabricateMaterialData = mifaRequestMaterialDatas[0];
		int itemCount = Instance.Storage.GetItemCount(fabricateMaterialData.itemid);
		int amount = fabricateMaterialData.amount;
		image.sprite = ItemPrototype.GetIcon(fabricateMaterialData.itemid);
		text.SetLocalText(ItemPrototype.GetNameStr(fabricateMaterialData.itemid, mbUseQuaColor: false));
		if (itemCount >= amount)
		{
			text2.SetLocalText($"<color=#f0f0f0>{itemCount}</color>/<color=#8d8d8d>{amount}</color>");
		}
		else
		{
			text2.SetLocalText($"<color=#b04e4e>{itemCount}/{amount}</color>");
		}
	}

	private void RefreshCailiao()
	{
		cailiaoIcon.SetActivate(itemId > 0);
		cailiaoNumText.SetLocalText(LocalString.usematerial);
		Color color = cailiaoBtn.GetComponent<Image>().color;
		color.a = ((itemId <= 0) ? 1 : 0);
		cailiaoBtn.GetComponent<Image>().color = color;
		if (itemId > 0)
		{
			cailiaoIcon.sprite = Tools.GetIconSprite(IconType.IT_ITEM, ItemPrototype.GetItemPrototype(itemId).icon);
			cailiaoNumText.SetLocalText($"{LocalString.usematerial}\r\nX{itemNum}");
		}
		qualityRatioDic = new Dictionary<int, int>(BaseProbability.GetRatioDic(itemPrototype.quality));
		qualityRatioDic = ReCalRate(qualityRatioDic);
	}

	private void RefreshMishuMifaEffect()
	{
		successRatio = 0;
		foreach (Mystique mishuMifaEffect in GetMishuMifaEffects(mishu, mifa))
		{
			Mystique.MishuEffect subtype = (Mystique.MishuEffect)mishuMifaEffect.subtype;
			if (subtype >= Mystique.MishuEffect.End)
			{
				continue;
			}
			int[] array = Mystique.ParseMishuEffect(mishuMifaEffect);
			switch (subtype)
			{
			case Mystique.MishuEffect.TiGaoChengGongLv:
				Mystique.GetMishuEffectResult(array, ref successRatio);
				break;
			case Mystique.MishuEffect.JiangDiJinQianXiaoHao:
				Mystique.GetMishuEffectResult(array, ref costMoney);
				break;
			case Mystique.MishuEffect.JiangDiJingLiXiaoHao:
				Mystique.GetMishuEffectResult(array, ref costVigor);
				break;
			case Mystique.MishuEffect.JiangDiShiJianXiaoHao:
				Mystique.GetMishuEffectResult(array, ref costTime);
				break;
			case Mystique.MishuEffect.ChanWuGuDingDengJi:
				foreach (int item in levelRatioDic.Keys.ToList())
				{
					levelRatioDic[item] = 0;
				}
				if (array.Length != 0 && levelRatioDic.ContainsKey(array[0]))
				{
					levelRatioDic[array[0]] = 10000;
				}
				break;
			case Mystique.MishuEffect.ChanWuGuDingPinZhi:
				foreach (int item2 in qualityRatioDic.Keys.ToList())
				{
					qualityRatioDic[item2] = 0;
				}
				if (array.Length != 0 && qualityRatioDic.ContainsKey(array[0]))
				{
					qualityRatioDic[array[0]] = 10000;
				}
				break;
			case Mystique.MishuEffect.TiGaoGaoDengJiChuXianGaiLv:
			{
				if (!levelRatioDic.ContainsKey(array[0]))
				{
					levelRatioDic[array[0]] = 0;
				}
				if (array.Length != 0 && levelRatioDic.ContainsKey(array[0]))
				{
					levelRatioDic[array[0]] += array[1];
				}
				int num3 = array[1];
				if (num3 <= 0)
				{
					break;
				}
				foreach (int item3 in levelRatioDic.Keys.ToList())
				{
					if (item3 != array[0])
					{
						int num4 = levelRatioDic[item3];
						if (num4 >= num3)
						{
							levelRatioDic[item3] = num4 - num3;
							num3 = 0;
						}
						else
						{
							levelRatioDic[item3] = 0;
							num3 -= num4;
						}
					}
					if (num3 <= 0)
					{
						break;
					}
				}
				break;
			}
			case Mystique.MishuEffect.TiGaoGaoPinZhiChuXianGaiLv:
			{
				if (array.Length < 2)
				{
					break;
				}
				if (!qualityRatioDic.ContainsKey(array[0]))
				{
					qualityRatioDic[array[0]] = 0;
				}
				qualityRatioDic[array[0]] += array[1];
				int num = array[1];
				if (num <= 0)
				{
					break;
				}
				foreach (int item4 in qualityRatioDic.Keys.ToList())
				{
					if (item4 != array[0])
					{
						int num2 = qualityRatioDic[item4];
						if (num2 >= num)
						{
							qualityRatioDic[item4] = num2 - num;
							num = 0;
						}
						else
						{
							qualityRatioDic[item4] = 0;
							num -= num2;
						}
					}
					if (num <= 0)
					{
						break;
					}
				}
				break;
			}
			case Mystique.MishuEffect.JiangDiPeiFangZuiDiJianRenZongZhiYaoQiu:
				Mystique.GetMishuEffectResult(array, ref requestTenacity);
				Mystique.GetMishuEffectResult(array, ref finalRequestMinTenacity);
				break;
			}
		}
	}

	private void RefreshCost()
	{
		int number = Mathf.RoundToInt((assemblyAmount == 0) ? costTime : (costTime * (float)assemblyAmount));
		int num = Mathf.RoundToInt(costMoney);
		float num2 = costVigor;
		float num3 = costVigor * (float)assemblyAmount;
		costTimeText2.SetLocalText("<color=#d5d4d4>" + LocalString.usetime + "      </color><color=#49c14f>" + Tools.NumberToChinese(number) + "</color><color=#f0f0f0>" + LocalString.time + "</color>");
		costMoney2.SetActivate(active: false);
		costVigur2.SetActivate(active: false);
		switch (fabrication)
		{
		case Fabrication.Delegate:
			costMoneyText2.SetLocalText((assemblyAmount == 0) ? num.ToString() : (num * assemblyAmount).ToString());
			costMoney2.SetActivate(active: true);
			break;
		case Fabrication.SelfMake:
		{
			if (num > 0)
			{
				costMoneyText2.SetLocalText((num * assemblyAmount).ToString());
				bool flag = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Money) >= num * assemblyAmount;
				costMoneyText2.color = (flag ? Color.white : Color.red);
				costMoney2.SetActivate(active: true);
			}
			costVigurText2.SetLocalText((assemblyAmount == 0) ? Mathf.RoundToInt(num2).ToString() : Mathf.RoundToInt(num3).ToString());
			bool flag2 = (float)WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.FieldJingLi) >= Mathf.Max(num2, num3);
			costVigurText2.color = (flag2 ? Color.white : Color.red);
			costVigur2.SetActivate(active: true);
			break;
		}
		}
	}

	public void RefreshMaterialsDes(bool showPop = true)
	{
		if (fabrication == Fabrication.Delegate)
		{
			return;
		}
		currentMaterialTenacityRequest = 0;
		int num = 0;
		_ = assemblyAmount;
		_ = 0;
		if (currentMaterialTenacityRequest >= finalRequestMinTenacity)
		{
			_ = FabicationMaterialSlot.MORE;
		}
		else
		{
			_ = FabicationMaterialSlot.LESS;
		}
		if ((float)num / (float)selfMakeMaxTenacity >= 1f)
		{
			if (!reduceMaterial && showPop && fabrication != Fabrication.Delegate)
			{
				(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).PopZhuYiMsg(GetConditionLessStr());
			}
		}
		else if (num >= selfMakeMaxTenacity && !reduceMaterial && showPop && fabrication != Fabrication.Delegate)
		{
			Tools.PopMsgCenter(LocalString.materialbroken);
		}
	}

	public void RefreshRatio()
	{
		Fabrication fabrication = this.fabrication;
		if (fabrication == Fabrication.Delegate || fabrication != Fabrication.SelfMake)
		{
			return;
		}
		levelRatioDic = new Dictionary<int, int>(BaseProbability.GetRatioDic(itemPrototype.levelPro));
		sucRatio = sucList[levelRatioDic.Keys.Max()];
		sucRatio += successRatio;
		if (assemblyData.successRate == -1)
		{
			sucRatio = 100;
		}
		if (sucRatio >= 100)
		{
			sucRatio = 100;
		}
		if (!CanAssembly(assemblyAmount))
		{
			sucRatio = 0;
		}
		qualityRatioSum = 0;
		foreach (KeyValuePair<int, int> item in qualityRatioDic)
		{
			qualityRatioSum += item.Value;
		}
		levelRatioSum = 0;
		foreach (KeyValuePair<int, int> item2 in levelRatioDic)
		{
			levelRatioSum += item2.Value;
		}
		RefreshRateRect(qualityRatio2, RatioToString(qualityRatioDic, qualityRatioSum, quality: true, sucRatio));
		RefreshRateRect(levelRatio2, RatioToString(levelRatioDic, levelRatioSum, quality: false, -1, useColor: false));
		Text_ChengGongRatio.SetLocalText("");
		if (sucRatio >= 0)
		{
			Text_ChengGongRatio.SetLocalText($"{LocalString.successratio}{sucRatio}%");
		}
	}

	private Dictionary<int, int> ReCalRate(Dictionary<int, int> qualityRatioDic)
	{
		if (itemId > 0)
		{
			Item firstItem = Storage.GetFirstItem(itemId);
			int key = 0;
			if (firstItem.m_Level >= 3)
			{
				key = firstItem.m_Level - 2;
			}
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			{
				foreach (KeyValuePair<int, int> item in qualityRatioDic)
				{
					if (MaterialSelectView.increase.ContainsKey(item.Key))
					{
						int num = Mathf.FloorToInt(MaterialSelectView.increase[key][item.Key] * (float)itemNum * 100f);
						dictionary.Add(item.Key, item.Value + num);
					}
					else
					{
						dictionary.Add(item.Key, item.Value);
					}
				}
				return dictionary;
			}
		}
		return qualityRatioDic;
	}

	private void RefreshReason()
	{
		switch (fabrication)
		{
		case Fabrication.Delegate:
		{
			fabricationBtn1.interactable = true;
			fabricationBtn1.interactable = assemblyAmount > 0 && CanAssembly(assemblyAmount);
			reasonGO1.SetActivate(active: false);
			if (costMoney > (float)WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Money))
			{
				fabricationBtn1.interactable = false;
				reasonGO1.SetActivate(active: true);
			}
			for (int i = 0; i < delegateRequestMaterials.Count; i++)
			{
				if (Storage.GetItemCount((delegateRequestMaterials[i] as FabricateMaterialData).itemid) < (delegateRequestMaterials[i] as FabricateMaterialData).amount)
				{
					if (!reasonGO1.activeInHierarchy)
					{
						fabricationBtn1.interactable = false;
						reasonGO1.SetActivate(active: true);
					}
					break;
				}
			}
			if (mifa > 0 && Storage.GetItemCount(mifaRequestMaterialDatas[0].itemid) < mifaRequestMaterialDatas[0].amount)
			{
				fabricationBtn1.interactable = false;
				reasonGO1.SetActivate(active: true);
			}
			break;
		}
		case Fabrication.SelfMake:
		{
			int num = 1;
			if (assemblyAmount > 0)
			{
				num = assemblyAmount;
			}
			fabricationBtn2.interactable = true;
			reasonGO2.SetActivate(active: false);
			{
				foreach (UIItemData selfMakeRequestMaterialsData in selfMakeRequestMaterialsDatas)
				{
					FabricateMaterialData fabricateMaterialData = selfMakeRequestMaterialsData as FabricateMaterialData;
					if (fabricateMaterialData.itemid == 0L)
					{
						continue;
					}
					if (fabricateMaterialData.isFixed && assemblyData.fixedMaterial.ContainsKey(fabricateMaterialData.itemid))
					{
						if (Storage.GetItemCount(fabricateMaterialData.itemid) < assemblyData.fixedMaterial[fabricateMaterialData.itemid] * num)
						{
							fabricationBtn2.interactable = false;
							reasonGO2.SetActivate(active: true);
							break;
						}
					}
					else if (fabricateMaterialData.isMain && assemblyData.mainMaterial.ContainsKey(fabricateMaterialData.itemid))
					{
						if (Storage.GetItemCount(fabricateMaterialData.itemid) < assemblyData.mainMaterial[fabricateMaterialData.itemid] * num)
						{
							fabricationBtn2.interactable = false;
							reasonGO2.SetActivate(active: true);
							break;
						}
					}
					else if (assemblyData.fixedMaterial.ContainsKey(fabricateMaterialData.itemid) && Storage.GetItemCount(fabricateMaterialData.itemid) < assemblyData.fixedMaterial[fabricateMaterialData.itemid] * num)
					{
						fabricationBtn2.interactable = false;
						reasonGO2.SetActivate(active: true);
						break;
					}
				}
				break;
			}
		}
		}
	}

	public bool CanAssembly(int amount)
	{
		bool flag = true;
		if (flag && fabrication == Fabrication.Delegate && costMoney * (float)amount > (float)WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Money))
		{
			flag = false;
		}
		if (flag && fabrication == Fabrication.SelfMake && costVigor * (float)amount > (float)WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.FieldJingLi))
		{
			Tools.ShowItemUsedPop(LocalString.nohavejingli);
			flag = false;
		}
		if (flag && mifa > 0)
		{
			for (int i = 0; i < mifaRequestMaterialDatas.Count; i++)
			{
				if (Storage.GetItemCount(mifaRequestMaterialDatas[i].itemid) < mifaRequestMaterialDatas[i].amount * amount)
				{
					flag = false;
					break;
				}
			}
		}
		switch (fabrication)
		{
		case Fabrication.Delegate:
		{
			if (!flag)
			{
				break;
			}
			for (int j = 0; j < delegateRequestMaterials.Count; j++)
			{
				long itemid = (delegateRequestMaterials[j] as FabricateMaterialData).itemid;
				if (Storage.GetItemCount(itemid) < assemblyData.elements[itemid] * amount)
				{
					flag = false;
					break;
				}
			}
			break;
		}
		case Fabrication.SelfMake:
			foreach (UIItemData selfMakeRequestMaterialsData in selfMakeRequestMaterialsDatas)
			{
				FabricateMaterialData fabricateMaterialData = selfMakeRequestMaterialsData as FabricateMaterialData;
				if (fabricateMaterialData.itemid != 0L && fabricateMaterialData.amount > 0 && Storage.GetItemCount(fabricateMaterialData.itemid) < fabricateMaterialData.amount * amount)
				{
					flag = false;
				}
			}
			break;
		}
		return flag;
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		selfMakeRequestMaterialsDatas.Clear();
		for (int i = 0; i < 5; i++)
		{
			new FabricateMaterialData();
			selfMakeRequestMaterialsDatas.Add(new FabricateMaterialData());
		}
		RefreshBasicMaterials(selfMakeRequestMaterialsDatas);
		delegateRequestMaterials.Clear();
		for (int j = 0; j < 3; j++)
		{
			delegateRequestMaterials.Add(new FabricateMaterialData());
		}
		RefreshBasicMaterials(delegateRequestMaterials);
		selectPanel.Close();
	}

	protected override void OnClose()
	{
		base.OnClose();
	}

	public void ChangeCost(long id, Mystique.MystiqueType type)
	{
		long num = 0L;
		switch (type)
		{
		case Mystique.MystiqueType.Mifa:
			num = mifa;
			break;
		case Mystique.MystiqueType.Mishu:
			num = mishu;
			break;
		}
		if (num > 0 && num != id)
		{
			costMoney -= Mystique.GetCostMoney(Mystique.GetInfo(num));
			costMoney += Mystique.GetCostMoney(Mystique.GetInfo(id));
		}
		else if (num > 0 && num == id)
		{
			costMoney -= Mystique.GetCostMoney(Mystique.GetInfo(id));
		}
		else
		{
			costMoney += Mystique.GetCostMoney(Mystique.GetInfo(id));
		}
	}

	private List<AssemblyData> GetAssemblyDatas(int part, int subtype)
	{
		return assemblyDatas.Where(delegate(AssemblyData e)
		{
			ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(e.itemId);
			if (itemPrototype != null)
			{
				if (!string.IsNullOrEmpty(_InputField.text) && !Stringlang.GetStr(itemPrototype.nameId).Contains(_InputField.text))
				{
					return false;
				}
				if (part < 0 && subtype < 0)
				{
					return true;
				}
				if (itemPrototype.type == 4 && itemPrototype.subType == 19)
				{
					if (livingType == LivingType.L_DAB && subtype == 43)
					{
						return true;
					}
					return false;
				}
				if (livingType == LivingType.L_DAB && itemPrototype.type == 4)
				{
					return true;
				}
				ItemEquip entry = ItemEquip.GetEntry(e.itemId);
				if (entry != null && entry.partTypeId == part && entry.subTypeId == subtype)
				{
					return true;
				}
			}
			return false;
		}).ToList();
	}

	private void OnEquipSelectClick()
	{
		if (fabricating)
		{
			return;
		}
		int part = 0;
		int num = 0;
		string[] array = null;
		switch (livingType)
		{
		case LivingType.L_SMELT:
			part = 1;
			num = 0;
			array = LocalStringArray.WEAPON_DES;
			num = ((selectBtnGroup.clickedButtonIndex <= 3) ? (num + selectBtnGroup.clickedButtonIndex) : (num + (selectBtnGroup.clickedButtonIndex + 1)));
			break;
		case LivingType.L_DAB:
			part = 3;
			num = 40;
			num += selectBtnGroup.clickedButtonIndex;
			array = LocalStringArray.BALDRIC_DES;
			break;
		case LivingType.L_SEW:
			part = 2;
			num = 20;
			num += selectBtnGroup.clickedButtonIndex;
			array = LocalStringArray.ARMOR_DES;
			break;
		default:
			num += selectBtnGroup.clickedButtonIndex;
			break;
		}
		titleText.SetLocalText(array[selectBtnGroup.clickedButtonIndex]);
		List<AssemblyData> list = GetAssemblyDatas(part, num);
		list.Sort(delegate(AssemblyData a, AssemblyData b)
		{
			if (a == null || b == null)
			{
				return -1;
			}
			ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(a.itemId);
			ItemPrototype itemPrototype2 = ItemPrototype.GetItemPrototype(b.itemId);
			if (itemPrototype == null || itemPrototype2 == null)
			{
				return -1;
			}
			int minimumValue = BaseProbability.GetMinimumValue(itemPrototype.quality);
			int minimumValue2 = BaseProbability.GetMinimumValue(itemPrototype2.quality);
			return (minimumValue <= minimumValue2) ? 1 : (-1);
		});
		RefreshItems(list);
		iconBGImg.SetActivate(list.Count > 0);
		selfMakeGO.SetActivate(fabrication == Fabrication.SelfMake && list.Count > 0);
		delegateGO.SetActivate(fabrication == Fabrication.Delegate && list.Count > 0);
		if (list.Count > 0)
		{
			assemblyData = list[0];
			Refresh();
		}
	}

	private void FindHaveDataBtnAndSelect()
	{
		int num = -1;
		for (int i = 0; i < selectBtnGroup.m_Buttons.Where((Button e) => e.gameObject.activeSelf).Count(); i++)
		{
			int part = 0;
			int num2 = 0;
			switch (livingType)
			{
			case LivingType.L_SMELT:
				part = 1;
				num2 = 0;
				break;
			case LivingType.L_DAB:
				part = 3;
				num2 = 40;
				break;
			case LivingType.L_SEW:
				part = 2;
				num2 = 20;
				break;
			}
			num2 += i;
			if (GetAssemblyDatas(part, num2).Count > 0 && num == -1)
			{
				num = i;
				break;
			}
		}
		if (num == -1)
		{
			num = 0;
		}
		selectBtnGroup.ClickButton(num);
	}

	private void OnFabricationClick()
	{
		if (assemblyAmount > 0 && !(costMoney > (float)WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Money)) && CanAssembly(assemblyAmount) && !fabricating)
		{
			if (cur_Yindao != null)
			{
				_ = cur_Yindao.yindao;
			}
			switch (livingType)
			{
			case LivingType.L_ELIXIR:
			case LivingType.L_WINE:
			case LivingType.L_COOK:
				AudioController.PlayBtn("system_pengrenzhong");
				break;
			case LivingType.L_SMELT:
			case LivingType.L_DAB:
			case LivingType.L_SEW:
			case LivingType.L_ORE:
			case LivingType.L_HERB:
			case LivingType.L_WASH:
			case LivingType.L_INTENSIFY:
				AudioController.PlayBtn("system_duanzaozhong");
				break;
			}
			fabricating = true;
			SetFabricateItemState();
			createItems.Clear();
			createItemsRet.Clear();
			StartCoroutine(FabricateItem());
		}
	}

	private IEnumerator FabricateItem()
	{
		float timer = 0f;
		float num = sucRatio;
		float itemCountReduceCountRate = 1f;
		float failTime = UnityEngine.Random.Range(costTime * 0.5f, costTime);
		int num2 = -1;
		bool suc = this.fabrication == Fabrication.Delegate || num >= (float)UnityEngine.Random.Range(0, 100);
		foreach (Mystique mishuMifaEffect in GetMishuMifaEffects(mishu, mifa))
		{
			int[] mishuEffect = Mystique.ParseMishuEffect(mishuMifaEffect);
			switch (mishuMifaEffect.subtype)
			{
			case 2:
				Mystique.GetMishuEffectResult(mishuEffect, ref itemCountReduceCountRate);
				break;
			case 104:
				if (npcEntity.GetMystiqueEffectPoint(mishu) >= 5)
				{
					if (Debuger.EnableLog)
					{
						Debuger.Log("104秘术生效，必定成功");
					}
					suc = true;
					npcEntity.SetMystiqueEffectPoint(mishu, 0);
				}
				else
				{
					npcEntity.ModifyMystiqueEffectPoint(mishu, 1);
					if (Debuger.EnableLog)
					{
						Debuger.LogFormat("104秘术积点加1，当前积点{0}", npcEntity.GetMystiqueEffectPoint(mishu));
					}
				}
				break;
			case 105:
				if (npcEntity.GetMystiqueEffectPoint(mishu) >= 5)
				{
					foreach (int key in qualityRatioDic.Keys)
					{
						if (num2 < key)
						{
							num2 = key;
						}
					}
					npcEntity.SetMystiqueEffectPoint(mishu, 0);
					if (Debuger.EnableLog)
					{
						Debuger.LogFormat("105秘术生效, 得到当前最高品质；{0}", num2);
					}
				}
				else
				{
					npcEntity.ModifyMystiqueEffectPoint(mishu, 1);
					if (Debuger.EnableLog)
					{
						Debuger.LogFormat("105秘术积点加1，当前积点：{0}", npcEntity.GetMystiqueEffectPoint(mishu));
					}
				}
				break;
			}
		}
		assemblyAmount--;
		Item item = new Item();
		createItems.Add(item);
		createItemsRet.Add(suc);
		item.SetOverlap(1);
		item.m_pProtoId = assemblyData.itemId;
		if (Tools.IsStrAvailable(assemblyData.specialItem))
		{
			string[] array = assemblyData.specialItem.Split(",");
			int num3 = int.Parse(array[0]);
			int num4 = int.Parse(array[1]);
			int num5 = 30;
			num4 += (int)WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.DaZhao_CaiDan_JianRen, num5);
			if (UnityEngine.Random.Range(0, 10000) < num4)
			{
				item.m_pProtoId = num3;
			}
		}
		if (num2 != -1)
		{
			item.m_Quality = num2;
		}
		else
		{
			item.m_Quality = Tools.RandomOne(qualityRatioDic);
		}
		item.m_Level = Tools.RandomOne(levelRatioDic);
		item.CreateData(item.m_Quality, item.m_Level);
		switch (livingType)
		{
		case LivingType.L_ELIXIR:
			if (UnityEngine.Random.Range(0f, 1f) <= WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.LianZhi_DanYao_ShuangBei, 0f))
			{
				item.SetOverlap(item.GetOverlap() * 2);
			}
			break;
		case LivingType.L_SMELT:
		case LivingType.L_DAB:
		case LivingType.L_SEW:
			item.m_Tenacity = 0;
			item.m_Sharp = 0;
			item.m_Durability = Tools.GetTSDByQuaAndLvl(2, item.m_pProtoId);
			switch (this.fabrication)
			{
			case Fabrication.Delegate:
			{
				int num8 = 0;
				foreach (long key2 in assemblyData.elements.Keys)
				{
					if (num8 >= 3)
					{
						break;
					}
					ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(key2);
					string[] array2 = itemPrototype.miscvalue2.Split('&');
					item.m_Tenacity += int.Parse(array2[0]) * assemblyData.elements[key2];
					item.m_Sharp += int.Parse(array2[1]) * assemblyData.elements[key2];
					num8++;
				}
				break;
			}
			case Fabrication.SelfMake:
				foreach (UIItemData selfMakeRequestMaterialsData in selfMakeRequestMaterialsDatas)
				{
					FabricateMaterialData fabricateMaterialData = selfMakeRequestMaterialsData as FabricateMaterialData;
					if (fabricateMaterialData.itemid > 0)
					{
						ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(fabricateMaterialData.itemid);
						string[] array2 = itemPrototype.miscvalue2.Split('&');
						int num6 = fabricateMaterialData.amount;
						if (fabricateMaterialData.isFixed)
						{
							num6 = assemblyData.fixedMaterial[fabricateMaterialData.itemid];
						}
						else if (fabricateMaterialData.isMain)
						{
							num6 = assemblyData.mainMaterial[fabricateMaterialData.itemid];
						}
						int num7 = int.Parse(array2[0]);
						if (!fabricateMaterialData.isMain)
						{
							num7 = Mathf.FloorToInt((float)num7 * 0.8f);
						}
						item.m_Tenacity += num7 * num6;
						num7 = int.Parse(array2[1]);
						if (!fabricateMaterialData.isMain)
						{
							num7 = Mathf.FloorToInt((float)num7 * 0.8f);
						}
						item.m_Sharp += num7 * num6;
					}
				}
				break;
			}
			item.m_Tenacity = Mathf.Clamp(item.m_Tenacity, assemblyData.request, Mathf.FloorToInt((float)assemblyData.request / 0.8f * 1.2f));
			item.m_Sharp = Mathf.FloorToInt((float)item.m_Sharp / 0.8f * 1.2f);
			break;
		}
		if (item != null && WorldManager.Instance?.m_PlayerEntity != null)
		{
			if (!WorldManager.Instance.m_PlayerEntity.livingMakedItems.ContainsKey(item.m_pProtoId))
			{
				WorldManager.Instance.m_PlayerEntity.livingMakedItems[item.m_pProtoId] = 1;
			}
			else
			{
				WorldManager.Instance.m_PlayerEntity.livingMakedItems[item.m_pProtoId]++;
			}
		}
		bool vigorNeed = true;
		bool materialNeed = true;
		if (mishu > 0)
		{
			Mystique info = Mystique.GetInfo(int.Parse(Mystique.GetInfo(mishu).useEffect));
			Mystique.MishuEffect subtype = (Mystique.MishuEffect)info.subtype;
			int[] array3 = Mystique.ParseMishuEffect(info);
			switch (subtype)
			{
			case Mystique.MishuEffect.TiShengChengPinNaiJiu:
			{
				int original8 = item.m_Durability;
				Mystique.GetMishuEffectResult(array3, ref original8);
				item.m_Durability = original8;
				break;
			}
			case Mystique.MishuEffect.TiShengChengPinJianRen:
			{
				int original2 = item.m_Tenacity;
				Mystique.GetMishuEffectResult(array3, ref original2);
				item.m_Tenacity = original2;
				break;
			}
			case Mystique.MishuEffect.TiShengChengPinFengRui:
			{
				int original = item.m_Sharp;
				Mystique.GetMishuEffectResult(array3, ref original);
				item.m_Sharp = original;
				break;
			}
			case Mystique.MishuEffect.TiShengCiTiaoChuXianGaiLv:
			{
				ItemPrototype itemPrototype = item.Proto_NOS();
				int original3 = itemPrototype.wordentrycountMin;
				Mystique.GetMishuEffectResult(array3, ref original3);
				item.m_WordEntryList = item.CreateOrWashWordEntry(original3, itemPrototype.wordentrycountMax + 1);
				break;
			}
			case Mystique.MishuEffect.BuXiaoHaoJingLi:
				vigorNeed = false;
				break;
			case Mystique.MishuEffect.ZengJiaChanLiang:
			{
				Item item3 = new Item();
				item3.CreateData(item);
				createItems.Add(item3);
				createItemsRet.Add(item: true);
				break;
			}
			case Mystique.MishuEffect.BenCiDaZaoEWaiZengZhangDaZaoLeiXingDuiYingShuXing:
				if (!WorldManager.Instance.m_PlayerEntity.IsReachProficiency(Tools.GetAttriTypeByLiveSkillType(LivingType)))
				{
					npcEntity.m_AttriManager.ModAttriField(Tools.GetAttriTypeByLiveSkillType(LivingType), array3[0]);
				}
				break;
			case Mystique.MishuEffect.TiShengZhuYaoCaiLiaoJianRen:
			{
				int original7 = item.m_Tenacity;
				Mystique.GetMishuEffectResult(array3, ref original7);
				item.m_Tenacity = original7;
				break;
			}
			case Mystique.MishuEffect.TiShengZhuYaoShiYongCaiFengRui:
			{
				int original6 = item.m_Sharp;
				Mystique.GetMishuEffectResult(array3, ref original6);
				item.m_Sharp = original6;
				break;
			}
			case Mystique.MishuEffect.TiShengSuoYouShiYongCaiLiaoFengRui:
				item.m_Sharp = 0;
				switch (this.fabrication)
				{
				case Fabrication.Delegate:
				{
					for (int j = 0; j < delegateRequestMaterials.Count; j++)
					{
						ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype((delegateRequestMaterials[j] as FabricateMaterialData).itemid);
						int original3 = int.Parse(itemPrototype.miscvalue2.Split('&')[1]);
						Mystique.GetMishuEffectResult(array3, ref original3);
						item.m_Sharp += original3 * (delegateRequestMaterials[j] as FabricateMaterialData).amount;
					}
					break;
				}
				case Fabrication.SelfMake:
					foreach (UIItemData selfMakeRequestMaterialsData2 in selfMakeRequestMaterialsDatas)
					{
						FabricateMaterialData fabricateMaterialData3 = selfMakeRequestMaterialsData2 as FabricateMaterialData;
						if (fabricateMaterialData3.itemid > 0)
						{
							ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(fabricateMaterialData3.itemid);
							int original3 = int.Parse(itemPrototype.miscvalue2.Split('&')[1]);
							Mystique.GetMishuEffectResult(array3, ref original3);
							item.m_Sharp += original3 * fabricateMaterialData3.amount;
						}
					}
					break;
				}
				break;
			case Mystique.MishuEffect.TiShengSuoYouShiYongCaiLiaoJianRen:
				item.m_Tenacity = 0;
				switch (this.fabrication)
				{
				case Fabrication.Delegate:
				{
					for (int i = 0; i < delegateRequestMaterials.Count; i++)
					{
						ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype((delegateRequestMaterials[i] as FabricateMaterialData).itemid);
						int original3 = int.Parse(itemPrototype.miscvalue2.Split('&')[0]);
						Mystique.GetMishuEffectResult(array3, ref original3);
						item.m_Tenacity += original3 * (delegateRequestMaterials[i] as FabricateMaterialData).amount;
					}
					break;
				}
				case Fabrication.SelfMake:
					foreach (UIItemData selfMakeRequestMaterialsData3 in selfMakeRequestMaterialsDatas)
					{
						FabricateMaterialData fabricateMaterialData2 = selfMakeRequestMaterialsData3 as FabricateMaterialData;
						if (fabricateMaterialData2.itemid > 0)
						{
							ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(fabricateMaterialData2.itemid);
							int original3 = int.Parse(itemPrototype.miscvalue2.Split('&')[0]);
							Mystique.GetMishuEffectResult(array3, ref original3);
							item.m_Tenacity += original3 * fabricateMaterialData2.amount;
						}
					}
					break;
				}
				break;
			case Mystique.MishuEffect.ShiChengPinDeFengRuiEWaiZengJia:
			{
				int original5 = item.m_Sharp;
				Mystique.GetMishuEffectResult(array3, ref original5);
				item.m_Sharp = original5;
				break;
			}
			case Mystique.MishuEffect.XiaoFuDuTiShengTouRuCaiLiaoKeYiNaRuJiSuanDeZongJianRenZhiShangXian:
			{
				int original4 = item.m_Tenacity;
				Mystique.GetMishuEffectResult(array3, ref original4);
				item.m_Tenacity = original4;
				break;
			}
			case Mystique.MishuEffect.MeiCiDuiYingShiYongMiShuHou_JiDian1Dian_DaDao5Dian_XiaCiShiYongYiDingShuangBeiChanWu:
				if (npcEntity.GetMystiqueEffectPoint(mishu) >= 5)
				{
					Item item2 = new Item();
					item2.CreateData(item);
					createItems.Add(item2);
					createItemsRet.Add(item: true);
					npcEntity.SetMystiqueEffectPoint(mishu, 0);
					if (Debuger.EnableLog)
					{
						Debuger.Log("106秘术生效，得到双倍产物");
					}
				}
				else
				{
					npcEntity.ModifyMystiqueEffectPoint(mishu, 1);
					if (Debuger.EnableLog)
					{
						Debuger.LogFormat("106秘术积点加1，当前积点{0}", npcEntity.GetMystiqueEffectPoint(mishu));
					}
				}
				break;
			case Mystique.MishuEffect.CunZaiJiDianShi_ShiYongCiMishi_KouChu1JiDian_TiShengZhuangBeiShuXing:
			{
				if (item.GetEquip() == null)
				{
					break;
				}
				long maxMystique = npcEntity.GetMaxMystique();
				if (maxMystique == -1)
				{
					break;
				}
				npcEntity.ModifyMystiqueEffectPoint(maxMystique, -1);
				Dictionary<int, int> dictionary = new Dictionary<int, int>();
				foreach (int key3 in item.m_BaseAttri.Keys)
				{
					int original3 = item.m_BaseAttri[key3];
					Mystique.GetMishuEffectResult(array3, ref original3);
					dictionary.Add(key3, original3);
				}
				foreach (int key4 in dictionary.Keys)
				{
					item.m_BaseAttri[key4] = dictionary[key4];
				}
				if (Debuger.EnableLog)
				{
					Debuger.Log("107秘术生效，扣除积点提升装备属性");
				}
				break;
			}
			case Mystique.MishuEffect.MeiCiDuiYingShiYongMiShuHou_JiDian1Dian_DaDao5Dian_XiaCiShiYongDaZaoBuXiaoHaoCaiLiao:
				if (npcEntity.GetMystiqueEffectPoint(mishu) < 5)
				{
					npcEntity.ModifyMystiqueEffectPoint(mishu, 1);
					if (Debuger.EnableLog)
					{
						Debuger.LogFormat("108秘术积点加1，当前积点{0}", npcEntity.GetMystiqueEffectPoint(mishu));
					}
				}
				else
				{
					npcEntity.SetMystiqueEffectPoint(mishu, 0);
					materialNeed = false;
					if (Debuger.EnableLog)
					{
						Debuger.Log("108秘术生效，不消耗材料");
					}
				}
				break;
			case Mystique.MishuEffect.ShiYongChaoGuoYiDingCiShuHou_ZaiXianRuPingJingHouKeYiYongYuChongPoYiCiPingJing:
				if (!WorldManager.Instance.m_PlayerEntity.livingMishu109UseTime.ContainsKey((int)livingType))
				{
					WorldManager.Instance.m_PlayerEntity.livingMishu109UseTime.Add((int)livingType, 0);
				}
				WorldManager.Instance.m_PlayerEntity.livingMishu109UseTime[(int)livingType]++;
				if (WorldManager.Instance.m_PlayerEntity.livingMishu109UseTime[(int)livingType] >= array3[0])
				{
					if (WorldManager.Instance.m_PlayerEntity.IsReachProficiency(Tools.GetAttriTypeByLiveSkillType(livingType)))
					{
						Tools.ShowItemUsedPop(LocalString.tupopinjing);
					}
					WorldManager.Instance.m_PlayerEntity.livingMishu109UseTime[(int)livingType] = 0;
					WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(Tools.GetAttriTypeByLiveSkillType(livingType), array3[1]);
				}
				break;
			}
		}
		float startTime = WorldManager.Instance.m_PlayerEntity.m_GamePlayedSecond;
		float endTime = WorldManager.Instance.m_PlayerEntity.m_GamePlayedSecond + costTime * 60f;
		double startQuestTime = PlayerQuest.mainQuestTimeSecond;
		double endQuestTime = PlayerQuest.mainQuestTimeSecond + (double)(costTime * 60f);
		while (timer < costTime)
		{
			timer += Time.unscaledDeltaTime;
			progressImg.fillAmount = timer / costTime;
			WorldManager.Instance.m_PlayerEntity.m_GamePlayedSecond = Mathf.Lerp(startTime, endTime, timer / costTime);
			PlayerQuest.mainQuestTimeSecond = Mathf.Lerp((int)startQuestTime, (int)endQuestTime, timer / costTime);
			if (!suc && timer > failTime)
			{
				break;
			}
			yield return null;
		}
		if (materialNeed)
		{
			switch (this.fabrication)
			{
			case Fabrication.Delegate:
			{
				WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.Money, -Mathf.RoundToInt(costMoney));
				for (int k = 0; k < delegateRequestMaterials.Count; k++)
				{
					FabricateMaterialData fabricateMaterialData5 = delegateRequestMaterials[k] as FabricateMaterialData;
					int amount2 = Mathf.RoundToInt((float)fabricateMaterialData5.amount * itemCountReduceCountRate);
					Storage.RemoveItem(fabricateMaterialData5.itemid, amount2);
				}
				break;
			}
			case Fabrication.SelfMake:
				WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.Money, -Mathf.RoundToInt(costMoney));
				foreach (UIItemData selfMakeRequestMaterialsData4 in selfMakeRequestMaterialsDatas)
				{
					FabricateMaterialData fabricateMaterialData4 = selfMakeRequestMaterialsData4 as FabricateMaterialData;
					if (fabricateMaterialData4.itemid > 0 && fabricateMaterialData4.amount > 0)
					{
						int amount = Mathf.RoundToInt((float)fabricateMaterialData4.amount * itemCountReduceCountRate);
						Storage.RemoveItem(fabricateMaterialData4.itemid, amount);
					}
				}
				break;
			}
		}
		if (vigorNeed)
		{
			Fabrication fabrication = this.fabrication;
			if (fabrication != Fabrication.Delegate && fabrication == Fabrication.SelfMake)
			{
				WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.FieldJingLi, -Mathf.RoundToInt(costVigor));
				HintUILayer.Instance.PopGetItemMsg($"{LocalString.attriName_jingli} x {Mathf.RoundToInt(costVigor)}", "<color=#2EDFA3>" + LocalString.kouchu + "</color>");
			}
		}
		if (mifa > 0)
		{
			for (int l = 0; l < mifaRequestMaterialDatas.Count; l++)
			{
				if (Storage.GetItemCount(mifaRequestMaterialDatas[l].itemid) < mifaRequestMaterialDatas[l].amount)
				{
					mifa = 0L;
					break;
				}
			}
			for (int m = 0; m < mifaRequestMaterialDatas.Count; m++)
			{
				Storage.RemoveItem(mifaRequestMaterialDatas[m].itemid, mifaRequestMaterialDatas[m].amount);
			}
			int[] array4 = Mystique.ParseMifaEffect(mifa);
			for (int n = 0; n < array4.Length; n++)
			{
				WordEntry wordEntry = WordEntry.GetWordEntry(array4[n]);
				if (wordEntry != null)
				{
					WordEntryItem item4 = new WordEntryItem(array4[n], UnityEngine.Random.Range(wordEntry.min, wordEntry.max + 1));
					item.m_WordEntryList.Add(item4);
				}
			}
			RefreshMiFa();
		}
		m_IsDoingFabrication = true;
		WorldManager.Instance.m_PlayerEntity.AddSkillProficiency(suc, Tools.GetAttriTypeByLiveSkillType(livingType));
		WorldManager.Instance.m_PlayerEntity.m_DaZhaoCiShu++;
		if (WorldManager.Instance.m_PlayerEntity.m_DaZhaoCiShu >= 30)
		{
			WorldManager.Instance.m_PlayerEntity.m_DaZhaoCiShu = 0;
			PlayerController.Instance?.OnVigorChanged((int)WorldManager.Instance.m_PlayerEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.DaZhaoHuiFuJingLi, 0f));
		}
		if (suc)
		{
			item.m_MaxTenacity = item.m_Tenacity;
			if (item.m_pProtoId != assemblyData.itemId)
			{
				(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).PopTiShiMsg(LocalString.havecegg + item.NameDes_NOS);
			}
			else
			{
				(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).PopTiShiMsg(string.Format(LocalString.makesuccess, item.NameDes_NOS));
			}
			Singleton<EntrustGlobalManager>.Instance.OnPlayerZhiZuoItem(item);
		}
		else
		{
			(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).PopTiShiMsg(string.Format(LocalString.makefail, item.NameDes_NOS));
		}
		Refresh(showPop: false);
		if (assemblyAmount <= 0)
		{
			if (itemId > 0)
			{
				Storage.RemoveItem(itemId, itemNum);
				itemId = 0L;
				RefreshCailiao();
			}
			switch (this.fabrication)
			{
			case Fabrication.Delegate:
				assemblyAmount = 1;
				Refresh(showPop: false);
				break;
			}
			fabricationResult.ShowResult();
			fabricating = false;
			SetFabricateItemState();
			switch (livingType)
			{
			case LivingType.L_ELIXIR:
			case LivingType.L_WINE:
			case LivingType.L_COOK:
				AudioController.PlayBtn("system_pengrenjs");
				break;
			case LivingType.L_SMELT:
			case LivingType.L_DAB:
			case LivingType.L_SEW:
			case LivingType.L_ORE:
			case LivingType.L_HERB:
			case LivingType.L_WASH:
			case LivingType.L_INTENSIFY:
				AudioController.PlayBtn("system_duanzaojs");
				break;
			}
			m_IsDoingFabrication = false;
		}
		else
		{
			StartCoroutine(FabricateItem());
		}
	}

	private void OnIncreaseClick()
	{
		if (!fabricating && (!((assemblyAmount >= 1) & (itemPrototype.itemId >= 50500)) || itemPrototype.itemId >= 51000))
		{
			if (!CanAssembly(assemblyAmount))
			{
				assemblyAmount = 1;
				amountText2.SetLocalText(assemblyAmount.ToString());
			}
			if (CanAssembly(assemblyAmount + 1))
			{
				assemblyAmount++;
				Refresh(showPop: false, recal: false);
			}
			switch (livingType)
			{
			case LivingType.L_ELIXIR:
			case LivingType.L_WINE:
			case LivingType.L_COOK:
				AudioController.PlayBtn("system_pengrencl");
				break;
			case LivingType.L_SMELT:
			case LivingType.L_DAB:
			case LivingType.L_SEW:
			case LivingType.L_ORE:
			case LivingType.L_HERB:
			case LivingType.L_WASH:
			case LivingType.L_INTENSIFY:
				AudioController.PlayBtn("system_duanzaocl");
				break;
			}
		}
	}

	private void OnDereaseClick()
	{
		if (!fabricating)
		{
			if (assemblyAmount - 1 > 0)
			{
				assemblyAmount--;
				Refresh(showPop: false, recal: false);
			}
			switch (livingType)
			{
			case LivingType.L_ELIXIR:
			case LivingType.L_WINE:
			case LivingType.L_COOK:
				AudioController.PlayBtn("system_pengrencl");
				break;
			case LivingType.L_SMELT:
			case LivingType.L_DAB:
			case LivingType.L_SEW:
			case LivingType.L_ORE:
			case LivingType.L_HERB:
			case LivingType.L_WASH:
			case LivingType.L_INTENSIFY:
				AudioController.PlayBtn("system_duanzaocl");
				break;
			}
		}
	}

	private void OnSelfMakeMaterialClickNew()
	{
		WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetAllItems(IncEqu: true);
		MaterialSelectView obj = MainUILayer.Instance.FindOrElsePushForm("MaterialSelectView") as MaterialSelectView;
		int subtype = ((livingType >= LivingType.L_SEW && livingType <= LivingType.L_COOK) ? 1 : 0);
		obj.SetFiltrate(Filtrate.Cailiao, hasExtra: false, subtype);
		obj.SetShowType(ShowType.ShowQuality);
		obj.ShowBag();
		obj.OnChooseItemCallBack = delegate(Item item, int num)
		{
			itemId = item.GetItemPro().itemId;
			itemNum = num;
			bool flag = item.m_Select;
			_ = item.m_pProtoId;
			bool flag2 = true;
			Refresh();
			List<Item> addedMaterials = GetAddedMaterials();
			Item item2 = null;
			if (item != null)
			{
				for (int i = 0; i < addedMaterials.Count; i++)
				{
					if (addedMaterials[i] != null && addedMaterials[i].m_pProtoId == item.m_pProtoId)
					{
						item2 = addedMaterials[i];
						break;
					}
				}
			}
			if (item2 != null)
			{
				addedMaterials.Remove(item2);
			}
			if (flag2 && flag)
			{
				addedMaterials.Add(item);
			}
		};
		if (cur_Yindao != null && cur_Yindao.yindao)
		{
			SetBagInputText();
		}
	}

	private void OnSelfMakeMaterialClick()
	{
		if (fabricating)
		{
			return;
		}
		WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetAllItems(IncEqu: true);
		BagTipView obj = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_BAG_TIP_VIEW, "BagTipView") as BagTipView;
		obj.SetHoverToSelectItemDontClose(hoverToSelectItem: true);
		obj.SetItemDetailLeft(left: true);
		int subtype = ((livingType >= LivingType.L_SEW && livingType <= LivingType.L_COOK) ? 1 : 0);
		obj.SetFiltrate(Filtrate.Cailiao, hasExtra: false, subtype);
		selectData = m_CurrentSelectFabicationMaterialSlot.GetItemData<FabricateMaterialData>();
		BagTipSet();
		obj.SetMultiSelect();
		obj.SetBagPreSelections(GetAddedMaterials());
		obj.ShowBag(WorldManager.Instance.m_PlayerEntity.guid, bagPos, autoSelect: false);
		obj.OnChooseItemCallBack = delegate(BagNewNewItemUI item)
		{
			if (!(m_CurrentSelectFabicationMaterialSlot == null))
			{
				bool isSelected = item.IsSelected;
				long num = ((item != null) ? item.data.m_pProtoId : 0);
				bool flag = true;
				foreach (UIItemData selfMakeRequestMaterialsData in selfMakeRequestMaterialsDatas)
				{
					FabricateMaterialData fabricateMaterialData = selfMakeRequestMaterialsData as FabricateMaterialData;
					if (!fabricateMaterialData.isMain && !fabricateMaterialData.isFixed && fabricateMaterialData.itemid > 0 && fabricateMaterialData.itemid == num)
					{
						flag = false;
						fabricateMaterialData.Reset(0L);
					}
				}
				if (flag && isSelected)
				{
					m_CurrentSelectFabicationMaterialSlot.GetItemData<FabricateMaterialData>().Reset(num, 1);
				}
				Refresh();
				List<Item> addedMaterials = GetAddedMaterials();
				Item item2 = null;
				if (item != null)
				{
					for (int i = 0; i < addedMaterials.Count; i++)
					{
						if (addedMaterials[i] != null && addedMaterials[i].m_pProtoId == item.data.m_pProtoId)
						{
							item2 = addedMaterials[i];
							break;
						}
					}
				}
				if (item2 != null)
				{
					addedMaterials.Remove(item2);
				}
				if (flag && isSelected)
				{
					addedMaterials.Add(item.data);
				}
				(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_BAG_TIP_VIEW, "BagTipView") as BagTipView).SetPreSelectionsRefresh(addedMaterials);
			}
		};
	}

	public void BagTipSet()
	{
		FabricateMaterialData fabricateMaterialData = selectData;
		List<long> list = new List<long>();
		foreach (long key in assemblyData.mainMaterial.Keys)
		{
			list.Add(key);
		}
		if ((!fabricateMaterialData.isMain || fabricateMaterialData.isFixed) && !fabricateMaterialData.isMain)
		{
			_ = fabricateMaterialData.isFixed;
		}
	}

	private void SetBagInputText()
	{
	}

	public List<Item> GetAddedMaterials()
	{
		List<Item> list = new List<Item>();
		foreach (UIItemData selfMakeRequestMaterialsData in selfMakeRequestMaterialsDatas)
		{
			FabricateMaterialData fabricateMaterialData = selfMakeRequestMaterialsData as FabricateMaterialData;
			if (!fabricateMaterialData.isFixed && fabricateMaterialData.itemid > 0)
			{
				list.Add(Storage.GetFirstItem(fabricateMaterialData.itemid));
			}
		}
		return list;
	}

	private void OnCailiaoClick()
	{
		if (!fabricating)
		{
			OnSelfMakeMaterialClickNew();
		}
	}

	private void OnMiShuClick()
	{
		if (fabricating)
		{
			return;
		}
		List<UIItemData> list = new List<UIItemData>();
		for (int i = 0; i < npcEntity.GetMystiques()?.Count; i++)
		{
			int num = npcEntity.GetMystiques()[i];
			if (Mystique.GetInfo(num).type == 1 && Mystique.GetInfo(num).subtype == (int)livingType)
			{
				list.Add(new FabricateMaterialData(num));
			}
		}
		if (list.Count == 0)
		{
			Tools.ShowItemUsedPop(LocalString.nohavemishu);
			return;
		}
		if (MystiquePanel.Instance.isOpen)
		{
			MystiquePanel.Instance.Close();
			return;
		}
		selectPanel.OpenPanel(list, isMiShu: true);
		selectPanel.OnChooseItemCallBack = delegate(long id)
		{
			OnChooseMystiqueNew(id);
		};
	}

	public void OnChooseMystiqueNew(long id)
	{
		switch ((Mystique.MystiqueType)Mystique.GetInfo(id).type)
		{
		case Mystique.MystiqueType.Mishu:
			ChangeCost(id, Mystique.MystiqueType.Mishu);
			mishu = ((mishu == id) ? 0 : id);
			Refresh(showPop: false);
			break;
		case Mystique.MystiqueType.Mifa:
			ChangeCost(id, Mystique.MystiqueType.Mifa);
			mifa = ((mifa == id) ? 0 : id);
			Refresh(showPop: false);
			break;
		}
	}

	private void OnMiFaClick()
	{
		if (fabricating)
		{
			return;
		}
		List<FabricateMaterialData> list = new List<FabricateMaterialData>();
		for (int i = 0; i < npcEntity.GetMystiques()?.Count; i++)
		{
			int num = npcEntity.GetMystiques()[i];
			if (Mystique.GetInfo(num).type == 2 && Mystique.GetInfo(num).subtype == (int)livingType)
			{
				list.Add(new FabricateMaterialData(num));
			}
		}
		if (list.Count == 0)
		{
			Tools.ShowItemUsedPop(LocalString.nohavemifa);
			return;
		}
		if (MystiquePanel.Instance.isOpen)
		{
			MystiquePanel.Instance.Close();
			return;
		}
		list.Sort(delegate(FabricateMaterialData a, FabricateMaterialData b)
		{
			if (a == null || b == null)
			{
				return -1;
			}
			Mystique info = Mystique.GetInfo(a.itemid);
			Mystique info2 = Mystique.GetInfo(b.itemid);
			if (info == null || info2 == null)
			{
				return -1;
			}
			return (info.level <= info2.level) ? 1 : (-1);
		});
		selectPanel.OpenPanel(((IEnumerable<FabricateMaterialData>)list).Select((Func<FabricateMaterialData, UIItemData>)((FabricateMaterialData e) => e)).ToList(), isMiShu: false);
		selectPanel.OnChooseItemCallBack = delegate(long id)
		{
			OnChooseMystiqueNew(id);
		};
	}

	private void OnEditAmountEnd(string arg0)
	{
		if (int.TryParse(arg0, out var result))
		{
			if (result > assemblyMaxAmount)
			{
				result = assemblyMaxAmount;
			}
			assemblyAmount = result;
			Refresh();
		}
	}

	private void SetFabricateItemState()
	{
		progressImg.fillAmount = 0f;
		selectBtnGroup.Interactable = !fabricating;
		selectGrid.clickDisable = !fabricating;
		mishuBtn2.interactable = !fabricating;
		mifaBtn2.interactable = !fabricating;
		cailiaoBtn.interactable = !fabricating;
		fabricationBtn1.interactable = !fabricating;
		fabricationBtn2.interactable = !fabricating;
		increaseBtn.interactable = !fabricating;
		decreaseBtn.interactable = !fabricating;
		_InputField.interactable = !fabricating;
	}

	public override void Close()
	{
		if (!fabricating)
		{
			base.Close();
			if (fabricationResult.gameObject.activeInHierarchy || fabricationResult.gameObject.activeSelf)
			{
				fabricationResult.OnCloseResult();
			}
			switch (livingType)
			{
			case LivingType.L_ELIXIR:
				AudioController.PlayBtn("system_duanzaoguan");
				break;
			case LivingType.L_WINE:
				AudioController.PlayBtn("system_duanzaoguan");
				break;
			case LivingType.L_COOK:
				AudioController.PlayBtn("system_pengrenguan");
				break;
			case LivingType.L_SMELT:
				AudioController.PlayBtn("system_duanzaoguan");
				break;
			case LivingType.L_DAB:
				AudioController.PlayBtn("system_duanzaoguan");
				break;
			case LivingType.L_SEW:
				AudioController.PlayBtn("system_duanzaoguan");
				break;
			case LivingType.L_ORE:
				AudioController.PlayBtn("system_duanzaoguan");
				break;
			case LivingType.L_HERB:
				AudioController.PlayBtn("system_duanzaoguan");
				break;
			case LivingType.L_WASH:
				AudioController.PlayBtn("system_duanzaoguan");
				break;
			case LivingType.L_INTENSIFY:
				AudioController.PlayBtn("system_duanzaoguan");
				break;
			}
		}
	}

	public void OnClickClose()
	{
		if (selectPanel.gameObject.activeSelf)
		{
			selectPanel.Close();
		}
		else if (fabricationResult.gameObject.activeInHierarchy || fabricationResult.gameObject.activeSelf)
		{
			fabricationResult.OnCloseResult();
		}
		else if (!Form.SafeClose(GetFormType()))
		{
			Close();
		}
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_FABRICATION;
	}

	private void RefreshRateRect(RectTransform rect, List<KeyValuePair<string, string>> qualityPairs)
	{
		for (int i = 0; i < rect.childCount; i++)
		{
			rect.GetChild(i).SetActivate(active: false);
		}
		int num = qualityPairs.Count - rect.childCount;
		GameObject original = rect.GetChild(0).gameObject;
		for (int j = 0; j < num; j++)
		{
			UnityEngine.Object.Instantiate(original, rect);
		}
		for (int k = 0; k < qualityPairs.Count; k++)
		{
			Transform child = rect.GetChild(k);
			child.GetChildComponentRecursively<TextMeshProUGUI>("Txt_Quality").SetLocalText(qualityPairs[k].Key);
			child.GetChildComponentRecursively<TextMeshProUGUI>("Txt_Ratio").SetLocalText(qualityPairs[k].Value);
			child.SetActivate(active: true);
		}
	}

	private static List<KeyValuePair<string, string>> RatioToString(Dictionary<int, int> ratioDic, int sum, bool quality, int sucRatio = -1, bool useColor = true)
	{
		string[] array = (quality ? LocalStringArray.QualityDes : LocalStringArray.LevelDes);
		List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
		foreach (KeyValuePair<int, int> item in ratioDic)
		{
			string empty = string.Empty;
			empty = ((!useColor) ? $"<color=#cbd1d1>{array[item.Key]}</color>" : string.Format(Tools.GetQualityColorStr(item.Key), array[item.Key]));
			string value = $"<color=#f0f0f0>{(float)item.Value / 100f}%</color>";
			list.Add(new KeyValuePair<string, string>(empty, value));
		}
		return list;
	}

	public int GetSelfMakeRequestMaterialsCount(FabricateMaterialData data)
	{
		int result = 0;
		if (data.itemid == 0L)
		{
			return result;
		}
		return (assemblyAmount > 0) ? (data.amount * assemblyAmount) : data.amount;
	}

	public bool CanAssembly(AssemblyData data)
	{
		switch (fabrication)
		{
		case Fabrication.Delegate:
			if (data.money > WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Money))
			{
				return false;
			}
			foreach (KeyValuePair<long, int> element in data.elements)
			{
				if (Storage.GetItemCount(element.Key) < element.Value)
				{
					return false;
				}
			}
			break;
		case Fabrication.SelfMake:
			if (data.vigor > WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.FieldJingLi))
			{
				return false;
			}
			foreach (KeyValuePair<long, int> item in data.fixedMaterial)
			{
				if (Storage.GetItemCount(item.Key) < item.Value)
				{
					return false;
				}
			}
			foreach (KeyValuePair<long, int> item2 in data.mainMaterial)
			{
				if (Storage.GetItemCount(item2.Key) < item2.Value)
				{
					return false;
				}
			}
			break;
		}
		return true;
	}

	public static bool Initialized()
	{
		if (instance == null)
		{
			return false;
		}
		if (!instance.gameObject.activeInHierarchy)
		{
			return false;
		}
		return true;
	}

	public NpcInteract.INTERACT_TYPE GetInteractTypeByLivingType(LivingType livingType)
	{
		NpcInteract.INTERACT_TYPE result = NpcInteract.INTERACT_TYPE.IT_INTERACT;
		switch (livingType)
		{
		case LivingType.L_ELIXIR:
			result = NpcInteract.INTERACT_TYPE.IT_ELIXIR;
			break;
		case LivingType.L_SMELT:
			result = NpcInteract.INTERACT_TYPE.IT_SMELT;
			break;
		case LivingType.L_DAB:
			result = NpcInteract.INTERACT_TYPE.IT_DAB;
			break;
		case LivingType.L_SEW:
			result = NpcInteract.INTERACT_TYPE.IT_SEW;
			break;
		case LivingType.L_WINE:
			result = NpcInteract.INTERACT_TYPE.IT_WINE;
			break;
		case LivingType.L_COOK:
			result = NpcInteract.INTERACT_TYPE.IT_COOK;
			break;
		}
		return result;
	}

	public string GetConditionLessStr()
	{
		string result = string.Empty;
		switch (livingType)
		{
		case LivingType.L_ELIXIR:
			result = LocalString.fabricationtip;
			break;
		case LivingType.L_SMELT:
			result = LocalString.fabricationtip2;
			break;
		case LivingType.L_DAB:
			result = LocalString.fabricationtip3;
			break;
		case LivingType.L_SEW:
			result = LocalString.fabricationtip4;
			break;
		case LivingType.L_WINE:
			result = LocalString.fabricationtip5;
			break;
		case LivingType.L_COOK:
			result = LocalString.fabricationtip6;
			break;
		}
		return result;
	}

	private List<Mystique> GetMishuMifaEffects(long mishu, long mifa)
	{
		List<Mystique> list = new List<Mystique>();
		if (mishu != 0L)
		{
			Mystique info = Mystique.GetInfo(mishu);
			if (info != null && int.TryParse(info.useEffect, out var result))
			{
				if (Debuger.EnableLog)
				{
					Debuger.Log("useEffect:" + result);
				}
				Mystique info2 = Mystique.GetInfo(result);
				if (info2 != null)
				{
					list.Add(info2);
				}
				else if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("id:{0} 的 Mystique 不存在 ", result);
				}
			}
		}
		if (mifa != 0L)
		{
			Mystique info3 = Mystique.GetInfo(mifa);
			if (info3 != null && int.TryParse(info3.useEffect2, out var result2))
			{
				if (Debuger.EnableLog)
				{
					Debuger.Log("useEffect:" + result2);
				}
				Mystique info4 = Mystique.GetInfo(result2);
				if (info4 != null)
				{
					list.Add(info4);
				}
				else if (Debuger.EnableLog)
				{
					Debuger.LogErrorFormat("id:{0} 的 Mystique 不存在 ", result2);
				}
			}
		}
		return list;
	}

	public void SelectSlot(FabicationMaterialSlot slot)
	{
		m_CurrentSelectFabicationMaterialSlot = slot;
		OnSelfMakeMaterialClick();
	}
}
