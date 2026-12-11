using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class JingMaiGraphDetailView : SelectablePanelHolder
{
	public JingMaiGraphView m_JingMaiGraphView;

	public TextMeshProUGUI m_nameTitle;

	public TextMeshProUGUI m_nameTitleActive;

	public Image imageactive;

	public TextMeshProUGUI desc;

	public GameObject gbGuling;

	public GameObject gbFuling;

	public GameObject gbFulingNoHasItem;

	public GameObject gbFulingHasItem;

	public GameObject gbAnling;

	public GameObject gbAnlingNoHasItem;

	public GameObject gbAnlingHasItem;

	public GameObject gbCondition;

	public UIItemGrid grid_guling;

	public UIItemGrid grid_fuling;

	public UIItemGrid grid_anling;

	public UIItemGrid grid_condition;

	public TextMeshProUGUI m_CostXiuWei;

	public Button m_activationBtn;

	public Button m_xiLianBtn;

	public GameObject tipBtn;

	private JingMai_node jingMai_Node;

	private long xinfaIdNew;

	private long xinfaId;

	private long lastXinfaId;

	public long activeXiLianUseXinfaId;

	public GameObject gbXinfaTiHuanHighLightnohas;

	public GameObject gbXinfaTiHuanHighLighthas;

	public GameObject gbXinfaTiHuanHighLighthasAttri;

	public GameObject gbMiJuanTiHuanHighLightnohas;

	public GameObject gbMiJuanTiHuanHighLighthas;

	public GameObject gbMiJuanTiHuanHighLighthasAttri;

	private Item mijuanItemNew;

	private Item mijuanItem;

	public GameObject btnAddXinfa;

	public Image iconXinfa;

	public TextMeshProUGUI m_nameXinfa;

	public GameObject xinfaHasTip;

	public GameObject anlingAttriPart;

	public GameObject btnAdd;

	public Image bgImageMiJuan;

	public GameObject mijuanHasTip;

	public GameObject fulingAttriPart;

	public Image iconMiJuanBg;

	public Image iconMiJuan;

	public TextMeshProUGUI m_nameMiJuan;

	public UIItemGrid grid_MiJuanSub;

	private Vector2 anlingUnActiveLocPos = new Vector2(-124f, -669f);

	private Vector2 anlingActiveLocPos = new Vector2(-124f, -471f);

	private Vector2 fulingUnActiveLocPos = new Vector2(-124f, -857f);

	private Vector2 fulingActiveLocPos = new Vector2(-124f, -659f);

	private Vector2 anlingUnActiveLocPos_Mobile = new Vector2(-208f, -590f);

	private Vector2 anlingActiveLocPos_Mobile = new Vector2(-208f, -422f);

	private Vector2 fulingUnActiveLocPos_Mobile = new Vector2(-211f, -724f);

	private Vector2 fulingActiveLocPos_Mobile = new Vector2(-211f, -622f);

	public GameObject tihuanXinfaInfo;

	public Image tihuanXinfaIcon;

	public TextMeshProUGUI tihuanXinfaName;

	public GameObject tihuanMiJuanInfo;

	public Image tihuanMiJuanBg;

	public Image tihuanMiJuanIcon;

	public TextMeshProUGUI tihuanMiJuanName;

	public UIItemGrid tihuan_grid_fuling;

	public UIItemGrid tihuan_grid_MiJuanSub;

	public GameObject btnTiHuanXinfaNoHas;

	public GameObject btnTiHuanXinfaHas;

	public GameObject btnTiHuanXinfaAttri;

	public GameObject btnTiHuanMiJiNoHas;

	public GameObject btnTiHuanMiJiHas;

	public GameObject btnTiHuanMiJiAttri;

	public GameObject gbTipWuZangCuiLian;

	public RectTransform m_JiHuoProgressPanel;

	public RectTransform m_JiHuoProgress;

	public RectTransform m_JiHuoFail;

	public RectTransform m_JiHuoSuccess;

	public GameObject gb_SuccessTitle;

	public Image m_JiHuoBgIcon;

	public Image m_JiHuoTitleIcon;

	public TextMeshProUGUI m_SuccessName;

	public Material m_DissoveMat;

	private UIItemSlot curSelectedSlot;

	public GameObject center;

	public Button zhoutianBtn;

	private bool mbClosing;

	public GameObject choosePos;

	public GameObject gbXinfaPartPos;

	private Item oldItem;

	public bool mbChangedActiveState;

	private bool btnTiHuanXinfaNoHas_oldActive;

	private bool btnTiHuanXinfaHas_oldActive;

	private bool btnTiHuanXinfaAttri_oldActive;

	private bool btnTiHuanMiJiNoHas_oldActive;

	private bool btnTiHuanMiJiHas_oldActive;

	private bool btnTiHuanMiJiAttri_oldActive;

	private bool m_activationBtn_oldActive;

	private bool m_xiLianBtn_oldActive;

	private bool tipBtn_oldActive;

	private bool gbTipWuZangCuiLian_oldActive;

	private bool m_CostXiuWei_oldActive;

	private JingMaiGraphMgr targetJingMaiGraphMgr => targetNpcEntity.m_JingMaiGraphMgr;

	public NpcEntity targetNpcEntity => JingMaiGraphView.Instance.m_NpcEntity;

	private new void Awake()
	{
		base.Awake();
		m_JiHuoProgressPanel.SetActivate(active: false);
		m_JiHuoProgress.SetActivate(active: false);
		m_JiHuoFail.SetActivate(active: false);
		m_JiHuoSuccess.SetActivate(active: false);
		OnClickNullMaskXinfa();
		xinfaId = 0L;
		xinfaIdNew = 0L;
		activeXiLianUseXinfaId = 0L;
		mijuanItem = null;
		mijuanItemNew = null;
		mbClosing = false;
	}

	public override void OnDisable()
	{
		base.OnDisable();
		curSelectedSlot = null;
	}

	private void SetDep()
	{
		if (AppGame.Instance.m_MobileTest)
		{
			AppGame.Instance.StartCoroutine(WaitActive());
		}
	}

	private IEnumerator WaitActive()
	{
		Canvas canvas = base.transform.GetOrAddComponent<Canvas>();
		base.transform.GetOrAddComponent<GraphicRaycaster>();
		while (!base.gameObject.activeInHierarchy)
		{
			yield return null;
		}
		canvas.overrideSorting = true;
		canvas.sortingOrder = LearnViewNew.Instance.Depth + 4;
	}

	public void OnOpen(UIItemSlot selectedSlot)
	{
		oldItem = null;
		if (curSelectedSlot == selectedSlot)
		{
			return;
		}
		SetDep();
		gbTipWuZangCuiLian.gameObject.SetActive(value: false);
		ShowTiHuanXinfaInfo(mbShow: false, 0L);
		ShowTiHuanMiJuanInfo(mbShow: false);
		xinfaId = 0L;
		xinfaIdNew = 0L;
		activeXiLianUseXinfaId = 0L;
		mijuanItem = null;
		mijuanItemNew = null;
		int id = 0;
		curSelectedSlot = selectedSlot;
		JingMaiNodeItemSlot jingMaiNodeItemSlot = selectedSlot as JingMaiNodeItemSlot;
		if (jingMaiNodeItemSlot != null)
		{
			id = jingMaiNodeItemSlot.nodeInfo.nodeId;
		}
		JingMaiQiguanDetailItemSlot jingMaiQiguanDetailItemSlot = selectedSlot as JingMaiQiguanDetailItemSlot;
		if (jingMaiQiguanDetailItemSlot != null && jingMaiQiguanDetailItemSlot.itemData != null)
		{
			id = jingMaiQiguanDetailItemSlot.itemData.nodeId;
		}
		jingMai_Node = JingMai_node.GetInfoById(id);
		if (jingMai_Node == null)
		{
			return;
		}
		bool flag = targetJingMaiGraphMgr.IsNodeActive(jingMai_Node.id);
		bool flag2 = mbCanActive();
		bool mbShowAddXinfaAfterDoTween = false;
		if (!base.gameObject.activeInHierarchy || mbClosing)
		{
			mbShowAddXinfaAfterDoTween = true;
			base.gameObject.SetActive(value: true);
			GetComponent<RectTransform>().DOAnchorPosX(0f, 0.5f).SetUpdate(isIndependentUpdate: true).OnComplete(delegate
			{
				if (!m_JingMaiGraphView.yindao)
				{
					base.transform.SetParent(m_JingMaiGraphView.detailPartShowParent.transform, worldPositionStays: true);
					base.transform.SetAsLastSibling();
					if (mbShowAddXinfaAfterDoTween && targetJingMaiGraphMgr.GetWordEntryAdditionFromXinfa(jingMai_Node.id).Count > 0)
					{
						OnClickAddXinfa();
					}
				}
			});
		}
		m_nameTitle.SetLocalText(JingMai_node.GetNameStr(jingMai_Node.id));
		m_nameTitleActive.SetLocalText(JingMai_node.GetNameStr(jingMai_Node.id));
		imageactive.gameObject.SetActive(targetJingMaiGraphMgr.IsNodeActive(jingMai_Node.id));
		desc.SetLocalText(JingMai_node.GetDescStr(jingMai_Node.id));
		bool flag3 = true;
		gbGuling.gameObject.SetActive(flag3);
		gbAnling.gameObject.SetActive(value: true);
		gbFuling.gameObject.SetActive(value: true);
		if (flag)
		{
			List<WordEntryItem> list = new List<WordEntryItem>();
			list = ((!targetJingMaiGraphMgr.m_DirWordEntryAddition.ContainsKey(jingMai_Node.id)) ? targetJingMaiGraphMgr.GetWordEntry(jingMai_Node.id) : targetJingMaiGraphMgr.GetWordEntryAddition(jingMai_Node.id));
			gbFulingNoHasItem.gameObject.SetActive(list.Count <= 0);
			gbFulingHasItem.gameObject.SetActive(list.Count > 0);
			mijuanHasTip.SetActive(list.Count <= 0);
			fulingAttriPart.SetActivate(list.Count > 0);
			if (list.Count <= 0 && !AppGame.Instance.m_MobileTest)
			{
				bgImageMiJuan.GetComponent<RectTransform>().sizeDelta = new Vector2(753.15f, 125.34f);
			}
			if (flag)
			{
				grid_fuling.DataProvider = GetItemAttrDatas(list);
			}
			else
			{
				List<UIItemData> list2 = new List<UIItemData>();
				foreach (WordEntryItem item2 in list)
				{
					_ = item2;
					UIItemData item = new UIItemData();
					list2.Add(item);
				}
				grid_fuling.DataProvider = list2;
			}
			LayoutRebuilder.ForceRebuildLayoutImmediate(grid_fuling.GetComponent<RectTransform>());
		}
		else
		{
			gbFulingNoHasItem.gameObject.SetActive(value: true);
			gbFulingHasItem.gameObject.SetActive(value: false);
			if (!AppGame.Instance.m_MobileTest)
			{
				bgImageMiJuan.GetComponent<RectTransform>().sizeDelta = new Vector2(753.15f, 125.34f);
			}
		}
		if (flag3)
		{
			List<NodeAttriItemData> attri = targetJingMaiGraphMgr.GetAttri(jingMai_Node.id);
			grid_guling.DataProvider = GetItemAttrDatas(attri);
		}
		if (flag)
		{
			gbCondition.SetActive(value: false);
			gbAnling.GetComponent<RectTransform>().anchoredPosition = (AppGame.Instance.m_MobileTest ? anlingActiveLocPos_Mobile : anlingActiveLocPos);
			gbFuling.GetComponent<RectTransform>().anchoredPosition = (AppGame.Instance.m_MobileTest ? fulingActiveLocPos_Mobile : fulingActiveLocPos);
			List<WordEntryItem> wordEntryAdditionFromXinfa = targetJingMaiGraphMgr.GetWordEntryAdditionFromXinfa(jingMai_Node.id);
			gbAnlingNoHasItem.gameObject.SetActive(wordEntryAdditionFromXinfa.Count <= 0);
			gbAnlingHasItem.gameObject.SetActive(wordEntryAdditionFromXinfa.Count > 0);
			xinfaHasTip.SetActive(wordEntryAdditionFromXinfa.Count <= 0);
			anlingAttriPart.SetActivate(active: true);
			grid_anling.DataProvider = GetItemAttrDatas(wordEntryAdditionFromXinfa);
			if (wordEntryAdditionFromXinfa.Count > 0 && !mbShowAddXinfaAfterDoTween)
			{
				OnClickAddXinfa();
			}
		}
		else
		{
			gbCondition.SetActive(value: true);
			gbAnling.GetComponent<RectTransform>().anchoredPosition = (AppGame.Instance.m_MobileTest ? anlingUnActiveLocPos_Mobile : anlingUnActiveLocPos);
			gbFuling.GetComponent<RectTransform>().anchoredPosition = (AppGame.Instance.m_MobileTest ? fulingUnActiveLocPos_Mobile : fulingUnActiveLocPos);
			gbAnlingNoHasItem.gameObject.SetActive(value: true);
			gbAnlingHasItem.gameObject.SetActive(value: false);
		}
		if (!flag)
		{
			List<UIItemData> list3 = new List<UIItemData>();
			if (!m_JingMaiGraphView.mbWuZangViewOpen)
			{
				if (m_JingMaiGraphView.m_JingmaiRenDuView.gameObject.activeInHierarchy)
				{
					JingMaiActiveConditionItemData jingMaiActiveConditionItemData = new JingMaiActiveConditionItemData();
					jingMaiActiveConditionItemData.fixStr = LocalString.active6jingmais;
					list3.Add(jingMaiActiveConditionItemData);
				}
				for (int num = 0; num < jingMaiNodeItemSlot.nodeInfo.parentList.Count; num++)
				{
					JingMaiActiveConditionItemData jingMaiActiveConditionItemData2 = new JingMaiActiveConditionItemData();
					jingMaiActiveConditionItemData2.jingmaiNodeId = JingMai_node.GetInfoLevelOne(jingMaiNodeItemSlot.nodeInfo.parentList[num].nodeGroupId).id;
					jingMaiActiveConditionItemData2.jingmaiGroupId = jingMaiNodeItemSlot.nodeInfo.parentList[num].nodeGroupId;
					list3.Add(jingMaiActiveConditionItemData2);
				}
				for (int num2 = 0; num2 < jingMai_Node.activeConditionNodeIdList.Count; num2++)
				{
					JingMaiActiveConditionItemData jingMaiActiveConditionItemData3 = new JingMaiActiveConditionItemData();
					jingMaiActiveConditionItemData3.jingmaiNodeId = jingMai_Node.id;
					jingMaiActiveConditionItemData3.jingmaiGroupId = jingMai_Node.group;
					list3.Add(jingMaiActiveConditionItemData3);
				}
				grid_condition.DataProvider = list3;
			}
			else
			{
				JingMaiActiveConditionItemData jingMaiActiveConditionItemData4 = new JingMaiActiveConditionItemData();
				jingMaiActiveConditionItemData4.jingmaiNodeId = jingMai_Node.id;
				jingMaiActiveConditionItemData4.jingmaiGroupId = jingMai_Node.group;
				jingMaiActiveConditionItemData4.itemId = 0;
				list3.Add(jingMaiActiveConditionItemData4);
				if (Tools.IsStrAvailable(jingMai_Node.strActiveConditionWuZang))
				{
					string[] array = jingMai_Node.strActiveConditionWuZang.Split('&');
					for (int num3 = 0; num3 < array.Length; num3++)
					{
						string[] array2 = array[num3].Split('|');
						for (int num4 = 0; num4 < array2.Length; num4++)
						{
							JingMaiActiveConditionItemData jingMaiActiveConditionItemData5 = new JingMaiActiveConditionItemData();
							jingMaiActiveConditionItemData5.jingmaiNodeId = jingMai_Node.id;
							jingMaiActiveConditionItemData5.jingmaiGroupId = jingMai_Node.group;
							jingMaiActiveConditionItemData5.itemId = int.Parse(array2[num4]);
							list3.Add(jingMaiActiveConditionItemData5);
						}
					}
				}
				grid_condition.DataProvider = list3;
			}
		}
		if (!m_JingMaiGraphView.mbWuZangViewOpen)
		{
			if (JingMai_node_pos.GetInfoById(jingMai_Node.group) != null)
			{
				if (!flag)
				{
					m_CostXiuWei.gameObject.SetActive(value: true);
					m_CostXiuWei.SetLocalText(LocalString.needxiuwei + targetJingMaiGraphMgr.GetNeedXiuWei(jingMai_Node.id, activeXiLianUseXinfaId));
					m_activationBtn.gameObject.SetActive(value: true);
					m_xiLianBtn.gameObject.SetActive(value: false);
					if (targetJingMaiGraphMgr.IsRenDuNode(jingMai_Node.id))
					{
						m_activationBtn.interactable = flag2 && targetJingMaiGraphMgr.GetNodeActiveCount(JingMaiBigType.JINGMAI_NORMAl) >= JingMai_graph.other6NodeInfoList.Count;
					}
					else
					{
						m_activationBtn.interactable = flag2;
					}
					tipBtn.SetActive(!m_activationBtn.interactable);
				}
				else
				{
					m_CostXiuWei.gameObject.SetActive(value: true);
					m_CostXiuWei.SetLocalText(LocalString.needxiuwei + JingMai_node.GetXiLianNeedXiuWei(jingMai_Node.id, activeXiLianUseXinfaId));
					m_activationBtn.gameObject.SetActive(value: false);
					m_xiLianBtn.gameObject.SetActive(value: true);
					m_xiLianBtn.interactable = mbCanXiLian();
					tipBtn.SetActive(!m_xiLianBtn.interactable);
				}
			}
		}
		else if (!flag)
		{
			m_CostXiuWei.gameObject.SetActive(value: true);
			m_CostXiuWei.SetLocalText(LocalString.needxiuwei + targetJingMaiGraphMgr.GetNeedXiuWei(jingMai_Node.id, activeXiLianUseXinfaId));
			m_activationBtn.gameObject.SetActive(value: true);
			m_activationBtn.interactable = flag2 && targetJingMaiGraphMgr.GetNodeActiveCount(JingMaiBigType.JINGMAI_NORMAl) >= JingMai_graph.other6NodeInfoList.Count + JingMai_graph.renduNodeInfoList.Count;
			m_xiLianBtn.gameObject.SetActive(value: false);
			tipBtn.SetActive(!m_activationBtn.interactable);
		}
		else
		{
			m_CostXiuWei.gameObject.SetActive(value: true);
			m_CostXiuWei.SetLocalText(LocalString.needxiuwei + JingMai_node.GetXiLianNeedXiuWei(jingMai_Node.id, activeXiLianUseXinfaId));
			m_activationBtn.gameObject.SetActive(value: false);
			m_xiLianBtn.gameObject.SetActive(value: true);
			m_xiLianBtn.interactable = mbCanXiLian();
			tipBtn.SetActive(!m_xiLianBtn.interactable);
		}
		RefreshWuZangCuiLianDetail();
		CheckSelectableSel();
	}

	private void CheckSelectableSel()
	{
		m_SelectablePanel.CurrentSelection(null);
		m_SelectablePanel.FirstSelectable = (m_activationBtn.gameObject.activeSelf ? m_activationBtn : m_xiLianBtn);
		m_SelectablePanel.OnFocus();
	}

	private void RefreshConditionAssisant()
	{
	}

	public void CloseTiHuanHighlight()
	{
		gbXinfaTiHuanHighLightnohas.SetActive(value: false);
		gbXinfaTiHuanHighLighthas.SetActive(value: false);
		gbXinfaTiHuanHighLighthasAttri.SetActive(value: false);
		gbMiJuanTiHuanHighLightnohas.SetActive(value: false);
		gbMiJuanTiHuanHighLighthas.SetActive(value: false);
		gbMiJuanTiHuanHighLighthasAttri.SetActive(value: false);
		if (CommonTipView.Instance != null)
		{
			CommonTipView.Instance.m_jingMaiGraphDetailView = null;
		}
	}

	public void OnClose(bool mbUseAnim = true)
	{
		if (!base.gameObject.activeInHierarchy)
		{
			return;
		}
		mbClosing = true;
		CloseTiHuanHighlight();
		CommonTipView commonTipView = FormManager.Instance.FindStack("CommonTipView") as CommonTipView;
		if (commonTipView != null)
		{
			commonTipView.CloseAllTips();
			commonTipView.Close();
		}
		if (!m_JingMaiGraphView.yindao && !m_JingMaiGraphView.yindaoView.gameObject.activeInHierarchy)
		{
			base.transform.SetParent(m_JingMaiGraphView.detailPartHideParent.transform, worldPositionStays: true);
			base.transform.SetAsLastSibling();
		}
		if (mbUseAnim)
		{
			RectTransform component = GetComponent<RectTransform>();
			component.DOAnchorPosX(0f - component.rect.width, 0.5f).SetUpdate(isIndependentUpdate: true).OnComplete(delegate
			{
				base.gameObject.SetActive(value: false);
				mbClosing = false;
			});
		}
		else
		{
			base.gameObject.SetActive(value: false);
			mbClosing = false;
		}
	}

	private List<UIItemData> GetItemAttrDatas(List<NodeAttriItemData> JingMaiAttriItemDatas)
	{
		List<UIItemData> list = new List<UIItemData>();
		foreach (NodeAttriItemData JingMaiAttriItemData in JingMaiAttriItemDatas)
		{
			list.Add(JingMaiAttriItemData);
		}
		return list;
	}

	private List<UIItemData> GetItemAttrDatas(List<WordEntryItem> JingMaiAttriItemDatas)
	{
		List<UIItemData> list = new List<UIItemData>();
		foreach (WordEntryItem JingMaiAttriItemData in JingMaiAttriItemDatas)
		{
			list.Add(JingMaiAttriItemData);
		}
		return list;
	}

	public void OnClickActive()
	{
		if (jingMai_Node == null)
		{
			return;
		}
		m_JingMaiGraphView.CloseAllSmallUI();
		AudioController.PlayBtn("system_jingmaijihuo");
		ShowJiHuoProgress(mbXiLian: false, 2f, 0f, delegate
		{
			OnJiHuoAnimFinish(mbXiLian: false);
			m_JingMaiGraphView.yindaoView?.OnNext(4, delegate
			{
				m_JingMaiGraphView.yindaoView?.AddUICanvas(center);
			});
			oldItem = null;
		});
	}

	public void RefreshCenter()
	{
		Canvas component = center.GetComponent<Canvas>();
		if (component != null)
		{
			component.overrideSorting = false;
		}
	}

	private void RefreshFuLingAndGuLing(bool mbXiLian)
	{
		if (mbXiLian)
		{
			if (mijuanItem != null)
			{
				targetJingMaiGraphMgr.CleanWordEntry(jingMai_Node.id);
				targetJingMaiGraphMgr.CleanWordEntryAddition(jingMai_Node.id);
				targetJingMaiGraphMgr.CreateWordEntryAddition(jingMai_Node.id, new List<Item> { mijuanItem });
			}
			if (xinfaId != 0L)
			{
				targetJingMaiGraphMgr.CreateWordEntryAdditionFromXinfa(jingMai_Node.id, xinfaId);
			}
		}
		else
		{
			if (mijuanItem != null)
			{
				targetJingMaiGraphMgr.CreateWordEntryAddition(jingMai_Node.id, new List<Item> { mijuanItem });
			}
			else
			{
				targetJingMaiGraphMgr.CreateOrWashWordEntry(jingMai_Node.id);
			}
			if (xinfaId != 0L)
			{
				targetJingMaiGraphMgr.CreateWordEntryAdditionFromXinfa(jingMai_Node.id, xinfaId);
			}
		}
		targetNpcEntity.m_WordEntryManager.ReCalWordEntry();
	}

	private void UseAssisantItems()
	{
		if (mijuanItem != null)
		{
			WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(mijuanItem, 1);
			ItemPrototype itemPro = mijuanItem.GetItemPro();
			if (itemPro == null)
			{
				return;
			}
			itemPro.ParseNeedItems();
			if (itemPro.needItems != null)
			{
				for (int i = 0; i < itemPro.needItems.Count; i++)
				{
					MiJuanSubItemData miJuanSubItemData = itemPro.needItems[i];
					if (ItemPrototype.GetItemPrototype(miJuanSubItemData.itemId) != null && miJuanSubItemData.itemNeedCount > 0)
					{
						WorldManager.Instance.m_PlayerEntity.m_itemStorage.RemoveItem(miJuanSubItemData.itemId, miJuanSubItemData.itemNeedCount);
					}
				}
			}
		}
		xinfaId = 0L;
		xinfaIdNew = 0L;
		activeXiLianUseXinfaId = 0L;
		mijuanItem = null;
		mijuanItemNew = null;
	}

	public void OnClickXiLian()
	{
		if (jingMai_Node != null)
		{
			if (mijuanItemNew != null)
			{
				mijuanItem = mijuanItemNew;
			}
			if (xinfaIdNew != 0L)
			{
				xinfaId = xinfaIdNew;
				xinfaIdNew = 0L;
				lastXinfaId = xinfaId;
				activeXiLianUseXinfaId = xinfaId;
			}
			m_JingMaiGraphView.CloseAllSmallUI();
			ShowTiHuanXinfaInfo(mbShow: false, 0L);
			ShowTiHuanMiJuanInfo(mbShow: false);
			AudioController.PlayBtn("system_jingmaijihuo");
			ShowJiHuoProgress(mbXiLian: true, 1f, 0f, delegate
			{
				oldItem = null;
				OnJiHuoAnimFinish(mbXiLian: true);
			});
		}
	}

	public void ChangeAndRefreshAssistantItem(long newxinfaId)
	{
		OnClickNullMaskXinfa();
		if (!targetJingMaiGraphMgr.IsNodeActive(jingMai_Node.id) || gbAnlingNoHasItem.activeInHierarchy || xinfaHasTip.activeInHierarchy)
		{
			xinfaId = newxinfaId;
			lastXinfaId = xinfaId;
			activeXiLianUseXinfaId = xinfaId;
			SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(xinfaId);
			gbAnlingNoHasItem.SetActivate(spellProtype == null);
			gbAnlingHasItem.SetActivate(spellProtype != null);
			if (spellProtype != null)
			{
				xinfaHasTip.SetActive(value: true);
				anlingAttriPart.SetActivate(active: false);
				m_nameXinfa.SetLocalText(SpellPrototype.GetNameStr(xinfaId));
				iconXinfa.sprite = Tools.GetIconSprite(IconType.IT_SPELL, spellProtype.icon);
				m_JingMaiGraphView.yindaoView?.OnNext(3, delegate
				{
					m_JingMaiGraphView.yindaoView?.AddUICanvas(m_activationBtn.gameObject);
				});
			}
			if (m_xiLianBtn.gameObject.activeInHierarchy)
			{
				m_xiLianBtn.interactable = mbCanXiLian(mijuanItemNew != null);
				tipBtn.SetActive(!m_xiLianBtn.interactable);
			}
			else if (m_activationBtn.gameObject.activeInHierarchy)
			{
				m_activationBtn.interactable = mbCanActive();
				tipBtn.SetActive(!m_activationBtn.interactable);
			}
		}
		else
		{
			ShowTiHuanXinfaInfo(mbShow: true, newxinfaId);
			if (m_xiLianBtn.gameObject.activeInHierarchy)
			{
				m_xiLianBtn.interactable = mbCanXiLian(mbUseNew: true);
				tipBtn.SetActive(!m_xiLianBtn.interactable);
			}
			else if (m_activationBtn.gameObject.activeInHierarchy)
			{
				m_activationBtn.interactable = mbCanActive();
				tipBtn.SetActive(!m_activationBtn.interactable);
			}
		}
		RefreshCostXiuWei();
	}

	public void RefreshCostXiuWei()
	{
		bool flag = targetJingMaiGraphMgr.IsNodeActive(jingMai_Node.id);
		if (!m_JingMaiGraphView.mbWuZangViewOpen)
		{
			if (JingMai_node_pos.GetInfoById(jingMai_Node.group) != null)
			{
				if (!flag)
				{
					m_CostXiuWei.gameObject.SetActive(value: true);
					m_CostXiuWei.SetLocalText(LocalString.needxiuwei + targetJingMaiGraphMgr.GetNeedXiuWei(jingMai_Node.id, activeXiLianUseXinfaId));
				}
				else
				{
					m_CostXiuWei.gameObject.SetActive(value: true);
					m_CostXiuWei.SetLocalText(LocalString.needxiuwei + JingMai_node.GetXiLianNeedXiuWei(jingMai_Node.id, activeXiLianUseXinfaId));
				}
			}
		}
		else if (!flag)
		{
			m_CostXiuWei.gameObject.SetActive(value: true);
			m_CostXiuWei.SetLocalText(LocalString.needxiuwei + targetJingMaiGraphMgr.GetNeedXiuWei(jingMai_Node.id, activeXiLianUseXinfaId));
		}
		else
		{
			m_CostXiuWei.gameObject.SetActive(value: true);
			m_CostXiuWei.SetLocalText(LocalString.needxiuwei + JingMai_node.GetXiLianNeedXiuWei(jingMai_Node.id, activeXiLianUseXinfaId));
		}
	}

	public void ChangeAndRefreshAssistantItem(Item newItem)
	{
		if (!targetJingMaiGraphMgr.IsNodeActive(jingMai_Node.id) || gbFulingNoHasItem.activeInHierarchy || mijuanHasTip.activeInHierarchy)
		{
			mijuanItem = newItem;
			mijuanItemNew = newItem;
			gbFulingNoHasItem.gameObject.SetActive(newItem == null);
			gbFulingHasItem.gameObject.SetActive(newItem != null);
			List<UIItemData> list = new List<UIItemData>();
			if (newItem != null)
			{
				mijuanHasTip.SetActive(value: true);
				fulingAttriPart.SetActivate(active: false);
				ItemPrototype itemPro = newItem.GetItemPro();
				if (itemPro == null)
				{
					return;
				}
				iconMiJuanBg.gameObject.SetActive(value: true);
				iconMiJuanBg.GetComponent<Image>().sprite = newItem.IconBGNotEquip_NOS();
				iconMiJuan.sprite = Tools.GetIconSprite(IconType.IT_ITEM, itemPro.icon);
				m_nameMiJuan.SetLocalText(newItem.Name_NOS);
				itemPro.ParseNeedItems();
				if (itemPro.needItems != null)
				{
					for (int i = 0; i < itemPro.needItems.Count; i++)
					{
						MiJuanSubItemData miJuanSubItemData = itemPro.needItems[i];
						if (ItemPrototype.GetItemPrototype(miJuanSubItemData.itemId) != null && miJuanSubItemData.itemNeedCount > 0)
						{
							list.Add(miJuanSubItemData);
							WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(miJuanSubItemData.itemId);
							_ = miJuanSubItemData.itemNeedCount;
						}
					}
				}
			}
			grid_MiJuanSub.DataProvider = list;
			if (!AppGame.Instance.m_MobileTest)
			{
				if (list.Count < 2)
				{
					bgImageMiJuan.GetComponent<RectTransform>().sizeDelta = new Vector2(753.15f, 125.34f);
				}
				else if (list.Count == 2)
				{
					bgImageMiJuan.GetComponent<RectTransform>().sizeDelta = new Vector2(753.15f, 194f);
				}
			}
			if (m_xiLianBtn.gameObject.activeInHierarchy)
			{
				m_xiLianBtn.interactable = mbCanXiLian();
				tipBtn.SetActive(!m_xiLianBtn.interactable);
			}
			else if (m_activationBtn.gameObject.activeInHierarchy)
			{
				m_activationBtn.interactable = mbCanActive();
				tipBtn.SetActive(!m_activationBtn.interactable);
			}
		}
		else
		{
			ShowTiHuanMiJuanInfo(mbShow: true, newItem);
			if (m_xiLianBtn.gameObject.activeInHierarchy)
			{
				m_xiLianBtn.interactable = mbCanXiLian(mbUseNew: true);
				tipBtn.SetActive(!m_xiLianBtn.interactable);
			}
			else if (m_activationBtn.gameObject.activeInHierarchy)
			{
				m_activationBtn.interactable = mbCanActive();
				tipBtn.SetActive(!m_activationBtn.interactable);
			}
		}
	}

	private void ShowJiHuoProgress(bool mbXiLian, float time, float waitTime, Action action)
	{
		MainViewSettings.X_Instance?.SetDisableInput(dis: true);
		m_JiHuoProgressPanel.SetActivate(active: true);
		m_JiHuoProgress.SetActivate(active: true);
		m_JiHuoSuccess.SetActivate(active: false);
		m_JiHuoFail.SetActivate(active: false);
		if (!m_JingMaiGraphView.mbWuZangViewOpen)
		{
			if (!mbXiLian)
			{
				m_JiHuoBgIcon.sprite = Tools.GetIconSprite(IconType.IT_COMMONTIP, "bg_active_jingmai");
				m_JiHuoTitleIcon.sprite = Tools.GetIconSprite(IconType.IT_COMMONTIP, "title_active_jingjiejingmai");
			}
			else
			{
				m_JiHuoBgIcon.sprite = Tools.GetIconSprite(IconType.IT_COMMONTIP, "bg_xilian_jingmai");
				m_JiHuoTitleIcon.sprite = Tools.GetIconSprite(IconType.IT_COMMONTIP, "title_xilian");
			}
		}
		else if (!mbXiLian)
		{
			m_JiHuoBgIcon.sprite = Tools.GetIconSprite(IconType.IT_COMMONTIP, "bg_active_jingmai");
			m_JiHuoTitleIcon.sprite = Tools.GetIconSprite(IconType.IT_COMMONTIP, "title_active_jingjiejingmai");
		}
		else
		{
			m_JiHuoBgIcon.sprite = Tools.GetIconSprite(IconType.IT_COMMONTIP, "bg_xilian_wuzang");
			m_JiHuoTitleIcon.sprite = Tools.GetIconSprite(IconType.IT_COMMONTIP, "title_xilian");
		}
		Image progress = m_JiHuoProgress.FindChildCustom<Image>("progress");
		progress.fillAmount = 0f;
		CanvasGroup progressCg = m_JiHuoProgress.GetOrAddComponent<CanvasGroup>();
		m_JiHuoSuccess.GetOrAddComponent<CanvasGroup>();
		m_JiHuoFail.GetOrAddComponent<CanvasGroup>();
		m_JiHuoProgress.localScale = Vector3.one;
		progressCg.alpha = 0f;
		Sequence s = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		if (waitTime > 0f)
		{
			s.AppendInterval(waitTime);
		}
		s.Append(DOTween.To(() => 0f, delegate(float v)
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

	private void ShowActiveAnim(Action action)
	{
		Sequence s = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		m_activationBtn.interactable = false;
		foreach (Graphic graphic in gbCondition.GetComponentsInChildren<Graphic>().ToList())
		{
			if (graphic.GetComponent<TMP_SubMeshUI>() != null)
			{
				continue;
			}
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
			gbCondition.SetActivate(active: false);
			Sequence m_SequenceXinfaMiJuan = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
			m_SequenceXinfaMiJuan.Join(DOTween.To(() => 0f, delegate(float v)
			{
				gbAnling.GetComponent<RectTransform>().anchoredPosition = Vector2.Lerp(anlingUnActiveLocPos, anlingActiveLocPos, v);
			}, 1f, 0.15f));
			m_SequenceXinfaMiJuan.Join(DOTween.To(() => 0f, delegate(float v)
			{
				gbFuling.GetComponent<RectTransform>().anchoredPosition = Vector2.Lerp(fulingUnActiveLocPos, fulingActiveLocPos, v);
			}, 1f, 0.15f));
			m_SequenceXinfaMiJuan.AppendCallback(delegate
			{
				m_SequenceXinfaMiJuan = null;
			});
			m_SequenceXinfaMiJuan.PlayForward();
		});
		bool flag = targetJingMaiGraphMgr.IsNodeActive(jingMai_Node.id);
		List<WordEntryItem> list = new List<WordEntryItem>();
		if (flag)
		{
			list = ((!targetJingMaiGraphMgr.m_DirWordEntryAddition.ContainsKey(jingMai_Node.id)) ? targetJingMaiGraphMgr.GetWordEntry(jingMai_Node.id) : targetJingMaiGraphMgr.GetWordEntryAddition(jingMai_Node.id));
			if (flag)
			{
				grid_fuling.DataProvider = GetItemAttrDatas(list);
			}
			else
			{
				List<UIItemData> list2 = new List<UIItemData>();
				foreach (WordEntryItem item2 in list)
				{
					_ = item2;
					UIItemData item = new UIItemData();
					list2.Add(item);
				}
				grid_fuling.DataProvider = list2;
			}
		}
		Sequence m_SequenceTempNew = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		if (list.Count > 0)
		{
			gbFuling.gameObject.SetActive(list.Count > 0);
			if (list.Count > 0)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(grid_fuling.GetComponent<RectTransform>());
				foreach (UIItemSlot itemSlot in grid_fuling.GetItemSlots())
				{
					if (!(itemSlot == null) && !(itemSlot.GetComponent<TMP_SubMeshUI>() != null))
					{
						RectTransform childRect = itemSlot.GetComponent<RectTransform>();
						CanvasGroup canvasGroup = childRect.GetOrAddComponent<CanvasGroup>();
						canvasGroup.alpha = 0f;
						Vector2 originPos = childRect.anchoredPosition;
						Vector2 fromPos = childRect.anchoredPosition + Vector2.right * 270f / 2f;
						m_SequenceTempNew.Join(DOTween.To(() => 0f, delegate(float v)
						{
							childRect.anchoredPosition = Vector2.Lerp(fromPos, originPos, v);
						}, 1f, 0.15f));
						m_SequenceTempNew.Join(DOTween.To(() => 0f, delegate(float v)
						{
							canvasGroup.alpha = v;
						}, 1f, 0.15f));
						m_SequenceTempNew.AppendInterval(0.1f);
					}
				}
			}
		}
		else
		{
			gbFuling.gameObject.SetActive(list.Count > 0);
			if (list.Count > 0)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(grid_fuling.GetComponent<RectTransform>());
				foreach (UIItemSlot itemSlot2 in grid_fuling.GetItemSlots())
				{
					if (!(itemSlot2 == null) && !(itemSlot2.GetComponent<TMP_SubMeshUI>() != null))
					{
						RectTransform childRect2 = itemSlot2.GetComponent<RectTransform>();
						CanvasGroup canvasGroup2 = childRect2.GetOrAddComponent<CanvasGroup>();
						canvasGroup2.alpha = 0f;
						Vector2 originPos2 = childRect2.anchoredPosition;
						Vector2 fromPos2 = childRect2.anchoredPosition + Vector2.right * 270f / 2f;
						m_SequenceTempNew.Join(DOTween.To(() => 0f, delegate(float v)
						{
							childRect2.anchoredPosition = Vector2.Lerp(fromPos2, originPos2, v);
						}, 1f, 0.15f));
						m_SequenceTempNew.Join(DOTween.To(() => 0f, delegate(float v)
						{
							canvasGroup2.alpha = v;
						}, 1f, 0.15f));
						m_SequenceTempNew.AppendInterval(0.1f);
					}
				}
			}
		}
		m_SequenceTempNew.AppendCallback(delegate
		{
			m_SequenceTempNew = null;
			m_activationBtn.interactable = mbCanActive();
			tipBtn.SetActive(!m_activationBtn.interactable);
			action?.Invoke();
		});
		m_SequenceTempNew.PlayForward();
	}

	private void ShowFuLingAnim(Action action)
	{
		Sequence m_SequenceTemp = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		bool flag = targetJingMaiGraphMgr.IsNodeActive(jingMai_Node.id);
		List<WordEntryItem> list = new List<WordEntryItem>();
		if (flag)
		{
			list = ((!targetJingMaiGraphMgr.m_DirWordEntryAddition.ContainsKey(jingMai_Node.id)) ? targetJingMaiGraphMgr.GetWordEntry(jingMai_Node.id) : targetJingMaiGraphMgr.GetWordEntryAddition(jingMai_Node.id));
			if (flag)
			{
				grid_fuling.DataProvider = GetItemAttrDatas(list);
			}
			else
			{
				List<UIItemData> list2 = new List<UIItemData>();
				foreach (WordEntryItem item2 in list)
				{
					_ = item2;
					UIItemData item = new UIItemData();
					list2.Add(item);
				}
				grid_fuling.DataProvider = list2;
			}
		}
		gbFuling.gameObject.SetActive(list.Count > 0);
		if (list.Count > 0)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(grid_fuling.GetComponent<RectTransform>());
			foreach (UIItemSlot itemSlot in grid_fuling.GetItemSlots())
			{
				if (!(itemSlot == null) && !(itemSlot.GetComponent<TMP_SubMeshUI>() != null))
				{
					RectTransform childRect = itemSlot.GetComponent<RectTransform>();
					CanvasGroup canvasGroup = childRect.GetOrAddComponent<CanvasGroup>();
					canvasGroup.alpha = 0f;
					Vector2 originPos = childRect.anchoredPosition;
					Vector2 fromPos = childRect.anchoredPosition + Vector2.right * 270f / 2f;
					m_SequenceTemp.Join(DOTween.To(() => 0f, delegate(float v)
					{
						childRect.anchoredPosition = Vector2.Lerp(fromPos, originPos, v);
					}, 1f, 0.15f));
					m_SequenceTemp.Join(DOTween.To(() => 0f, delegate(float v)
					{
						canvasGroup.alpha = v;
					}, 1f, 0.15f));
					m_SequenceTemp.AppendInterval(0.1f);
				}
			}
		}
		List<NodeAttriItemData> attri = targetJingMaiGraphMgr.GetAttri(jingMai_Node.id);
		grid_guling.DataProvider = GetItemAttrDatas(attri);
		m_SequenceTemp.AppendCallback(delegate
		{
			m_SequenceTemp = null;
			action?.Invoke();
		});
		m_SequenceTemp.PlayForward();
	}

	private void OnJiHuoAnimFinish(bool mbXiLian)
	{
		DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		if (mbXiLian)
		{
			AudioController.PlayBtn("system_jingmaijhcg");
			m_SuccessName.SetLocalText(LocalString.livingType_9);
			gb_SuccessTitle.SetActive(value: false);
			CanvasGroup successCg = m_JiHuoSuccess.GetOrAddComponent<CanvasGroup>();
			m_JiHuoSuccess.SetActivate(active: true);
			m_JiHuoFail.SetActivate(active: false);
			successCg.alpha = 0f;
			m_JiHuoSuccess.localScale = Vector3.zero;
			DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => 0f, delegate(float v)
			{
				successCg.alpha = v;
			}, 1f, 0.25f))
				.Join(DOTween.To(() => 0f, delegate(float v)
				{
					m_JiHuoSuccess.localScale = Vector3.one * v;
				}, 1f, 0.25f))
				.AppendInterval(0.5f)
				.AppendCallback(delegate
				{
					if (mijuanItem != null)
					{
						mijuanHasTip.SetActive(value: false);
						fulingAttriPart.SetActivate(active: true);
					}
					if (xinfaId != 0L)
					{
						xinfaHasTip.SetActive(value: false);
						anlingAttriPart.SetActivate(active: true);
					}
					RefreshFuLingAndGuLing(mbXiLian);
					if (mijuanItem != null)
					{
						ShowFuLingAnim(delegate
						{
							switch ((JingMaiBigType)jingMai_Node.type)
							{
							case JingMaiBigType.JINGMAI_NORMAl:
								if (m_JingMaiGraphView.m_JingmaiRenDuView != null && m_JingMaiGraphView.m_JingmaiRenDuView.gameObject.activeInHierarchy)
								{
									curSelectedSlot = null;
									OnOpen(m_JingMaiGraphView.m_JingmaiRenDuView.gridJingMaiGraph.SelectItem);
								}
								else
								{
									curSelectedSlot = null;
									OnOpen(m_JingMaiGraphView.gridJingMaiGraph.SelectItem);
								}
								break;
							case JingMaiBigType.JINGMAI_WUZANG:
								curSelectedSlot = null;
								OnOpen(m_JingMaiGraphView.m_JingmaiGraphWuZangView.m_selectedNodeDetail);
								break;
							}
							m_JiHuoProgressPanel.SetActivate(active: false);
						});
					}
					else
					{
						switch ((JingMaiBigType)jingMai_Node.type)
						{
						case JingMaiBigType.JINGMAI_NORMAl:
							if (m_JingMaiGraphView.m_JingmaiRenDuView != null && m_JingMaiGraphView.m_JingmaiRenDuView.gameObject.activeInHierarchy)
							{
								curSelectedSlot = null;
								OnOpen(m_JingMaiGraphView.m_JingmaiRenDuView.gridJingMaiGraph.SelectItem);
							}
							else
							{
								curSelectedSlot = null;
								OnOpen(m_JingMaiGraphView.gridJingMaiGraph.SelectItem);
							}
							break;
						case JingMaiBigType.JINGMAI_WUZANG:
							curSelectedSlot = null;
							OnOpen(m_JingMaiGraphView.m_JingmaiGraphWuZangView.m_selectedNodeDetail);
							break;
						}
						m_JiHuoProgressPanel.SetActivate(active: false);
					}
					UseAssisantItems();
					WorldManager.Instance.m_PlayerEntity.m_AttriManager.ModAttriField(AttriType.XiuWei, -JingMai_node.GetXiLianNeedXiuWei(jingMai_Node.id, activeXiLianUseXinfaId, mbCalConsumeReduce: false), mbShowMsg: false);
					WorldManager.Instance.m_PlayerEntity.m_AttriManager.SetDirty(0);
					m_JingMaiGraphView.textXiuWei.SetLocalText(LocalString.xiuwei2 + WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.XiuWei));
					m_JingMaiGraphView.textGanWu.SetLocalText(LocalString.ganwu + WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.GanWu));
					m_JingMaiGraphView.RefreshResource();
					MainViewSettings.X_Instance?.SetDisableInput(dis: false);
				});
			return;
		}
		if (targetJingMaiGraphMgr.UpGradeNode(jingMai_Node.group, bForceUpdate: false, mbInit: false, activeXiLianUseXinfaId))
		{
			AudioController.PlayBtn("system_jingmaijhcg");
			m_SuccessName.SetLocalText(LocalString.active);
			CanvasGroup successCg2 = m_JiHuoSuccess.GetOrAddComponent<CanvasGroup>();
			m_JiHuoSuccess.SetActivate(active: true);
			gb_SuccessTitle.SetActive(value: true);
			m_JiHuoFail.SetActivate(active: false);
			successCg2.alpha = 0f;
			m_JiHuoSuccess.localScale = Vector3.zero;
			DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => 0f, delegate(float v)
			{
				successCg2.alpha = v;
			}, 1f, 0.25f))
				.Join(DOTween.To(() => 0f, delegate(float v)
				{
					m_JiHuoSuccess.localScale = Vector3.one * v;
				}, 1f, 0.25f))
				.AppendInterval(0.5f)
				.AppendCallback(delegate
				{
					if (mijuanItem != null)
					{
						mijuanHasTip.SetActive(value: false);
						fulingAttriPart.SetActivate(active: true);
					}
					RefreshFuLingAndGuLing(mbXiLian);
					UseAssisantItems();
					ShowActiveAnim(delegate
					{
						m_JiHuoProgressPanel.SetActivate(active: false);
						MPEventArgs args = new MPEventArgs(MPETypes.UPDATE_JINGMAI_VIEW);
						MPEventManager.Instance.AddNewEvent(args);
						MainViewSettings.X_Instance?.SetDisableInput(dis: false);
					});
				});
			return;
		}
		AudioController.PlayBtn("system_jingmaijhsb");
		CanvasGroup failCg = m_JiHuoFail.GetOrAddComponent<CanvasGroup>();
		m_JiHuoSuccess.SetActivate(active: false);
		gb_SuccessTitle.SetActive(value: true);
		m_JiHuoFail.SetActivate(active: true);
		failCg.alpha = 0f;
		m_JiHuoFail.localScale = Vector3.zero;
		DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => 0f, delegate(float v)
		{
			failCg.alpha = v;
		}, 1f, 0.25f))
			.Join(DOTween.To(() => 0f, delegate(float v)
			{
				m_JiHuoFail.localScale = Vector3.one * v;
			}, 1f, 0.25f))
			.AppendInterval(0.5f)
			.AppendCallback(delegate
			{
				m_JiHuoProgressPanel.SetActivate(active: false);
				UseAssisantItems();
				m_JingMaiGraphView.textXiuWei.SetLocalText(LocalString.xiuwei2 + WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.XiuWei));
				m_JingMaiGraphView.textGanWu.SetLocalText(LocalString.ganwu + WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.GanWu));
				m_JingMaiGraphView.RefreshResource();
				switch ((JingMaiBigType)jingMai_Node.type)
				{
				case JingMaiBigType.JINGMAI_NORMAl:
					if (m_JingMaiGraphView.m_JingmaiRenDuView != null && m_JingMaiGraphView.m_JingmaiRenDuView.gameObject.activeInHierarchy)
					{
						curSelectedSlot = null;
						OnOpen(m_JingMaiGraphView.m_JingmaiRenDuView.gridJingMaiGraph.SelectItem);
					}
					else
					{
						curSelectedSlot = null;
						OnOpen(m_JingMaiGraphView.gridJingMaiGraph.SelectItem);
					}
					break;
				case JingMaiBigType.JINGMAI_WUZANG:
					curSelectedSlot = null;
					OnOpen(m_JingMaiGraphView.m_JingmaiGraphWuZangView.m_selectedNodeDetail);
					break;
				}
				MainViewSettings.X_Instance?.SetDisableInput(dis: false);
			});
	}

	public void OnClickNullMaskXinfa()
	{
		CommonTipView commonTipView = FormManager.Instance.FindStack("CommonTipView") as CommonTipView;
		if (commonTipView != null)
		{
			commonTipView.CloseXinfaSelect();
			commonTipView.Close();
		}
	}

	public void OnClickCancelTiHuanXinfa()
	{
		ShowTiHuanXinfaInfo(mbShow: false, 0L);
		if (m_xiLianBtn.gameObject.activeInHierarchy)
		{
			m_xiLianBtn.interactable = mbCanXiLian(mijuanItemNew != null);
			tipBtn.SetActive(!m_xiLianBtn.interactable);
		}
		else if (m_activationBtn.gameObject.activeInHierarchy)
		{
			m_activationBtn.interactable = mbCanActive();
			tipBtn.SetActive(!m_activationBtn.interactable);
		}
		RefreshCostXiuWei();
	}

	public void OnClickAddXinfa()
	{
		if (m_JingMaiGraphView.m_JingmaiGraphWuZangView != null && m_JingMaiGraphView.m_JingmaiGraphWuZangView.mbEquipState)
		{
			return;
		}
		gbXinfaTiHuanHighLightnohas.SetActive(value: true);
		gbXinfaTiHuanHighLighthas.SetActive(value: true);
		gbXinfaTiHuanHighLighthasAttri.SetActive(value: true);
		ChooseItemData chooseItemData = new ChooseItemData();
		chooseItemData.item = null;
		chooseItemData.xinfaId = xinfaId;
		chooseItemData.assisantType = AssisantType.XINFA;
		chooseItemData.chooseItemFromType = (m_JingMaiGraphView.mbWuZangViewOpen ? ChooseItemFromType.JingMaiWuZang : ChooseItemFromType.JingMaiNormal);
		if (grid_anling != null && grid_anling.DataProvider != null && grid_anling.DataProvider.Count > 0)
		{
			chooseItemData.lastJingmaiDetailSelectXinfaId = lastXinfaId;
		}
		chooseItemData.mbXinfaTiHuanInfoActive = tihuanXinfaInfo.activeInHierarchy;
		ClickAssistant(AssisantType.XINFA, chooseItemData);
		if (m_JingMaiGraphView != null && m_JingMaiGraphView.yindao)
		{
			m_JingMaiGraphView.yindaoView.OnNext(2, delegate
			{
				m_JingMaiGraphView.yindaoView.RemoveUICanvas();
			});
		}
	}

	private void ShowTiHuanXinfaInfo(bool mbShow, long newXinfaId = 0L)
	{
		xinfaIdNew = newXinfaId;
		activeXiLianUseXinfaId = newXinfaId;
		tihuanXinfaInfo.SetActive(mbShow);
		if (mbShow)
		{
			SpellPrototype spellProtype = SpellPrototype.GetSpellProtype(newXinfaId);
			if (spellProtype != null)
			{
				tihuanXinfaName.SetLocalText(SpellPrototype.GetNameStr(newXinfaId));
				tihuanXinfaIcon.sprite = Tools.GetIconSprite(IconType.IT_SPELL, spellProtype.icon);
			}
		}
	}

	public void OnClickCancelTiHuanMiJuan()
	{
		ShowTiHuanMiJuanInfo(mbShow: false);
		if (m_xiLianBtn.gameObject.activeInHierarchy)
		{
			m_xiLianBtn.interactable = mbCanXiLian(xinfaIdNew != 0);
			tipBtn.SetActive(!m_xiLianBtn.interactable);
		}
		else if (m_activationBtn.gameObject.activeInHierarchy)
		{
			m_activationBtn.interactable = mbCanActive();
			tipBtn.SetActive(!m_activationBtn.interactable);
		}
	}

	private void ShowTiHuanMiJuanInfo(bool mbShow, Item newMiJuanItem = null)
	{
		mijuanItemNew = newMiJuanItem;
		tihuanMiJuanInfo.SetActive(mbShow);
		if (!mbShow)
		{
			return;
		}
		List<UIItemData> list = new List<UIItemData>();
		if (newMiJuanItem != null)
		{
			ItemPrototype itemPro = newMiJuanItem.GetItemPro();
			if (itemPro == null)
			{
				return;
			}
			tihuanMiJuanBg.GetComponent<Image>().sprite = newMiJuanItem.IconBGNotEquip_NOS();
			tihuanMiJuanIcon.sprite = Tools.GetIconSprite(IconType.IT_ITEM, itemPro.icon);
			tihuanMiJuanName.SetLocalText(newMiJuanItem.Name_NOS);
			itemPro.ParseNeedItems();
			if (itemPro.needItems != null)
			{
				for (int i = 0; i < itemPro.needItems.Count; i++)
				{
					MiJuanSubItemData miJuanSubItemData = itemPro.needItems[i];
					if (ItemPrototype.GetItemPrototype(miJuanSubItemData.itemId) != null && miJuanSubItemData.itemNeedCount > 0)
					{
						list.Add(miJuanSubItemData);
						WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(miJuanSubItemData.itemId);
						_ = miJuanSubItemData.itemNeedCount;
					}
				}
			}
		}
		tihuan_grid_MiJuanSub.DataProvider = list;
		List<WordEntryItem> list2 = new List<WordEntryItem>();
		int num = 0;
		if (WorldManager.Instance.IsPlayer(targetNpcEntity.guid))
		{
			int attriResult = targetNpcEntity.m_AttriManager.GetAttriResult(AttriType.HuaDao, reCal: false);
			num = Mathf.RoundToInt(10000f * targetNpcEntity.m_StuntManager.GetStuntEffectValue(StuntCustomType.JingMaiFuLingShuXinJiaCheng, attriResult));
		}
		foreach (Item item in new List<Item> { newMiJuanItem })
		{
			if (item == null)
			{
				continue;
			}
			foreach (WordEntryItem wordEntry in item.m_WordEntryList)
			{
				WordEntryItem wordEntryItem = new WordEntryItem();
				wordEntryItem.id = wordEntry.id;
				wordEntryItem.wvalue = (int)((float)wordEntry.wvalue * (1f + (float)num / 10000f));
				list2.Add(wordEntryItem);
			}
		}
		tihuan_grid_fuling.DataProvider = GetItemAttrDatas(list2);
	}

	private bool mbCanXiLian(bool mbUseNew = false)
	{
		bool result = false;
		if (targetJingMaiGraphMgr.IsNodeActive(jingMai_Node.id) && JingMai_node.GetXiLianNeedXiuWei(jingMai_Node.id, activeXiLianUseXinfaId) <= WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.XiuWei))
		{
			Item item = (mbUseNew ? mijuanItemNew : mijuanItem);
			long num = (mbUseNew ? xinfaIdNew : xinfaId);
			if (item != null)
			{
				ItemPrototype itemPro = item.GetItemPro();
				if (itemPro != null && Tools.IsStrAvailable(itemPro.miscvalue4))
				{
					string[] array = itemPro.miscvalue4.Split('&');
					if (array.Length != 0)
					{
						result = true;
						for (int i = 0; i < array.Length; i++)
						{
							string[] array2 = array[i].Split('|');
							if (array2.Length == 2)
							{
								int result2 = 0;
								int result3 = 0;
								int.TryParse(array2[0], out result2);
								int.TryParse(array2[1], out result3);
								if (ItemPrototype.GetItemPrototype(result2) != null && result3 > 0 && WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(result2) < result3)
								{
									result = false;
									break;
								}
							}
						}
					}
				}
			}
			else if (num != 0L)
			{
				result = true;
			}
		}
		return result;
	}

	private bool mbCanActive()
	{
		bool flag = targetJingMaiGraphMgr.CheckCanUpGrade(jingMai_Node.group, activeXiLianUseXinfaId);
		if (flag)
		{
			Item item = mijuanItem;
			if (item != null)
			{
				ItemPrototype itemPro = item.GetItemPro();
				if (itemPro != null && Tools.IsStrAvailable(itemPro.miscvalue4))
				{
					string[] array = itemPro.miscvalue4.Split('&');
					if (array.Length != 0)
					{
						for (int i = 0; i < array.Length; i++)
						{
							string[] array2 = array[i].Split('|');
							if (array2.Length == 2)
							{
								int result = 0;
								int result2 = 0;
								int.TryParse(array2[0], out result);
								int.TryParse(array2[1], out result2);
								if (ItemPrototype.GetItemPrototype(result) != null && result2 > 0 && WorldManager.Instance.m_PlayerEntity.m_itemStorage.GetItemCount(result) < result2)
								{
									flag = false;
									break;
								}
							}
						}
					}
				}
			}
		}
		if (flag)
		{
			bool flag2 = targetJingMaiGraphMgr.IsNodeActive(jingMai_Node.id);
			if (!m_JingMaiGraphView.mbWuZangViewOpen)
			{
				if (JingMai_node_pos.GetInfoById(jingMai_Node.group) != null && !flag2)
				{
					flag = !targetJingMaiGraphMgr.IsRenDuNode(jingMai_Node.id) || targetJingMaiGraphMgr.GetNodeActiveCount(JingMaiBigType.JINGMAI_NORMAl) >= JingMai_graph.other6NodeInfoList.Count;
				}
			}
			else if (!flag2)
			{
				flag = targetJingMaiGraphMgr.GetNodeActiveCount(JingMaiBigType.JINGMAI_NORMAl) >= JingMai_graph.other6NodeInfoList.Count + JingMai_graph.renduNodeInfoList.Count;
			}
		}
		return flag;
	}

	public void OnClickAddMiJuan()
	{
		gbMiJuanTiHuanHighLightnohas.SetActive(value: true);
		gbMiJuanTiHuanHighLighthas.SetActive(value: true);
		gbMiJuanTiHuanHighLighthasAttri.SetActive(value: true);
		ChooseItemData chooseItemData = new ChooseItemData();
		chooseItemData.item = mijuanItem;
		chooseItemData.xinfaId = 0L;
		chooseItemData.assisantType = AssisantType.MIJUAN;
		if (m_JingMaiGraphView.mbWuZangViewOpen)
		{
			chooseItemData.chooseItemFromType = ChooseItemFromType.JingMaiWuZang;
			chooseItemData.misValue1 = jingMai_Node.group / 100 - 8;
		}
		else
		{
			chooseItemData.chooseItemFromType = ChooseItemFromType.JingMaiNormal;
			chooseItemData.misValue1 = jingMai_Node.group / 100;
		}
		chooseItemData.misValue2 = jingMai_Node.id;
		ClickAssistant(AssisantType.MIJUAN, chooseItemData);
	}

	private void ClickAssistant(AssisantType assisantType, ChooseItemData itemData)
	{
		switch (assisantType)
		{
		case AssisantType.MIJUAN:
		{
			CommonTipView commonTipView2 = FormManager.Instance.FindStack("CommonTipView") as CommonTipView;
			if (commonTipView2 != null)
			{
				commonTipView2.CloseXinfaSelect();
				commonTipView2.Close();
			}
			if (gbXinfaPartPos != null)
			{
				gbXinfaPartPos.SetActive(value: false);
			}
			if (1 == 0)
			{
				break;
			}
			MiFaSelectView miFaSelectView = MainUILayer.Instance.PushForm("MiFaSelectView") as MiFaSelectView;
			if (miFaSelectView != null)
			{
				miFaSelectView.Close();
			}
			BagTipView obj = MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_BAG_TIP_VIEW, "BagTipView") as BagTipView;
			obj.m_JingMaiGraphDetailView = this;
			obj.SetFiltrate(Filtrate.Xiulian, hasExtra: false, 1);
			obj.SetJingMaiChooseData(itemData);
			obj.SetHoverToSelectItem(hoverToSelectItem: true);
			obj.SetOldItem(oldItem);
			obj.ShowBag(PlayerController.Instance.guid, choosePos.transform, autoSelect: false);
			obj.OnChooseItemCallBack = delegate(BagNewNewItemUI item)
			{
				ChangeAndRefreshAssistantItem(item.data);
				oldItem = item.data;
				BagTipView bagTipView = MainUILayer.Instance.TopForm() as BagTipView;
				if (bagTipView != null)
				{
					bagTipView.CloseBag();
				}
			};
			if (itemData.chooseItemFromType == ChooseItemFromType.MiJi)
			{
				MPEventArgs args2 = new MPEventArgs(MPETypes.ON_ShowMiJiAssisantMask);
				MPEventManager.Instance.AddNewEvent(args2);
			}
			break;
		}
		case AssisantType.XINFA:
		{
			if (1 == 0)
			{
				break;
			}
			if (AppGame.Instance.m_MobileTest)
			{
				if (BagTipView.Instance != null)
				{
					BagTipView.Instance.CloseBag();
				}
				(MainUILayer.Instance.PushForm("MiFaSelectView") as MiFaSelectView).OnShowXinfaSelect(itemData, LearnViewNew.Instance.isShowNpc ? LearnViewNew.Instance.npcEntity : WorldManager.Instance.m_PlayerEntity);
				break;
			}
			CommonTipView commonTipView = HintUILayer.Instance.PushForm("CommonTipView") as CommonTipView;
			gbXinfaPartPos.SetActive(value: true);
			if (gbXinfaPartPos.activeInHierarchy)
			{
				commonTipView.OnShowXinfaSelect(itemData, gbXinfaPartPos.transform.position, this);
			}
			if (itemData.chooseItemFromType == ChooseItemFromType.MiJi)
			{
				MPEventArgs args = new MPEventArgs(MPETypes.ON_ShowMiJiAssisantMask);
				MPEventManager.Instance.AddNewEvent(args);
			}
			break;
		}
		}
	}

	public void RefreshWuZangCuiLianDetail()
	{
		if (m_JingMaiGraphView == null)
		{
			return;
		}
		bool flag = false;
		flag = !(m_JingMaiGraphView.m_JingmaiGraphWuZangView == null) && m_JingMaiGraphView.m_JingmaiGraphWuZangView.gameObject.activeInHierarchy && m_JingMaiGraphView.m_JingmaiGraphWuZangView.mbEquipState;
		if (flag)
		{
			if (!mbChangedActiveState)
			{
				mbChangedActiveState = true;
				btnTiHuanXinfaNoHas_oldActive = btnTiHuanXinfaNoHas.gameObject.activeSelf;
				btnTiHuanXinfaHas_oldActive = btnTiHuanXinfaHas.gameObject.activeSelf;
				btnTiHuanXinfaAttri_oldActive = btnTiHuanXinfaAttri.gameObject.activeSelf;
				btnTiHuanMiJiNoHas_oldActive = btnTiHuanMiJiNoHas.gameObject.activeSelf;
				btnTiHuanMiJiHas_oldActive = btnTiHuanMiJiHas.gameObject.activeSelf;
				btnTiHuanMiJiAttri_oldActive = btnTiHuanMiJiAttri.gameObject.activeSelf;
				m_activationBtn_oldActive = m_activationBtn.gameObject.activeSelf;
				m_xiLianBtn_oldActive = m_xiLianBtn.gameObject.activeSelf;
				tipBtn_oldActive = tipBtn.gameObject.activeSelf;
				gbTipWuZangCuiLian_oldActive = gbTipWuZangCuiLian.gameObject.activeSelf;
				m_CostXiuWei_oldActive = m_CostXiuWei.gameObject.activeSelf;
				btnTiHuanXinfaNoHas.gameObject.SetActive(!flag);
				btnTiHuanXinfaHas.gameObject.SetActive(!flag);
				btnTiHuanXinfaAttri.gameObject.SetActive(!flag);
				btnTiHuanMiJiNoHas.gameObject.SetActive(!flag);
				btnTiHuanMiJiHas.gameObject.SetActive(!flag);
				btnTiHuanMiJiAttri.gameObject.SetActive(!flag);
				m_activationBtn.gameObject.SetActive(!flag);
				m_xiLianBtn.gameObject.SetActive(!flag);
				tipBtn.gameObject.SetActive(!flag);
				gbTipWuZangCuiLian.gameObject.SetActive(flag);
				m_CostXiuWei.gameObject.SetActive(!flag);
			}
		}
		else if (mbChangedActiveState)
		{
			mbChangedActiveState = false;
			btnTiHuanXinfaNoHas.gameObject.SetActive(btnTiHuanXinfaNoHas_oldActive);
			btnTiHuanXinfaHas.gameObject.SetActive(btnTiHuanXinfaHas_oldActive);
			btnTiHuanXinfaAttri.gameObject.SetActive(btnTiHuanXinfaAttri_oldActive);
			btnTiHuanMiJiNoHas.gameObject.SetActive(btnTiHuanMiJiNoHas_oldActive);
			btnTiHuanMiJiHas.gameObject.SetActive(btnTiHuanMiJiHas_oldActive);
			btnTiHuanMiJiAttri.gameObject.SetActive(btnTiHuanMiJiAttri_oldActive);
			m_activationBtn.gameObject.SetActive(m_activationBtn_oldActive);
			m_xiLianBtn.gameObject.SetActive(m_xiLianBtn_oldActive);
			tipBtn.gameObject.SetActive(tipBtn_oldActive);
			gbTipWuZangCuiLian.gameObject.SetActive(gbTipWuZangCuiLian_oldActive);
			m_CostXiuWei.gameObject.SetActive(m_CostXiuWei_oldActive);
		}
	}
}
