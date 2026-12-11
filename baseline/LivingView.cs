using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LivingView : Form
{
	private enum EventType
	{
		None,
		Value,
		Entry,
		Multiply,
		NoCost,
		Quality
	}

	[SerializeField]
	private Button btnMake;

	[SerializeField]
	private Button btnCancel;

	[SerializeField]
	private Button btnDecrease;

	[SerializeField]
	private Button btnIncrease;

	[SerializeField]
	private Button btnClose;

	[SerializeField]
	private Button btnSwitchSkill;

	[SerializeField]
	private Button btnMidItem;

	[SerializeField]
	private Button btnHelp;

	[SerializeField]
	private Button btnComfirm;

	[SerializeField]
	private Button btnCloseLeft;

	[SerializeField]
	private TextMeshProUGUI txtTitle;

	[SerializeField]
	private TextMeshProUGUI txtProperty;

	[SerializeField]
	private TextMeshProUGUI txtReason;

	[SerializeField]
	private TextMeshProUGUI txtSkillDes;

	[SerializeField]
	private TextMeshProUGUI txtTargetNum;

	[SerializeField]
	private TextMeshProUGUI txtCurMaterial;

	[SerializeField]
	private TextMeshProUGUI txtMenuTitle;

	[SerializeField]
	private TextMeshProUGUI txtRate;

	[SerializeField]
	private TextMeshProUGUI txtMoney;

	[SerializeField]
	private TextMeshProUGUI txtTime;

	[SerializeField]
	private TextMeshProUGUI txtVigor;

	[SerializeField]
	private Image targetImage;

	[SerializeField]
	private Image targetItemBG;

	[SerializeField]
	private Image targetItemImg;

	[SerializeField]
	private InputField countInput;

	[SerializeField]
	private ActionExecuter actionExecuter;

	[SerializeField]
	private RectTransform rtf_ResultView;

	[Header("Menu")]
	[SerializeField]
	private GameObject tips;

	[SerializeField]
	private GameObject viewLeft;

	[SerializeField]
	private GameObject rootWeapon;

	[SerializeField]
	private GameObject rootOther;

	[SerializeField]
	private GameObject rootUseSkill;

	[Header("结算界面")]
	[SerializeField]
	private GameObject popUpView;

	[SerializeField]
	private Button btnPopClose;

	[SerializeField]
	private Button btnMask;

	[SerializeField]
	private TextMeshProUGUI resultDes;

	[SerializeField]
	private GameObject failedObj;

	[SerializeField]
	private TextMeshProUGUI reasonDes;

	[SerializeField]
	private TextMeshProUGUI txtFailed;

	[SerializeField]
	private GameObject succeedObj;

	[SerializeField]
	private TextMeshProUGUI txtResult;

	[SerializeField]
	private TextMeshProUGUI[] txtProDes;

	[SerializeField]
	private Image imgQuality;

	[SerializeField]
	private Image imgItem;

	[SerializeField]
	private List<TextMeshProUGUI> txtesDes;

	[Header("材料Tip")]
	public GameObject itemTipObj;

	[Header("列表管理")]
	[SerializeField]
	private UIItemGrid selectGrid;

	[SerializeField]
	private UIItemGrid materialGrid;

	[Header("菜单选择列表翻页")]
	[SerializeField]
	private ButtonScrollPage weaponPage;

	[SerializeField]
	private ButtonScrollPage otherPage;

	[SerializeField]
	private LivingItemSlot[] weaponSlots;

	[SerializeField]
	private LivingItemSlot[] otherSlots;

	[Header("信息页面")]
	[SerializeField]
	private ItemDetailView detailView;

	[HideInInspector]
	public int weaponPageSelectedID;

	[HideInInspector]
	public int otherPageSelectedID;

	private int inputNum;

	private bool isViewLeftShow;

	private bool isUseSkillShow;

	private bool isSpeialShow;

	private bool isTipsShow;

	private bool cancel;

	private bool valueBigger;

	private float tipShowTime = 3f;

	private float tipShowTimer;

	private AttriType attriType;

	private const int gridCount = 3;

	public AssemblyData curItem;

	private List<AssemblyData> currentList = new List<AssemblyData>();

	private Dictionary<int, int> qualityRateDic = new Dictionary<int, int>();

	private bool isMaking;

	private float _makeTime;

	private float curMakeTime;

	private float timer;

	private int vigorCost;

	private int moneyCost;

	private List<EventType> eventTypes = new List<EventType>();

	private const float probablity_1 = 0.5f;

	private const float variateRange = 0.05f;

	private const float increaseRate = 0.4f;

	private const float probablity_2 = 0f;

	private const float probablity_3 = 0.05f;

	private const int maxCount = 3;

	private const float probablity_4 = 0.1f;

	private Vector2 popViewPos = new Vector2(96f, 0f);

	private float stunt_Rate;

	private float stunt_Rate_Gaoji;

	public int stunt_ExlixrMaterialReduce;

	private StuntManager stuntManager;

	public static string[] doingDes = new string[0];

	public static string[] failDes = new string[0];

	public static string[] cannotDes = new string[0];

	public static int[] eventDes = new int[4] { 5000043, 5000044, 5000045, 5000046 };

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_LIVING;
	}

	protected override void Awake()
	{
		base.Awake();
	}

	protected override void Start()
	{
		base.Start();
		btnMake.onClick.AddListener(StartMake);
		btnCancel.onClick.AddListener(OnCancelBtnClick);
		btnIncrease.onClick.AddListener(IncreaseMakeCount);
		btnDecrease.onClick.AddListener(DecreaseMakeCount);
		btnClose.onClick.AddListener(delegate
		{
			Form.SafeClose(GetFormType());
		});
		btnComfirm.onClick.AddListener(ShowLeftView);
		btnCloseLeft.onClick.AddListener(ShowLeftView);
		btnMidItem.onClick.AddListener(ShowLeftView);
		btnHelp.onClick.AddListener(ShowTips);
		btnPopClose.onClick.AddListener(OnPopBtnClick);
		btnMask.onClick.AddListener(OnPopBtnClick);
		countInput.onEndEdit.AddListener(OnInputEnd);
	}

	protected override void Update()
	{
		base.Update();
		if (isTipsShow)
		{
			tipShowTimer -= Time.deltaTime;
			if (tipShowTimer <= 0f)
			{
				ShowTips();
			}
		}
		if (isMaking)
		{
			timer += Time.deltaTime;
			actionExecuter.UpdateSldValue(1f - timer / _makeTime);
			if (timer >= curMakeTime)
			{
				isMaking = false;
			}
		}
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		Singleton<LivingSystem>.Instance.LivingView = this;
		Singleton<LivingSystem>.Instance.TipObj = itemTipObj;
		otherPage.refreshItemUI += RefreshOtherPageUI;
		weaponPage.refreshItemUI += RefreshWeaponPageUI;
		Singleton<EventManager>.Instance.AddUIListener(EventName.OnMenuItemClicked, OnMenuItemClicked);
		Singleton<EventManager>.Instance.AddUIListener(EventName.OnSelectUseSkill, OnSelectUseSkill);
		Singleton<EventManager>.Instance.AddUIListener(EventName.OnLivingSelectBtnClicked, OnSelectBtnClick);
		Singleton<EventManager>.Instance.AddUIListener(EventName.OnCommonPropMenuItemClick, OnPropItemClick);
		popUpView.SetActive(value: false);
		rootUseSkill.SetActive(value: false);
		detailView.gameObject.SetActive(value: false);
		viewLeft.SetActive(value: true);
		string text = "";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		bool flag = false;
		StuntCustomType stuntCustomType = StuntCustomType.Attri;
		stuntManager = WorldManager.Instance.m_PlayerEntity.m_StuntManager;
		switch (Singleton<LivingSystem>.Instance.SkillType)
		{
		case LivingType.L_ELIXIR:
			text3 = LocalString.attriName_liandao;
			text = LocalString.LianDanPu;
			text2 = LocalString.LianDanCaiLiao;
			text4 = LocalString.LianZhi;
			flag = true;
			vigorCost = LivingSystem.L_ELIXIR;
			attriType = AttriType.LianDan;
			stuntCustomType = StuntCustomType.Chenggonglv_Liandan;
			break;
		case LivingType.L_SMELT:
			text = LocalString.WuQiDuanZaoPu;
			text3 = LocalString.duanzao;
			text2 = LocalString.DuanZaoCaiLiao;
			text4 = LocalString.duanzao;
			flag = false;
			vigorCost = LivingSystem.L_SMELT;
			attriType = AttriType.LianQi;
			break;
		case LivingType.L_DAB:
			text3 = LocalString.attriName_qiaoshou;
			text = LocalString.QiaoShouPu;
			text2 = LocalString.QiaoShouCaiLiao;
			text4 = LocalString.zhizuo;
			flag = true;
			vigorCost = LivingSystem.L_DAB;
			attriType = AttriType.QiaoShou;
			stuntCustomType = StuntCustomType.Chenggonglv_Qiaoshou;
			break;
		case LivingType.L_SEW:
			text3 = LocalString.attriName_fengren;
			text = LocalString.FangJuDuanZao;
			text2 = LocalString.FengRecCailaio;
			text4 = LocalString.attriName_fengren;
			flag = false;
			vigorCost = LivingSystem.L_SEW;
			attriType = AttriType.FengRen;
			break;
		case LivingType.L_WINE:
			text3 = LocalString.attriName_niangjiu;
			text = LocalString.NiangJiuPu;
			text2 = LocalString.NiangJiuCaiLiao;
			text4 = LocalString.NiangZhi;
			flag = true;
			vigorCost = LivingSystem.L_WINE;
			attriType = AttriType.NiangJiu;
			stuntCustomType = StuntCustomType.Chenggonglv_Liangjiu;
			break;
		case LivingType.L_COOK:
			text3 = LocalString.attriName_cook;
			text = LocalString.PengRenPu;
			text2 = LocalString.PengRenCaiLiao;
			text4 = LocalString.attriName_cook;
			flag = true;
			vigorCost = LivingSystem.L_COOK;
			attriType = AttriType.PenRen;
			break;
		}
		if (stuntCustomType > StuntCustomType.Attri)
		{
			stunt_Rate = stuntManager.GetStuntEffectValue(stuntCustomType, 0f);
		}
		txtMenuTitle.SetLocalText(text);
		txtCurMaterial.SetLocalText(text2);
		txtTitle.SetLocalText(text3);
		btnMake.GetComponentInChildren<TextMeshProUGUI>().SetLocalText(text4);
		targetImage.sprite = GetLivingBG(Singleton<LivingSystem>.Instance.SkillType);
		isViewLeftShow = true;
		viewLeft.SetActive(isViewLeftShow);
		rootWeapon.SetActive(!flag);
		rootOther.SetActive(flag);
		isUseSkillShow = false;
		isSpeialShow = false;
		isTipsShow = false;
		List<UIItemData> list = new List<UIItemData>();
		if (Singleton<LivingSystem>.Instance.SkillType == LivingType.L_SMELT || Singleton<LivingSystem>.Instance.SkillType == LivingType.L_SEW)
		{
			ForgeData();
		}
		else
		{
			currentList = Singleton<LivingSystem>.Instance.Target;
			for (int i = 0; i < currentList.Count; i++)
			{
				list.Add(currentList[i]);
			}
			if (list.Count <= 0)
			{
				Form.SafeClose(GetFormType());
				return;
			}
			AssemblyData assemblyData = list[0] as AssemblyData;
			otherPageSelectedID = assemblyData.itemId;
			otherPage.InitData(list);
			if (currentList.Count > 0)
			{
				OnMenuItemClicked(currentList[0]);
			}
		}
		txtProperty.SetLocalText("");
		actionExecuter.UpdateSldValue(1f);
		txtVigor.transform.parent.gameObject.SetActive(Singleton<LivingSystem>.Instance.SpecialNpc);
	}

	public void OnMenuItemClicked(params object[] datas)
	{
		curItem = (AssemblyData)datas[0];
		RefreshMaterialList();
		int itemId = curItem.itemId;
		ItemPrototype itemPrototype = ItemPrototype.mTemplateList[itemId];
		targetItemImg.sprite = Tools.GetIconSprite(IconType.IT_ITEM, itemPrototype.icon);
		int minimumValue = BaseProbability.GetMinimumValue(itemPrototype.quality);
		targetItemBG.sprite = Tools.GetIconByQua(minimumValue);
		_makeTime = curItem.time;
		StuntCustomType stuntCustomType = StuntCustomType.Attri;
		switch (Singleton<LivingSystem>.Instance.SkillType)
		{
		case LivingType.L_ELIXIR:
			stuntCustomType = StuntCustomType.Shijian_Liandan;
			break;
		case LivingType.L_SMELT:
			stuntCustomType = StuntCustomType.Shijian_Liandan;
			break;
		case LivingType.L_DAB:
			stuntCustomType = StuntCustomType.Shijian_Qiaoshou;
			break;
		case LivingType.L_SEW:
			stuntCustomType = StuntCustomType.Shijian_Fengren;
			break;
		case LivingType.L_WINE:
			stuntCustomType = StuntCustomType.Shijian_Liangjiu;
			break;
		case LivingType.L_COOK:
			stuntCustomType = StuntCustomType.Shijian_Pengren;
			break;
		}
		if (stuntCustomType > StuntCustomType.Attri)
		{
			_makeTime -= stuntManager.GetStuntEffectValue(stuntCustomType, _makeTime);
		}
		moneyCost = curItem.money;
		bool flag = Singleton<LivingSystem>.Instance.IsCurMaterialEgh(curItem) && IsMoneyAndVigorEng(1) && Singleton<LivingSystem>.Instance.LearnedRecipe(curItem.recipeId);
		ExUtils.SetUIGray(btnMake.gameObject, !flag);
		SetTextState();
		string text = string.Empty;
		Singleton<LivingSystem>.Instance.LearnedRecipe(curItem.recipeId);
		if (!IsMoneyAndVigorEng(Singleton<LivingSystem>.Instance.MakeCount))
		{
			text += LocalString.noyuanbao;
		}
		if (!Singleton<LivingSystem>.Instance.IsCurMaterialEgh(curItem))
		{
			text += LocalString.nomaterial2;
		}
		switch (Singleton<LivingSystem>.Instance.SkillType)
		{
		case LivingType.L_ELIXIR:
			text += (flag ? LocalString.canlianzhi : LocalString.cantlianzhi);
			break;
		case LivingType.L_SMELT:
			text += (flag ? LocalString.canduanzao : LocalString.cantduanzao);
			break;
		case LivingType.L_DAB:
			text += (flag ? LocalString.canqiaoshou : LocalString.cantqiaoshou);
			break;
		case LivingType.L_SEW:
			text += (flag ? LocalString.canfengren : LocalString.cantfengren);
			break;
		case LivingType.L_WINE:
			text += (flag ? LocalString.canniangjiu : LocalString.cantniangjiu);
			break;
		case LivingType.L_COOK:
			text += (flag ? LocalString.canpengren : LocalString.cantpengren);
			break;
		}
		txtReason.SetLocalText(text);
		SetRateText();
		ResetSelected();
		if (viewLeft.activeSelf)
		{
			detailView.ShowItem(curItem.itemId);
		}
		for (int i = 0; i < MonoSingleton<PropSlotUIKit>.Instance.addedItems.Length; i++)
		{
			if (MonoSingleton<PropSlotUIKit>.Instance.addedItems[i] is Item item && Tools.IsStrAvailable(item.Proto_NOS().miscvalue3))
			{
				MonoSingleton<PropSlotUIKit>.Instance.addedItems[i] = null;
			}
		}
		MonoSingleton<PropSlotUIKit>.Instance.ResetSlotsUI();
		OnPropItemClick();
	}

	public void OnPropItemClick(params object[] datas)
	{
		SetRateText();
		SpecialDes();
	}

	private void SetRateText()
	{
		CalculateQualityRate();
		int num = 0;
		foreach (KeyValuePair<int, int> item in qualityRateDic)
		{
			num += item.Value;
		}
		string text = "";
		txtRate.SetLocalText(text);
		foreach (KeyValuePair<int, int> item2 in qualityRateDic)
		{
			float num2 = (float)item2.Value / (float)num;
			string text2 = "";
			string text3 = "";
			switch (item2.Key)
			{
			case 0:
				text2 = NormalColor.LieZhi;
				text3 = LocalString.LieZhi;
				break;
			case 1:
				text2 = NormalColor.PuTong;
				text3 = LocalString.PuTong;
				break;
			case 2:
				text2 = NormalColor.JingQiao;
				text3 = LocalString.JingQiao;
				break;
			case 3:
				text2 = NormalColor.WuXia;
				text3 = LocalString.WuXia;
				break;
			case 4:
				text2 = NormalColor.WanMei;
				text3 = LocalString.WanMei;
				break;
			}
			string text4 = (num2 * 100f).ToString("#0.0");
			text = text + "<color=" + text2 + ">" + text3 + text4 + "%</color>\n";
		}
		float num3 = ((float)curItem.successRate + Tools.GetRateOfAttriType(attriType)) * 100f;
		List<Item> typeMaterials = MonoSingleton<PropSlotUIKit>.Instance.GetTypeMaterials(ItemPrototype._SUB_CLASS.SC_NECKLACE);
		for (int i = 0; i < typeMaterials.Count; i++)
		{
			num3 += float.Parse(typeMaterials[i].Proto_NOS().miscvalue2);
		}
		num3 = ((num3 / 100f > 100f) ? 100f : (num3 / 100f));
		text += $"<color={NormalColor.ShiBai}>{LocalString.fail}{100f - num3}%</color>";
		txtRate.SetLocalText(text);
	}

	private void CalculateQualityRate()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		List<Item> typeMaterials = MonoSingleton<PropSlotUIKit>.Instance.GetTypeMaterials(ItemPrototype._SUB_CLASS.SC_CHENGHAO);
		for (int i = 0; i < typeMaterials.Count; i++)
		{
			int[] itemMiscvalue2Int = Tools.GetItemMiscvalue2Int2(typeMaterials[i].Proto_NOS().miscvalue2);
			if (itemMiscvalue2Int != null)
			{
				int key = itemMiscvalue2Int[0];
				int value = itemMiscvalue2Int[1];
				dictionary.Add(key, value);
			}
		}
		qualityRateDic?.Clear();
		int quality = ItemPrototype.mTemplateList[curItem.itemId].quality;
		if (!BaseProbability.mTemplateList.TryGetValue(quality, out var value2) || value2.probability == null)
		{
			return;
		}
		foreach (KeyValuePair<int, int> item in value2.probability)
		{
			int key2 = item.Key;
			int num = item.Value;
			if (dictionary.TryGetValue(key2, out var value3))
			{
				num += value3;
			}
			qualityRateDic.Add(key2, num);
		}
	}

	protected override void OnClose()
	{
		base.OnClose();
		Singleton<LivingSystem>.Instance.Npc = null;
		rootWeapon.SetActive(value: false);
		rootOther.SetActive(value: false);
		rootUseSkill.SetActive(value: false);
		otherPage.refreshItemUI -= RefreshOtherPageUI;
		weaponPage.refreshItemUI -= RefreshWeaponPageUI;
		Singleton<EventManager>.Instance.RemoveUIListener(EventName.OnMenuItemClicked, OnMenuItemClicked);
		Singleton<EventManager>.Instance.RemoveUIListener(EventName.OnSelectUseSkill, OnSelectUseSkill);
		Singleton<EventManager>.Instance.RemoveUIListener(EventName.OnLivingSelectBtnClicked, OnSelectBtnClick);
		Singleton<EventManager>.Instance.RemoveUIListener(EventName.OnCommonPropMenuItemClick, OnPropItemClick);
		if (CommonTipView.Instance != null)
		{
			CommonTipView.Instance.CloseAllTips();
		}
	}

	protected override void OnReset()
	{
		base.OnReset();
	}

	private void StartMake()
	{
		if (!isMaking && Singleton<LivingSystem>.Instance.MakeCount > 0 && IsMoneyAndVigorEng(Singleton<LivingSystem>.Instance.MakeCount))
		{
			if (isViewLeftShow)
			{
				ShowLeftView();
			}
			if (isUseSkillShow)
			{
				ShowSkills();
			}
			if (isTipsShow)
			{
				ShowTips();
			}
			btnClose.enabled = false;
			actionExecuter.UpdateSldValue(1f);
			LivingType skillType = Singleton<LivingSystem>.Instance.SkillType;
			if ((uint)(skillType - 1) <= 5u)
			{
				StartCoroutine(MakeItems());
			}
		}
	}

	private IEnumerator MakeItems()
	{
		float num = curItem.successRate;
		num *= 0.01f;
		if (Singleton<LivingSystem>.Instance.SpecialNpc)
		{
			num += Tools.GetRateOfAttriType(attriType);
		}
		num += stunt_Rate;
		stunt_Rate_Gaoji = 0f;
		int key = BaseProbability.mTemplateList[ItemPrototype.GetItemPrototype(curItem.recipeId).levelPro].probability.First().Key;
		StuntCustomType stuntCustomType = StuntCustomType.Attri;
		if (key >= 5)
		{
			switch (Singleton<LivingSystem>.Instance.SkillType)
			{
			case LivingType.L_ELIXIR:
				stuntCustomType = StuntCustomType.Chenggonglv_Peifang_Gaoji_Exlixr;
				break;
			case LivingType.L_SMELT:
				stuntCustomType = StuntCustomType.Chenggonglv_Peifang_Gaoji_Duanzhao;
				break;
			case LivingType.L_DAB:
				stuntCustomType = StuntCustomType.Chenggonglv_Peifang_Gaoji_Dab;
				break;
			case LivingType.L_SEW:
				stuntCustomType = StuntCustomType.Chenggonglv_Peifang_Gaoji_Fengren;
				break;
			case LivingType.L_WINE:
				stuntCustomType = StuntCustomType.Chenggonglv_Peifang_Gaoji_Liangjiu;
				break;
			case LivingType.L_COOK:
				stuntCustomType = StuntCustomType.Chenggonglv_Peifang_Gaoji_Pengren;
				break;
			}
		}
		if (stuntCustomType > StuntCustomType.Attri)
		{
			stunt_Rate_Gaoji += stuntManager.GetStuntEffectValue(stuntCustomType, stunt_Rate_Gaoji);
		}
		num += stunt_Rate_Gaoji;
		for (int i = 0; i < MonoSingleton<PropSlotUIKit>.Instance.addedItems.Length; i++)
		{
			if (MonoSingleton<PropSlotUIKit>.Instance.addedItems[i] != null)
			{
				Item item = MonoSingleton<PropSlotUIKit>.Instance.addedItems[i] as Item;
				if (item.Proto_NOS().subType == 6)
				{
					num += (float)Tools.GetItemMiscvalue2Int(item.GetItemPro().miscvalue2) * 0.01f;
				}
			}
		}
		float value = UnityEngine.Random.value;
		bool result = num >= value;
		bool nocost = MonoSingleton<PropSlotUIKit>.Instance.HasTypeMaterial(ItemPrototype._SUB_CLASS.SC_MA);
		if (!result)
		{
			timer = 0f;
			curMakeTime = UnityEngine.Random.Range(0.5f, _makeTime);
			isMaking = true;
			MonoSingleton<PropSlotUIKit>.Instance.DeductItems();
			SpecialDes();
			yield return new WaitForSeconds(curMakeTime);
			if (!nocost)
			{
				foreach (KeyValuePair<long, int> element in curItem.elements)
				{
					Item firstItem = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetFirstItem(element.Key);
					int num2 = element.Value;
					if (Singleton<LivingSystem>.Instance.SkillType == LivingType.L_ELIXIR)
					{
						num2 -= Mathf.CeilToInt(stuntManager.GetStuntEffectValue(StuntCustomType.Cailiaoxiaohao_Liandan, num2));
					}
					WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(firstItem, num2);
				}
			}
			if (Singleton<LivingSystem>.Instance.SpecialNpc)
			{
				int vigor = curItem.vigor;
				if (Singleton<LivingSystem>.Instance.SkillType == LivingType.L_SMELT)
				{
					stuntManager.OnCostJingli(vigor, StuntCustomType.Jinglixiaohao_Duanzhao);
				}
				else
				{
					Singleton<LivingSystem>.Instance.ModifyVigor(-vigor);
				}
			}
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.Money, -moneyCost);
			RefreshMaterialList();
			if (cancel)
			{
				btnClose.enabled = true;
			}
			else
			{
				ShowResult(result);
			}
			yield break;
		}
		float num3 = 0.5f;
		float num4 = 0.05f;
		float num5 = 0.1f;
		for (int j = 0; j < MonoSingleton<PropSlotUIKit>.Instance.addedItems.Length; j++)
		{
			if (MonoSingleton<PropSlotUIKit>.Instance.addedItems[j] == null)
			{
				continue;
			}
			Item item2 = MonoSingleton<PropSlotUIKit>.Instance.addedItems[j] as Item;
			ItemPrototype itemPro = item2.GetItemPro();
			if (itemPro == null || string.IsNullOrEmpty(itemPro.miscvalue2))
			{
				DebugManager.ExDebugLogError($"item_base表中未配置id为{item2.m_pProtoId}或者未配置该数据的miscvalue2");
				continue;
			}
			float num6 = (float)Tools.GetItemMiscvalue2Int(itemPro.miscvalue2) * 0.0001f;
			switch (itemPro.subType)
			{
			case 14:
				num3 += num6;
				break;
			case 8:
				num4 += num6;
				break;
			case 9:
				num5 += num6;
				break;
			}
		}
		eventTypes?.Clear();
		value = UnityEngine.Random.value;
		if (num3 >= value)
		{
			eventTypes.Add(EventType.Value);
		}
		_ = UnityEngine.Random.value;
		value = UnityEngine.Random.value;
		if (num4 >= value)
		{
			eventTypes.Add(EventType.Multiply);
		}
		value = UnityEngine.Random.value;
		if (num5 >= value)
		{
			eventTypes.Add(EventType.NoCost);
		}
		Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
		Dictionary<int, int> finalBaseAttri = new Dictionary<int, int>();
		Dictionary<int, int> randomAttri = new Dictionary<int, int>();
		int getCtn = 1;
		int quality = Tools.RandomOne(qualityRateDic);
		int level = BaseProbability.GetProbabilityById(ItemPrototype.GetItemPrototype(curItem.itemId).levelPro);
		switch (Singleton<LivingSystem>.Instance.SkillType)
		{
		case LivingType.L_SMELT:
		case LivingType.L_DAB:
		case LivingType.L_SEW:
		{
			int num7 = (level + 1) * 10 + (quality + 1);
			if (!ItemPrototype.mTemplateList.ContainsKey(curItem.itemId))
			{
				break;
			}
			foreach (FormulaBaseAttri item5 in FormulaBaseAttri.mTemplateGroupList[(ushort)ItemPrototype.mTemplateList[curItem.itemId].attributeId])
			{
				if (item5.rate == num7 && !dictionary.ContainsKey(item5.attriType))
				{
					dictionary.Add(item5.attriType, new List<int>());
					dictionary[item5.attriType].Add(item5.minRandom);
					dictionary[item5.attriType].Add(item5.maxRandom);
				}
			}
			break;
		}
		case LivingType.L_ELIXIR:
		case LivingType.L_WINE:
		case LivingType.L_COOK:
			if (ItemPrototype.mTemplateList.ContainsKey(curItem.itemId))
			{
				int[][] itemMiscvalue2Int = Tools.GetItemMiscvalue2Int3(ItemPrototype.mTemplateList[curItem.itemId].miscvalue2);
				for (int k = 0; k < itemMiscvalue2Int.Length; k++)
				{
					dictionary.Add(itemMiscvalue2Int[k][0], new List<int>());
					dictionary[itemMiscvalue2Int[k][0]].Add(itemMiscvalue2Int[k][1]);
					dictionary[itemMiscvalue2Int[k][0]].Add(itemMiscvalue2Int[k][1]);
				}
			}
			if (eventTypes.Contains(EventType.Value))
			{
				eventTypes.Remove(EventType.Value);
			}
			break;
		}
		if (eventTypes.Contains(EventType.Entry))
		{
			eventTypes.Remove(EventType.Entry);
		}
		nocost = MonoSingleton<PropSlotUIKit>.Instance.HasTypeMaterial(ItemPrototype._SUB_CLASS.SC_MA);
		for (int l = 0; l < eventTypes.Count; l++)
		{
			switch (eventTypes[l])
			{
			case EventType.Value:
			{
				value = UnityEngine.Random.value;
				bool flag = ShopStoreSystem.IsFormularFixed(curItem.itemId);
				if (0.4f > value)
				{
					valueBigger = true;
					foreach (KeyValuePair<int, List<int>> item6 in dictionary)
					{
						item6.Value[1] = item6.Value[1] + Mathf.CeilToInt((float)item6.Value[1] * 0.05f);
						if (flag)
						{
							item6.Value[0] = item6.Value[1];
						}
					}
					break;
				}
				valueBigger = false;
				foreach (KeyValuePair<int, List<int>> item7 in dictionary)
				{
					item7.Value[0] = item7.Value[0] - Mathf.CeilToInt((float)item7.Value[0] * 0.05f);
					item7.Value[0] = ((item7.Value[0] <= 0) ? 1 : item7.Value[0]);
					if (flag)
					{
						item7.Value[1] = item7.Value[0];
					}
				}
				break;
			}
			case EventType.Multiply:
				getCtn = UnityEngine.Random.Range(getCtn + 1, 4);
				break;
			case EventType.NoCost:
				nocost = true;
				break;
			}
		}
		Dictionary<long, int> wordEntries = new Dictionary<long, int>();
		List<WordEntryItem> newWords = new List<WordEntryItem>();
		for (int m = 0; m < MonoSingleton<PropSlotUIKit>.Instance.addedItems.Length; m++)
		{
			if (MonoSingleton<PropSlotUIKit>.Instance.addedItems[m] == null)
			{
				continue;
			}
			Item item3 = MonoSingleton<PropSlotUIKit>.Instance.addedItems[m] as Item;
			ItemPrototype itemPro2 = item3.GetItemPro();
			if (itemPro2.subType == 7)
			{
				foreach (KeyValuePair<int, int> item8 in Tools.GetItemMisvalueDic(itemPro2.miscvalue2))
				{
					wordEntries.Add(item8.Key, item8.Value);
				}
			}
			if (itemPro2.subType != 13)
			{
				continue;
			}
			foreach (KeyValuePair<int, int> item9 in Tools.GetItemMisvalueDic(itemPro2.miscvalue2))
			{
				_ = item9;
				newWords = item3.m_WordEntryList;
			}
		}
		ItemPrototype prototype = ItemPrototype.GetItemPrototype(curItem.itemId);
		MonoSingleton<PropSlotUIKit>.Instance.DeductItems();
		SpecialDes();
		foreach (KeyValuePair<int, List<int>> item10 in dictionary)
		{
			int num8 = item10.Value[1] + 1;
			StuntCustomType stuntCustomType2 = StuntCustomType.Attri;
			switch (Singleton<LivingSystem>.Instance.SkillType)
			{
			case LivingType.L_ELIXIR:
				stuntCustomType2 = StuntCustomType.Chengpingxiaoguo_Liandan;
				break;
			case LivingType.L_WINE:
				stuntCustomType2 = StuntCustomType.Chengpingxiaoguo_Liangjiu;
				break;
			case LivingType.L_COOK:
				stuntCustomType2 = StuntCustomType.Chengpingxiaoguo_Pengren;
				break;
			}
			if (stuntCustomType2 > StuntCustomType.Attri)
			{
				num8 += Mathf.CeilToInt(stuntManager.GetStuntEffectValue(stuntCustomType2, num8));
			}
			finalBaseAttri.Add(item10.Key, UnityEngine.Random.Range(item10.Value[0], num8));
		}
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.Money, -moneyCost);
		if (Singleton<LivingSystem>.Instance.SpecialNpc)
		{
			Singleton<LivingSystem>.Instance.ModifyVigor(-curItem.vigor);
		}
		timer = 0f;
		curMakeTime = _makeTime;
		isMaking = true;
		cancel = false;
		yield return new WaitForSeconds(_makeTime);
		btnClose.enabled = true;
		if (!nocost)
		{
			foreach (KeyValuePair<long, int> element2 in curItem.elements)
			{
				Item firstItem2 = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetFirstItem(element2.Key);
				int num9 = element2.Value;
				if (Singleton<LivingSystem>.Instance.SkillType == LivingType.L_ELIXIR)
				{
					num9 -= Mathf.CeilToInt(stuntManager.GetStuntEffectValue(StuntCustomType.Cailiaoxiaohao_Liandan, num9));
				}
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(firstItem2, num9);
			}
		}
		RefreshMaterialList();
		if (cancel)
		{
			btnClose.enabled = true;
			SetRateText();
			yield break;
		}
		SetRateText();
		Item item4;
		if (!string.IsNullOrEmpty(curItem.specialItem))
		{
			string[] array = curItem.specialItem.Split(",");
			int num10 = int.Parse(array[0]);
			int num11 = int.Parse(array[1]);
			item4 = ((UnityEngine.Random.Range(0, 10000) >= num11) ? WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(curItem.itemId, getCtn) : WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(num10, getCtn));
		}
		else
		{
			item4 = WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(curItem.itemId, getCtn);
		}
		if (item4 == null)
		{
			HintUILayer.Instance.PopMsgBox(LocalString.bagfull2);
			yield break;
		}
		List<WordEntryItem> words = new List<WordEntryItem>();
		if (prototype.type <= 1)
		{
			if (newWords.Count > 0)
			{
				words = newWords;
			}
			else if (ShopStoreSystem.IsWordFixed(item4.m_pProtoId))
			{
				words = WordEntryLooter.Instance.LootEntryByGroup(WorldManager.Instance.m_PlayerEntity, prototype.wordentrygroup, 0, wordEntries, WordEntryLooter.CreateHighWordEntryType.None, -1L, null, (WordEntryType.PARTTYPE)prototype.partType);
			}
			else
			{
				int count = UnityEngine.Random.Range(prototype.wordentrycountMin, prototype.wordentrycountMax + 1);
				words = WordEntryLooter.Instance.LootEntryByGroup(WorldManager.Instance.m_PlayerEntity, prototype.wordentrygroup, count, wordEntries, WordEntryLooter.CreateHighWordEntryType.None, -1L, null, (WordEntryType.PARTTYPE)prototype.partType);
			}
		}
		item4?.CreateData(quality, level, finalBaseAttri, words, randomAttri);
		if (item4 != null && WorldManager.Instance?.m_PlayerEntity != null)
		{
			if (!WorldManager.Instance.m_PlayerEntity.livingMakedItems.ContainsKey(item4.m_pProtoId))
			{
				WorldManager.Instance.m_PlayerEntity.livingMakedItems[item4.m_pProtoId] = 1;
			}
			else
			{
				WorldManager.Instance.m_PlayerEntity.livingMakedItems[item4.m_pProtoId]++;
			}
			Singleton<EntrustGlobalManager>.Instance.OnPlayerZhiZuoItem(item4);
		}
		ShowResult(result, getCtn, quality, item4);
	}

	private void OnCancelBtnClick()
	{
		actionExecuter.UpdateSldValue(1f);
		if (isMaking)
		{
			btnClose.enabled = true;
			isMaking = false;
			ShowResult(result: false);
			cancel = true;
		}
	}

	private void ShowResult(bool result, int getCtn = 1, int quality = 0, Item item = null)
	{
		StopCoroutine(MakeItems());
		Singleton<LivingSystem>.Instance.MakeCount--;
		txtTargetNum.SetLocalText(Singleton<LivingSystem>.Instance.MakeCount.ToString());
		countInput.text = Singleton<LivingSystem>.Instance.MakeCount.ToString();
		actionExecuter.UpdateSldValue(1f);
		failedObj.SetActive(value: false);
		succeedObj.SetActive(value: false);
		popUpView.SetActive(value: true);
		if (Singleton<LivingSystem>.Instance.SpecialNpc)
		{
			Tools.GetPoint(result);
			WorldManager.Instance.m_PlayerEntity.AddSkillProficiency(success: true, attriType);
		}
		string text = "";
		rtf_ResultView.anchoredPosition = new Vector2(-260f, 0f);
		if (!result)
		{
			failedObj.SetActive(value: true);
			if (cancel)
			{
				text = LocalString.cancelcausefail;
			}
			else
			{
				switch (Singleton<LivingSystem>.Instance.SkillType)
				{
				case LivingType.L_ELIXIR:
					text = LocalString.LianDanShiBai;
					break;
				case LivingType.L_SMELT:
					text = LocalString.DuanZaoShiBai;
					break;
				case LivingType.L_DAB:
					text = LocalString.QiaoShouShiBai;
					break;
				case LivingType.L_SEW:
					text = LocalString.FengRenShiBai;
					break;
				case LivingType.L_WINE:
					text = LocalString.NiangJiuShiBai;
					break;
				case LivingType.L_COOK:
					text = LocalString.PengRenShiBai;
					break;
				}
			}
			txtFailed.SetLocalText(text);
			resultDes.SetLocalText(text);
			return;
		}
		switch (Singleton<LivingSystem>.Instance.SkillType)
		{
		case LivingType.L_ELIXIR:
			text = LocalString.LianDanChengGong;
			break;
		case LivingType.L_SMELT:
			text = LocalString.DuanZaoChengGong;
			break;
		case LivingType.L_DAB:
			text = LocalString.QiaoShouChengGong;
			break;
		case LivingType.L_SEW:
			text = LocalString.FengRenChengGong;
			break;
		case LivingType.L_WINE:
			text = LocalString.NiangJiuChengGong;
			break;
		case LivingType.L_COOK:
			text = LocalString.PengRenChengGong;
			break;
		}
		resultDes.SetLocalText(text);
		succeedObj.SetActive(value: true);
		ItemPrototype itemPrototype = ItemPrototype.mTemplateList[item.m_pProtoId];
		imgItem.sprite = Tools.GetIconSprite(IconType.IT_ITEM, itemPrototype.icon);
		imgQuality.sprite = Tools.GetIconByQua(quality);
		string str = Stringlang.GetStr(itemPrototype.nameId);
		txtResult.SetLocalText($"{str} x{getCtn}");
		int num = 0;
		if (item.m_BaseAttri.Count > 0)
		{
			int[][] array = new int[item.m_BaseAttri.Count][];
			foreach (KeyValuePair<int, int> item2 in item.m_BaseAttri)
			{
				array[num] = new int[2];
				array[num][0] = item2.Key;
				array[num][1] = item2.Value;
				num++;
			}
			for (num = 0; num < txtProDes.Length; num++)
			{
				if (num >= item.m_BaseAttri.Count)
				{
					txtProDes[num].gameObject.SetActive(value: false);
					continue;
				}
				txtProDes[num].SetLocalText($"{LocalStringArray.m_AttrName[array[num][0]]}: +{array[num][1]}");
				txtProDes[num].gameObject.SetActive(value: true);
			}
		}
		for (num = 0; num < txtesDes.Count; num++)
		{
			txtesDes[num].gameObject.SetActive(value: false);
		}
		for (num = 0; num < eventTypes.Count; num++)
		{
			txtesDes[num].gameObject.SetActive(value: true);
			txtesDes[num].SetLocalText(GetEventDesOnSuc(eventTypes[num]));
		}
		if (item.GetEquip() != null)
		{
			rtf_ResultView.anchoredPosition = new Vector2(110f, 0f);
			detailView.ShowItem(item, notPlayer: true);
		}
	}

	private void ForgeData()
	{
		List<UIItemData> list = new List<UIItemData>();
		List<LivingSelectBtnData> list2 = new List<LivingSelectBtnData>();
		List<ItemEquip.EQUIP_SUBTYPE> list3 = HasTypePeiFang();
		if (Singleton<LivingSystem>.Instance.SkillType == LivingType.L_SMELT)
		{
			if (list3.Contains(ItemEquip.EQUIP_SUBTYPE.ES_WEAPON_START))
			{
				list2.Add(new LivingSelectBtnData
				{
					Name = LocalString.sword,
					SubType = ItemEquip.EQUIP_SUBTYPE.ES_WEAPON_START
				});
			}
			if (list3.Contains(ItemEquip.EQUIP_SUBTYPE.ES_DAO))
			{
				list2.Add(new LivingSelectBtnData
				{
					Name = LocalString.knife,
					SubType = ItemEquip.EQUIP_SUBTYPE.ES_DAO
				});
			}
			if (list3.Contains(ItemEquip.EQUIP_SUBTYPE.ES_QIANG_GUN))
			{
				list2.Add(new LivingSelectBtnData
				{
					Name = LocalString.attriName_qianggun,
					SubType = ItemEquip.EQUIP_SUBTYPE.ES_QIANG_GUN
				});
			}
			if (list3.Contains(ItemEquip.EQUIP_SUBTYPE.ES_BO_JI))
			{
				list2.Add(new LivingSelectBtnData
				{
					Name = LocalString.attriName_boji,
					SubType = ItemEquip.EQUIP_SUBTYPE.ES_BO_JI
				});
			}
		}
		else
		{
			if (list3.Contains(ItemEquip.EQUIP_SUBTYPE.ES_ARMOR_START))
			{
				list2.Add(new LivingSelectBtnData
				{
					Name = LocalString.title_fangju,
					SubType = ItemEquip.EQUIP_SUBTYPE.ES_ARMOR_START
				});
			}
			if (list3.Contains(ItemEquip.EQUIP_SUBTYPE.ES_ARMOR_Belt))
			{
				list2.Add(new LivingSelectBtnData
				{
					Name = LocalString.yaodai,
					SubType = ItemEquip.EQUIP_SUBTYPE.ES_ARMOR_Belt
				});
			}
			if (list3.Contains(ItemEquip.EQUIP_SUBTYPE.ES_ARMOR_Shoe))
			{
				list2.Add(new LivingSelectBtnData
				{
					Name = LocalString.xiezi,
					SubType = ItemEquip.EQUIP_SUBTYPE.ES_ARMOR_Shoe
				});
			}
		}
		for (int i = 0; i < list2.Count; i++)
		{
			list.Add(list2[i]);
		}
		selectGrid.AutoSelect = true;
		selectGrid.DataProvider = list;
		ItemEquip.EQUIP_SUBTYPE firstEquipType = Singleton<LivingSystem>.Instance.GetFirstEquipType();
		OnSelectBtnClick(firstEquipType);
	}

	private void OnSelectBtnClick(params object[] datas)
	{
		ItemEquip.EQUIP_SUBTYPE eQUIP_SUBTYPE = (ItemEquip.EQUIP_SUBTYPE)datas[0];
		currentList = Singleton<LivingSystem>.Instance.Target;
		List<UIItemData> list = new List<UIItemData>();
		for (int i = 0; i < currentList.Count; i++)
		{
			AssemblyData assemblyData = currentList[i];
			if (ItemEquip.GetEntry(assemblyData.itemId).subTypeId == (uint)eQUIP_SUBTYPE)
			{
				list.Add(assemblyData);
			}
		}
		AssemblyData assemblyData2 = list[0] as AssemblyData;
		weaponPageSelectedID = assemblyData2.itemId;
		weaponPage.InitData(list);
		if (currentList.Count <= 0)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogWarning("没有数据");
			}
		}
		else
		{
			detailView.ShowItem(-1L);
			OnMenuItemClicked(list[0]);
		}
	}

	private void OnPopBtnClick()
	{
		failedObj.SetActive(value: false);
		succeedObj.SetActive(value: false);
		popUpView.SetActive(value: false);
		countInput.text = Singleton<LivingSystem>.Instance.MakeCount.ToString();
		actionExecuter.UpdateSldValue(1f);
		btnClose.enabled = true;
		btnCancel.enabled = true;
		if (detailView.gameObject.activeSelf)
		{
			detailView.ShowItem(null, notPlayer: true);
		}
		if (Singleton<LivingSystem>.Instance.MakeCount <= 0)
		{
			OnMenuItemClicked(curItem);
		}
		else if (!cancel)
		{
			StartMake();
		}
	}

	private void ShowLeftView()
	{
		if (!isMaking)
		{
			isViewLeftShow = !isViewLeftShow;
			viewLeft.SetActive(isViewLeftShow);
			detailView.gameObject.SetActive(value: false);
		}
	}

	private void ShowTips()
	{
		if (!isMaking)
		{
			tips.SetActive(!isTipsShow);
			isTipsShow = !isTipsShow;
			if (isTipsShow)
			{
				tipShowTimer = tipShowTime;
			}
		}
	}

	private void ShowSkills()
	{
		if (!isMaking)
		{
			rootUseSkill.SetActive(isUseSkillShow);
			isUseSkillShow = !isUseSkillShow;
		}
	}

	private void OnSelectUseSkill(params object[] datas)
	{
		ShowSkills();
	}

	private void IncreaseMakeCount()
	{
		if (!isMaking)
		{
			int num = Singleton<LivingSystem>.Instance.MakeCount + 1;
			if (IsMoneyAndVigorEng(num) && Singleton<LivingSystem>.Instance.IsCurMaterialEgh(curItem, num))
			{
				SetTextState();
				RefreshMaterialList();
			}
		}
	}

	private void DecreaseMakeCount()
	{
		if (!isMaking)
		{
			Singleton<LivingSystem>.Instance.MakeCount--;
			if (Singleton<LivingSystem>.Instance.MakeCount <= 0)
			{
				Singleton<LivingSystem>.Instance.MakeCount = 0;
			}
			SetTextState();
			RefreshMaterialList();
		}
	}

	public void RefreshMaterialList()
	{
		List<UIItemData> list = new List<UIItemData>();
		foreach (KeyValuePair<long, int> element in curItem.elements)
		{
			LivingElementData livingElementData = new LivingElementData
			{
				ID = element.Key,
				Count = element.Value
			};
			if (Singleton<LivingSystem>.Instance.SkillType == LivingType.L_ELIXIR)
			{
				livingElementData.Count -= Mathf.CeilToInt(stuntManager.GetStuntEffectValue(StuntCustomType.Cailiaoxiaohao_Liandan, livingElementData.Count));
			}
			list.Add(livingElementData);
		}
		materialGrid.DataProvider = list;
	}

	private void SpecialDes()
	{
		txtProperty.SetLocalText(MonoSingleton<PropSlotUIKit>.Instance.GetMaterialDes());
	}

	private void SetTextState()
	{
		int makeCount = Singleton<LivingSystem>.Instance.MakeCount;
		txtTargetNum.SetLocalText((makeCount <= 0) ? "1" : makeCount.ToString());
		countInput.text = ((makeCount <= 0) ? "1" : makeCount.ToString());
		txtMoney.SetLocalText((makeCount <= 0) ? curItem.money.ToString() : (makeCount * curItem.money).ToString());
		LocalExtention.SetLocalText(text: ((float)((makeCount <= 0) ? curItem.time : (makeCount * curItem.time))).ToString(), Text: txtTime, o: Array.Empty<object>());
		txtVigor.SetLocalText((makeCount <= 0) ? curItem.vigor.ToString() : (makeCount * curItem.vigor).ToString());
		ExUtils.SetUIGray(btnIncrease.gameObject, !Singleton<LivingSystem>.Instance.IsCurMaterialEgh(curItem, makeCount, test: true) || !IsMoneyAndVigorEng(makeCount));
	}

	private void OnInputEnd(string arg)
	{
		if (!int.TryParse(arg, out inputNum))
		{
			return;
		}
		if (inputNum >= 0)
		{
			if (Singleton<LivingSystem>.Instance.IsCurMaterialEgh(curItem, inputNum, test: true) && IsMoneyAndVigorEng(inputNum) && inputNum != 0)
			{
				Singleton<LivingSystem>.Instance.MakeCount = inputNum;
			}
			else if (inputNum == 0)
			{
				if (IsMoneyAndVigorEng(inputNum + 1))
				{
					Singleton<LivingSystem>.Instance.IsCurMaterialEgh(curItem, inputNum + 1);
				}
			}
			else
			{
				while (Singleton<LivingSystem>.Instance.IsCurMaterialEgh(curItem, Singleton<LivingSystem>.Instance.MakeCount + 1) && IsMoneyAndVigorEng(Singleton<LivingSystem>.Instance.MakeCount + 1))
				{
				}
			}
		}
		SetTextState();
	}

	private string GetRandomDes(int type = 0)
	{
		string empty = string.Empty;
		return type switch
		{
			1 => failDes[new System.Random().Next(0, failDes.Length)], 
			2 => cannotDes[new System.Random().Next(0, cannotDes.Length)], 
			_ => doingDes[new System.Random().Next(0, doingDes.Length)], 
		};
	}

	private string GetEventDesOnSuc(EventType eventType, int getCtn = 1)
	{
		int num = 0;
		switch (eventType)
		{
		case EventType.Value:
			num = (valueBigger ? 2 : 3);
			break;
		case EventType.Entry:
			num = 1;
			break;
		case EventType.Multiply:
			num = 0;
			break;
		case EventType.NoCost:
			num = 1;
			break;
		}
		return Stringlang.GetStr(eventDes[num]);
	}

	public bool IsMoneyAndVigorEng(int count)
	{
		if (!Singleton<LivingSystem>.Instance.SpecialNpc)
		{
			return IsMoneyEnough(count);
		}
		if (IsMoneyEnough(count))
		{
			return IsVigorEnough(count);
		}
		return false;
	}

	public bool IsMoneyEnough(int count)
	{
		return WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.Money) >= curItem.money * count;
	}

	public bool IsVigorEnough(int count)
	{
		return WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.FieldJingLi) >= curItem.vigor * count;
	}

	public Sprite GetEventTypeIcon(int type)
	{
		string text = "Prefab/UISprite/UI_LivingView/";
		string text2 = "icon_black_point";
		text += text2;
		return ResourceManager.Instance.GetSprite(text);
	}

	public static Sprite GetLivingBG(LivingType type)
	{
		string text = "Prefab/UISprite/UI_LivingView/";
		string text2 = "";
		switch (type)
		{
		case LivingType.L_ELIXIR:
			text2 = LocalString.BG_ELIXIR;
			break;
		case LivingType.L_SMELT:
			text2 = LocalString.BG_FORGE;
			break;
		case LivingType.L_DAB:
			text2 = LocalString.BG_WORK;
			break;
		case LivingType.L_SEW:
			text2 = LocalString.BG_WORK;
			break;
		case LivingType.L_WINE:
			text2 = LocalString.BG_WINE;
			break;
		case LivingType.L_COOK:
			text2 = LocalString.BG_COOK;
			break;
		}
		text += text2;
		return ResourceManager.Instance.GetSprite(text);
	}

	private void RefreshOtherPageUI(List<UIItemData> data)
	{
		detailView.gameObject.SetActive(value: false);
		for (int i = 0; i < otherSlots.Length; i++)
		{
			if (i >= data.Count)
			{
				otherSlots[i].RefreshUI();
				continue;
			}
			otherSlots[i].RefreshUI(data[i]);
			AssemblyData assemblyData = data[i] as AssemblyData;
			otherSlots[i].IsSelected = assemblyData.itemId == otherPageSelectedID;
		}
	}

	private void RefreshWeaponPageUI(List<UIItemData> data)
	{
		detailView.gameObject.SetActive(value: false);
		for (int i = 0; i < weaponSlots.Length; i++)
		{
			if (i >= data.Count)
			{
				weaponSlots[i].RefreshUI();
				continue;
			}
			weaponSlots[i].RefreshUI(data[i]);
			AssemblyData assemblyData = data[i] as AssemblyData;
			weaponSlots[i].IsSelected = assemblyData.itemId == weaponPageSelectedID;
		}
	}

	private void ResetSelected()
	{
		switch (Singleton<LivingSystem>.Instance.SkillType)
		{
		case LivingType.L_SMELT:
		case LivingType.L_SEW:
		{
			for (int j = 0; j < weaponSlots.Length; j++)
			{
				if (weaponSlots[j].gameObject.activeInHierarchy)
				{
					weaponSlots[j].IsSelected = false;
					if (weaponSlots[j].IsSelected)
					{
						weaponSlots[j].IsSelected = true;
					}
				}
			}
			break;
		}
		case LivingType.L_ELIXIR:
		case LivingType.L_DAB:
		case LivingType.L_WINE:
		case LivingType.L_COOK:
		{
			for (int i = 0; i < otherSlots.Length; i++)
			{
				if (otherSlots[i].gameObject.activeInHierarchy)
				{
					otherSlots[i].IsSelected = false;
					if (otherSlots[i].IsSelected)
					{
						otherSlots[i].IsSelected = true;
					}
				}
			}
			break;
		}
		}
	}

	private List<ItemEquip.EQUIP_SUBTYPE> HasTypePeiFang()
	{
		List<ItemEquip.EQUIP_SUBTYPE> list = new List<ItemEquip.EQUIP_SUBTYPE>();
		for (int i = 0; i < Singleton<LivingSystem>.Instance.Target.Count; i++)
		{
			ItemEquip entry = ItemEquip.GetEntry(Singleton<LivingSystem>.Instance.Target[i].itemId);
			if (entry != null)
			{
				ItemEquip.EQUIP_SUBTYPE subTypeId = (ItemEquip.EQUIP_SUBTYPE)entry.subTypeId;
				if (!list.Contains(subTypeId))
				{
					list.Add(subTypeId);
				}
			}
		}
		return list;
	}
}
