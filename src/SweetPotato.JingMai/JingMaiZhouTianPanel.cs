using System.Collections.Generic;
using System.Linq;
using Excalibur;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato.JingMai;

public class JingMaiZhouTianPanel : SelectablePanelHolder
{
	[Header("点位")]
	public ScrollRect scroll_Drag;

	public RawImage rimg_BG;

	public UIItemGrid nodeGrid;

	[Header("信息显示")]
	public JingMaiZhouTianInfoPanel panel_Info;

	public JingMaiZhouTianInfoPanel panel_BriefInfo;

	[Header("确认面板")]
	public GameObject panel_Confirm;

	public Button btn_Confirm;

	public Button btn_Cancel;

	[Space]
	public Button btn_Edit;

	public Button btn_Reset;

	public Button btn_Quit;

	public Button btn_Detail;

	[Header("手柄适配")]
	public float shouBingSpeed = 30f;

	private Vector2 moveDir;

	[Header("缩放")]
	public bool needZoom = true;

	public float minZoomScale = 0.75f;

	public float maxZoomScale = 1.25f;

	public float defaultZoomScale = 1f;

	public float zoomScaleDelta = 0.1f;

	public float zoomScaleSpeed = 2f;

	private float m_ZoomScale;

	private float m_TargetZoom;

	public bool bZoomBlock;

	private bool m_IsZoomState;

	private NormalGridMap m_GridMap;

	private bool m_CanEdit = true;

	private int m_PrevNodeId;

	private List<int> m_NodeList = new List<int>();

	private List<Tile> m_TileList = new List<Tile>();

	private GameObject m_CurEditPipeFlow;

	private List<Tile> m_CurTilePathList = new List<Tile>();

	public Dictionary<long, List<JingMaiEffectCondition>> effectConditionDict = new Dictionary<long, List<JingMaiEffectCondition>>();

	public int SelectNodeId { get; private set; }

	public int RemainZhenLiValue { get; private set; }

	private JingMaiGraphViewNew GraphView => JingMaiGraphViewNew.Instance;

	public bool HasMainXinFa { get; private set; }

	private new void Awake()
	{
		base.Awake();
		btn_Quit.onClick.AddListener(OnBtnQuitClick);
		btn_Reset.onClick.AddListener(OnBtnResetClick);
		btn_Edit.onClick.AddListener(OnBtnEditClick);
		btn_Detail?.onClick.AddListener(OnBtnDetailClick);
		btn_Confirm.onClick.AddListener(delegate
		{
			OnPanelConfirmBtnClick(confirm: true);
		});
		btn_Cancel.onClick.AddListener(delegate
		{
			OnPanelConfirmBtnClick(confirm: false);
		});
		PointerInOutClickComponnet pointerInOutClickComponnet = null;
		pointerInOutClickComponnet = ((!AppGame.Instance.m_MobileTest) ? panel_Info.GetOrAddComponent<PointerInOutClickComponnet>() : panel_BriefInfo.GetOrAddComponent<PointerInOutClickComponnet>());
		pointerInOutClickComponnet.On_MouseIn = delegate
		{
			bZoomBlock = true;
		};
		pointerInOutClickComponnet.On_MouseOut = delegate
		{
			bZoomBlock = false;
		};
	}

	private void Update()
	{
		ShouBingDrag();
		ZoomUpdateInPC();
		ZoomUpdate();
	}

