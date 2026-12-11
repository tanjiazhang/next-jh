using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LianZhaoPartView : SelectablePanelHolder
{
	public RectTransform m_Mask;

	public RectTransform m_BgWanZhong;

	public RectTransform m_CenterPanel;

	public RectTransform m_CenterNodePrefab;

	public List<LianZhaoDownNode> m_LianZhaoDownNodes;

	public List<Sprite> m_CenterBgSprites;

	public List<Sprite> m_BgZiSprites;

	public List<Sprite> m_BgSprites;

	public List<Sprite> m_BgActiveSprites;

	public List<Sprite> m_DiNShiSprites;

	public List<Sprite> m_QieHuanBtnSprites;

	public List<Sprite> m_QieTaoLuBtnSprites;

	public Image m_BgZi;

	public Image m_CenterBg;

	public TextMeshProUGUI m_SpellName;

	public Image m_DiNShi;

	public TextMeshProUGUI m_SpellAttri1;

	public TextMeshProUGUI m_SpellDes;

	public RectTransform m_ZhaoShiShuXingGrid;

	public RectTransform m_ZhaoShiShuXingPrefab;

	public RectTransform m_CiTiaoGrid;

	public RectTransform m_CiTiaoGridPrefab;

	public RectTransform m_ZhaoShiXiuLianGrid;

	public RectTransform m_ZhaoShiXiuLianPrefab;

	public Button m_XiuLianBtn;

	public RectTransform m_Buttons;

	public Button m_JianBtn;

	public Button m_DaoBtn;

	public Button m_QiangBtn;

	public Button m_QuanBtn;

	public Button anQiBtn;

	public Button m_QieHuanBtn;

	public Image m_CurrentTaoLuImg;

	public RectTransform m_QieTaoLuBtn;

	public RectTransform defaultChangeTaoLuToggleGroup;

	private Toggle[] _defaultChangeTaoLuToggles;

	public TextMeshProUGUI clickChangeTip;

	public Image m_LeftXian;

	public Image m_RightXian;

	public List<Button> m_TaoLu1Btns;

	public List<Button> m_TaoLu2Btns;

	public RectTransform erTaoLuPanel;

	public RectTransform sanTaoLuPanel;

	public RectTransform sanTaoLuBtnPanel;

	public Sprite[] sanTaoLuXianLuSprites;

	private Image _selectedImage;

	private Toggle[] _taoLuBtns;

	private TextMeshProUGUI[] _erTaoLuBtnNames;

	private TextMeshProUGUI[] _sanTaoLuBtnNames;

	private Image _xianLuImage;

	private Button[] _taoLuDianBtns;

	private Vector3[] _sanTaoLuBtnPos = new Vector3[3]
	{
		new Vector3(-142f, 0f, 0f),
		Vector3.zero,
		new Vector3(142f, 0f, 0f)
	};

	private Color _selectedNameColor = new Color(0.078f, 0.078f, 0.078f);

	private Color _unSelectedNameColor = new Color(0.658f, 0.658f, 0.658f);

	public TextMeshProUGUI m_XiuWeiText;

	public TextMeshProUGUI m_GanWuText;

	public TextMeshProUGUI m_NeedGanWuText;

	public TextMeshProUGUI m_KanWuMiaoShuText;

	public Image m_TiaoJianBuZhu;

	private List<RectTransform> m_CreatedGridPrefabs = new List<RectTransform>();

	private List<LianZhaoCenterNode> m_CreatedCenterNodes = new List<LianZhaoCenterNode>();

	private List<LianZhaoCenterNode> m_CenterNodesPool = new List<LianZhaoCenterNode>();

	private TAOLU_TYPE m_CurrentTaoLuType;

	private object m_Selected;

	private LianZhaoNodeInfo m_SelectedLianZhaoNodeInfo;

	public JingMaiYinDaoView m_YinDao;

	private Button[] buttons;

	public bool yindao;

	public RectTransform defaultTaoLuSelectedImage;

	public RectTransform sanTaoLuSelectedImage;

	[Header("移动端")]
	public TMP_Dropdown taoluDropdown;

	public ScrollRect rightPanel;

	public ScrollRect detail;

	public RectTransform arrow;

	public RectTransform erTaoLuBtnPanel;

	private Image selectImage2;

	public List<RectTransform> xianlu_san;

	public List<Sprite> lines;

	private List<Toggle> taoluBtns2 = new List<Toggle>();

	private List<TextMeshProUGUI> erTaoLuBtnNames = new List<TextMeshProUGUI>();

	private new void OnEnable()
	{
		base.OnEnable();
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.WanZong);
	}

	private new void OnDisable()
	{
		base.OnDisable();
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.WanZong);
	}

	private new void Awake()
	{
		base.Awake();
		m_CenterNodePrefab.SetActivate(active: false);
		m_ZhaoShiShuXingPrefab.SetActivate(active: false);
		m_CiTiaoGridPrefab.SetActivate(active: false);
		m_ZhaoShiXiuLianPrefab.SetActivate(active: false);
		m_XiuLianBtn.onClick.RemoveAllListeners();
		m_XiuLianBtn.onClick.AddListener(OnXiuLianClick);
		buttons = new Button[5];
		buttons[0] = m_JianBtn;
		buttons[1] = m_DaoBtn;
		buttons[2] = m_QiangBtn;
		buttons[3] = m_QuanBtn;
		buttons[4] = anQiBtn;
		for (int i = 0; i < buttons.Length; i++)
		{
			int localInt = i;
			buttons[i].GetOrAddComponent<PointerInOutComponnet>().On_MouseIn = delegate
			{
				TAOLU_TYPE tAOLU_TYPE = (TAOLU_TYPE)localInt;
				if (localInt == 4)
				{
					tAOLU_TYPE = TAOLU_TYPE.TAOLU_ANQI;
				}
				m_JianBtn.GetComponent<Image>().sprite = ((tAOLU_TYPE == TAOLU_TYPE.TAOLU_JIAN) ? m_BgActiveSprites[0] : m_BgSprites[0]);
				m_DaoBtn.GetComponent<Image>().sprite = ((tAOLU_TYPE == TAOLU_TYPE.TAOLU_DAO) ? m_BgActiveSprites[1] : m_BgSprites[1]);
				m_QiangBtn.GetComponent<Image>().sprite = ((tAOLU_TYPE == TAOLU_TYPE.TAOLU_QIANG) ? m_BgActiveSprites[2] : m_BgSprites[2]);
				m_QuanBtn.GetComponent<Image>().sprite = ((tAOLU_TYPE == TAOLU_TYPE.TAOLU_QUAN) ? m_BgActiveSprites[3] : m_BgSprites[3]);
				anQiBtn.GetComponent<Image>().sprite = ((tAOLU_TYPE == TAOLU_TYPE.TAOLU_ANQI) ? m_BgActiveSprites[5] : m_BgSprites[5]);
			};
		}
		m_JianBtn.onClick.AddListener(delegate
		{
			OnJianDaoQiangQuanBtnClick(TAOLU_TYPE.TAOLU_JIAN);
		});
		m_DaoBtn.onClick.AddListener(delegate
		{
			OnJianDaoQiangQuanBtnClick(TAOLU_TYPE.TAOLU_DAO);
		});
		m_QiangBtn.onClick.AddListener(delegate
		{
			OnJianDaoQiangQuanBtnClick(TAOLU_TYPE.TAOLU_QIANG);
		});
		m_QuanBtn.onClick.AddListener(delegate
		{
			OnJianDaoQiangQuanBtnClick(TAOLU_TYPE.TAOLU_QUAN);
		});
		anQiBtn.onClick.AddListener(delegate
		{
			OnJianDaoQiangQuanBtnClick(TAOLU_TYPE.TAOLU_ANQI);
		});
		m_QieHuanBtn.onClick.AddListener(delegate
		{
			Color color = m_CurrentTaoLuImg.color;
			color.a = ((!m_Buttons.gameObject.activeSelf) ? 0.55f : 1f);
			m_CurrentTaoLuImg.color = color;
			clickChangeTip.gameObject.SetActive(m_Buttons.gameObject.activeSelf);
			Refresh();
			DoTweenButtons(!m_Buttons.gameObject.activeSelf);
		});
		_defaultChangeTaoLuToggles = defaultChangeTaoLuToggleGroup.GetComponentsInChildren<Toggle>();
		Toggle[] defaultChangeTaoLuToggles = _defaultChangeTaoLuToggles;
		for (int num = 0; num < defaultChangeTaoLuToggles.Length; num++)
		{
			defaultChangeTaoLuToggles[num].onValueChanged.AddListener(delegate(bool isOn)
			{
				if (isOn)
				{
					ChangeTaoLuZu();
				}
			});
		}
		FindErTaoLuUIElements();
		FindSanTaoLuUIElements();
		InitBtn();
		SetDropdownEvent();
	}

	private void InitBtn()
	{
		foreach (Button taoLu1Btn in m_TaoLu1Btns)
		{
			Button btn = taoLu1Btn;
			taoLu1Btn.GetOrAddComponent<PointerInOutComponnet>().On_MouseIn = delegate
			{
				if (WorldManager.Instance.IsShouBingKeyboard)
				{
					btn.onClick.Invoke();
				}
			};
		}
		foreach (Button taoLu2Btn in m_TaoLu2Btns)
		{
			Button btn2 = taoLu2Btn;
			taoLu2Btn.GetOrAddComponent<PointerInOutComponnet>().On_MouseIn = delegate
			{
				if (WorldManager.Instance.IsShouBingKeyboard)
				{
					btn2.onClick.Invoke();
				}
			};
		}
		Button[] taoLuDianBtns = _taoLuDianBtns;
		foreach (Button button in taoLuDianBtns)
		{
			Button btn3 = button;
			button.GetOrAddComponent<PointerInOutComponnet>().On_MouseIn = delegate
			{
				if (WorldManager.Instance.IsShouBingKeyboard)
				{
					btn3.onClick.Invoke();
				}
			};
		}
	}

	private void FindErTaoLuUIElements()
	{
		_erTaoLuBtnNames = new TextMeshProUGUI[2];
		_erTaoLuBtnNames[0] = Tools.FindComponentByPath<TextMeshProUGUI>(m_QieTaoLuBtn, "TaoLuYi/TaoLuName");
		_erTaoLuBtnNames[1] = Tools.FindComponentByPath<TextMeshProUGUI>(m_QieTaoLuBtn, "TaoLuEr/TaoLuName");
	}

	private void FindSanTaoLuUIElements()
	{
		_selectedImage = Tools.FindComponentByPath<Image>(sanTaoLuBtnPanel, "SelectedImage");
		_taoLuBtns = new Toggle[3];
		_taoLuBtns[0] = Tools.FindComponentByPath<Toggle>(sanTaoLuBtnPanel, "TaoLuYi");
		_taoLuBtns[1] = Tools.FindComponentByPath<Toggle>(sanTaoLuBtnPanel, "TaoLuEr");
		_taoLuBtns[2] = Tools.FindComponentByPath<Toggle>(sanTaoLuBtnPanel, "TaoLuSan");
		_sanTaoLuBtnNames = new TextMeshProUGUI[3];
		_sanTaoLuBtnNames[0] = Tools.FindComponentByPath<TextMeshProUGUI>(sanTaoLuBtnPanel, "TaoLuYi/TaoLuName");
		_sanTaoLuBtnNames[1] = Tools.FindComponentByPath<TextMeshProUGUI>(sanTaoLuBtnPanel, "TaoLuEr/TaoLuName");
		_sanTaoLuBtnNames[2] = Tools.FindComponentByPath<TextMeshProUGUI>(sanTaoLuBtnPanel, "TaoLuSan/TaoLuName");
		_xianLuImage = Tools.FindComponentByPath<Image>(sanTaoLuPanel, "XianLu");
		_taoLuDianBtns = new Button[5];
		_taoLuDianBtns[0] = Tools.FindComponentByPath<Button>(sanTaoLuPanel, "1");
		_taoLuDianBtns[1] = Tools.FindComponentByPath<Button>(sanTaoLuPanel, "2");
		_taoLuDianBtns[2] = Tools.FindComponentByPath<Button>(sanTaoLuPanel, "3");
		_taoLuDianBtns[3] = Tools.FindComponentByPath<Button>(sanTaoLuPanel, "4");
		_taoLuDianBtns[4] = Tools.FindComponentByPath<Button>(sanTaoLuPanel, "5");
		for (int i = 0; i < _taoLuBtns.Length; i++)
		{
			int index = i;
			_taoLuBtns[i].onValueChanged.AddListener(delegate
			{
				ChangeTaoLuZu(index);
			});
		}
	}

	public bool ProcessEscKey()
	{
		if (m_Buttons.gameObject.activeSelf)
		{
			m_Buttons.SetActivate(active: false);
			return true;
		}
		return false;
	}

	private void DoTweenButtons(bool bActive)
	{
		if (bActive)
		{
			m_Buttons.SetActivate(active: true);
			m_Buttons.localScale = new Vector3(0.01f, 0.01f, 1f);
			Sequence sequence = DOTween.Sequence();
			sequence.Append(m_Buttons.DOScale(Vector3.one, 0.2f));
			sequence.SetEase(Ease.InQuint);
			sequence.SetUpdate(isIndependentUpdate: true);
			sequence.Play();
			return;
		}
		m_Buttons.localScale = Vector3.one;
		Sequence sequence2 = DOTween.Sequence();
		sequence2.Append(m_Buttons.DOScale(new Vector3(0.01f, 0.01f, 1f), 0.2f));
		sequence2.SetEase(Ease.InQuint);
		sequence2.OnComplete(delegate
		{
			m_Buttons.SetActivate(active: false);
		});
		sequence2.SetUpdate(isIndependentUpdate: true);
		sequence2.Play();
	}

	public void OpenYinDao()
	{
		if (!WorldManager.Instance.m_PlayerEntity.m_Yindao.Contains(12))
		{
			yindao = true;
			m_YinDao.OnInit();
			m_YinDao.btnList[0].onClick.AddListener(delegate
			{
				m_YinDao.OnNext(1);
				m_YinDao.AddUICanvas(m_XiuLianBtn.gameObject);
			});
			m_YinDao.btnList[1].onClick.AddListener(delegate
			{
				rightPanel.SetActivate(active: false);
				m_YinDao.OnNext(3);
			});
			m_YinDao.btnList[2].onClick.AddListener(delegate
			{
				m_YinDao.OnNext(4);
			});
			OnOpen();
		}
	}

	public void CloseYinDao()
	{
		yindao = false;
		LearnViewNew.Instance.m_DisableEscClose = false;
		AppGame.Instance.WaitFrameDo(10, delegate
		{
			LearnViewNew.Instance.OnClickClose();
		});
	}

	private void OnJianDaoQiangQuanBtnClick(TAOLU_TYPE taoluType)
	{
		Color color = m_CurrentTaoLuImg.color;
		color.a = ((!m_Buttons.gameObject.activeSelf) ? 0.55f : 1f);
		m_CurrentTaoLuImg.color = color;
		clickChangeTip.gameObject.SetActive(value: true);
		m_Buttons.SetActivate(active: false);
		m_CurrentTaoLuType = taoluType;
		m_SelectedLianZhaoNodeInfo = null;
		SwitchTaoLuTypeUI(taoluType);
		Refresh();
		OnZhuangBeiTaoLuClick();
	}

	private void SwitchTaoLuTypeUI(TAOLU_TYPE taoLuType)
	{
		if (taoLuType == TAOLU_TYPE.TAOLU_ANQI)
		{
			m_QieTaoLuBtn.gameObject.SetActive(value: false);
			defaultChangeTaoLuToggleGroup.gameObject.SetActive(value: false);
			erTaoLuPanel.gameObject.SetActive(value: false);
			sanTaoLuBtnPanel.gameObject.SetActive(value: true);
			sanTaoLuPanel.gameObject.SetActive(value: true);
			erTaoLuBtnPanel.SetActivate(active: false);
			m_SelectablePanel.ReCalcSelectables();
			m_SelectablePanel.CurrentSelection(null);
			m_SelectablePanel.FirstSelectable = _taoLuDianBtns[0];
			m_SelectablePanel.OnFocus();
		}
		else
		{
			sanTaoLuBtnPanel.gameObject.SetActive(value: false);
			sanTaoLuPanel.gameObject.SetActive(value: false);
			erTaoLuBtnPanel.SetActivate(active: true);
			m_QieTaoLuBtn.gameObject.SetActive(!AppGame.Instance.m_MobileTest);
			defaultChangeTaoLuToggleGroup.gameObject.SetActive(value: true);
			erTaoLuPanel.gameObject.SetActive(value: true);
			m_SelectablePanel.ReCalcSelectables();
			m_SelectablePanel.CurrentSelection(null);
			m_SelectablePanel.FirstSelectable = m_TaoLu1Btns[0];
			m_SelectablePanel.OnFocus();
		}
	}

	private void OnToggleValueChange(bool isOn)
	{
		if (isOn)
		{
			AudioController.PlayBtn("system_wuxueqie", mbOverlap: true);
		}
	}

	private void OnZhuangBeiTaoLuClick()
	{
		if (WorldManager.Instance.m_PlayerEntity.m_SpellManager.curTaoluType != m_CurrentTaoLuType)
		{
			AudioController.PlayBtn("system_wuxuetaolu");
			WorldManager.Instance.m_PlayerEntity.m_SpellManager.ChangeSpellTaoLu(m_CurrentTaoLuType);
			Refresh();
		}
	}

	public void OnOpen()
	{
		m_BgWanZhong.SetActivate(active: true);
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.WanZong);
		base.gameObject.SetActivate(active: true);
		AudioController.PlayBtn("system_wuxuekai");
		m_Buttons.SetActivate(active: false);
		m_CurrentTaoLuType = WorldManager.Instance.m_PlayerEntity.m_SpellManager.curTaoluType;
		WorldManager.Instance.m_PlayerEntity.m_LianZhaoGraphMgr.CheckAndInitCurTaoLuZu();
		SwitchTaoLuTypeUI(m_CurrentTaoLuType);
		Refresh();
		RefreshDropdown();
	}

	public void OnClose()
	{
		base.gameObject.SetActivate(active: false);
		m_BgWanZhong.SetActivate(active: false);
		Object.Destroy(base.gameObject);
	}

	private void Refresh()
	{
		if ((int)m_CurrentTaoLuType < m_CenterBgSprites.Count)
		{
			m_CenterBg.sprite = m_CenterBgSprites[(int)m_CurrentTaoLuType];
			m_CenterBg.SetNativeSize();
			m_BgZi.sprite = m_BgZiSprites[(int)m_CurrentTaoLuType];
			m_BgZi.SetNativeSize();
		}
		m_CurrentTaoLuImg.sprite = m_BgSprites[(int)m_CurrentTaoLuType];
		LearnViewNew.Instance.RefreshResourceNum(AttriType.GanWu);
		m_XiuWeiText.SetLocalText(LocalString.xiuwei2 + WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.XiuWei));
		m_GanWuText.SetLocalText(LocalString.ganwu + WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.GanWu));
		RefreshXianLu(m_CurrentTaoLuType);
		RefreshTaoLuBtns(m_CurrentTaoLuType);
	}

	private void RefreshXianLu(TAOLU_TYPE taoLuType)
	{
		LianZhaoGraphMgr lianZhaoGraphMgr = WorldManager.Instance.m_PlayerEntity.m_LianZhaoGraphMgr;
		int currentTaoLuType = (int)m_CurrentTaoLuType;
		List<LianZhaoNodeInfo> value = null;
		if (!LianZhao_graph.allNodeInfoDic.TryGetValue(currentTaoLuType, out value))
		{
			return;
		}
		List<int> equipLianZhao = lianZhaoGraphMgr.GetEquipLianZhao(m_CurrentTaoLuType);
		if (taoLuType == TAOLU_TYPE.TAOLU_ANQI)
		{
			RefreshSanTaoLuXianLu(taoLuType, value, equipLianZhao);
		}
		else
		{
			RefreshDefaultTypeXianLu(taoLuType, value, equipLianZhao);
		}
		if (m_SelectedLianZhaoNodeInfo == null)
		{
			if (value.Count > 0)
			{
				if (taoLuType == TAOLU_TYPE.TAOLU_ANQI)
				{
					sanTaoLuSelectedImage.transform.localPosition = _taoLuDianBtns[0].transform.localPosition;
				}
				else
				{
					defaultTaoLuSelectedImage.transform.localPosition = m_TaoLu1Btns[0].transform.localPosition;
				}
				m_SelectedLianZhaoNodeInfo = value.First();
				RefreshSelected();
			}
		}
		else
		{
			RefreshSelected();
		}
	}

	private void RefreshDefaultTypeXianLu(TAOLU_TYPE taoLuType, List<LianZhaoNodeInfo> lianZhaoNodeInfos, List<int> equipedNodeIdI)
	{
		LianZhaoGraphMgr lianZhaoGraphMgr = WorldManager.Instance.m_PlayerEntity.m_LianZhaoGraphMgr;
		foreach (LianZhaoNodeInfo lianZhaoNodeInfo in lianZhaoNodeInfos)
		{
			lianZhaoNodeInfo.nodeId = lianZhaoGraphMgr.GetOriginNodeId(lianZhaoNodeInfo.nodeGroupId);
			lianZhaoNodeInfo.isActive = lianZhaoGraphMgr.IsNodeActive(lianZhaoNodeInfo.nodeId);
			LianZhao_node infoById = LianZhao_node.GetInfoById(lianZhaoNodeInfo.nodeId);
			int num = lianZhaoNodeInfo.nodeId % 10 - 1;
			Button btn = null;
			switch (num)
			{
			case 5:
				btn = m_TaoLu2Btns[3];
				break;
			case 6:
				btn = m_TaoLu2Btns[4];
				break;
			default:
				btn = m_TaoLu1Btns[num];
				break;
			}
			btn.onClick.RemoveAllListeners();
			btn.onClick.AddListener(delegate
			{
				AudioController.PlayBtn("system_tongyongdj");
				defaultTaoLuSelectedImage.transform.localPosition = btn.transform.localPosition;
				m_SelectedLianZhaoNodeInfo = lianZhaoNodeInfo;
				RefreshSelected();
			});
			Image image = btn.transform.FindChildCustom<Image>("icon");
			image.sprite = Tools.GetIconSprite(IconType.IT_SPELL, infoById.icon);
			if (lianZhaoNodeInfo.isActive)
			{
				ExUtils.SetUIGray(image.gameObject, isGrey: false);
				if (equipedNodeIdI.Contains(lianZhaoNodeInfo.nodeId))
				{
					image.color = Color.white;
				}
				else
				{
					image.color = Color.gray;
				}
			}
			else
			{
				ExUtils.SetUIGray(image.gameObject);
			}
		}
		int taoLuIndex = WorldManager.Instance.m_PlayerEntity.m_SpellManager.m_CurTaoLuZu[(int)taoLuType];
		RefreshXianLuImage(taoLuType, taoLuIndex);
	}

	private void RefreshSanTaoLuXianLu(TAOLU_TYPE taoLuType, List<LianZhaoNodeInfo> lianZhaoNodeInfos, List<int> equipedNodeIdI)
	{
		LianZhaoGraphMgr lianZhaoGraphMgr = WorldManager.Instance.m_PlayerEntity.m_LianZhaoGraphMgr;
		foreach (LianZhaoNodeInfo lianZhaoNodeInfo in lianZhaoNodeInfos)
		{
			lianZhaoNodeInfo.nodeId = lianZhaoGraphMgr.GetOriginNodeId(lianZhaoNodeInfo.nodeGroupId);
			lianZhaoNodeInfo.isActive = lianZhaoGraphMgr.IsNodeActive(lianZhaoNodeInfo.nodeId);
			LianZhao_node infoById = LianZhao_node.GetInfoById(lianZhaoNodeInfo.nodeId);
			int num = lianZhaoNodeInfo.nodeId % 10 - 1;
			Button btn = _taoLuDianBtns[num];
			if (!(btn != null))
			{
				continue;
			}
			btn.onClick.RemoveAllListeners();
			btn.onClick.AddListener(delegate
			{
				AudioController.PlayBtn("system_tongyongdj");
				sanTaoLuSelectedImage.transform.localPosition = btn.transform.localPosition;
				m_SelectedLianZhaoNodeInfo = lianZhaoNodeInfo;
				RefreshSelected();
			});
			Image image = Tools.FindComponentByPath<Image>(btn.transform, "icon");
			if (!(image != null))
			{
				continue;
			}
			image.sprite = Tools.GetIconSprite(IconType.IT_SPELL, infoById.icon);
			if (lianZhaoNodeInfo.isActive)
			{
				ExUtils.SetUIGray(image.gameObject, isGrey: false);
				if (equipedNodeIdI.Contains(lianZhaoNodeInfo.nodeId))
				{
					image.color = Color.white;
				}
				else
				{
					image.color = Color.gray;
				}
			}
			else
			{
				ExUtils.SetUIGray(image.gameObject);
			}
		}
		if (_xianLuImage != null && WorldManager.Instance.m_PlayerEntity.m_SpellManager.m_CurTaoLuZu.ContainsKey((int)taoLuType))
		{
			int taoLuIndex = WorldManager.Instance.m_PlayerEntity.m_SpellManager.m_CurTaoLuZu[(int)taoLuType];
			RefreshXianLuImage(taoLuType, taoLuIndex);
		}
	}

	private void RefreshXianLuImage(TAOLU_TYPE taoLuType, int taoLuIndex)
	{
		if (taoLuType == TAOLU_TYPE.TAOLU_ANQI)
		{
			if (AppGame.Instance.m_MobileTest)
			{
				for (int i = 0; i < xianlu_san.Count; i++)
				{
					if (i == taoLuIndex)
					{
						Image[] componentsInChildren = xianlu_san[taoLuIndex].GetComponentsInChildren<Image>();
						for (int j = 0; j < componentsInChildren.Length; j++)
						{
							componentsInChildren[j].sprite = lines[0];
						}
					}
					else
					{
						Image[] componentsInChildren = xianlu_san[i].GetComponentsInChildren<Image>();
						for (int j = 0; j < componentsInChildren.Length; j++)
						{
							componentsInChildren[j].sprite = lines[1];
						}
					}
				}
				xianlu_san[taoLuIndex].SetSiblingIndex(2);
			}
			else if (taoLuIndex < sanTaoLuXianLuSprites.Length)
			{
				_xianLuImage.sprite = sanTaoLuXianLuSprites[taoLuIndex];
			}
		}
		else if (AppGame.Instance.m_MobileTest)
		{
			Image[] componentsInChildren2 = m_LeftXian.GetComponentsInChildren<Image>();
			for (int k = 0; k < componentsInChildren2.Length; k++)
			{
				componentsInChildren2[k].sprite = lines[(taoLuIndex != 0) ? 1 : 0];
			}
			componentsInChildren2 = m_RightXian.GetComponentsInChildren<Image>();
			for (int l = 0; l < componentsInChildren2.Length; l++)
			{
				componentsInChildren2[l].sprite = lines[(taoLuIndex != 1) ? 1 : 0];
			}
			if (taoLuIndex == 0)
			{
				m_LeftXian.transform.SetSiblingIndex(1);
			}
			else
			{
				m_RightXian.transform.SetSiblingIndex(1);
			}
		}
		else
		{
			m_LeftXian.SetActivate(taoLuIndex == 0);
			m_RightXian.SetActivate(taoLuIndex == 1);
		}
	}

	private void RefreshTaoLuBtns(TAOLU_TYPE taoLuType)
	{
		if (taoLuType == TAOLU_TYPE.TAOLU_ANQI)
		{
			RefreshSanTaoLuBtns(taoLuType);
		}
		else
		{
			RefreshDefaultBtns(taoLuType);
		}
	}

	private void RefreshTaoLuBtns(TAOLU_TYPE taoLuType, int taoLuIndex)
	{
		if (taoLuType == TAOLU_TYPE.TAOLU_ANQI)
		{
			RefreshSanTaoLuBtns(taoLuIndex);
		}
		else
		{
			RefreshDefaultBtns(taoLuIndex);
		}
	}

	private void RefreshDefaultBtns(TAOLU_TYPE taoLuType)
	{
		if (WorldManager.Instance.m_PlayerEntity.m_SpellManager.m_CurTaoLuZu.ContainsKey((int)taoLuType))
		{
			int num = WorldManager.Instance.m_PlayerEntity.m_SpellManager.m_CurTaoLuZu[(int)taoLuType];
			m_QieTaoLuBtn.GetComponent<Image>().sprite = m_QieTaoLuBtnSprites[num];
			RefreshErTaoLuBtns(num);
		}
	}

	private void RefreshDefaultBtns(int taoLuIndex)
	{
		m_QieTaoLuBtn.GetComponent<Image>().sprite = m_QieTaoLuBtnSprites[taoLuIndex];
	}

	private void RefreshSanTaoLuBtns(TAOLU_TYPE taoLuType)
	{
		if (WorldManager.Instance.m_PlayerEntity.m_SpellManager.m_CurTaoLuZu.ContainsKey((int)taoLuType))
		{
			int taoLuIndex = WorldManager.Instance.m_PlayerEntity.m_SpellManager.m_CurTaoLuZu[(int)taoLuType];
			RefreshSanTaoLuBtns(taoLuIndex);
		}
	}

	private void RefreshSanTaoLuBtns(int taoLuIndex)
	{
		if (_selectedImage != null && taoLuIndex < _sanTaoLuBtnPos.Length)
		{
			if (!AppGame.Instance.m_MobileTest)
			{
				_selectedImage.transform.localPosition = _sanTaoLuBtnPos[taoLuIndex];
			}
			else
			{
				_selectedImage.transform.SetParent(_taoLuBtns[taoLuIndex].transform);
				_selectedImage.transform.localPosition = Vector3.zero;
				_selectedImage.transform.SetAsFirstSibling();
			}
		}
		for (int i = 0; i < _sanTaoLuBtnNames.Length; i++)
		{
			if (_sanTaoLuBtnNames[i] != null)
			{
				_sanTaoLuBtnNames[i].color = ((taoLuIndex == i) ? _selectedNameColor : _unSelectedNameColor);
			}
		}
	}

	private void RefreshErTaoLuBtns(int taoLuIndex)
	{
		if (AppGame.Instance.m_MobileTest)
		{
			selectImage2.transform.SetParent(taoluBtns2[taoLuIndex].transform);
			selectImage2.transform.localPosition = Vector3.zero;
			selectImage2.transform.SetAsFirstSibling();
		}
		for (int i = 0; i < erTaoLuBtnNames.Count; i++)
		{
			if (erTaoLuBtnNames[i] != null)
			{
				erTaoLuBtnNames[i].color = ((taoLuIndex == i) ? _selectedNameColor : _unSelectedNameColor);
			}
		}
		for (int j = 0; j < _erTaoLuBtnNames.Length; j++)
		{
			if (_erTaoLuBtnNames[j] != null)
			{
				_erTaoLuBtnNames[j].color = ((taoLuIndex == j) ? _selectedNameColor : _unSelectedNameColor);
			}
		}
	}

	private void ChangeTaoLuZu()
	{
		int currentTaoLuType = (int)m_CurrentTaoLuType;
		List<LianZhaoNodeInfo> value = null;
		if (!LianZhao_graph.allNodeInfoDic.TryGetValue(currentTaoLuType, out value))
		{
			return;
		}
		LianZhaoGraphMgr lianZhaoGraphMgr = WorldManager.Instance.m_PlayerEntity.m_LianZhaoGraphMgr;
		SpellManager spellManager = WorldManager.Instance.m_PlayerEntity.m_SpellManager;
		if (spellManager.m_CurTaoLuZu[(int)m_CurrentTaoLuType] == 0)
		{
			spellManager.m_CurTaoLuZu[(int)m_CurrentTaoLuType] = 1;
		}
		else
		{
			spellManager.m_CurTaoLuZu[(int)m_CurrentTaoLuType] = 0;
		}
		foreach (LianZhaoNodeInfo item in value)
		{
			item.nodeId = lianZhaoGraphMgr.GetOriginNodeId(item.nodeGroupId);
			item.isActive = lianZhaoGraphMgr.IsNodeActive(item.nodeId);
		}
		TAOLU_TYPE currentTaoLuType2 = m_CurrentTaoLuType;
		lianZhaoGraphMgr.EquipTaoLuZu(currentTaoLuType2);
		Refresh();
	}

	private void ChangeTaoLuZu2(int index)
	{
		int currentTaoLuType = (int)m_CurrentTaoLuType;
		List<LianZhaoNodeInfo> value = null;
		if (!LianZhao_graph.allNodeInfoDic.TryGetValue(currentTaoLuType, out value))
		{
			return;
		}
		LianZhaoGraphMgr lianZhaoGraphMgr = WorldManager.Instance.m_PlayerEntity.m_LianZhaoGraphMgr;
		WorldManager.Instance.m_PlayerEntity.m_SpellManager.m_CurTaoLuZu[(int)m_CurrentTaoLuType] = index;
		foreach (LianZhaoNodeInfo item in value)
		{
			item.nodeId = lianZhaoGraphMgr.GetOriginNodeId(item.nodeGroupId);
			item.isActive = lianZhaoGraphMgr.IsNodeActive(item.nodeId);
		}
		TAOLU_TYPE currentTaoLuType2 = m_CurrentTaoLuType;
		lianZhaoGraphMgr.EquipTaoLuZu(currentTaoLuType2);
		Refresh();
	}

	private void ChangeTaoLuZu(int zuIndex)
	{
		RefreshTaoLuBtns(m_CurrentTaoLuType, zuIndex);
		RefreshXianLuImage(m_CurrentTaoLuType, zuIndex);
		SpellManager spellManager = WorldManager.Instance.m_PlayerEntity.m_SpellManager;
		int num = spellManager.m_CurTaoLuZu[(int)m_CurrentTaoLuType];
		if (zuIndex != num)
		{
			spellManager.m_CurTaoLuZu[(int)m_CurrentTaoLuType] = zuIndex;
			WorldManager.Instance.m_PlayerEntity.m_LianZhaoGraphMgr.EquipTaoLuZu(m_CurrentTaoLuType);
			Refresh();
		}
	}

	private LianZhaoCenterNode CreateLianZhaoCenterNode()
	{
		LianZhaoCenterNode lianZhaoCenterNode = null;
		if (m_CenterNodesPool.Count > 0)
		{
			lianZhaoCenterNode = m_CenterNodesPool.First();
			m_CenterNodesPool.Remove(lianZhaoCenterNode);
		}
		if (lianZhaoCenterNode == null)
		{
			lianZhaoCenterNode = Object.Instantiate(m_CenterNodePrefab, m_CenterPanel).GetComponent<LianZhaoCenterNode>();
		}
		lianZhaoCenterNode.SetActivate(active: true);
		m_CreatedCenterNodes.Add(lianZhaoCenterNode);
		return lianZhaoCenterNode;
	}

	public void Select(object lianZhaoCenterNode)
	{
		StopChooseSelect();
		object selected = m_Selected;
		if (lianZhaoCenterNode != null)
		{
			m_Selected = lianZhaoCenterNode;
		}
		if (selected != null)
		{
			if (selected is LianZhaoCenterNode)
			{
				(selected as LianZhaoCenterNode).OnUnSelect();
			}
			if (selected is LianZhaoDownNode)
			{
				(selected as LianZhaoDownNode).OnUnSelect();
			}
		}
		if (m_Selected != null)
		{
			if (m_Selected is LianZhaoCenterNode)
			{
				(m_Selected as LianZhaoCenterNode).OnSelect();
			}
			if (m_Selected is LianZhaoDownNode)
			{
				(m_Selected as LianZhaoDownNode).OnSelect();
			}
		}
		RefreshSelected();
	}

	public void SelectLianZhaoNode(LianZhaoNodeInfo lianZhaoNodeInfo)
	{
		m_SelectedLianZhaoNodeInfo = lianZhaoNodeInfo;
		RefreshSelected();
	}

	public void RefreshSelected()
	{
		LianZhaoGraphMgr lianZhaoGraphMgr = WorldManager.Instance.m_PlayerEntity.m_LianZhaoGraphMgr;
		LianZhaoNodeInfo selectedLianZhaoNodeInfo = m_SelectedLianZhaoNodeInfo;
		if (selectedLianZhaoNodeInfo == null)
		{
			return;
		}
		foreach (RectTransform createdGridPrefab in m_CreatedGridPrefabs)
		{
			if (createdGridPrefab != null && createdGridPrefab.gameObject != null)
			{
				Object.Destroy(createdGridPrefab.gameObject);
			}
		}
		LianZhao_node infoById = LianZhao_node.GetInfoById(selectedLianZhaoNodeInfo.nodeId);
		bool flag = WorldManager.Instance.m_PlayerEntity.m_LianZhaoGraphMgr.IsNodeActive(selectedLianZhaoNodeInfo.nodeId);
		m_SpellName.SetLocalText(LianZhao_node.GetNameStr(infoById.id));
		m_DiNShi.sprite = m_DiNShiSprites[infoById.type];
		m_DiNShi.SetNativeSize();
		int num = 0;
		int num2 = 0;
		m_KanWuMiaoShuText.SetLocalText(LocalString.WU);
		SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(infoById.skillId);
		if (spellProtype != null)
		{
			long[] effectValue = spellProtype.effectValue;
			foreach (long key in effectValue)
			{
				if (SpellEffect.mTemplateList.TryGetValue(key, out var value))
				{
					if (value.effectType == 0 && value.effectSubType == 1)
					{
						num += value.neiDamage;
						num2 += value.waiDamage;
					}
					if (Tools.IsStrAvailable(Stringlang.GetStr(value.buffname)) && m_KanWuMiaoShuText.text.Equals(LocalString.WU))
					{
						m_KanWuMiaoShuText.SetLocalText(Stringlang.GetStr(value.buffname) + ":" + Stringlang.GetStr(value.buffdescription));
					}
				}
			}
		}
		string text = string.Format(LocalString.propertytitle4, num, num2, LianZhao_node.GetRangeStr(infoById.id));
		if (selectedLianZhaoNodeInfo.parentList.Count > 0)
		{
			LianZhaoNodeInfo lianZhaoNodeInfo = selectedLianZhaoNodeInfo.parentList.First();
			lianZhaoNodeInfo.nodeId = lianZhaoGraphMgr.GetOriginNodeId(lianZhaoNodeInfo.nodeGroupId);
			string nameStr = LianZhao_node.GetNameStr(lianZhaoNodeInfo.nodeId);
			if (!string.IsNullOrEmpty(nameStr))
			{
				text = text + "\r\n" + string.Format(LocalString.qianshi, nameStr);
			}
		}
		m_SpellAttri1.SetLocalText(text);
		m_SpellDes.SetLocalText(LianZhao_node.GetDescStr(infoById.id));
		foreach (NodeAttriItemData item in WorldManager.Instance.m_PlayerEntity.m_LianZhaoGraphMgr.GetAttri(infoById.id, mbXiLian: true))
		{
			RectTransform rectTransform = Object.Instantiate(m_ZhaoShiShuXingPrefab, m_ZhaoShiShuXingGrid);
			rectTransform.SetActivate(active: true);
			rectTransform.GetComponent<TextMeshProUGUI>().SetLocalText(LocalStringArray.m_AttrName[(int)item.attriType] + " +" + item.value);
			m_CreatedGridPrefabs.Add(rectTransform);
		}
		foreach (WordEntryItem item2 in WorldManager.Instance.m_PlayerEntity.m_LianZhaoGraphMgr.GetWordEntry(infoById.id))
		{
			RectTransform rectTransform2 = Object.Instantiate(m_CiTiaoGridPrefab, m_CiTiaoGrid);
			rectTransform2.SetActivate(active: true);
			TextMeshProUGUI component = rectTransform2.GetComponent<TextMeshProUGUI>();
			component.SetLocalText(Tools.GetQualityDes(item2.Quality_NOS(), item2.Name_NOS()) + " " + item2.Description_NOS());
			Vector2 sizeDelta = rectTransform2.sizeDelta;
			sizeDelta.y = component.GetPreferredValues(component.text, 535f, 0f).y + 5f;
			rectTransform2.sizeDelta = sizeDelta;
			m_CreatedGridPrefabs.Add(rectTransform2);
		}
		PlayerEntity playerEntity = WorldManager.Instance.m_PlayerEntity;
		int attriResult = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.GanWu);
		if (flag)
		{
			if (AppGame.Instance.m_MobileTest)
			{
				string arg = ((attriResult >= infoById.needXiulianGanWu) ? "#79be6e" : "#d65b5b");
				m_NeedGanWuText.SetLocalText(LocalString.ganwu + $"<color={arg}>{Tools.FormatString(attriResult)}</color>/{infoById.needXiulianGanWu}");
			}
			else
			{
				m_NeedGanWuText.SetLocalText(LocalString.ganwu + $"{infoById.needXiulianGanWu}");
			}
			bool flag2 = WorldManager.Instance.m_PlayerEntity.m_LianZhaoGraphMgr.XiuLianNew(infoById.groupId, isCheck: true);
			m_TiaoJianBuZhu.SetActivate(!flag2);
			m_XiuLianBtn.interactable = flag2;
			m_XiuLianBtn.GetComponentInChildren<TextMeshProUGUI>().SetLocalText(LocalString.livingType_9);
			if (infoById.strXiuLianCondition != null && infoById.strXiuLianCondition.Length != 0 && infoById.strXiuLianCondition[0].answerValue.Length != 0)
			{
				AnswerCondition answerCondition = infoById.strXiuLianCondition[0].answerValue[0];
				if (answerCondition.conditionType == AnswerViewNew.ExtraConditonType.ECT_NPCATTRI)
				{
					int conditionValue = answerCondition.conditionValue2;
					int conditionValue2 = answerCondition.conditionValue3;
					RectTransform rectTransform3 = Object.Instantiate(m_ZhaoShiXiuLianPrefab, m_ZhaoShiXiuLianGrid);
					rectTransform3.SetActivate(active: true);
					JingJiePartTiaoJianItem component2 = rectTransform3.GetComponent<JingJiePartTiaoJianItem>();
					int attriResult2 = playerEntity.m_AttriManager.GetAttriResult((AttriType)conditionValue);
					bool isManZu = attriResult2 >= conditionValue2;
					string title = LocalStringArray.m_AttrName[conditionValue] + "：" + conditionValue2;
					string activeDes = LocalString.own + attriResult2;
					component2.SetData(JingJiePartTiaoJianItemType.ShuXing, isManZu, title, activeDes);
					m_CreatedGridPrefabs.Add(rectTransform3);
				}
			}
		}
		else
		{
			if (AppGame.Instance.m_MobileTest)
			{
				string arg2 = ((attriResult >= infoById.needActiveGanWu) ? "#79be6e" : "#d65b5b");
				m_NeedGanWuText.SetLocalText(LocalString.ganwu + $"<color={arg2}>{attriResult}</color>/{infoById.needActiveGanWu}");
			}
			else
			{
				m_NeedGanWuText.SetLocalText(LocalString.ganwu + $"{infoById.needActiveGanWu}");
			}
			bool flag3 = WorldManager.Instance.m_PlayerEntity.m_LianZhaoGraphMgr.UpGradeNode(infoById.groupId, bCheck: true, bForceUpdate: false, bCost: false);
			m_TiaoJianBuZhu.SetActivate(!flag3);
			m_XiuLianBtn.interactable = flag3;
			m_XiuLianBtn.GetComponentInChildren<TextMeshProUGUI>().SetLocalText(LocalString.tags_xiulian);
			foreach (KeyValuePair<int, int> item3 in infoById.needActiveItemDic)
			{
				RectTransform rectTransform4 = Object.Instantiate(m_ZhaoShiXiuLianPrefab, m_ZhaoShiXiuLianGrid);
				rectTransform4.SetActivate(active: true);
				JingJiePartTiaoJianItem component3 = rectTransform4.GetComponent<JingJiePartTiaoJianItem>();
				int itemCount = playerEntity.m_itemStorage.GetItemCount(item3.Key);
				bool isManZu2 = itemCount >= item3.Value;
				string text2 = LocalString.mijuan2 + ItemPrototype.GetNameStr(item3.Key);
				text2 = ItemPrototype.GetNameStr(item3.Key);
				string activeDes2 = LocalString.own + itemCount;
				component3.SetData(JingJiePartTiaoJianItemType.MiJi, isManZu2, text2, activeDes2);
				m_CreatedGridPrefabs.Add(rectTransform4);
			}
			if (infoById.strActiveCondition != null && infoById.strActiveCondition.Length != 0 && infoById.strActiveCondition[0].answerValue.Length != 0)
			{
				AnswerCondition answerCondition2 = infoById.strActiveCondition[0].answerValue[0];
				if (answerCondition2.conditionType == AnswerViewNew.ExtraConditonType.ECT_NPCATTRI)
				{
					int conditionValue3 = answerCondition2.conditionValue2;
					int conditionValue4 = answerCondition2.conditionValue3;
					RectTransform rectTransform5 = Object.Instantiate(m_ZhaoShiXiuLianPrefab, m_ZhaoShiXiuLianGrid);
					rectTransform5.SetActivate(active: true);
					JingJiePartTiaoJianItem component4 = rectTransform5.GetComponent<JingJiePartTiaoJianItem>();
					int attriResult3 = playerEntity.m_AttriManager.GetAttriResult((AttriType)conditionValue3);
					bool isManZu3 = attriResult3 >= conditionValue4;
					string title2 = LocalStringArray.m_AttrName[conditionValue3] + "：" + conditionValue4;
					string activeDes3 = LocalString.own + attriResult3;
					component4.SetData(JingJiePartTiaoJianItemType.ShuXing, isManZu3, title2, activeDes3);
					m_CreatedGridPrefabs.Add(rectTransform5);
				}
			}
		}
		if (rightPanel != null)
		{
			rightPanel.gameObject.SetActive(value: true);
			LayoutRebuilder.ForceRebuildLayoutImmediate(rightPanel.transform as RectTransform);
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_CiTiaoGrid.transform as RectTransform);
		}
	}

	private void LateUpdate()
	{
		arrow.SetActivate(detail != null && detail.content.rect.height > detail.viewport.rect.height);
	}

	private void OnXiuLianClick()
	{
		if (yindao)
		{
			m_YinDao.OnNext(2);
		}
		LianZhaoNodeInfo lianZhaoNodeInfo = m_SelectedLianZhaoNodeInfo;
		if (m_Selected is LianZhaoCenterNode)
		{
			lianZhaoNodeInfo = (m_Selected as LianZhaoCenterNode).m_LianZhaoNodeInfo;
		}
		if (m_Selected is LianZhaoDownNode)
		{
			lianZhaoNodeInfo = (m_Selected as LianZhaoDownNode).m_LianZhaoNodeInfo;
		}
		LianZhao_node infoById = LianZhao_node.GetInfoById(lianZhaoNodeInfo.nodeId);
		if (WorldManager.Instance.m_PlayerEntity.m_LianZhaoGraphMgr.IsNodeActive(lianZhaoNodeInfo.nodeId))
		{
			WorldManager.Instance.m_PlayerEntity.m_LianZhaoGraphMgr.XiuLianNew(infoById.groupId);
		}
		else
		{
			WorldManager.Instance.m_PlayerEntity.m_LianZhaoGraphMgr.UpGradeNode(infoById.groupId, bCheck: false, bForceUpdate: false, bCost: false, showTip: true);
			TAOLU_TYPE currentTaoLuType = m_CurrentTaoLuType;
			WorldManager.Instance.m_PlayerEntity.m_LianZhaoGraphMgr.EquipTaoLuZu(currentTaoLuType);
		}
		AudioController.PlayBtn("system_tongyongdj");
		Refresh();
	}

	public void StartChooseSelect(LianZhaoDownNode lianZhaoDownNode)
	{
		StopChooseSelect();
		int num = m_LianZhaoDownNodes.IndexOf(lianZhaoDownNode);
		Select(lianZhaoDownNode);
		LianZhaoGraphMgr lianZhaoGraphMgr = WorldManager.Instance.m_PlayerEntity.m_LianZhaoGraphMgr;
		foreach (LianZhaoCenterNode createdCenterNode in m_CreatedCenterNodes)
		{
			LianZhaoNodeInfo lianZhaoNodeInfo = createdCenterNode.m_LianZhaoNodeInfo;
			if (LianZhao_node.GetInfoById(lianZhaoNodeInfo.nodeId).type == num && lianZhaoNodeInfo.isActive)
			{
				List<int> equipLianZhao = lianZhaoGraphMgr.GetEquipLianZhao(m_CurrentTaoLuType);
				if (num >= 1 && equipLianZhao[num - 1] != 0)
				{
					int item = equipLianZhao[num - 1];
					if (!lianZhaoNodeInfo.parentList.Select((LianZhaoNodeInfo e) => lianZhaoGraphMgr.GetOriginNodeId(e.nodeGroupId)).ToList().Contains(item))
					{
						createdCenterNode.SetCantChoose();
						continue;
					}
				}
				createdCenterNode.StartChoose(OnChoose);
			}
			else
			{
				createdCenterNode.SetCantChoose();
			}
		}
	}

	public void StopChooseSelect()
	{
		foreach (LianZhaoCenterNode createdCenterNode in m_CreatedCenterNodes)
		{
			createdCenterNode.FinishChoose();
		}
		foreach (LianZhaoDownNode lianZhaoDownNode in m_LianZhaoDownNodes)
		{
			lianZhaoDownNode.OnUnSelect();
		}
	}

	private void OnChoose(LianZhaoCenterNode lianZhaoCenterNode)
	{
		LianZhaoNodeInfo lianZhaoNodeInfo = lianZhaoCenterNode.m_LianZhaoNodeInfo;
		LianZhao_node infoById = LianZhao_node.GetInfoById(lianZhaoNodeInfo.nodeId);
		LianZhaoGraphMgr lianZhaoGraphMgr = WorldManager.Instance.m_PlayerEntity.m_LianZhaoGraphMgr;
		lianZhaoGraphMgr.EquipLianZhao(m_CurrentTaoLuType, infoById.type, infoById.id);
		int equipLianZhaoIndex = lianZhaoGraphMgr.GetEquipLianZhaoIndex(infoById.id);
		List<int> equipLianZhao = lianZhaoGraphMgr.GetEquipLianZhao(m_CurrentTaoLuType);
		if (equipLianZhaoIndex + 1 < equipLianZhao.Count && equipLianZhao[equipLianZhaoIndex + 1] != 0 && !lianZhaoNodeInfo.childList.Select((LianZhaoNodeInfo e) => lianZhaoGraphMgr.GetOriginNodeId(e.nodeGroupId)).ToList().Contains(equipLianZhao[equipLianZhaoIndex + 1]))
		{
			lianZhaoGraphMgr.UnEquipLianZhao(m_CurrentTaoLuType, equipLianZhaoIndex + 1);
		}
		Refresh();
		Select(m_LianZhaoDownNodes[infoById.type]);
	}

	private void SetDropdownEvent()
	{
		if (!AppGame.Instance.m_MobileTest)
		{
			return;
		}
		taoluBtns2.Add(Tools.FindComponentByPath<Toggle>(erTaoLuBtnPanel, "TaoLuYi"));
		taoluBtns2.Add(Tools.FindComponentByPath<Toggle>(erTaoLuBtnPanel, "TaoLuEr"));
		erTaoLuBtnNames.Add(Tools.FindComponentByPath<TextMeshProUGUI>(erTaoLuBtnPanel, "TaoLuYi/TaoLuName"));
		erTaoLuBtnNames.Add(Tools.FindComponentByPath<TextMeshProUGUI>(erTaoLuBtnPanel, "TaoLuEr/TaoLuName"));
		selectImage2 = Tools.FindComponentByPath<Image>(erTaoLuBtnPanel, "SelectedImage");
		for (int i = 0; i < taoluBtns2.Count; i++)
		{
			int index = i;
			taoluBtns2[i].onValueChanged.AddListener(delegate(bool isOn)
			{
				if (isOn)
				{
					RefreshErTaoLuBtns(index);
					ChangeTaoLuZu2(index);
				}
			});
		}
		taoluDropdown.AddLocalOptions(LocalStringArray.lianzhaotaolu_DropdownOptions);
		taoluDropdown.onValueChanged.AddListener(delegate(int value)
		{
			if (value == 4)
			{
				OnJianDaoQiangQuanBtnClick(TAOLU_TYPE.TAOLU_ANQI);
			}
			else
			{
				OnJianDaoQiangQuanBtnClick((TAOLU_TYPE)value);
			}
		});
	}

	private void RefreshDropdown()
	{
		if (AppGame.Instance.m_MobileTest)
		{
			if (m_CurrentTaoLuType == TAOLU_TYPE.TAOLU_ANQI)
			{
				taoluDropdown.SetValueWithoutNotify(4);
			}
			else
			{
				taoluDropdown.SetValueWithoutNotify((int)m_CurrentTaoLuType);
			}
		}
	}

	public bool SafeClose()
	{
		if (rightPanel.gameObject.activeSelf)
		{
			rightPanel.gameObject.SetActive(value: false);
			return true;
		}
		return false;
	}
}
