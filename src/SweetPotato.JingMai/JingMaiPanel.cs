using System;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato.JingMai;

public class JingMaiPanel : SelectablePanelHolder
{
	public Transform nodePoolTrans;

	private static ObjectPoolBase<Transform> BigNodePool = null;

	private static ObjectPoolBase<Transform> SmallNodePool = null;

	private static ObjectPoolBase<RectTransform> EffectPool = null;

	private Vector2 baseViewSize = new Vector2(88f, 76.208f);

	private Vector2 editViewSize = new Vector2(98.75f, 85.5175f);

	public Image img_ClickMask;

	[Header("Prefab")]
	public GameObject bigNodePre;

	public GameObject smallNodePre;

	public GameObject connectLinePre;

	public GameObject pointEffectPre;

	public Sprite[] sp_Line;

	public float pointEffectDuration = 1.5f;

	[Header("点位图")]
	public Transform lineArea;

	public ScrollRect scroll_Drag;

	public UIItemGrid nodeGrid;

	public Image img_SideMask;

	public float maskAlpha = 0.75f;

	private JingMaiNodeItemSlot m_CurSlot;

	private Dictionary<int, Image> m_NodeLineDict = new Dictionary<int, Image>();

	[Header("属性加点")]
	public TextMeshProUGUI txt_UseablePoint;

	public UIItemGrid attriGrid;

	private static List<AttriType> m_AttriTypeList = new List<AttriType>
	{
		AttriType.GenGu,
		AttriType.JinGu,
		AttriType.NeiXi,
		AttriType.TiPo,
		AttriType.ShenFa
	};

	public Button btn_Attr;

	public Sprite[] sp_BtnAttr;

	public Color[] color_BtnAttr;

	public RectTransform rect_AttrPanel;

	private bool m_IsShowAttrPanel;

	private Sequence m_AttrPanelAnim;

	[Header("运功")]
	public Image btn_YunGong;

	public Image img_YunGong;

	public Sprite[] sp_YunGong;

	public JingMaiYunGongPanel panel_YunGong;

	[Header("周天")]
	public Image btn_ZhouTian;

	public Image img_ZhouTian;

	public Sprite[] sp_ZhouTian;

	public JingMaiZhouTianPanel panel_ZhouTian;

	private Transform m_bigPools;

	private Transform m_smallPools;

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

	private bool m_CanZoom;

	private float m_ZoomScale;

	private float m_TargetZoom;

	private bool m_IsZoomState;

	public int SelectNodeId { get; private set; }

	public int RemainAttriPoint { get; private set; }

	public bool CanZoom
	{
		get
		{
			return m_CanZoom;
		}
		set
		{
			if (needZoom)
			{
				m_CanZoom = value;
			}
		}
	}

	private JingMaiGraphViewNew GraphView => JingMaiGraphViewNew.Instance;

	private void InitBigNodePool()
	{
		if (BigNodePool != null)
		{
			return;
		}
		ObjectPoolBase<Transform>.CreateFunc createFunc = () => UnityEngine.Object.Instantiate(bigNodePre, nodePoolTrans).transform;
		ObjectPoolBase<Transform>.EnterFunc enterFunc = delegate(Transform t, bool isEnter)
		{
			if (!isEnter)
			{
				t.SetParent(nodePoolTrans);
			}
			t.SetActivate(isEnter);
		};
		ObjectPoolBase<Transform>.DeleteFunc deleteFunc = delegate(Transform t)
		{
			UnityEngine.Object.Destroy(t.gameObject);
		};
		BigNodePool = new ObjectPoolBase<Transform>(createFunc, enterFunc, deleteFunc);
	}

	private void InitSmallNodePool()
	{
		if (SmallNodePool != null)
		{
			return;
		}
		ObjectPoolBase<Transform>.CreateFunc createFunc = () => UnityEngine.Object.Instantiate(smallNodePre, nodePoolTrans).transform;
		ObjectPoolBase<Transform>.EnterFunc enterFunc = delegate(Transform t, bool isEnter)
		{
			if (!isEnter)
			{
				t.SetParent(nodePoolTrans);
			}
			t.SetActivate(isEnter);
		};
		ObjectPoolBase<Transform>.DeleteFunc deleteFunc = delegate(Transform t)
		{
			UnityEngine.Object.Destroy(t.gameObject);
		};
		SmallNodePool = new ObjectPoolBase<Transform>(createFunc, enterFunc, deleteFunc);
	}

