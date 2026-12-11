using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class MainView : Form
{
	private struct tcUiSpellDesc
	{
		public Transform name;

		public Transform desc;

		public Transform cost;

		public Transform damage;

		public Transform icon;

		public Transform effectDetail;

		public Transform iconTaolu;

		public Transform iconPianxiang;
	}

	public enum QuestHintCursorType
	{
		NONE,
		主线,
		支线,
		奇遇,
		悬赏,
		委托,
		江湖故事,
		修炼点
	}

	public static MainView instance;

	public TextMeshProUGUI m_FPSText;

	public RectTransform m_MapAreaTipBg;

	public Transform DateAndTime;

	public TextMeshProUGUI dateText;

	public TextMeshProUGUI dateText1;

	public TextMeshProUGUI termText;

	public TextMeshProUGUI timeText;

	public TextMeshProUGUI timeText1;

	private Vector2 dateTextOriginPos;

	private Vector2 timeTextOriginPos;

	public Image iconHead;

	public GameObject gbHideMenu;

	public GameObject gbShowMenu;

	public GameObject gbMenu;

	public GameObject gbAttri;

	public GameObject _MapPart;

	public MapPart m_MapPart;

	public Button m_MapImageMask;

	public GameObject _HeadPart;

	public GameObject go_EditorMode;

	public GameObject go_Input;

	public Canvas canvas;

	public GameObject _MenuPart;

	public GameObject _QingGongPart;

	public TextMeshProUGUI PlayerPos;

	public TextMeshProUGUI mapPos;

	public RectTransform mainview;

	public RawImage m_Map;

	public DOTweenAnimation m_tweenGbMapBtn;

	public TextMeshProUGUI txtQinggong;

	public DOTweenAnimation m_tweenHead;

	public DOTweenAnimation m_tweenMenu;

	public Transform inputPart;

	public Text talkText;

	public InputField inputField;

	public Transform gridAttri;

	public GameObject gbDaoDe;

	public Transform kasiJumpTip;

	public Transform transReScale;

	public GameObject massageimg;

	private bool mbGbMapShow = true;

	private bool mbMapBtnShowReduce = true;

	public GameObject gbShowMapBtn;

	private bool m_showMap;

	public GameObject gbMap;

	private float m_lastUpdateTime;

	private bool m_bHaveUpdateShowTime;

	public MainViewQuestView m_MainViewQuestView;

	public GameObject buffprefab;

	public SpellView m_spellView;

	public RectTransform[] performPos;

	public Transform _SpellDesc;

	public Transform _Spell;

	public Animator animatorFeiGe;

	public List<TextMeshProUGUI> m_TimeTexts = new List<TextMeshProUGUI>();

	public Image m_Timequan;

	public bool hideLeftItemTip;

	public RectTransform skillRoot;

	public Button btn_Jump;

	public Button btn_Esc;

	public Button btn_Ma;

	public Button btn_Build;

	private tcUiSpellDesc uiSpellDesc;

	private bool mbExpand;

	public Transform neiDamagePart;

	public Image[] neiDamageIcon;

	public TextMeshProUGUI[] neiDamage;

	public GameObject cwNewTag;

	public Image img_Transition;

	private Sprite[] spritesToLoadOnFirstEnterGame;

	[Header("ActionState")]
	[SerializeField]
	public ActionExecuter actionExecuter;

	[Header("Setting")]
	[SerializeField]
	private PlayerStatusUI playerStatus;

	[SerializeField]
	private ObtainItemList obtainItemList;

	[SerializeField]
	private MainViewSettings setting;

	[Header("NpcInteract")]
	public RectTransform interactionTip;

	public TextMeshProUGUI interactText;

	[SerializeField]
	private TextMeshProUGUI txt_InteractTip;

	public Transform m_XiaoxiXianshuoBtn;

	public GameObject go_ZhaJi;

	public BuffContainer palyerBuff;

	[Header("检查是否在屏幕内")]
	[SerializeField]
	private RectTransform rect_Screen;

	[Header("交互Grid")]
	private UIItemGrid grid_Interact;

	private MouseScrollState m_MouseScrollState;

	public RectTransform m_XiaoXiAndXianShuoBtn;

	private Vector2 m_XiaoXiAndXianShuoBtnOriginPos;

	public RectTransform m_ShotCuts;

	private Vector2 m_ShotCutsOriginPos;

	public RectTransform m_PlayerStatus;

	private Vector2 m_PlayerStatusOriginPos;

	private Sequence m_Seq;

	public Button m_Dazuo;

	public RectTransform m_YiDongDuanPanel;

	public Button m_Button_LockCamera;

	private bool isLockCamera;

	public Sprite[] isLockCameraSp;

	public Image m_ActionMask;

	public List<RectTransform> m_NeedShowOrHideButtons = new List<RectTransform>();

	private int[] cameraDistances = new int[4] { 3, 5, 7, 9 };

	private int currentDistanceIndex = 1;

	public MainViewFuBenTip m_MainViewFuBenTip;

	public MainViewGuanQiaTip m_MainViewGuanQiaTip;

	public Button m_LunTanBtn;

	public Button m_HuoDongBtn;

	public MainKeyTip m_MainKeyTip;

	public Button m_TuoLiKaSiBtn;

	private static int tuolikasiTotaoTime = 300;

	private float tuolikasLeftTime;

	public RectTransform root;

	public Button chuanwenBtn;

	public GameObject chuanwenRed;

	public Button shangchengBtn;

	public RectTransform cenjinRect;

	public Button cenjinBtn;

	public Button bagBtn;

	public Button dlcBtn;

	[Header("任务指标")]
	public RectTransform m_QuestHintCursor;

	public Button m_Button_ChunDang;

	public Button m_Button_DuDang;

	public Button btnAIDialog;

	public List<Button> buttons;

	public Button btn_GM;

	public Image img_QianXing;

	private bool hide;

	private List<FormType> forms = new List<FormType>();

	private float updateTimeTextInterval = 1f;

	private float updateTimeTextTimer;

	public CanvasGroup cg_GridInteract;

	private Tweener interactFadeIn;

	private Tweener interactFadeOut;

	public int currentInteractSelectIndex;

	private TextMeshProUGUI m_QuestHintCursorText;

	private Image m_QuestHintCursorIMG;

	private Image m_QuestHintCursorIMGBiao;

	private float m_QuestHintCursorIMGBiaoDistance;

	private TextMeshProUGUI m_QuestHintCursorTitleText;

	private Dictionary<QuestHintCursorType, Sprite> m_QuestHintCursorSP = new Dictionary<QuestHintCursorType, Sprite>();

	private Dictionary<QuestHintCursorType, Sprite> m_QuestHintCursorIMGBiaoSP = new Dictionary<QuestHintCursorType, Sprite>();

	private Vector3 markkk;

	private Vector3 curScreenPos;

	private Vector3 targetScreenPos;

	public MainViewSettings Setting => setting;

	protected override void Awake()
	{
		base.Awake();
		if (AppGame.Instance != null && AppGame.Instance.EditAssetMode)
		{
			root.transform.Find("EditorMode").gameObject.SetActive(value: true);
		}
		btn_GM.SetActivate(active: false);
		btn_GM.onClick.AddListener(delegate
		{
			HintUILayer.Instance.FindOrElsePushForm(FormType.GMView, "GMView");
		});
		go_Input.SetActive(value: false);
		root.transform.FindChildCustom<Image>("white").SetActivate(active: false);
		if (m_XiaoXiAndXianShuoBtn == null)
		{
			m_XiaoXiAndXianShuoBtn = root.transform.FindChildCustom<RectTransform>("xiaoxiandxianshuoBtn");
		}
		m_XiaoXiAndXianShuoBtnOriginPos = m_XiaoXiAndXianShuoBtn.anchoredPosition;
		m_ShotCutsOriginPos = m_ShotCuts.anchoredPosition;
		m_PlayerStatusOriginPos = m_PlayerStatus.anchoredPosition;
		grid_Interact = root.transform.Find("Interacts").GetComponent<UIItemGrid>();
		cg_GridInteract = grid_Interact.GetComponent<CanvasGroup>();
		m_MouseScrollState = MouseScrollState.Exploring;
		mbGbMapShow = true;
		mbMapBtnShowReduce = true;
		m_showMap = false;
		m_bHaveUpdateShowTime = false;
		m_FPSText.transform.parent.SetActivate(active: false);
		InitSpellDetail();
		ChuanWenMgr.OnAddChuanWen += ChuanWenMgrOnOnAddChuanWen;
		Transform child = grid_Interact.transform.GetChild(0);
		if (child != null)
		{
			child.GetOrAddComponent<InteractTipSlot>().mItemGrid = grid_Interact;
		}
		if (animatorFeiGe != null)
		{
			animatorFeiGe.gameObject.SetActive(value: false);
		}
		m_MapAreaTipBg.SetActivate(active: false);
		if (m_MapPart == null)
		{
			m_MapPart = _MapPart.GetComponent<MapPart>();
		}
		if ((bool)go_ZhaJi)
		{
			Button component = go_ZhaJi.GetComponent<Button>();
			component.onClick.RemoveAllListeners();
			component.onClick.AddListener(delegate
			{
				MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_TUJIAN, "TuJianViewNew");
			});
		}
		SetShuoMingVisible(visible: false);
		dateTextOriginPos = dateText.rectTransform.anchoredPosition;
		dateText1.SetActivate(active: false);
		timeTextOriginPos = timeText.rectTransform.anchoredPosition;
		timeText1.SetActivate(active: false);
		if ((bool)m_Dazuo)
		{
			m_Dazuo.onClick.AddListener(OnDaZuoBtnClick);
		}
		m_MapImageMask.onClick.AddListener(OnClickMap);
		m_YiDongDuanPanel.SetActivate(active: false);
		if (AppGame.Instance.m_YiDongDuan)
		{
			m_YiDongDuanPanel.SetActivate(active: true);
			m_PlayerStatus.SetActivate(active: false);
			playerStatus.transform.FindChildCustom<RectTransform>("UI_Data").SetActivate(active: false);
			m_ShotCuts.SetActivate(active: false);
			m_XiaoXiAndXianShuoBtn.SetActivate(active: false);
		}
		m_Button_LockCamera.onClick.AddListener(OnClickChangeCameraDistence);
		m_Button_LockCamera.image.sprite = isLockCameraSp[0];
		SetCameraDisText();
		m_ActionMask.SetActivate(active: false);
		if ((bool)m_LunTanBtn)
		{
			m_LunTanBtn.onClick.AddListener(delegate
			{
				AppGame.Instance.OpenFanBook();
			});
		}
		if ((bool)m_HuoDongBtn)
		{
			m_HuoDongBtn.onClick.AddListener(delegate
			{
				AppGame.Instance.OpenHuoDong();
			});
		}
		if (m_TuoLiKaSiBtn != null)
		{
			m_TuoLiKaSiBtn.onClick.AddListener(delegate
			{
				OnClickTuoLiKaSi();
			});
		}
		tuolikasLeftTime = 0f;
		chuanwenRed.SetActivate(active: false);
		m_Button_ChunDang.onClick.AddListener(OnChunDangClick);
		m_Button_DuDang.onClick.AddListener(OnDuDangClick);
		btnAIDialog.onClick.AddListener(OnAIDialogClick);
		btn_Esc.onClick.AddListener(OpenQuanQuan);
		if (AppGame.Instance.m_MobileTest)
		{
			btn_Ma.onClick.AddListener(delegate
			{
			});
		}
		btn_Build?.onClick.AddListener(OpenBuildView);
		if (buttons != null)
		{
			for (int num = 0; num < buttons.Count; num++)
			{
				int j = num;
				buttons[num].GetOrAddComponent<PointerInOutClickComponnet>().On_MouseDown = delegate
				{
					buttons[j].transform.DOScale(1.2f, 0.2f).SetUpdate(isIndependentUpdate: true);
				};
				buttons[num].GetOrAddComponent<PointerInOutClickComponnet>().On_MouseUp = delegate
				{
					buttons[j].transform.DOScale(1f, 0.2f).SetUpdate(isIndependentUpdate: true);
				};
			}
		}
		img_QianXing.SetActivate(active: false);
		if (cenjinBtn != null)
		{
			cenjinBtn.onClick.AddListener(delegate
			{
				if (hide)
				{
					ShowAll();
				}
				else
				{
					HideAll(incCenjinBtn: false);
				}
			});
		}
		if (bagBtn != null)
		{
			bagBtn.onClick.AddListener(delegate
			{
				MainUILayer.Instance.PushForm("BagView_mobile");
			});
		}
		dlcBtn.SetActivate(active: false);
		if (AppGame.Instance.m_MobileTest)
		{
			if (GameSaving.Instance.viewDistanceIndex != -1)
			{
				currentDistanceIndex = GameSaving.Instance.viewDistanceIndex;
			}
			else
			{
				currentDistanceIndex = 1;
			}
			ChangeCameraToTargetDistanceDirectly(currentDistanceIndex, isInit: true);
		}
	}

	public bool CheckMouseState(MouseScrollState mouseScrollState)
	{
		if (m_MouseScrollState == mouseScrollState)
		{
			return true;
		}
		return false;
	}

	public void SetMouseState(MouseScrollState mouseScrollState)
	{
		m_MouseScrollState = mouseScrollState;
	}

	private void OnChunDangClick()
	{
		MainViewSettings.X_Instance?.OnClickCunDang();
	}

	private void OnDuDangClick()
	{
		MainViewSettings.X_Instance?.OnClickDuDang();
	}

	private void OnAIDialogClick()
	{
		MainUILayer.Instance.FindOrElsePushForm("AIDialogView");
	}

	private void OnClickTuoLiKaSi()
	{
		if (tuolikasLeftTime > 0f)
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(string.Format(LocalString.tuolikashicd, (int)tuolikasLeftTime));
		}
		else if (IsSaveableNow())
		{
			MessageBox.Instance.Show(LocalString.tuolikashitip, delegate
			{
				tuolikasLeftTime = tuolikasiTotaoTime;
				AppGame.Instance.TuoLiKaSi();
			});
		}
	}

	private bool IsSaveableNow()
	{
		if (PlayerController.Instance != null && PlayerController.Instance.m_IsInCombat)
		{
			HintUILayer.Instance.PopMsgBox(LocalString.canttuolikashi, bquest: true);
			return false;
		}
		if (WorldManager.Instance.m_IsInJuQing)
		{
			int num = 0;
			foreach (AutomatScript automatComponent in AutomatScriptManager.Instance.m_AutomatComponentList)
			{
				num = (int)automatComponent.m_nScriptID;
			}
			if (num > 0)
			{
				HintUILayer.Instance.PopMsgBox(string.Format(LocalString.canttuolikashi2, num), bquest: true);
			}
			else
			{
				HintUILayer.Instance.PopMsgBox(LocalString.canttuolikashi3, bquest: true);
			}
			return false;
		}
		return true;
	}

	protected override void Start()
	{
		base.Start();
		if (setting.ActiveSelf)
		{
			setting.SetActive(active: false);
		}
		Singleton<SystemState>.Instance.ChangeState();
		m_MainViewFuBenTip.Hide();
	}

	private void OnDestroy()
	{
		ChuanWenMgr.OnAddChuanWen -= ChuanWenMgrOnOnAddChuanWen;
	}

	private void ChuanWenMgrOnOnAddChuanWen(ChuanWenSlotData obj)
	{
		if (cwNewTag != null)
		{
			cwNewTag.SetActive(value: true);
		}
	}

	public void CloseSpellDesc()
	{
		_SpellDesc.gameObject.SetActive(value: false);
	}

	private void InitSpellDetail()
	{
		uiSpellDesc.name = _SpellDesc.Find("name");
		uiSpellDesc.desc = _SpellDesc.Find("desc");
		uiSpellDesc.cost = _SpellDesc.Find("cost");
		uiSpellDesc.damage = _SpellDesc.Find("damage");
		uiSpellDesc.icon = _SpellDesc.Find("icon");
		uiSpellDesc.effectDetail = _SpellDesc.Find("effectDetail");
		uiSpellDesc.iconTaolu = _SpellDesc.Find("iconTaolu");
		uiSpellDesc.iconPianxiang = _SpellDesc.Find("iconPianxiang");
		_SpellDesc.gameObject.SetActive(value: false);
	}

	private void OnSlotSelect(UIItemSlot selected)
	{
		if (!(selected == null))
		{
			SpellItemData itemData = selected.GetItemData<SpellItemData>();
			if (itemData != null)
			{
				_ = WorldManager.Instance.GetUnit(itemData.guid) == null;
			}
		}
	}

	public void InteractTip(bool sure, Vector3 npcPosition, string param, bool isMainCharacter = false)
	{
		if (interactionTip.gameObject.activeSelf != sure)
		{
			interactionTip.gameObject.SetActive(sure);
		}
		if (sure)
		{
			Vector3 vector = ((!isMainCharacter) ? Camera.main.WorldToScreenPoint(npcPosition) : Camera.main.WorldToScreenPoint(PlayerController.Instance.transform.position));
			AppGame.ScreenPointToLocalPointInRectangle(mainview, vector, out var localPoint);
			localPoint = new Vector2(localPoint.x + 150f, localPoint.y + 190f);
			interactionTip.localPosition = localPoint;
			if (interactText.text != param)
			{
				interactText.SetLocalText(param);
			}
			txt_InteractTip.SetLocalText(Singleton<InputKit>.Instance.GetKeyDes(KeyValue.NpcInteract));
		}
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_MAINVIEW;
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		HideQuestHintCursor();
		_HeadPart.GetComponent<Image>().alphaHitTestMinimumThreshold = 0.5f;
		instance = this;
		ShowHeadIcon();
		_MapPart.SetActive(value: true);
		mbGbMapShow = true;
		OnClickHideMenu();
		m_showMap = false;
		MiniMapTable.Instance.Config();
		inputPart.gameObject.SetActive(AppGame.Instance.debug);
		kasiJumpTip.gameObject.SetActive(value: false);
		gbDaoDe.gameObject.SetActive(value: true);
		transReScale.gameObject.SetActive(value: false);
		if (m_spellView != null)
		{
			m_spellView.Open();
		}
		if (m_MainViewQuestView != null)
		{
			m_MainViewQuestView.Open();
		}
		actionExecuter.Hide();
		playerStatus.TransitionUI(show: false);
		obtainItemList.PlayerBattling(battling: false);
		if (MonoSingleton<PlayerStatusUI>.Instance != null)
		{
			MonoSingleton<PlayerStatusUI>.Instance.BindPlayer();
		}
		if (Singleton<XiaoxiManager>.Instance != null)
		{
			Singleton<XiaoxiManager>.Instance.RefreshXiaoxiBtnUI(m_XiaoxiXianshuoBtn);
		}
		RefreshShowOrHideButtons();
		btn_Jump.SetActivate(AppGame.Instance.m_MobileTest);
		btn_Esc.SetActivate(AppGame.Instance.m_MobileTest);
	}

	public void RefreshQuest(int finishCondId = 0)
	{
		m_MainViewQuestView.RequestRefresh(finishCondId);
	}

	public void CheckSkillsCoolDown()
	{
		playerStatus.CheckSkillsCoolDownState();
	}

	protected override bool OnMPEventHandler(MPEventArgs args)
	{
		if (base.OnMPEventHandler(args))
		{
			switch (args.Type)
			{
			case MPETypes.HIDE_MAINVIEW_GBMAP:
				DoShowMapTween(mbShow: false);
				break;
			case MPETypes.SHOW_MAINVIEW_GBMAP:
				DoShowMapTween(mbShow: true);
				break;
			case MPETypes.SHOW_MAINVIEW_HEAD_MENU_TANSUO:
				ShowHeadMenuTansuoPart(mbShow: true);
				break;
			case MPETypes.HIDE_MAINVIEW_HEAD_MENU_TANSUO:
				ShowHeadMenuTansuoPart(mbShow: false);
				break;
			case MPETypes.EQUIP_SPELL:
			{
				SpellType spellType = (SpellType)args.Params[0];
				TAOLU_TYPE tAOLU_TYPE = (TAOLU_TYPE)args.Params[1];
				if (MonoSingleton<PlayerStatusUI>.Instance != null && WorldManager.Instance.m_PlayerEntity != null && WorldManager.Instance.m_PlayerEntity.m_SpellManager != null && WorldManager.Instance.m_PlayerEntity.m_SpellManager.curTaoluType == tAOLU_TYPE)
				{
					MonoSingleton<PlayerStatusUI>.Instance.Refresh(spellType, tAOLU_TYPE);
				}
				break;
			}
			case MPETypes.QUEST_XIAOXI:
				Singleton<XiaoxiManager>.Instance?.RefreshXiaoxiBtnUI(m_XiaoxiXianshuoBtn);
				RefreshQuest();
				break;
			case MPETypes.ON_MAIL_REFRESH:
				if (!WorldManager.Instance.m_PlayerEntity.m_MailManager.IsNpcLingJun((int)args.UID) && !animatorFeiGe.gameObject.activeInHierarchy)
				{
					animatorFeiGe.gameObject.SetActive(value: true);
					animatorFeiGe.Play("mailfeige");
				}
				break;
			case MPETypes.ON_NPCCHATVIEW_OPEN:
				ShowDownLeftPanel(show: false);
				break;
			case MPETypes.ON_NPCCHATVIEW_CLOSE:
				ShowDownLeftPanel(show: true);
				break;
			case MPETypes.StatusRefresh:
				playerStatus.RefreshText();
				break;
			case MPETypes.Form_Open:
			{
				FormType formType2 = (FormType)args.Params[0];
				if (IsNeedHide(formType2))
				{
					HideAll();
					if (!forms.Contains(formType2))
					{
						forms.Add(formType2);
					}
				}
				break;
			}
			case MPETypes.Form_Close:
			{
				FormType formType = (FormType)args.Params[0];
				if (IsNeedHide(formType))
				{
					if (forms.Contains(formType))
					{
						forms.Remove(formType);
					}
					if (forms.Count == 0)
					{
						ShowAll();
					}
				}
				break;
			}
			}
			return true;
		}
		return false;
	}

	private bool IsNeedHide(FormType type)
	{
		if (type == FormType.FORM_TYPE_RoleInteract || type == FormType.FORM_TYPE_GEZIVIEW || type == FormType.FORM_TYPE_FISH_PLANT_VIEW || type == FormType.FORM_TYPE_NPC_CHAT || type == FormType.MenPaiView || type == FormType.FORM_BUILDVIEW || type == FormType.FORM_STEAL)
		{
			return true;
		}
		return false;
	}

	public void RefreshPlayerStatusUI()
	{
		if (MonoSingleton<PlayerStatusUI>.Instance != null && WorldManager.Instance.m_PlayerEntity != null && WorldManager.Instance.m_PlayerEntity.m_SpellManager != null)
		{
			for (int i = 0; i < 3; i++)
			{
				MonoSingleton<PlayerStatusUI>.Instance.Refresh((SpellType)i, WorldManager.Instance.m_PlayerEntity.m_SpellManager.curTaoluType);
			}
		}
	}

	private IEnumerator AnimatorFeiGeFinish()
	{
		AnimatorStateInfo info = animatorFeiGe.GetCurrentAnimatorStateInfo(0);
		info.IsName("mailfeige");
		while (info.normalizedTime < 0.99f)
		{
			yield return null;
		}
		animatorFeiGe.gameObject.SetActive(value: false);
	}

	public override bool ProcessEscKey()
	{
		if (LunDaoMainView.Instance != null)
		{
			if (LunDaoMainView.Instance.gameObject.activeInHierarchy)
			{
				LunDaoMainView.Instance.OnCloseBtnClick();
			}
		}
		else
		{
			MainViewSettings x_Instance = MainViewSettings.X_Instance;
			if ((object)x_Instance != null && x_Instance.curUIOtherType == CurUIOtherType.Nomal)
			{
				if (AIDialogView.Instance != null && AIDialogView.Instance.gameObject.activeInHierarchy)
				{
					AIDialogView.Instance.BtnCloseClick();
				}
				else
				{
					OpenQuanQuan();
				}
			}
		}
		return true;
	}

	protected override void Update()
	{
		base.Update();
		if (WorldManager.Instance.m_bLoadingScene)
		{
			return;
		}
		if (FPSDisplayPlayer.Instance.show)
		{
			m_FPSText.SetLocalText(FPSDisplayPlayer.Instance.fpstext);
		}
		if (!WorldManager.Instance.m_bEnterEditMode && UploadFile.Instance == null)
		{
			setting.UpdateInput();
			if (WorldManager.Instance.m_PlayerInputAction != null && WorldManager.Instance.IsEnabledMainShouBing() && WorldManager.Instance.m_PlayerInputAction.Main.CaiDanJieMian != null && WorldManager.Instance.m_PlayerInputAction.Main.CaiDanJieMian.WasPerformedThisFrame())
			{
				ProcessEscKey();
			}
			if ((Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.MapView) || (WorldManager.Instance.IsEnabledMainShouBing() && WorldManager.Instance.m_PlayerInputAction.Main.ShiJieDiTu.WasPerformedThisFrame())) && (MainViewSettings.X_Instance.curUIType.Count == 0 || MainViewSettings.X_Instance.curUIType.Contains(CurUIType.Map)))
			{
				OnClickMap();
			}
		}
		if (MainViewSettings.X_Instance != null && MainViewSettings.X_Instance.curUIOtherType == CurUIOtherType.Nomal)
		{
			_ = MainViewSettings.X_Instance.curUIType.Count;
			_ = 0;
		}
		if (m_bHaveUpdateShowTime && Time.time - m_lastUpdateTime > 1f)
		{
			m_lastUpdateTime = Time.time;
			Dirty(isRightNow: true);
		}
		updateTimeTextTimer += Time.deltaTime;
		if (updateTimeTextTimer > updateTimeTextInterval)
		{
			updateTimeTextTimer = 0f;
			RefreshDateTimeText();
			go_EditorMode.SetActivate(AppGame.Instance.showEditorMode);
			go_Input.SetActive(value: false);
			if (PlayerController.Instance != null)
			{
				Vector3 position = PlayerController.Instance.gameObject.transform.position;
				string text = $"{position.x:F0},{position.z:F0}";
				string posAreaName = MapManager.Instance.GetPosAreaName(new Vector3(position.x, position.y, position.z));
				if (PlayerPos != null && !PlayerPos.text.Equals(text))
				{
					PlayerPos.SetLocalText(text);
				}
				if (mapPos != null && !mapPos.text.Equals(posAreaName))
				{
					mapPos.SetLocalText(posAreaName);
				}
			}
		}
		try
		{
			m_MapPart?.ManagerUpdate();
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		float num = 0f - Input.GetAxis("Mouse ScrollWheel");
		if (grid_Interact != null && grid_Interact.DataProvider != null && m_MouseScrollState == MouseScrollState.NPCSelection)
		{
			if (num > 0f)
			{
				MoveSelectInteractDown();
			}
			else if (num < 0f)
			{
				MoveSelectInteractUp();
			}
		}
		if (tuolikasLeftTime > 0f)
		{
			tuolikasLeftTime -= Time.unscaledDeltaTime;
			if (tuolikasLeftTime <= 0f)
			{
				tuolikasLeftTime = 0f;
			}
		}
		if (m_TuoLiKaSiBtn != null)
		{
			m_TuoLiKaSiBtn.gameObject.SetActive(WorldManager.Instance.m_PlayerEntity.m_ShowOrHideButtons);
		}
	}

	public void MoveSelectInteractUp()
	{
		currentInteractSelectIndex = Mathf.Clamp(currentInteractSelectIndex - 1, 0, grid_Interact.DataProvider.Count - 1);
		grid_Interact?.Dirty();
	}

	public void MoveSelectInteractDown()
	{
		currentInteractSelectIndex = Mathf.Clamp(currentInteractSelectIndex + 1, 0, grid_Interact.DataProvider.Count - 1);
		grid_Interact?.Dirty();
	}

	private void RefreshDateTimeText()
	{
		string[] array = Tools.GetGameTimeDate(PlayerQuest.mainQuestTimeSecond).Split(LocalString.year);
		string text = array[0] + LocalString.year;
		string text2 = ((array.Length > 1) ? array[1] : "");
		if (!dateText.text.Equals(text))
		{
			dateText1.SetLocalText(dateText.text);
			dateText.SetLocalText(text);
			RectMask2D rectMask2D = dateText1.transform.parent.GetComponent<RectMask2D>();
			rectMask2D.enabled = true;
			dateText1.SetActivate(active: true);
			dateText1.rectTransform.anchoredPosition = dateTextOriginPos;
			dateText1.rectTransform.DOAnchorPosX(dateTextOriginPos.x + 35f, 1f).OnComplete(delegate
			{
				dateText1.SetActivate(active: false);
				rectMask2D.enabled = false;
			});
			dateText.rectTransform.anchoredPosition = dateTextOriginPos + Vector2.left * 35f;
			dateText.rectTransform.DOAnchorPosX(dateTextOriginPos.x, 1f);
		}
		if (!timeText.text.Equals(text2))
		{
			timeText1.SetLocalText(timeText.text);
			timeText.SetLocalText(text2);
			if (termText != null)
			{
				termText.SetLocalText(Tools.GetGameTerm(PlayerQuest.mainQuestTimeSecond));
			}
			RectMask2D rectMask2D2 = timeText1.transform.parent.GetComponent<RectMask2D>();
			rectMask2D2.enabled = true;
			timeText1.SetActivate(active: true);
			timeText1.rectTransform.anchoredPosition = timeTextOriginPos;
			timeText1.rectTransform.DOAnchorPosX(timeTextOriginPos.x + 35f, 1f).OnComplete(delegate
			{
				timeText1.SetActivate(active: false);
				rectMask2D2.enabled = false;
			});
			timeText.rectTransform.anchoredPosition = timeTextOriginPos + Vector2.left * 35f;
			timeText.rectTransform.DOAnchorPosX(timeTextOriginPos.x, 1f);
		}
		int gameTimeHour = WorldManager.Instance.m_PlayerEntity.m_GameTimeHour;
		gameTimeHour /= 2;
		for (int num = 0; num < m_TimeTexts.Count; num++)
		{
			int num2 = gameTimeHour - 4 + num;
			if (num2 < 0)
			{
				num2 += LocalStringArray.DI_ZHI.Count;
			}
			else if (num2 >= LocalStringArray.DI_ZHI.Count)
			{
				num2 -= LocalStringArray.DI_ZHI.Count;
			}
			if (m_TimeTexts[num] != null && !m_TimeTexts[num].text.Equals(LocalStringArray.DI_ZHI[num2]))
			{
				m_TimeTexts[num].SetLocalText(LocalStringArray.DI_ZHI[num2]);
				if (num == 4 && num2 == 0)
				{
					AudioController.Play("system_shichen");
				}
			}
		}
	}

	public bool CanOpenView()
	{
		if (AppGame.Instance.IsPC && !WorldManager.Instance.m_bEnterEditMode && IsInTopForm())
		{
			return !inputField.isFocused;
		}
		return false;
	}

	public void OpenQuanQuan()
	{
		if (!MonoSingleton<TimelineManager>.Instance.CheckHavePlaying() || (Tools.HasOtherViewOpen() && !setting.gameObject.activeSelf))
		{
			return;
		}
		if (!PlayerController.Instance.m_AllowPlayerAction)
		{
			if (setting.ActiveSelf)
			{
				setting.SetActive(active: false);
			}
			return;
		}
		AudioController.PlayBtn("system_tongyongdj");
		if (!setting.ActiveSelf)
		{
			setting.OnOpen();
		}
		else
		{
			setting.SetActive(!setting.ActiveSelf);
		}
		MainUILayer.Instance.CheckShouBingLayer();
		playerStatus.RefreshName();
	}

	protected override void OnReset()
	{
		if (WorldManager.Instance.m_PlayerEntity != null)
		{
			m_bHaveUpdateShowTime = false;
		}
	}

	private void ShowHeadMenuTansuoPart(bool mbShow)
	{
		if (!AppGame.Instance.IsPC)
		{
			_QingGongPart.SetActive(mbShow);
		}
	}

	private void ShowHeadIcon()
	{
		PlayerPrototype playerPrototype = WorldManager.Instance.m_PlayerEntity.m_PlayerPrototype;
		if (playerPrototype != null)
		{
			iconHead.sprite = Tools.GetIconSprite(IconType.IT_HEAD, playerPrototype.headicon);
			iconHead.SetNativeSize();
		}
		iconHead.gameObject.SetActive(value: true);
	}

	protected override void OnClose()
	{
		base.OnClose();
	}

	public void OnClickClose()
	{
		if (!Form.SafeClose(FormType.FORM_TYPE_MAINVIEW))
		{
			Close();
		}
	}

	private IEnumerator OnClickShowMenuRoutine()
	{
		if (!AppGame.Instance.IsPC)
		{
			m_tweenHead.DOPlayForward();
		}
		m_tweenMenu.DOPlayBackwards();
		yield return new WaitForSeconds(m_tweenHead.duration);
		gbHideMenu.SetActive(value: true);
		gbShowMenu.SetActive(value: false);
	}

	public void OnClickShowMenu()
	{
		StartCoroutine(OnClickShowMenuRoutine());
	}

	public void OnClickHideMenu()
	{
		gbHideMenu.SetActive(value: false);
		gbShowMenu.SetActive(value: true);
		m_tweenHead.DOPlayBackwards();
		m_tweenMenu.DOPlayForward();
	}

	public void OnClickMassage()
	{
		MainUILayer.Instance.PushForm("MassageView");
	}

	public void OnClickForum()
	{
		MainUILayer.Instance.PushForm("ForumView");
	}

	public void OnClickGonglve()
	{
		MainUILayer.Instance.PushForm("RankViewNew");
	}

	public void OnClickRole()
	{
		MainUILayer.Instance.PushForm("CharacterView");
	}

	public void OnClickTeam()
	{
		(MainUILayer.Instance.PushForm("UnitListViewNew") as UnitListView).ShowTeamDetail();
	}

	public void OnClickHuaLang()
	{
		MainUILayer.Instance.PushForm("EndCollectView");
	}

	public void OnClickJiangHu()
	{
		MainUILayer.Instance.PushForm("JiangHuView");
	}

	public void OnClickFeiGe()
	{
		MainUILayer.Instance.PushForm("MailView");
	}

	public void OnDaZuoBtnClick()
	{
		if (WorldManager.Instance.m_PlayerEntity.m_UnitController != null)
		{
			if (PlayerController.Instance.m_IsInCombat)
			{
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.cantdazuo);
			}
			else
			{
				MainUILayer.Instance.FindOrElsePushForm("DaZuoView");
			}
		}
	}

	public void OnClickQingGong()
	{
		_ = PlayerController.Instance == null;
	}

	public void OnClickZhuiZongMain()
	{
		WorldManager.Instance.m_PlayerEntity.m_Quest.FollowMain = QUEST_TYPE.QUEST_TYPE_MAIN;
	}

	public void OnClickZhuiZongBranch()
	{
		WorldManager.Instance.m_PlayerEntity.m_Quest.FollowMain = QUEST_TYPE.QUEST_TYPE_BRANCH;
	}

	public void OnClickMap()
	{
		MapManager.Instance.OpenOrCloseMap();
	}

	private void DoShowMapTween(bool mbShow)
	{
		mbGbMapShow = mbShow;
	}

	private IEnumerator DoMapBtnTween(bool mbShowReduce)
	{
		if (mbMapBtnShowReduce != mbShowReduce)
		{
			mbMapBtnShowReduce = mbShowReduce;
			if (mbShowReduce)
			{
				m_tweenGbMapBtn.DOPlayBackwards();
				yield return new WaitForSeconds(m_tweenGbMapBtn.duration);
				gbMap.SetActive(value: true);
			}
			else
			{
				m_tweenGbMapBtn.DOPlayForward();
			}
		}
	}

	public void CancelKaSiJump()
	{
		kasiJumpTip.gameObject.SetActive(value: false);
	}

	public void SureKaSiJump()
	{
		Vector3 pos = Vector3.zero;
		born_points heroBornPoint = born_points.GetHeroBornPoint(WorldManager.Instance.m_CurMapinfo.id, 0);
		if (heroBornPoint != null)
		{
			pos = new Vector3(heroBornPoint.x, heroBornPoint.y, heroBornPoint.z);
		}
		Vector3 result = Vector3.zero;
		if (Tools.FindAPointInNav(PlayerController.Instance.transform.position, out result))
		{
			pos = result;
		}
		PlayerController.Instance.SetPosition(pos, findFhy: false);
		kasiJumpTip.gameObject.SetActive(value: false);
	}

	public void OnClickReScale()
	{
		if (!(CameraController.Instance == null))
		{
			CameraController.Instance.SetCamTargetScale(CameraController.Instance.maxCameraScale);
		}
	}

	public void PreLoadSprites(string sprites)
	{
		string[] array = sprites.Split('|');
		spritesToLoadOnFirstEnterGame = new Sprite[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			spritesToLoadOnFirstEnterGame[i] = Tools.GetIconSprite(IconType.IT_AUTOMAT, array[i]);
		}
	}

	public void ChangeSprite(int index)
	{
		index--;
		if (index >= 0 && index < spritesToLoadOnFirstEnterGame.Length)
		{
			img_Transition.gameObject.SetActive(value: true);
			img_Transition.sprite = spritesToLoadOnFirstEnterGame[index];
			img_Transition.SetNativeSize();
		}
		else
		{
			img_Transition.gameObject.SetActive(value: false);
		}
	}

	public void ClearSprites()
	{
		if (spritesToLoadOnFirstEnterGame != null)
		{
			Array.Clear(spritesToLoadOnFirstEnterGame, 0, spritesToLoadOnFirstEnterGame.Length);
		}
		spritesToLoadOnFirstEnterGame = null;
		img_Transition.gameObject.SetActive(value: false);
	}

	public void PlayerBattling(bool show)
	{
		if (AppGame.Instance.m_YiDongDuan)
		{
			show = false;
		}
		playerStatus.TransitionUI(show);
		obtainItemList.PlayerBattling(show);
	}

	public void SetShuoMingVisible(bool visible)
	{
		if (go_ZhaJi != null)
		{
			go_ZhaJi.SetActive(visible);
		}
	}

	public bool CheckWorldPointInScreen(Vector3 worldPosition)
	{
		Vector3 vector = Camera.main.WorldToViewportPoint(worldPosition);
		if (vector.x >= 0f && vector.x <= 1f && vector.y >= 0f && vector.y <= 1f && vector.z > 0f)
		{
			return true;
		}
		return false;
	}

	public void StopAction()
	{
		actionExecuter.StopAction();
	}

	public void DoAction(float time, string stateName, string animName, UnityAction uAc, UnityAction<float> uAcf = null, float uAcfValue = 0f)
	{
		if (uAcf == null)
		{
			actionExecuter.DoActionWithNoParameter(time, stateName, animName, uAc);
		}
		else
		{
			actionExecuter.DoActionWithOneFloatParameter(time, stateName, animName, uAcf, uAcfValue);
		}
	}

	public void PopMessage(string param, bool withPortrait = false)
	{
		if (withPortrait)
		{
			actionExecuter.PopMsgWithPortrait(param);
		}
		else
		{
			actionExecuter.PopMessage(param);
		}
	}

	public bool onInteractHandle(MPEventArgs args)
	{
		if (args.Type != MPETypes.InteractTip)
		{
			return false;
		}
		if (cg_GridInteract == null)
		{
			return false;
		}
		List<UIItemData> datas = (List<UIItemData>)args.Params[0];
		if (datas.Count == 0 && cg_GridInteract.alpha == 0f)
		{
			return false;
		}
		if (datas.Count != 0)
		{
			interactFadeOut = null;
			grid_Interact.DataProvider = datas;
			m_MouseScrollState = MouseScrollState.NPCSelection;
			if (cg_GridInteract.alpha < 1f && interactFadeIn == null)
			{
				interactFadeIn = cg_GridInteract.DOFade(1f, 0.25f).SetEase(Ease.InCirc);
				interactFadeIn.OnComplete(delegate
				{
					interactFadeIn = null;
				});
			}
			if (datas.Count >= currentInteractSelectIndex)
			{
				currentInteractSelectIndex = 0;
			}
			if (datas.Count <= 1)
			{
			}
		}
		else
		{
			if (cg_GridInteract.alpha > 0f && interactFadeOut == null)
			{
				interactFadeIn = null;
				interactFadeOut = cg_GridInteract.DOFade(0f, 0.25f).SetEase(Ease.OutCirc);
				interactFadeOut.OnComplete(delegate
				{
					grid_Interact.DataProvider = datas;
					interactFadeOut = null;
				});
			}
			m_MouseScrollState = MouseScrollState.Exploring;
		}
		return true;
	}

	public void ShowDownLeftPanel(bool show)
	{
		if (m_Seq != null)
		{
			m_Seq.Kill();
			m_Seq = null;
		}
		m_Seq = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		CanvasGroup orAddComponent = m_ShotCuts.GetOrAddComponent<CanvasGroup>();
		CanvasGroup orAddComponent2 = m_XiaoXiAndXianShuoBtn.GetOrAddComponent<CanvasGroup>();
		CanvasGroup orAddComponent3 = m_PlayerStatus.GetOrAddComponent<CanvasGroup>();
		CanvasGroup orAddComponent4 = chuanwenBtn.GetOrAddComponent<CanvasGroup>();
		CanvasGroup orAddComponent5 = shangchengBtn.GetOrAddComponent<CanvasGroup>();
		if (show)
		{
			m_Seq.Append(m_ShotCuts.DOAnchorPosX(m_ShotCutsOriginPos.x, 0.5f)).Join(m_XiaoXiAndXianShuoBtn.DOAnchorPosY(m_XiaoXiAndXianShuoBtnOriginPos.y, 0.5f)).Join((chuanwenBtn.transform as RectTransform).DOAnchorPosY(m_XiaoXiAndXianShuoBtnOriginPos.y, 0.5f))
				.Join((shangchengBtn.transform as RectTransform).DOAnchorPosY(m_XiaoXiAndXianShuoBtnOriginPos.y, 0.5f))
				.Join(m_PlayerStatus.DOAnchorPosX(m_PlayerStatusOriginPos.x, 0.5f))
				.Join(orAddComponent3.DOFade(1f, 0.5f))
				.Join(orAddComponent2.DOFade(1f, 0.5f))
				.Join(orAddComponent.DOFade(1f, 0.5f))
				.Join(orAddComponent4.DOFade(1f, 0.5f))
				.Join(orAddComponent5.DOFade(1f, 0.5f));
		}
		else
		{
			m_Seq.Append(m_ShotCuts.DOAnchorPosX(m_ShotCutsOriginPos.x - 500f, 0.5f)).Join(m_XiaoXiAndXianShuoBtn.DOAnchorPosY(m_XiaoXiAndXianShuoBtnOriginPos.y + 500f, 0.5f)).Join(m_PlayerStatus.DOAnchorPosX(m_PlayerStatusOriginPos.x - 500f, 0.5f))
				.Join((chuanwenBtn.transform as RectTransform).DOAnchorPosY(m_XiaoXiAndXianShuoBtnOriginPos.y + 500f, 0.5f))
				.Join((shangchengBtn.transform as RectTransform).DOAnchorPosY(m_XiaoXiAndXianShuoBtnOriginPos.y + 500f, 0.5f))
				.Join(orAddComponent5.DOFade(0f, 0.5f))
				.Join(orAddComponent4.DOFade(0f, 0.5f))
				.Join(orAddComponent3.DOFade(0f, 0.5f))
				.Join(orAddComponent2.DOFade(0f, 0.5f))
				.Join(orAddComponent.DOFade(0f, 0.5f));
		}
		if (AppGame.Instance.m_MobileTest)
		{
			CanvasGroup orAddComponent6 = playerStatus.GetOrAddComponent<CanvasGroup>();
			m_Seq.Join((playerStatus.transform as RectTransform).DOAnchorPosY(show ? 0f : ((float)(-Screen.height)), 0.5f)).Join(orAddComponent6.DOFade(show ? 1f : 0f, 0.5f));
		}
		m_Seq.AppendCallback(delegate
		{
			m_Seq = null;
		});
	}

	public void HideMainView(bool imd = false)
	{
		if (imd)
		{
			CanvasGroup orAddComponent = this.GetOrAddComponent<CanvasGroup>();
			orAddComponent.alpha = 0f;
			orAddComponent.interactable = false;
		}
		else
		{
			CanvasGroup orAddComponent2 = this.GetOrAddComponent<CanvasGroup>();
			orAddComponent2.DOFade(0f, 0.25f);
			orAddComponent2.interactable = false;
		}
	}

	public void ShowMainView(bool imd = false)
	{
		if (imd)
		{
			CanvasGroup orAddComponent = this.GetOrAddComponent<CanvasGroup>();
			orAddComponent.alpha = 1f;
			orAddComponent.interactable = true;
		}
		else
		{
			CanvasGroup orAddComponent2 = this.GetOrAddComponent<CanvasGroup>();
			orAddComponent2.DOFade(1f, 0.25f);
			orAddComponent2.interactable = true;
		}
	}

	public void SetChuanWenRed(bool show)
	{
		chuanwenRed.SetActivate(show);
	}

	public void OnLockCameraButtonClick()
	{
		isLockCamera = !isLockCamera;
		CameraControllerNew.Instance?.LockCameraRotateYAndDistance(isLockCamera);
		m_Button_LockCamera.image.sprite = isLockCameraSp[isLockCamera ? 1 : 0];
	}

	public void ChangeCameraToTargetDistanceDirectly(int index, bool isInit = false)
	{
		currentDistanceIndex = index;
		int num = cameraDistances[currentDistanceIndex];
		CameraControllerNew.Instance?.SetDistance(num, 3f, isInit);
		WorldManager.Instance.m_PlayerVMFreeCamera?.SetTargetScrollScale(num);
		SetCameraDisText();
	}

	public void OnClickChangeCameraDistence()
	{
		if (currentDistanceIndex == cameraDistances.Length - 2)
		{
			MessageBox.Instance.Show(LocalString.mostfardis, delegate
			{
				currentDistanceIndex++;
				if (AppGame.Instance.m_MobileTest)
				{
					GameSaving.Instance.viewDistanceIndex = currentDistanceIndex;
				}
				ChangeCameraToTargetDistanceDirectly(currentDistanceIndex);
			}, confirmBtnOnly: false, LocalString.yes, LocalString.no);
			return;
		}
		currentDistanceIndex++;
		if (currentDistanceIndex >= cameraDistances.Length)
		{
			currentDistanceIndex = 0;
		}
		if (AppGame.Instance.m_MobileTest)
		{
			GameSaving.Instance.viewDistanceIndex = currentDistanceIndex;
		}
		ChangeCameraToTargetDistanceDirectly(currentDistanceIndex);
	}

	public void SetCameraDisText()
	{
		TextMeshProUGUI textMeshProUGUI = m_Button_LockCamera.transform.FindChildCustom<TextMeshProUGUI>("dis");
		if (textMeshProUGUI != null)
		{
			textMeshProUGUI.SetLocalText(string.Format(LocalString.sight, currentDistanceIndex + 1));
		}
	}

	public void RefreshShowOrHideButtons()
	{
		foreach (RectTransform needShowOrHideButton in m_NeedShowOrHideButtons)
		{
			needShowOrHideButton.SetActivate(WorldManager.Instance.m_PlayerEntity.m_ShowOrHideButtons);
		}
		m_NeedShowOrHideButtons[0].SetActivate(WorldManager.Instance.m_PlayerEntity.m_ShowOrHideButtons && AppGame.Instance.CurGameType != GameSaving.GAME_TYPE.GT_DANGMO);
		m_NeedShowOrHideButtons[1].SetActivate(WorldManager.Instance.m_PlayerEntity.m_ShowOrHideButtons && AppGame.Instance.CurGameType != GameSaving.GAME_TYPE.GT_DANGMO);
	}

	public void UnLockXiaYunLu()
	{
	}

	public void HideAll(bool incCenjinBtn = true)
	{
		root.GetComponent<CanvasGroup>().DOFade(0f, 0.3f).SetUpdate(isIndependentUpdate: true);
		hide = true;
		if (incCenjinBtn)
		{
			cenjinRect.SetActivate(active: false);
		}
	}

	public void ShowAll()
	{
		root.GetComponent<CanvasGroup>().DOFade(1f, 0.3f).SetUpdate(isIndependentUpdate: true);
		hide = false;
		cenjinRect.SetActivate(active: true);
	}

	public void ShowFaceViewFromScript()
	{
		FaceSetView obj = MainUILayer.Instance.FindOrElsePushForm(FormType.FaceSetView, "FaceSetView") as FaceSetView;
		obj.SetName = true;
		obj.Show();
	}

	public void OpenMenPaiZongMenView()
	{
		(MainUILayer.Instance.FindOrElsePushForm(FormType.MenPaiView, "MenPaiView") as MenPaiView).OnOpen();
	}

	public void OpenMusicGameView(int group)
	{
		(MainUILayer.Instance.FindOrElsePushForm(FormType.MusicGameView, "MusicGameView") as MusicGameView).OnOpen(group);
	}

	public void OpenBuildView()
	{
		(MainUILayer.Instance.FindOrElsePushForm("BuildView") as BuildView).OnOpen();
	}

	public void EnterQianXingState()
	{
		img_QianXing.SetActivate(active: true);
		btn_Ma.SetActivate(active: false);
	}

	public void ExitQianXingState()
	{
		img_QianXing.SetActivate(active: false);
		btn_Ma.SetActivate(active: true);
	}

	public void ShowQuestHintCursor()
	{
		m_QuestHintCursor.SetActivate(active: true);
	}

	public void HideQuestHintCursor()
	{
		m_QuestHintCursor.SetActivate(active: false);
	}

	public void UpdateQuestHintCursorPos(Vector3 worldPos, QuestHintCursorType questHintCursorType)
	{
		if (((bool)Camera.main && !m_QuestHintCursor.gameObject.activeSelf && PlayerController.Instance != null) || m_QuestHintCursor == null)
		{
			return;
		}
		if (m_QuestHintCursorText == null)
		{
			m_QuestHintCursorText = m_QuestHintCursor.GetComponentInChildren<TextMeshProUGUI>();
		}
		if (m_QuestHintCursorIMG == null)
		{
			m_QuestHintCursorIMG = m_QuestHintCursor.FindChildCustom<Image>("icon");
		}
		if (m_QuestHintCursorIMGBiao == null)
		{
			m_QuestHintCursorIMGBiao = m_QuestHintCursor.FindChildCustom<Image>("iconBiao");
			m_QuestHintCursorIMGBiaoDistance = m_QuestHintCursorIMGBiao.GetComponent<RectTransform>().anchoredPosition.magnitude;
		}
		if (m_QuestHintCursorTitleText == null)
		{
			m_QuestHintCursorTitleText = m_QuestHintCursor.FindChildCustom<TextMeshProUGUI>("titile");
		}
		targetScreenPos = Camera.main.WorldToScreenPoint(worldPos);
		bool flag = false;
		if (targetScreenPos.z < 0f)
		{
			Vector3 vector = worldPos - PlayerController.Instance.Position;
			vector.y = 0f;
			vector.Normalize();
			Vector3 position = (markkk = vector * 1.5f + PlayerController.Instance.Position);
			targetScreenPos = Camera.main.WorldToScreenPoint(position);
			flag = true;
		}
		if (targetScreenPos.magnitude > (float)Screen.width)
		{
			targetScreenPos = targetScreenPos.normalized * Screen.width;
		}
		AppGame.ScreenPointToLocalPointInRectangle(m_QuestHintCursor.parent as RectTransform, targetScreenPos, out var localPoint);
		m_QuestHintCursor.anchoredPosition = localPoint;
		if (Tools.SetUIInScreenEllipse(m_QuestHintCursor, (float)Screen.width * 0.6f, (float)Screen.height * 0.6f, justCheck: true))
		{
			curScreenPos = Vector3.Lerp(curScreenPos, targetScreenPos, 0.3f - 0.2f * Mathf.Clamp(Vector3.Distance(curScreenPos, targetScreenPos), 0f, (float)Screen.width * 0.1f) / ((float)Screen.width * 0.1f));
		}
		else
		{
			curScreenPos = Vector3.Lerp(curScreenPos, targetScreenPos, 0.2f + 0.2f * Mathf.Clamp(Vector3.Distance(curScreenPos, targetScreenPos), 0f, (float)Screen.width * 0.1f) / ((float)Screen.width * 0.1f));
		}
		AppGame.ScreenPointToLocalPointInRectangle(m_QuestHintCursor.parent as RectTransform, curScreenPos, out localPoint);
		m_QuestHintCursor.anchoredPosition = localPoint;
		if (Tools.SetUIInScreenEllipse(m_QuestHintCursor, (float)Screen.width * 0.6f, (float)Screen.height * 0.6f, justCheck: false) || flag)
		{
			m_QuestHintCursorIMGBiao.SetActivate(active: true);
			Vector2 normalized = m_QuestHintCursor.anchoredPosition.normalized;
			m_QuestHintCursorIMGBiao.GetComponent<RectTransform>().anchoredPosition = m_QuestHintCursorIMGBiaoDistance * normalized;
			m_QuestHintCursorIMGBiao.GetComponent<RectTransform>().up = normalized;
		}
		else
		{
			m_QuestHintCursorIMGBiao.SetActivate(active: false);
		}
		if ((bool)m_QuestHintCursorText)
		{
			int num = Mathf.RoundToInt(Vector3.Distance(PlayerController.Instance.Position, worldPos));
			m_QuestHintCursorText.SetLocalText(string.Format(LocalString.step, num));
		}
		if (!m_QuestHintCursorSP.TryGetValue(questHintCursorType, out var value))
		{
			switch (questHintCursorType)
			{
			case QuestHintCursorType.主线:
				value = Tools.GetIconSprite(IconType.IT_MAPICON, "1_zhuxianCursor");
				m_QuestHintCursorSP[questHintCursorType] = value;
				m_QuestHintCursorIMGBiaoSP[questHintCursorType] = Tools.GetIconSprite(IconType.IT_MAPICON, "biaozhuxian");
				break;
			case QuestHintCursorType.支线:
				value = Tools.GetIconSprite(IconType.IT_MAPICON, "1_zhixianCursor");
				m_QuestHintCursorSP[questHintCursorType] = value;
				m_QuestHintCursorIMGBiaoSP[questHintCursorType] = Tools.GetIconSprite(IconType.IT_MAPICON, "biaozhixian");
				break;
			case QuestHintCursorType.奇遇:
			case QuestHintCursorType.江湖故事:
				value = Tools.GetIconSprite(IconType.IT_MAPICON, "1_qiyuCursor");
				m_QuestHintCursorSP[questHintCursorType] = value;
				m_QuestHintCursorIMGBiaoSP[questHintCursorType] = Tools.GetIconSprite(IconType.IT_MAPICON, "biaoqiyu");
				break;
			case QuestHintCursorType.悬赏:
				value = Tools.GetIconSprite(IconType.IT_MAPICON, "1_xuanshangCursor");
				m_QuestHintCursorSP[questHintCursorType] = value;
				m_QuestHintCursorIMGBiaoSP[questHintCursorType] = Tools.GetIconSprite(IconType.IT_MAPICON, "biaoxuanshang");
				break;
			case QuestHintCursorType.委托:
				value = Tools.GetIconSprite(IconType.IT_MAPICON, "1_weituoCursor");
				m_QuestHintCursorSP[questHintCursorType] = value;
				m_QuestHintCursorIMGBiaoSP[questHintCursorType] = Tools.GetIconSprite(IconType.IT_MAPICON, "biaoweituo");
				break;
			case QuestHintCursorType.修炼点:
				value = Tools.GetIconSprite(IconType.IT_MAPICON, "1_dazuoCursor");
				m_QuestHintCursorSP[questHintCursorType] = value;
				m_QuestHintCursorIMGBiaoSP[questHintCursorType] = Tools.GetIconSprite(IconType.IT_MAPICON, "biaozidingyi");
				break;
			}
		}
		if (m_QuestHintCursorIMGBiaoSP.TryGetValue(questHintCursorType, out var value2))
		{
			if ((bool)m_QuestHintCursorIMGBiao && m_QuestHintCursorIMGBiao.gameObject.activeSelf && value2 != null && value2 != m_QuestHintCursorIMGBiao.sprite)
			{
				m_QuestHintCursorIMGBiao.sprite = value2;
			}
			switch (questHintCursorType)
			{
			case QuestHintCursorType.主线:
				if (!m_QuestHintCursorTitleText.text.Equals(LocalString.main))
				{
					m_QuestHintCursorTitleText.SetLocalText(LocalString.main);
					ColorUtility.TryParseHtmlString("#ffd145", out var color6);
					m_QuestHintCursorTitleText.color = color6;
				}
				break;
			case QuestHintCursorType.支线:
				if (!m_QuestHintCursorTitleText.text.Equals(LocalString.branch))
				{
					m_QuestHintCursorTitleText.SetLocalText(LocalString.branch);
					ColorUtility.TryParseHtmlString("#73e688", out var color2);
					m_QuestHintCursorTitleText.color = color2;
				}
				break;
			case QuestHintCursorType.奇遇:
				if (!m_QuestHintCursorTitleText.text.Equals(LocalString.strange))
				{
					m_QuestHintCursorTitleText.SetLocalText(LocalString.strange);
					ColorUtility.TryParseHtmlString("#f077bb", out var color4);
					m_QuestHintCursorTitleText.color = color4;
				}
				break;
			case QuestHintCursorType.悬赏:
				if (!m_QuestHintCursorTitleText.text.Equals(LocalString.bonus))
				{
					m_QuestHintCursorTitleText.SetLocalText(LocalString.bonus);
					ColorUtility.TryParseHtmlString("#df76ff", out var color7);
					m_QuestHintCursorTitleText.color = color7;
				}
				break;
			case QuestHintCursorType.委托:
				if (!m_QuestHintCursorTitleText.text.Equals(LocalString.enstru))
				{
					m_QuestHintCursorTitleText.SetLocalText(LocalString.enstru);
					ColorUtility.TryParseHtmlString("#53bff7", out var color5);
					m_QuestHintCursorTitleText.color = color5;
				}
				break;
			case QuestHintCursorType.江湖故事:
				if (!m_QuestHintCursorTitleText.text.Equals(LocalString.Jianghu))
				{
					m_QuestHintCursorTitleText.SetLocalText(LocalString.Jianghu);
					ColorUtility.TryParseHtmlString("#f077bb", out var color3);
					m_QuestHintCursorTitleText.color = color3;
				}
				break;
			case QuestHintCursorType.修炼点:
				if (!m_QuestHintCursorTitleText.text.Equals(LocalString.tags_xiulian))
				{
					m_QuestHintCursorTitleText.SetLocalText(LocalString.tags_xiulian);
					ColorUtility.TryParseHtmlString("#ffffff", out var color);
					m_QuestHintCursorTitleText.color = color;
				}
				break;
			}
		}
		if ((bool)m_QuestHintCursorIMG && value != null && value != m_QuestHintCursorIMG.sprite)
		{
			m_QuestHintCursorIMG.sprite = value;
		}
	}

	private void OnDrawGizmos()
	{
		Gizmos.DrawSphere(markkk, 1f);
	}
}
