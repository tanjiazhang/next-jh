using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class JingJiePartView : SelectablePanelHolder
{
	public RectTransform m_Mask;

	public RectTransform m_RealMask;

	public RectTransform m_LeftPanel;

	public RectTransform m_LinesRect;

	public RectTransform m_LinePrefab;

	public RectTransform m_NodesRect;

	public RectTransform m_NodePrefab;

	public TextMeshProUGUI m_XiuWeiText;

	public TextMeshProUGUI m_GanWuText;

	public RectTransform m_RightPanel;

	public Button m_JiHuoBtn;

	public RectTransform m_TiaoJianBuZhu;

	public RectTransform finishedImg;

	public RectTransform notMeetConditionsImg;

	public Image m_NodeIcon;

	public Image m_NodeNameIcon;

	public TextMeshProUGUI m_ChengSuText;

	public TextMeshProUGUI m_DesText;

	public RectTransform m_GuLingRect;

	public RectTransform m_GuLingTiaoJianGroup;

	public RectTransform m_GuLingTiaoJianPrefab;

	public RectTransform m_GuLingCiTiaoPrefab;

	public RectTransform m_YongLingRect;

	public RectTransform m_YongLingTiaoJianGroup;

	public RectTransform m_YongLingTiaoJianPrefab;

	public RectTransform m_YongLingCiTiaoPrefab;

	public RectTransform m_FenGeXian;

	public TextMeshProUGUI m_XiaoHaoXiuWeiText;

	public List<Sprite> m_LeftNodeIconSprites;

	public List<Sprite> m_RightNodeIconSprites;

	public List<Sprite> m_NodeNameIconSprites;

	public List<Sprite> m_TiaoJianIconSprites;

	public Sprite m_LineActive;

	public Sprite m_LineUnActive;

	public Sprite m_AcButtonSprite;

	public Sprite m_UnAcButtonSprite;

	public RectTransform m_JiHuoProgressPanel;

	public RectTransform m_JiHuoProgress;

	public RectTransform m_JiHuoFail;

	public RectTransform m_JiHuoSuccess;

	public Material m_DissoveMat;

	public ScrollRect m_LeftPanelScrollView;

	public RectTransform m_RightRenImage;

	private List<JingJiePartNode> m_CreatedJingJiePartNodes = new List<JingJiePartNode>();

	private List<JingJiePartNode> m_JingJiePartNodePool = new List<JingJiePartNode>();

	private List<RectTransform> m_CreatedLines = new List<RectTransform>();

	private List<RectTransform> m_CreatedLinesPool = new List<RectTransform>();

	private Dictionary<RectTransform, List<RectTransform>> m_CreatedTiaoJianItems = new Dictionary<RectTransform, List<RectTransform>>();

	private Dictionary<RectTransform, List<RectTransform>> m_TiaoJianItemPool = new Dictionary<RectTransform, List<RectTransform>>();

	private Dictionary<RectTransform, List<RectTransform>> m_CreatedCiTiaoItems = new Dictionary<RectTransform, List<RectTransform>>();

	private Dictionary<RectTransform, List<RectTransform>> m_CiTiaoItemPool = new Dictionary<RectTransform, List<RectTransform>>();

	private Vector2 m_GuLingPanelOriginPos;

	private Vector2 m_YongLingPanelOriginPos;

	private Vector2 m_GulingYongLingCenterPos;

	private Vector2 m_CiTiaoOriginSize;

	private Sequence m_Sequence;

	[HideInInspector]
	public JingJiePartNode m_Selected;

	private Vector2 m_OriginRightRenImagePos;

	public Button btn_tip;

	public GameObject go_tip;

	public RectTransform guDingLockPanel;

	public RectTransform guDingUnlockPanel;

	public RectTransform yinCangLockPanel;

	public RectTransform yinCangUnlockPanel;

	public RectTransform guDingConditionGroup;

	public JingJiePartTiaoJianItem guDingUnlockItem;

	public RectTransform guDingNotMeetConditions;

	public TextMeshProUGUI guDingCostGanWu;

	public Button guDingSelectXinFaBtn;

	public TextMeshProUGUI guDingAddXinFaText;

	public Image guDingCurrentAddXinFaIcon;

	public Button guDingXiuXingBtn;

	public Button guDingXiLianBtn;

	public TextMeshProUGUI guDingXiLianBtnText;

	public RectTransform guDingCiTiaoGroup;

	public RectTransform guDingCiTiaoItem;

	public Button guDingUnlockXiLianBtn;

	public Image guDingBuffIcon;

	public TextMeshProUGUI guDingBuffInfo;

	public RectTransform yinCangConditionGroup;

	public JingJiePartTiaoJianItem yinCangUnlockItem;

	public RectTransform yinCangNotMeetConditions;

	public Button yinCangTuPoBtn;

	public RectTransform yinCangShuXingGroup;

	public RectTransform yinCangShuXingItem;

	public RectTransform selectXinFaPanel;

	public Button hideSelectXinFaPanelBtn;

	public RectTransform xinFaContent;

	public RectTransform xinFaBuffGroup;

	public Button xinFaPanelXiLianBtn;

	public TextMeshProUGUI xiLianCostGanWu;

	public Button xinFaConfirmBtn;

	public float step = 250f;

	private SpellPrototype m_SelectedXinFa;

	private RectTransform m_SelectedXinFaItem;

	private Color guDingXiLianBtnTextHoverColor;

	private Color guDingXiLianBtnTextDefaultColor;

	private Color xinFaTextDefaultColor;

	private Color xinFaTextSelectedColor;

	private NpcEntity m_NpcEntity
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

	private new void OnEnable()
	{
		base.OnEnable();
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.JingJie);
		selectXinFaPanel.gameObject.SetActive(value: false);
		Canvas component = selectXinFaPanel.GetComponent<Canvas>();
		if (component != null)
		{
			component.sortingOrder = LearnViewNew.Instance.CanvasSorting + 2;
		}
	}

	private new void OnDisable()
	{
		base.OnDisable();
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.JingJie);
		selectXinFaPanel.gameObject.SetActive(value: false);
	}

	private new void Awake()
	{
		base.Awake();
		m_RealMask.SetActivate(active: false);
		m_NodePrefab.SetActivate(active: false);
		m_LinePrefab.SetActivate(active: false);
		m_GuLingTiaoJianPrefab.SetActivate(active: false);
		m_GuLingCiTiaoPrefab.SetActivate(active: false);
		m_YongLingTiaoJianPrefab.SetActivate(active: false);
		m_YongLingCiTiaoPrefab.SetActivate(active: false);
		m_RightPanel.SetActivate(active: false);
		m_JiHuoBtn.onClick.RemoveAllListeners();
		m_JiHuoBtn.onClick.AddListener(delegate
		{
			OnJiHuoClick();
		});
		m_GuLingPanelOriginPos = m_GuLingRect.anchoredPosition;
		m_YongLingPanelOriginPos = m_YongLingRect.anchoredPosition;
		m_GulingYongLingCenterPos = (m_GuLingPanelOriginPos + m_YongLingPanelOriginPos) / 2f;
		m_CiTiaoOriginSize = m_GuLingCiTiaoPrefab.sizeDelta;
		m_OriginRightRenImagePos = m_RightRenImage.anchoredPosition;
		go_tip.SetActivate(active: false);
		btn_tip.onClick.AddListener(delegate
		{
			go_tip.SetActivate(!go_tip.activeInHierarchy);
		});
		guDingXiuXingBtn.onClick.AddListener(delegate
		{
			OnClickXiuXing();
		});
		guDingSelectXinFaBtn.onClick.AddListener(delegate
		{
			OpenXinFa();
		});
		hideSelectXinFaPanelBtn.onClick.AddListener(delegate
		{
			HideXinFa();
		});
		xinFaConfirmBtn.onClick.AddListener(delegate
		{
			HideXinFa();
		});
		guDingXiLianBtn.onClick.AddListener(delegate
		{
			OpenXinFa();
		});
		guDingUnlockXiLianBtn?.onClick.AddListener(delegate
		{
			OpenXinFa();
		});
		if (!AppGame.Instance.m_MobileTest)
		{
			PointerInOutComponnet orAddComponent = guDingXiLianBtn.GetOrAddComponent<PointerInOutComponnet>();
			ColorUtility.TryParseHtmlString("#aeaeae", out guDingXiLianBtnTextDefaultColor);
			ColorUtility.TryParseHtmlString("#f1bc76", out guDingXiLianBtnTextHoverColor);
			orAddComponent.On_MouseIn = (Action<PointerEventData>)Delegate.Combine(orAddComponent.On_MouseIn, (Action<PointerEventData>)delegate
			{
				guDingXiLianBtnText.color = guDingXiLianBtnTextHoverColor;
			});
			orAddComponent.On_MouseOut = (Action<PointerEventData>)Delegate.Combine(orAddComponent.On_MouseOut, (Action<PointerEventData>)delegate
			{
				guDingXiLianBtnText.color = guDingXiLianBtnTextDefaultColor;
			});
		}
		xinFaPanelXiLianBtn.onClick.AddListener(delegate
		{
			XiLian(costXiuWei: true);
		});
		yinCangTuPoBtn.onClick.AddListener(delegate
		{
			OnClickTuPo();
		});
		ColorUtility.TryParseHtmlString("#9a9a9a", out xinFaTextDefaultColor);
		ColorUtility.TryParseHtmlString("#141313", out xinFaTextSelectedColor);
	}

	private void LateUpdate()
	{
		m_RightRenImage.anchoredPosition = m_OriginRightRenImagePos - Vector2.up * Mathf.Lerp(0f, step, m_LeftPanelScrollView.verticalNormalizedPosition);
	}

	public void OnOpen()
	{
		m_JiHuoProgressPanel.SetActivate(active: false);
		m_JiHuoProgress.SetActivate(active: false);
		m_JiHuoFail.SetActivate(active: false);
		m_JiHuoSuccess.SetActivate(active: false);
		m_RealMask.SetActivate(active: false);
		go_tip.SetActivate(active: false);
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.JingJie);
		AudioController.PlayBtn("system_jingmaikai");
		base.gameObject.SetActivate(active: true);
		m_Selected = null;
		Refresh();
		m_LeftPanelScrollView.verticalNormalizedPosition = 0f;
		CheckSelectablePanel();
	}

	public void OnClose()
	{
		base.gameObject.SetActivate(active: false);
		UnityEngine.Object.Destroy(base.gameObject);
	}

	public void Refresh()
	{
		go_tip.SetActivate(active: false);
		NpcEntity playerEntity = PlayerController.Instance.m_PlayerEntity;
		m_XiuWeiText.SetLocalText(LocalString.xiuwei2 + playerEntity.m_AttriManager.GetAttriResult(AttriType.XiuWei));
		m_GanWuText.SetLocalText(LocalString.ganwu + playerEntity.m_AttriManager.GetAttriResult(AttriType.GanWu));
		m_JingJiePartNodePool.AddRange(m_CreatedJingJiePartNodes);
		m_CreatedJingJiePartNodes.Clear();
		m_CreatedLinesPool.AddRange(m_CreatedLines);
		m_CreatedLines.Clear();
		foreach (JingJieNodeInfo value in JingJie_graph.allNodeInfoList.Values)
		{
			value.nodeId = m_NpcEntity.m_JingJieGraphMgr.GetNodeId(value.nodeGroupId);
			value.isActive = m_NpcEntity.m_JingJieGraphMgr.IsNodeActive(value.nodeId);
			JingJiePartNode jingJiePartNode = null;
			if (m_JingJiePartNodePool.Count > 0)
			{
				jingJiePartNode = m_JingJiePartNodePool.FirstOrDefault();
				m_JingJiePartNodePool.Remove(jingJiePartNode);
			}
			if (jingJiePartNode == null)
			{
				jingJiePartNode = UnityEngine.Object.Instantiate(m_NodePrefab, m_NodesRect).GetComponent<JingJiePartNode>();
			}
			jingJiePartNode.SetActivate(active: true);
			jingJiePartNode.SetData(value);
			m_CreatedJingJiePartNodes.Add(jingJiePartNode);
			if (!AppGame.Instance.m_MobileTest)
			{
				continue;
			}
			foreach (JingJieNodeInfo child in value.childList)
			{
				Image component = CreateLine(value.pos, child.pos).GetComponent<Image>();
				child.nodeId = WorldManager.Instance.m_PlayerEntity.m_JingJieGraphMgr.GetNodeId(child.nodeGroupId);
				child.isActive = WorldManager.Instance.m_PlayerEntity.m_JingJieGraphMgr.IsNodeActive(child.nodeId);
				component.sprite = (child.isActive ? m_LineActive : m_LineUnActive);
			}
		}
		foreach (RectTransform item in m_CreatedLinesPool)
		{
			item.SetActivate(active: false);
		}
		foreach (JingJiePartNode item2 in m_JingJiePartNodePool)
		{
			item2.SetActivate(active: false);
		}
		if (m_Selected == null)
		{
			foreach (JingJiePartNode createdJingJiePartNode in m_CreatedJingJiePartNodes)
			{
				if (createdJingJiePartNode.m_JingJieNodeInfo.isActive)
				{
					m_Selected = createdJingJiePartNode;
				}
			}
			if (m_Selected == null)
			{
				m_Selected = m_CreatedJingJiePartNodes.FirstOrDefault();
			}
			if (m_Selected != null)
			{
				SelectablePanel componentInParent = m_Selected.GetComponentInParent<SelectablePanel>();
				if (componentInParent != null)
				{
					componentInParent.CurrentSelection(null);
					componentInParent.FirstSelectable = m_Selected.GetComponent<Selectable>();
					componentInParent.OnFocus();
				}
				Select(m_Selected);
			}
		}
		else
		{
			NewRefreshSelected();
		}
	}

	public void Select(JingJiePartNode jingJiePartNode)
	{
		JingJiePartNode selected = m_Selected;
		m_Selected = jingJiePartNode;
		if (selected != null)
		{
			selected.UnSelect();
		}
		m_Selected.OnSelect();
		NewRefreshSelected();
	}

	public void NewRefreshSelected()
	{
		if (m_Selected == null)
		{
			m_RightPanel.SetActivate(active: false);
			return;
		}
		foreach (KeyValuePair<RectTransform, List<RectTransform>> createdTiaoJianItem in m_CreatedTiaoJianItems)
		{
			if (m_TiaoJianItemPool.ContainsKey(createdTiaoJianItem.Key))
			{
				m_TiaoJianItemPool[createdTiaoJianItem.Key].AddRange(createdTiaoJianItem.Value);
			}
			createdTiaoJianItem.Value.Clear();
		}
		foreach (KeyValuePair<RectTransform, List<RectTransform>> createdCiTiaoItem in m_CreatedCiTiaoItems)
		{
			if (m_CiTiaoItemPool.ContainsKey(createdCiTiaoItem.Key))
			{
				m_CiTiaoItemPool[createdCiTiaoItem.Key].AddRange(createdCiTiaoItem.Value);
			}
			createdCiTiaoItem.Value.Clear();
		}
		guDingLockPanel.gameObject.SetActive(value: false);
		guDingUnlockPanel.gameObject.SetActive(value: false);
		yinCangLockPanel.gameObject.SetActive(value: false);
		yinCangUnlockPanel.gameObject.SetActive(value: false);
		guDingXiuXingBtn.SetActivate(active: false);
		guDingXiLianBtn.SetActivate(active: false);
		yinCangTuPoBtn.SetActivate(active: false);
		if (m_Sequence != null && m_Sequence.IsPlaying())
		{
			m_Sequence.Kill();
			m_Sequence = null;
		}
		m_RightPanel.SetActivate(active: true);
		JingJieNodeInfo jingJieNodeInfo = m_Selected.m_JingJieNodeInfo;
		jingJieNodeInfo.isActive = m_NpcEntity.m_JingJieGraphMgr.IsNodeActive(jingJieNodeInfo.nodeId);
		JingJie_node infoById = JingJie_node.GetInfoById(jingJieNodeInfo.nodeId);
		int num = jingJieNodeInfo.nodeGroupId % 100;
		if (num < m_RightNodeIconSprites.Count)
		{
			m_NodeIcon.sprite = m_RightNodeIconSprites[num];
		}
		if (num < m_NodeNameIconSprites.Count)
		{
			m_NodeNameIcon.sprite = m_NodeNameIconSprites[num];
		}
		m_DesText.SetLocalText(Stringlang.GetStr(infoById.descId));
		m_ChengSuText.SetLocalText(string.Format(LocalString.jingjielv, Tools.NumberToChinese(num + 1)));
		m_SelectedXinFa = null;
		m_SelectedXinFaItem = null;
		if (!jingJieNodeInfo.isActive)
		{
			guDingLockPanel.gameObject.SetActive(value: true);
			GuLingCondition(infoById, guDingConditionGroup, guDingUnlockItem.transform as RectTransform);
			RefreshGuDing();
		}
		else
		{
			guDingUnlockPanel.gameObject.SetActive(value: true);
			guDingXiLianBtn.SetActivate(active: true);
			foreach (NodeAttriItemData item in m_NpcEntity.m_JingJieGraphMgr.GetAttri(jingJieNodeInfo.nodeId))
			{
				TextMeshProUGUI[] componentsInChildren = CreateCiTiaoItem(guDingCiTiaoGroup, guDingCiTiaoItem).GetComponentsInChildren<TextMeshProUGUI>();
				componentsInChildren[0].SetLocalText(LocalStringArray.m_AttrName[(int)item.attriType]);
				componentsInChildren[1].SetLocalText("+" + item.value);
			}
			if (m_NpcEntity.m_JingJieGraphMgr.TryGetNodeBuff(jingJieNodeInfo.nodeId, out var nodeBuffInfo))
			{
				guDingBuffIcon.gameObject.SetActive(value: true);
				SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(nodeBuffInfo.spellPrototypeId);
				if (spellProtype != null)
				{
					guDingBuffIcon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, spellProtype.icon);
				}
				else if (Debuger.EnableLog)
				{
					Debuger.LogError($"SpellPrototype not found!  id: {nodeBuffInfo.spellPrototypeId}");
				}
				SpellEffect infoById2 = SpellEffect.GetInfoById(nodeBuffInfo.spellEffectId);
				if (infoById2 != null)
				{
					guDingBuffInfo.SetLocalText(string.Format(Tools.GetQualityColorStr(infoById2.quality), Stringlang.GetStr(infoById2.buffname) + "：") + Stringlang.GetStr(infoById2.buffdescription));
				}
				else if (Debuger.EnableLog)
				{
					Debuger.LogError($"SpellEffect not found!  id: {nodeBuffInfo.spellEffectId}");
				}
			}
			else
			{
				guDingBuffIcon.gameObject.SetActive(value: false);
				guDingBuffInfo.SetLocalText(LocalString.addxinfaxilian);
			}
			if (!m_NpcEntity.m_JingJieGraphMgr.IsNodeYongLingActive(infoById.id))
			{
				yinCangUnlockPanel.gameObject.SetActive(value: false);
				yinCangLockPanel.gameObject.SetActive(value: true);
				YongLingCondition(infoById, yinCangConditionGroup, yinCangUnlockItem.transform as RectTransform);
				if (!m_NpcEntity.m_JingJieGraphMgr.IsYongLingCanActive(infoById))
				{
					yinCangNotMeetConditions.gameObject.SetActive(!AppGame.Instance.m_MobileTest);
					yinCangTuPoBtn.gameObject.SetActive(value: false);
				}
				else
				{
					yinCangNotMeetConditions.gameObject.SetActive(value: false);
					yinCangTuPoBtn.gameObject.SetActive(value: true);
				}
			}
			else
			{
				yinCangUnlockPanel.gameObject.SetActive(value: true);
				yinCangLockPanel.gameObject.SetActive(value: false);
				foreach (WordEntryItem item2 in m_NpcEntity.m_JingJieGraphMgr.GetWordEntry(jingJieNodeInfo.nodeId))
				{
					RectTransform rectTransform = CreateCiTiaoItem(yinCangShuXingGroup, yinCangShuXingItem);
					if (AppGame.Instance.m_MobileTest)
					{
						TextMeshProUGUI text = rectTransform.FindChildCustom<TextMeshProUGUI>("name");
						TextMeshProUGUI text2 = rectTransform.FindChildCustom<TextMeshProUGUI>("desc");
						text.SetLocalText(Tools.GetQualityDes(item2.Quality_NOS(), item2.Name_NOS()));
						text2.SetLocalText(item2.Description_NOS());
					}
					else
					{
						rectTransform.GetComponentInChildren<TextMeshProUGUI>().SetLocalText(Tools.GetQualityDes(item2.Quality_NOS(), item2.Name_NOS()) + "    " + item2.Description_NOS());
					}
				}
				LayoutRebuilder.ForceRebuildLayoutImmediate(yinCangShuXingGroup);
			}
		}
		foreach (List<RectTransform> value in m_TiaoJianItemPool.Values)
		{
			foreach (RectTransform item3 in value)
			{
				item3.SetActivate(active: false);
			}
		}
		foreach (List<RectTransform> value2 in m_CiTiaoItemPool.Values)
		{
			foreach (RectTransform item4 in value2)
			{
				item4.SetActivate(active: false);
			}
		}
	}

	public void RefreshSelected()
	{
		if (m_Selected == null)
		{
			m_RightPanel.SetActivate(active: false);
			return;
		}
		foreach (KeyValuePair<RectTransform, List<RectTransform>> createdTiaoJianItem in m_CreatedTiaoJianItems)
		{
			if (m_TiaoJianItemPool.ContainsKey(createdTiaoJianItem.Key))
			{
				m_TiaoJianItemPool[createdTiaoJianItem.Key].AddRange(createdTiaoJianItem.Value);
			}
			createdTiaoJianItem.Value.Clear();
		}
		foreach (KeyValuePair<RectTransform, List<RectTransform>> createdCiTiaoItem in m_CreatedCiTiaoItems)
		{
			if (m_CiTiaoItemPool.ContainsKey(createdCiTiaoItem.Key))
			{
				m_CiTiaoItemPool[createdCiTiaoItem.Key].AddRange(createdCiTiaoItem.Value);
			}
			createdCiTiaoItem.Value.Clear();
		}
		m_GuLingTiaoJianGroup.GetComponent<ContentSizeFitter>().enabled = true;
		m_GuLingTiaoJianGroup.GetComponent<VerticalLayoutGroup>().enabled = true;
		m_YongLingTiaoJianGroup.GetComponent<ContentSizeFitter>().enabled = true;
		m_YongLingTiaoJianGroup.GetComponent<VerticalLayoutGroup>().enabled = true;
		if (m_Sequence != null && m_Sequence.IsPlaying())
		{
			m_Sequence.Kill();
			m_Sequence = null;
		}
		m_RightPanel.SetActivate(active: true);
		JingJieNodeInfo jingJieNodeInfo = m_Selected.m_JingJieNodeInfo;
		JingJie_node infoById = JingJie_node.GetInfoById(jingJieNodeInfo.nodeId);
		int num = jingJieNodeInfo.nodeGroupId % 100;
		if (num < m_RightNodeIconSprites.Count)
		{
			m_NodeIcon.sprite = m_RightNodeIconSprites[num];
		}
		if (num < m_NodeNameIconSprites.Count)
		{
			m_NodeNameIcon.sprite = m_NodeNameIconSprites[num];
		}
		jingJieNodeInfo.isActive = m_NpcEntity.m_JingJieGraphMgr.IsNodeActive(jingJieNodeInfo.nodeId);
		m_DesText.SetLocalText(Stringlang.GetStr(infoById.descId));
		m_ChengSuText.SetLocalText(string.Format(LocalString.jingjielv, Tools.NumberToChinese(num + 1)));
		m_JiHuoBtn.gameObject.SetActive(value: false);
		m_XiaoHaoXiuWeiText.gameObject.SetActive(value: false);
		m_TiaoJianBuZhu.gameObject.SetActive(value: false);
		finishedImg.gameObject.SetActive(value: false);
		notMeetConditionsImg.gameObject.SetActive(value: false);
		if (jingJieNodeInfo.isActive)
		{
			m_JiHuoBtn.SetActivate(active: false);
			m_TiaoJianBuZhu.SetActivate(active: false);
			m_XiaoHaoXiuWeiText.SetLocalText("");
			foreach (NodeAttriItemData item2 in m_NpcEntity.m_JingJieGraphMgr.GetAttri(jingJieNodeInfo.nodeId))
			{
				RectTransform rectTransform = CreateCiTiaoItem(m_GuLingTiaoJianGroup, m_GuLingCiTiaoPrefab);
				TextMeshProUGUI[] componentsInChildren = rectTransform.GetComponentsInChildren<TextMeshProUGUI>();
				componentsInChildren[0].SetLocalText(LocalStringArray.m_AttrName[(int)item2.attriType]);
				componentsInChildren[1].SetLocalText("+" + item2.value);
				Vector2 sizeDelta = rectTransform.sizeDelta;
				sizeDelta.y = componentsInChildren[0].GetPreferredValues(componentsInChildren[0].text, 274f, 0f).y + 10f;
				rectTransform.sizeDelta = sizeDelta;
			}
			m_GuLingRect.anchoredPosition = m_GuLingPanelOriginPos;
			m_YongLingRect.anchoredPosition = m_YongLingPanelOriginPos;
			m_YongLingRect.SetActivate(active: true);
			m_YongLingRect.GetOrAddComponent<CanvasGroup>().alpha = 1f;
			if (m_NpcEntity.m_JingJieGraphMgr.IsNodeYongLingActive(jingJieNodeInfo.nodeId))
			{
				finishedImg.gameObject.SetActive(value: true);
				foreach (WordEntryItem item3 in m_NpcEntity.m_JingJieGraphMgr.GetWordEntry(jingJieNodeInfo.nodeId))
				{
					RectTransform rectTransform2 = CreateCiTiaoItem(m_YongLingTiaoJianGroup, m_YongLingCiTiaoPrefab);
					TextMeshProUGUI componentInChildren = rectTransform2.GetComponentInChildren<TextMeshProUGUI>();
					componentInChildren.SetLocalText(Tools.GetQualityDes(item3.Quality_NOS(), item3.Name_NOS()) + "    " + item3.Description_NOS());
					Vector2 sizeDelta2 = rectTransform2.sizeDelta;
					sizeDelta2.y = componentInChildren.GetPreferredValues(componentInChildren.text, 274f, 0f).y + 10f;
					rectTransform2.sizeDelta = sizeDelta2;
				}
			}
			else
			{
				YongLingCondition(infoById, m_YongLingTiaoJianGroup, m_YongLingTiaoJianPrefab);
				if (!m_NpcEntity.m_JingJieGraphMgr.IsYongLingCanActive(infoById))
				{
					notMeetConditionsImg.gameObject.SetActive(value: true);
				}
				else
				{
					m_JiHuoBtn.gameObject.SetActive(value: true);
					m_XiaoHaoXiuWeiText.gameObject.SetActive(value: true);
					m_JiHuoBtn.interactable = true;
					m_TiaoJianBuZhu.SetActivate(active: false);
					TextMeshProUGUI componentInChildren2 = m_JiHuoBtn.transform.GetComponentInChildren<TextMeshProUGUI>();
					Color color = componentInChildren2.color;
					color.a = 1f;
					componentInChildren2.color = color;
				}
			}
		}
		else
		{
			bool num2 = m_NpcEntity.m_JingJieGraphMgr.UpGradeNode(jingJieNodeInfo.nodeGroupId, bCheck: true);
			m_XiaoHaoXiuWeiText.SetLocalText(LocalString.costxiuwei + m_NpcEntity.m_JingJieGraphMgr.GetNeedXiuWei(infoById.id));
			m_GuLingRect.SetActivate(active: true);
			m_GuLingRect.anchoredPosition = m_GulingYongLingCenterPos;
			m_YongLingRect.SetActivate(active: true);
			m_YongLingRect.anchoredPosition = m_YongLingPanelOriginPos;
			m_YongLingRect.GetOrAddComponent<CanvasGroup>().alpha = 1f;
			GuLingCondition(infoById, m_GuLingTiaoJianGroup, m_GuLingTiaoJianPrefab);
			YongLingCondition(infoById, m_YongLingTiaoJianGroup, m_YongLingTiaoJianPrefab);
			if (num2)
			{
				m_JiHuoBtn.gameObject.SetActive(value: true);
				m_XiaoHaoXiuWeiText.gameObject.SetActive(value: true);
				m_JiHuoBtn.interactable = true;
				m_TiaoJianBuZhu.SetActivate(active: false);
				TextMeshProUGUI componentInChildren3 = m_JiHuoBtn.transform.GetComponentInChildren<TextMeshProUGUI>();
				Color color2 = componentInChildren3.color;
				color2.a = 1f;
				componentInChildren3.color = color2;
				List<string> showedOnceAnim = WorldManager.Instance.m_PlayerEntity.m_ShowedOnceAnim;
				string item = $"Anim_YongLingPanelShow_{jingJieNodeInfo.nodeId}";
				if (!showedOnceAnim.Contains(item))
				{
					Anim_YongLingPanelShow(jingJieNodeInfo.nodeId);
					showedOnceAnim.Add(item);
				}
				else
				{
					m_GuLingRect.anchoredPosition = m_GuLingPanelOriginPos;
				}
			}
			else
			{
				notMeetConditionsImg.gameObject.SetActive(value: true);
				m_YongLingRect.SetActivate(active: false);
			}
		}
		foreach (List<RectTransform> value in m_TiaoJianItemPool.Values)
		{
			foreach (RectTransform item4 in value)
			{
				item4.SetActivate(active: false);
			}
		}
		foreach (List<RectTransform> value2 in m_CiTiaoItemPool.Values)
		{
			foreach (RectTransform item5 in value2)
			{
				item5.SetActivate(active: false);
			}
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_GuLingTiaoJianGroup);
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_YongLingTiaoJianGroup);
		m_GuLingTiaoJianGroup.GetComponent<ContentSizeFitter>().enabled = false;
		m_GuLingTiaoJianGroup.GetComponent<VerticalLayoutGroup>().enabled = false;
		m_YongLingTiaoJianGroup.GetComponent<ContentSizeFitter>().enabled = false;
		m_YongLingTiaoJianGroup.GetComponent<VerticalLayoutGroup>().enabled = false;
	}

	private void YongLingCondition(JingJie_node jingJieNodeProp, RectTransform conditionParent, RectTransform conditionItem)
	{
		if (jingJieNodeProp.cond1Jingmai > 0)
		{
			JingJiePartTiaoJianItem jingJiePartTiaoJianItem = CreateTiaoJianItem(conditionParent, conditionItem);
			int count = m_NpcEntity.m_JingMaiGraphMgr.m_totalActiveJingMaiList.Count;
			bool flag = count >= jingJieNodeProp.cond1Jingmai;
			if (AppGame.Instance.m_MobileTest)
			{
				string title = "<color=#868686>" + LocalString.jingmai + "</color>";
				title = GetTitle(title, flag, count, jingJieNodeProp.cond1Jingmai);
				jingJiePartTiaoJianItem.SetData(JingJiePartTiaoJianItemType.JingMai, flag, title, "");
			}
			else
			{
				string title2 = string.Format(LocalString.jingmai2, jingJieNodeProp.cond1Jingmai);
				string activeDes = (flag ? LocalString.yitong : LocalString.weitong);
				jingJiePartTiaoJianItem.SetData(JingJiePartTiaoJianItemType.JingMai, flag, title2, activeDes);
			}
		}
		if (jingJieNodeProp.cond1WuZang > 0)
		{
			JingJiePartTiaoJianItem jingJiePartTiaoJianItem2 = CreateTiaoJianItem(conditionParent, conditionItem);
			int count2 = m_NpcEntity.m_JingMaiGraphMgr.m_totalActiveWuZangList.Count;
			bool flag2 = count2 >= jingJieNodeProp.cond1WuZang;
			if (AppGame.Instance.m_MobileTest)
			{
				string wuzang = LocalString.wuzang;
				wuzang = GetTitle(wuzang, flag2, count2, jingJieNodeProp.cond1Jingmai);
				jingJiePartTiaoJianItem2.SetData(JingJiePartTiaoJianItemType.WuZhang, flag2, wuzang, "");
			}
			else
			{
				string title3 = string.Format(LocalString.wuzangnum, jingJieNodeProp.cond1WuZang);
				string activeDes2 = (flag2 ? LocalString.yiactive : LocalString.weiactive);
				jingJiePartTiaoJianItem2.SetData(JingJiePartTiaoJianItemType.WuZhang, flag2, title3, activeDes2);
			}
		}
		if (Tools.IsStrAvailable(jingJieNodeProp.cond1NeedAttri))
		{
			string[] array = jingJieNodeProp.cond1NeedAttri.Split("&");
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split('|');
				if (array2.Length != 2)
				{
					continue;
				}
				AttriType attriType = (AttriType)int.Parse(array2[0]);
				int num = int.Parse(array2[1]);
				JingJiePartTiaoJianItem jingJiePartTiaoJianItem3 = CreateTiaoJianItem(conditionParent, conditionItem);
				int attriResult = m_NpcEntity.m_AttriManager.GetAttriResult(attriType);
				bool flag3 = attriResult >= num;
				if (AppGame.Instance.m_MobileTest)
				{
					string title4 = "<color=#868686>" + LocalStringArray.m_AttrName[(int)attriType] + "</color>";
					title4 = GetTitle(title4, flag3, attriResult, num);
					jingJiePartTiaoJianItem3.SetData(JingJiePartTiaoJianItemType.ShuXing, flag3, title4, "");
					continue;
				}
				string title5 = LocalStringArray.m_AttrName[(int)attriType] + "：" + num;
				string activeDes3 = "<color=#a1a1a1>" + LocalString.current + attriResult + "</color>";
				if (flag3)
				{
					activeDes3 = "<color=#a1a1a1>" + LocalString.current + "</color><color=#79be6e>" + attriResult + "</color>";
				}
				jingJiePartTiaoJianItem3.SetData(JingJiePartTiaoJianItemType.ShuXing, flag3, title5, activeDes3);
			}
		}
		if (jingJieNodeProp.cond1Miji > 0)
		{
			JingJiePartTiaoJianItem jingJiePartTiaoJianItem4 = CreateTiaoJianItem(conditionParent, conditionItem);
			bool flag4 = m_NpcEntity.m_MiJiMgr.HaveMiJi(jingJieNodeProp.cond1Miji);
			if (AppGame.Instance.m_MobileTest)
			{
				string text = "<color#868686>" + LocalString.title_miji + "</color> <color=#f0f0f0>" + ItemPrototype.GetNameStr(jingJieNodeProp.cond1Miji) + "</color>";
				text += (flag4 ? ("<color=#79be6e>" + LocalString.learnt2 + "</color>") : ("<color=#d65b5b>(" + LocalString.notlearnt2 + ")</color>"));
				jingJiePartTiaoJianItem4.SetData(JingJiePartTiaoJianItemType.MiJi, flag4, text, "");
			}
			else
			{
				string title6 = LocalString.miji2 + ItemPrototype.GetNameStr(jingJieNodeProp.cond1Miji);
				string activeDes4 = (flag4 ? ("<color=#79be6e" + LocalString.learnt2 + "</color>") : ("<color=#a1a1a1>(" + LocalString.notlearnt2 + ")</color>"));
				jingJiePartTiaoJianItem4.SetData(JingJiePartTiaoJianItemType.MiJi, flag4, title6, activeDes4);
			}
		}
		foreach (KeyValuePair<int, int> item in jingJieNodeProp.needYLItemDic)
		{
			JingJiePartTiaoJianItem jingJiePartTiaoJianItem5 = CreateTiaoJianItem(conditionParent, conditionItem);
			int itemCount = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(item.Key);
			bool flag5 = itemCount >= item.Value;
			if (AppGame.Instance.m_MobileTest)
			{
				string title7 = "<color=#868686>" + LocalString.title_danyao + "</color> <color=#f0f0f0>" + ItemPrototype.GetNameStr(item.Key) + "</color>";
				title7 = GetTitle(title7, flag5, itemCount, item.Value);
				jingJiePartTiaoJianItem5.SetData(JingJiePartTiaoJianItemType.DanYao, flag5, title7, "");
				continue;
			}
			string title8 = LocalString.danyao2 + ItemPrototype.GetNameStr(item.Key) + "x" + item.Value;
			string activeDes5 = "<color=#a1a1a1>" + LocalString.own + itemCount + "</color>";
			if (flag5)
			{
				activeDes5 = "<color=#a1a1a1>" + LocalString.own + "</color><color=#79be6e>" + itemCount + "</color>";
			}
			jingJiePartTiaoJianItem5.SetData(JingJiePartTiaoJianItemType.DanYao, flag5, title8, activeDes5);
		}
	}

	public string GetTitle(string title, bool manZu, int haveCount, int attriValue)
	{
		if (manZu)
		{
			return title + $" <color=#79be6e>{haveCount}</color><color=#f0f0f0>/{attriValue}</color>";
		}
		return title + $" <color=#d65b5b>{haveCount}</color><color=#f0f0f0>/{attriValue}</color>";
	}

	private void GuLingCondition(JingJie_node jingJieNodeProp, RectTransform conditionParent, RectTransform conditionItem)
	{
		if (jingJieNodeProp.condJingmai > 0)
		{
			JingJiePartTiaoJianItem jingJiePartTiaoJianItem = CreateTiaoJianItem(conditionParent, conditionItem);
			int count = m_NpcEntity.m_JingMaiGraphMgr.m_totalActiveJingMaiList.Count;
			bool flag = count >= jingJieNodeProp.condJingmai;
			if (AppGame.Instance.m_MobileTest)
			{
				string title = "<color=#868686>" + LocalString.jingmai + "</color>";
				title = GetTitle(title, flag, count, jingJieNodeProp.condJingmai);
				jingJiePartTiaoJianItem.SetData(JingJiePartTiaoJianItemType.JingMai, flag, title, "");
			}
			else
			{
				string title2 = string.Format(LocalString.jingmai2, jingJieNodeProp.condJingmai);
				string activeDes = (flag ? LocalString.yitong : LocalString.weitong);
				jingJiePartTiaoJianItem.SetData(JingJiePartTiaoJianItemType.JingMai, flag, title2, activeDes);
			}
		}
		if (jingJieNodeProp.condWuZang > 0)
		{
			JingJiePartTiaoJianItem jingJiePartTiaoJianItem2 = CreateTiaoJianItem(conditionParent, conditionItem);
			int count2 = m_NpcEntity.m_JingMaiGraphMgr.m_totalActiveWuZangList.Count;
			bool flag2 = count2 >= jingJieNodeProp.condWuZang;
			if (AppGame.Instance.m_MobileTest)
			{
				string wuzang = LocalString.wuzang;
				wuzang = GetTitle(wuzang, flag2, count2, jingJieNodeProp.condWuZang);
				jingJiePartTiaoJianItem2.SetData(JingJiePartTiaoJianItemType.WuZhang, flag2, wuzang, "");
			}
			else
			{
				string title3 = string.Format(LocalString.wuzangnum, jingJieNodeProp.condWuZang);
				string activeDes2 = (flag2 ? LocalString.yiactive : LocalString.weiactive);
				jingJiePartTiaoJianItem2.SetData(JingJiePartTiaoJianItemType.WuZhang, flag2, title3, activeDes2);
			}
		}
		if (Tools.IsStrAvailable(jingJieNodeProp.condNeedAttri))
		{
			string[] array = jingJieNodeProp.condNeedAttri.Split("&");
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split('|');
				if (array2.Length != 2)
				{
					continue;
				}
				AttriType attriType = (AttriType)int.Parse(array2[0]);
				int num = int.Parse(array2[1]);
				JingJiePartTiaoJianItem jingJiePartTiaoJianItem3 = CreateTiaoJianItem(conditionParent, conditionItem);
				int attriResult = m_NpcEntity.m_AttriManager.GetAttriResult(attriType);
				bool flag3 = attriResult >= num;
				if (AppGame.Instance.m_MobileTest)
				{
					string title4 = "<color=#868686>" + LocalStringArray.m_AttrName[(int)attriType] + "</color>";
					title4 = GetTitle(title4, flag3, attriResult, num);
					jingJiePartTiaoJianItem3.SetData(JingJiePartTiaoJianItemType.ShuXing, flag3, title4, "");
					continue;
				}
				string title5 = LocalStringArray.m_AttrName[(int)attriType] + "：" + num;
				string activeDes3 = "<color=#a1a1a1>" + LocalString.current + attriResult + "</color>";
				if (flag3)
				{
					activeDes3 = "<color=#a1a1a1>" + LocalString.current + "</color><color=#79be6e>" + attriResult + "</color>";
				}
				jingJiePartTiaoJianItem3.SetData(JingJiePartTiaoJianItemType.ShuXing, flag3, title5, activeDes3);
			}
		}
		if (jingJieNodeProp.condMiji > 0)
		{
			JingJiePartTiaoJianItem jingJiePartTiaoJianItem4 = CreateTiaoJianItem(conditionParent, conditionItem);
			bool flag4 = m_NpcEntity.m_MiJiMgr.HaveMiJi(jingJieNodeProp.condMiji);
			if (AppGame.Instance.m_MobileTest)
			{
				string text = "<color#868686>" + LocalString.title_miji + "</color> <color=#f0f0f0>" + ItemPrototype.GetNameStr(jingJieNodeProp.condMiji) + "</color>";
				text += (flag4 ? LocalString.yilearnt : LocalString.weilearnt);
				jingJiePartTiaoJianItem4.SetData(JingJiePartTiaoJianItemType.MiJi, flag4, text, "");
			}
			else
			{
				string title6 = LocalString.miji2 + ItemPrototype.GetNameStr(jingJieNodeProp.condMiji);
				string activeDes4 = (flag4 ? LocalString.yilearnt : LocalString.weilearnt);
				jingJiePartTiaoJianItem4.SetData(JingJiePartTiaoJianItemType.MiJi, flag4, title6, activeDes4);
			}
		}
		foreach (KeyValuePair<int, int> item in jingJieNodeProp.needItemDic)
		{
			JingJiePartTiaoJianItem jingJiePartTiaoJianItem5 = CreateTiaoJianItem(conditionParent, conditionItem);
			int itemCount = WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(item.Key);
			bool flag5 = itemCount >= item.Value;
			if (AppGame.Instance.m_MobileTest)
			{
				string title7 = "<color=#868686>" + LocalString.title_danyao + "</color> <color=#f0f0f0>" + ItemPrototype.GetNameStr(item.Key) + "</color>";
				title7 = GetTitle(title7, flag5, itemCount, item.Value);
				jingJiePartTiaoJianItem5.SetData(JingJiePartTiaoJianItemType.DanYao, flag5, title7, "");
				continue;
			}
			string title8 = LocalString.danyao2 + ItemPrototype.GetNameStr(item.Key) + "x" + item.Value;
			string activeDes5 = "<color=#a1a1a1>" + LocalString.own + itemCount + "</color>";
			if (flag5)
			{
				activeDes5 = "<color=#a1a1a1>" + LocalString.own + "</color><color=#79be6e>" + itemCount + "</color>";
			}
			jingJiePartTiaoJianItem5.SetData(JingJiePartTiaoJianItemType.DanYao, flag5, title8, activeDes5);
		}
	}

	private RectTransform CreateCiTiaoItem(RectTransform parent, RectTransform prefab)
	{
		if (!m_CreatedCiTiaoItems.ContainsKey(parent))
		{
			m_CreatedCiTiaoItems[parent] = new List<RectTransform>();
		}
		if (!m_CiTiaoItemPool.ContainsKey(parent))
		{
			m_CiTiaoItemPool[parent] = new List<RectTransform>();
		}
		RectTransform rectTransform = null;
		List<RectTransform> list = m_CiTiaoItemPool[parent];
		if (list.Count > 0)
		{
			RectTransform rectTransform2 = list.First();
			list.Remove(rectTransform2);
			rectTransform = rectTransform2;
		}
		if (rectTransform == null)
		{
			rectTransform = UnityEngine.Object.Instantiate(prefab, parent);
		}
		rectTransform.SetActivate(active: true);
		rectTransform.GetOrAddComponent<CanvasGroup>().alpha = 1f;
		m_CreatedCiTiaoItems[parent].Add(rectTransform);
		return rectTransform;
	}

	private JingJiePartTiaoJianItem CreateTiaoJianItem(RectTransform parent, RectTransform prefab)
	{
		if (!m_CreatedTiaoJianItems.ContainsKey(parent))
		{
			m_CreatedTiaoJianItems[parent] = new List<RectTransform>();
		}
		if (!m_TiaoJianItemPool.ContainsKey(parent))
		{
			m_TiaoJianItemPool[parent] = new List<RectTransform>();
		}
		JingJiePartTiaoJianItem jingJiePartTiaoJianItem = null;
		List<RectTransform> list = m_TiaoJianItemPool[parent];
		if (list.Count > 0)
		{
			RectTransform rectTransform = list.First();
			list.Remove(rectTransform);
			jingJiePartTiaoJianItem = rectTransform.GetComponent<JingJiePartTiaoJianItem>();
		}
		if (jingJiePartTiaoJianItem == null)
		{
			jingJiePartTiaoJianItem = UnityEngine.Object.Instantiate(prefab, parent).GetComponent<JingJiePartTiaoJianItem>();
		}
		jingJiePartTiaoJianItem.SetActivate(active: true);
		m_CreatedTiaoJianItems[parent].Add(jingJiePartTiaoJianItem.GetComponent<RectTransform>());
		return jingJiePartTiaoJianItem;
	}

	private void OnJiHuoClick()
	{
		if (m_Selected == null)
		{
			return;
		}
		AudioController.PlayBtn("system_jingmaijihuo");
		m_RealMask.SetActivate(active: true);
		(FormManager.Instance.FindStack("MainView") as MainView)?.Setting.SetDisableInput(dis: true);
		(MainUILayer.Instance.FindOrElsePushForm("LearnViewNew") as LearnViewNew).m_DisableEscClose = true;
		JingJieNodeInfo jingJieNodeInfo = m_Selected.m_JingJieNodeInfo;
		jingJieNodeInfo.isActive = m_NpcEntity.m_JingJieGraphMgr.IsNodeActive(jingJieNodeInfo.nodeId);
		JingJie_node infoById = JingJie_node.GetInfoById(jingJieNodeInfo.nodeId);
		bool isYongLingCanActive = m_NpcEntity.m_JingJieGraphMgr.IsYongLingCanActive(infoById);
		if (!isYongLingCanActive)
		{
			DoYongLingXiaoRong(m_YongLingRect, delegate
			{
				ShowJiHuoProgress(3f, isYongLingCanActive ? 0f : 0f, delegate
				{
					OnJiHuoAnimFinish(jingJieNodeInfo);
				});
			});
		}
		else
		{
			ShowJiHuoProgress(3f, isYongLingCanActive ? 0f : 0f, delegate
			{
				OnJiHuoAnimFinish(jingJieNodeInfo);
			});
		}
	}

	private void OnJiHuoAnimFinish(JingJieNodeInfo jingJieNodeInfo)
	{
		if (m_NpcEntity.m_JingJieGraphMgr.UpGradeNode(jingJieNodeInfo.nodeGroupId))
		{
			AudioController.PlayBtn("system_jingmaijhcg");
			CanvasGroup successCg = m_JiHuoSuccess.GetOrAddComponent<CanvasGroup>();
			m_JiHuoSuccess.SetActivate(active: true);
			m_JiHuoFail.SetActivate(active: false);
			successCg.alpha = 0f;
			m_JiHuoSuccess.localScale = Vector3.zero;
			m_Sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
			m_Sequence.Append(DOTween.To(() => 0f, delegate(float v)
			{
				successCg.alpha = v;
			}, 1f, 0.25f)).Join(DOTween.To(() => 0f, delegate(float v)
			{
				m_JiHuoSuccess.localScale = Vector3.one * v;
			}, 1f, 0.25f)).AppendInterval(2f)
				.AppendCallback(delegate
				{
					m_JiHuoProgressPanel.SetActivate(active: false);
					Refresh();
					Anim_ActiveJingJieNodeFinishAnim();
				});
			return;
		}
		AudioController.PlayBtn("system_jingmaijhsb");
		CanvasGroup failCg = m_JiHuoFail.GetOrAddComponent<CanvasGroup>();
		m_JiHuoSuccess.SetActivate(active: false);
		m_JiHuoFail.SetActivate(active: true);
		failCg.alpha = 0f;
		m_JiHuoFail.localScale = Vector3.zero;
		m_Sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		m_Sequence.Append(DOTween.To(() => 0f, delegate(float v)
		{
			failCg.alpha = v;
		}, 1f, 0.25f)).Join(DOTween.To(() => 0f, delegate(float v)
		{
			m_JiHuoFail.localScale = Vector3.one * v;
		}, 1f, 0.25f)).AppendInterval(2f)
			.AppendCallback(delegate
			{
				m_RealMask.SetActivate(active: false);
				(FormManager.Instance.FindStack("MainView") as MainView)?.Setting.SetDisableInput(dis: false);
				(MainUILayer.Instance.FindOrElsePushForm("LearnViewNew") as LearnViewNew).m_DisableEscClose = false;
				m_JiHuoProgressPanel.SetActivate(active: false);
				Refresh();
			});
	}

	private void ShowJiHuoProgress(float time, float waitTime, Action action)
	{
		m_JiHuoProgressPanel.SetActivate(active: true);
		m_JiHuoProgress.SetActivate(active: false);
		action?.Invoke();
	}

	public void Anim_YongLingPanelShow(int nodeId)
	{
		m_GuLingRect.SetActivate(active: true);
		m_YongLingRect.SetActivate(active: true);
		CanvasGroup ylcg = m_YongLingRect.GetOrAddComponent<CanvasGroup>();
		ylcg.alpha = 0f;
		m_Sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		m_Sequence.Append(DOTween.To(() => 0f, delegate(float v)
		{
			m_GuLingRect.anchoredPosition = Vector2.Lerp(m_GulingYongLingCenterPos, m_GuLingPanelOriginPos, v);
		}, 1f, 0.5f)).AppendInterval(0.25f).Append(DOTween.To(() => 0f, delegate(float v)
		{
			ylcg.alpha = v;
		}, 1f, 0.5f))
			.AppendCallback(delegate
			{
				m_Sequence = null;
			});
	}

	public void Anim_ActiveJingJieNodeFinishAnim()
	{
		if (m_Sequence != null && m_Sequence.IsPlaying())
		{
			m_Sequence.Kill();
			m_Sequence = null;
		}
		List<RectTransform> list = new List<RectTransform>();
		if (m_GuLingRect.gameObject.activeSelf)
		{
			for (int i = 0; i < m_GuLingTiaoJianGroup.childCount; i++)
			{
				list.Add(m_GuLingTiaoJianGroup.GetChild(i).GetComponent<RectTransform>());
			}
		}
		if (m_YongLingRect.gameObject.activeSelf)
		{
			for (int j = 0; j < m_YongLingTiaoJianGroup.childCount; j++)
			{
				list.Add(m_YongLingTiaoJianGroup.GetChild(j).GetComponent<RectTransform>());
			}
		}
		m_Sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		foreach (RectTransform childRect in list)
		{
			CanvasGroup canvasGroup = childRect.GetOrAddComponent<CanvasGroup>();
			canvasGroup.alpha = 0f;
			Vector2 originPos = childRect.anchoredPosition;
			Vector2 fromPos = childRect.anchoredPosition + Vector2.right * 270f / 2f;
			m_Sequence.Join(DOTween.To(() => 0f, delegate(float v)
			{
				childRect.anchoredPosition = Vector2.Lerp(fromPos, originPos, v);
			}, 1f, 0.15f));
			m_Sequence.Join(DOTween.To(() => 0f, delegate(float v)
			{
				canvasGroup.alpha = v;
			}, 1f, 0.15f));
			m_Sequence.AppendInterval(0.1f);
		}
		m_Sequence.AppendCallback(delegate
		{
			m_Sequence = null;
			m_RealMask.SetActivate(active: false);
			(FormManager.Instance.FindStack("MainView") as MainView)?.Setting.SetDisableInput(dis: false);
			(MainUILayer.Instance.FindOrElsePushForm("LearnViewNew") as LearnViewNew).m_DisableEscClose = false;
		});
		m_Sequence.PlayForward();
	}

	private void DoYongLingXiaoRong(Transform transform, Action action)
	{
		Sequence s = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		foreach (Graphic graphic in GetAllChildGraphc(transform))
		{
			Material originMat = graphic.material;
			graphic.material = new Material(m_DissoveMat);
			if (graphic is TextMeshProUGUI)
			{
				CanvasGroup cg = graphic.GetOrAddComponent<CanvasGroup>();
				cg.alpha = 1f;
				s.Join(DOTween.To(() => 1f, delegate(float v)
				{
					cg.alpha = v;
				}, 0f, 1f).OnComplete(delegate
				{
					cg.alpha = 1f;
				}));
			}
			else
			{
				s.Join(DOTween.To(() => 0f, delegate(float v)
				{
					graphic.material.SetFloat("_DissolveFactor", v);
				}, 8f, 1f).OnComplete(delegate
				{
					graphic.material = originMat;
				}));
			}
		}
		s.AppendCallback(delegate
		{
			transform.SetActivate(active: false);
		}).Append(DOTween.To(() => 0f, delegate(float v)
		{
			m_GuLingRect.anchoredPosition = Vector2.Lerp(m_GuLingPanelOriginPos, m_GulingYongLingCenterPos, v);
		}, 1f, 1f)).AppendCallback(delegate
		{
			action?.Invoke();
		});
	}

	private List<Graphic> GetAllChildGraphc(Transform transform)
	{
		List<Graphic> list = new List<Graphic>();
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			Graphic component = child.GetComponent<Graphic>();
			if (component != null)
			{
				list.Add(component);
			}
			list.AddRange(GetAllChildGraphc(child));
		}
		return list;
	}

	public RectTransform CreateLine(Vector2 startPos, Vector2 endPos)
	{
		RectTransform rectTransform = null;
		if (m_CreatedLinesPool.Count > 0)
		{
			rectTransform = m_CreatedLinesPool.FirstOrDefault();
			m_CreatedLinesPool.Remove(rectTransform);
		}
		if (rectTransform == null)
		{
			rectTransform = UnityEngine.Object.Instantiate(m_LinePrefab, m_LinesRect);
		}
		rectTransform.SetActivate(active: true);
		UILineMatching orAddComponent = rectTransform.GetOrAddComponent<UILineMatching>();
		orAddComponent.SetStartPoint(startPos);
		orAddComponent.SetEndPoint(endPos);
		orAddComponent.Reset();
		m_CreatedLines.Add(rectTransform);
		return rectTransform;
	}

	public void OnClickXiuXing()
	{
		if (m_Selected == null)
		{
			return;
		}
		AudioController.PlayBtn("system_jingmaijihuo");
		if (m_SelectedXinFa == null)
		{
			MessageBox.Instance.Show(LocalString.addxinfa, delegate
			{
			}, confirmBtnOnly: true);
			return;
		}
		if (WorldManager.Instance.m_PlayerEntity.m_JingJieGraphMgr.GetNeedXiuWei(m_Selected.m_JingJieNodeInfo.nodeId) > WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.XiuWei))
		{
			MessageBox.Instance.Show(LocalString.noxiuwei, delegate
			{
			}, confirmBtnOnly: true);
			return;
		}
		m_RealMask.SetActivate(active: true);
		(FormManager.Instance.FindStack("MainView") as MainView)?.Setting.SetDisableInput(dis: true);
		(MainUILayer.Instance.FindOrElsePushForm("LearnViewNew") as LearnViewNew).m_DisableEscClose = true;
		JingJieNodeInfo jingJieNodeInfo = m_Selected.m_JingJieNodeInfo;
		ShowJiHuoProgress(3f, 0f, delegate
		{
			OnXiuXingAnimFinish(jingJieNodeInfo.nodeGroupId);
		});
	}

	private void OnXiuXingAnimFinish(int nodeGroup)
	{
		if (m_NpcEntity.m_JingJieGraphMgr.UpgradeNode(nodeGroup))
		{
			LearnViewNew.Instance.RefreshResourceNum(AttriType.XiuWei);
			XiLian(costXiuWei: false);
			AudioController.PlayBtn("system_jingmaijhcg");
			CanvasGroup successCg = m_JiHuoSuccess.GetOrAddComponent<CanvasGroup>();
			m_JiHuoSuccess.SetActivate(active: true);
			m_JiHuoFail.SetActivate(active: false);
			successCg.alpha = 0f;
			m_JiHuoSuccess.localScale = Vector3.zero;
			m_Sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
			m_Sequence.Append(DOTween.To(() => 0f, delegate(float v)
			{
				successCg.alpha = v;
			}, 1f, 0.25f)).Join(DOTween.To(() => 0f, delegate(float v)
			{
				m_JiHuoSuccess.localScale = Vector3.one * v;
			}, 1f, 0.25f)).AppendInterval(2f)
				.AppendCallback(delegate
				{
					m_RealMask.SetActivate(active: false);
					(FormManager.Instance.FindStack("MainView") as MainView)?.Setting.SetDisableInput(dis: false);
					if (LearnViewNew.Instance != null)
					{
						LearnViewNew.Instance.m_DisableEscClose = false;
					}
					m_JiHuoProgressPanel.SetActivate(active: false);
					Refresh();
				});
		}
		else
		{
			m_RealMask.SetActivate(active: false);
			AudioController.PlayBtn("system_jingmaijhsb");
			CanvasGroup failCg = m_JiHuoFail.GetOrAddComponent<CanvasGroup>();
			m_JiHuoSuccess.SetActivate(active: false);
			m_JiHuoFail.SetActivate(active: true);
			failCg.alpha = 0f;
			m_JiHuoFail.localScale = Vector3.zero;
			m_Sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
			m_Sequence.Append(DOTween.To(() => 0f, delegate(float v)
			{
				failCg.alpha = v;
			}, 1f, 0.25f)).Join(DOTween.To(() => 0f, delegate(float v)
			{
				m_JiHuoFail.localScale = Vector3.one * v;
			}, 1f, 0.25f)).AppendInterval(2f)
				.AppendCallback(delegate
				{
					m_RealMask.SetActivate(active: false);
					(FormManager.Instance.FindStack("MainView") as MainView)?.Setting.SetDisableInput(dis: false);
					(MainUILayer.Instance.FindOrElsePushForm("LearnViewNew") as LearnViewNew).m_DisableEscClose = false;
					m_JiHuoProgressPanel.SetActivate(active: false);
					Refresh();
				});
		}
	}

	public void HideXinFa()
	{
		selectXinFaPanel.gameObject.SetActive(value: false);
		RefreshGuDing();
	}

	public void OpenXinFa()
	{
		selectXinFaPanel.gameObject.SetActive(value: true);
		bool flag = m_NpcEntity.m_JingJieGraphMgr.IsNodeActive(m_Selected.m_JingJieNodeInfo.nodeId);
		if (flag)
		{
			Canvas component = selectXinFaPanel.GetComponent<Canvas>();
			LearnViewNew.Instance.RefreshResourceNum(AttriType.XiuWei, (component == null) ? (-1) : component.sortingOrder);
		}
		xinFaPanelXiLianBtn.gameObject.SetActive(flag);
		xinFaConfirmBtn.gameObject.SetActive(!flag);
		JingJie_node infoById = JingJie_node.GetInfoById(m_Selected.m_JingJieNodeInfo.nodeId);
		if (AppGame.Instance.m_MobileTest)
		{
			xiLianCostGanWu.SetLocalText(LocalString.cost + Mathf.CeilToInt((float)infoById.needXiuWei / 3f));
		}
		else
		{
			xiLianCostGanWu.SetLocalText(LocalString.costxiuwei2 + Mathf.CeilToInt((float)infoById.needXiuWei / 3f));
		}
		List<long> learntSpellByType = m_NpcEntity.m_SpellManager.GetLearntSpellByType(SpellType.ST_GONGTI);
		int num = 0;
		for (int i = 0; i < learntSpellByType.Count; i++)
		{
			SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(learntSpellByType[i]);
			if (spellProtype != null && infoById.xiLianXinFaQuality.Contains(spellProtype.m_Quality))
			{
				if (num < xinFaContent.childCount)
				{
					SetXinFaItem(spellProtype, xinFaContent.GetChild(num).transform as RectTransform);
				}
				else
				{
					GameObject gameObject = UnityEngine.Object.Instantiate(xinFaContent.GetChild(0).gameObject, xinFaContent);
					gameObject.transform.localScale = Vector3.one;
					SetXinFaItem(spellProtype, gameObject.transform as RectTransform);
				}
				if (num == 0)
				{
					m_SelectedXinFa = spellProtype;
					m_SelectedXinFaItem = xinFaContent.GetChild(num).transform as RectTransform;
				}
				num++;
			}
		}
		for (int j = num; j < xinFaContent.childCount; j++)
		{
			xinFaContent.GetChild(j).gameObject.SetActive(value: false);
		}
		if (xinFaContent.GetChild(0).gameObject.activeInHierarchy)
		{
			SelectXinFa(m_SelectedXinFa, m_SelectedXinFaItem);
			return;
		}
		for (int k = 0; k < xinFaBuffGroup.childCount; k++)
		{
			xinFaBuffGroup.GetChild(k).gameObject.SetActive(value: false);
		}
	}

	private void SetXinFaItem(SpellPrototype spellPrototype, RectTransform xinFaItem)
	{
		(xinFaItem.Find("SelectedImage") as RectTransform).gameObject.SetActive(value: false);
		RectTransform hoverImage = xinFaItem.Find("HoverImage") as RectTransform;
		hoverImage.gameObject.SetActive(value: false);
		xinFaItem.gameObject.SetActive(value: true);
		xinFaItem.Find("IconBg/Icon").GetComponent<Image>().sprite = Tools.GetIconSprite(IconType.IT_SPELL, spellPrototype.icon);
		xinFaItem.Find("XinFaName").GetComponent<TextMeshProUGUI>().SetLocalText(SpellPrototype.GetNameStr(spellPrototype.id));
		xinFaItem.Find("XinFaText").GetComponent<TextMeshProUGUI>().color = xinFaTextDefaultColor;
		PointerInOutClickComponnet orAddComponent = xinFaItem.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent.On_MouseClick = (Action<PointerEventData>)Delegate.Combine(orAddComponent.On_MouseClick, (Action<PointerEventData>)delegate
		{
			SelectXinFa(spellPrototype, xinFaItem);
		});
		orAddComponent.On_MouseIn = (Action<PointerEventData>)Delegate.Combine(orAddComponent.On_MouseIn, (Action<PointerEventData>)delegate
		{
			hoverImage.gameObject.SetActive(value: true);
		});
		orAddComponent.On_MouseOut = (Action<PointerEventData>)Delegate.Combine(orAddComponent.On_MouseOut, (Action<PointerEventData>)delegate
		{
			hoverImage.gameObject.SetActive(value: false);
		});
	}

	private void SelectXinFa(SpellPrototype spellPrototype, RectTransform xinFaItem)
	{
		if (m_SelectedXinFaItem != null)
		{
			(m_SelectedXinFaItem.Find("SelectedImage") as RectTransform).gameObject.SetActive(value: false);
			m_SelectedXinFaItem.Find("XinFaText").GetComponent<TextMeshProUGUI>().color = xinFaTextDefaultColor;
			m_SelectedXinFaItem.Find("XinFaName").GetComponent<TextMeshProUGUI>().SetLocalText(SpellPrototype.GetNameStr(m_SelectedXinFa.id));
		}
		(xinFaItem.Find("SelectedImage") as RectTransform).gameObject.SetActive(value: true);
		xinFaItem.Find("XinFaText").GetComponent<TextMeshProUGUI>().color = xinFaTextSelectedColor;
		TextMeshProUGUI component = xinFaItem.Find("XinFaName").GetComponent<TextMeshProUGUI>();
		component.color = xinFaTextSelectedColor;
		component.SetLocalText(SpellPrototype.GetNameStr(spellPrototype.id, mbUseQualityColor: false));
		m_SelectedXinFa = spellPrototype;
		m_SelectedXinFaItem = xinFaItem;
		int num = 0;
		_ = spellPrototype.xiLianBuffs;
		for (int i = 0; i < spellPrototype.xiLianBuffs.Count; i++)
		{
			SpellEffect infoById = SpellEffect.GetInfoById(spellPrototype.xiLianBuffs[i]);
			if (infoById != null)
			{
				if (num < xinFaBuffGroup.childCount)
				{
					SetXinFaBuff(infoById, xinFaBuffGroup.GetChild(num).transform as RectTransform);
				}
				else
				{
					GameObject gameObject = UnityEngine.Object.Instantiate(xinFaBuffGroup.GetChild(0).gameObject, xinFaBuffGroup);
					SetXinFaBuff(infoById, gameObject.transform as RectTransform);
				}
				num++;
			}
		}
		for (int j = num; j < xinFaBuffGroup.childCount; j++)
		{
			xinFaBuffGroup.GetChild(j).gameObject.SetActive(value: false);
		}
	}

	private void SetXinFaBuff(SpellEffect spellEffect, RectTransform buffItem)
	{
		buffItem.Find("BuffName").GetComponent<TextMeshProUGUI>().SetLocalText(string.Format(Tools.GetQualityColorStr(spellEffect.quality), Stringlang.GetStr(spellEffect.buffname) + "："));
		buffItem.Find("BuffDescription").GetComponent<TextMeshProUGUI>().SetLocalText(Stringlang.GetStr(spellEffect.buffdescription));
		buffItem.gameObject.SetActive(value: true);
	}

	public void XiLian(bool costXiuWei)
	{
		selectXinFaPanel.gameObject.SetActive(value: false);
		if (m_SelectedXinFa == null || m_SelectedXinFa.xiLianBuffs.Count == 0)
		{
			return;
		}
		SpellEffect infoById = SpellEffect.GetInfoById(m_SelectedXinFa.xiLianBuffs[UnityEngine.Random.Range(0, m_SelectedXinFa.xiLianBuffs.Count)]);
		if (infoById == null)
		{
			return;
		}
		if (costXiuWei)
		{
			int num = Mathf.CeilToInt((float)JingJie_node.GetInfoById(m_Selected.m_JingJieNodeInfo.nodeId).needXiuWei / 3f);
			if (WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.XiuWei) < num)
			{
				MessageBox.Instance.Show(LocalString.noxiuwei, delegate
				{
				}, confirmBtnOnly: true);
				return;
			}
			WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.XiuWei, -num, mbShowMsg: false);
			LearnViewNew.Instance.RefreshResourceNum(AttriType.XiuWei);
			m_XiuWeiText.SetLocalText(LocalString.xiuwei2 + WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.XiuWei));
		}
		UnitController unit = WorldManager.Instance.GetUnit(m_NpcEntity.guid);
		if (unit != null)
		{
			if (m_NpcEntity.m_JingJieGraphMgr.TryGetNodeBuff(m_Selected.m_JingJieNodeInfo.nodeId, out var nodeBuffInfo))
			{
				unit.RemoveSpellAuraBySpellEffectId(nodeBuffInfo.spellEffectId, unit, forceRemove: true);
			}
			SpellAura spellAura = new SpellAura(m_NpcEntity.guid, m_NpcEntity.guid, m_SelectedXinFa, infoById, infoById.duration, infoById.amplitude);
			int mod = new Spell().CalBuffDamage(infoById, unit, unit);
			spellAura.SetMod(mod);
			unit.AddSpellAura(spellAura);
		}
		guDingBuffIcon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, m_SelectedXinFa.icon);
		guDingBuffIcon.gameObject.SetActive(value: true);
		guDingBuffInfo.SetLocalText(string.Format(Tools.GetQualityColorStr(infoById.quality), Stringlang.GetStr(infoById.buffname) + "：") + Stringlang.GetStr(infoById.buffdescription));
		m_NpcEntity.m_JingJieGraphMgr.SetNodeBuff(m_Selected.m_JingJieNodeInfo.nodeId, m_SelectedXinFa.id, infoById.id);
	}

	private void RefreshGuDing()
	{
		if (m_NpcEntity.m_JingJieGraphMgr.CanNodeActiveExcludeXiuWei(m_Selected.m_JingJieNodeInfo.nodeGroupId))
		{
			guDingNotMeetConditions.gameObject.SetActive(value: false);
			guDingXiuXingBtn.gameObject.SetActive(value: true);
			int needXiuWei = m_NpcEntity.m_JingJieGraphMgr.GetNeedXiuWei(m_Selected.m_JingJieNodeInfo.nodeId);
			if (AppGame.Instance.m_MobileTest)
			{
				guDingCostGanWu.SetLocalText(LocalString.costxiuwei3 + needXiuWei);
			}
			else
			{
				guDingCostGanWu.SetLocalText(LocalString.costxiuwei2 + needXiuWei);
			}
			if (m_SelectedXinFa != null)
			{
				guDingAddXinFaText.SetLocalText(SpellPrototype.GetNameStr(m_SelectedXinFa.id));
				guDingCurrentAddXinFaIcon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, m_SelectedXinFa.icon);
				guDingCurrentAddXinFaIcon.gameObject.SetActive(value: true);
			}
			else
			{
				guDingCurrentAddXinFaIcon.gameObject.SetActive(value: false);
				guDingBuffInfo.SetLocalText(LocalString.addxinfaxilian);
				guDingAddXinFaText.SetLocalText(LocalString.addxinfa2);
			}
		}
		else
		{
			guDingNotMeetConditions.gameObject.SetActive(!AppGame.Instance.m_MobileTest);
			guDingXiuXingBtn.gameObject.SetActive(value: false);
		}
	}

	public void OnClickTuPo()
	{
		AudioController.PlayBtn("system_jingmaijihuo");
		m_RealMask.SetActivate(active: true);
		(FormManager.Instance.FindStack("MainView") as MainView)?.Setting.SetDisableInput(dis: true);
		(MainUILayer.Instance.FindOrElsePushForm("LearnViewNew") as LearnViewNew).m_DisableEscClose = true;
		ShowJiHuoProgress(3f, 0f, delegate
		{
			OnTuPoAnimFinish();
		});
	}

	private void OnTuPoAnimFinish()
	{
		JingJieNodeInfo jingJieNodeInfo = m_Selected.m_JingJieNodeInfo;
		m_NpcEntity.m_JingJieGraphMgr.UpGradeNode(jingJieNodeInfo.nodeGroupId);
		AudioController.PlayBtn("system_jingmaijhcg");
		CanvasGroup successCg = m_JiHuoSuccess.GetOrAddComponent<CanvasGroup>();
		m_JiHuoSuccess.SetActivate(active: true);
		m_JiHuoFail.SetActivate(active: false);
		successCg.alpha = 0f;
		m_JiHuoSuccess.localScale = Vector3.zero;
		m_Sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		m_Sequence.Append(DOTween.To(() => 0f, delegate(float v)
		{
			successCg.alpha = v;
		}, 1f, 0.25f)).Join(DOTween.To(() => 0f, delegate(float v)
		{
			m_JiHuoSuccess.localScale = Vector3.one * v;
		}, 1f, 0.25f)).AppendInterval(2f)
			.AppendCallback(delegate
			{
				m_RealMask.SetActivate(active: false);
				(FormManager.Instance.FindStack("MainView") as MainView)?.Setting.SetDisableInput(dis: false);
				(MainUILayer.Instance.FindOrElsePushForm("LearnViewNew") as LearnViewNew).m_DisableEscClose = false;
				m_JiHuoProgressPanel.SetActivate(active: false);
				Refresh();
			});
	}
}