	private void InitEffectPool()
	{
		if (EffectPool != null)
		{
			return;
		}
		ObjectPoolBase<RectTransform>.CreateFunc createFunc = () => UnityEngine.Object.Instantiate(pointEffectPre, nodePoolTrans).GetComponent<RectTransform>();
		ObjectPoolBase<RectTransform>.EnterFunc enterFunc = delegate(RectTransform t, bool isEnter)
		{
			if (!isEnter)
			{
				t.SetParent(nodePoolTrans);
			}
			t.SetActivate(isEnter);
		};
		ObjectPoolBase<RectTransform>.DeleteFunc deleteFunc = delegate(RectTransform t)
		{
			UnityEngine.Object.Destroy(t.gameObject);
		};
		EffectPool = new ObjectPoolBase<RectTransform>(createFunc, enterFunc, deleteFunc);
	}

	public static Transform GetNode(bool isBig)
	{
		if (!isBig)
		{
			return SmallNodePool.CreateObj();
		}
		return BigNodePool.CreateObj();
	}

	public static void ReleaseNode(bool isBig, Transform nodeTrans)
	{
		if (isBig)
		{
			BigNodePool.FreeObj(nodeTrans);
		}
		else
		{
			SmallNodePool.FreeObj(nodeTrans);
		}
	}

	public static RectTransform GetEffect()
	{
		return EffectPool.CreateObj();
	}

	public static void ReleaseEffect(RectTransform effectTrans)
	{
		EffectPool.FreeObj(effectTrans);
	}

	public Vector2 GetNodeLocalPos(Vector2 coordinate, bool isBaseView = true)
	{
		Vector2 vector = (isBaseView ? baseViewSize : editViewSize);
		return new Vector2(0.75f * coordinate.x * vector.x, 0.5f * coordinate.y * vector.y);
	}

	private new void Awake()
	{
		base.Awake();
		bigNodePre.SetActivate(active: false);
		smallNodePre.SetActivate(active: false);
		connectLinePre.SetActivate(active: false);
		pointEffectPre.SetActive(value: false);
		PointerInOutClickComponnet orAddComponent = btn_YunGong.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent.On_MouseIn = delegate
		{
			img_YunGong.sprite = sp_YunGong[1];
		};
		orAddComponent.On_MouseOut = delegate
		{
			img_YunGong.sprite = sp_YunGong[0];
		};
		orAddComponent.On_MouseClick = delegate
		{
			OnBtnYunGongClick();
		};
		PointerInOutClickComponnet orAddComponent2 = btn_ZhouTian.GetOrAddComponent<PointerInOutClickComponnet>();
		orAddComponent2.On_MouseIn = delegate
		{
			img_ZhouTian.sprite = sp_ZhouTian[1];
		};
		orAddComponent2.On_MouseOut = delegate
		{
			img_ZhouTian.sprite = sp_ZhouTian[0];
		};
		orAddComponent2.On_MouseClick = delegate
		{
			OnBtnZhouTianClick();
		};
		img_ClickMask.GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
		{
			GraphView.CloseDetailPanel();
			if ((bool)rect_AttrPanel && m_IsShowAttrPanel)
			{
				m_IsShowAttrPanel = false;
				ChangeBtnAttrState();
				ShowAttrPanelAnim();
			}
		};
		if ((bool)btn_Attr)
		{
			btn_Attr.onClick.AddListener(OnBtnAttrClick);
		}
		if (m_bigPools == null)
		{
			m_bigPools = new GameObject("bigPools").transform;
			m_bigPools.SetParent(base.transform);
		}
		if (m_smallPools == null)
		{
			m_smallPools = new GameObject("smallPools").transform;
			m_smallPools.SetParent(base.transform);
		}
	}

