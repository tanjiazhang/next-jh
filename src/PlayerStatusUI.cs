using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Excalibur;
using SweetPotato;
using TMPro;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.UI;

public class PlayerStatusUI : MonoSingleton<PlayerStatusUI>
{
	[Header("角色部分属性")]
	[SerializeField]
	private TextMeshProUGUI txt_Name;

	[SerializeField]
	private Image avator;

	[SerializeField]
	private Image jingjie;

	[SerializeField]
	private TextMeshProUGUI txt_Designation;

	[SerializeField]
	private TextMeshProUGUI txt_Vigor;

	[SerializeField]
	private TextMeshProUGUI txt_Money;

	[SerializeField]
	private TextMeshProUGUI txt_Reputation;

	[SerializeField]
	private TextMeshProUGUI txt_Morality;

	public TextMeshProUGUI txt_Qinggongzhi;

	public TextMeshProUGUI m_ShouMingText;

	public Image m_ShouMingImg;

	public Image m_ShouMingBg;

	public Image m_ShouMingFill;

	public TextMeshProUGUI m_ShouMingRemainText;

	public Sprite[] m_ShouMingBgSp;

	[Header("UI_FillAmount")]
	[SerializeField]
	private Image fill_HP;

	[SerializeField]
	private Slider slider_HpLight;

	[SerializeField]
	private Image fill_MP;

	[SerializeField]
	private Image fill_HPBuffer;

	[SerializeField]
	private Image fill_MPBuffer;

	[SerializeField]
	private Image fill_QiDun;

	[SerializeField]
	private TextMeshProUGUI playerName;

	private float m_HpBufferFTime;

	private float m_MpBufferFTime;

	private float m_BufferFInterval = 0.5f;

	[Header("Show Hide")]
	[SerializeField]
	private RectTransform animTarget;

	[SerializeField]
	private RectTransform qianXingSkills;

	[SerializeField]
	private RectTransform[] rtfs_Pos;

	[SerializeField]
	private float transitionTime = 0.3f;

	[Header("技能")]
	[SerializeField]
	private SkillItemUI[] skills;

	[Header("心法、秘籍")]
	[SerializeField]
	private SkillItemUI mentalSkill;

	[Header("套路切换")]
	[SerializeField]
	private Button btn_Switch;

	[SerializeField]
	private List<Image> switchMasks;

	[SerializeField]
	private Image nextWeapon;

	[Header("冲刺")]
	[SerializeField]
	private Button btn_Dash;

	public Sprite[] sp_DashButton;

	public Sprite sp_DaQingGongButtonDown;

	public RectTransform dashTip;

	[Header("跳跃")]
	[SerializeField]
	private Button btn_Jump;

	[Header("攻击")]
	[SerializeField]
	private Button btn_Attack;

	[Header("移动")]
	[SerializeField]
	private Button btn_Move;

	[Header("锁定")]
	[SerializeField]
	private Button btn_Aim;

	[Header("触发/监听型技能")]
	[SerializeField]
	private SkillItemUI listenerSkill;

	[SerializeField]
	private Button btn_CallMa;

	[SerializeField]
	private GameObject txt_callMa;

	[SerializeField]
	private GameObject img_callMa;

	[SerializeField]
	private GameObject[] lt_keys;

	private Image m_MaIconKong;

	private Image m_MaIcon;

	[SerializeField]
	private Image fll_Switch;

	[SerializeField]
	private TextMeshProUGUI txt_Switch;

	[SerializeField]
	private Image weapon;

	[SerializeField]
	private TextMeshProUGUI taoluText;

	[SerializeField]
	private Image attackIcon;

	[SerializeField]
	private Sprite[] sp_weapon;

	[SerializeField]
	private Sprite[] sp_attack;

	[SerializeField]
	private Sprite[] sp_aim;

	[SerializeField]
	private Sprite[] sp_jingjie;

	[SerializeField]
	private TextMeshProUGUI txt_SwitchKeyCode;

	[SerializeField]
	private Image img_SwitchKeyCode;

	private AttriManager playerAttri;

	private float m_PlayerDataCD = 1f;

	private float m_PlayerDataInterval = 1f;

	private Coroutine m_TransitionUI;

	private Coroutine m_SwitchTaoLuCoroutine;

	[SerializeField]
	private Slider m_SliderShouming;

	[SerializeField]
	private Image m_ImageShouming;

	[SerializeField]
	private Image m_PointShouming;

	[SerializeField]
	private Sprite[] sp_ShoumingPoint;

	[SerializeField]
	private Sprite[] sp_ShoumingBg;

	[SerializeField]
	private GameObject go_ShoumingTip;

