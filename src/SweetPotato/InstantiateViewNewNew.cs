using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Excalibur;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class InstantiateViewNewNew : Form
{
	public static InstantiateViewNewNew Instance;

	public RectTransform bgMask;

	public Button m_NextBuBtn;

	public Button m_LastBtn;

	public Button m_LastBtn1;

	public List<Button> m_ShengFenBtns = new List<Button>();

	public List<RectTransform> m_ShengFenLiHui = new List<RectTransform>();

	public TextMeshProUGUI m_qixuetext;

	public TextMeshProUGUI m_zhenqitext;

	public TextMeshProUGUI m_wuxingtext;

	public List<RectTransform> m_shuxingitems = new List<RectTransform>();

	public TextMeshProUGUI m_shuxingdianshutext;

	public TextMeshProUGUI m_tianfudianshutext;

	public TextMeshProUGUI m_pianxiangdestext;

	public TextMeshProUGUI m_pianxiangshuxingtext;

	public List<Button> m_PianXiangBtns = new List<Button>();

	public List<RectTransform> m_PianXiangBg = new List<RectTransform>();

	public List<Button> m_taoluBtns = new List<Button>();

	public List<RectTransform> m_taoluDesRects = new List<RectTransform>();

	public RectTransform m_tianfudestip;

	private Vector2 m_tianfudestipOriginPos;

	public List<Sprite> m_TalentQualitySp;

	public RectTransform m_TalentContent;

	public RectTransform m_tianfuprefab;

	public RectTransform m_TianfuScrollView;

	public RectTransform m_TianfuScrollViewPrefab;

	public RectTransform m_tianfuchaokong1;

	private List<RectTransform> m_CreatedTianfuPrefabs = new List<RectTransform>();

	public RectTransform m_TianFuPanel;

	public Button m_TianFuPanelCloseBtn;

	public RectTransform m_Panel_TianfuScrollView;

	public RectTransform m_Panel_TianfuScrollViewPrefab;

	public UIItemGrid selectedGrid;

	public RectTransform m_Panel_tianfudianshutext;

	public RectTransform m_Panel_TianfuItemsScrollView;

	public RectTransform m_Panel_TianfuItemsScrollViewPrefab;

	public UIItemGrid talentGrid;

	private List<RectTransform> m_Panel_CreatedTianfuPrefabs = new List<RectTransform>();

	private List<InsViewNewNewTianFuItem> m_Panel_CreatedTianfuItemPrefabs = new List<InsViewNewNewTianFuItem>();

	public Button m_ZhanKaiTianFuBtn;

	public List<RectTransform> m_gudingtianfuslot;

	public RectTransform m_Panel1;

	public RectTransform m_Panel2;

	public Button m_shuaxingbtn;

	public RectTransform m_renge;

	public RectTransform m_shenghuo;

	public RectTransform m_xueshi;

	public RectTransform m_zhanshu;

	public RectTransform m_jiyi;

	public List<RectTransform> m_jieshaos = new List<RectTransform>();

	public TMP_InputField m_nameinput;

	public RectTransform m_weikaifanglock;

	public Sprite[] m_TianFuBgSps;

	public RectTransform m_attritips;

	private int bushu;

	private int currentSelectShenFenId;

	private ItemEquip.EQUIP_SUBTYPE currentSelectWeapon;

	private PIANXIANG_STATE currentSelectPianxiangState = PIANXIANG_STATE.PV_YIN;

	private List<List<int>> datas1 = new List<List<int>>
	{
		new List<int> { 4, 5, 6, 7, 8, 9, 10, 11 },
		new List<int> { 50, 51, 52, 53, 54, 55 },
		new List<int> { 58, 59, 60, 61, 62, 63 },
		new List<int> { 12, 13, 14, 15, 16, 17, 18, 19 },
		new List<int> { 34, 35, 36, 37, 45, 47 },
		new List<int> { 42, 43, 44, 46, 48, 49 }
	};

	private Dictionary<int, int[]> dic_Random = new Dictionary<int, int[]>();

	private AttriType[] valueTypes = new AttriType[3]
	{
		AttriType.HpMax,
		AttriType.MpMax,
		AttriType.WuXing
	};

	private Dictionary<int, int[]> dic_3dashuxingMinMax = new Dictionary<int, int[]>();

	private AttriManager playerAttriManager = new AttriManager(null);

	private Dictionary<int, int> zhandoushuxingPre = new Dictionary<int, int>();

	private Dictionary<AttriType, int> m_CustomAddAttri = new Dictionary<AttriType, int>();

	private int m_CanUseAttriPoint;

	private int m_CanUseTianFuPoint;

	private List<InsViewNewNewTianFuItem> m_CreatedInsViewNewNewTianFuItems = new List<InsViewNewNewTianFuItem>();

	private List<InsViewNewNewTianFuItem> m_SelectedInsViewNewNewTianFuItems = new List<InsViewNewNewTianFuItem>();

	private Coroutine m_ShowLoginMoveTMLCoroutine;

	public TextMeshProUGUI txt_NameDes;

	protected override void Awake()
	{
		base.Awake();
		Instance = this;
		m_NextBuBtn.onClick.AddListener(delegate
		{
			if (bushu < 2)
			{
				OnNextClick();
			}
		});
		m_LastBtn.onClick.AddListener(delegate
		{
			OnBackClick();
		});
		m_LastBtn1.onClick.AddListener(delegate
		{
			OnBackClick();
		});
		m_ZhanKaiTianFuBtn.onClick.AddListener(delegate
		{
			OpenTianFuSelecePanel();
		});
		m_TianFuPanelCloseBtn.onClick.AddListener(delegate
		{
			CloseTianFuSelecePanel();
		});
		m_weikaifanglock.SetActivate(active: false);
		m_TianfuScrollViewPrefab.SetActivate(active: false);
		m_Panel_TianfuScrollViewPrefab.SetActivate(active: false);
		m_Panel_TianfuItemsScrollViewPrefab.SetActivate(active: false);
		m_TianFuPanel.SetActivate(active: false);
		m_attritips.SetActivate(active: false);
		m_shuaxingbtn.onClick.AddListener(delegate
		{
			RandomFeiZhanDouAttri();
			RefreshAttriUI();
		});
		m_tianfudestipOriginPos = m_tianfudestip.anchoredPosition;
		m_CanUseAttriPoint = 0;
		m_CanUseTianFuPoint = 0;
		currentSelectShenFenId = -1;
		currentSelectWeapon = ItemEquip.EQUIP_SUBTYPE.ES_WEAPON_START;
		currentSelectPianxiangState = PIANXIANG_STATE.PV_YIN;
		m_ShengFenBtns[0].onClick.AddListener(delegate
		{
			OnShenFenListItemSelect(PlayerPrototype.GetPlayerInfoByGroupId(1));
		});
		m_ShengFenBtns[1].onClick.AddListener(delegate
		{
			OnShenFenListItemSelect(PlayerPrototype.GetPlayerInfoByGroupId(2));
		});
		m_ShengFenBtns[2].onClick.AddListener(delegate
		{
			OnShenFenListItemSelect(PlayerPrototype.GetPlayerInfoByGroupId(3));
		});
		m_shuxingitems[0].FindChildCustom<Button>("reduceBtn").onClick.AddListener(delegate
		{
			OnShuXingJiaDianMod(AttriType.YuanQi, -1);
		});
		m_shuxingitems[0].FindChildCustom<Button>("addBtn").onClick.AddListener(delegate
		{
			OnShuXingJiaDianMod(AttriType.YuanQi, 1);
		});
		m_shuxingitems[1].FindChildCustom<Button>("reduceBtn").onClick.AddListener(delegate
		{
			OnShuXingJiaDianMod(AttriType.GenGu, -1);
		});
		m_shuxingitems[1].FindChildCustom<Button>("addBtn").onClick.AddListener(delegate
		{
			OnShuXingJiaDianMod(AttriType.GenGu, 1);
		});
		m_shuxingitems[2].FindChildCustom<Button>("reduceBtn").onClick.AddListener(delegate
		{
			OnShuXingJiaDianMod(AttriType.JinGu, -1);
		});
		m_shuxingitems[2].FindChildCustom<Button>("addBtn").onClick.AddListener(delegate
		{
			OnShuXingJiaDianMod(AttriType.JinGu, 1);
		});
		m_shuxingitems[3].FindChildCustom<Button>("reduceBtn").onClick.AddListener(delegate
		{
			OnShuXingJiaDianMod(AttriType.NeiXi, -1);
		});
		m_shuxingitems[3].FindChildCustom<Button>("addBtn").onClick.AddListener(delegate
		{
			OnShuXingJiaDianMod(AttriType.NeiXi, 1);
		});
		m_shuxingitems[4].FindChildCustom<Button>("reduceBtn").onClick.AddListener(delegate
		{
			OnShuXingJiaDianMod(AttriType.TiPo, -1);
		});
		m_shuxingitems[4].FindChildCustom<Button>("addBtn").onClick.AddListener(delegate
		{
			OnShuXingJiaDianMod(AttriType.TiPo, 1);
		});
		m_shuxingitems[5].FindChildCustom<Button>("reduceBtn").onClick.AddListener(delegate
		{
			OnShuXingJiaDianMod(AttriType.JingShen, -1);
		});
		m_shuxingitems[5].FindChildCustom<Button>("addBtn").onClick.AddListener(delegate
		{
			OnShuXingJiaDianMod(AttriType.JingShen, 1);
		});
		m_shuxingitems[6].FindChildCustom<Button>("reduceBtn").onClick.AddListener(delegate
		{
			OnShuXingJiaDianMod(AttriType.ShenFa, -1);
		});
		m_shuxingitems[6].FindChildCustom<Button>("addBtn").onClick.AddListener(delegate
		{
			OnShuXingJiaDianMod(AttriType.ShenFa, 1);
		});
		m_shuxingitems[7].FindChildCustom<Button>("reduceBtn").onClick.AddListener(delegate
		{
			OnShuXingJiaDianMod(AttriType.ZhuanZhu, -1);
		});
		m_shuxingitems[7].FindChildCustom<Button>("addBtn").onClick.AddListener(delegate
		{
			OnShuXingJiaDianMod(AttriType.ZhuanZhu, 1);
		});
		m_taoluBtns[0].onClick.AddListener(delegate
		{
			OnTaoLuSelect(ItemEquip.EQUIP_SUBTYPE.ES_WEAPON_START);
		});
		m_taoluBtns[1].onClick.AddListener(delegate
		{
			OnTaoLuSelect(ItemEquip.EQUIP_SUBTYPE.ES_DAO);
		});
		m_taoluBtns[2].onClick.AddListener(delegate
		{
			OnTaoLuSelect(ItemEquip.EQUIP_SUBTYPE.ES_QIANG_GUN);
		});
		m_taoluBtns[3].onClick.AddListener(delegate
		{
			OnTaoLuSelect(ItemEquip.EQUIP_SUBTYPE.ES_BO_JI);
		});
		m_taoluBtns[4].onClick.AddListener(delegate
		{
			OnTaoLuSelect(ItemEquip.EQUIP_SUBTYPE.ES_AN_QI);
		});
		m_PianXiangBtns[0].onClick.AddListener(delegate
		{
			currentSelectPianxiangState = PIANXIANG_STATE.PV_YIN;
			RefreshAttriUI();
		});
		m_PianXiangBtns[1].onClick.AddListener(delegate
		{
			currentSelectPianxiangState = PIANXIANG_STATE.PV_YANG;
			RefreshAttriUI();
		});
		m_PianXiangBtns[2].onClick.AddListener(delegate
		{
			currentSelectPianxiangState = PIANXIANG_STATE.PV_GANG;
			RefreshAttriUI();
		});
		m_PianXiangBtns[3].onClick.AddListener(delegate
		{
			currentSelectPianxiangState = PIANXIANG_STATE.PV_ROU;
			RefreshAttriUI();
		});
		m_PianXiangBtns[4].onClick.AddListener(delegate
		{
			currentSelectPianxiangState = PIANXIANG_STATE.PV_DU;
			RefreshAttriUI();
		});
		m_tianfudestip.SetActivate(active: false);
		m_ShengFenBtns[0].onClick.Invoke();
		m_nameinput.onValueChanged.AddListener(delegate(string newStr)
		{
			string key = "";
			if (Tools.IsStrAvailable(newStr) && !KeywordFilter.CanPass(newStr, out key))
			{
				m_NextBuBtn.interactable = false;
				Tools.MsgBox(LocalString.inputname, null, confirmBtnOnly: true);
				m_nameinput.text = PlayerController.Instance.m_PlayerEntity.GetNpcName();
			}
			else if (newStr.Length > 7)
			{
				m_NextBuBtn.interactable = false;
				Tools.MsgBox(LocalString.nametoolong, null, confirmBtnOnly: true);
				m_nameinput.text = newStr.Substring(0, 7);
			}
			else if (Tools.IsStrAvailable(newStr))
			{
				m_NextBuBtn.interactable = true;
			}
			else
			{
				m_NextBuBtn.interactable = false;
			}
		});
		m_nameinput.onEndEdit.AddListener(delegate(string newStr)
		{
			string key = "";
			if (Tools.IsStrAvailable(newStr) && !KeywordFilter.CanPass(newStr, out key))
			{
				m_NextBuBtn.interactable = false;
				Tools.MsgBox(LocalString.illegelname, null, confirmBtnOnly: true);
				m_nameinput.text = PlayerController.Instance.m_PlayerEntity.GetNpcName();
			}
			else if (Tools.IsStrAvailable(newStr))
			{
				m_NextBuBtn.interactable = true;
			}
			else
			{
				m_NextBuBtn.interactable = false;
			}
		});
		bushu = 0;
		OnBuShuChange();
	}

	public new void Open()
	{
		CanvasGroup orAddComponent = base.gameObject.GetOrAddComponent<CanvasGroup>();
		(HintUILayer.Instance.FindOrElsePushForm("CommonTipView") as CommonTipView).ShowYun(orAddComponent);
	}

	private void OnShenFenListItemSelect(PlayerPrototype playerPrototype)
	{
		if (currentSelectShenFenId == playerPrototype.groupId)
		{
			return;
		}
		txt_NameDes.SetLocalText(Tools.GetPlayerBaseName(playerPrototype));
		bool flag = playerPrototype.groupId == 4;
		if (flag)
		{
			OnTaoLuSelect(ItemEquip.EQUIP_SUBTYPE.ES_AN_QI);
		}
		for (int i = 0; i < m_taoluBtns.Count; i++)
		{
			ExUtils.SetUIGray(m_taoluBtns[i].gameObject, flag && i != 4);
		}
		m_taoluBtns[0].transform.SetActivate(Tools.IsStrAvailable(playerPrototype.initSkillJian));
		m_taoluBtns[1].transform.SetActivate(Tools.IsStrAvailable(playerPrototype.initSkillDao));
		m_taoluBtns[2].transform.SetActivate(Tools.IsStrAvailable(playerPrototype.initSkillQiang));
		m_taoluBtns[3].transform.SetActivate(Tools.IsStrAvailable(playerPrototype.initSkillQuan));
		m_taoluBtns[4].transform.SetActivate(Tools.IsStrAvailable(playerPrototype.initSkillAnQi));
		foreach (Button taoluBtn in m_taoluBtns)
		{
			if (taoluBtn.gameObject.activeSelf)
			{
				taoluBtn.onClick.Invoke();
				break;
			}
		}
		m_nameinput.text = Stringlang.GetStr(playerPrototype.playerNameId);
		bool flag2 = playerPrototype.needLock == 1;
		m_NextBuBtn.interactable = !flag2;
		m_weikaifanglock.SetActivate(flag2);
		m_NextBuBtn.transform.FindChildCustom<RectTransform>("lock").SetActivate(flag2);
		if (!flag2)
		{
			WorldManager.Instance.m_CharacterLine = playerPrototype.id;
		}
		currentSelectShenFenId = playerPrototype.groupId;
		foreach (Button shengFenBtn in m_ShengFenBtns)
		{
			shengFenBtn.transform.FindChildCustom<RectTransform>("Select").SetActivate(active: false);
			shengFenBtn.transform.FindChildCustom<RectTransform>("lock").SetActivate(active: false);
		}
		foreach (RectTransform item in m_ShengFenLiHui)
		{
			item.SetActivate(active: false);
		}
		switch (currentSelectShenFenId)
		{
		case 1:
			m_ShengFenLiHui[0].SetActivate(active: true);
			m_ShengFenBtns[0].transform.FindChildCustom<RectTransform>("Select").SetActivate(active: true);
			break;
		case 2:
			m_ShengFenLiHui[1].SetActivate(active: true);
			m_ShengFenBtns[1].transform.FindChildCustom<RectTransform>("Select").SetActivate(active: true);
			break;
		case 3:
			m_ShengFenLiHui[2].SetActivate(active: true);
			m_ShengFenBtns[2].transform.FindChildCustom<RectTransform>("Select").SetActivate(active: true);
			break;
		}
		m_ShengFenBtns[0].transform.FindChildCustom<RectTransform>("lock").SetActivate(PlayerPrototype.GetPlayerInfoByGroupId(1).needLock == 1);
		m_ShengFenBtns[1].transform.FindChildCustom<RectTransform>("lock").SetActivate(PlayerPrototype.GetPlayerInfoByGroupId(2).needLock == 1);
		m_ShengFenBtns[2].transform.FindChildCustom<RectTransform>("lock").SetActivate(PlayerPrototype.GetPlayerInfoByGroupId(3).needLock == 1);
		PlayerPrototype playerInfoByGroupId = PlayerPrototype.GetPlayerInfoByGroupId(currentSelectShenFenId);
		List<FormulaBaseAttri> infoListByGroupId = FormulaBaseAttri.GetInfoListByGroupId(playerInfoByGroupId.attrId);
		m_CanUseAttriPoint = playerInfoByGroupId.attriPoint;
		m_CanUseTianFuPoint = playerInfoByGroupId.tianfuPoint;
		if (GameSaving.Instance.m_Diff5Complete)
		{
			m_CanUseTianFuPoint += 150;
		}
		else if (GameSaving.Instance.m_Diff4Complete)
		{
			m_CanUseTianFuPoint += 100;
		}
		else if (GameSaving.Instance.m_Diff3Complete)
		{
			m_CanUseTianFuPoint += 60;
		}
		else if (GameSaving.Instance.m_Diff2Complete)
		{
			m_CanUseTianFuPoint += 30;
		}
		else if (GameSaving.Instance.m_Diff1Complete)
		{
			m_CanUseTianFuPoint += 10;
		}
		Dictionary<short, int> srcAttriDic = new Dictionary<short, int>();
		for (int j = 0; j < infoListByGroupId.Count; j++)
		{
			FormulaBaseAttri formulaBaseAttri = infoListByGroupId[j];
			srcAttriDic[formulaBaseAttri.attriType] = formulaBaseAttri.minRandom;
		}
		Tools.TransfromAttriDic(ref srcAttriDic);
		Dictionary<short, int> srcAttriDic2 = new Dictionary<short, int>();
		for (int k = 0; k < infoListByGroupId.Count; k++)
		{
			FormulaBaseAttri formulaBaseAttri2 = infoListByGroupId[k];
			srcAttriDic2[formulaBaseAttri2.attriType] = formulaBaseAttri2.maxRandom;
		}
		Tools.TransfromAttriDic(ref srcAttriDic2);
		dic_Random.Clear();
		for (int l = 0; l < datas1.Count; l++)
		{
			int m;
			for (m = 0; m < datas1[l].Count; m++)
			{
				FormulaBaseAttri formulaBaseAttri3 = infoListByGroupId.Where((FormulaBaseAttri e) => e.attriType == datas1[l][m]).FirstOrDefault();
				if (formulaBaseAttri3 != null)
				{
					dic_Random[formulaBaseAttri3.attriType] = new int[2] { formulaBaseAttri3.minRandom, formulaBaseAttri3.maxRandom };
				}
			}
		}
		for (int num = 0; num < valueTypes.Length; num++)
		{
			if (srcAttriDic.ContainsKey((short)valueTypes[num]) && srcAttriDic2.ContainsKey((short)valueTypes[num]))
			{
				dic_3dashuxingMinMax[(int)valueTypes[num]] = new int[2]
				{
					srcAttriDic[(short)valueTypes[num]],
					srcAttriDic2[(short)valueTypes[num]]
				};
			}
		}
		for (int num2 = 0; num2 < infoListByGroupId.Count; num2++)
		{
			FormulaBaseAttri formulaBaseAttri4 = infoListByGroupId[num2];
			int minInclusive = srcAttriDic[formulaBaseAttri4.attriType];
			int maxExclusive = srcAttriDic[formulaBaseAttri4.attriType];
			int value = Random.Range(minInclusive, maxExclusive);
			playerAttriManager.SetAttriField((AttriType)formulaBaseAttri4.attriType, value);
		}
		foreach (KeyValuePair<int, int[]> item2 in dic_3dashuxingMinMax)
		{
			AttriType key = (AttriType)item2.Key;
			int minInclusive2 = item2.Value[0];
			int maxExclusive2 = item2.Value[1] + 1;
			int value2 = Random.Range(minInclusive2, maxExclusive2);
			playerAttriManager.SetAttriField(key, value2);
		}
		RandomAttri(showAnim: false);
		m_CustomAddAttri.Clear();
		RefreshAttriUI();
		m_SelectedInsViewNewNewTianFuItems.Clear();
		RefreshTalentUI();
		bushu = 0;
		OnBuShuChange();
	}

	public void OnTianFuItemClick(InsViewNewNewTianFuItem insViewNewNewTianFuItem)
	{
		if (m_SelectedInsViewNewNewTianFuItems.Contains(insViewNewNewTianFuItem))
		{
			return;
		}
		int num = 0;
		foreach (InsViewNewNewTianFuItem selectedInsViewNewNewTianFuItem in m_SelectedInsViewNewNewTianFuItems)
		{
			if ((selectedInsViewNewNewTianFuItem != null) & (selectedInsViewNewNewTianFuItem.data != null))
			{
				num += selectedInsViewNewNewTianFuItem.data.costDianShu;
			}
		}
		if (insViewNewNewTianFuItem.data.costDianShu > m_CanUseTianFuPoint - num)
		{
			(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_MEESAGEBOX, "MessageBox") as MessageBox).Show(LocalString.nopoint, null, confirmBtnOnly: true);
			RefreshTalentUI();
			RefreshAttriUI();
			if (m_TianFuPanel.gameObject.activeSelf)
			{
				RefreshTianFuSelectPanel();
			}
		}
		else
		{
			m_SelectedInsViewNewNewTianFuItems.Add(insViewNewNewTianFuItem);
			RefreshTalentUI();
			RefreshAttriUI();
			if (m_TianFuPanel.gameObject.activeSelf)
			{
				RefreshTianFuSelectPanel();
			}
		}
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_INSTANTIATEVIEW;
	}

	public void Hidetianfudestip()
	{
		m_tianfudestip.SetActivate(active: false);
	}

	public void Showtianfudestip(Talentprotype data)
	{
		m_tianfudestip.SetActivate(active: true);
		TextMeshProUGUI text = m_tianfudestip.FindChildCustom<TextMeshProUGUI>("tianfutitiletext");
		TextMeshProUGUI text2 = m_tianfudestip.FindChildCustom<TextMeshProUGUI>("des");
		text.SetLocalText(Stringlang.GetStr(data.name));
		text2.SetLocalText(DataManager.GetOrigStringLangByStr(Stringlang.GetStr(data.desc)));
		if (m_TianFuPanel.gameObject.activeSelf)
		{
			AppGame.ScreenPointToLocalPointInRectangle(m_tianfudestip.parent.GetComponent<RectTransform>(), Input.mousePosition, out var localPoint);
			m_tianfudestip.anchoredPosition = localPoint + Vector2.left * 20f;
		}
		else
		{
			m_tianfudestip.anchoredPosition = m_tianfudestipOriginPos;
		}
	}

	private void RefreshTalentUI()
	{
		List<Talentprotype> byGroupId = Talentprotype.GetByGroupId(currentSelectShenFenId);
		m_tianfuprefab.SetActivate(active: false);
		UIItemGrid component = m_TalentContent.GetComponent<UIItemGrid>();
		List<UIItemData> list = new List<UIItemData>();
		foreach (Talentprotype item in byGroupId)
		{
			list.Add(new TalentData
			{
				talentprotype = item
			});
		}
		component.DataProvider = list;
		while (m_CreatedTianfuPrefabs.Count < m_SelectedInsViewNewNewTianFuItems.Count)
		{
			RectTransform rectTransform = Object.Instantiate(m_TianfuScrollViewPrefab, m_TianfuScrollViewPrefab.parent);
			rectTransform.SetActivate(active: false);
			m_CreatedTianfuPrefabs.Add(rectTransform);
		}
		for (int i = 0; i < m_CreatedTianfuPrefabs.Count; i++)
		{
			RectTransform rectTransform2 = m_CreatedTianfuPrefabs[i];
			Image image = rectTransform2.FindChildCustom<Image>("tianfuicon");
			TextMeshProUGUI text = rectTransform2.FindChildCustom<TextMeshProUGUI>("tianfunametext");
			TextMeshProUGUI text2 = rectTransform2.FindChildCustom<TextMeshProUGUI>("tianfudes");
			TextMeshProUGUI textMeshProUGUI = rectTransform2.FindChildCustom<TextMeshProUGUI>("costpointtext");
			RectTransform component2 = rectTransform2.FindChildCustom<RectTransform>("empty");
			RectTransform component3 = rectTransform2.FindChildCustom<RectTransform>("Select");
			if (i < m_SelectedInsViewNewNewTianFuItems.Count)
			{
				rectTransform2.SetActivate(active: true);
				InsViewNewNewTianFuItem selectItem = m_SelectedInsViewNewNewTianFuItems[i];
				Talentprotype data = selectItem.data;
				if (data.quality < Instance.m_TianFuBgSps.Length)
				{
					image.sprite = Instance.m_TianFuBgSps[data.quality];
				}
				else
				{
					image.sprite = Instance.m_TianFuBgSps[0];
				}
				text.SetLocalText(Stringlang.GetStr(data.name));
				text2.SetLocalText(DataManager.GetOrigStringLangByStr(Stringlang.GetStr(data.desc)));
				if (data.costDianShu > 0)
				{
					ColorUtility.TryParseHtmlString("#ee5e5e", out var color);
					textMeshProUGUI.color = color;
					textMeshProUGUI.SetLocalText(Mathf.Abs(data.costDianShu).ToString());
				}
				else
				{
					ColorUtility.TryParseHtmlString("#fffbea", out var color2);
					textMeshProUGUI.color = color2;
					textMeshProUGUI.SetLocalText("-" + Mathf.Abs(data.costDianShu));
				}
				component3.SetActivate(active: false);
				component2.SetActivate(active: false);
				rectTransform2.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
				{
					int num = 0;
					foreach (InsViewNewNewTianFuItem selectedInsViewNewNewTianFuItem in m_SelectedInsViewNewNewTianFuItems)
					{
						if (!(selectItem == selectedInsViewNewNewTianFuItem) && ((selectedInsViewNewNewTianFuItem != null) & (selectedInsViewNewNewTianFuItem.data != null)))
						{
							num += selectedInsViewNewNewTianFuItem.data.costDianShu;
						}
					}
					if (m_CanUseTianFuPoint - num < 0)
					{
						(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_MEESAGEBOX, "MessageBox") as MessageBox).Show(LocalString.notalentpoint, null, confirmBtnOnly: true);
					}
					else
					{
						m_SelectedInsViewNewNewTianFuItems.Remove(selectItem);
						RefreshTalentUI();
						RefreshAttriUI();
					}
				};
			}
			else
			{
				rectTransform2.SetActivate(active: false);
			}
		}
		if (m_SelectedInsViewNewNewTianFuItems.Count >= 3)
		{
			m_tianfuchaokong1.SetActivate(active: false);
		}
		else
		{
			m_tianfuchaokong1.SetActivate(active: true);
		}
		RectTransform parent = m_gudingtianfuslot[0];
		Image image2 = parent.FindChildCustom<Image>("tianfuicon");
		TextMeshProUGUI text3 = parent.FindChildCustom<TextMeshProUGUI>("tianfunametext");
		TextMeshProUGUI text4 = parent.FindChildCustom<TextMeshProUGUI>("tianfudes");
		Talentprotype infoById = Talentprotype.GetInfoById(PlayerPrototype.GetPlayerInfoByGroupId(currentSelectShenFenId).talentIdXianTian);
		if (infoById.quality < Instance.m_TianFuBgSps.Length)
		{
			image2.sprite = Instance.m_TianFuBgSps[infoById.quality];
		}
		else
		{
			image2.sprite = Instance.m_TianFuBgSps[0];
		}
		text3.SetLocalText(Stringlang.GetStr(infoById.name));
		text4.SetLocalText(DataManager.GetOrigStringLangByStr(Stringlang.GetStr(infoById.desc)));
	}

	private void RandomAttri(bool showAnim = true)
	{
		for (int i = 0; i < datas1.Count; i++)
		{
			for (int j = 0; j < datas1[i].Count; j++)
			{
				int num = datas1[i][j];
				AttriType attritype = (AttriType)num;
				if (dic_Random.ContainsKey(num))
				{
					int minInclusive = dic_Random[num][0];
					int maxExclusive = dic_Random[num][1] + 1;
					int value = Random.Range(minInclusive, maxExclusive);
					playerAttriManager.SetAttriField(attritype, value);
				}
			}
		}
		foreach (KeyValuePair<int, int[]> item in dic_3dashuxingMinMax)
		{
			AttriType key = (AttriType)item.Key;
			int minInclusive2 = item.Value[0];
			int maxExclusive2 = item.Value[1] + 1;
			int value2 = Random.Range(minInclusive2, maxExclusive2);
			playerAttriManager.SetAttriField(key, value2);
		}
		foreach (int item2 in datas1[0])
		{
			zhandoushuxingPre[item2] = playerAttriManager.GetAttriResult((AttriType)item2);
		}
	}

	private void RandomFeiZhanDouAttri()
	{
		for (int i = 0; i < datas1.Count; i++)
		{
			if (i == 0)
			{
				continue;
			}
			for (int j = 0; j < datas1[i].Count; j++)
			{
				int num = datas1[i][j];
				AttriType attritype = (AttriType)num;
				if (dic_Random.ContainsKey(num))
				{
					int minInclusive = dic_Random[num][0];
					int maxExclusive = dic_Random[num][1] + 1;
					int value = Random.Range(minInclusive, maxExclusive);
					playerAttriManager.SetAttriField(attritype, value);
				}
			}
		}
	}

	private void RefreshAttriUI()
	{
		playerAttriManager.SetDirty();
		m_qixuetext.SetLocalText(playerAttriManager.GetAttriResult(AttriType.HpMax).ToString());
		m_zhenqitext.SetLocalText(playerAttriManager.GetAttriResult(AttriType.MpMax).ToString());
		m_wuxingtext.SetLocalText(playerAttriManager.GetAttriResult(AttriType.WuXing).ToString());
		m_shuxingitems[0].FindChildCustom<TextMeshProUGUI>("valuetext").SetLocalText(playerAttriManager.GetAttriResult(AttriType.YuanQi).ToString());
		m_shuxingitems[1].FindChildCustom<TextMeshProUGUI>("valuetext").SetLocalText(playerAttriManager.GetAttriResult(AttriType.GenGu).ToString());
		m_shuxingitems[2].FindChildCustom<TextMeshProUGUI>("valuetext").SetLocalText(playerAttriManager.GetAttriResult(AttriType.JinGu).ToString());
		m_shuxingitems[3].FindChildCustom<TextMeshProUGUI>("valuetext").SetLocalText(playerAttriManager.GetAttriResult(AttriType.NeiXi).ToString());
		m_shuxingitems[4].FindChildCustom<TextMeshProUGUI>("valuetext").SetLocalText(playerAttriManager.GetAttriResult(AttriType.TiPo).ToString());
		m_shuxingitems[5].FindChildCustom<TextMeshProUGUI>("valuetext").SetLocalText(playerAttriManager.GetAttriResult(AttriType.JingShen).ToString());
		m_shuxingitems[6].FindChildCustom<TextMeshProUGUI>("valuetext").SetLocalText(playerAttriManager.GetAttriResult(AttriType.ShenFa).ToString());
		m_shuxingitems[7].FindChildCustom<TextMeshProUGUI>("valuetext").SetLocalText(playerAttriManager.GetAttriResult(AttriType.ZhuanZhu).ToString());
		m_shuxingitems[0].FindChildCustom<RectTransform>("tipbtn").GetOrAddComponent<PointerInOutComponnet>().On_MouseIn = delegate
		{
			ShowOrHideAttritip(show: true, AttriType.YuanQi);
		};
		m_shuxingitems[0].FindChildCustom<RectTransform>("tipbtn").GetOrAddComponent<PointerInOutComponnet>().On_MouseOut = delegate
		{
			ShowOrHideAttritip(show: false, AttriType.YuanQi);
		};
		m_shuxingitems[1].FindChildCustom<RectTransform>("tipbtn").GetOrAddComponent<PointerInOutComponnet>().On_MouseIn = delegate
		{
			ShowOrHideAttritip(show: true, AttriType.GenGu);
		};
		m_shuxingitems[1].FindChildCustom<RectTransform>("tipbtn").GetOrAddComponent<PointerInOutComponnet>().On_MouseOut = delegate
		{
			ShowOrHideAttritip(show: false, AttriType.GenGu);
		};
		m_shuxingitems[2].FindChildCustom<RectTransform>("tipbtn").GetOrAddComponent<PointerInOutComponnet>().On_MouseIn = delegate
		{
			ShowOrHideAttritip(show: true, AttriType.JinGu);
		};
		m_shuxingitems[2].FindChildCustom<RectTransform>("tipbtn").GetOrAddComponent<PointerInOutComponnet>().On_MouseOut = delegate
		{
			ShowOrHideAttritip(show: false, AttriType.JinGu);
		};
		m_shuxingitems[3].FindChildCustom<RectTransform>("tipbtn").GetOrAddComponent<PointerInOutComponnet>().On_MouseIn = delegate
		{
			ShowOrHideAttritip(show: true, AttriType.NeiXi);
		};
		m_shuxingitems[3].FindChildCustom<RectTransform>("tipbtn").GetOrAddComponent<PointerInOutComponnet>().On_MouseOut = delegate
		{
			ShowOrHideAttritip(show: false, AttriType.NeiXi);
		};
		m_shuxingitems[4].FindChildCustom<RectTransform>("tipbtn").GetOrAddComponent<PointerInOutComponnet>().On_MouseIn = delegate
		{
			ShowOrHideAttritip(show: true, AttriType.TiPo);
		};
		m_shuxingitems[4].FindChildCustom<RectTransform>("tipbtn").GetOrAddComponent<PointerInOutComponnet>().On_MouseOut = delegate
		{
			ShowOrHideAttritip(show: false, AttriType.TiPo);
		};
		m_shuxingitems[5].FindChildCustom<RectTransform>("tipbtn").GetOrAddComponent<PointerInOutComponnet>().On_MouseIn = delegate
		{
			ShowOrHideAttritip(show: true, AttriType.JingShen);
		};
		m_shuxingitems[5].FindChildCustom<RectTransform>("tipbtn").GetOrAddComponent<PointerInOutComponnet>().On_MouseOut = delegate
		{
			ShowOrHideAttritip(show: false, AttriType.JingShen);
		};
		m_shuxingitems[6].FindChildCustom<RectTransform>("tipbtn").GetOrAddComponent<PointerInOutComponnet>().On_MouseIn = delegate
		{
			ShowOrHideAttritip(show: true, AttriType.ShenFa);
		};
		m_shuxingitems[6].FindChildCustom<RectTransform>("tipbtn").GetOrAddComponent<PointerInOutComponnet>().On_MouseOut = delegate
		{
			ShowOrHideAttritip(show: false, AttriType.ShenFa);
		};
		m_shuxingitems[7].FindChildCustom<RectTransform>("tipbtn").GetOrAddComponent<PointerInOutComponnet>().On_MouseIn = delegate
		{
			ShowOrHideAttritip(show: true, AttriType.ZhuanZhu);
		};
		m_shuxingitems[7].FindChildCustom<RectTransform>("tipbtn").GetOrAddComponent<PointerInOutComponnet>().On_MouseOut = delegate
		{
			ShowOrHideAttritip(show: false, AttriType.ZhuanZhu);
		};
		m_shuxingdianshutext.SetLocalText(m_CanUseAttriPoint.ToString());
		int num = 0;
		foreach (InsViewNewNewTianFuItem selectedInsViewNewNewTianFuItem in m_SelectedInsViewNewNewTianFuItems)
		{
			if ((selectedInsViewNewNewTianFuItem != null) & (selectedInsViewNewNewTianFuItem.data != null))
			{
				num += selectedInsViewNewNewTianFuItem.data.costDianShu;
			}
		}
		m_tianfudianshutext.SetLocalText((m_CanUseTianFuPoint - num).ToString());
		foreach (Button pianXiangBtn in m_PianXiangBtns)
		{
			pianXiangBtn.transform.FindChildCustom<Image>("select").SetActivate(active: false);
		}
		foreach (RectTransform item in m_PianXiangBg)
		{
			item.SetActivate(active: false);
		}
		m_PianXiangBtns[0].transform.FindChildCustom<TextMeshProUGUI>("value").SetLocalText(playerAttriManager.GetAttriResult(AttriType.Yin).ToString());
		m_PianXiangBtns[1].transform.FindChildCustom<TextMeshProUGUI>("value").SetLocalText(playerAttriManager.GetAttriResult(AttriType.Yang).ToString());
		m_PianXiangBtns[2].transform.FindChildCustom<TextMeshProUGUI>("value").SetLocalText(playerAttriManager.GetAttriResult(AttriType.Gang).ToString());
		m_PianXiangBtns[3].transform.FindChildCustom<TextMeshProUGUI>("value").SetLocalText(playerAttriManager.GetAttriResult(AttriType.Rou).ToString());
		m_PianXiangBtns[4].transform.FindChildCustom<TextMeshProUGUI>("value").SetLocalText(playerAttriManager.GetAttriResult(AttriType.Du).ToString());
		switch (currentSelectPianxiangState)
		{
		case PIANXIANG_STATE.PV_YIN:
			m_PianXiangBtns[0].transform.FindChildCustom<Image>("select").SetActivate(active: true);
			m_PianXiangBg[0].SetActivate(active: true);
			m_pianxiangdestext.SetLocalText(LocalStringArray.AttriTipDic[AttriType.Yin]);
			m_pianxiangshuxingtext.SetLocalText(playerAttriManager.GetAttriResult(AttriType.Yin).ToString());
			break;
		case PIANXIANG_STATE.PV_YANG:
			m_PianXiangBtns[1].transform.FindChildCustom<Image>("select").SetActivate(active: true);
			m_PianXiangBg[1].SetActivate(active: true);
			m_pianxiangdestext.SetLocalText(LocalStringArray.AttriTipDic[AttriType.Yang]);
			m_pianxiangshuxingtext.SetLocalText(playerAttriManager.GetAttriResult(AttriType.Yang).ToString());
			break;
		case PIANXIANG_STATE.PV_GANG:
			m_PianXiangBtns[2].transform.FindChildCustom<Image>("select").SetActivate(active: true);
			m_PianXiangBg[2].SetActivate(active: true);
			m_pianxiangdestext.SetLocalText(LocalStringArray.AttriTipDic[AttriType.Gang]);
			m_pianxiangshuxingtext.SetLocalText(playerAttriManager.GetAttriResult(AttriType.Gang).ToString());
			break;
		case PIANXIANG_STATE.PV_ROU:
			m_PianXiangBtns[3].transform.FindChildCustom<Image>("select").SetActivate(active: true);
			m_PianXiangBg[3].SetActivate(active: true);
			m_pianxiangdestext.SetLocalText(LocalStringArray.AttriTipDic[AttriType.Rou]);
			m_pianxiangshuxingtext.SetLocalText(playerAttriManager.GetAttriResult(AttriType.Rou).ToString());
			break;
		case PIANXIANG_STATE.PV_DU:
			m_PianXiangBtns[4].transform.FindChildCustom<Image>("select").SetActivate(active: true);
			m_PianXiangBg[4].SetActivate(active: true);
			m_pianxiangdestext.SetLocalText(LocalStringArray.AttriTipDic[AttriType.Du]);
			m_pianxiangshuxingtext.SetLocalText(playerAttriManager.GetAttriResult(AttriType.Du).ToString());
			break;
		}
		foreach (Button taoluBtn in m_taoluBtns)
		{
			taoluBtn.transform.FindChildCustom<Image>("select").SetActivate(active: false);
		}
		foreach (RectTransform taoluDesRect in m_taoluDesRects)
		{
			taoluDesRect.SetActivate(active: false);
		}
		switch (currentSelectWeapon)
		{
		case ItemEquip.EQUIP_SUBTYPE.ES_WEAPON_START:
			m_taoluBtns[0].transform.FindChildCustom<Image>("select").SetActivate(active: true);
			m_taoluDesRects[0].SetActivate(active: true);
			break;
		case ItemEquip.EQUIP_SUBTYPE.ES_DAO:
			m_taoluBtns[1].transform.FindChildCustom<Image>("select").SetActivate(active: true);
			m_taoluDesRects[1].SetActivate(active: true);
			break;
		case ItemEquip.EQUIP_SUBTYPE.ES_QIANG_GUN:
			m_taoluBtns[2].transform.FindChildCustom<Image>("select").SetActivate(active: true);
			m_taoluDesRects[2].SetActivate(active: true);
			break;
		case ItemEquip.EQUIP_SUBTYPE.ES_BO_JI:
			m_taoluBtns[3].transform.FindChildCustom<Image>("select").SetActivate(active: true);
			m_taoluDesRects[3].SetActivate(active: true);
			break;
		case ItemEquip.EQUIP_SUBTYPE.ES_AN_QI:
			m_taoluBtns[4].transform.FindChildCustom<Image>("select").SetActivate(active: true);
			m_taoluDesRects[4].SetActivate(active: true);
			break;
		}
		SetOneShuXingContent(m_renge, datas1[3]);
		SetOneShuXingContent(m_shenghuo, datas1[1]);
		SetOneShuXingContent(m_xueshi, datas1[5]);
		SetOneShuXingContent(m_zhanshu, datas1[4]);
		SetOneShuXingContent(m_jiyi, datas1[2]);
	}

	private void SetOneShuXingContent(RectTransform contentParent, List<int> attris)
	{
		RectTransform rectTransform = contentParent.FindChildCustom<RectTransform>("content");
		while (rectTransform.childCount < attris.Count)
		{
			Object.Instantiate(rectTransform.GetChild(0), rectTransform);
		}
		for (int i = 0; i < attris.Count; i++)
		{
			int num = attris[i];
			if (dic_Random.ContainsKey(num))
			{
				Transform child = rectTransform.GetChild(i);
				TextMeshProUGUI textMeshProUGUI = child.FindChildCustom<TextMeshProUGUI>("title");
				TextMeshProUGUI textMeshProUGUI2 = child.FindChildCustom<TextMeshProUGUI>("value");
				int attriResult = playerAttriManager.GetAttriResult((AttriType)num);
				textMeshProUGUI2.SetLocalText(attriResult.ToString());
				textMeshProUGUI.SetLocalText(LocalStringArray.m_AttrName[num]);
				int num2 = dic_Random[num][0];
				int num3 = dic_Random[num][1];
				float num4 = 1f * (float)Mathf.Abs(attriResult - num2) / (float)Mathf.Abs(num3 - num2);
				ColorUtility.TryParseHtmlString("#f0f0f0", out var color);
				if (num4 <= 0.2f)
				{
					ColorUtility.TryParseHtmlString("#9c9c9c", out color);
				}
				else if (num4 >= 0.8f)
				{
					ColorUtility.TryParseHtmlString("#ffdd68", out color);
				}
				else
				{
					ColorUtility.TryParseHtmlString("#f0f0f0", out color);
				}
				textMeshProUGUI2.color = color;
				textMeshProUGUI.color = color;
			}
		}
	}

	private void OnShuXingJiaDianMod(AttriType attriType, int value)
	{
		int num = playerAttriManager.GetAttriResult(attriType) + value;
		if (num >= 0 && (!zhandoushuxingPre.ContainsKey((int)attriType) || num >= zhandoushuxingPre[(int)attriType]) && m_CanUseAttriPoint - value >= 0)
		{
			m_CanUseAttriPoint -= value;
			playerAttriManager.SetAttriField(attriType, num, -1, -1, setDirty: true);
			RefreshAttriUI();
		}
	}

	private void OnTaoLuSelect(ItemEquip.EQUIP_SUBTYPE equipSubtype)
	{
		if (currentSelectShenFenId == 4 && equipSubtype != ItemEquip.EQUIP_SUBTYPE.ES_AN_QI)
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.entergametochange);
			return;
		}
		currentSelectWeapon = equipSubtype;
		RefreshAttriUI();
	}

	public void OnNextClick()
	{
		AudioController.PlayBtn("system_xiayibu");
		bushu++;
		OnBuShuChange();
	}

	public void OnBackClick()
	{
		AudioController.PlayBtn("system_xiayibu");
		bushu--;
		OnBuShuChange();
	}

	private void OnBuShuChange()
	{
		if (bushu >= 3)
		{
			Debug.Log("CreateRole3");
			GameSaving.Instance.m_GameDiff = AppGame.Instance.m_GAME_DIFF;
			PlayerPrototype playerInfoByGroupId = PlayerPrototype.GetPlayerInfoByGroupId(currentSelectShenFenId);
			if (playerInfoByGroupId != null)
			{
				WorldManager.Instance.m_CharacterLine = playerInfoByGroupId.id;
			}
			WorldManager.Instance.BeginGameStripCSV(isNewGame: true);
			CommonTipView.Instance.ShowOrHideMusicToggle(show: false);
			if (WorldManager.Instance.m_CharacterLine == 1)
			{
				if (m_ShowLoginMoveTMLCoroutine == null)
				{
					CanvasGroup bgMaskCanvasGroup = bgMask.GetOrAddComponent<CanvasGroup>();
					DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => bgMaskCanvasGroup.alpha, delegate(float v)
					{
						bgMaskCanvasGroup.alpha = v;
					}, 0f, 0.25f))
						.AppendCallback(delegate
						{
							m_ShowLoginMoveTMLCoroutine = StartCoroutine(ShowLoginMoveTMLNEW_NEW());
						});
				}
			}
			else
			{
				CanvasGroup bgMaskCanvasGroup2 = bgMask.GetOrAddComponent<CanvasGroup>();
				DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => bgMaskCanvasGroup2.alpha, delegate(float v)
				{
					bgMaskCanvasGroup2.alpha = v;
				}, 0f, 0.25f))
					.AppendCallback(delegate
					{
						StartCoroutine(EnterCharacterLine());
					});
			}
		}
		else if (bushu >= 2)
		{
			Debug.Log("CreateRole2");
			if (string.IsNullOrEmpty(m_nameinput.text))
			{
				(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_MEESAGEBOX, "MessageBox") as MessageBox).Show(LocalString.inputname, null, confirmBtnOnly: true);
				bushu--;
				return;
			}
			PlayerController.Instance.m_MeshComponent.SetObjectActive(state: true);
			NanDuView nanDuView = MainUILayer.Instance.PushForm("NanDuView") as NanDuView;
			if (nanDuView != null)
			{
				nanDuView.gameObject.SetActive(value: true);
			}
		}
		else if (bushu == 1)
		{
			Debug.Log("CreateRole1");
			if (m_SelectedInsViewNewNewTianFuItems.Count < 1)
			{
				(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_MEESAGEBOX, "MessageBox") as MessageBox).Show(LocalString.selecttalent2, null, confirmBtnOnly: true);
				bushu--;
				return;
			}
			if (m_CanUseAttriPoint > 0)
			{
				(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_MEESAGEBOX, "MessageBox") as MessageBox).Show(LocalString.useattripoint, null, confirmBtnOnly: true);
				bushu--;
				return;
			}
			int num = 0;
			foreach (InsViewNewNewTianFuItem selectedInsViewNewNewTianFuItem in m_SelectedInsViewNewNewTianFuItems)
			{
				if ((selectedInsViewNewNewTianFuItem != null) & (selectedInsViewNewNewTianFuItem.data != null))
				{
					num += selectedInsViewNewNewTianFuItem.data.costDianShu;
				}
			}
			if (m_CanUseTianFuPoint - num < 0)
			{
				(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_MEESAGEBOX, "MessageBox") as MessageBox).Show(LocalString.notalentpoint, null, confirmBtnOnly: true);
				bushu--;
				return;
			}
			m_Panel1.SetActivate(active: false);
			m_Panel2.SetActivate(active: true);
			foreach (RectTransform jieshao in m_jieshaos)
			{
				jieshao.SetActivate(active: false);
			}
			switch (currentSelectShenFenId)
			{
			case 1:
				m_jieshaos[0].SetActivate(active: true);
				break;
			case 2:
				m_jieshaos[1].SetActivate(active: true);
				break;
			case 3:
				m_jieshaos[2].SetActivate(active: true);
				break;
			}
			m_LastBtn1.SetActivate(active: true);
			m_LastBtn.SetActivate(active: false);
		}
		else if (bushu == 0)
		{
			Debug.Log("CreateRole0");
			m_Panel1.SetActivate(active: true);
			m_Panel2.SetActivate(active: false);
			m_LastBtn1.SetActivate(active: false);
			m_LastBtn.SetActivate(active: true);
		}
		else if (bushu < 0)
		{
			Debug.Log("CreateRole-1");
			OnClickClose();
			MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_LOGIN_NEW, "LoginViewNew");
			LoginViewNew.SetLoadVirtualCameraEnabled(enable: false);
		}
	}

	private IEnumerator EnterCharacterLine()
	{
		(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_MAINVIEW, "MainView") as MainView).HideMainView(imd: true);
		PlayerController.Instance.m_MeshComponent.SetObjectActive(state: true);
		PlayerController.Instance?.m_PlayerStateComponent?.EnterState(PlayerStateComponent.MoveState.MS_IDLE);
		yield return null;
		PlayerPrototype player = PlayerPrototype.GetPlayerInfoByGroupId(currentSelectShenFenId);
		AutomatScriptManager.Instance.ExeScript((uint)player.initscript, null, AutomatScript.ScriptType.ST_TRIGGER);
		while (AutomatScriptManager.Instance.IsExeScript(player.initscript))
		{
			yield return null;
		}
		OnConfirm();
	}

	private IEnumerator ShowLoginMoveTMLNEW_NEW()
	{
		MyTimeline Login_LaoYingTimeLine = null;
		bool inited = false;
		int initedFrame = 0;
		if (!AppGame.Instance.m_SkipLoginTML)
		{
			PrologueView prologueView = MainUILayer.Instance.FindOrElsePushForm("PrologueView") as PrologueView;
			prologueView.Open(_Continue: true);
			while (true)
			{
				if (prologueView.m_init && !inited)
				{
					MonoSingleton<TimelineManager>.Instance.CreateRoot();
					yield return MonoSingleton<TimelineManager>.Instance.AsyncLoadTimeLine("Login2/Login22");
					Login_LaoYingTimeLine = MonoSingleton<TimelineManager>.Instance.GetMyTimeLine("Login2/Login22");
					inited = true;
				}
				if (inited && initedFrame++ == 1)
				{
					Login_LaoYingTimeLine.playableDirector.Pause();
				}
				if (prologueView.isEnd)
				{
					break;
				}
				yield return null;
			}
			Login_LaoYingTimeLine.playableDirector.Resume();
		}
		else
		{
			yield return MonoSingleton<TimelineManager>.Instance.AsyncLoadTimeLine("Login2/Login22");
			MonoSingleton<TimelineManager>.Instance.GetMyTimeLine("Login2/Login22");
		}
		PlayerController.Instance.m_MeshComponent.SetObjectActive(state: true);
		(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_MAINVIEW, "MainView") as MainView).HideMainView(imd: true);
		if (MainViewSettings.X_Instance != null)
		{
			MainViewSettings.X_Instance.isAnim = true;
		}
		MySceneManager.Instance.m_LoginCanUpdate = true;
		if (PlayerController.Instance != null && PlayerController.Instance.m_RootMotionRedirect != null)
		{
			PlayerController.Instance.m_RootMotionRedirect.enabled = false;
		}
		InstantiateViewNew.m_IsNewLoginTMLFinished = false;
		yield return null;
		LoginViewNew.HideNewGameVirtualCamera();
		while (!InstantiateViewNew.m_IsNewLoginTMLFinished)
		{
			yield return null;
		}
		if (PlayerController.Instance != null && PlayerController.Instance.m_RootMotionRedirect != null)
		{
			PlayerController.Instance.m_RootMotionRedirect.enabled = true;
		}
		MySceneManager.Instance.m_LoginCanUpdate = false;
		PlayerController.Instance?.m_PlayerStateComponent?.EnterState(PlayerStateComponent.MoveState.MS_IDLE);
		OnConfirm();
		m_ShowLoginMoveTMLCoroutine = null;
		if (MainViewSettings.X_Instance != null)
		{
			MainViewSettings.X_Instance.isAnim = false;
		}
		yield return null;
		yield return new WaitForSeconds(3f);
	}

	public void OnConfirm()
	{
		OnClickClose();
		MainView.instance.hideLeftItemTip = true;
		if (WorldManager.Instance.m_PlayerEntity != null)
		{
			PlayerPrototype playerInfoByGroupId = PlayerPrototype.GetPlayerInfoByGroupId(currentSelectShenFenId);
			WorldManager.Instance.m_PlayerEntity.playerPrototypeGroupId = currentSelectShenFenId;
			WorldManager.Instance.m_PlayerEntity.m_PlayerPrototype = playerInfoByGroupId;
			WorldManager.Instance.m_PlayerEntity.m_BaseFaceInfoDir.Clear();
			WorldManager.Instance.m_PlayerEntity.m_CurFaceInfoDir.Clear();
			PlayerController.Instance?.SetFaceInfo();
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.Clear();
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.BornRandomAttri(playerInfoByGroupId);
			for (int i = 0; i < 95; i++)
			{
				int value = 0;
				if (playerAttriManager.m_value.ContainsKey(0) && playerAttriManager.m_value[0].TryGetValue((short)i, out value))
				{
					WorldManager.Instance.m_PlayerEntity.m_AttriManager.SetAttriField((AttriType)i, value);
				}
			}
			WorldManager.Instance.m_PlayerEntity.GetNpcTalents()?.Clear();
			if (playerInfoByGroupId.talentIdXianTian > 0)
			{
				WorldManager.Instance.m_PlayerEntity.InitTalentlist();
				WorldManager.Instance.m_PlayerEntity.GetNpcTalents().Add(playerInfoByGroupId.talentIdXianTian);
			}
			List<int> list = (from e in m_SelectedInsViewNewNewTianFuItems
				where e.data != null
				select e.data.id).ToList();
			if (list.Count > 0)
			{
				WorldManager.Instance.m_PlayerEntity.InitTalentlist();
				WorldManager.Instance.m_PlayerEntity.GetNpcTalents().AddRange(list);
			}
			WorldManager.Instance.m_PlayerEntity.ApplyTalents();
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.SetDirty();
			WorldManager.Instance.m_PlayerEntity.m_name = m_nameinput.text;
			AddLianZhao(TAOLU_TYPE.TAOLU_JIAN, 0, 1001);
			AddLianZhao(TAOLU_TYPE.TAOLU_JIAN, 1, 1002);
			AddLianZhao(TAOLU_TYPE.TAOLU_JIAN, 2, 1003);
			AddLianZhao(TAOLU_TYPE.TAOLU_JIAN, 3, 1004);
			AddLianZhao(TAOLU_TYPE.TAOLU_JIAN, 4, 1005);
			AddLianZhao(TAOLU_TYPE.TAOLU_DAO, 0, 1101);
			AddLianZhao(TAOLU_TYPE.TAOLU_DAO, 1, 1102);
			AddLianZhao(TAOLU_TYPE.TAOLU_DAO, 2, 1103);
			AddLianZhao(TAOLU_TYPE.TAOLU_DAO, 3, 1104);
			AddLianZhao(TAOLU_TYPE.TAOLU_DAO, 4, 1105);
			AddLianZhao(TAOLU_TYPE.TAOLU_QIANG, 0, 1201);
			AddLianZhao(TAOLU_TYPE.TAOLU_QIANG, 1, 1202);
			AddLianZhao(TAOLU_TYPE.TAOLU_QIANG, 2, 1203);
			AddLianZhao(TAOLU_TYPE.TAOLU_QIANG, 3, 1204);
			AddLianZhao(TAOLU_TYPE.TAOLU_QIANG, 4, 1205);
			AddLianZhao(TAOLU_TYPE.TAOLU_QUAN, 0, 1301);
			AddLianZhao(TAOLU_TYPE.TAOLU_QUAN, 1, 1302);
			AddLianZhao(TAOLU_TYPE.TAOLU_QUAN, 2, 1303);
			AddLianZhao(TAOLU_TYPE.TAOLU_QUAN, 3, 1304);
			AddLianZhao(TAOLU_TYPE.TAOLU_QUAN, 4, 1305);
			AddLianZhao(TAOLU_TYPE.TAOLU_ANQI, 0, 1401);
			AddLianZhao(TAOLU_TYPE.TAOLU_ANQI, 1, 1402);
			AddLianZhao(TAOLU_TYPE.TAOLU_ANQI, 2, 1403);
			int taoLuWeaponItemId = GetTaoLuWeaponItemId(currentSelectWeapon);
			string[] array = null;
			switch (currentSelectWeapon)
			{
			case ItemEquip.EQUIP_SUBTYPE.ES_WEAPON_START:
				array = playerInfoByGroupId.initSkillJian.Split("&");
				WorldManager.Instance.m_PlayerEntity.m_SpellManager.curTaoluType = TAOLU_TYPE.TAOLU_JIAN;
				break;
			case ItemEquip.EQUIP_SUBTYPE.ES_DAO:
				array = playerInfoByGroupId.initSkillDao.Split("&");
				WorldManager.Instance.m_PlayerEntity.m_SpellManager.curTaoluType = TAOLU_TYPE.TAOLU_DAO;
				break;
			case ItemEquip.EQUIP_SUBTYPE.ES_QIANG_GUN:
				array = playerInfoByGroupId.initSkillQiang.Split("&");
				WorldManager.Instance.m_PlayerEntity.m_SpellManager.curTaoluType = TAOLU_TYPE.TAOLU_QIANG;
				break;
			case ItemEquip.EQUIP_SUBTYPE.ES_BO_JI:
				array = playerInfoByGroupId.initSkillQuan.Split("&");
				WorldManager.Instance.m_PlayerEntity.m_SpellManager.curTaoluType = TAOLU_TYPE.TAOLU_QUAN;
				break;
			case ItemEquip.EQUIP_SUBTYPE.ES_AN_QI:
				array = playerInfoByGroupId.initSkillAnQi.Split("&");
				WorldManager.Instance.m_PlayerEntity.m_SpellManager.curTaoluType = TAOLU_TYPE.TAOLU_ANQI;
				break;
			}
			if (array != null && array.Length != 0 && int.TryParse(array[0], out var result))
			{
				Item item = WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(result, 1, mbPopMsgBox: false);
				if (WorldManager.Instance.m_PlayerEntity.m_itemStorage.UseItem(item))
				{
					WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(item, 1);
				}
				for (int num = 1; num < array.Length; num++)
				{
					int num2 = int.Parse(array[num].Split("|")[0]);
					int slotIndex = int.Parse(array[num].Split("|")[1]);
					SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(num2);
					if (spellProtype != null)
					{
						WorldManager.Instance.m_PlayerEntity.m_SpellManager.LearnSpell(num2);
						MiJi_graph.OnLearnSpell(WorldManager.Instance.m_PlayerEntity.guid, num2);
						WorldManager.Instance.m_PlayerEntity.m_SpellManager.EquipSpell((SpellType)spellProtype.spellType, (TAOLU_TYPE)spellProtype.taoluType, slotIndex, num2);
					}
				}
			}
			if (taoLuWeaponItemId != 0)
			{
				Item item2 = WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(taoLuWeaponItemId, 1, mbPopMsgBox: false);
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.EquipItem(item2, bOn: true, (int)ItemStorage.GetEquipSlotByPart(item2.GetEquip().partTypeId, (int)item2.GetEquip().subTypeId), mbRemove: false, 0L);
			}
			LearnQingGong();
		}
		PlayerController.Instance?.SetInSightCombat(set: false);
		WorldManager.Instance.m_PlayerEntity.m_LastGetXiuWeiTime = PlayerQuest.mainQuestTimeSecond;
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.ResetFieldFull();
		WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetActiveItem();
		WorldManager.Instance.m_PlayerEntity.m_TotalGetXiuWei = 0;
		if (currentSelectShenFenId == 1)
		{
			AutomatScriptManager.Instance.ExeScript(Tools.INIT_SRIPT, null, AutomatScript.ScriptType.ST_TRIGGER);
		}
		Singleton<SectSystem>.Instance.ModifySectMember(0, WorldManager.Instance.m_PlayerEntity, showMsg: false);
		RelationShipManager.Instance.InitNpcDefalutHaoGanToPlayer();
		Singleton<SectSystem>.Instance.AddSectMemberToSectSystemWhenFirstGame();
		Singleton<NpcBubbleChatRegulator>.Instance.ClearBubble();
		AppGame.Instance.m_bNewGameLoad = false;
		PlayerController.Instance.SetCameraFollow();
		(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_MAINVIEW, "MainView") as MainView).ShowMainView();
		WorldManager.Instance.SetCurMapInfo(1);
		LoginViewNew.HideNewGameVirtualCamera();
		MainView.instance.hideLeftItemTip = false;
	}

	private void AddLianZhao(TAOLU_TYPE taoluType, int weizhi, int nodeId)
	{
		LianZhao_node infoById = LianZhao_node.GetInfoById(nodeId);
		if (infoById != null)
		{
			WorldManager.Instance.m_PlayerEntity.m_LianZhaoGraphMgr.UpGradeNode(infoById.groupId, bCheck: false, bForceUpdate: true, bCost: false);
			WorldManager.Instance.m_PlayerEntity.m_LianZhaoGraphMgr.EquipLianZhao(taoluType, weizhi, nodeId);
		}
	}

	private void LearnQingGong()
	{
		List<int> dashStateList = new List<int> { 34, 34, 33, 32 };
		QingGong_node qingGong_node = (from e in QingGong_node.mTemplateList
			select e.Value into e
			where dashStateList.Contains(e.type)
			select e).FirstOrDefault();
		if (qingGong_node != null && !WorldManager.Instance.m_PlayerEntity.m_QingGongGraphMgr.IsNodeGroupActive(qingGong_node.groupId))
		{
			WorldManager.Instance.m_PlayerEntity.m_QingGongGraphMgr.UpGradeNode(qingGong_node.groupId, bCheck: false, bForceUpdate: true, bForceFromScript: true, showTip: false);
		}
	}

	private int GetTaoLuWeaponItemId(ItemEquip.EQUIP_SUBTYPE selectWeapon)
	{
		int result = 0;
		switch (selectWeapon)
		{
		case ItemEquip.EQUIP_SUBTYPE.ES_WEAPON_START:
			result = 45050;
			break;
		case ItemEquip.EQUIP_SUBTYPE.ES_DAO:
			result = 45053;
			break;
		case ItemEquip.EQUIP_SUBTYPE.ES_QIANG_GUN:
			result = 45052;
			break;
		case ItemEquip.EQUIP_SUBTYPE.ES_BO_JI:
			result = 45051;
			break;
		case ItemEquip.EQUIP_SUBTYPE.ES_AN_QI:
			result = 45071;
			break;
		}
		return result;
	}

	private void OpenTianFuSelecePanel()
	{
		m_TianFuPanel.SetActivate(active: true);
		RefreshTianFuSelectPanel();
	}

	private void CloseTianFuSelecePanel()
	{
		m_TianFuPanel.SetActivate(active: false);
		m_tianfudestip.anchoredPosition = m_tianfudestipOriginPos;
		RefreshTalentUI();
	}

	private void RefreshTianFuSelectPanel()
	{
		List<Talentprotype> byGroupId = Talentprotype.GetByGroupId(currentSelectShenFenId);
		List<UIItemData> list = new List<UIItemData>();
		foreach (Talentprotype item in byGroupId)
		{
			list.Add(new TalentData
			{
				talentprotype = item
			});
		}
		talentGrid.DataProvider = list;
		List<TalentData> list2 = m_SelectedInsViewNewNewTianFuItems.Select((InsViewNewNewTianFuItem item) => item.talentData).ToList();
		List<UIItemData> list3 = new List<UIItemData>();
		foreach (TalentData item2 in list2)
		{
			list3.Add(item2);
		}
		selectedGrid.DataProvider = list3;
		int num = 0;
		foreach (InsViewNewNewTianFuItem selectedInsViewNewNewTianFuItem in m_SelectedInsViewNewNewTianFuItems)
		{
			if ((selectedInsViewNewNewTianFuItem != null) & (selectedInsViewNewNewTianFuItem.data != null))
			{
				num += selectedInsViewNewNewTianFuItem.data.costDianShu;
			}
		}
		m_Panel_tianfudianshutext.GetComponent<TextMeshProUGUI>().SetLocalText((m_CanUseTianFuPoint - num).ToString());
	}

	public void OnClickSelectedItem(int index)
	{
		InsViewNewNewTianFuItem selectItem = m_SelectedInsViewNewNewTianFuItems[index];
		OnClickSelectedItem(selectItem);
	}

	public void OnClickSelectedItem(InsViewNewNewTianFuItem selectItem)
	{
		int num = 0;
		foreach (InsViewNewNewTianFuItem selectedInsViewNewNewTianFuItem in m_SelectedInsViewNewNewTianFuItems)
		{
			if (!(selectItem == selectedInsViewNewNewTianFuItem) && ((selectedInsViewNewNewTianFuItem != null) & (selectedInsViewNewNewTianFuItem.data != null)))
			{
				num += selectedInsViewNewNewTianFuItem.data.costDianShu;
			}
		}
		if (m_CanUseTianFuPoint - num < 0)
		{
			(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_MEESAGEBOX, "MessageBox") as MessageBox).Show(LocalString.notalentpoint, null, confirmBtnOnly: true);
			return;
		}
		m_SelectedInsViewNewNewTianFuItems.Remove(selectItem);
		RefreshAttriUI();
		RefreshTalentUI();
		RefreshTianFuSelectPanel();
	}

	public void ShowOrHideAttritip(bool show, AttriType attriType)
	{
		string text = LocalStringArray.AttriTipDic[attriType];
		TextMeshProUGUI textMeshProUGUI = m_attritips.FindChildCustom<TextMeshProUGUI>("des");
		textMeshProUGUI.SetLocalText(text);
		textMeshProUGUI.ForceMeshUpdate();
		m_attritips.SetActivate(show);
	}

	public bool IsSelectedTianFuItem(InsViewNewNewTianFuItem item)
	{
		return m_SelectedInsViewNewNewTianFuItems.Contains(item);
	}

	public void OnClickClose()
	{
		Form form = FormManager.Instance.Find("FaceSetView");
		if (form != null)
		{
			form.Close();
		}
		Close();
	}
}
