using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
// 还原补丁：原工程同时引用 DOTween 与 Unity.VisualScripting，反编译器丢失了类型限定
using Sequence = DG.Tweening.Sequence;
using Excalibur;
using SweetPotato;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class XuanShangBangView : Form
{
	public static XuanShangBangView Instance;

	public RectTransform bgMask;

	public Button closeBtn;

	public Button m_NextPage;

	public Button m_LastPage;

	public Button btn_Cancle;

	public Button btn_Mark;

	public List<RectTransform> m_XuanShangLingRects = new List<RectTransform>();

	public Sprite m_YiJieShouSp;

	public Sprite m_YiWanChengSp;

	public Sprite m_XuanHongSp;

	public Sprite m_Weituo;

	public Sprite m_Xuanshang;

	public TextMeshProUGUI m_ShuaXingShiJianText;

	private List<XuanShangLingItem> m_XuanShangLingItems = new List<XuanShangLingItem>();

	private bool doCloseAnim;

	private Sequence openAnimSequece;

	private long m_CurNpcId;

	private int m_CurrentPageIndex = -1;

	public bool IsCancelQuest { get; private set; }

	public bool IsMarkQuest { get; private set; }

	private new void OnEnable()
	{
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.XuanShang);
		CommonTipView.Instance?.m_TextMeshLinkTip?.HideTip();
	}

	private new void OnDisable()
	{
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.XuanShang);
		CommonTipView.Instance?.m_TextMeshLinkTip?.HideTip();
	}

	protected override bool OnMPEventHandler(MPEventArgs args)
	{
		switch (args.Type)
		{
		case MPETypes.REFRESH_XUANSHANGBANG:
			if (m_CurNpcId > 0)
			{
				AppGame.Instance.StartCoroutine(WaitForRefresh());
			}
			break;
		case MPETypes.XUANSHANGBANG_ACCEPT_ONE:
			if (m_CurNpcId <= 0 || args.Params.Count <= 0 || !(args.Params[0] is XuanShangQuest))
			{
				break;
			}
			foreach (XuanShangLingItem xuanShangLingItem in m_XuanShangLingItems)
			{
				if (xuanShangLingItem.m_XuanShangQuest == args.Params[0] as XuanShangQuest)
				{
					xuanShangLingItem.Refresh();
				}
			}
			break;
		}
		return true;
	}

	public IEnumerator WaitForRefresh()
	{
		yield return null;
		yield return null;
		yield return null;
		RefreshXuanShangBang(m_CurNpcId);
	}

	protected override void Awake()
	{
		base.Awake();
		Instance = this;
		closeBtn.onClick.RemoveAllListeners();
		closeBtn.onClick.AddListener(OnClickClose);
		m_NextPage.onClick.RemoveAllListeners();
		m_NextPage.onClick.AddListener(delegate
		{
			ChangePage(1);
		});
		m_NextPage.gameObject.SetActive(value: false);
		m_LastPage.onClick.RemoveAllListeners();
		m_LastPage.onClick.AddListener(delegate
		{
			ChangePage(-1);
		});
		m_LastPage.gameObject.SetActive(value: false);
		btn_Cancle.onClick.RemoveAllListeners();
		btn_Cancle.onClick.AddListener(OnCancelQuestClick);
		btn_Cancle.SetActivate(active: false);
		btn_Mark.onClick.RemoveAllListeners();
		btn_Mark.onClick.AddListener(OnMarkQuestClick);
		btn_Mark.SetActivate(active: false);
		doCloseAnim = false;
		CanvasGroup bgMaskCanvasGroup = bgMask.GetComponent<CanvasGroup>();
		bgMaskCanvasGroup.alpha = 0f;
		openAnimSequece = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => bgMaskCanvasGroup.alpha, delegate(float v)
		{
			bgMaskCanvasGroup.alpha = v;
		}, 1f, 0.25f));
		m_XuanShangLingItems.Clear();
		foreach (RectTransform xuanShangLingRect in m_XuanShangLingRects)
		{
			XuanShangLingItem orAddComponent = xuanShangLingRect.GetOrAddComponent<XuanShangLingItem>();
			m_XuanShangLingItems.Add(orAddComponent);
		}
	}

	protected override void Update()
	{
		base.Update();
		float num = (float)(PlayerQuest.mainQuestTimeSecond - (double)Excalibur.Singleton<XuanShangManager>.Instance.m_LastUpdateCanRefreshCountTime);
		double realTime = Mathf.Max(0f, Tools.mDay / Tools.mMin * 1f + (float)Excalibur.Singleton<XuanShangManager>.Instance.m_LastUpdateCanRefreshCountTime);
		if (Tools.mDay / Tools.mMin <= num)
		{
			m_ShuaXingShiJianText?.SetLocalText("");
		}
		else
		{
			m_ShuaXingShiJianText?.SetLocalText(Tools.GetGameTimeDate(realTime));
		}
	}

	protected override void OnOpen()
	{
		base.OnOpen();
	}

	public void RefreshXuanShangBang(long npcId)
	{
		m_CurNpcId = npcId;
		Excalibur.Singleton<XuanShangManager>.Instance?.CheckBangXuanShang(m_CurNpcId);
		ChangePage(0);
		if (CanShowBuKuaiButton())
		{
			btn_Cancle.SetActivate(active: true);
			btn_Mark.SetActivate(active: true);
			CancelButtonState();
		}
		else
		{
			btn_Cancle.SetActivate(active: false);
			btn_Mark.SetActivate(active: false);
		}
	}

	private List<XuanShangQuest> GetXuanShangQuests()
	{
		List<XuanShangQuest> acceptedXuanShangQuests = Excalibur.Singleton<XuanShangManager>.Instance.m_AcceptedXuanShangQuests;
		acceptedXuanShangQuests = acceptedXuanShangQuests.Where((XuanShangQuest e) => e.m_NpcId == m_CurNpcId).ToList();
		acceptedXuanShangQuests.AddRange(Excalibur.Singleton<XuanShangManager>.Instance.m_FinishedXuanShangQuests.Where((XuanShangQuest e) => e.m_NpcId == m_CurNpcId));
		if (Excalibur.Singleton<XuanShangManager>.Instance.m_BangXuanShangQuests.ContainsKey(m_CurNpcId))
		{
			acceptedXuanShangQuests.AddRange(Excalibur.Singleton<XuanShangManager>.Instance.m_BangXuanShangQuests[m_CurNpcId]);
		}
		acceptedXuanShangQuests = acceptedXuanShangQuests.Where((XuanShangQuest e) => !e.m_NotShowOnXuanShangBangView).ToList();
		HashSet<XuanShangQuest> hashSet = new HashSet<XuanShangQuest>();
		hashSet.AddRange(acceptedXuanShangQuests);
		acceptedXuanShangQuests = hashSet.ToList();
		acceptedXuanShangQuests.Sort(delegate(XuanShangQuest v1, XuanShangQuest v2)
		{
			if (v1.m_InitTime == v2.m_InitTime)
			{
				return 0;
			}
			return (v1.m_InitTime > v2.m_InitTime) ? 1 : (-1);
		});
		return acceptedXuanShangQuests;
	}

	private void ChangePage(int pageOffset)
	{
		if (IsCancelQuest || IsMarkQuest)
		{
			CancelButtonState();
		}
		int num = Mathf.CeilToInt((float)GetXuanShangQuests().Count / 6f);
		int num2 = m_CurrentPageIndex + pageOffset;
		if (num2 <= 1)
		{
			num2 = 1;
			m_LastPage.gameObject.SetActive(value: false);
		}
		else
		{
			m_LastPage.gameObject.SetActive(value: true);
		}
		if (num2 >= num)
		{
			num2 = num;
			m_NextPage.gameObject.SetActive(value: false);
		}
		else
		{
			m_NextPage.gameObject.SetActive(value: true);
		}
		m_CurrentPageIndex = num2;
		RefreshList(num2);
	}

	private void RefreshList(int pageIndex = 1)
	{
		List<XuanShangQuest> xuanShangQuests = GetXuanShangQuests();
		if (xuanShangQuests.Count <= 0)
		{
			foreach (XuanShangLingItem xuanShangLingItem in m_XuanShangLingItems)
			{
				xuanShangLingItem?.Hide();
			}
			return;
		}
		int num = 0;
		for (int i = 6 * (pageIndex - 1); i < 6 * pageIndex; i++)
		{
			if (i >= xuanShangQuests.Count)
			{
				m_XuanShangLingItems[num++].Hide();
			}
			else if (num < m_XuanShangLingItems.Count)
			{
				m_XuanShangLingItems[num++].SetData(m_CurNpcId, xuanShangQuests[i]);
			}
		}
	}

	public void OnClickClose()
	{
		if (doCloseAnim || (openAnimSequece != null && openAnimSequece.IsPlaying()))
		{
			return;
		}
		doCloseAnim = true;
		CanvasGroup bgMaskCanvasGroup = bgMask.GetComponent<CanvasGroup>();
		bgMaskCanvasGroup.alpha = 1f;
		DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => bgMaskCanvasGroup.alpha, delegate(float v)
		{
			bgMaskCanvasGroup.alpha = v;
		}, 0f, 0.25f))
			.AppendCallback(delegate
			{
				if (!SafeClose())
				{
					Close();
				}
			});
		CancelButtonState();
	}

	protected override void OnClose()
	{
		base.OnClose();
	}

	private void OnCancelQuestClick()
	{
		if (IsMarkQuest)
		{
			CancelButtonState();
		}
		if (!WorldManager.Instance.m_PlayerEntity.m_StuntManager.HaveStunt(10103L))
		{
			(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).ItemUseResultPop.ShowPop(LocalString.cantcancelxuanshang);
			return;
		}
		IsCancelQuest = !IsCancelQuest;
		ChangeButtonState(IsCancelQuest, btn_Cancle);
	}

	private void OnMarkQuestClick()
	{
		if (IsCancelQuest)
		{
			CancelButtonState();
		}
		if (!WorldManager.Instance.m_PlayerEntity.m_StuntManager.HaveStunt(10105L))
		{
			(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).ItemUseResultPop.ShowPop(LocalString.bukuailv);
			return;
		}
		if (Excalibur.Singleton<XuanShangManager>.Instance.HasMarkedQuest())
		{
			(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_COMMON_TIP_VIEW, "CommonTipView") as CommonTipView).ItemUseResultPop.ShowPop(LocalString.yixuanhong3);
			return;
		}
		IsMarkQuest = !IsMarkQuest;
		ChangeButtonState(IsMarkQuest, btn_Mark);
	}

	public void CancelButtonState()
	{
		IsCancelQuest = false;
		ChangeButtonState(isSelect: false, btn_Cancle);
		IsMarkQuest = false;
		ChangeButtonState(isSelect: false, btn_Mark);
	}

	private void ChangeButtonState(bool isSelect, Button button)
	{
		button.transform.Find("Select").SetActivate(isSelect);
	}

	private bool CanShowBuKuaiButton()
	{
		return m_CurNpcId == 75155;
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_XUANSHANGBANG;
	}
}
