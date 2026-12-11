using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato.JingMai;

public class JingMaiDetailPanel : SelectablePanelHolder
{
	public GameObject go_ClickMask;

	[Header("信息界面")]
	public RectTransform panel_Info;

	public Image img_Active;

	public Image img_NameBG;

	public TextMeshProUGUI txt_Name;

	public Color[] color_Name;

	public TextMeshProUGUI txt_Des;

	public RectTransform area_Attri;

	public RectTransform layout_Attri;

	public TextMeshProUGUI txt_InactiveEffect;

	public RectTransform area_Condition;

	public TextMeshProUGUI txt_ConditionDes;

	public RectTransform layout_Condition;

	public TextMeshProUGUI txt_ActiveEffect;

	public TextMeshProUGUI txt_Cost;

	public Button btn_OK;

	public float animTime = 1f;

	private float m_JingMaiAttriWidth = 395f;

	private float m_WuZangAttriWidth = 570f;

	private Sequence m_InfoPanelAnim;

	private bool m_IsOpen;

	[Header("激活动画面板")]
	public GameObject panel_Anim;

	[Space]
	public RectTransform rect_Progress;

	public Image img_Slider;

	public float time_Progress = 2f;

	[Space]
	public RectTransform rect_Success;

	[Space]
	public Material mat_Dissove;

	private Sequence m_Anim;

	private int m_AnimState;

	private List<JingMaiDetailAttriItem> m_AttriItems = new List<JingMaiDetailAttriItem>();

	private List<JingMaiDetailConditionItem> m_ConditionItems = new List<JingMaiDetailConditionItem>();

	private JingMai_node m_Node;

	private JingMaiGraphViewNew GraphView => JingMaiGraphViewNew.Instance;

	private new void Awake()
	{
		base.Awake();
		m_AttriItems = layout_Attri.GetComponentsInChildren<JingMaiDetailAttriItem>().ToList();
		m_ConditionItems = layout_Condition.GetComponentsInChildren<JingMaiDetailConditionItem>().ToList();
		btn_OK.onClick.AddListener(BtnOKClick);
	}

	public void OpenPanel(int nodeId)
	{
		Canvas component = GetComponent<Canvas>();
		if (component != null)
		{
			component.sortingOrder = LearnViewNew.Instance.CanvasSorting + 100;
		}
		m_Node = JingMai_node.GetInfoById(nodeId);
		ShowInfoPanelAnim(isShow: true);
		if (m_Node == null)
		{
			ClosePanel();
			return;
		}
		InitInfoPanel();
		panel_Info.SetActivate(active: true);
		panel_Anim.SetActive(value: false);
		go_ClickMask.SetActive(value: false);
		GraphView.ChangeJingMaiPanelZoomState(canZoom: false);
	}

