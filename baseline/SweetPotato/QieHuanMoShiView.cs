using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class QieHuanMoShiView : Form
{
	public Image bgMask;

	public Button m_YaoGanBtn;

	public Button m_ChuanTongBtn;

	public Button m_XuanZeBtn;

	private Image m_YaoGanSelectImg;

	private Image m_ChuanTongSelectImg;

	private bool m_IsSelectYaoGan = true;

	private bool doCloseAnim;

	private Sequence openAnimSequece;

	private List<Toggle> toggles = new List<Toggle>();

	private List<XiaoxiItem> m_XiaoxiItems = new List<XiaoxiItem>();

	private int lastToggleOnIndex;

	protected override void Awake()
	{
		base.Awake();
		m_YaoGanSelectImg = m_YaoGanBtn.transform.FindChildCustom<Image>("select");
		m_YaoGanBtn.onClick.AddListener(delegate
		{
			m_IsSelectYaoGan = true;
			m_YaoGanSelectImg.SetActivate(m_IsSelectYaoGan);
			m_ChuanTongSelectImg.SetActivate(!m_IsSelectYaoGan);
		});
		m_ChuanTongSelectImg = m_ChuanTongBtn.transform.FindChildCustom<Image>("select");
		m_ChuanTongBtn.onClick.AddListener(delegate
		{
			m_IsSelectYaoGan = false;
			m_YaoGanSelectImg.SetActivate(m_IsSelectYaoGan);
			m_ChuanTongSelectImg.SetActivate(!m_IsSelectYaoGan);
		});
		m_XuanZeBtn.onClick.AddListener(delegate
		{
			AppGame.Instance.m_LockCameraView = !m_IsSelectYaoGan;
			GameSaving.Instance.m_LockCameraView = AppGame.Instance.m_LockCameraView;
			if (AppGame.Instance.m_LockCameraView)
			{
				WorldManager.Instance?.ShowOrHideCursor(show: false);
				WorldManager.Instance?.m_PlayerVMFreeCamera?.SetEnable(enable: true);
				WorldManager.Instance?.m_PlayerVMFreeCamera?.SetFollowTarget(PlayerController.Instance.transform);
				WorldManager.Instance?.m_PlayerVMFreeCamera?.InitCameraDistance();
			}
			else
			{
				WorldManager.Instance?.ShowOrHideCursor(show: true);
				WorldManager.Instance?.m_PlayerVMFreeCamera?.SetEnable(enable: false);
			}
			if (MainView.instance != null)
			{
				MainView.instance?.m_MainKeyTip.OnRefresh();
			}
			OnClickClose();
		});
		doCloseAnim = false;
		CanvasGroup bgMaskCanvasGroup = bgMask.GetComponent<CanvasGroup>();
		bgMaskCanvasGroup.alpha = 0f;
		openAnimSequece = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => bgMaskCanvasGroup.alpha, delegate(float v)
		{
			bgMaskCanvasGroup.alpha = v;
		}, 1f, 0.25f));
		m_YaoGanSelectImg.SetActivate(m_IsSelectYaoGan);
		m_ChuanTongSelectImg.SetActivate(!m_IsSelectYaoGan);
	}

	private new void OnEnable()
	{
		MainViewSettings.X_Instance?.SetCurOtherUIType(CurUIOtherType.Select);
	}

	private new void OnDisable()
	{
		MainViewSettings.X_Instance?.SetCurOtherUIType(CurUIOtherType.Nomal);
	}

	protected override void Update()
	{
	}

	protected override void OnOpen()
	{
		base.OnOpen();
	}

	protected override void OnClose()
	{
		base.OnClose();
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
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_QieHuanMoShiView;
	}
}
