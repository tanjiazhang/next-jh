using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato.JingMai;

public class JingMaiNodeItemSlot : UIItemSlot
{
	private enum NodeType
	{
		None,
		Big,
		Small
	}

	public Image img_Line;

	public GameObject go_Active;

	public GameObject go_Select;

	public TextMeshProUGUI txt_Name;

	private JingMaiNodeInfo m_Data;

	private JingMaiPanel m_BasePanel;

	private RectTransform m_RectTrans;

	private RectTransform m_EffectTrans;

	private Coroutine m_EffectCo;

	private NodeType m_NodeType;

	private Dictionary<Image, Sequence> m_SequenceDict = new Dictionary<Image, Sequence>();

	private static readonly ProfilerMarker jingmaislot = new ProfilerMarker("jingmaislot");

	protected override void Awake()
	{
		base.Awake();
		m_RectTrans = GetComponent<RectTransform>();
		base.gameObject.SetActive(value: false);
	}

	private void OnEnable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEvent));
		MPEventManager instance2 = MPEventManager.Instance;
		instance2.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance2.onMPEvent, new MPEventManager.OnEventHandler(OnMPEvent));
	}

	private void OnDisable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnMPEvent));
		if (m_EffectCo != null)
		{
			StopCoroutine(m_EffectCo);
		}
		ClearEffectAnim();
	}

	protected override void OnReset()
	{
		using (jingmaislot.Auto())
		{
			base.OnReset();
			JingMaiNodeInfo itemData = GetItemData<JingMaiNodeInfo>();
			if (itemData == null)
			{
				return;
			}
			if (m_Data != null && m_Data == itemData)
			{
				Refresh();
				return;
			}
			if (m_BasePanel == null)
			{
				m_BasePanel = GetComponentInParent<JingMaiPanel>();
			}
			m_Data = itemData;
			base.gameObject.SetActivate(active: true);
			base.gameObject.name = $"Node_{m_Data.nodeId}";
			if (base.transform.childCount > 1)
			{
				while (base.transform.childCount > 0)
				{
					UnityEngine.Object.DestroyImmediate(base.transform.GetChild(0).gameObject);
				}
			}
			Transform transform = null;
			if (base.transform.childCount > 0)
			{
				transform = base.transform.GetChild(0);
			}
			if (m_NodeType == NodeType.None && transform != null)
			{
				UnityEngine.Object.DestroyImmediate(transform.gameObject);
				transform = null;
			}
			JingMai_node infoById = JingMai_node.GetInfoById(m_Data.nodeId);
			JingMai_node_pos infoById2 = JingMai_node_pos.GetInfoById(m_Data.nodeGroupId);
			NodeType nodeType = ((infoById2.shapeType == 1) ? NodeType.Big : NodeType.Small);
			if (m_NodeType == NodeType.None)
			{
				transform = JingMaiPanel.GetNode(nodeType == NodeType.Big);
			}
			else if (nodeType != m_NodeType)
			{
				if (transform != null)
				{
					JingMaiPanel.ReleaseNode(m_NodeType == NodeType.Big, transform);
				}
				transform = JingMaiPanel.GetNode(nodeType == NodeType.Big);
			}
			m_NodeType = nodeType;
			transform.SetParent(base.transform);
			transform.localScale = Vector3.one;
			transform.localPosition = Vector3.zero;
			InitNodeComponent();
			txt_Name.SetLocalText(Stringlang.GetStr(infoById.nameId));
			m_RectTrans.anchoredPosition = m_BasePanel.GetNodeLocalPos(infoById2.coordinate, !m_Data.isZhouTian);
			if (!m_Data.isZhouTian && m_Data.prevNode != 0)
			{
				infoById = JingMai_node.GetInfoById(m_Data.prevNode);
				if (img_Line == null)
				{
					img_Line = m_BasePanel.GetConnectLine(m_Data.nodeId);
				}
				img_Line.SetActivate(active: false);
				img_Line.gameObject.name = $"Line_{m_Data.nodeId}";
				if (infoById != null)
				{
					img_Line.SetActivate(active: true);
					infoById2 = JingMai_node_pos.GetInfoById(infoById.group);
					Vector2 vector = m_BasePanel.GetNodeLocalPos(infoById2.coordinate) - m_RectTrans.anchoredPosition;
					img_Line.rectTransform.localScale = Vector3.one;
					img_Line.rectTransform.sizeDelta = new Vector2(vector.magnitude, img_Line.rectTransform.sizeDelta.y);
					img_Line.rectTransform.anchoredPosition = m_RectTrans.anchoredPosition;
					img_Line.rectTransform.rotation = Quaternion.FromToRotation(Vector3.right, vector);
				}
			}
			mSelectSprite = go_Select.GetComponent<Image>();
			Refresh();
		}
	}

	private void InitNodeComponent()
	{
		go_Active = base.transform.GetChildComponentRecursively<Transform>("Active").gameObject;
		go_Select = base.transform.GetChildComponentRecursively<Transform>("Select").gameObject;
		txt_Name = base.transform.GetChildComponentRecursively<TextMeshProUGUI>("Txt_Name");
		base.transform.GetChildComponentRecursively<Transform>("Point").GetOrAddComponent<PointerInOutClickComponnet>().On_MouseClick = delegate
		{
			OnClickItem();
		};
	}

	private void Refresh()
	{
		bool flag = JingMaiGraphViewNew.Instance.IsNodeActive(m_Data.nodeId);
		go_Active.SetActivate(flag);
		if (m_Data.isZhouTian)
		{
			txt_Name.SetActivate(flag);
			go_Select.SetActive(value: false);
		}
		else
		{
			go_Select.SetActive(m_BasePanel.SelectNodeId == m_Data.nodeId);
		}
		if (img_Line != null)
		{
			img_Line.sprite = m_BasePanel.sp_Line[flag ? 1 : 0];
		}
		if (m_EffectTrans != null)
		{
			if (m_EffectCo != null)
			{
				StopCoroutine(m_EffectCo);
			}
			m_EffectCo = null;
			ClearEffectAnim();
			JingMaiPanel.ReleaseEffect(m_EffectTrans);
			m_EffectTrans = null;
		}
		if (!m_Data.isZhouTian && !flag && JingMaiGraphViewNew.Instance.IsNodeCanActive(m_Data.nodeId))
		{
			PlayEffect();
		}
	}

	public override void OnClickItem()
	{
		if (!m_Data.isZhouTian || go_Active.activeSelf)
		{
			base.OnClickItem();
			AudioController.PlayBtn("system_jingmaidian");
			if (m_Data.isZhouTian)
			{
				m_BasePanel.panel_ZhouTian.OnNodeSelect(m_Data.nodeId);
			}
			else
			{
				m_BasePanel.OnNodeSelect(m_Data.nodeId);
			}
		}
	}

	public void PlayEffect()
	{
		if (base.transform.childCount != 0)
		{
			Transform child = base.transform.GetChild(0);
			if (m_EffectTrans == null)
			{
				m_EffectTrans = JingMaiPanel.GetEffect();
			}
			ClearEffectAnim();
			m_EffectTrans.SetParent(child);
			m_EffectTrans.SetAsFirstSibling();
			m_EffectTrans.localScale = Vector3.one;
			m_EffectTrans.localPosition = Vector3.zero;
			m_EffectTrans.SetActivate(active: true);
			m_EffectTrans.sizeDelta = child.Find("Point").GetComponent<RectTransform>().sizeDelta;
			Image[] componentsInChildren = m_EffectTrans.GetComponentsInChildren<Image>();
			foreach (Image image in componentsInChildren)
			{
				image.rectTransform.localScale = Vector3.zero;
				image.color = new Color(image.color.r, image.color.g, image.color.b, 1f);
			}
			if (m_EffectCo != null)
			{
				StopCoroutine(m_EffectCo);
			}
			m_EffectCo = StartCoroutine(StartPlayEffect());
		}
	}

	private IEnumerator StartPlayEffect()
	{
		for (int i = 0; i < m_EffectTrans.childCount; i++)
		{
			PlayEffectTween(i);
			yield return new WaitForSecondsRealtime(m_BasePanel.pointEffectDuration / (float)m_EffectTrans.childCount);
		}
	}

	private void PlayEffectTween(int childIndex)
	{
		Image component = m_EffectTrans.GetChild(childIndex).GetComponent<Image>();
		component.rectTransform.localScale = Vector3.one;
		if (m_SequenceDict.ContainsKey(component))
		{
			m_SequenceDict[component].Restart();
			return;
		}
		Sequence sequence = DOTween.Sequence();
		sequence.Append(component.rectTransform.DOScale(Vector3.one * 3f, m_BasePanel.pointEffectDuration).SetEase(Ease.Linear));
		sequence.Join(component.DOFade(0f, m_BasePanel.pointEffectDuration).SetEase(Ease.Linear));
		sequence.SetLoops(-1, LoopType.Restart).SetUpdate(isIndependentUpdate: true);
		sequence.Play();
		m_SequenceDict[component] = sequence;
	}

	private void ClearEffectAnim()
	{
		if (m_SequenceDict.Count > 0)
		{
			foreach (KeyValuePair<Image, Sequence> item in m_SequenceDict)
			{
				item.Value.Kill();
			}
		}
		m_SequenceDict.Clear();
	}

	private bool OnMPEvent(MPEventArgs args)
	{
		if (args.Type == MPETypes.UPDATE_JINGMAI_VIEW && !m_Data.isZhouTian && !JingMaiGraphViewNew.Instance.IsNodeActive(m_Data.nodeId) && JingMaiGraphViewNew.Instance.IsNodeCanActive(m_Data.nodeId) && m_EffectTrans == null)
		{
			PlayEffect();
		}
		return true;
	}

	private void OnDestroy()
	{
	}
}