	private void InitInfoPanel()
	{
		bool flag = GraphView.IsNodeActive(m_Node.id);
		bool flag2 = m_Node.type == 1;
		img_Active.SetActivate(flag);
		img_NameBG.enabled = flag;
		txt_Name.SetLocalText(Stringlang.GetStr(m_Node.nameId));
		txt_Name.color = color_Name[flag ? 1 : 0];
		txt_Des.SetLocalText(Stringlang.GetStr(m_Node.descId));
		area_Attri.sizeDelta = new Vector2(area_Attri.rect.width, flag2 ? m_JingMaiAttriWidth : m_WuZangAttriWidth);
		ShowAttri(flag);
		txt_InactiveEffect.SetActivate(flag2 && !flag);
		area_Condition.SetActivate(!flag);
		txt_ActiveEffect.transform.parent.SetActivate(flag2 && flag);
		txt_Cost.transform.parent.SetActivate(!flag);
		btn_OK.SetActivate(!flag);
		if (flag)
		{
			if (flag2)
			{
				txt_ActiveEffect.SetLocalText(string.Format(LocalString.hasjingmaipoint, m_Node.attriPoint));
			}
			return;
		}
		if (flag2)
		{
			txt_InactiveEffect.SetLocalText(string.Format(LocalString.providejingmaipoint, m_Node.attriPoint));
		}
		ShowCondition();
		bool flag3 = WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.XiuWei) >= GraphView.GetNeedXiuWei(m_Node.id);
		txt_Cost.SetLocalText(GraphView.GetNeedXiuWei(m_Node.id).ToString());
		ColorUtility.TryParseHtmlString(flag3 ? "#F0F0F0" : "#CD4948", out var color);
		txt_Cost.color = color;
		btn_OK.interactable = GraphView.IsNodeCanActive(m_Node.id) && flag3;
	}

	private void ShowAttri(bool isActive)
	{
		foreach (JingMaiDetailAttriItem attriItem in m_AttriItems)
		{
			attriItem.SetActivate(active: false);
		}
		List<NodeAttriItemData> list = (list = GraphView.GetJingMaiNodeAttri(m_Node.id));
		int num = list.Count - m_AttriItems.Count;
		if (num > 0)
		{
			JingMaiDetailAttriItem component = layout_Attri.GetChild(0).GetComponent<JingMaiDetailAttriItem>();
			JingMaiDetailAttriItem jingMaiDetailAttriItem = null;
			for (int i = 0; i < num; i++)
			{
				jingMaiDetailAttriItem = Object.Instantiate(component, layout_Attri);
				m_AttriItems.Add(jingMaiDetailAttriItem);
				jingMaiDetailAttriItem.SetActivate(active: false);
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			m_AttriItems[j].InitItem(list[j], isActive);
		}
	}

	private void ShowCondition()
	{
		foreach (JingMaiDetailConditionItem conditionItem in m_ConditionItems)
		{
			conditionItem.SetActivate(active: false);
		}
		m_ConditionItems[0].InitItem(m_Node.id);
	}

	private void CreateConditionItem()
	{
		JingMaiDetailConditionItem jingMaiDetailConditionItem = Object.Instantiate(layout_Condition.GetChild(0).GetComponent<JingMaiDetailConditionItem>(), layout_Condition);
		m_ConditionItems.Add(jingMaiDetailConditionItem);
		jingMaiDetailConditionItem.SetActivate(active: false);
	}

	private void BtnOKClick()
	{
		if (GraphView.IsNodeCanActive(m_Node.id) && WorldManager.Instance.m_PlayerEntity.m_AttriManager.GetAttriResult(AttriType.XiuWei) >= GraphView.GetNeedXiuWei(m_Node.id))
		{
			ShowProgressAnim(jumpToSuccess: true);
		}
	}

	private void ShowInfoPanelAnim(bool isShow)
	{
		if (m_IsOpen == isShow)
		{
			return;
		}
		m_IsOpen = isShow;
		if (m_InfoPanelAnim != null)
		{
			m_InfoPanelAnim.Kill();
		}
		base.gameObject.SetActive(value: true);
		m_InfoPanelAnim = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		Vector2 endValue = (isShow ? Vector2.zero : new Vector2(0f - panel_Info.rect.width, 0f));
		m_InfoPanelAnim.Append(panel_Info.DOAnchorPos(endValue, 0.25f).SetEase(Ease.Linear));
		if (!isShow)
		{
			m_InfoPanelAnim.AppendCallback(delegate
			{
				base.gameObject.SetActive(value: false);
			});
		}
		m_InfoPanelAnim.Play();
	}

	private void ShowProgressAnim(bool jumpToSuccess = false)
	{
		MainViewSettings.X_Instance?.SetDisableInput(dis: true);
		go_ClickMask.SetActive(value: true);
		panel_Anim.SetActive(value: true);
		rect_Progress.SetActivate(active: true);
		rect_Success.SetActivate(active: false);
		img_Slider.fillAmount = 0f;
		rect_Progress.localScale = Vector3.one;
		CanvasGroup cg = rect_Progress.GetOrAddComponent<CanvasGroup>();
		cg.alpha = 0f;
		if (jumpToSuccess)
		{
			ShowSuccessAnim();
			return;
		}
		m_AnimState = 1;
		m_Anim = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		m_Anim.Append(DOTween.To(() => 0f, delegate(float a)
		{
			cg.alpha = a;
		}, 1f, 0.25f)).Append(img_Slider.DOFillAmount(1f, time_Progress).SetEase(Ease.Linear)).Append(rect_Progress.DOScale(Vector3.zero, 0.25f))
			.AppendCallback(ShowSuccessAnim);
	}

	private void ShowSuccessAnim()
	{
		GraphView.ActiveNode(m_Node.group);
		AudioController.PlayBtn("system_jingmaijhcg");
		rect_Progress.SetActivate(active: false);
		rect_Success.SetActivate(active: true);
		rect_Success.localScale = Vector3.zero;
		CanvasGroup cg = rect_Success.GetOrAddComponent<CanvasGroup>();
		cg.alpha = 0f;
		m_AnimState = 2;
		m_Anim = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		m_Anim.Append(DOTween.To(() => 0, delegate(int a)
		{
			cg.alpha = a;
		}, 1, 0.25f)).Join(rect_Success.DOScale(Vector3.one, 0.25f)).AppendInterval(0.5f)
			.AppendCallback(ShowInfoPanelSuccessAnim);
	}

	private void ShowInfoPanelSuccessAnim()
	{
		panel_Anim.SetActive(value: false);
		btn_OK.interactable = false;
		m_AnimState = 3;
		m_Anim = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		foreach (Graphic graphic in area_Condition.GetComponentsInChildren<Graphic>().ToList())
		{
			if (graphic.GetComponent<TMP_SubMeshUI>() != null)
			{
				continue;
			}
			if (graphic is TextMeshProUGUI)
			{
				CanvasGroup cg = graphic.GetOrAddComponent<CanvasGroup>();
				cg.alpha = 1f;
				m_Anim.Join(DOTween.To(() => 1f, delegate(float a)
				{
					cg.alpha = a;
				}, 0f, 1f).OnComplete(delegate
				{
					cg.alpha = 1f;
				}));
			}
			else
			{
				Material originMat = graphic.material;
				graphic.material = new Material(mat_Dissove);
				m_Anim.Join(DOTween.To(() => 0f, delegate(float v)
				{
					graphic.material.SetFloat("_DissolveFactor", v);
				}, 8f, 1f).OnComplete(delegate
				{
					graphic.material = originMat;
				}));
			}
		}
		m_Anim.AppendCallback(RefreshInfoPanel);
	}

	private void RefreshInfoPanel()
	{
		m_Anim = null;
		m_AnimState = 0;
		img_Active.SetActivate(active: true);
		img_NameBG.enabled = true;
		txt_Name.color = color_Name[1];
		foreach (JingMaiDetailAttriItem attriItem in m_AttriItems)
		{
			attriItem.ChangeFontColor(isActive: true);
		}
		if (m_Node.type == 1)
		{
			txt_InactiveEffect.SetActivate(active: false);
			txt_ActiveEffect.transform.parent.SetActivate(active: true);
		}
		area_Condition.SetActivate(active: false);
		txt_Cost.transform.parent.SetActivate(active: false);
		btn_OK.SetActivate(active: false);
		MainViewSettings.X_Instance?.SetDisableInput(dis: false);
		go_ClickMask.SetActive(value: false);
		MPEventArgs args = new MPEventArgs(MPETypes.UPDATE_JINGMAI_VIEW);
		MPEventManager.Instance.AddNewEvent(args);
	}

	private void KillAnim()
	{
		if (m_AnimState == 1)
		{
			GraphView.ActiveNode(m_Node.group);
		}
		if (m_AnimState == 3 && !m_Anim.IsComplete())
		{
			List<Graphic> list = area_Condition.GetComponentsInChildren<Graphic>().ToList();
			CanvasGroup canvasGroup = null;
			foreach (Graphic item in list)
			{
				if (item.GetComponent<TMP_SubMeshUI>() != null)
				{
					continue;
				}
				if (item is TextMeshProUGUI)
				{
					canvasGroup = item.GetComponent<CanvasGroup>();
					if (canvasGroup != null)
					{
						canvasGroup.alpha = 1f;
					}
				}
				else
				{
					item.material = null;
				}
			}
		}
		m_Anim.Kill();
		panel_Anim.SetActive(value: false);
		RefreshInfoPanel();
	}

	public void ClosePanel(bool isEnforce = false)
	{
		GraphView?.ChangeJingMaiPanelZoomState(canZoom: true);
		if (m_Anim != null)
		{
			KillAnim();
			return;
		}
		go_ClickMask.SetActive(value: false);
		if (isEnforce)
		{
			if (m_InfoPanelAnim != null)
			{
				m_InfoPanelAnim.Kill();
			}
			panel_Info.anchoredPosition = new Vector2(0f - panel_Info.rect.width, 0f);
			base.gameObject.SetActive(value: false);
			m_IsOpen = false;
		}
		else
		{
			ShowInfoPanelAnim(isShow: false);
		}
	}
}
