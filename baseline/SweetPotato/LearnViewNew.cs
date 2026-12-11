using System;
using System.Collections.Generic;
using DG.Tweening;
using SweetPotato.ExcaliburView.ExcaliburSystem.LearnViewNew;
using TMPro;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

namespace SweetPotato;

public class LearnViewNew : Form
{
	public static LearnViewNew Instance;

	public RectTransform m_ToggleGroup;

	[SerializeField]
	private Toggle[] toggles;

	[SerializeField]
	private GameObject[] gos_Learn;

	public Transform m_PartRoot;

	public JingMaiGraphView m_jingmaiGraphView;

	public JingMaiGraphViewNew m_JingMaiGraphViewNew;

	public JingJiePartView m_JingJiePartView;

	public SpellEditView m_spellEditView;

	public LianZhaoPartView m_LianZhaoPartView;

	public TeJiPartView m_TeJiPartView;

	public PlayerRelationView m_PlayerRelationView;

	public PlayerExperienceView m_PlayerExperienceView;

	public QingGongPartView m_QingGongPartView;

	public RoleBag m_RoleBag;

	private MyToggleGroup m_MyToggleGroup;

	public RecruitedTeamPartView recruitedTeamPart;

	private float teamPartPosX;

	[HideInInspector]
	public PlayerAttriAndBagView m_AttriAndBagView;

	private TextMeshProUGUI[] txts_TogText;

	private Transform roleTrans;

	private Image roleImg;

	[SerializeField]
	private Transform[] roleImagePos = new Transform[10];

	public Action m_OnClose;

	[HideInInspector]
	public bool m_IsYingDao;

	public Button btn_Close;

	public Image tip1;

	public Image tip2;

	public GameObject txt_tip;

	private int clickedToggleIndex;

	public Image[] shoubingLRTip;

	public Image beibaoBg;

	public Image wanzongBg;

	public bool isShowNpc;

	public NpcEntity npcEntity;

	[HideInInspector]
	public GameObject RTT_0;

	[HideInInspector]
	public Grid grid;

	[HideInInspector]
	public NormalGridMap normalGridMap;

	[HideInInspector]
	public Tilemap tilemapRange;

	[HideInInspector]
	public Camera rttCamera;

	public GameObject go_Source;

	public Canvas canvas_Source;

	public TextMeshProUGUI txt_SourceName;

	public Image img_SourceIcon;

	public TextMeshProUGUI txt_SourceNum;

	public Sprite[] sp_Source;

	private bool preActive;

	public bool isPreOpen;

	public int CanvasSorting
	{
		get
		{
			Canvas component = GetComponent<Canvas>();
			if (component == null)
			{
				return -1;
			}
			return component.sortingOrder;
		}
	}

	protected override void Awake()
	{
		base.Awake();
		SetRTTParamCount(1);
		Instance = this;
		roleTrans = base.transform.GetChildComponentRecursively<Transform>("RoleImage");
		roleImg = roleTrans.GetComponent<Image>();
		txts_TogText = new TextMeshProUGUI[toggles.Length];
		for (int i = 0; i < toggles.Length; i++)
		{
			toggles[i].onValueChanged.RemoveAllListeners();
			toggles[i].onValueChanged.AddListener(OnToggleValueChange);
			txts_TogText[i] = toggles[i].transform.GetChildComponentRecursively<TextMeshProUGUI>("Text");
		}
		m_AttriAndBagView = base.transform.GetChildComponentRecursively<PlayerAttriAndBagView>("Role");
		RefreshRole();
		openCloseBtn[0]?.onClick.AddListener(delegate
		{
			OnClickClose();
		});
		m_MyToggleGroup = m_ToggleGroup.GetComponent<MyToggleGroup>();
		BaseGridMap.PreLoadPool();
		teamPartPosX = recruitedTeamPart.GetComponent<RectTransform>().anchoredPosition.x;
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		WorldManager.Instance.FreezeTime();
		preActive = WorldManager.Instance.m_TodParent.activeInHierarchy;
		if (preActive)
		{
			WorldManager.Instance.SetTodEnable(enable: false);
		}
		ShowOrHideToggles();
		isShowNpc = false;
		npcEntity = null;
		if (m_SelectablePanel.m_SelectableMenuKeys != null)
		{
			SelectableMenuKey[] selectableMenuKeys = m_SelectablePanel.m_SelectableMenuKeys;
			foreach (SelectableMenuKey obj in selectableMenuKeys)
			{
				obj.isForceFocus = true;
				obj?.OnFocus(isFocus: true);
			}
		}
		CameraControllerNew.Instance.SceneHide(isHide: true);
	}

