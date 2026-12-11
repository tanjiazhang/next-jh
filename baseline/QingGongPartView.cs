using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using DG.Tweening;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class QingGongPartView : SelectablePanelHolder
{
	public RectTransform m_Mask;

	public RectTransform m_LeftPanel;

	public TextMeshProUGUI m_SkillName;

	public Image m_SkillIcon;

	public Image m_NewIcon;

	public TextMeshProUGUI m_ShuLianText;

	public TextMeshProUGUI m_SkillDesText;

	public TextMeshProUGUI m_AddQingGongzhiText;

	public TextMeshProUGUI m_SkillNengLiText;

	public TextMeshProUGUI m_SkillNengLiPropertiesText;

	public RectTransform m_SkillFuJiaNengLi;

	public RectTransform m_SkillFuJiaNengLiContnet;

	public RectTransform m_SkillFuJiaNengLiPrefab;

	public TextMeshProUGUI m_SkillFuJiaNengLiPropertiesText;

	private List<RectTransform> m_CreatedSkillFuJiaNengLiPrefab = new List<RectTransform>();

	public RectTransform m_XueXiTiaoJian;

	public ScrollViewGrid XueXiTiaoJianGrid;

	public RectTransform m_ZuiGaoJingJie;

	public RectTransform m_ZuiGaoJingJieText;

	public RectTransform ChaoZuoTiShi;

	public TextMeshProUGUI m_ChaoZuoTiShiText;

	public Image[] m_ChaoZuoTiShiImages;

	public Button m_TiShenBtn;

	public Button m_TipBtn;

	public RectTransform m_TipBg;

	public RectTransform m_Lines;

	public RectTransform m_LinePrefab;

	public Sprite m_LineActive;

	public Sprite m_LineUnActive;

	private List<RectTransform> m_CreatedLines = new List<RectTransform>();

	private List<RectTransform> m_CreatedLinesPool = new List<RectTransform>();

	public RectTransform m_RightPanel;

	public RectTransform m_QingGongSkillItemPrefab;

	private List<QingGongSkillItem> m_CreatedQingGongSkillItems = new List<QingGongSkillItem>();

	private List<QingGongSkillItem> m_CreatedQingGongSkillItemsPool = new List<QingGongSkillItem>();

	public TextMeshProUGUI m_XiuWeiText;

	public TextMeshProUGUI m_GanWuText;

	public TextMeshProUGUI m_ShouJiLvText;

	public TextMeshProUGUI m_ZhongQingGongZhiText;

	public TextMeshProUGUI m_QingGongJingJieText;

	[HideInInspector]
	public QingGongSkillItem m_Selected;

	public Sprite[] m_ChaoZhuoKeySprites;

	public Sprite m_XueXiActiveSprite;

	public Sprite m_GanWuActiveSprite;

	public Image m_TiShenDesIcon;

	public Image m_TiShenGanwuIcon;

	public TextMeshProUGUI m_TiShenDes;

	public TextMeshProUGUI m_TiShenTupoDes;

	public RectTransform m_JiHuoProgressPanel;

	public RectTransform m_JiHuoProgress;

	public RectTransform m_JiHuoFail;

	public RectTransform m_JiHuoSuccess;

	public Sprite m_XueXiProgressSprite;

	public Sprite m_XiLianProgressSprite;

	public Sprite m_DaZuoProgressBgSprite;

	public Sprite m_XiLianProgressBgSprite;

	private Sequence m_Sequence;

	private Vector2 m_OriginLeftPanelPos;

	private Dictionary<string, int> m_ChaoZhuoKeySpritesMap = new Dictionary<string, int>
	{
		{ "w", 0 },
		{ "s", 1 },
		{ "a", 2 },
		{ "d", 3 },
		{ "space", 4 },
		{ "shift", 5 },
		{ "L3", 6 },
		{ "R3", 7 },
		{ "b", 8 },
		{ "A", 9 },
		{ "B", 10 },
		{ "L", 11 },
		{ "R", 12 }
	};

	private Sequence m_ShowLeftPanelShowSeq;

	private Sequence m_ShowLeftPanelHideSeq;

	private int m_RefreshTipVersion;

	public override void OnEnable()
	{
		base.OnEnable();
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.QingGong);
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
	}

	public override void OnDisable()
	{
		base.OnDisable();
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.QingGong);
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
	}

	public bool ProcessEscKey()
	{
		if (m_LeftPanel.gameObject.activeSelf)
		{
			HideLeftPanel();
			return true;
		}
		return false;
	}

	private bool OnMPEventHandler(MPEventArgs args)
	{
		if (args.Type == MPETypes.Switch_Rein)
		{
			RefreshChaoZuoTip(!WorldManager.Instance.IsShouBing());
		}
		return true;
	}

	private new void Awake()
	{
		base.Awake();
		m_LinePrefab.SetActivate(active: false);
		m_QingGongSkillItemPrefab.SetActivate(active: false);
		m_TipBtn.onClick.RemoveAllListeners();
		m_TipBg.FindChildCustom<TextMeshProUGUI>("Text (TMP)").SetLocalText(DataManager.GetOrigStringLangByStr(Stringlang.GetStr(6100000L)));
		m_TipBtn.onClick.AddListener(delegate
		{
			AudioController.PlayBtn("system_tongyongdj");
			m_TipBg.SetActivate(!m_TipBg.gameObject.activeSelf);
			m_TipBg.FindChildCustom<TextMeshProUGUI>("Text (TMP)").SetLocalText(DataManager.GetOrigStringLangByStr(Stringlang.GetStr(6100000L)));
		});
		m_TiShenBtn.onClick.RemoveAllListeners();
		m_TiShenBtn.onClick.AddListener(delegate
		{
			OnTiShenClick();
		});
		PointerInOutComponnet orAddComponent = m_TiShenBtn.GetOrAddComponent<PointerInOutComponnet>();
		if (!AppGame.Instance.m_MobileTest)
		{
			orAddComponent.On_MouseIn = delegate(PointerEventData e)
			{
				ColorUtility.TryParseHtmlString("#141313", out var color);
				m_TiShenBtn.GetComponentInChildren<TextMeshProUGUI>().color = color;
				m_TiShenBtn.OnSelect(e);
			};
			orAddComponent.On_MouseOut = delegate(PointerEventData e)
			{
				ColorUtility.TryParseHtmlString("#f0f0f0", out var color);
				m_TiShenBtn.GetComponentInChildren<TextMeshProUGUI>().color = color;
				m_TiShenBtn.OnDeselect(e);
			};
		}
		m_JiHuoProgressPanel.SetActivate(active: false);
		m_JiHuoProgress.SetActivate(active: false);
		m_JiHuoFail.SetActivate(active: false);
		m_JiHuoSuccess.SetActivate(active: false);
		m_SkillFuJiaNengLiPropertiesText.SetActivate(active: false);
		m_SkillFuJiaNengLiPrefab.SetActivate(active: false);
		m_LeftPanel.SetActivate(active: false);
		m_OriginLeftPanelPos = m_LeftPanel.anchoredPosition;
		m_LeftPanel.anchoredPosition = m_OriginLeftPanelPos + Vector2.left * 500f;
		m_Mask.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
		{
			Select(null);
		};
	}

	public void OnOpen()
	{
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.Character);
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.QingGong);
		AudioController.PlayBtn("system_qingong");
		base.gameObject.SetActivate(active: true);
		m_Selected = null;
		Refresh();
		CheckSelectablePanel();
	}

	private void Update()
	{
	}

	public void Refresh()
	{
		m_CreatedQingGongSkillItemsPool.AddRange(m_CreatedQingGongSkillItems);
		m_CreatedQingGongSkillItems.Clear();
		m_CreatedLinesPool.AddRange(m_CreatedLines);
		m_CreatedLines.Clear();
		foreach (QingGongNodeInfo item in QingGong_graph.allNodeInfoDic[1])
		{
			item.nodeId = WorldManager.Instance.m_PlayerEntity.m_QingGongGraphMgr.GetNodeId(item.nodeGroupId);
			item.isActive = WorldManager.Instance.m_PlayerEntity.m_QingGongGraphMgr.IsNodeActive(item.nodeId);
			QingGongSkillItem qingGongSkillItem = null;
			if (m_CreatedQingGongSkillItemsPool.Count > 0)
			{
				qingGongSkillItem = m_CreatedQingGongSkillItemsPool.FirstOrDefault();
				m_CreatedQingGongSkillItemsPool.Remove(qingGongSkillItem);
			}
			if (qingGongSkillItem == null)
			{
				qingGongSkillItem = UnityEngine.Object.Instantiate(m_QingGongSkillItemPrefab, m_RightPanel).GetComponent<QingGongSkillItem>();
			}
			qingGongSkillItem.SetActivate(active: true);
			qingGongSkillItem.SetData(item);
			m_CreatedQingGongSkillItems.Add(qingGongSkillItem);
			foreach (QingGongNodeInfo child in item.childList)
			{
				child.nodeId = WorldManager.Instance.m_PlayerEntity.m_QingGongGraphMgr.GetNodeId(child.nodeGroupId);
				child.isActive = WorldManager.Instance.m_PlayerEntity.m_QingGongGraphMgr.IsNodeActive(child.nodeId);
				CreateLine(item.pos, child.pos).GetComponent<Image>().sprite = (child.isActive ? m_LineActive : m_LineUnActive);
			}
		}
		foreach (RectTransform item2 in m_CreatedLinesPool)
		{
			item2.SetActivate(active: false);
		}
		foreach (QingGongSkillItem item3 in m_CreatedQingGongSkillItemsPool)
		{
			item3.SetActivate(active: false);
		}
		LearnViewNew.Instance.RefreshResourceNum(AttriType.GanWu);
		m_ShouJiLvText.SetLocalText(LocalString.collectratio, WorldManager.Instance.m_PlayerEntity.m_QingGongGraphMgr.m_DirActiveNode.Count, QingGong_graph.allNodeInfoDic[1].Count);
		m_XiuWeiText.SetLocalText(LocalString.xiuwei3, WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.XiuWei).ToString());
		m_GanWuText.SetLocalText(AppGame.Instance.m_MobileTest ? "" : (LocalString.ganwu + Tools.FormatString(WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.GanWu))));
		m_ZhongQingGongZhiText.SetLocalText(LocalString.qinggong2, WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.FieldQingGong).ToString(), WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.QingGongMax).ToString());
		int attriResult = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.QingGongMax);
		int num = 0;
		string text = "";
		if (attriResult < 400)
		{
			num = 0;
			text = LocalString.taxue;
		}
		else if (attriResult < 800)
		{
			num = 1;
			text = LocalString.qutui;
		}
		else if (attriResult < 1300)
		{
			num = 2;
			text = LocalString.lingxu;
		}
		else if (attriResult < 2000)
		{
			num = 3;
			text = LocalString.tiandi;
		}
		else
		{
			num = 4;
			text = LocalString.xiaoyao;
		}
		m_QingGongJingJieText.SetLocalText(LocalString.curjingjie, Tools.GetQualityColor(num).Replace("#", ""), text);
		if (m_Selected != null)
		{
			foreach (QingGongSkillItem createdQingGongSkillItem in m_CreatedQingGongSkillItems)
			{
				if (createdQingGongSkillItem.m_QingGongNodeInfo == m_Selected.m_QingGongNodeInfo)
				{
					Select(createdQingGongSkillItem);
				}
			}
			return;
		}
		SelectablePanel component = m_RightPanel.GetComponent<SelectablePanel>();
		if (component != null && m_CreatedQingGongSkillItems.Count > 0)
		{
			component.FirstSelectable = m_CreatedQingGongSkillItems[0].GetComponent<Selectable>();
			component.CurrentSelection(null);
			component.OnFocus();
		}
	}

	public void Select(QingGongSkillItem qingGongSkillItem)
	{
		QingGongSkillItem selected = m_Selected;
		m_Selected = qingGongSkillItem;
		if (selected != null)
		{
			if (m_SelectablePanel != null)
			{
				m_SelectablePanel.CurrentSelection(null);
			}
			selected.OnDeselect(null);
		}
		if (m_Selected == null)
		{
			HideLeftPanel();
			return;
		}
		if (m_SelectablePanel != null)
		{
			m_SelectablePanel.CurrentSelection(m_Selected.GetComponent<Selectable>());
		}
		m_Selected.OnSelect(null);
		RefreshSelected();
		ShowLeftPanel();
	}

	public void ShowLeftPanel()
	{
		if (m_ShowLeftPanelShowSeq == null)
		{
			if (m_ShowLeftPanelHideSeq != null)
			{
				m_ShowLeftPanelHideSeq.Kill();
				m_ShowLeftPanelHideSeq = null;
			}
			m_LeftPanel.SetActivate(active: true);
			CanvasGroup orAddComponent = m_LeftPanel.GetOrAddComponent<CanvasGroup>();
			m_ShowLeftPanelShowSeq = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).SetUpdate(isIndependentUpdate: true)
				.Append(m_LeftPanel.DOAnchorPosX(m_OriginLeftPanelPos.x, 0.25f))
				.Join(orAddComponent.DOFade(1f, 0.25f))
				.AppendCallback(delegate
				{
					m_ShowLeftPanelShowSeq = null;
				});
		}
	}

	public void HideLeftPanel()
	{
		if (m_ShowLeftPanelHideSeq == null)
		{
			if (m_ShowLeftPanelShowSeq != null)
			{
				m_ShowLeftPanelShowSeq.Kill();
				m_ShowLeftPanelShowSeq = null;
			}
			CanvasGroup orAddComponent = m_LeftPanel.GetOrAddComponent<CanvasGroup>();
			m_ShowLeftPanelHideSeq = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).SetUpdate(isIndependentUpdate: true)
				.Append(m_LeftPanel.DOAnchorPosX(m_OriginLeftPanelPos.x - 500f, 0.25f))
				.Join(orAddComponent.DOFade(0f, 0.25f))
				.AppendCallback(delegate
				{
					m_ShowLeftPanelHideSeq = null;
					m_LeftPanel.SetActivate(active: false);
				});
		}
	}

	public void RefreshSelected()
	{
		if (m_Selected == null)
		{
			return;
		}
		QingGongNodeInfo qingGongNodeInfo = m_Selected.m_QingGongNodeInfo;
		QingGong_node infoById = QingGong_node.GetInfoById(qingGongNodeInfo.nodeId);
		QingGong_node infoById2 = QingGong_node.GetInfoById(infoById.nextid);
		bool isActive = qingGongNodeInfo.isActive;
		m_SkillName.SetLocalText(QingGong_node.GetNameStr(infoById.id));
		m_SkillIcon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, infoById.icon);
		m_SkillDesText.SetLocalText(QingGong_node.GetDescStr(infoById.id));
		m_SkillNengLiText.SetLocalText(Stringlang.GetStr(infoById.customName));
		StringBuilder stringBuilder = new StringBuilder();
		if (infoById.speed == 0)
		{
			stringBuilder.Append(LocalString.movespeed).Append(infoById.speed).Append("\r\n");
		}
		else
		{
			stringBuilder.Append(LocalString.movespeed).Append(string.Format(LocalString.basespeed, infoById.speed)).Append("\r\n");
		}
		if (infoById.height == 0)
		{
			stringBuilder.Append(LocalString.jumpheight).Append(infoById.height).Append("\r\n");
		}
		else
		{
			stringBuilder.Append(LocalString.jumpheight).Append(string.Format(LocalString.baseheight, infoById.height)).Append("\r\n");
		}
		if (infoById.distance == 0)
		{
			stringBuilder.Append(LocalString.movedis).Append(infoById.distance).Append("\r\n");
		}
		else
		{
			stringBuilder.Append(LocalString.movedis).Append(string.Format(LocalString.basedis, infoById.distance)).Append("\r\n");
		}
		if (infoById.useCostPerSecond != 0)
		{
			stringBuilder.Append(LocalString.usecost).Append(string.Format(LocalString.useqinggong, infoById.useCostPerSecond.ToString()));
		}
		else if (infoById.useCostPerCount != 0)
		{
			stringBuilder.Append(LocalString.usecost).Append(string.Format(LocalString.useqinggong2, infoById.useCostPerSecond.ToString()));
		}
		m_SkillNengLiPropertiesText.SetLocalText(stringBuilder.ToString());
		stringBuilder.Clear();
		foreach (WordEntryItem item in WorldManager.Instance.m_PlayerEntity.m_QingGongGraphMgr.GetWordEntry(infoById.id))
		{
			string value = item.Name_NOS();
			_ = item.wvalue;
			stringBuilder.Append(value).Append("    ").Append(item.Description_NOS())
				.Append("\r\n");
		}
		m_AddQingGongzhiText.SetLocalText("");
		m_SkillFuJiaNengLiPropertiesText.SetLocalText(stringBuilder.ToString());
		string[] array = m_SkillFuJiaNengLiPropertiesText.text.Split("\r\n");
		foreach (RectTransform item2 in m_CreatedSkillFuJiaNengLiPrefab)
		{
			UnityEngine.Object.Destroy(item2.gameObject);
		}
		m_CreatedSkillFuJiaNengLiPrefab.Clear();
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (!string.IsNullOrEmpty(text))
			{
				RectTransform rectTransform = UnityEngine.Object.Instantiate(m_SkillFuJiaNengLiPrefab, m_SkillFuJiaNengLiContnet);
				rectTransform.SetActivate(active: true);
				TextMeshProUGUI componentInChildren = rectTransform.GetComponentInChildren<TextMeshProUGUI>();
				componentInChildren.SetLocalText(text);
				Vector2 preferredValues = componentInChildren.GetPreferredValues(text, componentInChildren.GetComponent<RectTransform>().rect.width, 0f);
				Vector2 sizeDelta = componentInChildren.GetComponent<RectTransform>().sizeDelta;
				sizeDelta.y = preferredValues.y;
				componentInChildren.GetComponent<RectTransform>().sizeDelta = sizeDelta;
				LayoutRebuilder.ForceRebuildLayoutImmediate(componentInChildren.rectTransform);
				LayoutRebuilder.ForceRebuildLayoutImmediate(componentInChildren.transform.parent.GetComponent<RectTransform>());
				RectTransform component = componentInChildren.transform.parent.GetComponent<RectTransform>();
				Vector2 sizeDelta2 = component.sizeDelta;
				sizeDelta2.y = preferredValues.y;
				component.sizeDelta = sizeDelta2;
				m_CreatedSkillFuJiaNengLiPrefab.Add(rectTransform);
			}
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_SkillFuJiaNengLiContnet);
		List<string> list = new List<string>
		{
			LocalString.firststudy,
			LocalString.jingtong,
			LocalString.huajing
		};
		if (isActive)
		{
			m_ShuLianText.SetLocalText(list[infoById.level - 1]);
			if (infoById2 == null)
			{
				m_ZuiGaoJingJie.SetActivate(active: true);
				m_XueXiTiaoJian.SetActivate(active: false);
				m_TiShenBtn.SetActivate(active: true);
				m_TiShenBtn.GetComponentInChildren<TextMeshProUGUI>().SetLocalText(LocalString.attriName_ganwu);
				if (!AppGame.Instance.m_MobileTest)
				{
					m_TiShenBtn.image.sprite = m_GanWuActiveSprite;
				}
				m_TiShenDesIcon.SetActivate(active: false);
				m_TiShenGanwuIcon.SetActivate(active: false);
				m_TiShenTupoDes.SetActivate(active: false);
				m_TiShenDes.SetActivate(active: true);
				int attriResult = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.GanWu);
				if (AppGame.Instance.m_MobileTest)
				{
					m_TiShenGanwuIcon.SetActivate(active: true);
					m_TiShenDes.SetLocalText(LocalString.cost4, infoById.refreshGanWu);
				}
				else
				{
					m_TiShenDes.SetLocalText(LocalString.cost5, infoById.refreshGanWu, attriResult);
				}
				_ = infoById.refreshGanWu;
				m_TiShenBtn.interactable = true;
			}
			else
			{
				m_ZuiGaoJingJie.SetActivate(active: false);
				m_XueXiTiaoJian.SetActivate(active: true);
				m_TiShenBtn.SetActivate(active: true);
				m_TiShenBtn.GetComponentInChildren<TextMeshProUGUI>().SetLocalText(LocalString.improve);
				if (!AppGame.Instance.m_MobileTest)
				{
					m_TiShenBtn.image.sprite = m_XueXiActiveSprite;
				}
				WorldManager.Instance.m_PlayerEntity.m_QingGongGraphMgr.UpGradeNode(infoById2.groupId, bCheck: true);
				m_TiShenBtn.interactable = true;
				m_TiShenDesIcon.SetActivate(active: true);
				m_TiShenGanwuIcon.SetActivate(active: false);
				m_TiShenTupoDes.SetActivate(active: false);
				m_TiShenDes.SetActivate(active: false);
				if (AppGame.Instance.m_MobileTest)
				{
					m_TiShenTupoDes.SetActivate(active: true);
					m_TiShenTupoDes.SetLocalText($"{list[infoById.level - 1]}              <color=#e2b35e>{list[infoById2.level - 1]}");
				}
				else
				{
					m_TiShenDes.SetActivate(active: true);
					m_TiShenDes.SetLocalText($"<color=#f0f0f0>        {list[infoById.level - 1]}          {list[infoById2.level - 1]}</color>");
				}
				SetTiaoJian(infoById2);
			}
		}
		else
		{
			m_ShuLianText.SetLocalText("");
			m_ZuiGaoJingJie.SetActivate(active: false);
			m_XueXiTiaoJian.SetActivate(active: true);
			m_TiShenBtn.SetActivate(active: true);
			m_TiShenBtn.GetComponentInChildren<TextMeshProUGUI>().SetLocalText(LocalString.study);
			if (!AppGame.Instance.m_MobileTest)
			{
				m_TiShenBtn.image.sprite = m_XueXiActiveSprite;
			}
			WorldManager.Instance.m_PlayerEntity.m_QingGongGraphMgr.UpGradeNode(infoById.groupId, bCheck: true);
			m_TiShenBtn.interactable = true;
			m_TiShenDesIcon.SetActivate(active: false);
			m_TiShenGanwuIcon.SetActivate(active: false);
			m_TiShenDes.SetActivate(active: true);
			m_TiShenTupoDes.SetActivate(active: false);
			m_TiShenDes.SetLocalText(LocalString.notlearnt3);
			SetTiaoJian(infoById);
		}
		RefreshChaoZuoTip(!WorldManager.Instance.IsShouBing());
	}

	private void RefreshChaoZuoTip(bool isKey = true)
	{
		if (!(m_Selected == null))
		{
			QingGong_node infoById = QingGong_node.GetInfoById(m_Selected.m_QingGongNodeInfo.nodeId);
			if (isKey)
			{
				RefreshTip(Stringlang.GetStr(infoById.chaozuoDes));
			}
			else
			{
				RefreshTip(Stringlang.GetStr(infoById.chaozuoDesShoubing));
			}
		}
	}

	private void RefreshTip(string text)
	{
		Image[] chaoZuoTiShiImages = m_ChaoZuoTiShiImages;
		for (int i = 0; i < chaoZuoTiShiImages.Length; i++)
		{
			chaoZuoTiShiImages[i].SetActivate(active: false);
		}
		if (string.IsNullOrEmpty(text))
		{
			m_ChaoZuoTiShiText.SetLocalText(string.Empty);
			return;
		}
		MatchCollection matchCollection = Regex.Matches(text, "<[^<>]+>");
		float x = m_ChaoZuoTiShiText.GetPreferredValues('■'.ToString()).x;
		StringBuilder stringBuilder = new StringBuilder(text.Length + 32);
		List<int> iconSpriteIndices = new List<int>();
		int num = 0;
		foreach (Match item in matchCollection)
		{
			if (!item.Success)
			{
				continue;
			}
			stringBuilder.Append(text, num, item.Index - num);
			string text2 = item.Value.Substring(1, item.Value.Length - 2).Trim();
			int spriteIndex;
			if (text2.Equals("shift", StringComparison.OrdinalIgnoreCase) && GameSaving.Instance.m_LockCameraView)
			{
				stringBuilder.Append(LocalString.mouseright);
			}
			else if (TryGetChaoZuoKeySpriteIndex(text2, out spriteIndex))
			{
				float chaoZuoKeyIconWidth = GetChaoZuoKeyIconWidth(spriteIndex);
				float num2 = Mathf.Max(0f, chaoZuoKeyIconWidth - x + 4f);
				stringBuilder.Append("<color=FFFFFF00>").Append('■').Append("</color>");
				if (num2 > 0.01f)
				{
					stringBuilder.Append("<space=").Append(num2.ToString("0.##", CultureInfo.InvariantCulture)).Append("px>");
				}
				iconSpriteIndices.Add(spriteIndex);
			}
			else
			{
				stringBuilder.Append(item.Value);
			}
			num = item.Index + item.Length;
		}
		if (num < text.Length)
		{
			stringBuilder.Append(text, num, text.Length - num);
		}
		string origStringLangByStr = DataManager.GetOrigStringLangByStr(stringBuilder.ToString(), replaceHuanHang: true, nobr: false);
		m_ChaoZuoTiShiText.SetLocalText(origStringLangByStr);
		ApplyChaoZuoTipIcons(iconSpriteIndices, '■');
		int refreshVersion = ++m_RefreshTipVersion;
		AppGame.Instance.WaitFrameDo(1, delegate
		{
			if (refreshVersion == m_RefreshTipVersion && !(this == null) && base.gameObject.activeInHierarchy)
			{
				ApplyChaoZuoTipIcons(iconSpriteIndices, '■');
			}
		});
	}

	private void ApplyChaoZuoTipIcons(List<int> iconSpriteIndices, char markerChar)
	{
		Canvas.ForceUpdateCanvases();
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_ChaoZuoTiShiText.rectTransform);
		m_ChaoZuoTiShiText.ForceMeshUpdate();
		int num = 0;
		TMP_TextInfo textInfo = m_ChaoZuoTiShiText.textInfo;
		for (int i = 0; i < textInfo.characterCount; i++)
		{
			if (num >= iconSpriteIndices.Count)
			{
				break;
			}
			if (num >= m_ChaoZuoTiShiImages.Length)
			{
				break;
			}
			TMP_CharacterInfo tMP_CharacterInfo = textInfo.characterInfo[i];
			if (tMP_CharacterInfo.character == markerChar)
			{
				int num2 = iconSpriteIndices[num];
				Image image = m_ChaoZuoTiShiImages[num];
				image.SetActivate(active: true);
				image.rectTransform.anchoredPosition = tMP_CharacterInfo.topLeft + new Vector3(5f, 8f, 0f);
				if (num2 < m_ChaoZhuoKeySprites.Length)
				{
					image.sprite = m_ChaoZhuoKeySprites[num2];
				}
				float num3 = Mathf.Max(1f, tMP_CharacterInfo.ascender - tMP_CharacterInfo.descender);
				Vector2 chaoZuoKeyIconSize = GetChaoZuoKeyIconSize(num2, num3 * 0.95f);
				image.rectTransform.sizeDelta = chaoZuoKeyIconSize;
				num++;
			}
		}
	}

	private bool TryGetChaoZuoKeySpriteIndex(string key, out int spriteIndex)
	{
		if (m_ChaoZhuoKeySpritesMap.TryGetValue(key, out spriteIndex))
		{
			return true;
		}
		if (!string.IsNullOrEmpty(key) && m_ChaoZhuoKeySpritesMap.TryGetValue(key.ToLowerInvariant(), out spriteIndex))
		{
			return true;
		}
		spriteIndex = -1;
		return false;
	}

	private float GetChaoZuoKeyIconWidth(int spriteIndex)
	{
		float targetHeight = Mathf.Max(1f, m_ChaoZuoTiShiText.fontSize * 1.15f);
		return GetChaoZuoKeyIconSize(spriteIndex, targetHeight).x;
	}

	private Vector2 GetChaoZuoKeyIconSize(int spriteIndex, float targetHeight)
	{
		float num = Mathf.Max(1f, targetHeight);
		if (spriteIndex >= 0 && spriteIndex < m_ChaoZhuoKeySprites.Length)
		{
			Sprite sprite = m_ChaoZhuoKeySprites[spriteIndex];
			if (sprite != null && sprite.rect.height > 0f)
			{
				float num2 = sprite.rect.width / sprite.rect.height;
				return new Vector2(num * num2, num);
			}
		}
		return new Vector2(num, num);
	}

	private void SetTiaoJian(QingGong_node qingGongNode)
	{
		List<QingGongTiaoJianItemData> datas = new List<QingGongTiaoJianItemData>();
		foreach (KeyValuePair<int, int> item in qingGongNode.needItemDic)
		{
			datas.Add(new QingGongTiaoJianItemData
			{
				m_NeedItemId = item.Key,
				m_NeedCount = item.Value
			});
		}
		if (qingGongNode.needGanWu > 0)
		{
			datas.Add(new QingGongTiaoJianItemData
			{
				m_NeedGanWu = qingGongNode.needGanWu
			});
		}
		if (qingGongNode.strActiveCondition != null)
		{
			AnswerCondition answerCondition = qingGongNode.strActiveCondition[0].answerValue[0];
			if (answerCondition.conditionType == AnswerViewNew.ExtraConditonType.ECT_NPCATTRI)
			{
				int conditionValue = answerCondition.conditionValue2;
				int conditionValue2 = answerCondition.conditionValue3;
				datas.Add(new QingGongTiaoJianItemData
				{
					m_NeedAttriName = LocalStringArray.m_AttrName[conditionValue],
					m_NeedAttriValue = conditionValue2
				});
			}
		}
		AppGame.Instance.WaitFrameDo(1, delegate
		{
			XueXiTiaoJianGrid.SetDatas(datas.Select((QingGongTiaoJianItemData e) => new ScrollViewItemData(e)).ToList());
		});
	}

	private void OnTiShenClick()
	{
		AudioController.PlayBtn("system_renwudian");
		if (m_Selected == null)
		{
			return;
		}
		QingGongNodeInfo qingGongNodeInfo = m_Selected.m_QingGongNodeInfo;
		QingGong_node qingGongNode = QingGong_node.GetInfoById(qingGongNodeInfo.nodeId);
		QingGong_node infoById = QingGong_node.GetInfoById(qingGongNode.nextid);
		QingGongGraphMgr qingGongGraphMgr = WorldManager.Instance.m_PlayerEntity.m_QingGongGraphMgr;
		if (infoById == null && qingGongGraphMgr.IsNodeActive(qingGongNode.id))
		{
			if (WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.GanWu) >= qingGongNode.refreshGanWu)
			{
				m_JiHuoProgress.FindChildCustom<Image>("roleSpell").sprite = m_XiLianProgressBgSprite;
				m_JiHuoProgress.FindChildCustom<Image>("tupo").sprite = m_XiLianProgressSprite;
				ShowProgress(1f, 0f, delegate
				{
					CanvasGroup successCg = m_JiHuoSuccess.GetOrAddComponent<CanvasGroup>();
					m_JiHuoSuccess.SetActivate(active: true);
					m_JiHuoSuccess.FindChildCustom<Transform>("namebg").SetActivate(active: false);
					m_JiHuoFail.SetActivate(active: false);
					successCg.alpha = 0f;
					m_JiHuoSuccess.localScale = Vector3.zero;
					m_Sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).SetUpdate(isIndependentUpdate: true);
					m_Sequence.Append(DOTween.To(() => 0f, delegate(float v)
					{
						successCg.alpha = v;
					}, 1f, 0.25f)).Join(DOTween.To(() => 0f, delegate(float v)
					{
						m_JiHuoSuccess.localScale = Vector3.one * v;
					}, 1f, 0.25f)).AppendInterval(0.5f)
						.AppendCallback(delegate
						{
							m_JiHuoProgressPanel.SetActivate(active: false);
						});
					qingGongGraphMgr.WashWordEntry(qingGongNode.id);
					Refresh();
					DoCiTiaoShowAnim();
				});
			}
			else
			{
				(HintUILayer.Instance.FindOrElsePushForm("CommonTipView") as CommonTipView).ItemUseResultPop.ShowPop(LocalString.noganwu3);
			}
		}
		else
		{
			bool flag = qingGongGraphMgr.UpGradeNode(qingGongNodeInfo.nodeGroupId, bCheck: true);
			if (AppGame.Instance.skipQingGongCheck)
			{
				flag = true;
			}
			if (flag)
			{
				m_JiHuoProgress.FindChildCustom<Image>("roleSpell").sprite = m_DaZuoProgressBgSprite;
				m_JiHuoProgress.FindChildCustom<Image>("tupo").sprite = m_XueXiProgressSprite;
				AudioController.PlayBtn("system_qingongxue");
				ShowProgress(3f, 0f, delegate
				{
					CanvasGroup successCg = m_JiHuoSuccess.GetOrAddComponent<CanvasGroup>();
					m_JiHuoSuccess.SetActivate(active: true);
					m_JiHuoSuccess.FindChildCustom<Transform>("namebg").SetActivate(active: true);
					m_JiHuoFail.SetActivate(active: false);
					successCg.alpha = 0f;
					m_JiHuoSuccess.localScale = Vector3.zero;
					m_Sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).SetUpdate(isIndependentUpdate: true);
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
							bool num = qingGongGraphMgr.UpGradeNode(qingGongNodeInfo.nodeGroupId, bCheck: false, AppGame.Instance.skipQingGongCheck);
							Refresh();
							if (num)
							{
								AudioController.PlayBtn("system_qingongxxcg");
							}
							else
							{
								AudioController.PlayBtn("system_qingongxxsb");
							}
						});
				});
			}
			else
			{
				qingGongGraphMgr.UpGradeNode(qingGongNodeInfo.nodeGroupId);
			}
		}
		Refresh();
	}

	private void DoCiTiaoShowAnim()
	{
		if (m_CreatedSkillFuJiaNengLiPrefab.Count >= 0)
		{
			Sequence sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).SetUpdate(isIndependentUpdate: true);
			for (int i = 0; i < m_CreatedSkillFuJiaNengLiPrefab.Count; i++)
			{
				Sequence sequence2 = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).SetUpdate(isIndependentUpdate: true);
				TextMeshProUGUI componentInChildren = m_CreatedSkillFuJiaNengLiPrefab[i].GetComponentInChildren<TextMeshProUGUI>();
				Color color = componentInChildren.color;
				Color color2 = color;
				color2.a = 0f;
				componentInChildren.color = color2;
				RectTransform rectTransform = componentInChildren.rectTransform;
				Vector2 anchoredPosition = rectTransform.anchoredPosition;
				Vector2 anchoredPosition2 = anchoredPosition + new Vector2(rectTransform.sizeDelta.x, 0f);
				rectTransform.anchoredPosition = anchoredPosition2;
				sequence2.Append(componentInChildren.DOColor(color, 0.2f)).Join(rectTransform.DOAnchorPos(anchoredPosition, 0.2f));
				sequence.AppendInterval((float)i * 0.3f).Join(sequence2);
			}
			sequence.Play();
		}
	}

	private void ShowProgress(float time, float waitTime, Action action)
	{
		m_JiHuoProgressPanel.SetActivate(active: true);
		m_JiHuoProgress.SetActivate(active: true);
		m_JiHuoSuccess.SetActivate(active: false);
		m_JiHuoFail.SetActivate(active: false);
		Image progress = m_JiHuoProgress.FindChildCustom<Image>("progress");
		progress.fillAmount = 0f;
		CanvasGroup progressCg = m_JiHuoProgress.GetOrAddComponent<CanvasGroup>();
		m_JiHuoSuccess.GetOrAddComponent<CanvasGroup>();
		m_JiHuoFail.GetOrAddComponent<CanvasGroup>();
		m_JiHuoProgress.localScale = Vector3.one;
		progressCg.alpha = 0f;
		m_Sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).SetUpdate(isIndependentUpdate: true);
		if (waitTime > 0f)
		{
			m_Sequence.AppendInterval(waitTime);
		}
		m_Sequence.Append(DOTween.To(() => 0f, delegate(float v)
		{
			progressCg.alpha = v;
		}, 1f, 0.25f)).Append(DOTween.To(() => 0f, delegate(float v)
		{
			progress.fillAmount = v;
		}, 1f, time)).Append(DOTween.To(() => 1f, delegate(float v)
		{
			m_JiHuoProgress.localScale = Vector3.one * v;
		}, 0f, 0.25f))
			.AppendCallback(delegate
			{
				m_JiHuoProgress.SetActivate(active: false);
				action?.Invoke();
			});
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
			rectTransform = UnityEngine.Object.Instantiate(m_LinePrefab, m_Lines);
		}
		rectTransform.SetActivate(active: true);
		UILineMatching orAddComponent = rectTransform.GetOrAddComponent<UILineMatching>();
		orAddComponent.SetStartPoint(startPos);
		orAddComponent.SetEndPoint(endPos);
		orAddComponent.Reset();
		m_CreatedLines.Add(rectTransform);
		return rectTransform;
	}

	public void OnClose()
	{
		base.gameObject.SetActivate(active: false);
		UnityEngine.Object.Destroy(base.gameObject);
	}
}