	private new void OnEnable()
	{
		base.OnEnable();
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEvent));
		MPEventManager instance2 = MPEventManager.Instance;
		instance2.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance2.onMPEvent, new MPEventManager.OnEventHandler(OnMPEvent));
	}

	private void Update()
	{
		ShouBingDrag();
		ZoomUpdateInPC();
		ZoomUpdate();
	}

	private new void OnDisable()
	{
		base.OnDisable();
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEvent));
	}

	private void OnDestroy()
	{
		BigNodePool?.Release();
		SmallNodePool?.Release();
		EffectPool?.Release();
		BigNodePool = null;
		SmallNodePool = null;
		EffectPool = null;
	}

	public void OpenPanel()
	{
		base.gameObject.SetActive(value: true);
		if (rect_AttrPanel != null)
		{
			Canvas component = rect_AttrPanel.GetComponent<Canvas>();
			if (component != null)
			{
				component.sortingOrder = LearnViewNew.Instance.CanvasSorting + 4;
			}
		}
		panel_YunGong.GetComponent<Canvas>().sortingOrder = LearnViewNew.Instance.CanvasSorting + 10;
		panel_ZhouTian.GetComponent<Canvas>().sortingOrder = LearnViewNew.Instance.CanvasSorting + 10;
		InitBigNodePool();
		InitSmallNodePool();
		InitEffectPool();
		SelectNodeId = 0;
		m_CurSlot = null;
		if (needZoom)
		{
			m_TargetZoom = defaultZoomScale;
			m_ZoomScale = defaultZoomScale;
		}
		else
		{
			m_ZoomScale = (m_TargetZoom = 1f);
		}
		m_CanZoom = needZoom;
		scroll_Drag.scrollSensitivity = ((!needZoom) ? 100 : 0);
		scroll_Drag.content.localScale = Vector3.one * m_ZoomScale;
		img_SideMask.alphaHitTestMinimumThreshold = maskAlpha;
		RefreshNodeMap(isInit: true);
		scroll_Drag.content.anchoredPosition = Vector2.zero;
		RefreshAttriPart(isInit: true);
		panel_YunGong.ClosePanel();
		panel_ZhouTian.ClosePanel();
		if ((bool)rect_AttrPanel)
		{
			m_IsShowAttrPanel = false;
			ChangeBtnAttrState();
			ShowAttrPanelAnim(isForce: true);
		}
	}

	public void RefreshPanel()
	{
		RefreshNodeMap();
		RefreshAttriPart();
	}

	private void RefreshNodeMap(bool isInit = false)
	{
		if (isInit)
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
					jingMaiNodeInfo.prevNode = mTemplate.Value.prevId;
					list.Add(jingMaiNodeInfo);
				}
			}
			nodeGrid.DataProvider = list;
		}
		else
		{
			m_CurSlot.Dirty(isRightNow: true);
		}
	}

	private void RefreshAttriPart(bool isInit = false)
	{
		RemainAttriPoint = GraphView.GetRemainAttriPoint();
		txt_UseablePoint.SetLocalText(RemainAttriPoint.ToString());
		if (!isInit)
		{
			return;
		}
		List<UIItemData> list = new List<UIItemData>();
		JingMaiAttriData jingMaiAttriData = null;
		foreach (AttriType attriType in m_AttriTypeList)
		{
			jingMaiAttriData = new JingMaiAttriData();
			jingMaiAttriData.type = (int)attriType;
			jingMaiAttriData.point = GraphView.GetAttriUsedPointByType(jingMaiAttriData.type);
			list.Add(jingMaiAttriData);
		}
		attriGrid.DataProvider = list;
	}

	public void OnNodeSelect(int nodeId)
	{
		SelectNodeId = nodeId;
		m_CurSlot = nodeGrid.SelectItem as JingMaiNodeItemSlot;
		GraphView.OpenDetailPanel(nodeId);
		if (m_IsShowAttrPanel)
		{
			m_IsShowAttrPanel = false;
			ChangeBtnAttrState();
			ShowAttrPanelAnim();
		}
	}

	public void UseAttriPoint(int attriType, int count)
	{
		RemainAttriPoint -= count;
		txt_UseablePoint.SetLocalText(RemainAttriPoint.ToString());
		GraphView.UseAttriPoint(attriType, count);
	}

	public void OnBtnYunGongClick()
	{
		panel_YunGong.OpenPanel();
		GraphView.CloseDetailPanel();
		if ((bool)rect_AttrPanel)
		{
			m_IsShowAttrPanel = false;
			ChangeBtnAttrState();
			ShowAttrPanelAnim(isForce: true);
		}
	}

	public void OnBtnZhouTianClick()
	{
		panel_ZhouTian.OpenPanel();
		if ((bool)rect_AttrPanel)
		{
			m_IsShowAttrPanel = false;
			ChangeBtnAttrState();
			ShowAttrPanelAnim(isForce: true);
		}
	}

	public bool ProcessEscKey()
	{
		if (panel_YunGong.gameObject.activeSelf)
		{
			if (!panel_YunGong.ProcessEscKey())
			{
				panel_YunGong.ClosePanel(skipCheck: false);
			}
			return true;
		}
		if (panel_ZhouTian.gameObject.activeSelf)
		{
			panel_ZhouTian.ClosePanel();
			return true;
		}
		return false;
	}

	public void ClosePanel()
	{
		if (m_IsShowAttrPanel)
		{
			m_IsShowAttrPanel = false;
			ChangeBtnAttrState();
			ShowAttrPanelAnim(isForce: true);
		}
		base.gameObject.SetActive(value: false);
	}

	public Image GetConnectLine(int nodeId)
	{
		Image value = null;
		if (!m_NodeLineDict.TryGetValue(nodeId, out value))
		{
			value = UnityEngine.Object.Instantiate(connectLinePre, lineArea).GetComponent<Image>();
			value.SetActivate(active: false);
			m_NodeLineDict[nodeId] = value;
		}
		return value;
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
		if (needZoom && m_CanZoom && Input.mouseScrollDelta.magnitude > 0f)
		{
			m_TargetZoom += ((Input.mouseScrollDelta.y > 0f) ? zoomScaleDelta : (0f - zoomScaleDelta));
			m_TargetZoom = Mathf.Clamp(m_TargetZoom, minZoomScale, maxZoomScale);
		}
	}

	private void ZoomUpdateInMobile()
	{
		if (!needZoom || !m_CanZoom)
		{
			return;
		}
		if (Input.touchCount == 2)
		{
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
		else if (Input.touchCount < 2 && m_IsZoomState && m_ZoomScale == m_TargetZoom)
		{
			m_IsZoomState = false;
			scroll_Drag.horizontal = true;
			scroll_Drag.vertical = true;
		}
	}

	private void OnBtnAttrClick()
	{
		m_IsShowAttrPanel = !m_IsShowAttrPanel;
		GraphView.CloseDetailPanel();
		ChangeBtnAttrState();
		ShowAttrPanelAnim();
	}

	private void ChangeBtnAttrState()
	{
		btn_Attr.GetComponent<Image>().sprite = sp_BtnAttr[m_IsShowAttrPanel ? 1 : 0];
		btn_Attr.GetComponentInChildren<TextMeshProUGUI>().color = color_BtnAttr[m_IsShowAttrPanel ? 1 : 0];
	}

	private void ShowAttrPanelAnim(bool isForce = false)
	{
		if (m_AttrPanelAnim != null)
		{
			m_AttrPanelAnim.Kill();
		}
		rect_AttrPanel.SetActivate(active: true);
		m_AttrPanelAnim = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		float num = (m_IsShowAttrPanel ? 0f : rect_AttrPanel.rect.width);
		if (isForce)
		{
			rect_AttrPanel.anchoredPosition = new Vector2(num, 0f);
			if (!m_IsShowAttrPanel)
			{
				rect_AttrPanel.SetActivate(active: false);
			}
			return;
		}
		float duration = MathF.Abs(num - rect_AttrPanel.anchoredPosition.x) / rect_AttrPanel.rect.width * 0.25f;
		m_AttrPanelAnim.Append(rect_AttrPanel.DOAnchorPosX(num, duration).SetEase(Ease.Linear));
		m_AttrPanelAnim.AppendCallback(delegate
		{
			m_AttrPanelAnim = null;
			if (!m_IsShowAttrPanel)
			{
				rect_AttrPanel.SetActivate(active: false);
			}
		});
		m_AttrPanelAnim.Play();
	}

	private bool OnMPEvent(MPEventArgs args)
	{
		switch (args.Type)
		{
		case MPETypes.UPDATE_JINGMAI_VIEW:
			RefreshPanel();
			break;
		case MPETypes.Switch_Teammate:
			OpenPanel();
			break;
		}
		return true;
	}
}