	protected override void Update()
	{
		base.Update();
		SwitchTip(!WorldManager.Instance.IsShouBing());
		if (m_MyToggleGroup != null)
		{
			m_MyToggleGroup.CanKeyEvent = !m_IsYingDao;
		}
	}

	public override bool ProcessEscKey()
	{
		if (m_PlayerRelationView != null && m_PlayerRelationView.gameObject.activeSelf)
		{
			if (m_PlayerRelationView.ProcessEscKey())
			{
				return true;
			}
		}
		else if (m_spellEditView != null && m_spellEditView.gameObject.activeSelf)
		{
			if (m_spellEditView.ProcessEscKey())
			{
				return true;
			}
		}
		else if (m_jingmaiGraphView != null && m_jingmaiGraphView.gameObject.activeSelf)
		{
			if (m_jingmaiGraphView.ProcessEscKey())
			{
				return true;
			}
		}
		else if (m_JingMaiGraphViewNew != null && m_JingMaiGraphViewNew.gameObject.activeSelf)
		{
			if (m_JingMaiGraphViewNew.ProcessEscKey())
			{
				return true;
			}
		}
		else if (m_QingGongPartView != null && m_QingGongPartView.gameObject.activeSelf)
		{
			if (m_QingGongPartView.ProcessEscKey())
			{
				return true;
			}
		}
		else if (m_LianZhaoPartView != null && m_LianZhaoPartView.gameObject.activeSelf)
		{
			if (m_LianZhaoPartView.ProcessEscKey())
			{
				return true;
			}
		}
		else if (m_PlayerRelationView != null && m_PlayerRelationView.gameObject.activeSelf)
		{
			if (m_PlayerRelationView.ProcessEscKey())
			{
				return true;
			}
		}
		else if (m_AttriAndBagView != null && m_AttriAndBagView.gameObject.activeSelf && m_AttriAndBagView.ProcessEscKey())
		{
			return true;
		}
		OnClickClose();
		return true;
	}

	public override bool ProcessMenuKey(MenuKeyPairMode bigMenu, int dir)
	{
		if (bigMenu == MenuKeyPairMode.BIGMENU_KEY && m_SelectablePanel != null)
		{
			return m_SelectablePanel.ProcessMenuKey(bigMenu, dir);
		}
		SelectablePanel selectablePanel = Selectable.Top();
		if (selectablePanel != null && selectablePanel.ProcessMenuKey(bigMenu, dir))
		{
			return true;
		}
		selectablePanel = m_SelectablePanel;
		if (selectablePanel != null)
		{
			return selectablePanel.ProcessMenuKey(bigMenu, dir);
		}
		return false;
	}

	public override bool ProcessSelectableKey(SelectableKeyCode code)
	{
		SelectablePanel selectablePanel = Selectable.Top();
		if (selectablePanel != null && selectablePanel.ProcessSelectableKey(code))
		{
			return true;
		}
		return false;
	}

	public override void Close()
	{
		base.Close();
		WorldManager.Instance.UnFreezeTime();
		if (preActive)
		{
			WorldManager.Instance.SetTodEnable(enable: true);
		}
		m_OnClose?.Invoke();
	}

	public void OnDestroy()
	{
		Instance = null;
	}