	public void OpenPanel()
	{
		Canvas component = GetComponent<Canvas>();
		if (component != null)
		{
			component.sortingOrder = LearnViewNew.Instance.CanvasSorting + 100;
		}
		base.gameObject.SetActive(value: true);
		RemainZhenLiValue = GraphView.GetRemainZhenLiValue();
		if (needZoom)
		{
			m_TargetZoom = defaultZoomScale;
			m_ZoomScale = defaultZoomScale;
			bZoomBlock = false;
		}
		else
		{
			m_ZoomScale = (m_TargetZoom = 1f);
		}
		scroll_Drag.scrollSensitivity = ((!needZoom) ? 100 : 0);
		scroll_Drag.content.localScale = Vector3.one * m_ZoomScale;
		ClearCurEditData();
		scroll_Drag.content.anchoredPosition = Vector2.zero;
		GraphView.CreateNormalGridMap();
		m_GridMap = NormalGridMap.Instance;
		InitNodeMap();
		InitNodeList();
		InitEffectDict();
		if (AppGame.Instance.m_MobileTest)
		{
			panel_Info.ClosePanel();
			panel_BriefInfo.InitPanel();
		}
		else
		{
			panel_Info.InitPanel();
		}
		panel_Confirm.SetActive(value: false);
		GraphView.ChangeJingMaiPanelZoomState(canZoom: false);
	}

	private void InitNodeMap()
	{
		List<UIItemData> list = new List<UIItemData>();
		JingMaiNodeInfo jingMaiNodeInfo = null;
		foreach (KeyValuePair<int, JingMai_node> mTemplate in JingMai_node.mTemplateList)
		{
			if (mTemplate.Value.type == 1)
			{
				jingMaiNodeInfo = new JingMaiNodeInfo();
				jingMaiNodeInfo.nodeId = mTemplate.Value.id;
				jingMaiNodeInfo.nodeGroupId = mTemplate.Value.group;
				jingMaiNodeInfo.isZhouTian = true;
				list.Add(jingMaiNodeInfo);
			}
		}
		nodeGrid.DataProvider = list;
	}

	private void InitNodeList()
	{
		m_NodeList.AddRange(GraphView.GetZhouTianLinkedNodeList());
		bool flag = m_NodeList.Count > 0;
		m_CanEdit = !flag;
		btn_Reset.SetActivate(flag);
		btn_Edit.SetActivate(flag);
		if (!flag)
		{
			return;
		}
		foreach (int node in m_NodeList)
		{
			m_TileList.Add(GetTile(node));
		}
		m_TileList.Add(GetTile(m_NodeList[0]));
		DrawPipeFlow();
		m_PrevNodeId = m_NodeList.Last();
	}

	private void InitEffectDict()
	{
		HasMainXinFa = false;
		effectConditionDict.Clear();
		List<long> yunGongEquipedSpell = GraphView.GetYunGongEquipedSpell();
		new List<string>();
		JingMaiEffectCondition jingMaiEffectCondition = null;
		for (int i = 0; i < yunGongEquipedSpell.Count; i++)
		{
			if (yunGongEquipedSpell[i] == 0L)
			{
				continue;
			}
			if (i == 0)
			{
				HasMainXinFa = true;
			}
			if (effectConditionDict.ContainsKey(yunGongEquipedSpell[i]))
			{
				continue;
			}
			effectConditionDict[yunGongEquipedSpell[i]] = new List<JingMaiEffectCondition>();
			foreach (string item in JingMai_ZhouTianEffect.GetEffectStrByType(yunGongEquipedSpell[i], i == 0))
			{
				jingMaiEffectCondition = new JingMaiEffectCondition(yunGongEquipedSpell[i], item);
				effectConditionDict[yunGongEquipedSpell[i]].Add(jingMaiEffectCondition);
			}
		}
	}

