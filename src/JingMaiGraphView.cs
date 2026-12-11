using System;
using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class JingMaiGraphView : SelectablePanelHolder
{
	public static JingMaiGraphView Instance;

	public GameObject m_JingMaiPanel;

	public GameObject m_WuZangPanel;

	public JingMaiGraphDetailView m_JingmaiGraphDetailView;

	public TextMeshProUGUI textXiuWei;

	public TextMeshProUGUI textGanWu;

	public GameObject gbYinYangYu;

	public GameObject gbCenter;

	private long yinyangYuEffectId = -1L;

	public UIItemGrid gridJingMaiGraph;

	public ScrollRect m_scrollView;

	public GameObject detailPartShowParent;

	public GameObject detailPartHideParent;

	public TextMeshProUGUI textZhenLiZhi;

	public GameObject gbTip;

	public JingmaiGraphQiguanView m_JingmaiGraphWuZangView;

	public JingMaiEditView m_JingmaiEditView;

	public JingMaiRenDuView m_JingmaiRenDuView;

	[HideInInspector]
	public bool mbWuZangViewOpen;

	private GameObject gb_HDRP;

	public bool yindao;

	public JingMaiYinDaoView yindaoView;

	private GameObject gbyindaoNode;

	public Button zhoutianBtn;

	private Vector2 moveDir;

	public float speed = 30f;

	public NpcEntity m_NpcEntity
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
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.JingMai);
	}

	private new void OnDisable()
	{
		base.OnDisable();
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.JingMai);
	}

	private new void Awake()
	{
		base.Awake();
		Instance = this;
	}

	private void OnDestroy()
	{
		Instance = null;
	}

	public void OnOpen()
	{
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.JingMai);
		AudioController.PlayBtn("system_jingmaikai");
		gbTip.SetActivate(active: false);
		ShowCenterEffect();
		mbWuZangViewOpen = false;
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
		MPEventManager instance2 = MPEventManager.Instance;
		instance2.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance2.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
		base.gameObject.SetActive(value: true);
		m_JingMaiPanel.SetActive(value: true);
		m_WuZangPanel.SetActive(value: false);
		m_JingmaiGraphDetailView.OnClose(mbUseAnim: false);
		m_JingmaiEditView.OnClose();
		m_JingmaiRenDuView.OnClose();
		RefreshView();
		gbyindaoNode = GetYinDaoNodeGb(30020);
		m_scrollView.verticalNormalizedPosition = 0.45f;
		m_scrollView.horizontalNormalizedPosition = 0.55f;
		gbYinYangYu.transform.localEulerAngles = Vector3.zero;
		gb_HDRP = GameObject.Find("HDRP");
		if (gb_HDRP != null && gb_HDRP.activeInHierarchy)
		{
			gb_HDRP.SetActive(value: false);
		}
		CheckSelectablePanel();
		Canvas component = m_JingmaiRenDuView.GetComponent<Canvas>();
		if ((bool)component)
		{
			component.sortingOrder = LearnViewNew.Instance.CanvasSorting + 3;
		}
		Canvas component2 = m_JingmaiEditView.GetComponent<Canvas>();
		if ((bool)component2)
		{
			component2.sortingOrder = LearnViewNew.Instance.CanvasSorting + 3;
		}
		Canvas component3 = m_JingmaiGraphWuZangView.GetComponent<Canvas>();
		if ((bool)component3)
		{
			component3.sortingOrder = LearnViewNew.Instance.CanvasSorting + 1;
		}
	}

	public bool ProcessEscKey()
	{
		if (m_JingmaiGraphDetailView.gameObject.activeSelf)
		{
			OnClickNullMaskDetail();
			return true;
		}
		if (m_JingmaiRenDuView.gameObject.activeSelf && m_JingmaiRenDuView.ProcessEscKey())
		{
			return true;
		}
		return false;
	}

	private GameObject GetYinDaoNodeGb(int nodeId)
	{
		List<UIItemSlot> itemSlots = gridJingMaiGraph.GetItemSlots();
		for (int i = 0; i < itemSlots.Count; i++)
		{
			JingMaiNodeItemSlot jingMaiNodeItemSlot = itemSlots[i] as JingMaiNodeItemSlot;
			if (!(jingMaiNodeItemSlot == null) && jingMaiNodeItemSlot.nodeInfo.nodeId == nodeId)
			{
				return jingMaiNodeItemSlot.gameObject;
			}
		}
		return null;
	}

	public void ShowCenterEffect()
	{
		yinyangYuEffectId = EffectManager.Instance.PlayEffect(this, "sfx_ui_yindao_juguang", gbCenter.gameObject, follow: false, gbCenter.transform.position, Quaternion.identity, Vector3.one, LayerManager.layerUI, -1f);
		EffectProxy effectProxy = EffectManager.Instance.GetEffectProxy(yinyangYuEffectId);
		if (effectProxy != null)
		{
			effectProxy.transform.SetParent(gbCenter.transform, worldPositionStays: true);
		}
	}

	public void RemoveCenterEffect()
	{
		EffectManager.Instance.RemoveEffect(yinyangYuEffectId);
		yinyangYuEffectId = -1L;
	}

	public void OpenYinDao()
	{
		if (m_NpcEntity == WorldManager.Instance.m_PlayerEntity && !WorldManager.Instance.m_PlayerEntity.m_Yindao.Contains(9))
		{
			m_scrollView.verticalNormalizedPosition = 1f;
			m_scrollView.horizontalNormalizedPosition = 0f;
			yindao = true;
			yindaoView.OnInit();
			yindaoView.AddUICanvas(gbyindaoNode);
			LearnViewNew.Instance.m_DisableEscClose = true;
			m_scrollView.enabled = false;
			yindaoView.transform.SetParent(base.transform, worldPositionStays: true);
			yindaoView.transform.SetAsLastSibling();
		}
	}

	public void CloseYinDao()
	{
		LearnViewNew.Instance.m_DisableEscClose = false;
		LearnViewNew.Instance.m_IsYingDao = false;
		yindao = false;
		m_scrollView.enabled = true;
		m_JingmaiEditView.scrollRect.vertical = true;
		m_JingmaiEditView.scrollRect.horizontal = true;
		LearnViewNew.Instance.OnClickClose();
	}

	private void Update()
	{
		gbYinYangYu.transform.localEulerAngles += new Vector3(0f, 0f, Time.unscaledDeltaTime * 6f);
		Move();
	}

	private void Move()
	{
		if (m_JingMaiPanel.activeSelf && LearnViewNew.Instance != null && !LearnViewNew.Instance.m_IsYingDao && WorldManager.Instance.IsShouBing() && WorldManager.Instance.m_PlayerInputAction != null)
		{
			moveDir = WorldManager.Instance.m_PlayerInputAction.UI.Scroll.ReadValue<Vector2>();
			if (moveDir.magnitude > 0f)
			{
				float x = moveDir.x;
				float y = moveDir.y;
				float value = m_scrollView.content.localPosition.x - x * speed;
				float value2 = m_scrollView.content.localPosition.y - y * speed;
				value = Mathf.Clamp(value, -1040f, 0f);
				value2 = Mathf.Clamp(value2, 0f, 671f);
				m_scrollView.content.localPosition = new Vector2(value, value2);
			}
		}
	}

	public void RefreshView(bool mbEventRefresh = false)
	{
		if (!base.gameObject.activeInHierarchy)
		{
			return;
		}
		textZhenLiZhi.SetLocalText((m_NpcEntity.m_GuanTongManager != null) ? m_NpcEntity.m_GuanTongManager.GetEditZhenLiValueShowString() : "");
		if (mbWuZangViewOpen)
		{
			m_JingmaiGraphWuZangView.RefreshNode();
			m_JingmaiGraphWuZangView.Refresh();
			m_JingmaiGraphWuZangView.SelectNode();
			textXiuWei.SetLocalText(LocalString.xiuwei2 + WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.XiuWei));
			textGanWu.SetLocalText(LocalString.ganwu + WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.GanWu));
			return;
		}
		if (m_JingmaiRenDuView != null && m_JingmaiRenDuView.gameObject.activeInHierarchy)
		{
			if (m_JingmaiRenDuView.gridJingMaiGraph == null)
			{
				return;
			}
			m_JingmaiRenDuView.RefreshView();
			if (mbEventRefresh)
			{
				m_JingmaiGraphDetailView.OnOpen(m_JingmaiRenDuView.gridJingMaiGraph.SelectItem);
			}
		}
		else
		{
			if (gridJingMaiGraph == null)
			{
				return;
			}
			if (mbEventRefresh)
			{
				m_JingmaiGraphDetailView.OnOpen(gridJingMaiGraph.SelectItem);
			}
			List<UIItemData> list = new List<UIItemData>();
			int itemSlotIndex = 0;
			bool flag = false;
			int num = 0;
			int nodeId = m_NpcEntity.m_JingMaiGraphMgr.GetNodeId(m_NpcEntity.m_JingMaiGraphMgr.curSelectedNodeGroup);
			foreach (JingMaiNodeInfo value in JingMai_graph.other6NodeInfoList.Values)
			{
				list.Add(value);
				if (!flag)
				{
					if (value.nodeId == nodeId)
					{
						itemSlotIndex = num;
						flag = true;
					}
					else
					{
						num++;
					}
				}
			}
			gridJingMaiGraph.AutoSelect = false;
			gridJingMaiGraph.DataProvider = list;
			if (flag)
			{
				gridJingMaiGraph.SelectItemSlot(itemSlotIndex);
			}
			if (gridJingMaiGraph.SelectItem == null)
			{
				gridJingMaiGraph.SelectItemSlot(18);
			}
			if (gridJingMaiGraph.SelectItem != null)
			{
				SelectablePanel selectablePanel = m_SelectablePanel;
				selectablePanel.ReCalcSelectables();
				selectablePanel.CurrentSelection(null);
				selectablePanel.FirstSelectable = gridJingMaiGraph;
				selectablePanel.OnFocus();
			}
		}
		textXiuWei.SetLocalText(LocalString.xiuwei2 + WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.XiuWei));
		textGanWu.SetLocalText(LocalString.ganwu + WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.GanWu));
		RefreshResource();
	}

	public void OnClose()
	{
		RemoveCenterEffect();
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
		base.gameObject.SetActivate(active: false);
		m_JingmaiGraphWuZangView.OnClose();
		m_JingmaiGraphDetailView.OnClose(mbUseAnim: false);
		m_JingmaiEditView.OnClose();
		m_JingmaiRenDuView.OnClose();
		gbTip.SetActivate(active: false);
		if (gb_HDRP != null && !gb_HDRP.activeInHierarchy)
		{
			gb_HDRP.SetActive(value: true);
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}

	protected bool OnMPEventHandler(MPEventArgs args)
	{
		switch (args.Type)
		{
		case MPETypes.UPDATE_JINGMAI_VIEW:
			RefreshView(mbEventRefresh: true);
			break;
		case MPETypes.ON_ClickAssisantXinfa:
		{
			long newxinfaId = (long)args.Params[0];
			m_JingmaiGraphDetailView.ChangeAndRefreshAssistantItem(newxinfaId);
			break;
		}
		}
		return true;
	}

	public void OnClickEdit()
	{
		CommonTipView commonTipView = FormManager.Instance.FindStack("CommonTipView") as CommonTipView;
		if (commonTipView != null)
		{
			commonTipView.CloseAllTips();
			commonTipView.Close();
		}
		m_JingMaiPanel.SetActive(value: false);
		gbTip.SetActivate(active: false);
		m_JingmaiGraphDetailView.OnClose(mbUseAnim: false);
		m_JingmaiEditView.OnOpen();
		yindaoView?.OnNext(9);
	}

	public void OnCloseEdit()
	{
		CommonTipView commonTipView = FormManager.Instance.FindStack("CommonTipView") as CommonTipView;
		if (commonTipView != null)
		{
			commonTipView.CloseAllTips();
			commonTipView.Close();
		}
		m_JingmaiEditView.OnClose();
		m_JingmaiGraphDetailView.OnClose(mbUseAnim: false);
		m_JingMaiPanel.SetActive(value: true);
		RefreshView();
		gbTip.SetActivate(active: false);
	}

	public void OnClickRenDu()
	{
		CommonTipView commonTipView = FormManager.Instance.FindStack("CommonTipView") as CommonTipView;
		if (commonTipView != null)
		{
			commonTipView.CloseAllTips();
			commonTipView.Close();
		}
		m_JingMaiPanel.SetActive(value: false);
		gbTip.SetActivate(active: false);
		m_JingmaiGraphDetailView.OnClose(mbUseAnim: false);
		m_JingmaiRenDuView.OnOpen();
		yindaoView?.OnNext(5, delegate
		{
			yindaoView.AddUICanvas(m_JingmaiRenDuView.centerXinFa);
		});
		m_JingmaiGraphDetailView.RefreshCenter();
	}

	public void OnCloseRenDu()
	{
		CommonTipView commonTipView = FormManager.Instance.FindStack("CommonTipView") as CommonTipView;
		if (commonTipView != null)
		{
			commonTipView.CloseAllTips();
			commonTipView.Close();
		}
		m_JingmaiRenDuView.OnClose();
		m_JingmaiGraphDetailView.OnClose(mbUseAnim: false);
		m_JingMaiPanel.SetActive(value: true);
		RefreshView();
		gbTip.SetActivate(active: false);
		yindaoView?.OnNext(8, delegate
		{
			yindaoView?.AddUICanvas(zhoutianBtn.gameObject);
		});
		m_JingmaiGraphDetailView.RefreshCenter();
	}

	public void OnClickWuZang()
	{
		CommonTipView commonTipView = FormManager.Instance.FindStack("CommonTipView") as CommonTipView;
		if (commonTipView != null)
		{
			commonTipView.CloseAllTips();
			commonTipView.Close();
		}
		m_JingmaiGraphDetailView.OnClose(mbUseAnim: false);
		mbWuZangViewOpen = true;
		m_JingmaiGraphWuZangView.OnOpen();
		m_JingMaiPanel.SetActive(value: false);
		gbTip.SetActivate(active: false);
	}

	public void OnCloseWuZang()
	{
		CommonTipView commonTipView = FormManager.Instance.FindStack("CommonTipView") as CommonTipView;
		if (commonTipView != null)
		{
			commonTipView.CloseAllTips();
			commonTipView.Close();
		}
		mbWuZangViewOpen = false;
		m_JingmaiGraphWuZangView.OnClose();
		m_JingmaiGraphDetailView.OnClose(mbUseAnim: false);
		m_JingMaiPanel.SetActive(value: true);
		RefreshView();
		gbTip.SetActivate(active: false);
	}

	public void OnClickNullMaskDetail()
	{
		bool flag = false;
		if (!flag)
		{
			CommonTipView commonTipView = FormManager.Instance.FindStack("CommonTipView") as CommonTipView;
			if (commonTipView != null && commonTipView.gbXinfaPart.activeInHierarchy)
			{
				commonTipView.CloseXinfaSelect();
				commonTipView.Close();
				flag = true;
			}
		}
		m_JingmaiGraphDetailView.CloseTiHuanHighlight();
		if (!flag)
		{
			m_JingmaiGraphDetailView.OnClose();
		}
		gbTip.SetActivate(active: false);
	}

	public void CloseAllSmallUI()
	{
		CommonTipView commonTipView = FormManager.Instance.FindStack("CommonTipView") as CommonTipView;
		if (commonTipView != null && commonTipView.gbXinfaPart.activeInHierarchy)
		{
			commonTipView.CloseXinfaSelect();
			commonTipView.Close();
		}
	}

	public void RefreshResource()
	{
		if (AppGame.Instance.m_MobileTest)
		{
			if (m_JingmaiGraphWuZangView.gameObject.activeInHierarchy)
			{
				m_JingmaiGraphWuZangView.RefreshResource();
			}
			else
			{
				LearnViewNew.Instance.RefreshResourceNum(AttriType.XiuWei);
			}
		}
	}

	public void OnClickShowTipBg()
	{
		AudioController.PlayBtn("system_tongyongdj");
		gbTip.SetActivate(!gbTip.activeInHierarchy);
	}
}