	private void SwitchTip(bool isKey = true)
	{
		if (!AppGame.Instance.m_MobileTest)
		{
			tip1.SetActivate(isKey);
			tip2.SetActivate(!isKey);
			txt_tip.SetActivate(!isKey);
			for (int i = 0; i < shoubingLRTip.Length; i++)
			{
				shoubingLRTip[i].SetActivate(active: false);
			}
		}
	}

	public void PreOpenAllView()
	{
		CanvasGroup orAddComponent = base.transform.GetOrAddComponent<CanvasGroup>();
		orAddComponent.alpha = 0f;
		CloseAllPartView();
		orAddComponent.alpha = 1f;
		if (m_RoleBag != null)
		{
			m_RoleBag.isSeen = false;
		}
	}

	public void ShowOrHideTeamView(bool result)
	{
		recruitedTeamPart.SetActivate(result);
	}

	public void ShowOrHideResource(bool isShow, AttriType attriType = AttriType.XiuWei, int sortingOrder = -1)
	{
		if (AppGame.Instance.m_MobileTest)
		{
			if (!isShow)
			{
				go_Source.SetActivate(active: false);
				return;
			}
			go_Source.SetActivate(active: true);
			RefreshResourceNum(attriType, sortingOrder);
		}
	}

	public void RefreshResourceNum(AttriType attriType, int sortingOrder = -1)
	{
		if (AppGame.Instance.m_MobileTest)
		{
			float num = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(attriType);
			string text = "";
			txt_SourceName.SetLocalText(LocalStringArray.m_AttrName[(int)attriType]);
			img_SourceIcon.sprite = sp_Source[(attriType != AttriType.XiuWei) ? 1u : 0u];
			txt_SourceNum.SetLocalText(text.Equals(string.Empty) ? num.ToString() : (num.ToString("0.#") + text));
			if (sortingOrder == -1)
			{
				canvas_Source.sortingOrder = CanvasSorting + 1;
			}
			else
			{
				canvas_Source.sortingOrder = sortingOrder + 1;
			}
		}
	}

	public void SetTeamPos(bool isShow)
	{
		if (AppGame.Instance.m_MobileTest)
		{
			RectTransform component = recruitedTeamPart.transform.GetComponent<RectTransform>();
			component.anchoredPosition = new Vector2(isShow ? teamPartPosX : (0f - teamPartPosX), component.anchoredPosition.y);
		}
	}

	public void ShowCloseBtn(bool isShow)
	{
		if (AppGame.Instance.m_MobileTest)
		{
			btn_Close.SetActivate(isShow);
		}
	}

