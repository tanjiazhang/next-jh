using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Excalibur;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class InstantiateViewNewNew_mobile : Form
{
	public static InstantiateViewNewNew_mobile Instance;

	public RectTransform bgMask;

	public Button m_NextBuBtn;

	public Button m_LastBtn;

	public Button m_LastBtn1;

	public List<Button> m_ShengFenBtns = new List<Button>();

	public List<Button> m_ShenFenBtn_DM = new List<Button>();

	public List<RectTransform> m_ShengFenLiHui = new List<RectTransform>();

	public List<RectTransform> m_ShenFenLiHui_DM = new List<RectTransform>();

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

	public List<Sprite> selectSprites = new List<Sprite>();

	public List<Sprite> unselectSprites = new List<Sprite>();

	public List<RectTransform> m_taoluDesRects = new List<RectTransform>();

	public Button btn_switchTaolu;

	public Image weaponIcon;

	public RectTransform m_tianfudestip;

	private Vector2 m_tianfudestipOriginPos;

	public List<Sprite> m_TalentQualitySp;

	public RectTransform m_TianfuScrollView;

	public RectTransform m_TianfuScrollViewPrefab;

	public Button m_tianfuchaokong1;

	public RectTransform tianfuTip;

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

	public Button m_ZhanKaiTianFuBtn;

	public List<RectTransform> m_gudingtianfuslot;

	public RectTransform m_Panel1;

	public RectTransform m_Panel2;

	public Button m_shuaxingbtn;

	public Button m_shuaxingbtn2;

	public RectTransform m_renge;

	public RectTransform m_shenghuo;

	public RectTransform m_xueshi;

	public RectTransform m_zhanshu;

	public RectTransform m_jiyi;

	public List<RectTransform> m_jieshaos = new List<RectTransform>();

	public List<RectTransform> m_JieShao_DM = new List<RectTransform>();

	public TMP_InputField m_nameinput;

	public RectTransform m_weikaifanglock;

	public RectTransform m_lock;

	public Sprite[] m_TianFuBgSps;

	public RectTransform m_attritips;

	public TextMeshProUGUI moshiText;

	private int bushu;

	private int currentSelectShenFenId;

	private ItemEquip.EQUIP_SUBTYPE currentSelectWeapon;

	private ItemEquip.EQUIP_SUBTYPE currentClickWeapon;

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

	private List<InsViewNewNewTianFuItem> m_SelectedInsViewNewNewTianFuItems = new List<InsViewNewNewTianFuItem>();

	private List<InsViewNewNewTianFuItem> m_TempInsViewNewNewTianFuItems = new List<InsViewNewNewTianFuItem>();

	private InsViewNewNewTianFuItem m_CurSelectesInsViewNewNewTianFuItem;

	public TextMeshProUGUI txt_NameDes;

	public Button detailBtn;

	public Button detailCloseBtn;

	public RectTransform detailPanel;

	public Button talentSelectBtn;

	public Button btn_ClearTempTalent;

	public TextMeshProUGUI m_pianxiangdestext2;

	public TextMeshProUGUI m_pianxiangshuxingtext2;

	public List<Button> m_PianXiangBtns2 = new List<Button>();

	public List<RectTransform> m_PianXiangBg2 = new List<RectTransform>();

	public Sprite[] selectBtnSprite;

	[Header("Mobile")]
	public Sprite[] sp_Tips;

	public Image img_TalentTip;

	public Image img_AttrTip;

	public Color[] color_Title;

	public TextMeshProUGUI txt_TalentTitle;

	public TextMeshProUGUI txt_AttrTitle;

	public GameObject go_TalentEmpty;

	private bool isLongPress;

	private bool isAddPress;

	private float pressTime;

	private AttriType type;

	public TextMeshProUGUI txt_PlayerDesc;

	public TextMeshProUGUI txt_PlayerTitle;

	private int addTalent;

	public static Action OnCreateRoleEvent;

	private int CurSelectIndex
	{
		get
		{
			if (!AppGame.Instance.IsDangMoJiangHu)
			{
				return currentSelectShenFenId - 1;
			}
			return currentSelectShenFenId - 25;
		}
	}

	protected override void Awake()
	{
		base.Awake();
		Instance = this;
		addTalent = GetTalentFromAchieve();
		m_NextBuBtn.onClick.AddListener(delegate
		{
			OnNextClick();
		});
		m_LastBtn.onClick.AddListener(delegate
		{
			OnBackClick();
		});
		m_LastBtn1.onClick.AddListener(delegate
		{
			OnBackClick();
		});
		m_tianfuchaokong1.onClick.AddListener(delegate
		{
			OpenTianFuSelecePanel();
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
		m_lock.SetActivate(active: false);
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
		if (m_shuaxingbtn2 != null)
		{
			m_shuaxingbtn2.onClick.AddListener(delegate
			{
				string randomName = GetRandomName();
				m_nameinput.SetTextWithoutNotify(randomName);
			});
		}
		m_tianfudestipOriginPos = m_tianfudestip.anchoredPosition;
		m_CanUseAttriPoint = 0;
		m_CanUseTianFuPoint = 0;
		currentSelectShenFenId = -1;
		currentSelectWeapon = ItemEquip.EQUIP_SUBTYPE.ES_WEAPON_START;
		currentSelectPianxiangState = PIANXIANG_STATE.PV_YIN;
		for (int num = 0; num < m_ShengFenBtns.Count; num++)
		{
			int j = num;
			m_ShengFenBtns[j].onClick.AddListener(delegate
			{
				OnShenFenListItemSelect(PlayerPrototype.GetPlayerInfoByGroupId(j + 1));
				if (j == 3)
				{
					SwitchTaolu();
				}
				OnClickShenFen(j);
			});
		}
		for (int num2 = 0; num2 < m_ShenFenBtn_DM.Count; num2++)
		{
			int j2 = num2;
			m_ShenFenBtn_DM[j2].onClick.AddListener(delegate
			{
				OnShenFenListItemSelect(PlayerPrototype.GetPlayerInfoByGroupId(25 + j2));
				OnClickShenFen(j2);
			});
		}
		new List<AttriType>
		{
			AttriType.GenGu,
			AttriType.JinGu,
			AttriType.NeiXi,
			AttriType.TiPo,
			AttriType.ShenFa
		};
		for (int num3 = 0; num3 < m_shuxingitems.Count; num3++)
		{
			Button button = m_shuxingitems[num3].FindChildCustom<Button>("reduceBtn");
			Button button2 = m_shuxingitems[num3].FindChildCustom<Button>("addBtn");
			Button button3 = m_shuxingitems[num3].FindChildCustom<Button>("maxBtn");
			AttriType attrType = GetAttriType(num3);
			button.onClick.AddListener(delegate
			{
				OnShuXingJiaDianMod(attrType, -1);
			});
			button2.onClick.AddListener(delegate
			{
				OnShuXingJiaDianMod(attrType, 1);
			});
			button3.onClick.AddListener(delegate
			{
				OnShuXingJiaDianMod(attrType, m_CanUseAttriPoint);
			});
			PointerInOutClickComponnet orAddComponent = button.GetOrAddComponent<PointerInOutClickComponnet>();
			orAddComponent.On_MouseDown = delegate
			{
				isLongPress = true;
				isAddPress = false;
				type = attrType;
				pressTime = Time.time;
			};
			orAddComponent.On_MouseUp = delegate
			{
				isLongPress = false;
				pressTime = 0f;
			};
			PointerInOutClickComponnet orAddComponent2 = button2.GetOrAddComponent<PointerInOutClickComponnet>();
			orAddComponent2.On_MouseDown = delegate
			{
				isLongPress = true;
				isAddPress = true;
				type = attrType;
				pressTime = Time.time;
			};
			orAddComponent2.On_MouseUp = delegate
			{
				isLongPress = false;
				pressTime = 0f;
			};
		}
		detailPanel.SetActivate(active: false);
		detailBtn.onClick.AddListener(delegate
		{
			detailPanel.SetActivate(active: true);
			CommonTipView.Instance.m_MusicToggle.SetActivate(active: false);
			RefreshAttriPanel(currentSelectPianxiangState);
		});
		detailCloseBtn.onClick.AddListener(delegate
		{
			detailPanel.SetActivate(active: false);
		});
		talentSelectBtn.onClick.AddListener(OnBtnTalentSelectClick);
		btn_ClearTempTalent.onClick.AddListener(OnBtnClearTempTalentClick);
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
		if (btn_switchTaolu != null)
		{
			btn_switchTaolu.onClick.AddListener(SwitchTaolu);
		}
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
		m_PianXiangBtns2[0].onClick.AddListener(delegate
		{
			RefreshAttriPanel(PIANXIANG_STATE.PV_YIN);
		});
		m_PianXiangBtns2[1].onClick.AddListener(delegate
		{
			RefreshAttriPanel(PIANXIANG_STATE.PV_YANG);
		});
		m_PianXiangBtns2[2].onClick.AddListener(delegate
		{
			RefreshAttriPanel(PIANXIANG_STATE.PV_GANG);
		});
		m_PianXiangBtns2[3].onClick.AddListener(delegate
		{
			RefreshAttriPanel(PIANXIANG_STATE.PV_ROU);
		});
		m_PianXiangBtns2[4].onClick.AddListener(delegate
		{
			RefreshAttriPanel(PIANXIANG_STATE.PV_DU);
		});
		m_tianfudestip.SetActivate(active: false);
		m_nameinput.onValueChanged.AddListener(delegate(string newStr)
		{
			string key = "";
			if (Tools.IsStrAvailable(newStr) && !KeywordFilter.CanPass(newStr, out key))
			{
				m_NextBuBtn.interactable = false;
				Tools.MsgBox(LocalString.illegelname, null, confirmBtnOnly: true);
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
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		bushu = 0;
		OnBuShuChange();
		img_TalentTip.sprite = sp_Tips[0];
		img_AttrTip.sprite = sp_Tips[0];
		txt_TalentTitle.color = color_Title[0];
		txt_AttrTitle.color = color_Title[0];
		go_TalentEmpty.SetActivate(active: true);
		m_gudingtianfuslot[0].FindChildCustom<Image>("tianfuicon");
		CameraControllerNew.Instance.SceneHide(isHide: true);
	}

	protected override void OnClose()
	{
		base.OnClose();
		CameraControllerNew.Instance.SceneHide(isHide: false);
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_INSTANTIATEVIEW;
	}

	public static AttriType GetAttriType(int i)
	{
		return i switch
		{
			0 => AttriType.GenGu, 
			1 => AttriType.JinGu, 
			2 => AttriType.NeiXi, 
			3 => AttriType.TiPo, 
			4 => AttriType.ShenFa, 
			5 => AttriType.YuanQi, 
			6 => AttriType.JingShen, 
			7 => AttriType.ZhuanZhu, 
			_ => AttriType.YuanQi, 
		};
	}

	private new void Update()
	{
		if (!isLongPress || !(Time.time - pressTime > 0.25f))
		{
			return;
		}
		pressTime = Time.time;
		if (isAddPress)
		{
			if (m_CanUseAttriPoint != 0)
			{
				if (m_CanUseAttriPoint < 2)
				{
					OnShuXingJiaDianMod(type, m_CanUseAttriPoint);
				}
				else
				{
					OnShuXingJiaDianMod(type, 2);
				}
			}
		}
		else
		{
			int num = playerAttriManager.GetAttriResult(type) - zhandoushuxingPre[(int)type];
			if (num > 2)
			{
				OnShuXingJiaDianMod(type, -2);
			}
			else
			{
				OnShuXingJiaDianMod(type, -num);
			}
		}
	}

	public new void Open()
	{
		CanvasGroup orAddComponent = base.gameObject.GetOrAddComponent<CanvasGroup>();
		(HintUILayer.Instance.FindOrElsePushForm("CommonTipView") as CommonTipView).ShowYun(orAddComponent);
		m_CurSelectesInsViewNewNewTianFuItem = null;
	}

	private void OnClickShenFen(int index)
	{
		List<Button> list = (AppGame.Instance.IsDangMoJiangHu ? m_ShenFenBtn_DM : m_ShengFenBtns);
		for (int i = 0; i < list.Count; i++)
		{
			Button button = list[i];
			Image image = button.transform.FindChildCustom<Image>("icon");
			TextMeshProUGUI textMeshProUGUI = button.transform.FindChildCustom<TextMeshProUGUI>("name");
			Transform obj = button.transform.FindChildCustom<Transform>("lock");
			Image image2 = obj?.FindChildCustom<Image>("lock_icon");
			Image component = obj.GetComponent<Image>();
			Color color = image.color;
			Color color2 = image2?.color ?? Color.white;
			Color color3 = component?.color ?? Color.white;
			bool flag = i == index;
			image.color = new Color(color.r, color.g, color.b, flag ? 1f : 0.7f);
			if (ColorUtility.TryParseHtmlString(flag ? "#141313" : "#f0f0f0", out var color4))
			{
				textMeshProUGUI.color = color4;
			}
			if ((object)obj != null && obj.gameObject.activeSelf)
			{
				if (image2 != null)
				{
					image2.color = new Color(color2.r, color2.g, color2.b, flag ? 1f : 0.6f);
				}
				if (component != null)
				{
					component.color = new Color(color3.r, color3.g, color3.b, flag ? 0f : 0.35f);
				}
			}
		}
	}

	private void OnShenFenListItemSelect(PlayerPrototype playerPrototype)
	{
		txt_NameDes.SetLocalText(Tools.GetPlayerBaseName(playerPrototype));
		bool flag = playerPrototype.groupId == 4;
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
		if (flag)
		{
			OnTaoLuSelect(ItemEquip.EQUIP_SUBTYPE.ES_AN_QI);
		}
		m_nameinput.SetTextWithoutNotify(Stringlang.GetStr(playerPrototype.playerNameId));
		if (AppGame.Instance.m_OpenLine || playerPrototype.needLock != 1)
		{
			WorldManager.Instance.m_CharacterLine = playerPrototype.id;
		}
		currentSelectShenFenId = playerPrototype.groupId;
		if (!AppGame.Instance.m_OpenLine && !IsWin() && currentSelectShenFenId > 1)
		{
			m_lock.SetActivate(active: true);
			if (Debuger.EnableLog)
			{
				Debuger.LogError("未通关");
			}
			m_weikaifanglock.SetActivate(active: false);
			m_NextBuBtn.interactable = false;
			m_NextBuBtn.transform.FindChildCustom<RectTransform>("lock").SetActivate(active: true);
		}
		else
		{
			m_lock.SetActivate(active: false);
			m_NextBuBtn.interactable = true;
			m_NextBuBtn.transform.FindChildCustom<RectTransform>("lock").SetActivate(active: false);
		}
		List<Button> list = (AppGame.Instance.IsDangMoJiangHu ? m_ShenFenBtn_DM : m_ShengFenBtns);
		foreach (Button item in list)
		{
			item.transform.FindChildCustom<RectTransform>("Select").SetActivate(active: false);
			item.transform.FindChildCustom<RectTransform>("Image").SetActivate(active: true);
			item.transform.FindChildCustom<RectTransform>("lock").SetActivate(active: false);
		}
		foreach (RectTransform item2 in m_ShengFenLiHui)
		{
			item2.SetActivate(active: false);
		}
		foreach (RectTransform item3 in m_ShenFenLiHui_DM)
		{
			item3.SetActivate(active: false);
		}
		if (AppGame.Instance.IsDangMoJiangHu)
		{
			m_ShenFenLiHui_DM[CurSelectIndex].SetActivate(active: true);
		}
		else
		{
			m_ShengFenLiHui[CurSelectIndex].SetActivate(active: true);
		}
		list[CurSelectIndex].transform.FindChildCustom<RectTransform>("Select").SetActivate(active: true);
		list[CurSelectIndex].transform.FindChildCustom<RectTransform>("Image").SetActivate(active: false);
		for (int j = 0; j < list.Count; j++)
		{
			if (list[j] != null && list[j].transform != null)
			{
				RectTransform rectTransform = list[j].transform.FindChildCustom<RectTransform>("lock");
				PlayerPrototype playerInfoByGroupId = PlayerPrototype.GetPlayerInfoByGroupId(AppGame.Instance.IsDangMoJiangHu ? (25 + j) : (j + 1));
				if (playerInfoByGroupId != null && playerInfoByGroupId.needLock == 1 && !IsWin() && j != 0)
				{
					rectTransform?.SetActivate(active: true);
				}
				else
				{
					rectTransform?.SetActivate(active: false);
				}
			}
		}
		PlayerPrototype playerInfoByGroupId2 = PlayerPrototype.GetPlayerInfoByGroupId(currentSelectShenFenId);
		List<FormulaBaseAttri> infoListByGroupId = FormulaBaseAttri.GetInfoListByGroupId(playerInfoByGroupId2.attrId);
		m_CanUseAttriPoint = playerInfoByGroupId2.attriPoint;
		m_CanUseTianFuPoint = playerInfoByGroupId2.tianfuPoint;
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
		m_CanUseTianFuPoint += addTalent + GameSaving.Instance.addTalentPoint;
		Dictionary<short, int> srcAttriDic = new Dictionary<short, int>();
		for (int k = 0; k < infoListByGroupId.Count; k++)
		{
			FormulaBaseAttri formulaBaseAttri = infoListByGroupId[k];
			srcAttriDic[formulaBaseAttri.attriType] = formulaBaseAttri.minRandom;
		}
		Tools.TransfromAttriDic(ref srcAttriDic);
		Dictionary<short, int> srcAttriDic2 = new Dictionary<short, int>();
		for (int l = 0; l < infoListByGroupId.Count; l++)
		{
			FormulaBaseAttri formulaBaseAttri2 = infoListByGroupId[l];
			srcAttriDic2[formulaBaseAttri2.attriType] = formulaBaseAttri2.maxRandom;
		}
		Tools.TransfromAttriDic(ref srcAttriDic2);
		dic_Random.Clear();
		for (int m = 0; m < datas1.Count; m++)
		{
			int n;
			for (n = 0; n < datas1[m].Count; n++)
			{
				FormulaBaseAttri formulaBaseAttri3 = infoListByGroupId.Where((FormulaBaseAttri e) => e.attriType == datas1[m][n]).FirstOrDefault();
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
			int maxExclusive = srcAttriDic2[formulaBaseAttri4.attriType];
			int value = UnityEngine.Random.Range(minInclusive, maxExclusive);
			playerAttriManager.SetAttriField((AttriType)formulaBaseAttri4.attriType, value);
		}
		foreach (KeyValuePair<int, int[]> item4 in dic_3dashuxingMinMax)
		{
			AttriType key = (AttriType)item4.Key;
			int minInclusive2 = item4.Value[0];
			int maxExclusive2 = item4.Value[1] + 1;
			int value2 = UnityEngine.Random.Range(minInclusive2, maxExclusive2);
			playerAttriManager.SetAttriField(key, value2);
		}
		RandomAttri(showAnim: false);
		m_CustomAddAttri.Clear();
		RefreshAttriUI();
		m_SelectedInsViewNewNewTianFuItems.Clear();
		m_TempInsViewNewNewTianFuItems.Clear();
		RefreshTalentUI();
	}

	private bool IsWin()
	{
		if (!GameSaving.Instance.m_Diff1Complete && !GameSaving.Instance.m_Diff2Complete && !GameSaving.Instance.m_Diff3Complete && !GameSaving.Instance.m_Diff4Complete)
		{
			return GameSaving.Instance.m_Diff5Complete;
		}
		return true;
	}

	public void OnTianFuItemClick(InsViewNewNewTianFuItem insViewNewNewTianFuItem)
	{
		if (!(insViewNewNewTianFuItem == null))
		{
			m_CurSelectesInsViewNewNewTianFuItem = ((m_CurSelectesInsViewNewNewTianFuItem == insViewNewNewTianFuItem) ? null : insViewNewNewTianFuItem);
		}
	}

	public void OnClickSelectedItem(int index, bool remove = false)
	{
		InsViewNewNewTianFuItem insViewNewNewTianFuItem = m_TempInsViewNewNewTianFuItems[index];
		OnTianFuItemSelect(insViewNewNewTianFuItem, remove);
	}

	public void OnTianFuItemSelect(InsViewNewNewTianFuItem insViewNewNewTianFuItem, bool remove = false)
	{
		if (!(insViewNewNewTianFuItem == null))
		{
			if (m_TempInsViewNewNewTianFuItems.Contains(insViewNewNewTianFuItem))
			{
				m_TempInsViewNewNewTianFuItems.Remove(insViewNewNewTianFuItem);
			}
			else
			{
				m_TempInsViewNewNewTianFuItems.Insert(0, insViewNewNewTianFuItem);
			}
			if (m_TianFuPanel.gameObject.activeSelf)
			{
				RefreshTianFuSelectPanel();
			}
		}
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
		while (m_CreatedTianfuPrefabs.Count < m_SelectedInsViewNewNewTianFuItems.Count)
		{
			RectTransform rectTransform = UnityEngine.Object.Instantiate(m_TianfuScrollViewPrefab, m_TianfuScrollViewPrefab.parent);
			rectTransform.SetActivate(active: false);
			m_CreatedTianfuPrefabs.Add(rectTransform);
		}
		PointerInOutClickComponnet pointerInOutClickComponnet = null;
		for (int i = 0; i < m_CreatedTianfuPrefabs.Count; i++)
		{
			RectTransform rectTransform2 = m_CreatedTianfuPrefabs[i];
			Image image = rectTransform2.FindChildCustom<Image>("tianfuicon");
			TextMeshProUGUI text = rectTransform2.FindChildCustom<TextMeshProUGUI>("tianfunametext");
			TextMeshProUGUI text2 = rectTransform2.FindChildCustom<TextMeshProUGUI>("tianfudes");
			TextMeshProUGUI textMeshProUGUI = rectTransform2.FindChildCustom<TextMeshProUGUI>("costpointtext");
			RectTransform component = rectTransform2.FindChildCustom<RectTransform>("empty");
			RectTransform component2 = rectTransform2.FindChildCustom<RectTransform>("Select");
			if (i < m_SelectedInsViewNewNewTianFuItems.Count)
			{
				rectTransform2.SetActivate(active: true);
				InsViewNewNewTianFuItem insViewNewNewTianFuItem = m_SelectedInsViewNewNewTianFuItems[i];
				Talentprotype talentprotype = insViewNewNewTianFuItem.data;
				if (talentprotype.quality < m_TianFuBgSps.Length)
				{
					image.sprite = m_TianFuBgSps[talentprotype.quality];
				}
				else
				{
					image.sprite = m_TianFuBgSps[0];
				}
				pointerInOutClickComponnet = image.GetOrAddComponent<PointerInOutClickComponnet>();
				pointerInOutClickComponnet.On_MouseClick = delegate
				{
					(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).m_TextMeshLinkTip.ShowTip(DataManager.GetOrigStringLangByStr(Stringlang.GetStr(talentprotype.desc)));
				};
				text.SetLocalText(Stringlang.GetStr(talentprotype.name));
				text2.SetLocalText(DataManager.GetOrigStringLangByStr(Stringlang.GetStr(talentprotype.desc)));
				if (talentprotype.costDianShu > 0)
				{
					ColorUtility.TryParseHtmlString("#ee5e5e", out var color);
					textMeshProUGUI.color = color;
					textMeshProUGUI.SetLocalText(Mathf.Abs(talentprotype.costDianShu).ToString());
				}
				else
				{
					ColorUtility.TryParseHtmlString("#fffbea", out var color2);
					textMeshProUGUI.color = color2;
					textMeshProUGUI.SetLocalText("-" + Mathf.Abs(talentprotype.costDianShu));
				}
				component2.SetActivate(active: false);
				component.SetActivate(active: false);
			}
			else
			{
				rectTransform2.SetActivate(active: false);
			}
		}
		if (m_SelectedInsViewNewNewTianFuItems.Count >= 1)
		{
			m_tianfuchaokong1.SetActivate(active: true);
			if (tianfuTip != null)
			{
				tianfuTip.SetActivate(active: true);
				tianfuTip.GetComponent<TextMeshProUGUI>().SetLocalText(LocalString.selecttalent3);
			}
			else
			{
				tianfuTip.SetActivate(active: false);
			}
		}
		else
		{
			m_tianfuchaokong1.SetActivate(active: true);
			tianfuTip.SetActivate(active: true);
			if (tianfuTip != null)
			{
				tianfuTip.GetComponent<TextMeshProUGUI>().SetLocalText(LocalString.selecttalent3 + "<color=#848484>(" + LocalString.selecttalent4 + ")");
			}
		}
		bool flag = m_SelectedInsViewNewNewTianFuItems.Count == 0;
		img_TalentTip.sprite = sp_Tips[(!flag) ? 1u : 0u];
		txt_TalentTitle.color = color_Title[(!flag) ? 1u : 0u];
		go_TalentEmpty.SetActivate(flag);
		RectTransform parent = m_gudingtianfuslot[0];
		Image image2 = parent.FindChildCustom<Image>("tianfuicon");
		TextMeshProUGUI text3 = parent.FindChildCustom<TextMeshProUGUI>("tianfunametext");
		TextMeshProUGUI text4 = parent.FindChildCustom<TextMeshProUGUI>("tianfudes");
		PlayerPrototype playerInfoByGroupId = PlayerPrototype.GetPlayerInfoByGroupId(currentSelectShenFenId);
		Talentprotype xiantianTalent = Talentprotype.GetInfoById(playerInfoByGroupId.talentIdXianTian);
		if (xiantianTalent.quality < Instance.m_TianFuBgSps.Length)
		{
			image2.sprite = Instance.m_TianFuBgSps[xiantianTalent.quality];
		}
		else
		{
			image2.sprite = Instance.m_TianFuBgSps[0];
		}
		text3.SetLocalText(Stringlang.GetStr(xiantianTalent.name));
		text4.SetLocalText(DataManager.GetOrigStringLangByStr(Stringlang.GetStr(xiantianTalent.desc)));
		pointerInOutClickComponnet = image2.GetOrAddComponent<PointerInOutClickComponnet>();
		if (AppGame.Instance.m_MobileTest)
		{
			pointerInOutClickComponnet.On_MouseClick = delegate
			{
				(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).m_TextMeshLinkTip.ShowTip(DataManager.GetOrigStringLangByStr(Stringlang.GetStr(xiantianTalent.desc)));
			};
			return;
		}
		pointerInOutClickComponnet.On_MouseIn = delegate
		{
			(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).m_TextMeshLinkTip.ShowTip(DataManager.GetOrigStringLangByStr(Stringlang.GetStr(xiantianTalent.desc)));
		};
		pointerInOutClickComponnet.On_MouseOut = delegate
		{
			(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).m_TextMeshLinkTip.HideTip();
		};
	}

	private void OnPointClick(InsViewNewNewTianFuItem selectItem)
	{
		m_TempInsViewNewNewTianFuItems.Remove(selectItem);
		RefreshTalentUI();
		RefreshAttriUI();
		RefreshTianFuSelectPanel();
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
					int value = UnityEngine.Random.Range(minInclusive, maxExclusive);
					playerAttriManager.SetAttriField(attritype, value);
				}
			}
		}
		foreach (KeyValuePair<int, int[]> item in dic_3dashuxingMinMax)
		{
			AttriType key = (AttriType)item.Key;
			int minInclusive2 = item.Value[0];
			int maxExclusive2 = item.Value[1] + 1;
			int value2 = UnityEngine.Random.Range(minInclusive2, maxExclusive2);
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
					int value = UnityEngine.Random.Range(minInclusive, maxExclusive);
					playerAttriManager.SetAttriField(attritype, value);
				}
			}
		}
	}

	private void RefreshAttriPanel(PIANXIANG_STATE state)
	{
		foreach (Button item in m_PianXiangBtns2)
		{
			item.transform.FindChildCustom<Image>("select").SetActivate(active: false);
		}
		foreach (RectTransform item2 in m_PianXiangBg2)
		{
			item2.SetActivate(active: false);
		}
		int index = 0;
		switch (state)
		{
		case PIANXIANG_STATE.PV_YANG:
			m_pianxiangdestext2.SetLocalText(LocalStringArray.AttriTipDic[AttriType.Yang]);
			m_PianXiangBtns2[1].transform.FindChildCustom<Image>("select").SetActivate(active: true);
			m_PianXiangBg2[1].SetActivate(active: true);
			index = 1;
			m_pianxiangshuxingtext2.SetLocalText(playerAttriManager.GetAttriResult(AttriType.Yang).ToString());
			break;
		case PIANXIANG_STATE.PV_YIN:
			m_pianxiangdestext2.SetLocalText(LocalStringArray.AttriTipDic[AttriType.Yin]);
			m_PianXiangBtns2[0].transform.FindChildCustom<Image>("select").SetActivate(active: true);
			m_PianXiangBg2[0].SetActivate(active: true);
			index = 0;
			m_pianxiangshuxingtext2.SetLocalText(playerAttriManager.GetAttriResult(AttriType.Yin).ToString());
			break;
		case PIANXIANG_STATE.PV_ROU:
			m_pianxiangdestext2.SetLocalText(LocalStringArray.AttriTipDic[AttriType.Rou]);
			m_PianXiangBtns2[3].transform.FindChildCustom<Image>("select").SetActivate(active: true);
			m_PianXiangBg2[3].SetActivate(active: true);
			index = 3;
			m_pianxiangshuxingtext2.SetLocalText(playerAttriManager.GetAttriResult(AttriType.Rou).ToString());
			break;
		case PIANXIANG_STATE.PV_GANG:
			m_pianxiangdestext2.SetLocalText(LocalStringArray.AttriTipDic[AttriType.Gang]);
			m_PianXiangBtns2[2].transform.FindChildCustom<Image>("select").SetActivate(active: true);
			m_PianXiangBg2[2].SetActivate(active: true);
			index = 2;
			m_pianxiangshuxingtext2.SetLocalText(playerAttriManager.GetAttriResult(AttriType.Gang).ToString());
			break;
		case PIANXIANG_STATE.PV_DU:
			m_pianxiangdestext2.SetLocalText(LocalStringArray.AttriTipDic[AttriType.Du]);
			m_PianXiangBtns2[4].transform.FindChildCustom<Image>("select").SetActivate(active: true);
			m_PianXiangBg2[4].SetActivate(active: true);
			index = 4;
			m_pianxiangshuxingtext2.SetLocalText(playerAttriManager.GetAttriResult(AttriType.Du).ToString());
			break;
		}
		m_PianXiangBtns2[0].transform.FindChildCustom<TextMeshProUGUI>("value").SetLocalText($"<color={GetColorString(0)}>{playerAttriManager.GetAttriResult(AttriType.Yin)}</color>");
		m_PianXiangBtns2[1].transform.FindChildCustom<TextMeshProUGUI>("value").SetLocalText($"<color={GetColorString(1)}>{playerAttriManager.GetAttriResult(AttriType.Yang)}</color>");
		m_PianXiangBtns2[2].transform.FindChildCustom<TextMeshProUGUI>("value").SetLocalText($"<color={GetColorString(2)}>{playerAttriManager.GetAttriResult(AttriType.Gang)}</color>");
		m_PianXiangBtns2[3].transform.FindChildCustom<TextMeshProUGUI>("value").SetLocalText($"<color={GetColorString(3)}>{playerAttriManager.GetAttriResult(AttriType.Rou)}</color>");
		m_PianXiangBtns2[4].transform.FindChildCustom<TextMeshProUGUI>("value").SetLocalText($"<color={GetColorString(4)}>{playerAttriManager.GetAttriResult(AttriType.Du)}</color>");
		string GetColorString(int value)
		{
			if (index == value)
			{
				return "#ffd35b";
			}
			return "#f0f0f0";
		}
	}

	public static string GetAttriDesc(AttriType type)
	{
		if (LocalStringArray.attritipdics.ContainsKey(type))
		{
			int num = (AppGame.Instance.IsZhenShiJiangHu ? 1 : 0);
			if (num < LocalStringArray.attritipdics[type].Count)
			{
				return LocalStringArray.attritipdics[type][num];
			}
		}
		return "";
	}

	private void RefreshAttriUI()
	{
		playerAttriManager.SetDirty();
		m_qixuetext.SetLocalText(playerAttriManager.GetAttriResult(AttriType.HpMax).ToString());
		m_zhenqitext.SetLocalText(playerAttriManager.GetAttriResult(AttriType.MpMax).ToString());
		m_wuxingtext.SetLocalText(playerAttriManager.GetAttriResult(AttriType.WuXing).ToString());
		for (int i = 0; i < m_shuxingitems.Count; i++)
		{
			AttriType attrType = GetAttriType(i);
			string attriDesc = GetAttriDesc(attrType);
			attriDesc = " <size=28>" + attriDesc + "</size>";
			m_shuxingitems[i].FindChildCustom<TextMeshProUGUI>("name").SetLocalText("<color=" + GetColorString(attrType) + ">" + LocalStringArray.m_AttrName[(int)attrType] + "</color>" + attriDesc);
			m_shuxingitems[i].FindChildCustom<TextMeshProUGUI>("valuetext").SetLocalText($"<color={GetColorString(attrType)}>{playerAttriManager.GetAttriResult(attrType)}</color>");
			PointerInOutComponnet orAddComponent = m_shuxingitems[i].FindChildCustom<RectTransform>("name").GetOrAddComponent<PointerInOutComponnet>();
			orAddComponent.On_MouseIn = delegate
			{
				ShowOrHideAttritip(show: true, attrType);
			};
			orAddComponent.On_MouseOut = delegate
			{
				ShowOrHideAttritip(show: false, attrType);
			};
		}
		m_shuxingdianshutext.SetLocalText(m_CanUseAttriPoint.ToString());
		int num = 0;
		foreach (InsViewNewNewTianFuItem selectedInsViewNewNewTianFuItem in m_SelectedInsViewNewNewTianFuItems)
		{
			if (selectedInsViewNewNewTianFuItem != null && selectedInsViewNewNewTianFuItem.data != null)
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
		m_PianXiangBtns[0].transform.FindChildCustom<TextMeshProUGUI>("value").SetLocalText($"<color={GetColorString2(PIANXIANG_STATE.PV_YIN)}>{playerAttriManager.GetAttriResult(AttriType.Yin)}</color>");
		m_PianXiangBtns[1].transform.FindChildCustom<TextMeshProUGUI>("value").SetLocalText($"<color={GetColorString2(PIANXIANG_STATE.PV_YANG)}>{playerAttriManager.GetAttriResult(AttriType.Yang)}</color>");
		m_PianXiangBtns[2].transform.FindChildCustom<TextMeshProUGUI>("value").SetLocalText($"<color={GetColorString2(PIANXIANG_STATE.PV_GANG)}>{playerAttriManager.GetAttriResult(AttriType.Gang)}</color>");
		m_PianXiangBtns[3].transform.FindChildCustom<TextMeshProUGUI>("value").SetLocalText($"<color={GetColorString2(PIANXIANG_STATE.PV_ROU)}>{playerAttriManager.GetAttriResult(AttriType.Rou)}</color>");
		m_PianXiangBtns[4].transform.FindChildCustom<TextMeshProUGUI>("value").SetLocalText($"<color={GetColorString2(PIANXIANG_STATE.PV_DU)}>{playerAttriManager.GetAttriResult(AttriType.Du)}</color>");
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
		bool flag = m_CanUseAttriPoint == 0;
		img_AttrTip.sprite = sp_Tips[flag ? 1 : 0];
		txt_AttrTitle.color = color_Title[flag ? 1 : 0];
		RefreshTaoluSelect();
		RefreshTaoluRect();
		SetOneShuXingContent(m_renge, datas1[3]);
		SetOneShuXingContent(m_shenghuo, datas1[1]);
		SetOneShuXingContent(m_xueshi, datas1[5]);
		SetOneShuXingContent(m_zhanshu, datas1[4]);
		SetOneShuXingContent(m_jiyi, datas1[2]);
		string GetColorString(AttriType type)
		{
			int attriResult = playerAttriManager.GetAttriResult(type);
			if (zhandoushuxingPre.TryGetValue((int)type, out var value) && attriResult != value)
			{
				return "#e6b868";
			}
			return "#dcdcdc";
		}
		static string GetColorString2(PIANXIANG_STATE state)
		{
			return "#f0f0f0";
		}
	}

	private string GetRandomName()
	{
		return "";
	}

	private void RefreshTaoluBtn(Button button, bool select, int index)
	{
		Image image = button.transform.FindChildCustom<Image>("icon");
		Image image2 = button.transform.FindChildCustom<Image>("bg");
		TextMeshProUGUI textMeshProUGUI = button.transform.FindChildCustom<TextMeshProUGUI>("name");
		ColorUtility.TryParseHtmlString(select ? "#EEAD40" : "#ffffff", out var color);
		image.sprite = (select ? selectSprites[index] : unselectSprites[index]);
		image2.enabled = select;
		textMeshProUGUI.color = color;
	}

	private void RefreshTaoluSelect()
	{
		for (int i = 0; i < m_taoluBtns.Count; i++)
		{
			RefreshTaoluBtn(m_taoluBtns[i], select: false, i);
		}
		switch (currentClickWeapon)
		{
		case ItemEquip.EQUIP_SUBTYPE.ES_WEAPON_START:
			m_taoluBtns[0].transform.FindChildCustom<Image>("select").SetActivate(active: true);
			RefreshTaoluBtn(m_taoluBtns[0], select: true, 0);
			break;
		case ItemEquip.EQUIP_SUBTYPE.ES_DAO:
			m_taoluBtns[1].transform.FindChildCustom<Image>("select").SetActivate(active: true);
			RefreshTaoluBtn(m_taoluBtns[1], select: true, 1);
			break;
		case ItemEquip.EQUIP_SUBTYPE.ES_QIANG_GUN:
			m_taoluBtns[2].transform.FindChildCustom<Image>("select").SetActivate(active: true);
			RefreshTaoluBtn(m_taoluBtns[2], select: true, 2);
			break;
		case ItemEquip.EQUIP_SUBTYPE.ES_BO_JI:
			m_taoluBtns[3].transform.FindChildCustom<Image>("select").SetActivate(active: true);
			RefreshTaoluBtn(m_taoluBtns[3], select: true, 3);
			break;
		case ItemEquip.EQUIP_SUBTYPE.ES_AN_QI:
			m_taoluBtns[4].transform.FindChildCustom<Image>("select").SetActivate(active: true);
			RefreshTaoluBtn(m_taoluBtns[4], select: true, 4);
			break;
		}
		if (weaponIcon != null)
		{
			int taoLuWeaponItemId = GetTaoLuWeaponItemId(currentClickWeapon);
			weaponIcon.sprite = ItemPrototype.GetIcon(taoLuWeaponItemId);
		}
	}

	private void RefreshTaoluRect()
	{
		int num = 0;
		switch (currentSelectWeapon)
		{
		case ItemEquip.EQUIP_SUBTYPE.ES_WEAPON_START:
			num = 0;
			break;
		case ItemEquip.EQUIP_SUBTYPE.ES_DAO:
			num = 1;
			break;
		case ItemEquip.EQUIP_SUBTYPE.ES_QIANG_GUN:
			num = 2;
			break;
		case ItemEquip.EQUIP_SUBTYPE.ES_BO_JI:
			num = 3;
			break;
		case ItemEquip.EQUIP_SUBTYPE.ES_AN_QI:
			num = 4;
			break;
		}
		for (int i = 0; i < m_taoluDesRects.Count; i++)
		{
			if (i == num)
			{
				m_taoluDesRects[i].SetActivate(active: true);
			}
			else
			{
				m_taoluDesRects[i].SetActivate(active: false);
			}
		}
	}

	private void SetOneShuXingContent(RectTransform contentParent, List<int> attris)
	{
		RectTransform rectTransform = contentParent.FindChildCustom<RectTransform>("content");
		while (rectTransform.childCount < attris.Count)
		{
			UnityEngine.Object.Instantiate(rectTransform.GetChild(0), rectTransform);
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
				ColorUtility.TryParseHtmlString("#848484", out var color);
				textMeshProUGUI.color = color;
				if (num4 <= 0.2f)
				{
					ColorUtility.TryParseHtmlString("#848484", out color);
				}
				else if (num4 >= 0.8f)
				{
					ColorUtility.TryParseHtmlString("#d5b675", out color);
				}
				else
				{
					ColorUtility.TryParseHtmlString("#f0f0f0", out color);
				}
				textMeshProUGUI2.color = color;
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

	private void SwitchTaolu()
	{
		currentSelectWeapon = currentClickWeapon;
		RefreshTaoluRect();
	}

	private void OnTaoLuSelect(ItemEquip.EQUIP_SUBTYPE equipSubtype)
	{
		if (currentSelectShenFenId == 4 && equipSubtype != ItemEquip.EQUIP_SUBTYPE.ES_AN_QI)
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.entergametochange);
			return;
		}
		currentClickWeapon = equipSubtype;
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
		if (bushu == 5)
		{
			GameSaving.Instance.m_GameDiff = AppGame.Instance.m_GAME_DIFF;
			PlayerPrototype playerInfoByGroupId = PlayerPrototype.GetPlayerInfoByGroupId(currentSelectShenFenId);
			if (playerInfoByGroupId != null)
			{
				WorldManager.Instance.m_CharacterLine = playerInfoByGroupId.id;
			}
			int num = currentSelectShenFenId;
			ItemEquip.EQUIP_SUBTYPE eQUIP_SUBTYPE = currentSelectWeapon;
			List<InsViewNewNewTianFuItem> selectedInsViewNewNewTianFuItems = m_SelectedInsViewNewNewTianFuItems;
			AttriManager attriManager = playerAttriManager;
			string text = m_nameinput.text;
			OnClickClose();
			AppGame.Instance.StartCoroutine(EnterCharacterLine(num, eQUIP_SUBTYPE, selectedInsViewNewNewTianFuItems, attriManager, text));
			TriggerCreateRoleEvent();
			WorldManager.Instance.LoadScene(1);
		}
		else if (bushu == 4)
		{
			if (string.IsNullOrEmpty(m_nameinput.text))
			{
				(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_MEESAGEBOX, "MessageBox") as MessageBox).Show(LocalString.inputname, null, confirmBtnOnly: true);
				bushu--;
			}
			else
			{
				PlayerController.Instance.m_MeshComponent.SetObjectActive(state: true);
				OpenNanduView(selectMoshi: false);
			}
		}
		else if (bushu == 3)
		{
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
			int num2 = 0;
			foreach (InsViewNewNewTianFuItem selectedInsViewNewNewTianFuItem in m_SelectedInsViewNewNewTianFuItems)
			{
				if (selectedInsViewNewNewTianFuItem != null && selectedInsViewNewNewTianFuItem.data != null)
				{
					num2 += selectedInsViewNewNewTianFuItem.data.costDianShu;
				}
			}
			if (m_CanUseTianFuPoint - num2 < 0)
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
			foreach (RectTransform item in m_JieShao_DM)
			{
				item.SetActivate(active: false);
			}
			m_jieshaos[CurSelectIndex].SetActivate(active: true);
			PlayerPrototype playerInfoByGroupId2 = PlayerPrototype.GetPlayerInfoByGroupId(currentSelectShenFenId);
			txt_PlayerDesc.SetLocalText(Stringlang.GetStr(playerInfoByGroupId2.des));
			if (txt_PlayerTitle != null)
			{
				txt_PlayerTitle.SetLocalText(Stringlang.GetStr(playerInfoByGroupId2.nameId));
			}
			m_LastBtn1.SetActivate(active: true);
			m_LastBtn.SetActivate(active: false);
		}
		else if (bushu == 2)
		{
			m_Panel1.SetActivate(active: true);
			m_Panel2.SetActivate(active: false);
			m_LastBtn1.SetActivate(active: false);
			m_LastBtn.SetActivate(active: true);
			for (int i = 0; i < m_shuxingitems.Count; i++)
			{
				if (i > 4 && AppGame.Instance.IsZhenShiJiangHu)
				{
					m_shuxingitems[i].SetActivate(active: false);
				}
				else
				{
					m_shuxingitems[i].SetActivate(active: true);
				}
			}
			if (moshiText != null)
			{
				moshiText.SetLocalText("[" + LocalString.attripoint + "-" + LocalStringArray.GameMode[AppGame.Instance.IsDangMoJiangHu ? 3 : (AppGame.Instance.IsZhenShiJiangHu ? 2 : (AppGame.Instance.IsXiaNeJianHu ? 1 : 0))] + "]");
			}
			OnGameModeSelect();
			if (AppGame.Instance.IsDangMoJiangHu)
			{
				m_ShenFenBtn_DM[0].onClick.Invoke();
			}
			else
			{
				m_ShengFenBtns[0].onClick.Invoke();
			}
		}
		else if (bushu == 1)
		{
			OpenInheritView();
		}
		else if (bushu == 0)
		{
			OpenNanduView(selectMoshi: true);
		}
		else if (bushu < 0)
		{
			InheritView.ClearData();
			OnClickClose();
			MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_LOGIN_NEW, "LoginViewNew");
			LoginViewNew.SetLoadVirtualCameraEnabled(enable: false);
		}
	}

	public void OpenNanduView(bool selectMoshi)
	{
		NanDuView nanDuView = MainUILayer.Instance.FindOrElsePushForm("NanDuView") as NanDuView;
		if (nanDuView != null)
		{
			nanDuView.gameObject.SetActive(value: true);
			nanDuView.Open(selectMoshi);
		}
	}

	public void OpenInheritView()
	{
		InheritView inheritView = MainUILayer.Instance.FindOrElsePushForm("InheritView") as InheritView;
		if (inheritView != null)
		{
			inheritView.gameObject.SetActive(value: true);
		}
	}

	private static IEnumerator EnterCharacterLine(int currentSelectShenFenId, ItemEquip.EQUIP_SUBTYPE currentSelectWeapon, List<InsViewNewNewTianFuItem> m_SelectedInsViewNewNewTianFuItems, AttriManager playerAttriManager, string name)
	{
		yield return null;
		WorldManager.Instance.BeginGameStripCSV(isNewGame: true);
		(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_MAINVIEW, "MainView") as MainView).HideMainView(imd: true);
		PlayerController.Instance?.m_MeshComponent.SetObjectActive(state: true);
		PlayerController.Instance?.m_PlayerStateComponent?.EnterState(PlayerStateComponent.MoveState.MS_IDLE);
		yield return null;
		PlayerPrototype player = PlayerPrototype.GetPlayerInfoByGroupId(currentSelectShenFenId);
		AutomatScriptManager.Instance.ExeScript(player.initscript, null, AutomatScript.ScriptType.ST_TRIGGER);
		while (AutomatScriptManager.Instance.IsExeScript(player.initscript))
		{
			yield return null;
		}
		OnConfirm(currentSelectShenFenId, currentSelectWeapon, m_SelectedInsViewNewNewTianFuItems, playerAttriManager, name);
	}

	public static void OnConfirm(int currentSelectShenFenId, ItemEquip.EQUIP_SUBTYPE currentSelectWeapon, List<InsViewNewNewTianFuItem> m_SelectedInsViewNewNewTianFuItems, AttriManager playerAttriManager, string name)
	{
		MainView.instance.hideLeftItemTip = true;
		if (Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("OnConfirm--1");
		}
		if (WorldManager.Instance.m_PlayerEntity != null)
		{
			PlayerPrototype playerInfoByGroupId = PlayerPrototype.GetPlayerInfoByGroupId(currentSelectShenFenId);
			WorldManager.Instance.m_PlayerEntity.playerPrototypeGroupId = currentSelectShenFenId;
			WorldManager.Instance.m_PlayerEntity.m_PlayerPrototype = playerInfoByGroupId;
			WorldManager.Instance.m_PlayerEntity.m_BaseFaceInfoDir.Clear();
			WorldManager.Instance.m_PlayerEntity.m_CurFaceInfoDir.Clear();
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("OnConfirm--1-1");
			}
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat($"PlayerController.Instance{PlayerController.Instance}");
			}
			PlayerController.Instance?.SetFaceInfo();
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("OnConfirm--1-2");
			}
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
			foreach (int item3 in list)
			{
				Talentprotype infoById = Talentprotype.GetInfoById(item3);
				if (WorldManager.Instance.m_PlayerEntity.m_itemStorage == null || infoById.addItemId == null)
				{
					continue;
				}
				int num = UnityEngine.Random.Range(0, infoById.addItemId.Length);
				long itemId = infoById.addItemId[num];
				if (Debuger.EnableLog)
				{
					Debuger.Log("找到物品ID: " + itemId);
				}
				ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(itemId);
				if (itemPrototype != null)
				{
					if (Debuger.EnableLog)
					{
						Debuger.Log("添加物品: " + itemPrototype.itemId + " 数量: " + infoById.addItemCount);
					}
					new Item().Create(itemPrototype);
					WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(itemPrototype.itemId, infoById.addItemCount);
				}
				else if (Debuger.EnableLog)
				{
					Debuger.LogError("添加物品失败: " + itemId + " 未找到对应的物品原型");
				}
			}
			InheritView.AddInheritItem();
			InheritView.ClearData();
			Singleton<MenPaiManager>.Instance?.InitByTalent();
			WorldManager.Instance.m_PlayerEntity.ApplyTalents();
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.SetDirty();
			WorldManager.Instance.m_PlayerEntity.m_name = name;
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
				for (int num2 = 1; num2 < array.Length; num2++)
				{
					int num3 = int.Parse(array[num2].Split("|")[0]);
					int slotIndex = int.Parse(array[num2].Split("|")[1]);
					SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(num3);
					if (spellProtype != null)
					{
						WorldManager.Instance.m_PlayerEntity.m_SpellManager.LearnSpell(num3);
						MiJi_graph.OnLearnSpell(WorldManager.Instance.m_PlayerEntity.guid, num3);
						WorldManager.Instance.m_PlayerEntity.m_SpellManager.EquipSpell((SpellType)spellProtype.spellType, (TAOLU_TYPE)spellProtype.taoluType, slotIndex, num3);
					}
				}
			}
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("OnConfirm--1-3");
			}
			if (taoLuWeaponItemId != 0)
			{
				Item item2 = WorldManager.Instance.m_PlayerEntity.m_itemStorage.CreateAndAddByItemId(taoLuWeaponItemId, 1, mbPopMsgBox: false);
				WorldManager.Instance.m_PlayerEntity.m_itemStorage.EquipItem(item2, bOn: true, (int)ItemStorage.GetEquipSlotByPart(item2.GetEquip().partTypeId, (int)item2.GetEquip().subTypeId), mbRemove: false, 0L);
			}
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("OnConfirm--1-4");
			}
			LearnQingGong();
		}
		if (Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("OnConfirm--2");
		}
		PlayerController.Instance?.SetInSightCombat(set: false);
		WorldManager.Instance.m_PlayerEntity.m_LastGetXiuWeiTime = PlayerQuest.mainQuestTimeSecond;
		WorldManager.Instance.m_PlayerEntity.m_AttriManager.ResetFieldFull();
		WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetActiveItem();
		WorldManager.Instance.m_PlayerEntity.m_TotalGetXiuWei = 0;
		if (currentSelectShenFenId == 1)
		{
			AutomatScriptManager.Instance.ExeScript((uint)Tools.INIT_SRIPT, null, AutomatScript.ScriptType.ST_TRIGGER);
		}
		Singleton<SectSystem>.Instance.ModifySectMember(0, WorldManager.Instance.m_PlayerEntity, showMsg: false);
		RelationShipManager.Instance.InitNpcDefalutHaoGanToPlayer();
		Singleton<SectSystem>.Instance.AddSectMemberToSectSystemWhenFirstGame();
		Singleton<NpcBubbleChatRegulator>.Instance.ClearBubble();
		AppGame.Instance.m_bNewGameLoad = false;
		PlayerController.Instance.SetCameraFollow();
		if (Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("OnConfirm--3");
		}
		(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_MAINVIEW, "MainView") as MainView).ShowMainView();
		MonoSingleton<PlayerStatusUI>.Instance?.RefreshWeaponIcon();
		if (Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("OnConfirm--4");
		}
		WorldManager.Instance.SetCurMapInfo(1);
		LoginViewNew.HideNewGameVirtualCamera();
		MainView.instance.hideLeftItemTip = false;
	}

	private static void AddLianZhao(TAOLU_TYPE taoluType, int weizhi, int nodeId)
	{
		LianZhao_node infoById = LianZhao_node.GetInfoById(nodeId);
		if (infoById != null)
		{
			WorldManager.Instance.m_PlayerEntity.m_LianZhaoGraphMgr.UpGradeNode(infoById.groupId, bCheck: false, bForceUpdate: true, bCost: false);
			WorldManager.Instance.m_PlayerEntity.m_LianZhaoGraphMgr.EquipLianZhao(taoluType, weizhi, nodeId);
		}
	}

	private static void LearnQingGong()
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

	private static int GetTaoLuWeaponItemId(ItemEquip.EQUIP_SUBTYPE selectWeapon)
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
		CommonTipView.Instance.m_MusicToggle.SetActivate(active: false);
		m_TianFuPanel.SetActivate(active: true);
		m_TempInsViewNewNewTianFuItems.Clear();
		if (m_SelectedInsViewNewNewTianFuItems.Count() > 0)
		{
			for (int i = 0; i < m_SelectedInsViewNewNewTianFuItems.Count; i++)
			{
				m_TempInsViewNewNewTianFuItems.Add(m_SelectedInsViewNewNewTianFuItems[i]);
			}
		}
		OnTianFuItemClick(null);
		RefreshTianFuSelectPanel();
	}

	private void OnBtnTalentSelectClick()
	{
		int num = 0;
		foreach (InsViewNewNewTianFuItem tempInsViewNewNewTianFuItem in m_TempInsViewNewNewTianFuItems)
		{
			if (tempInsViewNewNewTianFuItem != null && tempInsViewNewNewTianFuItem.data != null)
			{
				num += tempInsViewNewNewTianFuItem.data.costDianShu;
			}
		}
		if (num > m_CanUseTianFuPoint)
		{
			MessageBox.Instance.Show(LocalString.exitselecttalent, delegate
			{
				CloseTianFuSelecePanel();
			});
			return;
		}
		m_SelectedInsViewNewNewTianFuItems.Clear();
		for (int num2 = 0; num2 < m_TempInsViewNewNewTianFuItems.Count(); num2++)
		{
			m_SelectedInsViewNewNewTianFuItems.Add(m_TempInsViewNewNewTianFuItems[num2]);
		}
		RefreshTalentUI();
		RefreshAttriUI();
		CloseTianFuSelecePanel();
	}

	private void CloseTianFuSelecePanel()
	{
		m_TianFuPanel.SetActivate(active: false);
		if (m_CurSelectesInsViewNewNewTianFuItem != null)
		{
			m_CurSelectesInsViewNewNewTianFuItem.m_Select.SetActivate(active: false);
		}
		m_CurSelectesInsViewNewNewTianFuItem = null;
		m_tianfudestip.anchoredPosition = m_tianfudestipOriginPos;
		RefreshTalentUI();
	}

	private void OnBtnClearTempTalentClick()
	{
		m_TempInsViewNewNewTianFuItems.Clear();
		RefreshTianFuSelectPanel();
	}

	private void RefreshTianFuSelectPanel()
	{
		List<Talentprotype> byGroupId = Talentprotype.GetByGroupId(currentSelectShenFenId);
		byGroupId.Sort(delegate(Talentprotype a, Talentprotype b)
		{
			if (a == null || b == null)
			{
				return -1;
			}
			int num2 = a.quality.CompareTo(b.quality);
			if (num2 != 0)
			{
				return -num2;
			}
			num2 = a.costDianShu.CompareTo(b.costDianShu);
			return (num2 != 0) ? (-num2) : (-a.id.CompareTo(b.id));
		});
		List<UIItemData> list = new List<UIItemData>();
		foreach (Talentprotype item in byGroupId)
		{
			list.Add(new TalentData
			{
				talentprotype = item
			});
		}
		talentGrid.DataProvider = list;
		List<TalentData> list2 = m_TempInsViewNewNewTianFuItems.Select((InsViewNewNewTianFuItem item) => item.talentData).ToList();
		List<UIItemData> list3 = new List<UIItemData>();
		foreach (TalentData item2 in list2)
		{
			list3.Add(item2);
		}
		selectedGrid.DataProvider = list3;
		int num = 0;
		foreach (InsViewNewNewTianFuItem tempInsViewNewNewTianFuItem in m_TempInsViewNewNewTianFuItems)
		{
			if (tempInsViewNewNewTianFuItem != null && tempInsViewNewNewTianFuItem.data != null)
			{
				num += tempInsViewNewNewTianFuItem.data.costDianShu;
			}
		}
		string arg = ((num > m_CanUseTianFuPoint) ? "#C54646" : "#D3B884");
		m_Panel_tianfudianshutext.GetComponent<TextMeshProUGUI>().SetLocalText($"<color={arg}>{num}</color>/{m_CanUseTianFuPoint}");
	}

	public void ShowOrHideAttritip(bool show, AttriType attriType)
	{
		string text = LocalStringArray.AttriTipDic[attriType];
		TextMeshProUGUI textMeshProUGUI = m_attritips.FindChildCustom<TextMeshProUGUI>("des");
		textMeshProUGUI.SetLocalText(text);
		textMeshProUGUI.ForceMeshUpdate();
		m_attritips.SetActivate(active: false);
	}

	public bool IsSelectedTianFuItem(InsViewNewNewTianFuItem item)
	{
		return m_TempInsViewNewNewTianFuItems.Contains(item);
	}

	public void OnClickClose()
	{
		if (MainUILayer.Instance.IsTopmostFormType(FormType.FaceSetView))
		{
			MainUILayer.Instance.PopForm();
		}
		if (MainUILayer.Instance.IsTopmostFormType(FormType.FORM_INHERIT))
		{
			MainUILayer.Instance.PopForm();
		}
		if (MainUILayer.Instance.IsTopmostFormType(FormType.FORM_TYPE_NANDUVIEW))
		{
			MainUILayer.Instance.PopForm();
		}
		if (!SafeClose())
		{
			Close();
		}
	}

	private int GetTalentFromAchieve()
	{
		int num = 0;
		List<long> list = AppGame.Instance.m_AchievementList.Distinct().ToList();
		foreach (KeyValuePair<long, AchievementTrigger> mTemplate in AchievementTrigger.mTemplateList)
		{
			if (list.Contains(mTemplate.Value.id))
			{
				num += mTemplate.Value.addTalent;
			}
		}
		return num;
	}

	public void TriggerCreateRoleEvent()
	{
		Debug.Log("触发创建角色事件");
		OnCreateRoleEvent?.Invoke();
	}

	public void OnGameModeSelect()
	{
		foreach (Button shengFenBtn in m_ShengFenBtns)
		{
			shengFenBtn.SetActivate(!AppGame.Instance.IsDangMoJiangHu);
		}
		foreach (Button item in m_ShenFenBtn_DM)
		{
			item.SetActivate(AppGame.Instance.IsDangMoJiangHu);
		}
	}
}
