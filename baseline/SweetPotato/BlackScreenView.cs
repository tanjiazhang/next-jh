using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class BlackScreenView : Form
{
	private static BlackScreenView instance;

	public Image m_image;

	public TextMeshProUGUI m_text;

	public TextMeshProUGUI m_AutoSaveText;

	public float m_time;

	public float m_alpha;

	public float m_alphaTime = 1f;

	public float m_showTime = 4f;

	public bool m_IsInShowBlackScreen;

	public bool m_IsInHideBlackScreen;

	private Sequence _sequence;

	public RectTransform _zidongchundangBG;

	private bool m_IsShowAutoSaveFinished = true;

	private bool m_IsHideAutoSaveFinished = true;

	private Vector2 _zidongchundangBGOriginPos;

	public static BlackScreenView Instance => instance;

	public event Action OnBlackScreenFinished;

	protected override void Awake()
	{
		base.Awake();
		instance = this;
		_zidongchundangBGOriginPos = _zidongchundangBG.anchoredPosition;
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		base.gameObject.SetActive(value: true);
		m_time = 0f;
		m_text.gameObject.SetActive(value: false);
	}

	protected override void OnClose()
	{
		base.OnClose();
	}

	public void ShowBlackScreenImm(string text = "")
	{
		if (_sequence != null)
		{
			_sequence.Kill();
			_sequence = null;
		}
		m_image.SetActivate(active: true);
		m_text.gameObject.SetActive(value: true);
		Color color = m_image.color;
		color.a = 1f;
		m_image.color = color;
		m_text.SetLocalText(text);
		m_text.gameObject.SetActive(value: true);
		_zidongchundangBG.SetActivate(active: false);
	}

	public void ShowBlackScreen(string text = "", float fadeInTime = 1f, bool showAutoSaveText = false)
	{
		bool flag = false;
		if (_sequence != null && m_text.text == text)
		{
			flag = true;
		}
		if (_sequence != null && !flag)
		{
			_sequence.Kill();
			_sequence = null;
		}
		_zidongchundangBG.SetActivate(showAutoSaveText);
		if (showAutoSaveText)
		{
			if (_sequence != null)
			{
				_sequence.Kill();
			}
			m_image.SetActivate(active: false);
			m_image.color = new Color(1f, 1f, 1f, 1f);
			m_IsShowAutoSaveFinished = false;
			m_IsShowAutoSaveFinished = true;
			return;
		}
		if (flag)
		{
			_sequence.AppendInterval(m_alphaTime);
			return;
		}
		m_IsInShowBlackScreen = true;
		m_time = 0f;
		m_text.SetLocalText(text);
		m_alphaTime = m_alphaTime;
		_sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		_sequence.Append(m_image.DOFade(0f, 0f)).AppendCallback(delegate
		{
			m_text.gameObject.SetActive(value: false);
		}).Append(m_image.DOFade(fadeInTime, m_alphaTime).SetEase(Ease.InSine))
			.AppendCallback(delegate
			{
				m_text.gameObject.SetActive(value: true);
				m_IsInShowBlackScreen = false;
			});
	}

	public void HideBlackScreen()
	{
		if (_sequence != null)
		{
			_sequence.Kill();
			_sequence = null;
		}
		m_AutoSaveText.SetActivate(active: false);
		m_IsInHideBlackScreen = true;
		_sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		_sequence.Append(m_image.DOFade(0f, m_alphaTime).SetEase(Ease.OutSine)).AppendCallback(delegate
		{
			_sequence = null;
			m_IsInHideBlackScreen = false;
			OnClickClose();
			this.OnBlackScreenFinished?.Invoke();
		});
	}

	public void SetShowTimeAndText(float showtime = 2f, string text = "", float alphaTime = 0.5f)
	{
		if (_sequence != null)
		{
			_sequence.Kill();
			_sequence = null;
		}
		_zidongchundangBG.SetActivate(active: false);
		m_AutoSaveText.SetActivate(active: false);
		m_time = 0f;
		m_showTime = showtime;
		m_text.SetLocalText(text);
		m_alphaTime = alphaTime;
		_sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		_sequence.Append(m_image.DOFade(0f, 0f)).AppendCallback(delegate
		{
			m_text.gameObject.SetActive(value: false);
		}).Append(m_image.DOFade(1f, m_alphaTime).SetEase(Ease.InSine).SetUpdate(isIndependentUpdate: true))
			.AppendCallback(delegate
			{
				m_text.gameObject.SetActive(value: true);
			})
			.AppendInterval(showtime)
			.AppendCallback(delegate
			{
				m_text.gameObject.SetActive(value: false);
			})
			.Append(m_image.DOFade(0f, m_alphaTime).SetEase(Ease.OutSine).SetUpdate(isIndependentUpdate: true))
			.AppendCallback(delegate
			{
				_sequence = null;
				OnClickClose();
			});
	}

	private void OnDestroy()
	{
		if (_sequence != null)
		{
			_sequence.Kill();
			_sequence = null;
		}
		instance = null;
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_BLACK_SCREEN;
	}

	public void OnClickClose()
	{
		m_alphaTime = 0.5f;
		if (!Form.SafeClose(GetFormType()))
		{
			Close();
		}
	}

	public bool IsShowAutoSaveFinished()
	{
		return m_IsShowAutoSaveFinished;
	}

	public void HideAutoSaveGb()
	{
		m_IsHideAutoSaveFinished = false;
		m_IsHideAutoSaveFinished = true;
	}

	public bool IsHideAutoSaveFinished()
	{
		return m_IsHideAutoSaveFinished;
	}
}