	private void OnToggleValueChange(bool isOn)
	{
		CloseBagTip();
		ShowOrHideTeamView(result: true);
		SetTeamPos(isShow: true);
		beibaoBg.SetActivate(active: false);
		wanzongBg.SetActivate(active: false);
		if ((JingMaiGraphView.Instance != null && JingMaiGraphView.Instance.yindao) || (m_AttriAndBagView != null && m_AttriAndBagView.attriPart != null && m_AttriAndBagView.attriPart.yindao) || (m_spellEditView != null && m_spellEditView.yindao) || (m_LianZhaoPartView != null && m_LianZhaoPartView.yindao) || !isOn)
		{
			return;
		}
		m_PartRoot.SetActivate(active: true);
		if (PlayerAttriAndBagView.Instance != null)
		{
			PlayerAttriAndBagView.Instance.isLearnViewNewOpen = true;
		}
		base.transform.GetOrAddComponent<CanvasGroup>().alpha = 1f;
		for (int i = 0; i < toggles.Length; i++)
		{
			Color color2;
			if (toggles[i].isOn)
			{
				if (ColorUtility.TryParseHtmlString("#141313", out var color))
				{
					txts_TogText[i].color = color;
				}
			}
			else if (ColorUtility.TryParseHtmlString("#a1a1a1", out color2))
			{
				txts_TogText[i].color = color2;
			}
		}
		int num = -1;
		for (int j = 0; j < toggles.Length; j++)
		{
			if (toggles[j].isOn)
			{
				num = j;
				break;
			}
		}
		clickedToggleIndex = num;
		if (num == -1)
		{
			return;
		}
		MoveRole(num);
		ShowOrHideResource(isShow: false);
		switch (num)
		{
		case 0:
			CloseAllPartView(m_AttriAndBagView);
			if (m_AttriAndBagView == null)
			{
				m_AttriAndBagView = CreatePart<PlayerAttriAndBagView>("Role", m_PartRoot);
			}
			if (m_AttriAndBagView != null)
			{
				m_AttriAndBagView.GetComponent<RectTransform>().sizeDelta = Vector2.zero;
				m_AttriAndBagView.OnInit(initializeAttri: true);
				m_RoleBag = m_AttriAndBagView.transform.FindChildCustom<RoleBag>();
				m_RoleBag?.OnClose();
				m_AttriAndBagView.OpenRoleMain();
			}
			break;
		case 1:
			CloseAllPartView(m_AttriAndBagView);
			if (m_AttriAndBagView == null)
			{
				m_AttriAndBagView = CreatePart<PlayerAttriAndBagView>("Role", m_PartRoot);
			}
			if (m_AttriAndBagView != null)
			{
				m_AttriAndBagView.GetComponent<RectTransform>().sizeDelta = Vector2.zero;
				m_AttriAndBagView.OnInit(initializeAttri: false);
				m_RoleBag = m_AttriAndBagView.transform.FindChildCustom<RoleBag>();
				m_RoleBag?.OnOpen();
				beibaoBg.SetActivate(active: true);
			}
			break;
		case 2:
			CloseAllPartView(m_JingJiePartView);
			if (m_JingJiePartView == null)
			{
				m_JingJiePartView = CreatePart<JingJiePartView>("jingjiePartNew", m_PartRoot);
			}
			if (m_JingJiePartView != null)
			{
				m_JingJiePartView.GetComponent<RectTransform>().sizeDelta = Vector2.zero;
				m_JingJiePartView.OnOpen();
			}
			ShowOrHideResource(isShow: true);
			break;
		case 3:
			if (AppGame.Instance.UseNewJingMaiSystem)
			{
				CloseAllPartView(m_JingMaiGraphViewNew);
				if (m_JingMaiGraphViewNew == null)
				{
					m_JingMaiGraphViewNew = CreatePart<JingMaiGraphViewNew>("JingMaiGraphViewNew", m_PartRoot);
				}
				if (m_JingMaiGraphViewNew != null)
				{
					m_JingMaiGraphViewNew.GetComponent<RectTransform>().sizeDelta = Vector2.zero;
					m_JingMaiGraphViewNew.OnOpen();
				}
			}
			else
			{
				CloseAllPartView(m_jingmaiGraphView);
				if (m_jingmaiGraphView == null)
				{
					m_jingmaiGraphView = CreatePart<JingMaiGraphView>("jingmaiPartNew", m_PartRoot);
				}
				if (m_jingmaiGraphView != null)
				{
					m_jingmaiGraphView.GetComponent<RectTransform>().sizeDelta = Vector2.zero;
					m_jingmaiGraphView.OnOpen();
				}
			}
			ShowOrHideResource(isShow: true);
			break;
		case 4:
			CloseAllPartView(m_spellEditView);
			if (m_spellEditView == null)
			{
				m_spellEditView = CreatePart<SpellEditView>("SpellEditPartNew", m_PartRoot);
			}
			if (m_spellEditView != null)
			{
				m_spellEditView.GetComponent<RectTransform>().sizeDelta = Vector2.zero;
				m_spellEditView.OnOpen();
			}
			break;
		case 5:
			CloseAllPartView(m_LianZhaoPartView);
			if (m_LianZhaoPartView == null)
			{
				m_LianZhaoPartView = CreatePart<LianZhaoPartView>("lianzhaoeditPartNewNew", m_PartRoot);
			}
			if (m_LianZhaoPartView != null)
			{
				m_LianZhaoPartView.GetComponent<RectTransform>().sizeDelta = Vector2.zero;
				m_LianZhaoPartView.OnOpen();
				wanzongBg.SetActivate(!AppGame.Instance.m_MobileTest);
				ShowOrHideTeamView(result: false);
			}
			ShowOrHideResource(isShow: true, AttriType.GanWu);
			break;
		case 6:
			CloseAllPartView(m_TeJiPartView);
			if (m_TeJiPartView != null)
			{
				m_TeJiPartView.OnOpen();
				break;
			}
			m_TeJiPartView = CreatePart<TeJiPartView>("tejipart", m_PartRoot);
			m_TeJiPartView?.OnOpen();
			break;
		case 7:
			CloseAllPartView(m_PlayerRelationView);
			if (m_PlayerRelationView == null)
			{
				m_PlayerRelationView = CreatePart<PlayerRelationView>("PlayerRelationPart", m_PartRoot);
			}
			if (m_PlayerRelationView != null)
			{
				m_PlayerRelationView.GetComponent<RectTransform>().sizeDelta = Vector2.zero;
				m_PlayerRelationView.OnOpen();
			}
			break;
		case 8:
			CloseAllPartView(m_PlayerExperienceView);
			if (m_PlayerExperienceView == null)
			{
				m_PlayerExperienceView = CreatePart<PlayerExperienceView>("PlayerExperiencePart", m_PartRoot);
			}
			if (m_PlayerExperienceView != null)
			{
				m_PlayerExperienceView.GetComponent<RectTransform>().sizeDelta = Vector2.zero;
				m_PlayerExperienceView.OnOpen();
			}
			break;
		case 9:
			CloseAllPartView(m_QingGongPartView);
			if (m_QingGongPartView == null)
			{
				m_QingGongPartView = CreatePart<QingGongPartView>("qinggongPart", m_PartRoot);
			}
			if (m_QingGongPartView != null)
			{
				m_QingGongPartView.GetComponent<RectTransform>().sizeDelta = Vector2.zero;
				m_QingGongPartView.OnOpen();
				ShowOrHideTeamView(result: false);
			}
			ShowOrHideResource(isShow: true, AttriType.GanWu);
			break;
		}
	}