	public void OnNodeSelect(int nodeId)
	{
		if (!m_CanEdit || nodeId == m_PrevNodeId)
		{
			return;
		}
		Tile tile = GetTile(nodeId);
		if (m_NodeList.Contains(nodeId))
		{
			if (nodeId == m_NodeList[0])
			{
				if (m_NodeList.Count > 2)
				{
					if (CheckZhenLiEnough())
					{
						panel_Confirm.SetActive(value: true);
					}
					return;
				}
				m_NodeList.Clear();
				m_NodeList.Add(nodeId);
				m_TileList.Clear();
				m_TileList.Add(tile);
			}
			else
			{
				int num = m_NodeList.IndexOf(nodeId);
				for (int num2 = m_NodeList.Count - 1; num2 > num; num2--)
				{
					m_NodeList.Remove(m_NodeList[num2]);
					m_TileList.Remove(m_TileList[num2]);
				}
			}
			CurZhenLiValueChange(reCalculate: true);
		}
		else
		{
			if (m_NodeList.Count > 0)
			{
				if (AStar.SearchWalkableTile(m_TileList.Last(), tile).Count < 2)
				{
					CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.nopath2);
					return;
				}
				if (!CheckZhenLiEnough())
				{
					return;
				}
			}
			m_NodeList.Add(nodeId);
			m_TileList.Add(tile);
			CurZhenLiValueChange();
		}
		DrawPipeFlow();
		m_PrevNodeId = nodeId;
		if (m_NodeList.Count > 2)
		{
			btn_Reset.SetActivate(active: true);
		}
	}

	private Tile GetTile(int nodeId)
	{
		JingMai_node_pos infoById = JingMai_node_pos.GetInfoById(JingMai_node.GetInfoById(nodeId).group);
		return m_GridMap.GetTileBySerialNum(infoById.tileCoordinate);
	}

	private bool CheckZhenLiEnough()
	{
		JingMai_node infoById = JingMai_node.GetInfoById(m_NodeList.Last());
		if (infoById != null)
		{
			if (RemainZhenLiValue >= infoById.costzhenli)
			{
				return true;
			}
			CommonTipView.Instance.ItemUseResultPop.ShowPop(LocalString.nozhenqi);
		}
		return false;
	}

	private void CurZhenLiValueChange(bool reCalculate = false)
	{
		JingMai_node jingMai_node = null;
		if (reCalculate)
		{
			RemainZhenLiValue = GraphView.GetZhouTianUseableZhenLiValue();
			if (m_NodeList.Count > 1)
			{
				for (int i = 0; i < m_NodeList.Count - 1; i++)
				{
					jingMai_node = JingMai_node.GetInfoById(m_NodeList[i]);
					if (jingMai_node != null)
					{
						RemainZhenLiValue -= jingMai_node.costzhenli;
					}
				}
			}
		}
		else if (m_PrevNodeId != 0)
		{
			jingMai_node = JingMai_node.GetInfoById(m_PrevNodeId);
			RemainZhenLiValue -= jingMai_node.costzhenli;
		}
		if ((bool)panel_BriefInfo)
		{
			panel_BriefInfo.RefreshPanel();
		}
		else
		{
			panel_Info.RefreshPanel();
		}
	}

	private void ClearCurEditData()
	{
		m_PrevNodeId = 0;
		m_NodeList.Clear();
		m_TileList.Clear();
		if (m_CurEditPipeFlow != null)
		{
			Object.DestroyImmediate(m_CurEditPipeFlow);
		}
		m_CurEditPipeFlow = null;
		m_GridMap?.SetWalkable(m_CurTilePathList, mbWalkable: true);
		m_CurTilePathList.Clear();
	}

	private void DrawPipeFlow()
	{
		m_GridMap.SetWalkable(m_CurTilePathList, mbWalkable: true);
		m_CurTilePathList.Clear();
		List<Vector3> list = new List<Vector3>();
		for (int i = 0; i < m_TileList.Count; i++)
		{
			list.Add(m_TileList[i].tilePos);
			if (i < m_TileList.Count - 1)
			{
				List<Tile> list2 = AStar.SearchWalkableTile(m_TileList[i], m_TileList[i + 1]);
				if (list2.Count < 2)
				{
					return;
				}
				for (int j = 1; j < list2.Count; j++)
				{
					list2[j].walkable = false;
					list.Add(list2[j].tilePos);
					m_CurTilePathList.Add(list2[j]);
				}
			}
		}
		if (m_CurEditPipeFlow != null)
		{
			Object.DestroyImmediate(m_CurEditPipeFlow);
			m_CurEditPipeFlow = null;
		}
		if (list.Count >= 2)
		{
			GameObject gameObject = Singleton<PipeFlow>.Instance.DrawAirDuct(m_GridMap.GetTileBySerialNum(new Vector2Int(0, 0)).tilePos, list, 0.03f);
			gameObject.transform.SetParent(LearnViewNew.Instance.RTT_0.transform);
			gameObject.transform.SetAsFirstSibling();
			gameObject.transform.localScale = Vector3.one;
			gameObject.transform.localPosition = Vector3.zero + Vector3.forward * m_GridMap._hexGrid.cellSize.x / 2f;
			gameObject.transform.localRotation = Quaternion.identity;
			UnityHelper.SetGameObjectLayer(gameObject, LayerManager.layerCharactor);
			m_CurEditPipeFlow = gameObject;
		}
	}

	private void OnBtnResetClick()
	{
		nodeGrid.RefreshSlots(nodeGrid.DataProvider.Count);
		GraphView.ResetAllZhouTian();
		int num = m_NodeList.Count;
		if (m_TileList.Count == m_NodeList.Count)
		{
			num = m_NodeList.Count - 1;
		}
		JingMai_node jingMai_node = null;
		for (int i = 0; i < num; i++)
		{
			jingMai_node = JingMai_node.GetInfoById(m_NodeList[i]);
			RemainZhenLiValue += jingMai_node.costzhenli;
		}
		GraphView.SetZhenLiValue(RemainZhenLiValue);
		ClearCurEditData();
		btn_Reset.SetActivate(active: false);
		btn_Edit.SetActivate(active: false);
		m_CanEdit = true;
		if ((bool)panel_BriefInfo)
		{
			panel_BriefInfo.RefreshPanel();
		}
		else
		{
			panel_Info.RefreshPanel();
		}
	}

	private void OnDestroy()
	{
		ClearCurEditData();
	}

	private void OnBtnEditClick()
	{
		nodeGrid.RefreshSlots(nodeGrid.DataProvider.Count);
		m_TileList.RemoveAt(m_TileList.Count - 1);
		DrawPipeFlow();
		btn_Edit.SetActivate(active: false);
		m_CanEdit = true;
		JingMai_node infoById = JingMai_node.GetInfoById(m_NodeList.Last());
		if (infoById != null)
		{
			RemainZhenLiValue += infoById.costzhenli;
			if ((bool)panel_BriefInfo)
			{
				panel_BriefInfo.RefreshPanel();
			}
			else
			{
				panel_Info.RefreshPanel();
			}
		}
	}

	private void OnBtnQuitClick()
	{
		ClosePanel();
	}

	private void OnPanelConfirmBtnClick(bool confirm)
	{
		if (confirm)
		{
			Tile tile = GetTile(m_NodeList[0]);
			m_TileList.Add(tile);
			DrawPipeFlow();
			m_PrevNodeId = m_NodeList.Last();
			CurZhenLiValueChange();
			btn_Reset.SetActivate(active: true);
			btn_Edit.SetActivate(active: true);
			GraphView.SuccessZhouTian(m_NodeList, GetNewEffect());
			GraphView.SetZhenLiValue(RemainZhenLiValue);
			m_CanEdit = false;
		}
		panel_Confirm.SetActive(value: false);
	}

	private void OnBtnDetailClick()
	{
		panel_Info.ShowPanel();
	}

	private List<long> GetNewEffect()
	{
		List<long> list = new List<long>();
		bool flag = true;
		foreach (KeyValuePair<long, List<JingMaiEffectCondition>> item in effectConditionDict)
		{
			if (!JingMai_ZhouTianEffect.templateDict.ContainsKey(item.Key))
			{
				continue;
			}
			foreach (JingMaiEffectCondition item2 in item.Value)
			{
				flag = true;
				foreach (KeyValuePair<int, int> item3 in item2.conditionDict)
				{
					if (!IsZhouTianEffectConditionActive(item3.Key, item3.Value))
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					list.Add(item2.spellEffectId);
				}
			}
		}
		return list;
	}

	public void ClosePanel()
	{
		base.gameObject.SetActive(value: false);
		GraphView.ChangeJingMaiPanelZoomState(canZoom: true);
	}

	public bool IsZhouTianEffectConditionActive(int nodeType, int count)
	{
		int num = 0;
		foreach (int node in m_NodeList)
		{
			if (node / 10000 == nodeType)
			{
				num++;
			}
			if (num >= count)
			{
				return true;
			}
		}
		return false;
	}

	public int GetZhouTianNodeCount(int nodeType)
	{
		int num = 0;
		foreach (int node in m_NodeList)
		{
			if (node / 10000 == nodeType)
			{
				num++;
			}
		}
		return num;
	}

	private void ShouBingDrag()
	{
		if (LearnViewNew.Instance != null && !LearnViewNew.Instance.m_IsYingDao && WorldManager.Instance.IsShouBing() && WorldManager.Instance.m_PlayerInputAction != null)
		{
			moveDir = WorldManager.Instance.m_PlayerInputAction.UI.Scroll.ReadValue<Vector2>();
			if (moveDir.magnitude > 0f)
			{
				float x = moveDir.x;
				float y = moveDir.y;
				float value = scroll_Drag.content.anchoredPosition.x - x * shouBingSpeed;
				float value2 = scroll_Drag.content.anchoredPosition.y - y * shouBingSpeed;
				value = Mathf.Clamp(value, -520f, 520f);
				value2 = Mathf.Clamp(value2, -335f, 335f);
				scroll_Drag.content.anchoredPosition = new Vector2(value, value2);
			}
		}
	}

	private void ZoomUpdate()
	{
		if (m_ZoomScale != m_TargetZoom)
		{
			if (Mathf.Abs(m_TargetZoom - m_ZoomScale) < 0.01f)
			{
				m_ZoomScale = m_TargetZoom;
			}
			else
			{
				m_ZoomScale = Mathf.Lerp(m_ZoomScale, m_TargetZoom, zoomScaleSpeed * Time.unscaledDeltaTime);
			}
			scroll_Drag.content.localScale = Vector3.one * m_ZoomScale;
		}
	}

	private void ZoomUpdateInPC()
	{
		if (needZoom && !bZoomBlock && Input.mouseScrollDelta.magnitude > 0f)
		{
			m_TargetZoom += ((Input.mouseScrollDelta.y > 0f) ? zoomScaleDelta : (0f - zoomScaleDelta));
			m_TargetZoom = Mathf.Clamp(m_TargetZoom, minZoomScale, maxZoomScale);
		}
	}

	private void ZoomUpdateInMobile()
	{
		if (!needZoom)
		{
			return;
		}
		if (Input.touchCount > 2)
		{
			if (!m_IsZoomState)
			{
				m_IsZoomState = true;
				scroll_Drag.horizontal = false;
				scroll_Drag.vertical = false;
			}
			Touch touch = Input.GetTouch(0);
			Touch touch2 = Input.GetTouch(1);
			float num = Vector2.Distance(touch.position, touch2.position);
			float num2 = Vector2.Distance(touch.position - touch.deltaPosition, touch2.position - touch2.deltaPosition);
			float num3 = num - num2;
			if (num3 != 0f)
			{
				m_TargetZoom += num3 / 200f;
				m_TargetZoom = Mathf.Clamp(m_TargetZoom, minZoomScale, maxZoomScale);
			}
		}
		else if (m_IsZoomState && m_ZoomScale == m_TargetZoom)
		{
			m_IsZoomState = false;
			scroll_Drag.horizontal = true;
			scroll_Drag.vertical = true;
		}
	}
}
