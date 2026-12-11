using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using DG.Tweening;
using Excalibur;
using Steamworks;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainViewSettings : SelectablePanelHolder
{
	private static MainViewSettings _instance;

	[SerializeField]
	private float fadeTime = 0.25f;

	[SerializeField]
	private float scaleTime = 0.15f;

	[SerializeField]
	private float scaleReverseTime = 0.075f;

	[SerializeField]
	private float maxScale = 1.3f;

	[SerializeField]
	private CanvasGroup cgp_Node;

	[SerializeField]
	private RectTransform[] rtfs_Button;

	public List<RectTransform> needHideButtons = new List<RectTransform>();

	public RectTransform wuxueButton;

	public List<Vector2> hideShowedButtonsPos = new List<Vector2>();

	public List<RectTransform> hideShowedButtons = new List<RectTransform>();

	private List<Vector2> hideShowedButtonsOriginPos = new List<Vector2>();

	public bool m_DisableInput;

	public List<CurUIType> curUIType = new List<CurUIType>();

	public CurUIOtherType curUIOtherType;

	public List<CurUIType> LearnType = new List<CurUIType>
	{
		CurUIType.Character,
		CurUIType.Bag,
		CurUIType.JingJie,
		CurUIType.JingMai,
		CurUIType.WuXue,
		CurUIType.WanZong,
		CurUIType.Relation,
		CurUIType.JingLi,
		CurUIType.QingGong
	};

	public List<CurUIType> InteractType = new List<CurUIType>
	{
		CurUIType.Show,
		CurUIType.WashIntensify,
		CurUIType.Repair,
		CurUIType.Shop,
		CurUIType.Fabrication
	};

	public bool isAnim;

	[SerializeField]
	private TextMeshProUGUI txt_Ganwu;

	[SerializeField]
	private TextMeshProUGUI txt_Money;

	[SerializeField]
	private TextMeshProUGUI txt_Xiuwei;

	[SerializeField]
	private TextMeshProUGUI txt_Vigor;

	[SerializeField]
	private TextMeshProUGUI txt_DaoDe;

	[SerializeField]
	private RectTransform m_Bg;

	[SerializeField]
	private GameObject go_Tip;

	[SerializeField]
	private TextMeshProUGUI txt_Tip;

	[SerializeField]
	private GameObject[] go_LeftBtns;

	[SerializeField]
	private XOtherTool[] m_Tips;

	[SerializeField]
	private GameObject[] banshuHide_Btn;

	[SerializeField]
	private List<GameObject> dangmoHideBtn;

	[SerializeField]
	private GameObject redPoint_Feige;

	[SerializeField]
	private GameObject redPoint_ChengJiu;

	[SerializeField]
	private GameObject go_MenPai;

	[SerializeField]
	private Button bugBtn;

	[SerializeField]
	private Button activityBtn;

	public bool canQuickSave = true;

	private static MainViewSettings instance;

	public static MainViewSettings Instance => _instance;

	public bool ActiveSelf => base.gameObject.activeSelf;

	public static MainViewSettings X_Instance => instance;

	private void OnDestroy()
	{
		_instance = null;
	}

	private new void Awake()
	{
		base.Awake();
		_instance = this;
		instance = this;
		foreach (RectTransform hideShowedButton in hideShowedButtons)
		{
			hideShowedButtonsOriginPos.Add(hideShowedButton.anchoredPosition);
		}
		for (int i = 0; i < go_LeftBtns.Length; i++)
		{
			GameObject btn = go_LeftBtns[i];
			PointerInOutClickComponnet orAddComponent = go_LeftBtns[i].GetOrAddComponent<PointerInOutClickComponnet>();
			orAddComponent.On_MouseIn = delegate
			{
				OnShowTip(btn);
			};
			orAddComponent.On_MouseOut = delegate
			{
				OnHideTip(btn);
			};
		}
		go_Tip.transform.GetComponent<CanvasGroup>().alpha = 0f;
		MPEventManager mPEventManager = MPEventManager.Instance;
		mPEventManager.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(mPEventManager.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
		MPEventManager mPEventManager2 = MPEventManager.Instance;
		mPEventManager2.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(mPEventManager2.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
		redPoint_Feige.SetActive(value: false);
		redPoint_ChengJiu.SetActivate(active: false);
		if (wuxueButton != null)
		{
			wuxueButton.GetOrAddComponent<ScrollViewDebug>();
		}
	}

	public void OnOpen()
	{
		base.gameObject.SetActive(value: true);
		CheckSelectablePanel();
	}

	private void OnShowTip(GameObject obj)
	{
		if (!(obj == null))
		{
			go_Tip.transform.position = new Vector3(go_Tip.transform.position.x, obj.transform.position.y, go_Tip.transform.position.z);
			go_Tip.transform.GetComponent<CanvasGroup>().DOFade(1f, 0.3f).SetUpdate(isIndependentUpdate: true);
			TextMeshProUGUI component = obj.transform.GetChild(0).GetComponent<TextMeshProUGUI>();
			component.SetActivate(active: true);
			component.SetActivate(active: false);
			txt_Tip.SetLocalText(component.text);
		}
	}

	private void OnHideTip(GameObject obj)
	{
		go_Tip.transform.GetComponent<CanvasGroup>().DOFade(0f, 0.3f).SetUpdate(isIndependentUpdate: true);
	}

	private new void OnDisable()
	{
		base.OnDisable();
		X_Instance.RemoveCurUIType(CurUIType.Set);
	}

	public void SetDisableInput(bool dis)
	{
		m_DisableInput = dis;
	}

	public void AddCurUIType(CurUIType type)
	{
		if (!X_Instance.curUIType.Contains(type))
		{
			X_Instance.curUIType.Add(type);
		}
	}

	public void RemoveCurUIType(CurUIType type)
	{
		if (X_Instance.curUIType.Contains(type))
		{
			X_Instance.curUIType.Remove(type);
		}
	}

	public void SetCurOtherUIType(CurUIOtherType type)
	{
		X_Instance.curUIOtherType = type;
	}

	private new void OnEnable()
	{
		base.OnEnable();
		X_Instance.AddCurUIType(CurUIType.Set);
		StartCoroutine(LeftShow());
		WorldManager.Instance.FreezeTime();
		if (WorldManager.Instance.m_PlayerEntity.m_ShowWuXueButton)
		{
			if (needHideButtons.Contains(wuxueButton))
			{
				needHideButtons.Remove(wuxueButton);
			}
			wuxueButton.SetActivate(active: true);
		}
		else if (!needHideButtons.Contains(wuxueButton))
		{
			needHideButtons.Add(wuxueButton);
		}
		foreach (RectTransform needHideButton in needHideButtons)
		{
			needHideButton.SetActivate(WorldManager.Instance.m_PlayerEntity.m_ShowOrHideButtons);
		}
		if (AppGame.Instance.CurGameType == GameSaving.GAME_TYPE.GT_DANGMO && dangmoHideBtn != null)
		{
			foreach (GameObject item in dangmoHideBtn)
			{
				item.SetActivate(active: false);
			}
		}
		if (!WorldManager.Instance.m_PlayerEntity.m_ShowOrHideButtons)
		{
			foreach (RectTransform hideShowedButton in hideShowedButtons)
			{
				hideShowedButton.anchoredPosition = hideShowedButtonsPos[hideShowedButtons.IndexOf(hideShowedButton)];
			}
		}
		else
		{
			foreach (RectTransform hideShowedButton2 in hideShowedButtons)
			{
				hideShowedButton2.anchoredPosition = hideShowedButtonsOriginPos[hideShowedButtons.IndexOf(hideShowedButton2)];
			}
		}
		RefreshText();
		RefreshKeyCodeTip();
		CheckChengJiuRedPoint();
		if (PlayerController.Instance != null)
		{
			bool flag = PlayerController.Instance.m_PlayerEntity.GetMenPai().m_MenPaiId != 0;
			go_MenPai.SetActivate(WorldManager.Instance.m_PlayerEntity.m_ShowOrHideButtons && flag);
		}
	}

	public KeyData GetKeyCodeData(int keyType, int keyValue)
	{
		for (int i = 0; i < Singleton<InputKit>.Instance.lst_Keys.Count; i++)
		{
			KeyData keyData = Singleton<InputKit>.Instance.lst_Keys[i];
			if (keyData.Config.type == keyType && keyData.Config.keyvalue == keyValue)
			{
				return keyData;
			}
		}
		return null;
	}

	private void RefreshKeyCodeTip()
	{
		for (int i = 0; i < m_Tips.Length; i++)
		{
			if (AppGame.Instance.m_MobileTest)
			{
				m_Tips[i]._Text.SetLocalText(string.Empty);
				continue;
			}
			if (AppGame.Instance.m_IsSteamTest && SteamManager.Initialized && SteamUtils.IsSteamRunningOnSteamDeck())
			{
				m_Tips[i]._Text.SetLocalText(string.Empty);
				continue;
			}
			KeyData keyCodeData = GetKeyCodeData(4, m_Tips[i].index);
			if (keyCodeData == null)
			{
				m_Tips[i]._Text.SetLocalText(string.Empty);
			}
			else if (keyCodeData.first != KeyCode.None)
			{
				m_Tips[i]._Text.SetLocalText(keyCodeData.first.ToString());
			}
			else if (keyCodeData.second != KeyCode.None)
			{
				m_Tips[i]._Text.SetLocalText(keyCodeData.second.ToString());
			}
			else
			{
				m_Tips[i]._Text.SetLocalText(string.Empty);
			}
		}
	}

	private void RefreshText()
	{
		if (WorldManager.Instance.m_PlayerEntity != null)
		{
			AttriManager attriManager = WorldManager.Instance.m_PlayerEntity.m_AttriManager;
			txt_Vigor.SetLocalText(attriManager?.GetAttriResult(AttriType.FieldJingLi).ToString());
			txt_Money.SetLocalText(attriManager?.GetAttriResult(AttriType.Money).ToString());
			txt_Xiuwei.SetLocalText(attriManager?.GetAttriResult(AttriType.XiuWei).ToString());
			txt_Ganwu.SetLocalText(attriManager?.GetAttriResult(AttriType.GanWu).ToString());
			txt_DaoDe.SetLocalText(attriManager?.GetAttriResult(AttriType.DaoDe).ToString());
		}
	}

	public void UpdateInput()
	{
		if (m_DisableInput || curUIOtherType != CurUIOtherType.Nomal || isAnim)
		{
			return;
		}
		if ((bool)LearnViewNew.Instance)
		{
			if ((LearnViewNew.Instance.m_LianZhaoPartView != null && LearnViewNew.Instance.m_LianZhaoPartView.yindao) || (LearnViewNew.Instance.m_spellEditView != null && LearnViewNew.Instance.m_spellEditView.yindao) || (JingMaiGraphView.Instance != null && JingMaiGraphView.Instance.yindao) || (LearnViewNew.Instance.m_AttriAndBagView != null && LearnViewNew.Instance.m_AttriAndBagView.attriPart != null && LearnViewNew.Instance.m_AttriAndBagView.attriPart.yindao))
			{
				return;
			}
			LearnViewNew learnViewNew = LearnViewNew.Instance;
			if ((object)learnViewNew != null && learnViewNew.m_IsYingDao)
			{
				return;
			}
		}
		if (PlayerController.Instance != null && !PlayerController.Instance.m_AllowPlayerAction)
		{
			return;
		}
		if (Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.CharacterView))
		{
			if (curUIType.Contains(CurUIType.Character))
			{
				LearnViewNew.Instance?.OnClickClose();
			}
			else
			{
				if (curUIType.Count == 0)
				{
					curUIType.Clear();
					OnClickCharacter();
					return;
				}
				for (int i = 0; i < LearnType.Count; i++)
				{
					if (curUIType.Contains(LearnType[i]))
					{
						curUIType.Clear();
						OnClickCharacter();
						return;
					}
				}
			}
		}
		if (Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.StorageView))
		{
			if (curUIType.Contains(CurUIType.Bag))
			{
				LearnViewNew.Instance.OnClickClose();
			}
			else
			{
				for (int j = 0; j < LearnType.Count; j++)
				{
					if (curUIType.Count == 0)
					{
						curUIType.Clear();
						OnClickBag();
						return;
					}
					if (curUIType.Contains(LearnType[j]))
					{
						curUIType.Clear();
						OnClickBag();
						return;
					}
				}
			}
		}
		if (Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.QingGong) && WorldManager.Instance.m_PlayerEntity.m_ShowOrHideButtons)
		{
			if (curUIType.Contains(CurUIType.QingGong))
			{
				LearnViewNew.Instance.OnClickClose();
			}
			else
			{
				if (curUIType.Count == 0)
				{
					curUIType.Clear();
					OnClickQingGong();
					return;
				}
				for (int k = 0; k < LearnType.Count; k++)
				{
					if (curUIType.Contains(LearnType[k]))
					{
						curUIType.Clear();
						OnClickQingGong();
						return;
					}
				}
			}
		}
		if (Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.WuXue) && WorldManager.Instance.m_PlayerEntity.m_ShowOrHideButtons)
		{
			if (curUIType.Contains(CurUIType.WuXue))
			{
				LearnViewNew.Instance.OnClickClose();
			}
			else
			{
				if (curUIType.Count == 0)
				{
					curUIType.Clear();
					OnClickSpell();
					return;
				}
				for (int l = 0; l < LearnType.Count; l++)
				{
					if (curUIType.Contains(LearnType[l]))
					{
						curUIType.Clear();
						OnClickSpell();
						return;
					}
				}
			}
		}
		if (Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.RealmView) && WorldManager.Instance.m_PlayerEntity.m_ShowOrHideButtons)
		{
			if (curUIType.Contains(CurUIType.JingJie))
			{
				LearnViewNew.Instance.OnClickClose();
			}
			else
			{
				if (curUIType.Count == 0)
				{
					curUIType.Clear();
					OnClickJingJie();
					return;
				}
				for (int m = 0; m < LearnType.Count; m++)
				{
					if (curUIType.Contains(LearnType[m]))
					{
						curUIType.Clear();
						OnClickJingJie();
						return;
					}
				}
			}
		}
		if (Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.JingMaiView) && WorldManager.Instance.m_PlayerEntity.m_ShowOrHideButtons)
		{
			if (curUIType.Contains(CurUIType.JingMai))
			{
				LearnViewNew.Instance.OnClickClose();
			}
			else
			{
				if (curUIType.Count == 0)
				{
					curUIType.Clear();
					OnClickJingMai();
					return;
				}
				for (int n = 0; n < LearnType.Count; n++)
				{
					if (curUIType.Contains(LearnType[n]))
					{
						curUIType.Clear();
						OnClickJingMai();
						return;
					}
				}
			}
		}
		if (Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.WanZong) && WorldManager.Instance.m_PlayerEntity.m_ShowOrHideButtons)
		{
			if (curUIType.Contains(CurUIType.WanZong))
			{
				LearnViewNew.Instance.OnClickClose();
			}
			else
			{
				if (curUIType.Count == 0)
				{
					curUIType.Clear();
					OnClickWanZong();
					return;
				}
				for (int num = 0; num < LearnType.Count; num++)
				{
					if (curUIType.Contains(LearnType[num]))
					{
						curUIType.Clear();
						OnClickWanZong();
						return;
					}
				}
			}
		}
		if (Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.Relation) && WorldManager.Instance.m_PlayerEntity.m_ShowOrHideButtons)
		{
			if (curUIType.Contains(CurUIType.Relation))
			{
				LearnViewNew.Instance.OnClickClose();
			}
			else
			{
				if (curUIType.Count == 0)
				{
					curUIType.Clear();
					OnClickRelation();
					return;
				}
				for (int num2 = 0; num2 < LearnType.Count; num2++)
				{
					if (curUIType.Contains(LearnType[num2]))
					{
						curUIType.Clear();
						OnClickRelation();
						return;
					}
				}
			}
		}
		if (Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.JingLi) && WorldManager.Instance.m_PlayerEntity.m_ShowOrHideButtons)
		{
			if (curUIType.Contains(CurUIType.JingLi))
			{
				LearnViewNew.Instance.OnClickClose();
			}
			else
			{
				if (curUIType.Count == 0)
				{
					curUIType.Clear();
					OnClickJingLi();
					return;
				}
				for (int num3 = 0; num3 < LearnType.Count; num3++)
				{
					if (curUIType.Contains(LearnType[num3]))
					{
						curUIType.Clear();
						OnClickJingLi();
						return;
					}
				}
			}
		}
		if (Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.ChuanWenView))
		{
			if (curUIType.Contains(CurUIType.ChuanWen))
			{
				ChuanWenView chuanWenView = FormManager.Instance.Find("ChuanWenView") as ChuanWenView;
				if (chuanWenView != null)
				{
					chuanWenView.OnClickCloseCall();
				}
			}
			else if (curUIType.Count == 0)
			{
				OnClickChuanWen();
			}
		}
		if (Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.JiShiView))
		{
			OnClickChronicle();
		}
		if (Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.SettingView))
		{
			if (curUIType.Contains(CurUIType.Config))
			{
				SettingViewNew.Instance.OnClickClose();
			}
			else if (curUIType.Count == 0)
			{
				OnClickMenu();
			}
		}
		if (Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.OpenTask))
		{
			if (curUIType.Contains(CurUIType.Task))
			{
				QuestViewNew.Instance.OnClickClose();
			}
			else if (curUIType.Count == 0)
			{
				OnClickTask();
			}
		}
		if (Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.ShengFen) && WorldManager.Instance.m_PlayerEntity.m_ShowOrHideButtons)
		{
			if (curUIType.Contains(CurUIType.ShenFen))
			{
				IdentityView.Instance.OnClickClose();
			}
			else if (curUIType.Count == 0)
			{
				OnClickShenfen();
			}
		}
		if (Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.Achievement) && WorldManager.Instance.m_PlayerEntity.m_ShowOrHideButtons)
		{
			if (curUIType.Contains(CurUIType.Achievement))
			{
				AchievementView.Instance.OnCloseClick();
			}
			else if (curUIType.Count == 0)
			{
				OnClickAchievement();
			}
		}
		if (Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.FeiGe) && WorldManager.Instance.m_PlayerEntity.m_ShowOrHideButtons)
		{
			if (curUIType.Contains(CurUIType.FeiGe))
			{
				MailView mailView = FormManager.Instance.FindStack("MailView") as MailView;
				if (mailView != null)
				{
					mailView.OnclickClose();
				}
			}
			else if (curUIType.Count == 0)
			{
				OnClickFeige();
			}
		}
		if (Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.MenPai) && WorldManager.Instance.m_PlayerEntity.m_ShowOrHideButtons)
		{
			if (curUIType.Contains(CurUIType.MenPaiView))
			{
				MenPaiView.Instance?.OnClickClose();
			}
			else if (curUIType.Count == 0)
			{
				OnClickMenPai();
			}
		}
		if (Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.DaZuo))
		{
			if (PlayerController.Instance.m_PlayerStateComponent.m_MoveState == PlayerStateComponent.MoveState.MS_IDLE)
			{
				if (WorldManager.Instance.m_PlayerEntity.m_ShowOrHideButtons && !curUIType.Contains(CurUIType.DaZuo) && curUIType.Count == 0)
				{
					OnClickDaZuo();
				}
			}
			else
			{
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.cantdazuo);
			}
		}
		if (Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.WeaponRank) && WorldManager.Instance.m_PlayerEntity.m_ShowOrHideButtons)
		{
			if (curUIType.Contains(CurUIType.WeaponRank))
			{
				XiaYunLuView xiaYunLuView = FormManager.Instance.Find("XiaYunLuView") as XiaYunLuView;
				if (xiaYunLuView != null)
				{
					xiaYunLuView.OnclickClose();
				}
			}
			else if (curUIType.Count == 0)
			{
				OnClickWeaponRank();
			}
		}
		if (Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.Handbook) && WorldManager.Instance.m_PlayerEntity.m_ShowOrHideButtons)
		{
			if (curUIType.Contains(CurUIType.Handbook))
			{
				HandbookView handbookView = FormManager.Instance.Find("HandbookView") as HandbookView;
				if (handbookView != null)
				{
					handbookView.OnCloseClick();
				}
			}
			else if (curUIType.Count == 0)
			{
				OnClickHandbook();
			}
		}
		if ((curUIType.Count == 0 && Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.QuickCunDang)) || (WorldManager.Instance.IsEnabledMainShouBing() && WorldManager.Instance.m_PlayerInputAction.Main.KuaiSuCunDang.WasPerformedThisFrame()))
		{
			if (AppGame.Instance.m_MobileTest)
			{
				return;
			}
			if (!canQuickSave)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError("OnClickCunDang canNotQuickSave");
				}
				return;
			}
			if (!WorldManager.Instance.postScriptExecuted)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError("OnClickCunDang postScriptExecuted");
				}
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.cantsavedata);
				return;
			}
			if (!AppGame.Instance.IsSaveableNow())
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError("OnClickCunDang IsSaveableNow");
				}
				return;
			}
			FileInfoItemData fi = GameSaving.Instance.InitFileInfo(GameSaving.savefilename + 8);
			GameSaving.Instance.Save(fi);
			AppGame.Instance.WaitTimeDo(2f, delegate
			{
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.coverquickdata);
			});
		}
		if ((curUIType.Count == 0 && Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.QuickDuDang)) || (WorldManager.Instance.IsEnabledMainShouBing() && WorldManager.Instance.m_PlayerInputAction.Main.KuaiSuDuDang.WasPerformedThisFrame()))
		{
			if (AppGame.Instance.m_MobileTest)
			{
				return;
			}
			if (!WorldManager.Instance.postScriptExecuted)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError("OnClickDuDang postScriptExecuted");
				}
				return;
			}
			GameSaving.Instance.InitFileInfo(GameSaving.savefilename + 8);
			FileInfo[] files = new DirectoryInfo(GameSaving.GetSavePath()).GetFiles();
			bool flag = false;
			FileInfo[] array = files;
			for (int num4 = 0; num4 < array.Length; num4++)
			{
				string text = array[num4].Name;
				if (text.Contains(GameSaving.savefilename + 8) && !text.EndsWith("meta") && !text.EndsWith("_Y") && !text.EndsWith("tmp"))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.noquickdata);
				return;
			}
			MessageBox.Instance.Show(LocalString.readquickdata, delegate
			{
				FileInfoItemData fileInfoItemData = GameSaving.Instance.InitFileInfo(GameSaving.savefilename + 8);
				string path = GameSaving.GetSavePath() + Path.GetFileName(fileInfoItemData.filename);
				GameSaving.Instance.Load(path, fileInfoItemData.m_JsonData);
			});
		}
		if (Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.Xiaoxi))
		{
			if (curUIType.Contains(CurUIType.XiaoXi))
			{
				XiaoxiView xiaoxiView = FormManager.Instance.FindStack("XiaoxiView") as XiaoxiView;
				if (xiaoxiView != null)
				{
					xiaoxiView.OnClickClose();
				}
			}
			else if (curUIType.Count == 0)
			{
				OpenXiaoxi();
			}
		}
		if (Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.Xiansuo) && WorldManager.Instance.m_PlayerEntity.m_ShowOrHideButtons)
		{
			if (curUIType.Contains(CurUIType.XiaoXi))
			{
				if (AppGame.Instance.m_UseNewJieMiQuestViewNew)
				{
					(FormManager.Instance.FindStack("JieMiQuestViewNew") as JieMiQuestViewNew).OnCloseClick();
				}
				else
				{
					(FormManager.Instance.FindStack("JieMiQuestView") as JieMiQuestView).OnCloseClick();
				}
			}
			else if (curUIType.Count == 0)
			{
				OpenXiansuo();
			}
		}
		if (Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.FaceSet) && WorldManager.Instance.m_PlayerEntity.m_ShowOrHideButtons)
		{
			if (curUIType.Contains(CurUIType.Face))
			{
				FaceSetView.Instance.OnClickClose();
			}
			else if (curUIType.Count == 0)
			{
				OnOpenFace();
			}
		}
		if (Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.Youji) && WorldManager.Instance.m_PlayerEntity.m_ShowOrHideButtons)
		{
			if (curUIType.Contains(CurUIType.Youji))
			{
				Singleton<GameManualManager>.Instance.MarkAllAsRead();
				FormManager.Instance.FindStack("GameManualView").SafeClose();
			}
			else if (curUIType.Count == 0)
			{
				OpenYouji();
			}
		}
	}

	public void OnClickBag()
	{
		if (AppGame.Instance.m_MobileTest)
		{
			MainUILayer.Instance.PushForm("BagView_mobile");
		}
		else
		{
			LearnViewNew learnViewNew = FormManager.Instance.FindStack("LearnViewNew") as LearnViewNew;
			if (learnViewNew == null)
			{
				learnViewNew = MainUILayer.Instance.PushForm("LearnViewNew") as LearnViewNew;
			}
			learnViewNew.OnClickBag();
		}
		base.gameObject.SetActive(value: false);
	}

	public void OnClickJingMai()
	{
		LearnViewNew learnViewNew = FormManager.Instance.FindStack("LearnViewNew") as LearnViewNew;
		if (learnViewNew != null)
		{
			learnViewNew.OnClickJingMai();
			base.gameObject.SetActive(value: false);
		}
		else
		{
			learnViewNew = MainUILayer.Instance.PushForm("LearnViewNew") as LearnViewNew;
			learnViewNew.OnClickJingMai();
			base.gameObject.SetActive(value: false);
		}
	}

	public void OnClickJingJie()
	{
		LearnViewNew learnViewNew = FormManager.Instance.FindStack("LearnViewNew") as LearnViewNew;
		if (learnViewNew != null)
		{
			learnViewNew.OnClickJingJie();
			base.gameObject.SetActivate(active: false);
		}
		else
		{
			learnViewNew = MainUILayer.Instance.FindOrElsePushForm("LearnViewNew") as LearnViewNew;
			learnViewNew.OnClickJingJie();
			base.gameObject.SetActivate(active: false);
		}
	}

	public void OnClickWanZong()
	{
		LearnViewNew learnViewNew = FormManager.Instance.FindStack("LearnViewNew") as LearnViewNew;
		if (learnViewNew != null)
		{
			learnViewNew.OnClickLianZhao();
			base.gameObject.SetActivate(active: false);
		}
		else
		{
			learnViewNew = MainUILayer.Instance.FindOrElsePushForm("LearnViewNew") as LearnViewNew;
			learnViewNew.OnClickLianZhao();
			base.gameObject.SetActivate(active: false);
		}
	}

	public void OnClickDaZuo()
	{
		if (PlayerController.Instance.m_PlayerStateComponent.m_MoveState != PlayerStateComponent.MoveState.MS_IDLE)
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.cantdazuo);
			return;
		}
		Hide();
		MainView.instance.OnDaZuoBtnClick();
	}

	public void OnClickGameOver()
	{
		MessageBox.Instance.Show(LocalString.exitgame, delegate
		{
			AppGame.Instance.RequestExitGame();
		}, confirmBtnOnly: false, LocalString.ok, LocalString.cancel, delegate
		{
		});
		AudioController.PlayBtn("system_tongyongdj");
	}

	public void OnClickBackToMenu()
	{
		MessageBox.Instance.Show(LocalString.exitgame, delegate
		{
			SteamManager.startUpdateTime = Time.time + 10f;
			AudioController.PlayBtn("system_tongyongdj");
			AppGame.Instance.BeginGame();
		});
	}

	public void OnClickHuodong()
	{
		AppGame.Instance.OpenHuoDong();
	}

	public void OnClickBug()
	{
		AppGame.Instance.OpenFanBook();
	}

	public void OnClickFeige()
	{
		Hide();
		MainView.instance.OnClickFeiGe();
	}

	public void OnClickRelation()
	{
		LearnViewNew learnViewNew = FormManager.Instance.FindStack("LearnViewNew") as LearnViewNew;
		if (learnViewNew != null)
		{
			learnViewNew.OnClickRelation();
			base.gameObject.SetActivate(active: false);
		}
		else
		{
			learnViewNew = MainUILayer.Instance.FindOrElsePushForm("LearnViewNew") as LearnViewNew;
			learnViewNew.OnClickRelation();
			base.gameObject.SetActivate(active: false);
		}
	}

	public void OnClickJingLi()
	{
		LearnViewNew learnViewNew = FormManager.Instance.FindStack("LearnViewNew") as LearnViewNew;
		if (learnViewNew != null)
		{
			learnViewNew.OnClickExperience();
			base.gameObject.SetActivate(active: false);
		}
		else
		{
			learnViewNew = MainUILayer.Instance.FindOrElsePushForm("LearnViewNew") as LearnViewNew;
			learnViewNew.OnClickExperience();
			base.gameObject.SetActivate(active: false);
		}
	}

	public void OnClickSpell()
	{
		LearnViewNew learnViewNew = FormManager.Instance.FindStack("LearnViewNew") as LearnViewNew;
		if (learnViewNew != null)
		{
			learnViewNew.OnClickSpell();
			base.gameObject.SetActive(value: false);
		}
		else
		{
			learnViewNew = MainUILayer.Instance.PushForm("LearnViewNew") as LearnViewNew;
			learnViewNew.OnClickSpell();
			base.gameObject.SetActive(value: false);
		}
	}

	public void OnClickWeaponRank()
	{
		MainUILayer.Instance.PushForm("XiaYunLuView");
		base.gameObject.SetActive(value: false);
	}

	public void OnClickHandbook()
	{
		MainUILayer.Instance.PushForm("HandbookView");
		base.gameObject.SetActive(value: false);
	}

	public void OnClickMenPai()
	{
		if (MenPaiWarManager.PLAYER_IN_WAR)
		{
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.menpaizhanopenmenpaiview);
			return;
		}
		PlayerController.Instance.m_PlayerEntity.GetMenPai();
		if (WorldManager.Instance.m_PlayerEntity.m_ShowOrHideButtons)
		{
			(MainUILayer.Instance.FindOrElsePushForm(FormType.MenPaiView, "MenPaiView") as MenPaiView).OnOpen();
			Hide();
		}
	}

	public void OnClickAchievement()
	{
		Hide();
		(MainUILayer.Instance.PushForm("AchievementView") as AchievementView).OnOpen(isFromMainView: false);
	}

	public void OnClickChuanWen()
	{
		ChuanWenView chuanWenView = FormManager.Instance.Find("ChuanWenView") as ChuanWenView;
		if (chuanWenView != null)
		{
			chuanWenView.OnClickCloseCall();
			return;
		}
		MainUILayer.Instance.PushForm("ChuanWenView");
		base.gameObject.SetActive(value: false);
	}

	public void OnClickChangeForce()
	{
		if (PlayerController.Instance != null)
		{
			if (PlayerController.Instance.m_IsInCombat)
			{
				Tools.ShowItemUsedPop(LocalString.changeforce);
				return;
			}
			FormManager.Instance.Find("ChangeForceView");
			MainUILayer.Instance.PushForm("ChangeForceView");
			base.gameObject.SetActive(value: false);
		}
	}

	public void OnClickShangCheng()
	{
		ShangChengViewNew obj = MainUILayer.Instance.FindOrElsePushForm(FormType.ShangChengViewNew, "ShangChengViewNew") as ShangChengViewNew;
		obj.ShowRoot();
		obj.HideJihuoma();
	}

	public void OnClickCunDang()
	{
		if (!WorldManager.Instance.postScriptExecuted)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("OnClickCunDang postScriptExecuted");
			}
			return;
		}
		if (!AppGame.Instance.IsSaveableNow())
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("OnClickCunDang IsSaveableNow");
			}
			return;
		}
		FileView fileView = FormManager.Instance.Find("FileView") as FileView;
		if (fileView != null)
		{
			fileView.OnClickClose();
			return;
		}
		Hide();
		fileView = MainUILayer.Instance.PushForm("FileView") as FileView;
		fileView.Show(isLoad: false);
		fileView.HasChecked();
	}

	public void OnClickDuDang()
	{
		if (!WorldManager.Instance.postScriptExecuted)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("OnClickDuDang postScriptExecuted");
			}
			return;
		}
		FileView fileView = FormManager.Instance.Find("FileView") as FileView;
		if (fileView != null)
		{
			fileView.OnClickClose();
			return;
		}
		fileView = MainUILayer.Instance.PushForm("FileView") as FileView;
		fileView.Show(isLoad: true);
		base.gameObject.SetActivate(active: false);
	}

	public void OnClickMenu()
	{
		MainUILayer.Instance.FindOrElsePushForm("SettingViewNew");
		base.gameObject.SetActive(value: false);
	}

	public void OnClickMap()
	{
		MapManager.Instance.OpenOrCloseMap();
		base.gameObject.SetActive(value: false);
	}

	public void OnClickJihuoma()
	{
		(MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_UPLOADFILE, "UploadFile") as UploadFile).ShowActivationCodePanel();
		base.gameObject.SetActive(value: false);
	}

	public void OnClickCharacter()
	{
		LearnViewNew learnViewNew = FormManager.Instance.FindStack("LearnViewNew") as LearnViewNew;
		if (learnViewNew == null)
		{
			learnViewNew = MainUILayer.Instance.PushForm("LearnViewNew") as LearnViewNew;
		}
		learnViewNew.OnClickRole();
		base.gameObject.SetActive(value: false);
		X_Instance.AddCurUIType(CurUIType.Character);
	}

	public void OnClickQingGong()
	{
		LearnViewNew learnViewNew = FormManager.Instance.FindStack("LearnViewNew") as LearnViewNew;
		if (learnViewNew != null)
		{
			learnViewNew.OnClickQingGong();
			base.gameObject.SetActivate(active: false);
		}
		else
		{
			learnViewNew = MainUILayer.Instance.FindOrElsePushForm("LearnViewNew") as LearnViewNew;
			learnViewNew.OnClickQingGong();
			base.gameObject.SetActivate(active: false);
		}
	}

	public void OnClickChronicle()
	{
		ChronicleView chronicleView = FormManager.Instance.FindStack("LearnViewNew") as ChronicleView;
		if (chronicleView != null)
		{
			chronicleView.SafeClose();
			return;
		}
		MainUILayer.Instance.PushForm("ChronicleView");
		base.gameObject.SetActive(value: false);
	}

	public void OnClickTask()
	{
		QuestViewNew questViewNew = FormManager.Instance.Find("QuestViewNew") as QuestViewNew;
		if (questViewNew != null)
		{
			questViewNew.OnClickClose();
			return;
		}
		MainUILayer.Instance.PushForm("QuestViewNew");
		base.gameObject.SetActive(value: false);
	}

	public void OnClickLunTan()
	{
		ForumView forumView = FormManager.Instance.Find("ForumView") as ForumView;
		if (forumView != null)
		{
			forumView.OnClickClose();
			return;
		}
		MainUILayer.Instance.PushForm("ForumView");
		base.gameObject.SetActive(value: false);
	}

	public void OnClickSheZhi()
	{
		SettingView settingView = FormManager.Instance.Find("SettingView") as SettingView;
		if (settingView != null)
		{
			settingView.OnClickClose();
			return;
		}
		settingView = MainUILayer.Instance.PushForm("SettingView") as SettingView;
		base.gameObject.SetActive(value: false);
	}

	public void OnClickShenfen()
	{
		IdentityView.Instance.Open();
		base.gameObject.SetActive(value: false);
	}

	public void OnClickAnnounce()
	{
		MainUILayer.Instance.PushForm("GameAnnouncementView");
	}

	public void OnClickActivity()
	{
		MainUILayer.Instance.PushForm("ActivityView");
	}

	private IEnumerator LeftShow()
	{
		cgp_Node.alpha = 0f;
		cgp_Node.DOFade(1f, fadeTime).SetUpdate(isIndependentUpdate: true);
		m_Bg.DOAnchorPosX(0f, fadeTime).SetUpdate(isIndependentUpdate: true);
		yield break;
	}

	private IEnumerator LeftHide()
	{
		cgp_Node.alpha = 1f;
		cgp_Node.DOFade(0f, fadeTime).SetUpdate(isIndependentUpdate: true);
		int num = ((AppGame.Instance.m_MobileTest || !AppGame.Instance.useOldMainView) ? 1 : (-1));
		m_Bg.DOAnchorPosX(m_Bg.rect.width * (float)num, fadeTime).SetUpdate(isIndependentUpdate: true);
		yield return new WaitForSecondsRealtime(fadeTime);
		base.gameObject.SetActive(value: false);
		MainUILayer.Instance.CheckShouBingLayer();
	}

	private IEnumerator CircleShow()
	{
		Vector3 zero = Vector3.zero;
		SetButtonScale(zero);
		float timer = 0f;
		while (timer <= fadeTime)
		{
			cgp_Node.alpha = Mathf.Clamp01(timer / fadeTime);
			timer += Time.unscaledDeltaTime;
			yield return null;
		}
		cgp_Node.alpha = 1f;
		timer = 0f;
		while (timer <= scaleTime)
		{
			float num = Mathf.Lerp(0f, maxScale, timer / scaleTime);
			SetButtonScale(Vector3.one * num);
			timer += Time.unscaledDeltaTime;
			yield return null;
		}
		SetButtonScale(Vector3.one * maxScale);
		timer = 0f;
		while (timer <= scaleReverseTime)
		{
			float num = Mathf.Lerp(maxScale, 1f, timer / scaleTime);
			SetButtonScale(Vector3.one * num);
			timer += Time.unscaledDeltaTime;
			yield return null;
		}
		SetButtonScale(Vector3.one);
	}

	private void SetButtonScale(Vector3 scale)
	{
		for (int i = 0; i < rtfs_Button.Length; i++)
		{
			rtfs_Button[i].localScale = scale;
		}
	}

	public void SetActive(bool active)
	{
		if (!active)
		{
			Hide();
		}
		else
		{
			base.gameObject.SetActive(value: true);
		}
	}

	public void Hide()
	{
		if (base.gameObject.activeInHierarchy)
		{
			base.gameObject.SetActive(value: true);
			WorldManager.Instance.UnFreezeTime();
			StartCoroutine(LeftHide());
		}
	}

	public void OpenJingMaiYinDao()
	{
		if (AppGame.Instance.UseNewJingMaiSystem)
		{
			return;
		}
		if (WorldManager.Instance.m_PlayerEntity.m_Yindao.Contains(9))
		{
			WorldManager.Instance.m_PlayerEntity.m_Yindao.Remove(9);
		}
		LearnViewNew learnViewNew = FormManager.Instance.FindStack("LearnViewNew") as LearnViewNew;
		if (learnViewNew != null)
		{
			learnViewNew.m_jingmaiGraphView.yindaoView.SetActivate(active: true);
			learnViewNew.OnClickJingMai();
			base.gameObject.SetActive(value: false);
			learnViewNew.m_jingmaiGraphView.OpenYinDao();
			return;
		}
		learnViewNew = MainUILayer.Instance.PushForm("LearnViewNew") as LearnViewNew;
		learnViewNew.m_jingmaiGraphView.yindaoView.SetActivate(active: true);
		learnViewNew.OnClickJingMai();
		base.gameObject.SetActive(value: false);
		learnViewNew.m_jingmaiGraphView.OpenYinDao();
		if (LearnViewNew.Instance != null && LearnViewNew.Instance.gameObject.activeInHierarchy)
		{
			LearnViewNew.Instance.recruitedTeamPart.ShowOrHideView(isShow: false);
		}
	}

	public void OpenCharacterYinDao()
	{
		if (WorldManager.Instance.m_PlayerEntity.m_Yindao.Contains(10))
		{
			WorldManager.Instance.m_PlayerEntity.m_Yindao.Remove(10);
		}
		LearnViewNew learnViewNew = FormManager.Instance.FindStack("LearnViewNew") as LearnViewNew;
		if (learnViewNew != null)
		{
			learnViewNew.OnClickRole();
			learnViewNew.m_AttriAndBagView.attriPart.yindaoView.SetActivate(active: true);
			base.gameObject.SetActive(value: false);
			learnViewNew.m_AttriAndBagView.attriPart.OpenYinDao();
			return;
		}
		learnViewNew = MainUILayer.Instance.PushForm("LearnViewNew") as LearnViewNew;
		learnViewNew.OnClickRole();
		learnViewNew.m_AttriAndBagView.attriPart.yindaoView.SetActivate(active: true);
		base.gameObject.SetActive(value: false);
		learnViewNew.m_AttriAndBagView.attriPart.OpenYinDao();
		if (LearnViewNew.Instance != null && LearnViewNew.Instance.gameObject.activeInHierarchy)
		{
			LearnViewNew.Instance.recruitedTeamPart.ShowOrHideView(isShow: false);
		}
	}

	public void OpenHSLJ()
	{
		Hide();
		MainUILayer.Instance.PushForm("HuaShanLunJianView");
	}

	public void OpenSpellYinDao()
	{
		if (WorldManager.Instance.m_PlayerEntity.m_PlayerPrototype.groupId == 2)
		{
			return;
		}
		if (WorldManager.Instance.m_PlayerEntity.m_Yindao.Contains(11))
		{
			WorldManager.Instance.m_PlayerEntity.m_Yindao.Remove(11);
		}
		LearnViewNew learnViewNew = FormManager.Instance.FindStack("LearnViewNew") as LearnViewNew;
		if (learnViewNew != null)
		{
			learnViewNew.m_spellEditView.yindaoView.SetActivate(active: true);
			learnViewNew.OnClickSpell();
			base.gameObject.SetActive(value: false);
			learnViewNew.m_spellEditView.OpenYinDao();
			return;
		}
		learnViewNew = MainUILayer.Instance.PushForm("LearnViewNew") as LearnViewNew;
		learnViewNew.m_spellEditView.yindaoView.SetActivate(active: true);
		learnViewNew.OnClickSpell();
		base.gameObject.SetActive(value: false);
		learnViewNew.m_spellEditView.OpenYinDao();
		if (LearnViewNew.Instance != null && LearnViewNew.Instance.gameObject.activeInHierarchy)
		{
			LearnViewNew.Instance.recruitedTeamPart.ShowOrHideView(isShow: false);
		}
	}

	public void OpenWanZongYinDao()
	{
		if (WorldManager.Instance.m_PlayerEntity.m_Yindao.Contains(12))
		{
			WorldManager.Instance.m_PlayerEntity.m_Yindao.Remove(12);
		}
		LearnViewNew learnViewNew = FormManager.Instance.FindStack("LearnViewNew") as LearnViewNew;
		if (learnViewNew != null)
		{
			learnViewNew.m_spellEditView.yindaoView.SetActivate(active: true);
			learnViewNew.OnClickLianZhao();
			base.gameObject.SetActive(value: false);
			learnViewNew.m_LianZhaoPartView.OpenYinDao();
		}
		else
		{
			learnViewNew = MainUILayer.Instance.PushForm("LearnViewNew") as LearnViewNew;
			learnViewNew.m_spellEditView.yindaoView.SetActivate(active: true);
			learnViewNew.OnClickLianZhao();
			base.gameObject.SetActive(value: false);
			learnViewNew.m_LianZhaoPartView.OpenYinDao();
		}
	}

	public void OnOpenFace()
	{
		if (PlayerController.Instance.m_PlayerEntity.beforeShiZhuangId != 0)
		{
			HintUILayer.Instance.PopMsgBox(LocalString.taskismajor, bquest: true);
			return;
		}
		if (PlayerController.Instance != null && PlayerController.Instance.m_IsInCombat)
		{
			HintUILayer.Instance.PopMsgBox(LocalString.cantfaceset, bquest: true);
			return;
		}
		if (PlayerController.Instance.m_AnimationComponent.GetCurAnim() != "idle")
		{
			HintUILayer.Instance.PopMsgBox(LocalString.faceset2, bquest: true);
			return;
		}
		Hide();
		FaceSetView obj = MainUILayer.Instance.FindOrElsePushForm(FormType.FaceSetView, "FaceSetView") as FaceSetView;
		obj.SetName = false;
		obj.Show();
	}

	public void OpenXiaoxi()
	{
		Singleton<XiaoxiManager>.Instance.OnXiaoxiBtnClick();
	}

	public void OpenXiansuo()
	{
		if (AppGame.Instance.m_UseNewJieMiQuestViewNew)
		{
			MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_MAP_JIEMIQUESTVIEW_New, "JieMiQuestViewNew");
		}
		else
		{
			MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_MAP_JIEMIQUESTVIEW, "JieMiQuestView");
		}
	}

	public void OpenYouji()
	{
		MainUILayer.Instance.FindOrElsePushForm(FormType.GAME_MANUAL, "GameManualView");
	}

	public void ShowOrHideMainView(string param)
	{
		if (param.Equals("0"))
		{
			if (MainView.instance != null)
			{
				MainView.instance.ShowAll();
			}
		}
		else if (param.Equals("1") && MainView.instance != null)
		{
			MainView.instance.HideAll();
		}
	}

	private void CheckChengJiuRedPoint()
	{
		foreach (KeyValuePair<AchievemenMapType, Dictionary<int, List<AchievementTrigger>>> item in AchievementView.achievementTrigger)
		{
			foreach (KeyValuePair<int, List<AchievementTrigger>> item2 in item.Value)
			{
				for (int i = 0; i < item2.Value.Count; i++)
				{
					if (CheckFinish(item2.Value[i]) == 1)
					{
						redPoint_ChengJiu.SetActivate(active: true);
						return;
					}
				}
			}
		}
		redPoint_ChengJiu.SetActivate(active: false);
	}

	private int CheckFinish(AchievementTrigger data)
	{
		List<long> achievementList = WorldManager.Instance.m_PlayerEntity.m_AchievementList;
		int result = 0;
		if (achievementList.Contains(data.id))
		{
			return 2;
		}
		if (AnswerViewNew.IsMatchAnswerExtraConditions(data.condition))
		{
			return 1;
		}
		return result;
	}

	protected bool OnMPEventHandler(MPEventArgs args)
	{
		MPETypes type = args.Type;
		if ((uint)(type - 88) <= 1u && redPoint_Feige != null)
		{
			int allUnReadCount = WorldManager.Instance.m_PlayerEntity.m_MailManager.GetAllUnReadCount();
			redPoint_Feige.SetActive(allUnReadCount > 0);
		}
		return true;
	}
}