	private T CreatePart<T>(string partName, Transform parent = null)
	{
		string prefabName = "Prefab/Prefab_Ex/LearnViewNew" + (AppGame.Instance.m_MobileTest ? "_mobile" : "") + "/" + partName;
		UnityEngine.Object subGui = ResourceManager.Instance.GetSubGui(prefabName);
		if (subGui != null)
		{
			return (UnityEngine.Object.Instantiate(subGui, parent) as GameObject).GetComponent<T>();
		}
		return default(T);
	}

	protected override void OnClose()
	{
		clickedToggleIndex = -1;
		isShowNpc = false;
		npcEntity = null;
		FormManager.Instance.ForcePopForm(this);
		CloseAllPartView();
		base.OnClose();
		CameraControllerNew.Instance.SceneHide(isHide: false);
	}

	public void OnClickRole()
	{
		if (!toggles[0].isOn)
		{
			SwitchOffToggle();
			toggles[0].isOn = true;
		}
	}

	public void OnClickBag()
	{
		if (!toggles[1].isOn)
		{
			SwitchOffToggle();
			toggles[1].isOn = true;
		}
	}

	public void OnClickJingJie()
	{
		SwitchOffToggle();
		toggles[2].isOn = true;
	}

	public void OnClickJingMai()
	{
		SwitchOffToggle();
		toggles[3].isOn = true;
	}

	public void OnClickSpell()
	{
		SwitchOffToggle();
		if (AppGame.Instance.m_MobileTest)
		{
			OpenSpellView();
		}
		else
		{
			toggles[4].isOn = true;
		}
	}

	public void OnClickLianZhao()
	{
		SwitchOffToggle();
		toggles[5].isOn = true;
	}

	public void OnClickTeJi()
	{
		SwitchOffToggle();
		toggles[6].isOn = true;
	}

	public void OnClickRelation()
	{
		SwitchOffToggle();
		toggles[7].isOn = true;
	}

