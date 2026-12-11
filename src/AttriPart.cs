using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DG.Tweening;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AttriPart : SelectablePanelHolder
{
	private bool showEquip;

	public Button state;

	private TextMeshProUGUI txt_State;

	public TextMeshProUGUI txt_Name;

	public Image jingjie;

	public TextMeshProUGUI txt_Name_Growth;

	public Image jingjie_Growth;

	public List<Sprite> jingjieSp;

	private TextMeshProUGUI[] txts_Text;

	private TextMeshProUGUI[] talentTitles;

	private TextMeshProUGUI[] talentDeses;

	private Dictionary<AttriType, TextMeshProUGUI> attriTexts;

	public RectTransform attriTogGroup;

	public Toggle[] attriToggle;

	public Transform attriLayout;

	private TextMeshProUGUI[] txts_AttriName;

	private TextMeshProUGUI[] txts_AttriValue;

	private TextMeshProUGUI[] txts_AttriLevel;

	private Image[] fill_Attri;

	public Toggle[] shotcutTog;

	private Image[][] imgs_ShotcutIcon;

	private TextMeshProUGUI[][] txts_ShotcutAmount;

	public Transform shotcut;

	private int lastselectedShotcutIndex = -1;

	private int selectedShotcutIndex = -1;

	private PlayerAttriAndBagView parent;

	public ControllerEquipPart equipPart;

	public Button btn_StoragePartMask;

	public CanvasGroup cg_AttriEquip;

	public RectTransform PosIn;

	public RectTransform PosOut;

	public Transform talentContent;

	public Transform talentRoot;

	public Transform selfTalent;

	private Vector3 attriGroupPosIn;

	private Vector3 attriGroupPosOut;

	public string selectedShotcut = string.Empty;

	public bool selectedEquipPart;

	public bool selectedShotcutPart;

	public JingMaiYinDaoView yindaoView;

	public ScrollRect scrollRect;

	public Scrollbar scrollbar;

	public GameObject equipParent;

	public GameObject shotcutParent;

	public GameObject toggleParent;

	public GameObject attriLayoutParent;

	public bool yindao;

	public GameObject fangjvParent;

	public GameObject yaopingParent;

	public GameObject talentPrefab;

	public List<Sprite> talentSprites;

	public Button btnLeaveTeam;

	public Button btnTeamState;

	public TextMeshProUGUI textTeamState;

	public Sprite[] sp_BtnState;

	public Image img_BtnState;

	public TextMeshProUGUI zhuangbeiText;

	public TextMeshProUGUI propText;

	public TextMeshProUGUI[] TextTogList;

	public Color[] togtextColor;

	public NpcEntity targetNpcEntity
	{
		get
		{
			if (LearnViewNew.Instance.isShowNpc)
			{
				return LearnViewNew.Instance.npcEntity;
			}
			return WorldManager.Instance.m_PlayerEntity;
		}
	}

	private new void OnEnable()
	{
		base.OnEnable();
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.Character);
	}

	private new void OnDisable()
	{
		base.OnDisable();
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.Character);
	}

	private new void Awake()
	{
		base.Awake();
		if (state != null)
		{
			state.onClick.RemoveAllListeners();
			state.onClick.AddListener(OnStateBtnClick);
			txt_State = state.GetComponentInChildren<TextMeshProUGUI>();
		}
		if (btn_StoragePartMask != null)
		{
			btn_StoragePartMask.onClick.RemoveAllListeners();
			btn_StoragePartMask.onClick.AddListener(delegate
			{
				MPEventArgs args = new MPEventArgs(MPETypes.ROLEVIEWSHOTCUT);
				MPEventManager.Instance.AddNewEvent(args);
				MPEventArgs args2 = new MPEventArgs(MPETypes.ROLEEQUIPCHOOSE);
				MPEventManager.Instance.AddNewEvent(args2);
				btn_StoragePartMask.SetActivate(active: false);
				_ = yindao;
				selectedEquipPart = false;
				selectedShotcutPart = false;
			});
		}
		attriTexts = new Dictionary<AttriType, TextMeshProUGUI>();
		txts_Text = new TextMeshProUGUI[4];
		for (int num = 0; num < txts_Text.Length; num++)
		{
			txts_Text[num] = talentContent.GetChildComponentRecursively<TextMeshProUGUI>($"Text{num}");
		}
		for (int num2 = 0; num2 < 95; num2++)
		{
			TextMeshProUGUI childComponentRecursively = base.transform.GetChildComponentRecursively<TextMeshProUGUI>(num2.ToString());
			if (childComponentRecursively != null && childComponentRecursively.gameObject.activeInHierarchy)
			{
				attriTexts.Add((AttriType)num2, childComponentRecursively);
			}
		}
		RefreshTalent();
		for (int num3 = 0; num3 < attriToggle.Length; num3++)
		{
			attriToggle[num3].onValueChanged.RemoveAllListeners();
			attriToggle[num3].onValueChanged.AddListener(OnAttriTogClick);
		}
		int childCount = attriLayout.childCount;
		txts_AttriName = new TextMeshProUGUI[childCount];
		txts_AttriValue = new TextMeshProUGUI[childCount];
		txts_AttriLevel = new TextMeshProUGUI[childCount];
		fill_Attri = new Image[childCount];
		for (int num4 = 0; num4 < childCount; num4++)
		{
			txts_AttriName[num4] = attriLayout.GetChild(num4).GetChildComponentRecursively<TextMeshProUGUI>("AttriName");
			txts_AttriValue[num4] = attriLayout.GetChild(num4).GetChildComponentRecursively<TextMeshProUGUI>("Value");
			txts_AttriLevel[num4] = attriLayout.GetChild(num4).GetChildComponentRecursively<TextMeshProUGUI>("Level");
			fill_Attri[num4] = attriLayout.GetChild(num4).GetChildComponentRecursively<Image>("Fill");
		}
		for (int num5 = 0; num5 < shotcutTog.Length; num5++)
		{
			shotcutTog[num5].onValueChanged.RemoveAllListeners();
			shotcutTog[num5].onValueChanged.AddListener(OnShotcutTogClick);
		}
		imgs_ShotcutIcon = new Image[2][];
		txts_ShotcutAmount = new TextMeshProUGUI[2][];
		for (int num6 = 0; num6 < 2; num6++)
		{
			imgs_ShotcutIcon[num6] = new Image[4];
			txts_ShotcutAmount[num6] = new TextMeshProUGUI[4];
			for (int num7 = 0; num7 < 4; num7++)
			{
				imgs_ShotcutIcon[num6][num7] = shotcut.GetChildComponentRecursively<Transform>($"cut{num6}{num7}").GetChildComponentRecursively<Image>("Icon");
				txts_ShotcutAmount[num6][num7] = shotcut.GetChildComponentRecursively<Transform>($"cut{num6}{num7}").GetChildComponentRecursively<TextMeshProUGUI>("Amount");
			}
		}
		if (scrollbar != null)
		{
			scrollbar.onValueChanged.AddListener(CheckYinDaoShowBtn);
		}
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnStoragePartChange));
		MPEventManager instance2 = MPEventManager.Instance;
		instance2.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance2.onMPEvent, new MPEventManager.OnEventHandler(OnStoragePartChange));
		btnLeaveTeam.onClick.AddListener(BtnLeaveTeamClick);
		btnTeamState.onClick.AddListener(BtnTeamStateClick);
		if (scrollRect != null)
		{
			scrollRect.GetOrAddComponent<ScrollViewDebug>();
		}
	}

	private void RefreshZhenShiJiangHuAttri()
	{
		foreach (AttriType item in AppGame.Instance.zhenShiJiangHuHideAttriType)
		{
			if (attriTexts.TryGetValue(item, out var value))
			{
				value.SetActivate(!AppGame.Instance.IsZhenShiJiangHu);
			}
		}
	}

	private void RefreshTalent()
	{
		int num = targetNpcEntity.GetNpcTalents()?.Count ?? 0;
		talentTitles = new TextMeshProUGUI[(num <= 3) ? 3 : num];
		talentDeses = new TextMeshProUGUI[(num <= 3) ? 3 : num];
		for (int i = 0; i < talentRoot.childCount; i++)
		{
			talentRoot.GetChild(i).SetActivate(active: false);
		}
		for (int j = 0; j < talentTitles.Length; j++)
		{
			Transform childComponentRecursively = talentRoot.GetChildComponentRecursively<Transform>($"Talent{j}");
			if (childComponentRecursively == null)
			{
				GameObject obj = UnityEngine.Object.Instantiate(talentPrefab, talentRoot);
				obj.name = $"Talent{j}";
				childComponentRecursively = obj.transform;
			}
			childComponentRecursively.SetActivate(active: true);
			talentTitles[j] = childComponentRecursively.GetChild(1).GetComponent<TextMeshProUGUI>();
			talentDeses[j] = childComponentRecursively.GetChild(2).GetComponent<TextMeshProUGUI>();
		}
	}

	private void RefreshSelfTalent(List<int> talents)
	{
		if (!AppGame.Instance.m_MobileTest)
		{
			return;
		}
		PlayerPrototype playerInfoByGroupId = PlayerPrototype.GetPlayerInfoByGroupId(WorldManager.Instance.m_PlayerEntity.playerPrototypeGroupId);
		int num = -1;
		for (int i = 0; i < talents.Count; i++)
		{
			if (talents[i] == playerInfoByGroupId.talentIdXianTian)
			{
				num = i;
				break;
			}
		}
		if (num != -1)
		{
			Talentprotype infoById = Talentprotype.GetInfoById(talents[num]);
			selfTalent.GetChild(0).GetComponent<Image>();
			TextMeshProUGUI component = selfTalent.GetChild(1).GetComponent<TextMeshProUGUI>();
			TextMeshProUGUI component2 = selfTalent.GetChild(2).GetComponent<TextMeshProUGUI>();
			if (infoById != null)
			{
				component.SetLocalText(Stringlang.GetStr(infoById.name));
				component2.SetLocalText(DataManager.GetOrigStringLangByStr(Stringlang.GetStr(infoById.desc)));
				selfTalent.SetActivate(active: true);
				if (AppGame.Instance.m_MobileTest)
				{
					selfTalent.transform.parent.GetChild(0).GetComponent<Image>().sprite = talentSprites[infoById.quality];
					LayoutRebuilder.ForceRebuildLayoutImmediate(component2.rectTransform);
					LayoutRebuilder.ForceRebuildLayoutImmediate(selfTalent as RectTransform);
				}
			}
			else
			{
				selfTalent.SetActivate(active: false);
				if (Debuger.EnableLog)
				{
					Debuger.Log("缺失天赋:" + talents[num]);
				}
			}
			talents.RemoveAt(num);
		}
		else
		{
			selfTalent.SetActivate(active: false);
		}
	}

	private void CheckYinDaoShowBtn(float value)
	{
		if (!yindao || !(value <= 0.2f))
		{
			return;
		}
		yindaoView.btn.SetActivate(active: true);
		yindaoView.btn.onClick.RemoveAllListeners();
		yindaoView.btn.onClick.AddListener(delegate
		{
			yindaoView.OnNext(1, delegate
			{
				yindaoView.AddUICanvas(fangjvParent);
			});
		});
	}

	public void CloseYinDao()
	{
		yindao = false;
		LearnViewNew.Instance.m_DisableEscClose = false;
		LearnViewNew.Instance.m_IsYingDao = false;
		LearnViewNew.Instance.btn_Close.interactable = true;
		LearnViewNew.Instance.OnClickClose();
	}

	public void OpenYinDao()
	{
		if (WorldManager.Instance.m_PlayerEntity.m_Yindao.Contains(10))
		{
			return;
		}
		yindao = true;
		yindaoView.OnInit();
		yindaoView.AddUICanvas(scrollRect.gameObject);
		yindaoView.btn_AttriNext.onClick.AddListener(delegate
		{
			yindaoView.OnNext(5, delegate
			{
				yindaoView.AddUICanvas(toggleParent);
			});
		});
		LearnViewNew.Instance.m_DisableEscClose = true;
		LearnViewNew.Instance.btn_Close.interactable = false;
	}

	public void OnInit(PlayerAttriAndBagView parent)
	{
		this.parent = parent;
		SetTeamButtonState();
		shotcut.SetActivate(!LearnViewNew.Instance.isShowNpc);
		showEquip = false;
		if (!AppGame.Instance.m_MobileTest)
		{
			attriTogGroup.anchoredPosition = new Vector2(0f, attriTogGroup.anchoredPosition.y);
			OnStateBtnClick();
		}
		OnReset();
		if (!AppGame.Instance.m_MobileTest)
		{
			cg_AttriEquip.SetActivate(active: true);
			InitGrowth();
			InitEquip();
		}
		if (LearnViewNew.Instance.isShowNpc)
		{
			textTeamState.SetLocalText(TeamManager.Instance.IsInDeployTeam(LearnViewNew.Instance.npcEntity.guid) ? LocalString.xiazhen : LocalString.shangzhen);
		}
	}

	public void InitEquip()
	{
		if (LearnViewNew.Instance.isShowNpc)
		{
			equipPart.OnInit(LearnViewNew.Instance.npcEntity.guid);
		}
		else
		{
			equipPart.OnInit(PlayerController.Instance.guid);
		}
		CloseAllTog();
	}

	public void InitGrowth()
	{
		attriTogGroup.SetActivate(active: true);
		for (int i = 0; i < attriToggle.Length; i++)
		{
			if (!attriToggle[i].isOn)
			{
				attriToggle[i].isOn = true;
				break;
			}
		}
		attriToggle[0].isOn = true;
		attriToggle[0].onValueChanged.Invoke(arg0: true);
	}

	public void InitShortCut()
	{
		shotcutTog[0].SetIsOnWithoutNotify(value: true);
		shotcutTog[0].onValueChanged.Invoke(arg0: true);
	}

	public void OnReset()
	{
		if (equipPart != null)
		{
			equipPart.OnRefresh();
		}
		ShowAttriRight();
		ShowShotcut();
	}

	private void OnDestroy()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnStoragePartChange));
	}

	private void OnStateBtnClick()
	{
		AudioController.PlayBtn("system_tongyongdj");
		showEquip = !showEquip;
		if (txt_State != null)
		{
			txt_State.SetLocalText(showEquip ? LocalString.ZHUANG_TAI : LocalString.tags_zhuangbei);
			img_BtnState.sprite = sp_BtnState[(!showEquip) ? 1u : 0u];
			ColorUtility.TryParseHtmlString("#141313", out var color);
			ColorUtility.TryParseHtmlString("#f0f0f0", out var color2);
			if (zhuangbeiText != null)
			{
				zhuangbeiText.color = (showEquip ? color : color2);
			}
			if (propText != null)
			{
				propText.color = ((!showEquip) ? color : color2);
			}
		}
		if (showEquip)
		{
			Sequence s = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
			s.Append(attriTogGroup.DOAnchorPosX(0f, 0.15f).SetUpdate(isIndependentUpdate: true));
			s.AppendCallback(delegate
			{
				cg_AttriEquip.DOFade(1f, 0.15f).SetUpdate(isIndependentUpdate: true);
				cg_AttriEquip.interactable = true;
			});
			return;
		}
		if (yindao)
		{
			yindaoView.OnNext(4, delegate
			{
				yindaoView.AddUICanvas(attriLayoutParent);
			});
		}
		Sequence s2 = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		cg_AttriEquip.interactable = false;
		s2.Append(cg_AttriEquip.DOFade(0f, 0.15f).SetUpdate(isIndependentUpdate: true));
		s2.AppendCallback(delegate
		{
			attriTogGroup.DOAnchorPosX(attriTogGroup.rect.width, 0.15f).SetUpdate(isIndependentUpdate: true);
		});
	}

	private void OnAttriTogClick(bool isOn)
	{
		if (!isOn)
		{
			return;
		}
		AudioController.PlayBtn("system_tongyongdj");
		if (yindao)
		{
			yindaoView.OnNext(6);
		}
		for (int i = 0; i < attriToggle.Length; i++)
		{
			if (!attriToggle[i].isOn)
			{
				continue;
			}
			int num = int.Parse(attriToggle[i].name.Substring(attriToggle[i].name.Length - 1));
			int[] array = null;
			switch (num)
			{
			case 0:
				array = InstantiateView.GetAttris(0, 0);
				break;
			case 1:
				array = InstantiateView.GetAttris(0, 1);
				break;
			case 2:
			{
				array = InstantiateView.GetAttris(0, 2);
				List<int> list = (from e in array.ToList()
					where e != 39 && e != 40 && e != 41
					select e).ToList();
				if (!list.Contains(45))
				{
					list.Add(45);
				}
				if (!list.Contains(47))
				{
					list.Add(47);
				}
				array = list.ToArray();
				break;
			}
			case 3:
				array = InstantiateView.GetAttris(1, 0);
				array = (from e in array.ToList()
					where e != 45 && e != 47
					select e).ToList().ToArray();
				break;
			case 4:
				array = InstantiateView.GetAttris(1, 1);
				array = (from e in array.ToList()
					where e != 56 && e != 57
					select e).ToList().ToArray();
				break;
			case 5:
				array = InstantiateView.GetAttris(1, 2);
				array = (from e in array.ToList()
					where e != 64 && e != 65
					select e).ToList().ToArray();
				break;
			}
			if (array == null)
			{
				break;
			}
			for (int num2 = 0; num2 < array.Length; num2++)
			{
				int num3 = array[num2];
				txts_AttriName[num2].SetLocalText(LocalStringArray.m_AttrName[num3]);
				AttriType currentType = (AttriType)num3;
				int num4 = targetNpcEntity.m_AttriManager.GetAttriResult(currentType);
				txts_AttriValue[num2].SetLocalText($"{num4}/{Tools.GetAttriLevelDenominator(num3, num4)}");
				int skillLevel = Tools.GetSkillLevel(num4);
				if (AppGame.Instance.m_MobileTest)
				{
					txts_AttriLevel[num2].SetLocalText(string.Format(LocalString.level1, skillLevel));
				}
				else
				{
					txts_AttriLevel[num2].SetLocalText(string.Format(LocalString.level2, skillLevel));
				}
				fill_Attri[num2].DOFillAmount(Tools.MoleculeDenominator(num3, num4), 0.25f).SetUpdate(isIndependentUpdate: true);
				attriLayout.GetChild(num2).SetActivate(active: true);
				if (num == 1)
				{
					if (num4 < 0)
					{
						num4 = 0;
					}
					txts_AttriValue[num2].SetLocalText($"    {num4}");
					fill_Attri[num2].DOFillAmount((float)num4 / 400f, 0.25f).SetUpdate(isIndependentUpdate: true);
				}
				txts_AttriLevel[num2].enabled = num != 1;
				if (!txts_AttriName[num2].enabled)
				{
					continue;
				}
				PointerInOutClickComponnet orAddComponent = txts_AttriName[num2].transform.parent.gameObject.GetOrAddComponent<PointerInOutClickComponnet>();
				orAddComponent.On_MouseIn = delegate
				{
					string attriTip = GetAttriTip(currentType);
					(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).m_TextMeshLinkTip.ShowTip(attriTip);
				};
				orAddComponent.On_MouseOut = delegate
				{
					if (!AppGame.Instance.IsQuitingGame)
					{
						(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).m_TextMeshLinkTip.HideTip();
					}
				};
				if (AppGame.Instance.m_MobileTest)
				{
					orAddComponent.On_MouseClick = orAddComponent.On_MouseIn;
					orAddComponent.On_MouseIn = null;
					orAddComponent.On_MouseOut = null;
				}
			}
			if (array.Length < attriLayout.childCount)
			{
				for (int num5 = array.Length; num5 < attriLayout.childCount; num5++)
				{
					attriLayout.GetChild(num5).SetActivate(active: false);
				}
			}
			break;
		}
		for (int num6 = 0; num6 < TextTogList.Length; num6++)
		{
			TextTogList[num6].color = togtextColor[(!attriToggle[num6].isOn) ? 1u : 0u];
		}
	}

	private void OnShotcutTogClick(bool isOn)
	{
		if (lastselectedShotcutIndex == selectedShotcutIndex && selectedShotcutIndex != -1)
		{
			selectedShotcutIndex = -1;
		}
		else
		{
			if (!isOn)
			{
				return;
			}
			selectedShotcutPart = true;
			for (int i = 0; i < shotcutTog.Length; i++)
			{
				if (shotcutTog[i].isOn)
				{
					selectedShotcutIndex = i;
					lastselectedShotcutIndex = selectedShotcutIndex;
					selectedShotcut = shotcutTog[i].name.Replace("cut", "").Trim();
					selectedShotcut = selectedShotcut.Insert(1, ".");
					btn_StoragePartMask.SetActivate(active: true);
					BagTipView bagTipView = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_BAG_TIP_VIEW, "BagTipView") as BagTipView;
					bagTipView.SetIngoreBg();
					bagTipView.HideItemDetailCompare(alwaysHideItemCompare: true);
					bagTipView.SetFiltrate(Filtrate.Yao);
					bagTipView.SetItemDetailLeft(left: true);
					bagTipView.ShowBag(PlayerController.Instance.guid, PlayerAttriAndBagView.Instance.bagInAttriObj);
					if (AppGame.Instance.m_MobileTest)
					{
						bagTipView.SetContentCast(flag: false);
					}
					break;
				}
			}
		}
	}

	public void CloseAllTog()
	{
		for (int i = 0; i < shotcutTog.Length; i++)
		{
			shotcutTog[i].isOn = false;
		}
		equipPart.CloseAllTog();
	}

	private void ShowAttriRight()
	{
		if (!base.gameObject.activeInHierarchy)
		{
			return;
		}
		RefreshZhenShiJiangHuAttri();
		RefreshTalent();
		if (LearnViewNew.Instance.isShowNpc)
		{
			txt_Name.SetLocalText(targetNpcEntity.GetNpcName());
		}
		else
		{
			txt_Name.SetLocalText((targetNpcEntity as PlayerEntity).m_name);
		}
		if (AppGame.Instance.m_MobileTest)
		{
			txt_Name_Growth.SetLocalText(txt_Name.text);
			int num = 0;
			if (targetNpcEntity.IsRandomNpc())
			{
				num = targetNpcEntity.jingjieGangLevel;
			}
			else
			{
				foreach (JingJieNodeInfo value in JingJie_graph.allNodeInfoList.Values)
				{
					value.nodeId = targetNpcEntity.m_JingJieGraphMgr.GetNodeId(value.nodeGroupId);
					value.isActive = targetNpcEntity.m_JingJieGraphMgr.IsNodeActive(value.nodeId);
					if (!value.isActive)
					{
						break;
					}
					num++;
				}
			}
			jingjie_Growth.sprite = jingjieSp[num];
			jingjie.sprite = jingjieSp[num];
		}
		string text = DataManager.ParseString(null, targetNpcEntity.titleId);
		txts_Text[0].SetLocalText((!AppGame.Instance.m_MobileTest) ? (LocalString.chenghao + text) : ((string.IsNullOrEmpty(text) ? LocalString.WU : text) ?? ""));
		MenPaiEntity npcMenPai = Singleton<MenPaiManager>.Instance.GetNpcMenPai(targetNpcEntity);
		if (npcMenPai.m_MenPaiId != 0)
		{
			MenPaiMenType npcMenPaiMenType = npcMenPai.GetNpcMenPaiMenType(targetNpcEntity.guid);
			string text2 = ((npcMenPaiMenType == MenPaiMenType.没加入) ? string.Empty : LocalStringArray.menpaiNameList[(int)npcMenPaiMenType]);
			txts_Text[1].SetLocalText((AppGame.Instance.m_MobileTest ? "" : LocalString.menpai) + npcMenPai.m_MenPaiProptype.name + text2);
		}
		else
		{
			txts_Text[1].SetLocalText(AppGame.Instance.m_MobileTest ? LocalString.WU : (LocalString.menpai + LocalString.WU));
		}
		txts_Text[2].SetLocalText(string.Empty);
		if (LearnViewNew.Instance.isShowNpc)
		{
			txts_Text[3].SetLocalText((AppGame.Instance.m_MobileTest ? "" : LocalString.jianjie) + DataManager.ParseString(null, targetNpcEntity.NpcIntroduce_NOS));
		}
		else
		{
			txts_Text[3].SetLocalText((AppGame.Instance.m_MobileTest ? "" : LocalString.jianjie) + DataManager.ParseString(null, (targetNpcEntity as PlayerEntity).m_PlayerPrototype.des));
		}
		StringBuilder stringBuilder = new StringBuilder(32);
		string[] array = new string[2];
		foreach (KeyValuePair<AttriType, TextMeshProUGUI> attriText in attriTexts)
		{
			stringBuilder.Clear();
			AttriType showAttritype = attriText.Key;
			switch (attriText.Key)
			{
			case AttriType.FieldHp:
			{
				int attriResult = targetNpcEntity.m_AttriManager.GetAttriResult(AttriType.HpMax);
				int attriResult2 = targetNpcEntity.m_AttriManager.GetAttriResult(attriText.Key);
				array[0] = LocalString.attriName_qixue;
				stringBuilder.AppendFormat("{0}/{1}", attriResult2, attriResult);
				array[1] = stringBuilder.ToString();
				showAttritype = AttriType.HpMax;
				break;
			}
			case AttriType.FieldMp:
			{
				int attriResult3 = targetNpcEntity.m_AttriManager.GetAttriResult(AttriType.MpMax);
				int attriResult4 = targetNpcEntity.m_AttriManager.GetAttriResult(attriText.Key);
				array[0] = LocalString.attriName_zhenqi;
				stringBuilder.AppendFormat("{0}/{1}", attriResult4, attriResult3);
				array[1] = stringBuilder.ToString();
				showAttritype = AttriType.MpMax;
				break;
			}
			case AttriType.WuXing:
			case AttriType.QingGongPoint:
				array[0] = LocalStringArray.m_AttrName[(int)attriText.Key];
				array[1] = ((targetNpcEntity.m_AttriManager.GetAttriResult(attriText.Key) >= 0) ? targetNpcEntity.m_AttriManager.GetAttriResult(attriText.Key) : 0).ToString();
				break;
			case AttriType.Yin:
			case AttriType.Yang:
			case AttriType.Gang:
			case AttriType.Rou:
			case AttriType.Du:
				array[0] = ((targetNpcEntity.m_AttriManager.GetAttriResult(attriText.Key) >= 0) ? targetNpcEntity.m_AttriManager.GetAttriResult(attriText.Key) : 0).ToString();
				break;
			default:
				array[0] = LocalStringArray.m_AttrName[(int)attriText.Key];
				array[1] = ((targetNpcEntity.m_AttriManager.GetAttriResult(attriText.Key) >= 0) ? targetNpcEntity.m_AttriManager.GetAttriResult(attriText.Key) : 0).ToString();
				break;
			}
			attriText.Value.SetLocalText(array[0]);
			Transform transform = attriText.Value.transform.Find("Value");
			if (transform != null)
			{
				TextMeshProUGUI component = transform.GetComponent<TextMeshProUGUI>();
				if (component != null)
				{
					component.SetLocalText(array[1]);
				}
			}
			PointerInOutClickComponnet orAddComponent = attriText.Value.gameObject.GetOrAddComponent<PointerInOutClickComponnet>();
			orAddComponent.On_MouseIn = delegate
			{
				if (LoadingView.Instance == null)
				{
					string attriTip = GetAttriTip(showAttritype);
					(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).m_TextMeshLinkTip.ShowTip(attriTip);
				}
			};
			orAddComponent.On_MouseOut = delegate
			{
				if (LoadingView.Instance == null && !AppGame.Instance.IsQuitingGame)
				{
					(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).m_TextMeshLinkTip.HideTip();
				}
			};
			if (AppGame.Instance.m_MobileTest)
			{
				orAddComponent.On_MouseClick = orAddComponent.On_MouseIn;
				orAddComponent.On_MouseIn = null;
				orAddComponent.On_MouseOut = null;
			}
		}
		RefreshTalentInfo();
		LayoutRebuilder.ForceRebuildLayoutImmediate(talentRoot.parent as RectTransform);
	}

	private void RefreshTalentInfo()
	{
		List<int> list = new List<int>();
		List<int> npcTalents = targetNpcEntity.GetNpcTalents();
		for (int i = 0; i < npcTalents?.Count; i++)
		{
			list.Add(npcTalents[i]);
		}
		if (targetNpcEntity == WorldManager.Instance.m_PlayerEntity)
		{
			RefreshSelfTalent(list);
		}
		else
		{
			selfTalent.SetActivate(active: false);
		}
		for (int j = 0; j < talentTitles.Length; j++)
		{
			if (j < list.Count)
			{
				Talentprotype infoById = Talentprotype.GetInfoById(list[j]);
				if (infoById != null)
				{
					ExUtils.SetUIGray(talentTitles[j].transform.parent.gameObject, isGrey: false);
					talentTitles[j].SetLocalText(Stringlang.GetStr(infoById.name));
					talentDeses[j].SetLocalText(DataManager.GetOrigStringLangByStr(Stringlang.GetStr(infoById.desc)));
					if (AppGame.Instance.m_MobileTest)
					{
						talentTitles[j].transform.parent.GetChild(0).GetComponent<Image>().sprite = talentSprites[infoById.quality];
					}
				}
				else
				{
					talentTitles[j].transform.parent.SetActivate(active: false);
					if (Debuger.EnableLog)
					{
						Debuger.Log(LocalString.queshitianfu + list[j]);
					}
				}
			}
			else if (AppGame.Instance.m_MobileTest)
			{
				talentTitles[j].transform.parent.SetActivate(active: false);
			}
			else
			{
				ExUtils.SetUIGray(talentTitles[j].transform.parent.gameObject);
				talentTitles[j].SetLocalText(LocalString.weijihuo);
				talentDeses[j].SetLocalText(string.Empty);
			}
		}
	}

	private string GetAttriTip(AttriType attriType)
	{
		string value = "";
		if (AppGame.Instance.IsZhenShiJiangHu)
		{
			int num = 0;
			switch (attriType)
			{
			case AttriType.GenGu:
				num = 31;
				break;
			case AttriType.TiPo:
				num = 34;
				break;
			case AttriType.ShenFa:
				num = 35;
				break;
			case AttriType.JinGu:
				num = 32;
				break;
			case AttriType.NeiXi:
				num = 33;
				break;
			}
			value = Stringlang.GetStr(num);
			string attriResultDes = targetNpcEntity.m_AttriManager.GetAttriResultDes(attriType);
			if (string.IsNullOrEmpty(value))
			{
				if (LocalStringArray.AttriTipDic.TryGetValue(attriType, out value) && !string.IsNullOrEmpty(attriResultDes))
				{
					return value + "\r\n" + LocalString.laiyuan + attriResultDes;
				}
			}
			else if (!string.IsNullOrEmpty(attriResultDes))
			{
				return value + "\r\n" + LocalString.laiyuan + attriResultDes;
			}
		}
		else if (LocalStringArray.AttriTipDic.TryGetValue(attriType, out value))
		{
			string attriResultDes2 = targetNpcEntity.m_AttriManager.GetAttriResultDes(attriType);
			if (!string.IsNullOrEmpty(attriResultDes2))
			{
				return value + "\r\n" + LocalString.laiyuan + attriResultDes2;
			}
		}
		return value;
	}

	private void ShowShotcut()
	{
		if (!base.gameObject.activeInHierarchy || MonoSingleton<ShotcutExecuter>.Instance == null)
		{
			return;
		}
		long[][] manager = MonoSingleton<ShotcutExecuter>.Instance.Manager;
		for (int i = 0; i < manager.Length; i++)
		{
			if (manager[i] == null)
			{
				continue;
			}
			for (int j = 0; j < manager[i].Length; j++)
			{
				long num = manager[i][j];
				imgs_ShotcutIcon[i][j].SetActivate(num > 0);
				if (num > 0)
				{
					Item firstItem = targetNpcEntity.m_itemStorage.GetFirstItem(num, IncEqu: false);
					if (imgs_ShotcutIcon[i][j] != null && txts_ShotcutAmount[i][j] != null && firstItem != null)
					{
						imgs_ShotcutIcon[i][j].sprite = firstItem.Icon_NOS();
						int itemCount = targetNpcEntity.m_itemStorage.GetItemCount(num, IncEqu: false);
						txts_ShotcutAmount[i][j].SetLocalText((itemCount > 99) ? "99+" : itemCount.ToString());
					}
				}
			}
		}
	}

	public bool Initialized()
	{
		return parent != null;
	}

	private bool OnStoragePartChange(MPEventArgs args)
	{
		if (args.Type == MPETypes.ROLEVIEWSTORAGE)
		{
			btn_StoragePartMask.SetActivate(active: true);
		}
		if (args.Type == MPETypes.ROLEEQUIPCHOOSE && shotcutTog != null)
		{
			selectedShotcutIndex = -1;
			for (int i = 0; i < shotcutTog.Length; i++)
			{
				shotcutTog[i].isOn = false;
			}
		}
		if (args.Type == MPETypes.ITEMDETIALEQUIPUSEBTNCLICK || args.Type == MPETypes.On_REMOVE_ITEM)
		{
			ShowShotcut();
		}
		return true;
	}

	private void SwitchTeammate()
	{
		SetTeamButtonState();
		if (LearnViewNew.Instance.isShowNpc)
		{
			textTeamState.SetLocalText(TeamManager.Instance.IsInDeployTeam(LearnViewNew.Instance.npcEntity.guid) ? LocalString.xiazhen : LocalString.shangzhen);
		}
		CloseAllTog();
	}

	private void SetTeamButtonState()
	{
		Vector3 localPosition = btnTeamState.transform.localPosition;
		if (LearnViewNew.Instance.isShowNpc && TeamManager.Instance.IsInPlayerPlotTeam(LearnViewNew.Instance.npcEntity.guid))
		{
			localPosition.x = 0f;
		}
		else
		{
			localPosition.x = 0f - btnLeaveTeam.transform.localPosition.x;
		}
		if (AppGame.Instance.m_MobileTest)
		{
			localPosition.x += 20f;
		}
		btnTeamState.transform.localPosition = localPosition;
		btnLeaveTeam.SetActivate(LearnViewNew.Instance.isShowNpc && !TeamManager.Instance.IsInPlayerPlotTeam(LearnViewNew.Instance.npcEntity.guid));
		btnTeamState.SetActivate(LearnViewNew.Instance.isShowNpc);
	}

	private void BtnLeaveTeamClick()
	{
		if (TeamManager.Instance.IsPlayerTeamInCombat())
		{
			HintUILayer.Instance.PopMsgBox(LocalString.duiwujiaozhan);
		}
		else if (LearnViewNew.Instance.isShowNpc)
		{
			TeamManager.Instance.RemoveTeamMember(1L, targetNpcEntity.guid);
		}
		else if (Debuger.EnableLog)
		{
			Debuger.LogError("离队按钮没有正常隐藏");
		}
	}

	private void BtnTeamStateClick()
	{
		if (TeamManager.Instance.IsPlayerTeamInCombat())
		{
			HintUILayer.Instance.PopMsgBox(LocalString.duiwujiaozhan);
		}
		else if (LearnViewNew.Instance.isShowNpc)
		{
			if (TeamManager.Instance.IsInDeployTeam(targetNpcEntity.guid))
			{
				TeamManager.Instance.UnDeployMember(targetNpcEntity.guid);
			}
			else
			{
				TeamManager.Instance.DeployMember(targetNpcEntity.guid, isButtonClick: true);
			}
			textTeamState.SetLocalText(TeamManager.Instance.IsInDeployTeam(targetNpcEntity.guid) ? LocalString.xiazhen : LocalString.shangzhen);
		}
		else if (Debuger.EnableLog)
		{
			Debuger.LogError("上阵按钮没有正常隐藏");
		}
	}
}
