using System.Collections.Generic;
using DG.Tweening;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TeJiPartView : MonoBehaviour
{
	public List<RectTransform> zhanshuGroups;

	public List<RectTransform> xueshiGroups;

	public List<RectTransform> jiyiGroups;

	public List<RectTransform> shenghuoGroups;

	public RectTransform scrollView;

	public RectTransform content;

	public CanvasScaler canvasScaler;

	public TextMeshProUGUI levetext;

	public TextMeshProUGUI nametext;

	public TextMeshProUGUI shuxinyaoqiutext;

	public TextMeshProUGUI desctext;

	public TextMeshProUGUI xiaoguotext;

	public TextMeshProUGUI jieshuotiaojiantext;

	public RectTransform m_RightPanel;

	public Button m_CloseRightPanelBtn;

	private List<RectTransform> allGroups = new List<RectTransform>();

	private Dictionary<string, List<RectTransform>> groupCountRectTransformDic = new Dictionary<string, List<RectTransform>>();

	private Dictionary<AttriType, List<RectTransform>> attritypeGroupRectTransformDic = new Dictionary<AttriType, List<RectTransform>>();

	private List<UITejiItem> m_UITeJiItems = new List<UITejiItem>();

	[HideInInspector]
	public UITejiItem m_SelectedUITeJiItem;

	[SerializeField]
	private float m_TargetScale = 0.5f;

	[SerializeField]
	private float m_Scale = 1f;

	[SerializeField]
	private float m_MaxScale = 1f;

	[SerializeField]
	private float m_MinScale = 0.3f;

	[SerializeField]
	private float m_ScaleDelta = 0.2f;

	[SerializeField]
	private float m_ScaleSpeed = 3f;

	[SerializeField]
	private Vector2 m_ContentOriginSize;

	[SerializeField]
	private Vector2 m_MouseLocalPoint;

	[SerializeField]
	private Vector2 markPointRatio;

	[SerializeField]
	private Vector2 markPoint;

	private Vector3 m_RightPanelOriginPos;

	private Sequence m_RightPannelSq;

	private void Awake()
	{
	}

	private void OnClickBtnDianJi()
	{
		AudioController.PlayBtn("system_tejidian");
	}

	private void Update()
	{
	}

	public void OnOpen()
	{
		AudioController.PlayBtn("system_tejikai");
		base.gameObject.SetActivate(active: true);
		RefreshAllGroup();
		if (m_SelectedUITeJiItem != null)
		{
			m_SelectedUITeJiItem.OnClick();
		}
	}

	public void OnClose()
	{
		base.gameObject.SetActivate(active: false);
		foreach (UITejiItem uITeJiItem in m_UITeJiItems)
		{
			uITeJiItem.OnClose();
		}
		Object.Destroy(base.gameObject);
	}

	private void OnZoomInOut()
	{
		if (Input.mouseScrollDelta.magnitude > 0f)
		{
			if (Input.mouseScrollDelta.y > 0f)
			{
				m_TargetScale += m_ScaleDelta;
			}
			else
			{
				m_TargetScale -= m_ScaleDelta;
			}
			if (m_TargetScale > m_MaxScale)
			{
				m_TargetScale = m_MaxScale;
			}
			if (m_TargetScale < m_MinScale)
			{
				m_TargetScale = m_MinScale;
			}
			RectTransformUtility.ScreenPointToLocalPointInRectangle(content, Input.mousePosition, null, out m_MouseLocalPoint);
			markPointRatio = m_MouseLocalPoint / content.sizeDelta;
		}
		if (Mathf.Abs(m_Scale - m_TargetScale) <= 0.01f)
		{
			m_Scale = m_TargetScale;
		}
		else
		{
			m_Scale = Mathf.Lerp(m_Scale, m_TargetScale, m_ScaleSpeed * Time.deltaTime);
		}
		markPoint = content.anchoredPosition + new Vector2(markPointRatio.x * content.sizeDelta.x, markPointRatio.y * content.sizeDelta.y);
		content.sizeDelta = m_Scale * m_ContentOriginSize;
		Vector2 vector = content.anchoredPosition + new Vector2(markPointRatio.x * content.sizeDelta.x, markPointRatio.y * content.sizeDelta.y);
		content.anchoredPosition -= vector - markPoint;
	}

	private void InitGroup(RectTransform rectTransform)
	{
		string text = rectTransform.name;
		AttriType key = (AttriType)int.Parse(text.Split("_")[2]);
		if (!groupCountRectTransformDic.ContainsKey(text))
		{
			groupCountRectTransformDic[text] = new List<RectTransform>();
		}
		if (!attritypeGroupRectTransformDic.ContainsKey(key))
		{
			attritypeGroupRectTransformDic[key] = new List<RectTransform>();
		}
		Transform child = rectTransform.GetChild(0);
		for (int i = 0; i < child.childCount; i++)
		{
			RectTransform component = child.GetChild(i).GetComponent<RectTransform>();
			component.gameObject.SetActivate(active: false);
			groupCountRectTransformDic[text].Add(component);
			attritypeGroupRectTransformDic[key].Add(component);
		}
	}

	public void OnTejiItemClick(UITejiItem uITejiItem)
	{
		if (!(uITejiItem == null))
		{
			if (m_SelectedUITeJiItem != null && m_SelectedUITeJiItem != uITejiItem)
			{
				m_SelectedUITeJiItem.OnUnClick();
			}
			m_SelectedUITeJiItem = uITejiItem;
			RefreshTeJiDetail();
		}
	}

	public void RefreshAllGroup()
	{
		m_UITeJiItems.Clear();
		foreach (KeyValuePair<AttriType, List<RectTransform>> item in attritypeGroupRectTransformDic)
		{
			AttriType key = item.Key;
			List<StuntPrototype> byAttriType = StuntPrototype.GetByAttriType(key);
			int count = byAttriType.Count;
			if (count <= 0)
			{
				continue;
			}
			RectTransform rectTransform = attritypeGroupRectTransformDic[key][count - 1];
			rectTransform.gameObject.SetActivate(active: true);
			if (rectTransform.childCount < count)
			{
				if (Debuger.EnableLog)
				{
					Debuger.LogError("特技格子数量小于特技数量，请检查UI是否正确");
				}
				break;
			}
			for (int i = 0; i < byAttriType.Count; i++)
			{
				StuntPrototype stuntPrototype = byAttriType[i];
				Transform child = rectTransform.GetChild(i);
				UITejiItem uITejiItem = child.GetComponent<UITejiItem>();
				if (uITejiItem == null)
				{
					uITejiItem = child.gameObject.AddComponent<UITejiItem>();
				}
				uITejiItem.SetData(this, stuntPrototype, WorldManager.Instance.m_PlayerEntity);
				m_UITeJiItems.Add(uITejiItem);
			}
		}
	}

	public void UnSelect()
	{
		if (m_SelectedUITeJiItem != null)
		{
			m_SelectedUITeJiItem.OnUnClick();
			m_SelectedUITeJiItem = null;
		}
		RefreshTeJiDetail();
	}

	public void RefreshTeJiDetail()
	{
		if (m_SelectedUITeJiItem == null)
		{
			if (m_RightPannelSq != null)
			{
				m_RightPannelSq.Kill();
				m_RightPannelSq = null;
			}
			Vector3 pos = m_RightPanel.anchoredPosition;
			Vector3 targetPos = m_RightPanelOriginPos - Vector3.right * 1000f;
			float progres = 0f;
			m_RightPannelSq = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => progres, delegate(float v)
			{
				m_RightPanel.anchoredPosition = Vector3.Lerp(pos, targetPos, v);
			}, 1f, 0.5f))
				.AppendCallback(delegate
				{
					m_RightPannelSq = null;
					m_RightPanel.SetActivate(active: false);
				});
			m_CloseRightPanelBtn.SetActivate(active: false);
			return;
		}
		m_RightPanel.SetActivate(active: true);
		StuntPrototype stuntPrototype = m_SelectedUITeJiItem.stuntPrototype;
		levetext.SetLocalText(LocalString.stage2, LocalStringArray.RarityDes[stuntPrototype.level - 1]);
		nametext.SetLocalText(Stringlang.GetStr(stuntPrototype.name));
		desctext.SetLocalText(Stringlang.GetStr(stuntPrototype.description));
		xiaoguotext.SetLocalText(Stringlang.GetStr(stuntPrototype.stunteffect));
		jieshuotiaojiantext.SetLocalText(Stringlang.GetStr(stuntPrototype.unlockcondition));
		shuxinyaoqiutext.SetLocalText("");
		if (!string.IsNullOrEmpty(stuntPrototype.precondition))
		{
			string[] array = stuntPrototype.precondition.Split('|');
			if (int.Parse(array[0]) == 18)
			{
				shuxinyaoqiutext.SetLocalText(GetConditionNpcAttriStr(array));
			}
		}
		if (m_RightPannelSq != null)
		{
			m_RightPannelSq.Kill();
			m_RightPannelSq = null;
		}
		Vector3 pos2 = m_RightPanel.anchoredPosition;
		Vector3 targetPos2 = m_RightPanelOriginPos;
		float progres2 = 0f;
		m_RightPannelSq = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => progres2, delegate(float v)
		{
			m_RightPanel.anchoredPosition = Vector3.Lerp(pos2, targetPos2, v);
		}, 1f, 0.5f))
			.AppendCallback(delegate
			{
				m_RightPannelSq = null;
			});
		m_CloseRightPanelBtn.SetActivate(active: true);
	}

	private string GetConditionNpcAttriStr(string[] condtionDetail)
	{
		int.Parse(condtionDetail[1]);
		int num = int.Parse(condtionDetail[2]);
		int num2 = int.Parse(condtionDetail[3]);
		_ = condtionDetail[4];
		return string.Format(LocalString.condition, LocalStringArray.m_AttrName[num], num2);
	}
}