	public void OnClickExperience()
	{
		SwitchOffToggle();
		toggles[8].isOn = true;
	}

	public void OnClickQingGong()
	{
		SwitchOffToggle();
		toggles[9].isOn = true;
	}

	private void SwitchOffToggle()
	{
		for (int i = 0; i < toggles.Length; i++)
		{
			toggles[i].SetIsOnWithoutNotify(value: false);
		}
		CloseAllPartView();
	}

	private void CloseAllPartView(UnityEngine.Object excludeObj = null)
	{
		CommonTipView commonTipView = FormManager.Instance.GetForm(FormType.FORM_TYPE_COMMON_TIP_VIEW) as CommonTipView;
		if (commonTipView != null)
		{
			commonTipView.CloseAllTips();
		}
		Form.SafeClose(FormType.FORM_TYPE_MIJIBOOK);
		if (m_RoleBag != null && excludeObj != m_RoleBag)
		{
			m_RoleBag.OnClose();
			m_RoleBag = null;
		}
		if (m_jingmaiGraphView != null && excludeObj != m_jingmaiGraphView)
		{
			m_jingmaiGraphView.OnClose();
			m_jingmaiGraphView = null;
		}
		if (m_JingMaiGraphViewNew != null && excludeObj != m_JingMaiGraphViewNew)
		{
			m_JingMaiGraphViewNew.OnClose();
			m_JingMaiGraphViewNew = null;
		}
		if (m_JingJiePartView != null && excludeObj != m_JingJiePartView)
		{
			m_JingJiePartView.OnClose();
			m_JingJiePartView = null;
		}
		if (m_spellEditView != null && excludeObj != m_spellEditView)
		{
			m_spellEditView.OnClose();
			m_spellEditView = null;
		}
		if (m_LianZhaoPartView != null && excludeObj != m_LianZhaoPartView)
		{
			m_LianZhaoPartView.OnClose();
			m_LianZhaoPartView = null;
		}
		if (m_TeJiPartView != null && excludeObj != m_TeJiPartView)
		{
			m_TeJiPartView.OnClose();
			m_TeJiPartView = null;
		}
		if (m_PlayerRelationView != null && excludeObj != m_PlayerRelationView)
		{
			m_PlayerRelationView.OnClose();
			m_PlayerRelationView = null;
		}
		if (m_PlayerExperienceView != null && excludeObj != m_PlayerExperienceView)
		{
			m_PlayerExperienceView.OnClose();
			m_PlayerExperienceView = null;
		}
		if (m_AttriAndBagView != null && excludeObj != m_AttriAndBagView)
		{
			m_AttriAndBagView.OnClose();
			m_AttriAndBagView = null;
		}
		if (m_QingGongPartView != null && excludeObj != m_QingGongPartView)
		{
			m_QingGongPartView.OnClose();
			m_QingGongPartView = null;
		}
		m_AttriAndBagView?.CloseMain();
	}

	public void OnClickClose()
	{
		if ((JingMaiGraphView.Instance != null && JingMaiGraphView.Instance.yindao) || (m_AttriAndBagView != null && m_AttriAndBagView.attriPart != null && m_AttriAndBagView.attriPart.yindao) || (m_LianZhaoPartView != null && m_LianZhaoPartView.yindao) || (m_spellEditView != null && m_spellEditView.yindao))
		{
			return;
		}
		if (AppGame.Instance.m_MobileTest)
		{
			if (m_spellEditView != null)
			{
				m_spellEditView.OnClose();
				SwitchOffToggle();
				OnClickRole();
				return;
			}
			if ((toggles[0].isOn && m_AttriAndBagView.ExitSecondView()) || (toggles[5].isOn && m_LianZhaoPartView.SafeClose()))
			{
				return;
			}
		}
		Form.SafeClose(FormType.FORM_TYPE_COMMON_TIP_VIEW);
		SafeClose();
		if (PlayerAttriAndBagView.Instance != null)
		{
			PlayerAttriAndBagView.Instance.isLearnViewNewOpen = false;
		}
	}