	private float m_CheckBottnCallMaTime;

	private Transform m_root;

	private bool isAimed;

	public bool isDashDown;

	private float dashDownTime;

	private bool canEnterDaQingGong;

	private Action dashButtonUpAction;

	private bool isPressed;

	private static readonly ProfilerMarker sShowPlayerStatus = new ProfilerMarker("ShowPlayerStatus");

	private static readonly ProfilerMarker sRefresh = new ProfilerMarker("PlayerStatusUI.Refresh");

	private static readonly ProfilerMarker sRefreshWeaponIcon = new ProfilerMarker("PlayerStatusUI.RefreshWeaponIcon");

	private List<string> taoluNames;

	private PlayerEntity player => WorldManager.Instance.m_PlayerEntity;

	public bool IsDashLongPress
	{
		get
		{
			if (isDashDown)
			{
				return Time.time - dashDownTime > 0.5f;
			}
			return false;
		}
	}

	protected override void Awake()
	{
		base.Awake();
		m_root = base.transform.FindChildCustom("root");
		if (WorldManager.Instance.m_PlayerEntity != null)
		{
			playerName.SetLocalText(WorldManager.Instance.m_PlayerEntity.m_name);
		}
		else
		{
			playerName.SetLocalText("");
		}
		btn_Switch.onClick.AddListener(SwitchRoleTaoLu);
		btn_CallMa.onClick.AddListener(OnCallMaBtnClick);
		fll_Switch.fillAmount = 0f;
		txt_Switch.SetLocalText(string.Empty);
		ShowSwitchMask(isShow: false);
		int num = 0;
		for (num = 0; num < skills.Length; num++)
		{
			skills[num].index = num;
		}
		mentalSkill.index = num;
		SetPlayerQiDun(visible: false);
		if (!AppGame.Instance.m_MobileTest)
		{
			PointerInOutClickComponnet orAddComponent = m_ShouMingText.GetOrAddComponent<PointerInOutClickComponnet>();
			orAddComponent.On_MouseIn = delegate
			{
				go_ShoumingTip.SetActivate(active: true);
			};
			orAddComponent.On_MouseOut = delegate
			{
				go_ShoumingTip.SetActivate(active: false);
			};
		}
		go_ShoumingTip.SetActivate(active: false);
		m_MaIconKong = btn_CallMa.transform.FindChildCustom<Image>("MaIconKong");
		m_MaIcon = btn_CallMa.transform.FindChildCustom<Image>("MaIcon");
		try
		{
			CheckBottnCallMa();
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		if (AppGame.Instance.m_MobileTest)
		{
			btn_Dash.GetComponent<Animator>().enabled = false;
			dashTip.SetActivate(active: false);
			btn_Dash.onClick.AddListener(delegate
			{
				if (!PlayerController.Instance.m_PlayerStateComponent.OnLeftCtrlClick())
				{
					if (canEnterDaQingGong)
					{
						ChangeDashButtonState();
						PlayerController.Instance.m_PlayerStateComponent.EnterState(PlayerStateComponent.MoveState.MS_RUN_TAXUE);
					}
					else if (Time.time - dashDownTime <= 0.5f)
					{
						PlayerController.Instance.m_PlayerStateComponent.OnDashClick2(KeyCode.W);
					}
					if (dashButtonUpAction != null)
					{
						dashButtonUpAction();
					}
				}
			});
			PointerInOutClickComponnet orAddComponent2 = btn_Attack.GetOrAddComponent<PointerInOutClickComponnet>();
			orAddComponent2.On_MouseDown = delegate
			{
				isPressed = true;
			};
			orAddComponent2.On_MouseUp = delegate
			{
				isPressed = false;
			};
			btn_Dash.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseDown = delegate
			{
				Image component = btn_Dash.GetComponent<Image>();
				if (canEnterDaQingGong)
				{
					component.sprite = sp_DaQingGongButtonDown;
				}
				isDashDown = true;
				dashDownTime = Time.time;
			};
			btn_Dash.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseUp = delegate
			{
				isDashDown = false;
			};
			btn_Jump.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseDown = delegate
			{
				btn_Jump.transform.FindChildCustom<Image>("icon").color = Color.black;
				WorldManager.Instance.isJumpBtnDown = true;
				WorldManager.Instance.isJumpBtnHold = true;
			};
			btn_Jump.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseUp = delegate
			{
				btn_Jump.transform.FindChildCustom<Image>("icon").color = Color.white;
				WorldManager.Instance.isJumpBtnHold = false;
			};
		}
		btn_Jump.SetActivate(AppGame.Instance.m_MobileTest);
		btn_Dash.SetActivate(AppGame.Instance.m_MobileTest);
		if (btn_Aim != null)
		{
			btn_Aim.onClick.AddListener(AimTarget);
			btn_Aim.image.sprite = sp_aim[0];
		}
		qianXingSkills.SetActivate(active: false);
	}

	private void Attack()
	{
		PlayerController.Instance.RecodeInput(0);
		ParticleSystem[] componentsInChildren = btn_Attack.transform.GetComponentsInChildren<ParticleSystem>();
		foreach (ParticleSystem particleSystem in componentsInChildren)
		{
			if (!particleSystem.isPlaying)
			{
				particleSystem.Play();
			}
		}
	}

	private void AimTarget()
	{
		bool flag = WorldManager.Instance.AimTarget(isMobile: true);
		SwtichAimState(flag);
	}

	public void SwtichAimState(bool isAimed)
	{
		this.isAimed = isAimed;
		if (btn_Aim != null)
		{
			btn_Aim.image.sprite = sp_aim[isAimed ? 1 : 0];
		}
	}

	public void RefreshName()
	{
		txt_Name.SetLocalText(player.m_name);
		txt_Designation.SetLocalText(LocalString.renjianke);
		if (avator != null)
		{
			avator.sprite = Tools.GetIconSprite(IconType.IT_FileIcon, $"{WorldManager.Instance.m_PlayerEntity.modelClothesId}");
		}
		if (!(jingjie != null))
		{
			return;
		}
		int num = 0;
		foreach (JingJieNodeInfo value in JingJie_graph.allNodeInfoList.Values)
		{
			value.nodeId = WorldManager.Instance.m_PlayerEntity.m_JingJieGraphMgr.GetNodeId(value.nodeGroupId);
			value.isActive = WorldManager.Instance.m_PlayerEntity.m_JingJieGraphMgr.IsNodeActive(value.nodeId);
			if (!value.isActive)
			{
				break;
			}
			num++;
		}
		jingjie.sprite = sp_jingjie[num];
	}

	private void Start()
	{
		BindPlayer();
		if (!AppGame.Instance.m_MobileTest)
		{
			animTarget.anchoredPosition = rtfs_Pos[0].anchoredPosition;
		}
		SetKeyTexts();
		ShowOrHideName();
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
	}

	public void BindPlayer()
	{
		if (WorldManager.Instance.m_PlayerEntity != null)
		{
			playerAttri = player.m_AttriManager;
			txt_Name.SetLocalText(player.m_name);
			txt_Designation.SetLocalText(LocalString.renjianke);
			RefreshWeaponIcon();
			SwitchKeyCode(!WorldManager.Instance.IsShouBing());
			SwitchKeyCodeBg(!WorldManager.Instance.IsShouBing());
			RefreshAllSkill();
		}
	}

	public void RefreshAllSkill()
	{
		ClearSkillUIData();
		Refresh(SpellType.ST_ZHAOSHI, WorldManager.Instance.m_PlayerEntity.m_SpellManager.curTaoluType);
		Refresh(SpellType.ST_AOYI, WorldManager.Instance.m_PlayerEntity.m_SpellManager.curTaoluType);
		Refresh(SpellType.ST_GONGTI, WorldManager.Instance.m_PlayerEntity.m_SpellManager.curTaoluType);
	}

	private void Update()
	{
		SwitchKeyCodeBg(!WorldManager.Instance.IsShouBing());
		SwitchKeyCode(!WorldManager.Instance.IsShouBing());
		if (WorldManager.Instance.m_bEnterEditMode || (PlayerController.Instance != null && !PlayerController.Instance.m_AllowPlayerAction) || LunDaoMainView.Instance != null)
		{
			return;
		}
		PlayerData();
		MainViewSettings x_Instance = MainViewSettings.X_Instance;
		if ((object)x_Instance == null || x_Instance.curUIOtherType != CurUIOtherType.Nomal)
		{
			return;
		}
		MainViewSettings x_Instance2 = MainViewSettings.X_Instance;
		if ((object)x_Instance2 != null && x_Instance2.curUIType.Count > 0)
		{
			return;
		}
		UpdateListenerSkill();
		if (Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.Skillfast1) || (WorldManager.Instance.IsEnabledMainShouBing() && WorldManager.Instance.m_PlayerInputAction.Main.JiNeng1.WasPerformedThisFrame()))
		{
			OnCastSkill(0);
		}
		if (Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.Skillfast2) || (WorldManager.Instance.IsEnabledMainShouBing() && WorldManager.Instance.m_PlayerInputAction.Main.JiNeng2.WasPerformedThisFrame()))
		{
			OnCastSkill(1);
		}
		if (Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.Skillfast3) || (WorldManager.Instance.IsEnabledMainShouBing() && WorldManager.Instance.m_PlayerInputAction.Main.JiNeng3.WasPerformedThisFrame()))
		{
			OnCastSkill(2);
		}
		if (Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.Skillfast4) || (WorldManager.Instance.IsEnabledMainShouBing() && WorldManager.Instance.m_PlayerInputAction.Main.JiNeng4.WasPerformedThisFrame()))
		{
			OnCastSkill(3);
		}
		if (Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.MentalSkill) || (WorldManager.Instance.IsEnabledMainShouBing() && WorldManager.Instance.m_PlayerInputAction.Main.XinFa.WasPerformedThisFrame()))
		{
			OnCastMental();
		}
		if (Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.SwtichSkill) || (WorldManager.Instance.IsEnabledMainShouBing() && WorldManager.Instance.m_PlayerInputAction.Main.QieHuanWuXue.WasPerformedThisFrame()))
		{
			if (MainView.instance.CheckMouseState(MouseScrollState.NPCSelection))
			{
				MainView.instance.MoveSelectInteractDown();
			}
			else if (WorldManager.Instance.m_PlayerEntity.m_ShowOrHideButtons)
			{
				SwitchRoleTaoLu();
			}
		}
		if ((Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.NpcInteract) || (WorldManager.Instance.IsEnabledMainShouBing() && WorldManager.Instance.m_PlayerInputAction.Main.Intereact.WasPerformedThisFrame())) && listenerSkill != null && listenerSkill.spellProto != null)
		{
			listenerSkill.OnCastSkill();
		}
		try
		{
			CheckBottnCallMa();
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		if (isPressed)
		{
			Attack();
		}
	}

	private void CheckBottnCallMa()
	{
		if (!(Time.realtimeSinceStartup - m_CheckBottnCallMaTime <= 1f) && !(WorldManager.Instance == null) && WorldManager.Instance.m_PlayerEntity != null)
		{
			m_CheckBottnCallMaTime = Time.realtimeSinceStartup;
			Item item = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItem(9);
			m_MaIconKong.SetActivate(item == null);
			m_MaIcon.SetActivate(item != null);
			if (AppGame.Instance.m_MobileTest)
			{
				Color color = btn_CallMa.image.color;
				color.a = ((item == null) ? 0.7f : 1f);
				btn_CallMa.image.color = color;
			}
			if (item != null)
			{
				m_MaIcon.sprite = item.Icon_NOS();
			}
		}
	}

	private void PlayerData()
	{
		if (player == null || WorldManager.Instance.m_bEnterEditMode)
		{
			return;
		}
		playerAttri = player.m_AttriManager;
		fill_HP.fillAmount = (float)playerAttri.GetAttriResult(AttriType.FieldHp) / (float)playerAttri.GetAttriResult(AttriType.HpMax);
		fill_MP.fillAmount = (float)playerAttri.GetAttriResult(AttriType.FieldMp) / (float)playerAttri.GetAttriResult(AttriType.MpMax);
		slider_HpLight.SetActivate((double)fill_HP.fillAmount <= 0.99);
		slider_HpLight.value = fill_HP.fillAmount;
		if (Mathf.Abs(fill_HPBuffer.fillAmount - fill_HP.fillAmount) > 0.005f)
		{
			m_HpBufferFTime += Time.deltaTime;
			if (m_HpBufferFTime >= m_BufferFInterval)
			{
				fill_HPBuffer.fillAmount = Mathf.Lerp(fill_HPBuffer.fillAmount, fill_HP.fillAmount, Time.deltaTime * 2f);
			}
		}
		else
		{
			fill_HPBuffer.fillAmount = fill_HP.fillAmount;
			m_HpBufferFTime = 0f;
		}
		if (Mathf.Abs(fill_MPBuffer.fillAmount - fill_MP.fillAmount) > 0.005f)
		{
			m_MpBufferFTime += Time.deltaTime;
			if (m_MpBufferFTime >= m_BufferFInterval)
			{
				fill_MPBuffer.fillAmount = Mathf.Lerp(fill_MPBuffer.fillAmount, fill_MP.fillAmount, Time.deltaTime * 2f);
			}
		}
		else
		{
			fill_MPBuffer.fillAmount = fill_MP.fillAmount;
			m_MpBufferFTime = 0f;
		}
		if (m_PlayerDataCD > 0f)
		{
			m_PlayerDataCD -= Time.deltaTime;
			return;
		}
		m_PlayerDataCD = m_PlayerDataInterval;
		RefreshText();
		if (PlayerQuest.m_PlayerDeadTime != -1)
		{
			m_ShouMingImg.SetActivate(active: true);
			int num = (int)((double)PlayerQuest.m_PlayerDeadTime - PlayerQuest.mainQuestTimeSecond);
			if (num > 0)
			{
				float num2 = Mathf.Max(0f, (float)((double)(1f * (float)num) / ((double)PlayerQuest.m_PlayerDeadTime - PlayerQuest.m_LastPlayerAddDeadTimeTime)));
				m_ShouMingFill.fillAmount = num2;
				if (m_ShouMingFill.fillAmount <= 1f / 3f)
				{
					m_ShouMingText.SetLocalText(LocalString.jieshu);
				}
				else
				{
					m_ShouMingText.SetLocalText(LocalString.jieshu2);
				}
				m_ShouMingRemainText.SetLocalText(LocalString.remaindays, Tools.GetRemainDayCount(num));
				m_SliderShouming.value = num2;
				if (m_SliderShouming.value <= 0.5f)
				{
					m_PointShouming.sprite = sp_ShoumingPoint[1];
					m_ImageShouming.sprite = sp_ShoumingBg[1];
				}
				else
				{
					m_PointShouming.sprite = sp_ShoumingPoint[0];
					m_ImageShouming.sprite = sp_ShoumingBg[0];
				}
			}
			else
			{
				m_SliderShouming.value = 0f;
				m_ShouMingText.SetLocalText(LocalString.jieshu3);
				m_ShouMingFill.fillAmount = 0f;
				m_ShouMingRemainText.SetLocalText(LocalString.deaddays, Tools.GetRemainDayCount(-num));
			}
		}
		else
		{
			m_ShouMingImg.SetActivate(active: false);
			m_ShouMingText.SetLocalText("");
		}
	}

	public void RefreshText()
	{
		if (player != null)
		{
			playerAttri = player.m_AttriManager;
			if (playerAttri != null)
			{
				txt_Vigor.SetLocalText(playerAttri?.GetAttriResult(AttriType.FieldJingLi).ToString());
				txt_Money.SetLocalText(playerAttri?.GetAttriResult(AttriType.Money).ToString());
				txt_Reputation.SetLocalText(playerAttri?.GetAttriResult(AttriType.XiuWei).ToString());
				txt_Morality.SetLocalText(playerAttri?.GetAttriResult(AttriType.GanWu).ToString());
				txt_Qinggongzhi.SetLocalText(playerAttri.GetAttriResult(AttriType.FieldQingGong).ToString());
			}
		}
	}

	public void SetKeyTexts()
	{
		skills[0].SetKeyText(KeyValue.Skillfast1);
		skills[1].SetKeyText(KeyValue.Skillfast2);
		skills[2].SetKeyText(KeyValue.Skillfast3);
		skills[3].SetKeyText(KeyValue.Skillfast4);
		mentalSkill.SetKeyText(KeyValue.MentalSkill);
	}

	private void SwitchKeyCodeBg(bool isKey = true)
	{
		if (AppGame.Instance.m_MobileTest)
		{
			for (int i = 0; i < skills.Length; i++)
			{
				skills[i].HideAll();
			}
			for (int j = 0; j < lt_keys.Length; j++)
			{
				lt_keys[j].SetActivate(active: false);
			}
			txt_callMa.SetActivate(active: false);
			img_callMa.SetActivate(active: false);
			mentalSkill.GetComponent<SkillItemUI>().HideAll();
		}
		else
		{
			for (int k = 0; k < skills.Length; k++)
			{
				skills[k].SwitchKeyCodeBg(isKey);
			}
			for (int l = 0; l < lt_keys.Length; l++)
			{
				lt_keys[l].SetActivate(!isKey);
			}
			txt_callMa.SetActivate(isKey);
			img_callMa.SetActivate(!isKey);
			mentalSkill.GetComponent<SkillItemUI>().SwitchKeyCodeBg(isKey);
		}
	}

	private bool OnMPEventHandler(MPEventArgs args)
	{
		switch (args.Type)
		{
		case MPETypes.Switch_Rein:
			SetKeyTexts();
			RefreshWeaponIcon();
			SwitchKeyCodeBg(!WorldManager.Instance.IsShouBing());
			SwitchKeyCode(!WorldManager.Instance.IsShouBing());
			return true;
		case MPETypes.TeamMateChanged:
			ShowOrHideName();
			break;
		case MPETypes.SettingsChanged:
			SetSkillKeyScale();
			break;
		}
		return false;
	}

	private void ShowOrHideName()
	{
		List<long> deployInfo = TeamManager.Instance.GetDeployInfo();
		if (deployInfo == null || deployInfo.Count == 0)
		{
			playerName.SetActivate(active: false);
		}
		else
		{
			playerName.SetActivate(active: true);
		}
	}

	public void OnCastSkill(int index)
	{
		if (!PlayerController.Instance.m_AllowPlayerAction)
		{
			return;
		}
		if (PlayerController.Instance.HasFlag(15))
		{
			SpellPrototype spellPrototype = null;
			bool flag = false;
			for (int i = 0; i < skills.Length; i++)
			{
				if (skills[i].spellProto != null)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				while (spellPrototype == null)
				{
					index = UnityEngine.Random.Range(0, skills.Length + 1);
					spellPrototype = ((index == skills.Length) ? mentalSkill.spellProto : skills[index].spellProto);
				}
				if (index != skills.Length)
				{
					skills[index].OnCastSkill();
				}
				else
				{
					mentalSkill.OnCastSkill();
				}
			}
		}
		else if (index != skills.Length)
		{
			skills[index].OnCastSkill();
		}
		else
		{
			mentalSkill.OnCastSkill();
		}
		if (PlayerController.Instance != null)
		{
			PlayerController.Instance.SetInSightCombat(set: true);
			PlayerController.Instance.m_bOutOfCombatCheckTime = PlayerController.OUTOFCOMBAT_TIME;
		}
	}

	public void OnCastMental()
	{
		mentalSkill.OnCastSkill();
	}

	public void TransitionUI(bool show)
	{
		if (AppGame.Instance.m_MobileTest || !AppGame.Instance.useOldMainView)
		{
			show = true;
		}
		if (m_TransitionUI != null)
		{
			StopCoroutine(m_TransitionUI);
			m_TransitionUI = null;
		}
		m_TransitionUI = StartCoroutine(ShowPlayerStatus(show));
	}

	private IEnumerator ShowPlayerStatus(bool show)
	{
		if (show)
		{
			animTarget.SetActivate(show);
			if (MonoSingleton<PlayerStatusUI>.Instance != null)
			{
				MonoSingleton<PlayerStatusUI>.Instance.Refresh(SpellType.ST_ZHAOSHI, WorldManager.Instance.m_PlayerEntity.m_SpellManager.curTaoluType);
				MonoSingleton<PlayerStatusUI>.Instance.Refresh(SpellType.ST_AOYI, WorldManager.Instance.m_PlayerEntity.m_SpellManager.curTaoluType);
				MonoSingleton<PlayerStatusUI>.Instance.Refresh(SpellType.ST_GONGTI, WorldManager.Instance.m_PlayerEntity.m_SpellManager.curTaoluType);
			}
		}
		float endValue = (show ? rtfs_Pos[0].anchoredPosition.y : rtfs_Pos[1].anchoredPosition.y);
		if (!AppGame.Instance.m_MobileTest)
		{
			animTarget.DOAnchorPosY(endValue, transitionTime);
		}
		SetSkillKeyScale();
		if (!show)
		{
			animTarget.SetActivate(show);
		}
		m_TransitionUI = null;
		RefreshWeaponIcon();
		yield return null;
	}

	private void SetSkillKeyScale()
	{
		if (AppGame.Instance.m_MobileTest)
		{
			animTarget.parent.localScale = Vector2.one * ((GameSaving.Instance.skillKeyScale == 0) ? 1f : 0.6f);
		}
	}

	public void RefreshSkillUI(List<long> skillIDs)
	{
		for (int i = 0; i < skills.Length; i++)
		{
			if (i < skillIDs.Count)
			{
				skills[i].RefreshUI(skillIDs[i]);
			}
			else
			{
				skills[i].RefreshUI(0L);
			}
		}
	}

	public void ClearSkillUIData()
	{
		for (int i = 0; i < skills.Length; i++)
		{
			skills[i].OnClearData();
		}
		mentalSkill.OnClearData();
	}

	public void CheckSkillsCoolDownState()
	{
		for (int i = 0; i < skills.Length; i++)
		{
			skills[i].CheckSkillChainCoolDownState();
		}
	}

	private void RefreshSkillUIBySpellType(SpellType type, int[] skillids)
	{
		int num = 0;
		switch (type)
		{
		case SpellType.ST_ZHAOSHI:
			num = 0;
			break;
		case SpellType.ST_AOYI:
			num = skillids.Length / 2;
			break;
		case SpellType.ST_GONGTI:
			RefreshMentalUI(skillids[0]);
			break;
		}
		if (type != SpellType.ST_GONGTI)
		{
			int num2 = 0;
			while (num2 < skills.Length / 2)
			{
				skills[num++].RefreshUI(skillids[num2++]);
			}
		}
	}

	public void RefreshMentalUI(long mentalID)
	{
		mentalSkill.RefreshUI(mentalID);
	}

	public void Refresh(SpellType _spellType, TAOLU_TYPE _taoluType)
	{
		using (sRefresh.Auto())
		{
			List<long> list = new List<long>();
			List<long> list2 = new List<long>();
			List<long> list3 = new List<long>();
			switch (_spellType)
			{
			case SpellType.ST_ZHAOSHI:
			case SpellType.ST_AOYI:
				if (WorldManager.Instance.m_PlayerEntity.m_SpellManager.curTaoluType == _taoluType)
				{
					list2 = WorldManager.Instance.m_PlayerEntity.m_SpellManager.GetEquipSpell(SpellType.ST_ZHAOSHI, _taoluType);
					list3 = WorldManager.Instance.m_PlayerEntity.m_SpellManager.GetEquipSpell(SpellType.ST_AOYI, _taoluType);
					list.AddRange(list2);
					list.AddRange(list3);
					RefreshSkillUI(list);
				}
				break;
			case SpellType.ST_GONGTI:
			{
				long equipSpell = WorldManager.Instance.m_PlayerEntity.m_SpellManager.GetEquipSpell(SpellType.ST_GONGTI, _taoluType, 0);
				RefreshMentalUI(equipSpell);
				break;
			}
			}
		}
	}

	public void SwitchRoleTaoLu()
	{
		if (!(PlayerController.Instance == null) && !PlayerController.Instance.IsDead() && PlayerController.Instance.IsInIdleOrRun() && !Tools.HasOtherViewOpen() && PlayerController.Instance.m_PlayerStateComponent.GetMoveState() != PlayerStateComponent.MoveState.MS_SWIM && PlayerController.Instance.m_PlayerStateComponent.GetMoveState() != PlayerStateComponent.MoveState.MS_SWIMIDLE && PlayerController.Instance.m_PlayerEntity.m_ShowOrHideButtons)
		{
			if (m_SwitchTaoLuCoroutine != null)
			{
				AppGame.Instance.StopCoroutine(m_SwitchTaoLuCoroutine);
				m_SwitchTaoLuCoroutine = null;
			}
			AudioController.PlayBtn("system_wuxueqie");
			WorldManager.Instance?.m_PlayerEntity?.m_SpellManager?.SwitchMainRoleTaoLu();
			m_SwitchTaoLuCoroutine = AppGame.Instance.StartCoroutine(SwitchTaoLu());
			ShowSwitchMask(isShow: true);
		}
	}

	private void ShowSwitchMask(bool isShow)
	{
		if (switchMasks == null)
		{
			return;
		}
		foreach (Image switchMask in switchMasks)
		{
			switchMask.SetActivate(isShow);
		}
	}

	public void OnCallMaBtnClick()
	{
		WorldManager.Instance?.JiaoMa();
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

	private string GetDes(KeyData data)
	{
		string result = string.Empty;
		if (data != null)
		{
			if (data.first != KeyCode.None)
			{
				result = data.first.ToString();
			}
			else if (data.second != KeyCode.None)
			{
				result = data.second.ToString();
			}
		}
		return result;
	}

	public void RefreshWeaponIcon()
	{
		using (sRefreshWeaponIcon.Auto())
		{
			taoluNames = new List<string>
			{
				LocalString.sword,
				LocalString.knife,
				LocalString.spear,
				LocalString.fist,
				"",
				LocalString.attriName_anqi
			};
			KeyData keyCodeData = GetKeyCodeData(1, 10);
			txt_SwitchKeyCode.SetLocalText(GetDes(keyCodeData));
			int curTaoluType = (int)WorldManager.Instance.m_PlayerEntity.m_SpellManager.curTaoluType;
			weapon.sprite = sp_weapon[curTaoluType];
			weapon.SetNativeSize();
			if (taoluText != null)
			{
				taoluText.SetLocalText(taoluNames[curTaoluType]);
			}
			if (AppGame.Instance.m_MobileTest)
			{
				Sprite sprite = null;
				int num = WorldManager.Instance.m_PlayerEntity.m_SpellManager.GetNextTaoLuIndex();
				if (num == 4)
				{
					num++;
				}
				sprite = sp_weapon[num % sp_weapon.Length];
				nextWeapon.sprite = sprite;
				nextWeapon.SetNativeSize();
				if (attackIcon != null)
				{
					attackIcon.sprite = sp_attack[curTaoluType];
					attackIcon.SetNativeSize();
				}
			}
		}
	}

	public void SwitchKeyCode(bool isKey = true)
	{
		if (AppGame.Instance.m_MobileTest)
		{
			txt_SwitchKeyCode.gameObject.SetActive(value: false);
			img_SwitchKeyCode.gameObject.SetActive(value: false);
		}
		else
		{
			txt_SwitchKeyCode.gameObject.SetActive(isKey);
			img_SwitchKeyCode.gameObject.SetActive(!isKey);
		}
	}

	private IEnumerator SwitchTaoLu()
	{
		MainView.instance.PlayerBattling(show: true);
		float switchInterval = 6f;
		if (WorldManager.Instance?.m_PlayerEntity?.m_SpellManager != null)
		{
			switchInterval = WorldManager.Instance.m_PlayerEntity.m_SpellManager.GetSwitchTaoLuCD();
		}
		RefreshWeaponIcon();
		while (WorldManager.Instance.m_PlayerEntity.m_SpellManager.m_ChangeSpellCDTimer > 0f && switchInterval > 0f)
		{
			fll_Switch.fillAmount = 1f;
			txt_Switch.SetLocalText(WorldManager.Instance.m_PlayerEntity.m_SpellManager.m_ChangeSpellCDTimer.ToString("#0.0"));
			yield return null;
		}
		fll_Switch.fillAmount = 0f;
		txt_Switch.SetLocalText(string.Empty);
		ShowSwitchMask(isShow: false);
		MainView.instance.PlayerBattling(CameraControllerNew.Instance.m_CameraFarAway);
	}

	public void SetPlayerQiDun(bool visible, float value = 0f)
	{
		fill_QiDun.SetActivate(visible);
		if (fill_QiDun.gameObject.activeSelf)
		{
			fill_QiDun.fillAmount = value;
		}
	}

	private void OnDisable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
	}

	public void EnterQianXing()
	{
		qianXingSkills.SetActivate(active: true);
		TransitionUI(show: false);
	}

	public void ExitQianXing()
	{
		qianXingSkills.SetActivate(active: false);
	}

	private void UpdateListenerSkill()
	{
		long availableSlayListenerSkill = Singleton<ListenerSpellManager>.Instance.GetAvailableSlayListenerSkill(WorldManager.Instance.m_PlayerEntity.guid);
		if (listenerSkill != null)
		{
			listenerSkill.RefreshSlayListenerSkillUI(availableSlayListenerSkill);
		}
		SpellListener availableReplaceListenerSkill = Singleton<ListenerSpellManager>.Instance.GetAvailableReplaceListenerSkill(WorldManager.Instance.m_PlayerEntity.guid);
		if (availableReplaceListenerSkill != null)
		{
			for (int i = 0; i < skills.Length; i++)
			{
				if (skills[i] != null && skills[i].GetOriginalSkillId() > 0 && skills[i].GetOriginalSkillId() == availableReplaceListenerSkill.GetHud())
				{
					skills[i].RefreshReplaceListenerSkillUI(availableReplaceListenerSkill.skillId);
				}
			}
			if (mentalSkill != null && mentalSkill.GetOriginalSkillId() > 0 && mentalSkill.GetOriginalSkillId() == availableReplaceListenerSkill.GetHud())
			{
				mentalSkill.RefreshReplaceListenerSkillUI(availableReplaceListenerSkill.skillId);
			}
			return;
		}
		for (int j = 0; j < skills.Length; j++)
		{
			if (skills[j] != null)
			{
				skills[j].RefreshReplaceListenerSkillUI(0L);
			}
		}
		if (mentalSkill != null)
		{
			mentalSkill.RefreshReplaceListenerSkillUI(0L);
		}
	}

	public void SwitchDashIcon(bool bDaQingGong)
	{
		if (!bDaQingGong)
		{
			dashButtonUpAction = null;
			isDashDown = false;
		}
		if (canEnterDaQingGong != bDaQingGong)
		{
			if (bDaQingGong && isDashDown)
			{
				dashButtonUpAction = ChangeDashButtonState;
			}
			else
			{
				ChangeDashButtonState();
			}
		}
	}

	private void ChangeDashButtonState()
	{
		if (!AppGame.Instance.m_MobileTest)
		{
			dashButtonUpAction = null;
			return;
		}
		canEnterDaQingGong = !canEnterDaQingGong;
		Animator component = btn_Dash.GetComponent<Animator>();
		Image component2 = btn_Dash.GetComponent<Image>();
		component.enabled = canEnterDaQingGong;
		component2.sprite = sp_DashButton[canEnterDaQingGong ? 1 : 0];
		if (canEnterDaQingGong)
		{
			component.Play("DashButtonTips", 0, 0f);
		}
		else
		{
			dashTip.SetActivate(active: false);
		}
		dashButtonUpAction = null;
	}
}
