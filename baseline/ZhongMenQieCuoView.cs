using System;
using System.Collections;
using DG.Tweening;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ZhongMenQieCuoView : Form
{
	public RectTransform bgMask;

	public PointerInOutClickComponnet m_KaiShiZhanDouBtn;

	public Button m_LeaveBtn;

	public Button m_ChaKanBtn;

	public TextMeshProUGUI m_ChangCi;

	public TextMeshProUGUI m_PlayerName;

	public TextMeshProUGUI m_NpcName;

	public RectTransform m_Npclihuibg;

	public RectTransform m_Playerlihuibg;

	public Image m_Npclihui;

	public Image m_Playerlihui;

	public Image m_Quan1;

	public Image m_Quan2;

	public Image m_Quan3;

	public Sprite m_KaiShiZhanDouBtnActive;

	public Sprite m_KaiShiZhanDouBtnUnActive;

	private Sequence m_S1;

	private Sequence m_S2;

	private Sequence m_S3;

	private bool doCloseAnim;

	private Sequence openAnimSequece;

	public NpcEntity m_TargetNpc;

	private Action m_FinishAction;

	public Action m_StartAction;

	public Action m_ExitAction;

	private bool m_ShowEffect;

	protected override void Awake()
	{
		base.Awake();
		m_KaiShiZhanDouBtn.On_MouseIn = delegate
		{
			m_KaiShiZhanDouBtn.GetComponent<Image>().sprite = m_KaiShiZhanDouBtnActive;
			ShowEffect(show: true);
		};
		m_KaiShiZhanDouBtn.On_MouseOut = delegate
		{
			m_KaiShiZhanDouBtn.GetComponent<Image>().sprite = m_KaiShiZhanDouBtnUnActive;
			ShowEffect(show: false);
		};
		m_KaiShiZhanDouBtn.On_MouseClick = delegate
		{
			OnKaiShiZhanDou();
		};
		m_LeaveBtn.onClick.RemoveAllListeners();
		m_LeaveBtn.onClick.AddListener(delegate
		{
			OnLeave();
		});
		m_ChaKanBtn.onClick.RemoveAllListeners();
		m_ChaKanBtn.onClick.AddListener(delegate
		{
			OnChaKan();
		});
		doCloseAnim = false;
		CanvasGroup bgMaskCanvasGroup = bgMask.GetComponent<CanvasGroup>();
		bgMaskCanvasGroup.alpha = 0f;
		openAnimSequece = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => bgMaskCanvasGroup.alpha, delegate(float v)
		{
			bgMaskCanvasGroup.alpha = v;
		}, 1f, 0.25f));
	}

	protected override void Update()
	{
		base.Update();
		if (!m_ShowEffect)
		{
			return;
		}
		if (m_S1 == null)
		{
			CanvasGroup cg = m_Quan1.GetOrAddComponent<CanvasGroup>();
			m_S1 = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(m_Quan1.rectTransform.DOScale(1.5f, 0.5f))
				.Join(cg.DOFade(0f, 0.5f))
				.OnComplete(delegate
				{
					m_Quan1.rectTransform.localScale = Vector3.one;
					cg.alpha = 1f;
					m_S1 = null;
				});
		}
		if (m_S2 == null)
		{
			CanvasGroup cg2 = m_Quan2.GetOrAddComponent<CanvasGroup>();
			m_S2 = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(m_Quan2.rectTransform.DOScale(1.5f, 0.5f))
				.Join(cg2.DOFade(0f, 0.5f))
				.OnComplete(delegate
				{
					m_Quan2.rectTransform.localScale = Vector3.one;
					cg2.alpha = 1f;
					m_S2 = null;
				});
		}
		if (m_S3 == null)
		{
			CanvasGroup cg3 = m_Quan3.GetOrAddComponent<CanvasGroup>();
			m_S3 = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(m_Quan3.rectTransform.DOScale(1.5f, 0.5f))
				.Join(cg3.DOFade(0f, 0.5f))
				.OnComplete(delegate
				{
					m_Quan3.rectTransform.localScale = Vector3.one;
					cg3.alpha = 1f;
					m_S3 = null;
				});
		}
	}

	private void ShowEffect(bool show)
	{
		m_ShowEffect = show;
		if (!show)
		{
			m_S1?.Kill();
			m_S2?.Kill();
			m_S3?.Kill();
			m_S1 = null;
			m_S2 = null;
			m_S3 = null;
			m_Quan1.rectTransform.localScale = Vector3.one;
			m_Quan2.rectTransform.localScale = Vector3.one;
			m_Quan3.rectTransform.localScale = Vector3.one;
		}
		else
		{
			StartCoroutine(DoEffect());
		}
	}

	private IEnumerator DoEffect()
	{
		if (m_S1 == null)
		{
			CanvasGroup cg = m_Quan1.GetOrAddComponent<CanvasGroup>();
			cg.alpha = 1f;
			m_S1 = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(m_Quan1.rectTransform.DOScale(1.5f, 0.5f))
				.Join(cg.DOFade(0f, 0.5f))
				.OnComplete(delegate
				{
					m_Quan1.rectTransform.localScale = Vector3.one;
					cg.alpha = 1f;
					m_S1 = null;
				});
		}
		yield return new WaitForSeconds(0.25f);
		if (m_S2 == null)
		{
			CanvasGroup cg2 = m_Quan2.GetOrAddComponent<CanvasGroup>();
			cg2.alpha = 1f;
			m_S2 = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(m_Quan2.rectTransform.DOScale(1.5f, 0.5f))
				.Join(cg2.DOFade(0f, 0.5f))
				.OnComplete(delegate
				{
					m_Quan2.rectTransform.localScale = Vector3.one;
					cg2.alpha = 1f;
					m_S2 = null;
				});
		}
		yield return new WaitForSeconds(0.25f);
		if (m_S3 == null)
		{
			CanvasGroup cg3 = m_Quan3.GetOrAddComponent<CanvasGroup>();
			cg3.alpha = 1f;
			m_S3 = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(m_Quan3.rectTransform.DOScale(1.5f, 0.5f))
				.Join(cg3.DOFade(0f, 0.5f))
				.OnComplete(delegate
				{
					m_Quan3.rectTransform.localScale = Vector3.one;
					cg3.alpha = 1f;
					m_S3 = null;
				});
		}
	}

	private void OnChaKan()
	{
		if (m_TargetNpc != null)
		{
			Singleton<NpcInteractionSystem>.Instance.OpenNpcInteractionView(m_TargetNpc);
		}
	}

	private void OnLeave()
	{
		(HintUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_MEESAGEBOX, "MessageBox") as MessageBox).Show(LocalString.leave2, delegate
		{
			OnClickClose();
			Singleton<BuYeJingManager>.Instance.m_PKViewContinue = false;
			m_FinishAction?.Invoke();
		});
	}

	private void OnKaiShiZhanDou()
	{
		Singleton<BuYeJingManager>.Instance.m_PKViewContinue = true;
		m_FinishAction?.Invoke();
		m_FinishAction = null;
		m_StartAction?.Invoke();
		m_StartAction = null;
		OnClickClose();
	}

	public void SetLeiTaiTarget(NpcEntity npcEntity, int changci, Action action = null)
	{
		m_TargetNpc = npcEntity;
		m_ChangCi.SetLocalText(LocalString.changci, Tools.NumberToChinese(changci));
		m_FinishAction = action;
		m_PlayerName.SetLocalText(WorldManager.Instance.m_PlayerEntity.GetNpcName());
		m_NpcName.SetLocalText(npcEntity.GetNpcName());
		if (npcEntity.m_NpcPrototypeBase != null)
		{
			m_Npclihui.sprite = Tools.GetIconSprite(IconType.IT_CHATPORTRAIT, npcEntity.GetHeadIcon().ToString());
			m_Npclihui.SetNativeSize();
		}
		Vector2 anchoredPosition = m_Playerlihuibg.anchoredPosition;
		m_Playerlihuibg.anchoredPosition = anchoredPosition + new Vector2(-2000f, 0f);
		CanvasGroup orAddComponent = m_Playerlihuibg.GetOrAddComponent<CanvasGroup>();
		orAddComponent.alpha = 0f;
		Vector2 anchoredPosition2 = m_Npclihuibg.anchoredPosition;
		m_Npclihuibg.anchoredPosition = anchoredPosition2 + new Vector2(2000f, 0f);
		CanvasGroup orAddComponent2 = m_Npclihuibg.GetOrAddComponent<CanvasGroup>();
		orAddComponent2.alpha = 0f;
		m_ChaKanBtn.SetActivate(active: false);
		DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Join(orAddComponent.DOFade(1f, 0.3f))
			.Join(orAddComponent2.DOFade(1f, 0.3f));
		DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Join(m_Playerlihuibg.DOAnchorPosX(anchoredPosition.x, 0.5f))
			.Join(m_Npclihuibg.DOAnchorPosX(anchoredPosition2.x, 0.5f))
			.SetEase(Ease.InOutBack)
			.OnComplete(delegate
			{
				m_ChaKanBtn.SetActivate(active: true);
			});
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
				m_ExitAction?.Invoke();
				m_ExitAction = null;
				if (!SafeClose())
				{
					Close();
				}
			});
	}

	public override FormType GetFormType()
	{
		return FormType.ZhongMenQieCuoView;
	}
}