	public override bool SafeClose()
	{
		if (m_IsYingDao || (m_spellEditView != null && m_spellEditView.isCanwu))
		{
			return true;
		}
		if (CommonTipView.Instance.IsPopInfoOpening())
		{
			return true;
		}
		if (TianGongTuView.Instance != null && TianGongTuView.Instance.gameObject.activeInHierarchy)
		{
			return true;
		}
		WeaponTransformView weaponTransformView = FormManager.Instance.Find("WeaponTransformView") as WeaponTransformView;
		if (weaponTransformView != null)
		{
			weaponTransformView.OnClickClose();
		}
		if (!Form.SafeClose(FormType.FORM_TYPE_COMMON_TIP_VIEW))
		{
			MiJiBookView miJiBookView = FormManager.Instance.Find("MiJiBookView") as MiJiBookView;
			if (miJiBookView != null)
			{
				miJiBookView.OnClickClose();
			}
			else
			{
				if (!base.SafeClose())
				{
					Close();
				}
				if (m_RoleBag != null && m_RoleBag.isSeen)
				{
					m_RoleBag.m_RoleBagItemListAdapter.SetAllIsNotNewAdd();
				}
			}
		}
		else
		{
			MiJiBookView miJiBookView2 = FormManager.Instance.Find("MiJiBookView") as MiJiBookView;
			if (miJiBookView2 != null)
			{
				miJiBookView2.OnClickClose();
			}
			else
			{
				if (!base.SafeClose())
				{
					Close();
				}
				if (m_RoleBag != null && m_RoleBag.isSeen)
				{
					m_RoleBag.m_RoleBagItemListAdapter.SetAllIsNotNewAdd();
				}
			}
		}
		return true;
	}

	protected override bool OnMPEventHandler(MPEventArgs args)
	{
		if (base.OnMPEventHandler(args))
		{
			switch (args.Type)
			{
			case MPETypes.ITEMDETIALEQUIPUSEBTNCLICK:
				RefreshRole();
				break;
			case MPETypes.Switch_Teammate:
				CloseBagTip();
				SwitchTeammate();
				break;
			}
			return true;
		}
		return false;
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_LEARN_NEW;
	}

	private void RefreshRole()
	{
		if (WorldManager.Instance.m_PlayerEntity == null)
		{
			return;
		}
		string empty = string.Empty;
		empty = ((!Instance.isShowNpc) ? $"{-WorldManager.Instance.m_PlayerEntity.guid}_{WorldManager.Instance.m_PlayerEntity.modelClothesId}" : npcEntity.GetHeadIcon().ToString());
		Sprite iconSprite = Tools.GetIconSprite(IconType.IT_NPCPortrait, empty);
		if (iconSprite != null)
		{
			roleImg.sprite = iconSprite;
			if (!AppGame.Instance.m_MobileTest)
			{
				roleImg.SetNativeSize();
			}
		}
	}

	private void MoveRole(int index)
	{
		RefreshRole();
		if (index >= 0 && index < roleImagePos.Length)
		{
			roleTrans.SetActivate(roleImagePos[index] != null && index != 1);
			if (roleImagePos[index] != null)
			{
				roleTrans.DOLocalMoveX(roleImagePos[index].localPosition.x, 0.35f).SetUpdate(isIndependentUpdate: true);
			}
		}
	}

	private new void OnDisable()
	{
		if (MainViewSettings.X_Instance != null)
		{
			for (int i = 0; i < MainViewSettings.X_Instance.LearnType.Count; i++)
			{
				MainViewSettings.X_Instance.RemoveCurUIType(MainViewSettings.X_Instance.LearnType[i]);
			}
		}
		for (int j = 0; j < toggles.Length; j++)
		{
			toggles[j].SetIsOnWithoutNotify(value: false);
		}
		if (roleImg.sprite != null)
		{
			Resources.UnloadAsset(roleImg.sprite);
			roleImg.sprite = null;
		}
	}

