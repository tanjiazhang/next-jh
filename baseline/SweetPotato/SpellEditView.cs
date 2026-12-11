using System;
using System.Collections.Generic;
using DG.Tweening;
using SweetPotato.SpellEdit.Combo;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class SpellEditView : MonoBehaviour
{
	public enum MartialType
	{
		NeedMartial,
		ExMartial,
		MixMartial
	}

	[Header("秘籍")]
	public TMP_Dropdown sortDropdown;

	public TMP_InputField findInput;

	public GameObject gbRightPart;

	public ToggleEx normalMiJiToggle;

	public ToggleEx stealMiJiToggle;

	public ToggleEx skillMiJiToggle;

	public GameObject go_MiJiItem;

	public Sprite[] sp_MiJiItem;

	public Sprite[] sp_MiJiSpellItem;

	public long curSelectedMiJiId;

	private float origHeightPartSlot;

	private float origHeightContent;

	public ScrollRect listRect;

	public UIItemGrid listGrid;

	public long curSelectedMiJiIdSteal;

	private float origHeightPartSlotSteal;

	private float origHeightContentSteal;

	public ScrollRect listRectSteal;

	public UIItemGrid listGridSteal;

	public long curSelectedMiJiIdSkill;

	private float origHeightPartSlotSkill;

	private float origHeightContentSkill;

	public ScrollRect listRectSkill;

	public UIItemGrid listGridSkill;

	public ToggleEx jianToggle;

	public ToggleEx daoToggle;

	public ToggleEx qiangToggle;

	public ToggleEx quanToggle;

	public ToggleEx anQiToggle;

	public Image jianActive;

	public Image daoActive;

	public Image qiangActive;

	public Image quanActive;

	public Image anQiActive;

	public Image jianZhuang;

	public Image daoZhuang;

	public Image qiangZhuang;

	public Image quanZhuang;

	public Image anQiZhuang;

	public UIItemGrid gridZhuDong;

	public UIItemGrid gridBeiDong;

	public UIItemGrid gridGongTi;

	public TextMeshProUGUI m_XiuWeiText;

	public TextMeshProUGUI m_GanWuText;

	public Button m_TipBtn;

	public RectTransform m_TipBg;

	public TextMeshProUGUI m_TipText;

	public Sprite[] sp_TaoLuPeiZhiBtn;

	public Image btn_TaoLuPeiZhi;

	public RectTransform m_SwitchTaoLuPanelMask;

	public RectTransform m_SwitchTaoLuPanel;

	public Sprite[] sp_ZiChuangLianZhaoBtn;

	public Image btn_ZiChuangLianZhao;

	public UIItemGrid gridCurTaolu;

	public GameObject gbPendingTaolu;

	public UIItemGrid gridPendingTaolu;

	public GameObject gbTaoLuTeJiLock;

	public GameObject gbTaoLuTeJiUnLock;

	private int curEditTaoluIndex = -1;

	private Dictionary<int, TAOLU_TYPE> m_ChangeTaoLuTypeDirTemp = new Dictionary<int, TAOLU_TYPE>();

	public Image gbYiQiYong;

	public Button gbQiYong;

	public Image gbPeiZhiTaolu;

	public TextMeshProUGUI peiZhiTaoLuName;

	public SpellEditYinDaoTip _SpellEditYinDaoTip;

	public JingMaiYinDaoView yindaoView;

	public bool yindao;

	public GameObject firstMiji;

	public GameObject firstMijiChild;

	public RectTransform bookRoot;

	public GameObject listRoot;

	public RectTransform mijibookRoot;

	public RectTransform toggleGroup;

	public RectTransform dilan;

	public Button xiulianBtn;

	public ToggleEx configToggle;

	public ToggleEx canWuToggle;

	public int curSelectedConfigId;

	private float origHeightPartSlotConfig;

	private float origHeightContentConfig;

	public ScrollRect listRectConfig;

	public UIItemGrid listGridConfig;

	public GameObject gbRightPartCanwu;

	public Button costBtn;

	public TextMeshProUGUI costText;

	public TextMeshProUGUI needTip;

	public List<RectTransform> needMartials;

	public UIItemGrid needMartialsGrid;

	public RectTransform exMartial;

	public UIItemGrid exMartialsGrid;

	public TextMeshProUGUI martialName;

	public TextMeshProUGUI canwuText;

	public Image tip;

	public TextMeshProUGUI tipText;

	public List<RectTransform> mixMartials;

	public UIItemGrid mixMartialsGrid;

	public GameObject mixMask;

	public List<RectTransform> books;

	public Image mixProgress;

	public Image success;

	public RectTransform martialPanel;

	public Button closeBtn;

	public Button selectBtn;

	public UIItemGrid selectGrid;

	public bool isCanwu;

	public List<Vector2> bookPos;

	public SpellSynthesis curSelectSynthesis;

	public Sprite[] sp_WeaponType;

	public Image img_WeaponType;

	public MiJiSpellItemSlot m_CurSelectMiJiItemSlot;

	public int nIndex;

	public CustomSkillComboPanel panel_Combo;

	private TAOLU_TYPE m_CurTaoLu;

	private MijiBookView_mobile m_MobileBook;

	private TAOLU_TYPE yindaoType;

	private SpellItemSlotNew spellItem;

	[Header("移动端")]
	public TMP_Dropdown taolu_Dropdown;

	public Image attackIcon;

	public List<Sprite> attackSprites;

	public TextMeshProUGUI title;

	public ToggleEx renToggle;

	public ToggleEx tianToggle;

	public ToggleEx diToggle;

	public List<Sprite> tipSprites;

	public RectTransform weicanwuRect;

	public RectTransform yicanwuRect;

	public MijiBookView_mobile mijibook;

	public Image spellMask;

	private List<string> taolu_DropdownOptions;

	public bool isOpenMIji;

	public bool IsComboPanel => panel_Combo.gameObject.activeSelf;

	public NpcEntity m_Entity
	{
		get
		{
			if (LearnViewNew.Instance != null && LearnViewNew.Instance.isShowNpc)
			{
				return LearnViewNew.Instance.npcEntity;
			}
			return WorldManager.Instance.m_PlayerEntity;
		}
	}

	private void OnEnable()
	{
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.WuXue);
	}

	private void OnDisable()
	{
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.WuXue);
	}

	private void Awake()
	{
		m_TipBg.SetActivate(active: false);
		m_TipBtn.onClick.RemoveAllListeners();
		m_TipBtn.onClick.AddListener(delegate
		{
			m_TipBg.SetActivate(!m_TipBg.gameObject.activeSelf);
		});
		gbYiQiYong.SetActivate(active: false);
		gbQiYong.SetActivate(active: false);
		curSelectedMiJiId = 0L;
		origHeightContent = listGrid.GetComponent<RectTransform>().sizeDelta.y;
		MiJiItemSlot[] componentsInChildren = listGrid.m_template.GetComponentsInChildren<MiJiItemSlot>();
		if (componentsInChildren.Length != 0)
		{
			origHeightPartSlot = componentsInChildren[0].GetComponent<RectTransform>().sizeDelta.y;
		}
		curSelectedMiJiIdSteal = 0L;
		origHeightContentSteal = listGridSteal.GetComponent<RectTransform>().sizeDelta.y;
		MiJiItemSlot[] componentsInChildren2 = listGridSteal.m_template.GetComponentsInChildren<MiJiItemSlot>();
		if (componentsInChildren2.Length != 0)
		{
			origHeightPartSlotSteal = componentsInChildren2[0].GetComponent<RectTransform>().sizeDelta.y;
		}
		curSelectedMiJiIdSkill = 0L;
		origHeightContentSkill = listGridSkill.GetComponent<RectTransform>().sizeDelta.y;
		MiJiItemSlot[] componentsInChildren3 = listGridSkill.m_template.GetComponentsInChildren<MiJiItemSlot>();
		if (componentsInChildren3.Length != 0)
		{
			origHeightPartSlotSkill = componentsInChildren3[0].GetComponent<RectTransform>().sizeDelta.y;
		}
		curSelectedConfigId = 0;
		origHeightContentConfig = listGridConfig.GetComponent<RectTransform>().sizeDelta.y;
		SynthesisItemSlot[] componentsInChildren4 = listGridConfig.m_template.GetComponentsInChildren<SynthesisItemSlot>();
		if (componentsInChildren4.Length != 0)
		{
			origHeightPartSlotConfig = componentsInChildren4[0].GetComponent<RectTransform>().sizeDelta.y;
		}
		m_SwitchTaoLuPanel.SetActivate(active: false);
		curEditTaoluIndex = -1;
		m_ChangeTaoLuTypeDirTemp.Clear();
		gbPendingTaolu.SetActivate(active: false);
		PointerInOutClickComponnet orAddComponent = btn_TaoLuPeiZhi.GetOrAddComponent<PointerInOutClickComponnet>();
		if (!AppGame.Instance.m_MobileTest)
		{
			orAddComponent.On_MouseIn = delegate
			{
				btn_TaoLuPeiZhi.sprite = sp_TaoLuPeiZhiBtn[1];
			};
			orAddComponent.On_MouseOut = delegate
			{
				btn_TaoLuPeiZhi.sprite = sp_TaoLuPeiZhiBtn[0];
			};
		}
		orAddComponent.On_MouseClick = delegate
		{
			OpenSwitchTaoLuPanel();
		};
		orAddComponent = btn_ZiChuangLianZhao.GetOrAddComponent<PointerInOutClickComponnet>();
		if (!AppGame.Instance.m_MobileTest)
		{
			orAddComponent.On_MouseIn = delegate
			{
				btn_ZiChuangLianZhao.sprite = sp_ZiChuangLianZhaoBtn[1];
			};
			orAddComponent.On_MouseOut = delegate
			{
				btn_ZiChuangLianZhao.sprite = sp_ZiChuangLianZhaoBtn[0];
			};
		}
		orAddComponent.On_MouseClick = delegate
		{
			OpenSpellComboPanel();
		};
		m_SwitchTaoLuPanelMask.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
		{
			CloseSwitchTaoLuPanel(mbWithSound: true);
		};
		CloseSwitchTaoLuPanel();
		costBtn.onClick.AddListener(delegate
		{
			OnClickCost();
		});
		closeBtn.onClick.AddListener(delegate
		{
			martialPanel.SetActivate(active: false);
		});
		selectBtn.onClick.AddListener(delegate
		{
			martialPanel.SetActivate(active: false);
		});
		for (int num = 0; num < books.Count; num++)
		{
			bookPos.Add(books[num].localPosition);
		}
		if (anQiToggle != null)
		{
			anQiToggle.onValueChanged.AddListener(OnClickAnqi);
		}
		SetTaoLuToggleEvent(jianToggle);
		SetTaoLuToggleEvent(daoToggle);
		SetTaoLuToggleEvent(qiangToggle);
		SetTaoLuToggleEvent(quanToggle);
		SetTaoLuToggleEvent(anQiToggle);
		sortDropdown.AddLocalOptions(LocalStringArray.bagtipsorts);
		sortDropdown.SetValueWithoutNotify(0);
		sortDropdown.onValueChanged.AddListener(OnRefresh);
		findInput.SetTextWithoutNotify("");
		findInput.onValueChanged.AddListener(OnRefresh);
		findInput.onSelect.AddListener(InpuFeildOnSelect);
		findInput.onDeselect.AddListener(InpuFeildOnDeselect);
		findInput.onEndEdit.AddListener(InpuFeildOnEndEdit);
	}

	private void InpuFeildOnSelect(string str)
	{
		MainViewSettings.X_Instance?.SetCurOtherUIType(CurUIOtherType.Input);
		findInput.placeholder.GetComponent<TextMeshProUGUI>().text = "";
	}

	private void InpuFeildOnDeselect(string str)
	{
		MainViewSettings.X_Instance?.SetCurOtherUIType(CurUIOtherType.Nomal);
		findInput.placeholder.GetComponent<TextMeshProUGUI>().SetLocalText(LocalString.finditem);
	}

	private void InpuFeildOnEndEdit(string str)
	{
		string key = "";
		if (!KeywordFilter.CanPass(str, out key))
		{
			findInput.text = "";
		}
	}

	private void OnRefresh(string value)
	{
		OnRefresh();
	}

	private void OnRefresh(int value)
	{
		OnRefresh();
	}

	private void OnRefresh()
	{
		OnClickNormalMiJi();
		OnClickStealMiJi();
		OnClickSkillMiJi();
		MPEventArgs args = new MPEventArgs(MPETypes.SpellSort);
		MPEventManager.Instance.AddNewEvent(args);
	}

	public bool CheckCondition(bool showTip = true)
	{
		int attriResult = m_Entity.m_AttriManager.GetAttriResult(AttriType.GanWu);
		if (curSelectSynthesis == null)
		{
			return false;
		}
		if (attriResult < curSelectSynthesis.costGanwu)
		{
			if (showTip)
			{
				Tools.ShowItemUsedPop(LocalString.noganwu4);
			}
			return false;
		}
		int[] itemid = curSelectSynthesis.itemid;
		foreach (int num in itemid)
		{
			if (num == 0)
			{
				continue;
			}
			if (!m_Entity.m_SpellManager.IsLearntSpell(num))
			{
				if (showTip)
				{
					Tools.ShowItemUsedPop(LocalString.noalllearnt);
				}
				return false;
			}
			SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(num);
			if (spellProtype == null)
			{
				return false;
			}
			if (spellProtype.spellType == 1)
			{
				continue;
			}
			if (MiJi_graph.allNodeInfoDic.ContainsKey(num))
			{
				MiJiGraphMgr graphMgr = m_Entity.m_MiJiMgr.m_graphMgr;
				if (graphMgr == null)
				{
					continue;
				}
				foreach (MiJiNodeInfo item in MiJi_graph.allNodeInfoDic[num])
				{
					if (item == null)
					{
						continue;
					}
					long nodeId = m_Entity.m_MiJiMgr.m_graphMgr.GetNodeId(item.nodeGroupId);
					if (!graphMgr.IsNodeActive(nodeId))
					{
						if (showTip)
						{
							Tools.ShowItemUsedPop(LocalString.shuliandu);
						}
						return false;
					}
				}
			}
			else if (Debuger.EnableLog)
			{
				Debuger.LogError($"miji_graph未正确配置id={num}的技能节点");
			}
		}
		if (curSelectSynthesis.exItem != 0)
		{
			if (!m_Entity.m_SpellManager.IsLearntSpell(curSelectSynthesis.exItem))
			{
				if (showTip)
				{
					Tools.ShowItemUsedPop(LocalString.noextralearnt);
				}
				return false;
			}
			if (MiJi_graph.allNodeInfoDic.ContainsKey(curSelectSynthesis.exItem))
			{
				MiJiGraphMgr graphMgr2 = m_Entity.m_MiJiMgr.m_graphMgr;
				if (graphMgr2 != null)
				{
					foreach (MiJiNodeInfo item2 in MiJi_graph.allNodeInfoDic[curSelectSynthesis.exItem])
					{
						if (item2 == null)
						{
							continue;
						}
						long nodeId2 = m_Entity.m_MiJiMgr.m_graphMgr.GetNodeId(item2.nodeGroupId);
						if (!graphMgr2.IsNodeActive(nodeId2))
						{
							if (showTip)
							{
								Tools.ShowItemUsedPop(LocalString.shuliandu);
							}
							return false;
						}
					}
				}
			}
			else if (Debuger.EnableLog)
			{
				Debuger.LogError($"miji_graph未正确配置id={curSelectSynthesis.exItem}的技能节点");
			}
		}
		if (!AnswerViewNew.IsMatchMultCondition(curSelectSynthesis.condition, null))
		{
			string text = string.Empty;
			AnswerCondition answerCondition = curSelectSynthesis.condition[0].answerValue[0];
			if (answerCondition.conditionType == AnswerViewNew.ExtraConditonType.ECT_Talent)
			{
				int conditionValue = answerCondition.conditionValue1;
				int conditionValue2 = answerCondition.conditionValue2;
				if (WorldManager.Instance.GetEntity(conditionValue) is NpcEntity)
				{
					text += string.Format(LocalString.needtalent, Talentprotype.GetName(conditionValue2));
				}
			}
			else
			{
				text += LocalString.needspecialcond;
			}
			if (showTip)
			{
				Tools.ShowItemUsedPop(text);
			}
			return false;
		}
		return true;
	}

	public void PlayBookAnim(Action callback)
	{
		DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => mixProgress.fillAmount, delegate(float v)
		{
			mixProgress.fillAmount = v;
		}, 1f, 5f))
			.OnComplete(delegate
			{
				mixProgress.transform.parent.SetActivate(active: false);
				success.SetActivate(active: true);
				DOTween.Sequence().SetUpdate(isIndependentUpdate: true).AppendInterval(1f)
					.OnComplete(delegate
					{
						callback?.Invoke();
					});
			});
		mixMask.transform.FindChildCustom<Animator>().Play("book", 0);
	}

	public void OnClickCost()
	{
		if (!CheckCondition())
		{
			return;
		}
		if (curSelectSynthesis.isCostSpell)
		{
			MessageBox.Instance.Show(LocalString.costwuxue, delegate
			{
				isCanwu = true;
				mixMask.SetActivate(active: true);
				mixProgress.transform.parent.SetActivate(active: true);
				mixProgress.fillAmount = 0f;
				success.SetActivate(active: false);
				PlayBookAnim(delegate
				{
					SynthesisSpell();
					RefreshSynthesisGrid(curSelectSynthesis, MartialType.NeedMartial);
					RefreshSynthesisGrid(curSelectSynthesis, MartialType.ExMartial);
					RefreshSynthesisGrid(curSelectSynthesis, MartialType.MixMartial);
					RotateSlots(needMartialsGrid);
					m_Entity.m_AttriManager.ModAttriField(AttriType.GanWu, -curSelectSynthesis.costGanwu);
					if (AppGame.Instance.m_MobileTest)
					{
						weicanwuRect.SetActivate(active: false);
						yicanwuRect.SetActivate(active: true);
					}
					else
					{
						costBtn.SetActivate(active: false);
					}
					mixMask.SetActivate(active: false);
					isCanwu = false;
				});
			});
			return;
		}
		isCanwu = true;
		mixMask.SetActivate(active: true);
		mixProgress.transform.parent.SetActivate(active: true);
		mixProgress.fillAmount = 0f;
		success.SetActivate(active: false);
		PlayBookAnim(delegate
		{
			SynthesisSpell();
			RefreshSynthesisGrid(curSelectSynthesis, MartialType.NeedMartial);
			RefreshSynthesisGrid(curSelectSynthesis, MartialType.ExMartial);
			RefreshSynthesisGrid(curSelectSynthesis, MartialType.MixMartial);
			RotateSlots(needMartialsGrid);
			m_Entity.m_AttriManager.ModAttriField(AttriType.GanWu, -curSelectSynthesis.costGanwu);
			if (AppGame.Instance.m_MobileTest)
			{
				weicanwuRect.SetActivate(active: false);
				yicanwuRect.SetActivate(active: true);
			}
			else
			{
				costBtn.SetActivate(active: false);
			}
			mixMask.SetActivate(active: false);
			isCanwu = false;
		});
	}

	private void SynthesisSpell()
	{
		m_Entity.m_SpellManager.SynthesisSpell(curSelectSynthesis.itemId);
		ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(curSelectSynthesis.itemId);
		if (itemPrototype.subType == 20)
		{
			MiJiPage.CreateVirtualMiJiPage(int.Parse(itemPrototype.miscvalue1));
		}
		else
		{
			long mijiGroupId = itemPrototype.GetMijiGroupId();
			if (mijiGroupId != 0L)
			{
				List<MiJiPage> pageListByGroupId = MiJiPage.GetPageListByGroupId(mijiGroupId);
				if (pageListByGroupId != null)
				{
					for (int i = 0; i < pageListByGroupId.Count; i++)
					{
						m_Entity.m_SpellManager.LearnSpell(pageListByGroupId[i].misvalue);
						m_Entity.m_MiJiMgr.Add(new Item(itemPrototype.itemId, 0, 1));
					}
				}
			}
		}
		if (curSelectSynthesis.isCostSpell)
		{
			int[] itemid = curSelectSynthesis.itemid;
			foreach (int num in itemid)
			{
				m_Entity.m_SpellManager.RemoveSpell(num);
			}
			m_Entity.m_SpellManager.RemoveSpell(curSelectSynthesis.exItem);
		}
		MPEventArgs e = new MPEventArgs(MPETypes.SynthesisSpell);
		e.Params.Add(curSelectSynthesis);
		MPEventManager.Instance.AddNewEvent(e);
	}

	public void OnOpen()
	{
		if (!base.gameObject.activeInHierarchy)
		{
			MainViewSettings.X_Instance?.AddCurUIType(CurUIType.WuXue);
			AudioController.PlayBtn("system_wuxuekai");
		}
		m_CurSelectMiJiItemSlot = null;
		panel_Combo.ClosePanel();
		mijibook.SetActivate(active: false);
		m_TipBg.SetActivate(active: false);
		m_TipText.SetLocalText(DataManager.GetStringLangById(6000009L));
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
		MPEventManager instance2 = MPEventManager.Instance;
		instance2.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance2.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
		base.gameObject.SetActive(value: true);
		configToggle.isOn = true;
		canWuToggle.isOn = false;
		OnClickOpenConfig();
		Hide();
		if (spellItem != null)
		{
			spellItem.Deselected();
		}
		configToggle.transform.parent.SetActivate(active: true);
		ShowMask(mbShow: false);
	}

	private void Hide()
	{
		mixMask.SetActivate(active: false);
		martialPanel.SetActivate(active: false);
	}

	public void OnClose()
	{
		ShowSubtype(curSelectedMiJiId, mbShow: false);
		ShowSubtype(curSelectedMiJiIdSteal, mbShow: false);
		ShowSubtype(curSelectedMiJiIdSkill, mbShow: false);
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
		CommonTipView commonTipView = FormManager.Instance.FindStack("CommonTipView") as CommonTipView;
		if (commonTipView != null)
		{
			commonTipView.CommonButtonGroup.Close();
		}
		this.SetActivate(active: false);
		curEditTaoluIndex = -1;
		m_ChangeTaoLuTypeDirTemp.Clear();
		if (AppGame.Instance.m_MobileTest)
		{
			LearnViewNew.Instance.SetTeamPos(isShow: true);
			canWuToggle.transform.parent.parent.SetActivate(active: true);
			listRectConfig.transform.parent.SetActivate(active: true);
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}

	public void OpenYinDao()
	{
		if (WorldManager.Instance.m_PlayerEntity.m_Yindao.Contains(11))
		{
			return;
		}
		yindao = true;
		yindaoView.OnInit();
		yindaoType = WorldManager.Instance.m_PlayerEntity.m_SpellManager.curTaoluType;
		if (!WorldManager.Instance.m_PlayerEntity.m_MiJiMgr.HaveMiJiByTaoLu((int)WorldManager.Instance.m_PlayerEntity.m_SpellManager.curTaoluType))
		{
			for (int i = 0; i < 5; i++)
			{
				if (WorldManager.Instance.m_PlayerEntity.m_MiJiMgr.HaveMiJiByTaoLu(i))
				{
					WorldManager.Instance.m_PlayerEntity.m_SpellManager.curTaoluType = (TAOLU_TYPE)i;
					break;
				}
			}
		}
		OnOpen();
		firstMiji = listGrid.transform.GetChild(0).gameObject;
		yindaoView.AddUICanvas(firstMiji);
		listRoot.GetOrAddComponent<Canvas>().overrideSorting = false;
		LearnViewNew.Instance.m_DisableEscClose = true;
		yindaoView.btnList[0].onClick.AddListener(delegate
		{
			yindaoView.OnNext(3);
		});
		yindaoView.btnList[1].onClick.AddListener(delegate
		{
			yindaoView.OnNext(4);
		});
		yindaoView.btnList[2].onClick.AddListener(delegate
		{
			yindaoView.OnNext(5);
		});
		yindaoView.btnList[3].onClick.AddListener(delegate
		{
			yindaoView.OnNext(6);
		});
	}

	public void CloseYinDao()
	{
		yindao = false;
		WorldManager.Instance.m_PlayerEntity.m_SpellManager.curTaoluType = yindaoType;
		LearnViewNew.Instance.m_DisableEscClose = false;
		MiJiBookView miJiBookView = FormManager.Instance.Find("MiJiBookView") as MiJiBookView;
		if (miJiBookView != null)
		{
			miJiBookView.OnClickClose();
		}
		AppGame.Instance.WaitFrameDo(10, delegate
		{
			LearnViewNew.Instance.OnClickClose();
		});
	}

	private bool OnMPEventHandler(MPEventArgs args)
	{
		switch (args.Type)
		{
		case MPETypes.SpellClick:
			if (spellItem != null)
			{
				spellItem.Deselected();
			}
			spellItem = args.Params[0] as SpellItemSlotNew;
			ShowMask(mbShow: false);
			break;
		case MPETypes.EQUIP_SPELL:
		{
			SpellType spellType = (SpellType)args.Params[0];
			TAOLU_TYPE taoluType = (TAOLU_TYPE)args.Params[1];
			RefreshGrid(spellType, taoluType);
			if (IsComboPanel)
			{
				panel_Combo.ShowOrHideMobileMask(isShow: false);
			}
			else
			{
				ShowMask(mbShow: false);
			}
			break;
		}
		case MPETypes.LEARN_SPELL:
		{
			MiJiItemSlot miJiItemSlot2 = GetMiJiItemSlot(curSelectedMiJiId);
			if (miJiItemSlot2 != null)
			{
				miJiItemSlot2.RefreshSubSlots();
			}
			break;
		}
		case MPETypes.SpellEditView_RightPart_Show:
			if (!canWuToggle.isOn)
			{
				gbRightPart.SetActive(value: true);
			}
			break;
		case MPETypes.SpellEditView_RightPart_Hide:
			gbRightPart.SetActive(value: false);
			break;
		case MPETypes.UPDATE_BAGPART_VIEW:
			m_XiuWeiText.SetLocalText(LocalString.xiuwei3, WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.XiuWei).ToString());
			m_GanWuText.SetLocalText(LocalString.ganwu3, WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.GanWu).ToString());
			break;
		case MPETypes.Switch_Teammate:
			if (!AppGame.Instance.m_MobileTest)
			{
				OnOpen();
				break;
			}
			if (isOpenMIji)
			{
				isOpenMIji = false;
				m_MobileBook.OnClickClose();
			}
			OnOpen();
			LearnViewNew.Instance.ShowCloseBtn(isShow: true);
			break;
		case MPETypes.MIjibookClose:
			isOpenMIji = false;
			xiulianBtn.transform.parent.SetActivate(active: true);
			LearnViewNew.Instance.SetTeamPos(isShow: true);
			LearnViewNew.Instance.ShowCloseBtn(isShow: true);
			SetMijiPartPos(openMiji: false);
			gbRightPart.SetActivate(active: true);
			break;
		case MPETypes.EQUIP_SPELLFROMTIP:
			if (IsComboPanel)
			{
				if ((long)args.Params[0] != 0L)
				{
					panel_Combo.ShowOrHideMobileMask(isShow: true);
				}
			}
			else
			{
				ShowMask(mbShow: true);
			}
			break;
		case MPETypes.MJ_REFRESH_LEFTNEXT:
		{
			long num = 0L;
			num = (normalMiJiToggle.isOn ? curSelectedMiJiId : ((!stealMiJiToggle.isOn) ? curSelectedMiJiIdSkill : curSelectedMiJiIdSteal));
			MiJiItemSlot miJiItemSlot = GetMiJiItemSlot(num);
			if (miJiItemSlot != null)
			{
				miJiItemSlot.RefreshSpellLevel();
			}
			break;
		}
		case MPETypes.MijibookCloseSecondRoot:
			OpenMijibook();
			break;
		}
		return true;
	}

	public void ShowRightPart(bool mbShow)
	{
		gbRightPart.SetActive(mbShow);
	}

	private void ShowMask(bool mbShow)
	{
		if (spellMask != null)
		{
			spellMask.enabled = mbShow;
			spellMask.GetComponent<Canvas>().overrideSorting = mbShow;
		}
	}

	public void OnClickOpenXiulian()
	{
		if (m_CurSelectMiJiItemSlot == null)
		{
			Tools.ShowItemUsedPop(LocalString.selectwuxue);
			return;
		}
		if (title != null)
		{
			title.SetLocalText(LocalString.tags_xiulian);
		}
		canWuToggle.transform.parent.parent.SetActivate(active: true);
		xiulianBtn.transform.parent.SetActivate(active: false);
		Xiulian();
		gbRightPart.SetActivate(active: false);
		if (AppGame.Instance.m_MobileTest)
		{
			LearnViewNew.Instance.SetTeamPos(isShow: false);
			SetMijiPartPos(openMiji: true);
		}
	}

	private void SetMijiPartPos(bool openMiji)
	{
		if (AppGame.Instance.m_MobileTest)
		{
			listRoot.transform.GetComponent<RectTransform>().anchoredPosition = new Vector2(openMiji ? (-150) : 0, 0f);
		}
	}

	public void OnClickOpenConfig()
	{
		if (title != null)
		{
			title.SetLocalText(LocalString.wuxue);
		}
		if (configToggle.isOn)
		{
			sortDropdown.SetActivate(active: true);
			findInput.SetActivate(active: true);
			LearnViewNew.Instance.SetTeamPos(isShow: true);
			toggleGroup.SetActivate(active: true);
			canWuToggle.transform.parent.parent.SetActivate(active: true);
			btn_TaoLuPeiZhi.SetActivate(!LearnViewNew.Instance.isShowNpc);
			btn_ZiChuangLianZhao.SetActivate(!LearnViewNew.Instance.isShowNpc);
			dilan.SetActivate(!AppGame.Instance.m_MobileTest);
			stealMiJiToggle.isOn = false;
			skillMiJiToggle.isOn = false;
			normalMiJiToggle.isOn = true;
			listGridConfig.gameObject.SetActive(value: false);
			listRectConfig.transform.parent.SetActivate(active: false);
			gbRightPart.SetActive(value: true);
			gbRightPartCanwu.SetActivate(active: false);
			SetTaoLuDropdownEvent();
			SetCanwuToggle();
			UpdateTaoLuToggle();
			OnClickNormalMiJi();
			UpdateActiveTaoluToggleIcon();
			RefreshGrid(SpellType.ST_ZHAOSHI, m_Entity.m_SpellManager.curTaoluType);
			RefreshGrid(SpellType.ST_AOYI, m_Entity.m_SpellManager.curTaoluType);
			RefreshGrid(SpellType.ST_GONGTI, m_Entity.m_SpellManager.curTaoluType);
			m_XiuWeiText.SetLocalText(LocalString.xiuwei3, WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.XiuWei).ToString());
			m_GanWuText.SetLocalText(LocalString.ganwu3, WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.GanWu).ToString());
			m_SwitchTaoLuPanel.SetActivate(active: false);
			curEditTaoluIndex = -1;
			m_ChangeTaoLuTypeDirTemp.Clear();
			gbPendingTaolu.SetActivate(active: false);
		}
	}

	public void OnClickOpenCanwu()
	{
		if (title != null)
		{
			title.SetLocalText(LocalString.canwu);
		}
		if (canWuToggle.isOn)
		{
			sortDropdown.SetActivate(active: false);
			findInput.SetActivate(active: false);
			if (AppGame.Instance.m_MobileTest)
			{
				LearnViewNew.Instance.SetTeamPos(isShow: false);
				canWuToggle.transform.parent.parent.SetActivate(active: false);
				listRectConfig.transform.parent.SetActivate(active: true);
			}
			MiJiBookView miJiBookView = FormManager.Instance.Find("MiJiBookView") as MiJiBookView;
			if (miJiBookView != null)
			{
				miJiBookView.OnClickClose();
			}
			btn_TaoLuPeiZhi.SetActivate(active: false);
			btn_ZiChuangLianZhao.SetActivate(active: false);
			dilan.SetActivate(active: false);
			gbRightPart.SetActivate(active: false);
			toggleGroup.SetActivate(active: false);
			listRectSteal.gameObject.SetActive(value: false);
			listRectSkill.gameObject.SetActive(value: false);
			listRect.gameObject.SetActive(value: false);
			listRectConfig.transform.parent.SetActivate(active: true);
			listGridConfig.gameObject.SetActive(value: true);
			SpellSynthesis.GetData();
			List<UIItemData> list = new List<UIItemData>();
			if (!AppGame.Instance.m_MobileTest)
			{
				list.Add(new SynthesisItemType
				{
					type = 14
				});
				list.Add(new SynthesisItemType
				{
					type = 15
				});
				list.Add(new SynthesisItemType
				{
					type = 16
				});
				listGridConfig.DataProvider = list;
				ShowSubtype2(curSelectedConfigId, mbShow: false);
			}
			else
			{
				renToggle.isOn = true;
			}
		}
	}

	public void RefreshCanwu(ItemPrototype itemData)
	{
		if (itemData == null)
		{
			gbRightPartCanwu.SetActivate(active: false);
			return;
		}
		gbRightPartCanwu.SetActivate(active: true);
		SpellSynthesis spellSynthesis = (curSelectSynthesis = SpellSynthesis.GetSynthesisByItemId(itemData.itemId));
		RefreshSynthesisGrid(spellSynthesis, MartialType.NeedMartial);
		RefreshSynthesisGrid(spellSynthesis, MartialType.ExMartial);
		RefreshSynthesisGrid(spellSynthesis, MartialType.MixMartial);
		RotateSlots(needMartialsGrid);
		martialName.SetLocalText(ItemPrototype.GetNameStr(itemData.itemId, mbUseQuaColor: false));
		if (AppGame.Instance.m_MobileTest)
		{
			costText.SetLocalText(LocalString.cost6, spellSynthesis.costGanwu);
			bool flag = IsCanwu(itemData);
			canwuText.SetLocalText(flag ? LocalString.canwu2 : LocalString.weicanwu);
		}
		else
		{
			costText.SetLocalText(LocalString.costganwu3, spellSynthesis.costGanwu);
		}
		if (itemData.subType == 20)
		{
			bool flag2 = m_Entity.m_SpellManager.IsSynthesisSpell(spellSynthesis.itemId);
			if (AppGame.Instance.m_MobileTest)
			{
				weicanwuRect.SetActivate(!flag2);
				yicanwuRect.SetActivate(flag2);
			}
			else
			{
				costBtn.SetActivate(!flag2);
			}
		}
		else
		{
			bool flag3 = m_Entity.m_MiJiMgr.HaveMiJi(spellSynthesis.itemId);
			if (AppGame.Instance.m_MobileTest)
			{
				weicanwuRect.SetActivate(!flag3);
				yicanwuRect.SetActivate(flag3);
			}
			else
			{
				costBtn.SetActivate(!flag3);
			}
		}
		if (needTip != null)
		{
			needTip.SetLocalText(curSelectSynthesis.isCostSpell ? LocalString.needwuxue : LocalString.needwuxue2);
		}
		if (tip != null)
		{
			bool flag4 = CheckCondition(showTip: false);
			tip.SetActivate(active: true);
			tipText.SetLocalText(flag4 ? LocalString.condsatisfied : LocalString.condunsatisfied);
			tip.sprite = (flag4 ? tipSprites[0] : tipSprites[1]);
		}
	}

	private bool IsCanwu(ItemPrototype itemData)
	{
		return (LearnViewNew.Instance.isShowNpc ? LearnViewNew.Instance.npcEntity : WorldManager.Instance.m_PlayerEntity).m_SpellManager.IsSynthesisSpell(itemData.itemId);
	}

	private void RefreshSynthesisGrid(SpellSynthesis spellSynthesis, MartialType type)
	{
		List<long> list = new List<long>();
		List<UIItemData> list2 = new List<UIItemData>();
		int num = 0;
		UIItemGrid uIItemGrid = null;
		switch (type)
		{
		case MartialType.NeedMartial:
		{
			uIItemGrid = needMartialsGrid;
			for (int j = 0; j < spellSynthesis.itemid.Length; j++)
			{
				if (spellSynthesis.itemid[j] != 0)
				{
					list.Add(spellSynthesis.itemid[j]);
				}
			}
			if (AppGame.Instance.m_MobileTest && spellSynthesis.exItem != 0)
			{
				list.Add(spellSynthesis.exItem);
			}
			num = list.Count;
			break;
		}
		case MartialType.ExMartial:
			if (AppGame.Instance.m_MobileTest)
			{
				return;
			}
			uIItemGrid = exMartialsGrid;
			if (spellSynthesis.exItem != 0)
			{
				list = new List<long> { spellSynthesis.exItem };
			}
			num = list.Count;
			break;
		case MartialType.MixMartial:
		{
			uIItemGrid = mixMartialsGrid;
			ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(spellSynthesis.itemId);
			if (itemPrototype.subType == 20)
			{
				list.Add(int.Parse(itemPrototype.miscvalue1));
			}
			else
			{
				long mijiGroupId = itemPrototype.GetMijiGroupId();
				if (mijiGroupId != 0L)
				{
					List<MiJiPage> pageListByGroupId = MiJiPage.GetPageListByGroupId(mijiGroupId);
					if (pageListByGroupId != null)
					{
						for (int i = 0; i < pageListByGroupId.Count; i++)
						{
							if (pageListByGroupId[i].misvalue != 0L && !list.Contains(pageListByGroupId[i].misvalue))
							{
								list.Add(pageListByGroupId[i].misvalue);
							}
						}
					}
				}
			}
			num = list.Count;
			break;
		}
		}
		for (int k = 0; k < num; k++)
		{
			SpellItemDataNew spellItemDataNew = new SpellItemDataNew();
			if (k < list.Count)
			{
				spellItemDataNew.spellId = list[k];
			}
			else
			{
				spellItemDataNew.spellId = 0L;
			}
			spellItemDataNew.guid = m_Entity.guid;
			spellItemDataNew.isFromCanwu = true;
			list2.Add(spellItemDataNew);
		}
		uIItemGrid.AutoSelect = false;
		uIItemGrid.DataProvider = list2;
	}

	private void RotateSlots(UIItemGrid grid)
	{
	}

	public void OnClickNormalMiJi()
	{
		ShowSubtype(curSelectedMiJiIdSteal, mbShow: false);
		if (!normalMiJiToggle.isOn)
		{
			return;
		}
		listRectSteal.gameObject.SetActive(value: false);
		listRectSkill.gameObject.SetActive(value: false);
		listRect.gameObject.SetActive(value: true);
		if (m_Entity == null)
		{
			return;
		}
		if (AppGame.Instance.m_MobileTest)
		{
			if (LearnViewNew.Instance.isShowNpc)
			{
				ShowMiJi(m_Entity.m_SpellManager.curTaoluType);
			}
			else
			{
				ShowMiJi((TAOLU_TYPE)((taolu_Dropdown.value == 4) ? (taolu_Dropdown.value + 1) : taolu_Dropdown.value));
			}
		}
		else if (jianToggle.isOn)
		{
			ShowMiJi(TAOLU_TYPE.TAOLU_JIAN);
		}
		else if (daoToggle.isOn)
		{
			ShowMiJi(TAOLU_TYPE.TAOLU_DAO);
		}
		else if (qiangToggle.isOn)
		{
			ShowMiJi(TAOLU_TYPE.TAOLU_QIANG);
		}
		else if (quanToggle.isOn)
		{
			ShowMiJi(TAOLU_TYPE.TAOLU_QUAN);
		}
		else if (anQiToggle.isOn)
		{
			ShowMiJi(TAOLU_TYPE.TAOLU_ANQI);
		}
	}

	public void OnClickStealMiJi()
	{
		ShowSubtype(curSelectedMiJiId, mbShow: false);
		if (!stealMiJiToggle.isOn)
		{
			return;
		}
		listRectSteal.gameObject.SetActive(value: true);
		listRectSkill.gameObject.SetActive(value: false);
		listRect.gameObject.SetActive(value: false);
		if (m_Entity == null || m_Entity == null)
		{
			return;
		}
		if (AppGame.Instance.m_MobileTest)
		{
			if (LearnViewNew.Instance.isShowNpc)
			{
				ShowMiJi(m_Entity.m_SpellManager.curTaoluType);
			}
			else
			{
				ShowMiJi((TAOLU_TYPE)((taolu_Dropdown.value == 4) ? (taolu_Dropdown.value + 1) : taolu_Dropdown.value));
			}
		}
		else if (jianToggle.isOn)
		{
			ShowMiJi(TAOLU_TYPE.TAOLU_JIAN);
		}
		else if (daoToggle.isOn)
		{
			ShowMiJi(TAOLU_TYPE.TAOLU_DAO);
		}
		else if (qiangToggle.isOn)
		{
			ShowMiJi(TAOLU_TYPE.TAOLU_QIANG);
		}
		else if (quanToggle.isOn)
		{
			ShowMiJi(TAOLU_TYPE.TAOLU_QUAN);
		}
		else if (anQiToggle.isOn)
		{
			ShowMiJi(TAOLU_TYPE.TAOLU_ANQI);
		}
	}

	public void OnClickSkillMiJi()
	{
		ShowSubtype(curSelectedMiJiId, mbShow: false);
		if (!skillMiJiToggle.isOn)
		{
			return;
		}
		listRectSkill.gameObject.SetActive(value: true);
		listRectSteal.gameObject.SetActive(value: false);
		listRect.gameObject.SetActive(value: false);
		if (m_Entity == null || m_Entity == null)
		{
			return;
		}
		if (AppGame.Instance.m_MobileTest)
		{
			if (LearnViewNew.Instance.isShowNpc)
			{
				ShowMiJi(m_Entity.m_SpellManager.curTaoluType);
			}
			else
			{
				ShowMiJi((TAOLU_TYPE)((taolu_Dropdown.value == 4) ? (taolu_Dropdown.value + 1) : taolu_Dropdown.value));
			}
		}
		else if (jianToggle.isOn)
		{
			ShowMiJi(TAOLU_TYPE.TAOLU_JIAN);
		}
		else if (daoToggle.isOn)
		{
			ShowMiJi(TAOLU_TYPE.TAOLU_DAO);
		}
		else if (qiangToggle.isOn)
		{
			ShowMiJi(TAOLU_TYPE.TAOLU_QIANG);
		}
		else if (quanToggle.isOn)
		{
			ShowMiJi(TAOLU_TYPE.TAOLU_QUAN);
		}
		else if (anQiToggle.isOn)
		{
			ShowMiJi(TAOLU_TYPE.TAOLU_ANQI);
		}
	}

	public void UpdateTaoLuToggle()
	{
		jianToggle.SetActivate(!LearnViewNew.Instance.isShowNpc);
		daoToggle.SetActivate(!LearnViewNew.Instance.isShowNpc);
		qiangToggle.SetActivate(!LearnViewNew.Instance.isShowNpc);
		quanToggle.SetActivate(!LearnViewNew.Instance.isShowNpc);
		anQiToggle.SetActivate(!LearnViewNew.Instance.isShowNpc);
		jianToggle.isOn = false;
		daoToggle.isOn = false;
		qiangToggle.isOn = false;
		quanToggle.isOn = false;
		anQiToggle.isOn = false;
		jianZhuang.SetActivate(active: false);
		daoZhuang.SetActivate(active: false);
		qiangZhuang.SetActivate(active: false);
		quanZhuang.SetActivate(active: false);
		anQiZhuang.SetActivate(active: false);
		switch (m_Entity.m_SpellManager.curTaoluType)
		{
		case TAOLU_TYPE.TAOLU_JIAN:
			jianToggle.SetActivate(active: true);
			jianToggle.isOn = true;
			jianZhuang.SetActivate(active: true);
			break;
		case TAOLU_TYPE.TAOLU_DAO:
			daoToggle.SetActivate(active: true);
			daoToggle.isOn = true;
			daoZhuang.SetActivate(active: true);
			break;
		case TAOLU_TYPE.TAOLU_QIANG:
			qiangToggle.SetActivate(active: true);
			qiangToggle.isOn = true;
			qiangZhuang.SetActivate(active: true);
			break;
		case TAOLU_TYPE.TAOLU_QUAN:
			quanToggle.SetActivate(active: true);
			quanToggle.isOn = true;
			quanZhuang.SetActivate(active: true);
			break;
		case TAOLU_TYPE.TAOLU_ANQI:
			anQiToggle.SetActivate(active: true);
			anQiToggle.isOn = true;
			anQiZhuang.SetActivate(active: true);
			break;
		case TAOLU_TYPE.TAOLU_TONGYONG:
			break;
		}
	}

	private void UpdateActiveTaoluToggleIcon()
	{
		jianActive.gameObject.SetActive(value: false);
		daoActive.gameObject.SetActive(value: false);
		qiangActive.gameObject.SetActive(value: false);
		quanActive.gameObject.SetActive(value: false);
		anQiActive.gameObject.SetActive(value: false);
		switch (m_Entity.m_SpellManager.curTaoluType)
		{
		case TAOLU_TYPE.TAOLU_JIAN:
			jianActive.gameObject.SetActive(value: true);
			break;
		case TAOLU_TYPE.TAOLU_DAO:
			daoActive.gameObject.SetActive(value: true);
			break;
		case TAOLU_TYPE.TAOLU_QIANG:
			qiangActive.gameObject.SetActive(value: true);
			break;
		case TAOLU_TYPE.TAOLU_QUAN:
			quanActive.gameObject.SetActive(value: true);
			break;
		case TAOLU_TYPE.TAOLU_ANQI:
			anQiActive.gameObject.SetActive(value: true);
			break;
		case TAOLU_TYPE.TAOLU_TONGYONG:
			break;
		}
	}

	private void ShowMiJi(TAOLU_TYPE taoluType)
	{
		if (m_Entity == null)
		{
			return;
		}
		if (normalMiJiToggle.isOn)
		{
			ShowSubtype(curSelectedMiJiId, mbShow: false);
		}
		else if (stealMiJiToggle.isOn)
		{
			ShowSubtype(curSelectedMiJiIdSteal, mbShow: false);
		}
		else
		{
			ShowSubtype(curSelectedMiJiIdSkill, mbShow: false);
		}
		if (normalMiJiToggle.isOn)
		{
			List<Item> list = m_Entity.m_MiJiMgr.GetMiJi((int)taoluType).ConvertAll((UIItemData x) => x as Item);
			if (LearnViewNew.Instance.isShowNpc)
			{
				List<UIItemData> list2 = m_Entity.m_SpellManager.GetNpcFightSpellByType(SpellType.ST_GONGTI);
				if (m_Entity.IsRandomNpc() || m_Entity.IsNotRandomNpcRandomSpellAndNoNpcFight())
				{
					list2 = m_Entity.m_SpellManager.GetNoFightNpcSpellByType(SpellType.ST_GONGTI);
				}
				if (list2 != null && list2.Count > 0)
				{
					ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(34988L);
					if (itemPrototype != null)
					{
						Item item = new Item();
						item.Create(itemPrototype);
						list.Insert(0, item);
					}
				}
			}
			SortAndFilter(list);
			listGrid.DataProvider = list.ConvertAll((Converter<Item, UIItemData>)((Item x) => x));
			origHeightContent = listGrid.GetComponent<RectTransform>().sizeDelta.y;
			return;
		}
		if (stealMiJiToggle.isOn)
		{
			List<Item> list3 = new List<Item>();
			for (int num = 34993; num <= 35000; num++)
			{
				if (num == 34998 || num == 34999)
				{
					continue;
				}
				ItemPrototype itemPrototype2 = ItemPrototype.GetItemPrototype(num);
				if (itemPrototype2 != null)
				{
					int result = 0;
					if (int.TryParse(itemPrototype2.miscvalue2, out result) && result == (int)taoluType)
					{
						Item item2 = new Item();
						item2.Create(itemPrototype2);
						list3.Add(item2);
						break;
					}
				}
			}
			SortAndFilter(list3);
			listGridSteal.DataProvider = list3.ConvertAll((Converter<Item, UIItemData>)((Item x) => x));
			origHeightContentSteal = listGridSteal.GetComponent<RectTransform>().sizeDelta.y;
			return;
		}
		List<Item> list4 = new List<Item>();
		for (int num2 = 34989; num2 <= 35020; num2++)
		{
			if (num2 >= 34993 && num2 <= 35019)
			{
				continue;
			}
			ItemPrototype itemPrototype3 = ItemPrototype.GetItemPrototype(num2);
			if (itemPrototype3 != null)
			{
				int result2 = 0;
				if (int.TryParse(itemPrototype3.miscvalue2, out result2) && result2 == (int)taoluType)
				{
					Item item3 = new Item();
					item3.Create(itemPrototype3);
					list4.Add(item3);
					break;
				}
			}
		}
		SortAndFilter(list4);
		listGridSkill.DataProvider = list4.ConvertAll((Converter<Item, UIItemData>)((Item x) => x));
		origHeightContentSkill = listGridSkill.GetComponent<RectTransform>().sizeDelta.y;
	}

	private void SortAndFilter(List<Item> items)
	{
		if (!string.IsNullOrEmpty(findInput.text))
		{
			for (int num = items.Count - 1; num >= 0; num--)
			{
				if (!items[num].Name_NOS.Contains(findInput.text))
				{
					items.RemoveAt(num);
				}
			}
		}
		if (sortDropdown.value == 0)
		{
			return;
		}
		bool isAscending = sortDropdown.value == 1;
		items.Sort(delegate(Item a, Item b)
		{
			if (a == null)
			{
				if (b != null)
				{
					if (!isAscending)
					{
						return 1;
					}
					return -1;
				}
				return 0;
			}
			if (b == null)
			{
				if (!isAscending)
				{
					return -1;
				}
				return 1;
			}
			int num2 = a.m_Quality.CompareTo(b.m_Quality);
			return (!isAscending) ? (-num2) : num2;
		});
	}

	public void ShowSubtype(long mijiId, bool mbShow)
	{
		MiJiItemSlot miJiItemSlot = GetMiJiItemSlot(mijiId);
		if (miJiItemSlot == null)
		{
			return;
		}
		if (mbShow)
		{
			miJiItemSlot.RefreshEquipState();
		}
		UIItemGrid obj = (normalMiJiToggle.isOn ? listGrid : (stealMiJiToggle.isOn ? listGridSteal : listGridSkill));
		if (normalMiJiToggle.isOn)
		{
			curSelectedMiJiId = mijiId;
		}
		else if (stealMiJiToggle.isOn)
		{
			curSelectedMiJiIdSteal = mijiId;
		}
		else
		{
			curSelectedMiJiIdSkill = mijiId;
		}
		float y = (normalMiJiToggle.isOn ? origHeightPartSlot : (stealMiJiToggle.isOn ? origHeightPartSlotSteal : origHeightPartSlotSkill));
		float y2 = (normalMiJiToggle.isOn ? origHeightContent : (stealMiJiToggle.isOn ? origHeightContentSteal : origHeightContentSkill));
		miJiItemSlot.mbexpand = mbShow;
		UIItemGrid gridSubType = miJiItemSlot.gridSubType;
		RectTransform component = gridSubType.GetComponent<RectTransform>();
		RectTransform component2 = miJiItemSlot.GetComponent<RectTransform>();
		RectTransform component3 = obj.GetComponent<RectTransform>();
		if (mbShow)
		{
			float y3 = 0f - component.anchoredPosition.y + component.rect.height;
			component2.sizeDelta = new Vector2(component2.sizeDelta.x, y3);
			component3.sizeDelta = new Vector2(component3.sizeDelta.x, component3.sizeDelta.y + component.rect.height);
		}
		else
		{
			component2.sizeDelta = new Vector2(component2.sizeDelta.x, y);
			component3.sizeDelta = new Vector2(component3.sizeDelta.x, y2);
		}
		gridSubType.transform.gameObject.SetActive(mbShow);
		if (yindao)
		{
			if (firstMijiChild == null)
			{
				firstMijiChild = gridSubType.transform.GetChild(0).gameObject;
			}
			yindaoView.OnNext(1);
			yindaoView.AddUICanvas(firstMijiChild);
		}
	}

	private MiJiItemSlot GetMiJiItemSlot(long mijiId)
	{
		UIItemGrid obj = (normalMiJiToggle.isOn ? listGrid : (stealMiJiToggle.isOn ? listGridSteal : listGridSkill));
		MiJiItemSlot result = null;
		MiJiItemSlot[] componentsInChildren = obj.GetComponentsInChildren<MiJiItemSlot>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i].itemData.GetItemPro().itemId == mijiId)
			{
				result = componentsInChildren[i];
				break;
			}
		}
		return result;
	}

	private SynthesisItemSlot GetMiJiItemSlot2(int mijiId)
	{
		UIItemGrid uIItemGrid = listGridConfig;
		SynthesisItemSlot result = null;
		SynthesisItemSlot[] componentsInChildren = uIItemGrid.GetComponentsInChildren<SynthesisItemSlot>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i].spellItemData.type == mijiId)
			{
				result = componentsInChildren[i];
				break;
			}
		}
		return result;
	}

	private MiJiSpellItemSlot GetSubtype(int mijiId, int subspellId)
	{
		MiJiItemSlot miJiItemSlot = null;
		MiJiSpellItemSlot result = null;
		miJiItemSlot = GetMiJiItemSlot(mijiId);
		if (miJiItemSlot == null)
		{
			return result;
		}
		MiJiSpellItemSlot[] componentsInChildren = miJiItemSlot.transform.Find("subgrid").GetComponent<UIItemGrid>().GetComponentsInChildren<MiJiSpellItemSlot>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i].itemData.spellId == subspellId)
			{
				result = componentsInChildren[i];
				break;
			}
		}
		return result;
	}

	public void ClickSubtype(int mijiId, int subSpellId)
	{
		MiJiSpellItemSlot subtype = GetSubtype(mijiId, subSpellId);
		if (!(subtype == null))
		{
			subtype.OnClickItemWithoutSound();
		}
	}

	public void ShowSubtype2(int mijiId, bool mbShow)
	{
		SynthesisItemSlot miJiItemSlot = GetMiJiItemSlot2(mijiId);
		if (!(miJiItemSlot == null))
		{
			UIItemGrid uIItemGrid = listGridConfig;
			curSelectedConfigId = mijiId;
			float y = origHeightPartSlotConfig;
			float y2 = origHeightContentConfig;
			miJiItemSlot.mbexpand = mbShow;
			UIItemGrid gridSubType = miJiItemSlot.gridSubType;
			RectTransform component = gridSubType.GetComponent<RectTransform>();
			RectTransform component2 = miJiItemSlot.GetComponent<RectTransform>();
			RectTransform component3 = uIItemGrid.GetComponent<RectTransform>();
			if (mbShow)
			{
				float y3 = 0f - component.anchoredPosition.y + component.rect.height;
				component2.sizeDelta = new Vector2(component2.sizeDelta.x, y3);
				component3.sizeDelta = new Vector2(component3.sizeDelta.x, component3.sizeDelta.y + component.rect.height);
			}
			else
			{
				component2.sizeDelta = new Vector2(component2.sizeDelta.x, y);
				component3.sizeDelta = new Vector2(component3.sizeDelta.x, y2);
			}
			gridSubType.transform.gameObject.SetActive(mbShow);
		}
	}

	public void OnClickJian()
	{
		if (jianToggle.isOn || AppGame.Instance.m_MobileTest)
		{
			RefreshGrid(SpellType.ST_ZHAOSHI);
			RefreshGrid(SpellType.ST_AOYI);
			RefreshGrid(SpellType.ST_GONGTI);
			ShowMiJi(TAOLU_TYPE.TAOLU_JIAN);
			ShowChangeTaoLu(TAOLU_TYPE.TAOLU_JIAN, jianToggle);
			img_WeaponType.sprite = sp_WeaponType[0];
			m_CurTaoLu = TAOLU_TYPE.TAOLU_JIAN;
		}
	}

	public void OnClickDao()
	{
		if (daoToggle.isOn || AppGame.Instance.m_MobileTest)
		{
			RefreshGrid(SpellType.ST_ZHAOSHI, TAOLU_TYPE.TAOLU_DAO);
			RefreshGrid(SpellType.ST_AOYI, TAOLU_TYPE.TAOLU_DAO);
			RefreshGrid(SpellType.ST_GONGTI, TAOLU_TYPE.TAOLU_DAO);
			ShowMiJi(TAOLU_TYPE.TAOLU_DAO);
			ShowChangeTaoLu(TAOLU_TYPE.TAOLU_DAO, daoToggle);
			img_WeaponType.sprite = sp_WeaponType[1];
			m_CurTaoLu = TAOLU_TYPE.TAOLU_DAO;
		}
	}

	public void OnClickQiang()
	{
		if (qiangToggle.isOn || AppGame.Instance.m_MobileTest)
		{
			RefreshGrid(SpellType.ST_ZHAOSHI, TAOLU_TYPE.TAOLU_QIANG);
			RefreshGrid(SpellType.ST_AOYI, TAOLU_TYPE.TAOLU_QIANG);
			RefreshGrid(SpellType.ST_GONGTI, TAOLU_TYPE.TAOLU_QIANG);
			ShowMiJi(TAOLU_TYPE.TAOLU_QIANG);
			ShowChangeTaoLu(TAOLU_TYPE.TAOLU_QIANG, qiangToggle);
			img_WeaponType.sprite = sp_WeaponType[2];
			m_CurTaoLu = TAOLU_TYPE.TAOLU_QIANG;
		}
	}

	public void OnClickQuan()
	{
		if (quanToggle.isOn || AppGame.Instance.m_MobileTest)
		{
			RefreshGrid(SpellType.ST_ZHAOSHI, TAOLU_TYPE.TAOLU_QUAN);
			RefreshGrid(SpellType.ST_AOYI, TAOLU_TYPE.TAOLU_QUAN);
			RefreshGrid(SpellType.ST_GONGTI, TAOLU_TYPE.TAOLU_QUAN);
			ShowMiJi(TAOLU_TYPE.TAOLU_QUAN);
			ShowChangeTaoLu(TAOLU_TYPE.TAOLU_QUAN, quanToggle);
			img_WeaponType.sprite = sp_WeaponType[3];
			m_CurTaoLu = TAOLU_TYPE.TAOLU_QUAN;
		}
	}

	public void OnClickAnqi(bool isOn)
	{
		if (anQiToggle.isOn || AppGame.Instance.m_MobileTest)
		{
			RefreshGrid(SpellType.ST_ZHAOSHI, TAOLU_TYPE.TAOLU_ANQI);
			RefreshGrid(SpellType.ST_AOYI, TAOLU_TYPE.TAOLU_ANQI);
			RefreshGrid(SpellType.ST_GONGTI, TAOLU_TYPE.TAOLU_ANQI);
			ShowMiJi(TAOLU_TYPE.TAOLU_ANQI);
			ShowChangeTaoLu(TAOLU_TYPE.TAOLU_ANQI, anQiToggle);
			img_WeaponType.sprite = sp_WeaponType[5];
			m_CurTaoLu = TAOLU_TYPE.TAOLU_ANQI;
		}
	}

	public void ShowChangeTaoLu(TAOLU_TYPE taoluType, ToggleEx toggle)
	{
		AudioController.PlayBtn("system_wuxueqie", mbOverlap: true);
		string text = LocalString.fistconf;
		switch (taoluType)
		{
		case TAOLU_TYPE.TAOLU_JIAN:
			text = LocalString.swordconf;
			break;
		case TAOLU_TYPE.TAOLU_DAO:
			text = LocalString.knifeconf;
			break;
		case TAOLU_TYPE.TAOLU_QIANG:
			text = LocalString.spearconf;
			break;
		case TAOLU_TYPE.TAOLU_QUAN:
			text = LocalString.fistconf;
			break;
		case TAOLU_TYPE.TAOLU_ANQI:
			text = LocalString.anqiconf;
			break;
		}
		peiZhiTaoLuName.SetLocalText(text);
		if (LearnViewNew.Instance.isShowNpc)
		{
			gbYiQiYong.gameObject.SetActive(value: false);
			gbQiYong.gameObject.SetActive(value: false);
			return;
		}
		gbYiQiYong.gameObject.SetActive(m_Entity.m_SpellManager.curTaoluType == taoluType);
		gbQiYong.gameObject.SetActive(m_Entity.m_SpellManager.curTaoluType != taoluType);
		gbQiYong.onClick.RemoveAllListeners();
		gbQiYong.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_wuxueqie");
			m_Entity.m_SpellManager.ChangeSpellTaoLu(taoluType);
			UpdateTaoLuToggle();
			if (m_Entity.m_SpellManager.curTaoluType != taoluType && taolu_Dropdown != null)
			{
				taolu_Dropdown.onValueChanged.Invoke((int)((taoluType == TAOLU_TYPE.TAOLU_ANQI) ? TAOLU_TYPE.TAOLU_TONGYONG : taoluType));
			}
		});
	}

	public void RefreshGrid(SpellType spellType, TAOLU_TYPE taoluType = TAOLU_TYPE.TAOLU_JIAN)
	{
		UIItemGrid uIItemGrid = null;
		int num = 0;
		switch (spellType)
		{
		case SpellType.ST_ZHAOSHI:
			uIItemGrid = gridZhuDong;
			num = 4;
			break;
		case SpellType.ST_AOYI:
			uIItemGrid = gridBeiDong;
			num = 3;
			break;
		case SpellType.ST_GONGTI:
			uIItemGrid = gridGongTi;
			num = 1;
			break;
		}
		if (uIItemGrid == null || m_Entity?.m_SpellManager == null)
		{
			return;
		}
		List<long> equipSpell = m_Entity.m_SpellManager.GetEquipSpell(spellType, taoluType);
		List<UIItemData> list = new List<UIItemData>();
		for (int i = 0; i < num; i++)
		{
			SpellItemDataNew spellItemDataNew = new SpellItemDataNew();
			spellItemDataNew.taoluType = taoluType;
			spellItemDataNew.spellType = spellType;
			if (i < equipSpell.Count)
			{
				spellItemDataNew.spellId = equipSpell[i];
			}
			else
			{
				spellItemDataNew.spellId = 0L;
			}
			spellItemDataNew.guid = m_Entity.guid;
			spellItemDataNew.isFromCanwu = false;
			list.Add(spellItemDataNew);
		}
		uIItemGrid.DataProvider = list;
	}

	public void OpenSwitchTaoLuPanel()
	{
		AudioController.PlayBtn("system_tongyongdj");
		m_SwitchTaoLuPanel.SetActivate(active: true);
		Canvas component = m_SwitchTaoLuPanel.GetComponent<Canvas>();
		if (component != null && LearnViewNew.Instance != null)
		{
			component.sortingOrder = LearnViewNew.Instance.Depth + 1;
		}
		gbPendingTaolu.SetActivate(active: false);
		m_ChangeTaoLuTypeDirTemp.Clear();
		foreach (KeyValuePair<int, TAOLU_TYPE> item in WorldManager.Instance.m_PlayerEntity.m_SpellManager.m_ChangeTaoLuTypeDir)
		{
			m_ChangeTaoLuTypeDirTemp.Add(item.Key, item.Value);
		}
		RefreshCurTaoLu();
		bool flag = WorldManager.Instance.m_PlayerEntity.m_SpellManager.WillLockTaoLuTeJi();
		gbTaoLuTeJiLock.SetActive(flag);
		gbTaoLuTeJiUnLock.SetActive(!flag);
	}

	private void OpenSpellComboPanel()
	{
		AudioController.PlayBtn("system_tongyongdj");
		panel_Combo.OpenPanel(m_CurTaoLu);
	}

	private void CloseSwitchTaoLuPanel(bool mbWithSound = false)
	{
		if (mbWithSound)
		{
			AudioController.PlayBtn("system_tongyongdj");
		}
		m_SwitchTaoLuPanel.SetActivate(active: false);
		curEditTaoluIndex = -1;
		m_ChangeTaoLuTypeDirTemp.Clear();
		gbPendingTaolu.SetActivate(active: false);
	}

	public void OnClickSaveTaoLu()
	{
		WorldManager.Instance.m_PlayerEntity.m_SpellManager.EditMailRoleTaoLu(m_ChangeTaoLuTypeDirTemp);
		CloseSwitchTaoLuPanel();
	}

	public void OnClickCancelTaoLu()
	{
		CloseSwitchTaoLuPanel(mbWithSound: true);
	}

	private void RefreshCurTaoLu()
	{
		List<UIItemData> list = new List<UIItemData>();
		foreach (KeyValuePair<int, TAOLU_TYPE> item in m_ChangeTaoLuTypeDirTemp)
		{
			TaoluItemData taoluItemData = new TaoluItemData();
			taoluItemData.index = item.Key;
			taoluItemData.taoluType = item.Value;
			list.Add(taoluItemData);
		}
		gridCurTaolu.DataProvider = list;
	}

	private int ConvertTaoLuGridIndexToTaoLuType(int index)
	{
		int result = index;
		if (index > 3)
		{
			result = index + 1;
		}
		return result;
	}

	public void ShowPendingTaoLu(TaoluItemSlot taoluItemSlot)
	{
		if (taoluItemSlot == null)
		{
			return;
		}
		if (curEditTaoluIndex == taoluItemSlot.nIndex)
		{
			gbPendingTaolu.SetActivate(!gbPendingTaolu.activeInHierarchy);
			return;
		}
		curEditTaoluIndex = taoluItemSlot.nIndex;
		gbPendingTaolu.SetActivate(active: true);
		gbPendingTaolu.transform.SetParent(taoluItemSlot.transform);
		gbPendingTaolu.GetComponent<RectTransform>().anchoredPosition = new Vector2(265.5f, -0.5f);
		gbPendingTaolu.transform.SetParent(m_SwitchTaoLuPanel.transform);
		TAOLU_TYPE tAOLU_TYPE = m_ChangeTaoLuTypeDirTemp[ConvertTaoLuGridIndexToTaoLuType(curEditTaoluIndex)];
		List<UIItemData> list = new List<UIItemData>();
		if (tAOLU_TYPE != TAOLU_TYPE.TAOLU_NULL)
		{
			TaoluItemData taoluItemData = new TaoluItemData();
			taoluItemData.index = -1;
			taoluItemData.taoluType = TAOLU_TYPE.TAOLU_NULL;
			list.Add(taoluItemData);
		}
		for (int i = 0; i <= 5; i++)
		{
			if (i != 4 && i != (int)tAOLU_TYPE)
			{
				TaoluItemData taoluItemData2 = new TaoluItemData();
				taoluItemData2.index = -1;
				taoluItemData2.taoluType = (TAOLU_TYPE)i;
				list.Add(taoluItemData2);
			}
		}
		gridPendingTaolu.DataProvider = list;
	}

	public void SelectPendingTaoluSlot(TAOLU_TYPE newTaoluType)
	{
		if (curEditTaoluIndex == -1)
		{
			return;
		}
		int num = -1;
		foreach (KeyValuePair<int, TAOLU_TYPE> item in m_ChangeTaoLuTypeDirTemp)
		{
			if (item.Value == newTaoluType)
			{
				num = item.Key;
			}
		}
		if (num != -1)
		{
			m_ChangeTaoLuTypeDirTemp[num] = TAOLU_TYPE.TAOLU_NULL;
		}
		m_ChangeTaoLuTypeDirTemp[ConvertTaoLuGridIndexToTaoLuType(curEditTaoluIndex)] = newTaoluType;
		gbPendingTaolu.SetActivate(active: false);
		curEditTaoluIndex = -1;
		RefreshCurTaoLu();
	}

	public void RefreshSpellEquipState()
	{
		if (panel_Combo.gameObject.activeSelf)
		{
			panel_Combo.RefreshSpellEquipState();
			return;
		}
		long num = 0L;
		num = (normalMiJiToggle.isOn ? curSelectedMiJiId : ((!stealMiJiToggle.isOn) ? curSelectedMiJiIdSkill : curSelectedMiJiIdSteal));
		MiJiItemSlot miJiItemSlot = GetMiJiItemSlot(num);
		if (miJiItemSlot != null)
		{
			miJiItemSlot.RefreshEquipState();
		}
	}

	private void SetTaoLuToggleEvent(ToggleEx toggle)
	{
		PointerInOutComponnet orAddComponent = toggle.GetOrAddComponent<PointerInOutComponnet>();
		orAddComponent.On_MouseIn = delegate
		{
			if (!toggle.isOn)
			{
				toggle.checkMark.SetActivate(active: false);
				toggle.graphic.SetActivate(active: true);
			}
		};
		orAddComponent.On_MouseOut = delegate
		{
			if (!toggle.isOn)
			{
				toggle.checkMark.SetActivate(active: true);
				toggle.graphic.SetActivate(active: false);
			}
		};
	}

	public bool ProcessEscKey()
	{
		if (panel_Combo.gameObject.activeSelf)
		{
			panel_Combo.ClosePanel();
			return true;
		}
		return false;
	}

	public void SetCanwuToggle()
	{
		if (AppGame.Instance.m_MobileTest)
		{
			renToggle.onValueChanged.RemoveAllListeners();
			tianToggle.onValueChanged.RemoveAllListeners();
			diToggle.onValueChanged.RemoveAllListeners();
			renToggle.onValueChanged.AddListener(delegate(bool isOn)
			{
				OnToggleClick(0, isOn);
			});
			tianToggle.onValueChanged.AddListener(delegate(bool isOn)
			{
				OnToggleClick(2, isOn);
			});
			diToggle.onValueChanged.AddListener(delegate(bool isOn)
			{
				OnToggleClick(1, isOn);
			});
		}
	}

	private void OnToggleClick(int index, bool isOn)
	{
		if (!isOn)
		{
			return;
		}
		int num = index + 14;
		Dictionary<long, SpellSynthesis> data = SpellSynthesis.GetData();
		List<UIItemData> list = new List<UIItemData>();
		foreach (KeyValuePair<long, SpellSynthesis> item in data)
		{
			ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(item.Value.itemId);
			if (itemPrototype != null && AnswerViewNew.IsMatchMultCondition(item.Value.showCondition, null))
			{
				if (num == 14 && itemPrototype.quality <= 14)
				{
					list.Add(itemPrototype);
				}
				else if (itemPrototype.quality == num)
				{
					list.Add(itemPrototype);
				}
			}
		}
		list.Sort(delegate(UIItemData a, UIItemData b)
		{
			string nameStr = ItemPrototype.GetNameStr(a as ItemPrototype, mbUseQuaColor: false);
			string nameStr2 = ItemPrototype.GetNameStr(b as ItemPrototype, mbUseQuaColor: false);
			return (nameStr.Length >= nameStr2.Length) ? 1 : (-1);
		});
		listGridConfig.AutoSelect = true;
		listGridConfig.DataProvider = list;
	}

	public void SetTaoLuDropdownEvent()
	{
		if (!AppGame.Instance.m_MobileTest)
		{
			return;
		}
		taolu_DropdownOptions = LocalStringArray.lianzhaotaolu_DropdownOptions;
		int num = (int)((m_Entity.m_SpellManager.curTaoluType != TAOLU_TYPE.TAOLU_ANQI) ? m_Entity.m_SpellManager.curTaoluType : TAOLU_TYPE.TAOLU_TONGYONG);
		int num2 = num;
		if (LearnViewNew.Instance.isShowNpc)
		{
			taolu_Dropdown.AddLocalOptions(new List<string> { taolu_DropdownOptions[num2] });
		}
		else
		{
			taolu_Dropdown.AddLocalOptions(taolu_DropdownOptions);
		}
		taolu_Dropdown.interactable = !LearnViewNew.Instance.isShowNpc;
		taolu_Dropdown.SetValueWithoutNotify((!LearnViewNew.Instance.isShowNpc) ? num2 : 0);
		attackIcon.sprite = attackSprites[(int)m_Entity.m_SpellManager.curTaoluType];
		taolu_Dropdown.onValueChanged.RemoveAllListeners();
		List<Action> actions = new List<Action>();
		actions.Add(OnClickJian);
		actions.Add(OnClickDao);
		actions.Add(OnClickQiang);
		actions.Add(OnClickQuan);
		taolu_Dropdown.onValueChanged.AddListener(delegate(int value)
		{
			int index;
			if (value == 4)
			{
				OnClickAnqi(isOn: true);
				index = 5;
			}
			else
			{
				actions[value]();
				index = value;
			}
			attackIcon.sprite = attackSprites[index];
		});
	}

	private bool IsShowXiulian()
	{
		if (LearnViewNew.Instance.isShowNpc)
		{
			return false;
		}
		return true;
	}

	public void Xiulian()
	{
		if (!IsComboPanel)
		{
			CommonTipView commonTipView = HintUILayer.Instance.FindOrElsePushForm("CommonTipView") as CommonTipView;
			if (commonTipView != null)
			{
				commonTipView.CommonButtonGroup.Close();
			}
			OpenMijibook();
		}
	}

	private void OpenMijibook()
	{
		isOpenMIji = true;
		m_MobileBook = MainUILayer.Instance.FindOrElsePushForm("MiJiBookView") as MijiBookView_mobile;
		List<MiJiPage> list = new List<MiJiPage>();
		bool isFromNpc = false;
		MiJiPage miJiPage = null;
		if (skillMiJiToggle.isOn)
		{
			foreach (UIItemData item in m_CurSelectMiJiItemSlot.mItemGrid.DataProvider)
			{
				if (item is MiJiSpellItemData miJiSpellItemData)
				{
					MiJiPage miJiPage2;
					if (LearnViewNew.Instance.isShowNpc)
					{
						miJiPage2 = new MiJiPage();
						miJiPage2.misvalue = miJiSpellItemData.spellId;
						miJiPage2.type = 1;
					}
					else
					{
						miJiPage2 = new MiJiPage
						{
							id = miJiSpellItemData.curMiJiPage.id,
							groupId = miJiSpellItemData.curMiJiPage.groupId,
							pageId = miJiSpellItemData.curMiJiPage.pageId,
							misvalue = miJiSpellItemData.spellId,
							type = 1
						};
					}
					list.Add(miJiPage2);
					list.Add(new MiJiPage
					{
						type = 2
					});
				}
			}
			isFromNpc = true;
		}
		else if ((!LearnViewNew.Instance.isShowNpc && !MiJiPage.IsVirtualMiJiPage(m_CurSelectMiJiItemSlot.itemData.curMiJiPage.id)) || (LearnViewNew.Instance.isShowNpc && !stealMiJiToggle.isOn && m_CurSelectMiJiItemSlot.itemData.item.GetItemPro().itemId != 34988))
		{
			list = MiJiPage.GetPageListByGroupId(m_CurSelectMiJiItemSlot.itemData.item.GetItemPro().GetMijiGroupId());
		}
		else
		{
			foreach (UIItemData item2 in m_CurSelectMiJiItemSlot.mItemGrid.DataProvider)
			{
				if (!(item2 is MiJiSpellItemData miJiSpellItemData2))
				{
					continue;
				}
				if (LearnViewNew.Instance.isShowNpc && (stealMiJiToggle.isOn || m_CurSelectMiJiItemSlot.itemData.item.GetItemPro().itemId == 34988))
				{
					MiJiPage miJiPage3 = new MiJiPage();
					miJiPage3.misvalue = miJiSpellItemData2.spellId;
					if (m_CurSelectMiJiItemSlot.itemData.item.GetItemPro().itemId == 34988)
					{
						miJiPage3.type = 3;
					}
					else
					{
						miJiPage3.type = 5;
					}
					miJiSpellItemData2.curMiJiPage = miJiPage3;
				}
				list.Add(miJiSpellItemData2.curMiJiPage);
			}
			if (LearnViewNew.Instance.isShowNpc && (stealMiJiToggle.isOn || m_CurSelectMiJiItemSlot.itemData.item.GetItemPro().itemId == 34988))
			{
				isFromNpc = true;
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].misvalue == m_CurSelectMiJiItemSlot.itemData.spellId)
			{
				miJiPage = list[i];
				break;
			}
		}
		m_MobileBook.ShowBook(miJiPage, isFromNpc);
	}
}