	private void ShowOrHideToggles()
	{
		if (WorldManager.Instance?.m_PlayerEntity != null)
		{
			List<int> list = new List<int> { 2, 3, 4, 5, 7, 8, 9 };
			for (int i = 0; i < toggles.Length; i++)
			{
				if (list.Contains(i))
				{
					toggles[i].SetActivate(WorldManager.Instance.m_PlayerEntity.m_ShowOrHideButtons);
				}
			}
			list.Clear();
			if (WorldManager.Instance.m_PlayerEntity.m_ShowWuXueButton)
			{
				list.Add(4);
			}
			for (int j = 0; j < toggles.Length; j++)
			{
				if (list.Contains(j))
				{
					toggles[j].SetActivate(active: true);
				}
			}
		}
		if (isShowNpc)
		{
			toggles[5].SetActivate(active: false);
			toggles[9].SetActivate(active: false);
		}
		if (AppGame.Instance.m_MobileTest)
		{
			toggles[4].SetActivate(active: false);
		}
	}

	private void SwitchTeammate()
	{
		toggles[5].SetActivate(!isShowNpc);
		toggles[9].SetActivate(!isShowNpc);
		RefreshRole();
		if (m_RoleBag != null && m_RoleBag.gameObject.activeSelf)
		{
			m_RoleBag.RefreshBag();
		}
		if (m_JingJiePartView != null && m_JingJiePartView.gameObject.activeSelf)
		{
			m_JingJiePartView.Refresh();
		}
		if (m_jingmaiGraphView != null && m_jingmaiGraphView.gameObject.activeSelf)
		{
			if (m_jingmaiGraphView.m_JingmaiEditView.gameObject.activeInHierarchy && m_jingmaiGraphView.m_JingmaiEditView.oldTargetNpcEntity != m_jingmaiGraphView.m_JingmaiEditView.targetNpcEntity)
			{
				bool flag = Instance.isShowNpc;
				NpcEntity npcEntity = Instance.npcEntity;
				Instance.isShowNpc = m_jingmaiGraphView.m_JingmaiEditView.oldTargetNpcEntity != null;
				Instance.npcEntity = m_jingmaiGraphView.m_JingmaiEditView.oldTargetNpcEntity;
				m_jingmaiGraphView.OnCloseEdit();
				Instance.isShowNpc = flag;
				Instance.npcEntity = npcEntity;
				m_jingmaiGraphView.OnClickEdit();
			}
			m_jingmaiGraphView.RefreshView();
		}
		if (AppGame.Instance.m_MobileTest && toggles[0].isOn)
		{
			if (PlayerAttriAndBagView.Instance != null)
			{
				PlayerAttriAndBagView.Instance.CloseWuQiYuShe();
			}
			m_AttriAndBagView?.OpenRoleMain();
		}
	}

	public void ShowToggleGroup(bool show)
	{
		m_ToggleGroup.SetActivate(show);
	}

	public void ShowRoleImg(bool show)
	{
		roleImg.SetActivate(show);
	}

	public void MoveRole(bool fromGrowth)
	{
		if (AppGame.Instance.m_MobileTest)
		{
			if (fromGrowth)
			{
				roleTrans.DOLocalMoveX(460f, 0.35f).SetUpdate(isIndependentUpdate: true);
			}
			else
			{
				roleTrans.DOLocalMoveX(80f, 0.35f).SetUpdate(isIndependentUpdate: true);
			}
		}
	}

	private void CloseBagTip()
	{
		if (BagTipView.Instance != null)
		{
			BagTipView.Instance.CloseBag();
		}
	}

	public void OpenSpellView()
	{
		CloseAllPartView();
		ShowToggleGroup(show: false);
		MoveRole(fromGrowth: false);
		ShowRoleImg(show: false);
		if (m_spellEditView == null)
		{
			m_spellEditView = CreatePart<SpellEditView>("SpellEditPartNew", m_PartRoot);
		}
		if (m_spellEditView != null)
		{
			m_spellEditView.GetComponent<RectTransform>().sizeDelta = Vector2.zero;
			m_spellEditView.OnOpen();
		}
	}
}
