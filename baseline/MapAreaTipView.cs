using DG.Tweening;
using SweetPotato;
using TMPro;
using UnityEngine;

public class MapAreaTipView : Form
{
	public RectTransform mapAreaTip;

	public RectTransform lineImg;

	public new TextMeshProUGUI name;

	public TextMeshProUGUI des;

	public RectTransform desMask;

	private Vector2 desMaskOriginSize;

	private Vector2 lineImgOriginSize;

	private Sequence _sequence;

	private CanvasGroup _canvasGroup;

	private float m_StartTime;

	private new void Awake()
	{
		mapAreaTip.SetActivate(active: false);
		_canvasGroup = mapAreaTip.GetOrAddComponent<CanvasGroup>();
		desMaskOriginSize = desMask.sizeDelta;
		lineImgOriginSize = lineImg.sizeDelta;
	}

	private new void Update()
	{
		if (IsPlaying() && Time.unscaledTime - m_StartTime > 8f)
		{
			_sequence.Kill();
			_sequence = null;
			_canvasGroup = mapAreaTip.GetOrAddComponent<CanvasGroup>();
			_canvasGroup.alpha = 0f;
			CanvasGroup orAddComponent = (FormManager.Instance.GetForm(FormType.FORM_TYPE_MAINVIEW) as MainView).m_MapAreaTipBg.GetOrAddComponent<CanvasGroup>();
			orAddComponent.alpha = 0f;
			lineImg.sizeDelta = lineImgOriginSize;
			desMask.sizeDelta = desMaskOriginSize;
			orAddComponent.SetActivate(active: false);
			Close();
		}
	}

	private void SetData(string name, string des)
	{
		if (this.name != null)
		{
			this.name.SetLocalText(name);
		}
		if (this.des != null)
		{
			this.des.SetLocalText(des);
			this.des.fontSize = (AppGame.Instance.m_MobileTest ? 32 : 24);
		}
	}

	public override FormType GetFormType()
	{
		return FormType.Form_Type_MapAreaTipView;
	}

	public override void Open()
	{
		base.Open();
	}

	public void Show(string name, string des)
	{
		SetData(name, des);
		mapAreaTip.SetActivate(active: true);
		if (_sequence != null)
		{
			_sequence.Kill();
			_sequence = null;
		}
		if (_canvasGroup == null)
		{
			_canvasGroup = mapAreaTip.GetOrAddComponent<CanvasGroup>();
		}
		RectTransform mapAreaTipBg = (FormManager.Instance.GetForm(FormType.FORM_TYPE_MAINVIEW) as MainView).m_MapAreaTipBg;
		mapAreaTipBg.SetActivate(active: true);
		CanvasGroup m_MapAreaTipBgCg = mapAreaTipBg.GetOrAddComponent<CanvasGroup>();
		lineImg.sizeDelta = new Vector2(0f, lineImgOriginSize.y);
		desMask.sizeDelta = new Vector2(desMaskOriginSize.x, 0f);
		_canvasGroup.alpha = 0f;
		m_MapAreaTipBgCg.alpha = 0f;
		_ = desMask.sizeDelta;
		Sequence t = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).AppendInterval(2f)
			.Append(lineImg.DOSizeDelta(lineImgOriginSize, 0.25f))
			.Append(desMask.DOSizeDelta(desMaskOriginSize, 2f));
		_sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => _canvasGroup.alpha, delegate(float v)
		{
			_canvasGroup.alpha = v;
			m_MapAreaTipBgCg.alpha = v;
		}, 1f, 2f))
			.Join(t)
			.AppendInterval(3f)
			.Append(DOTween.To(() => _canvasGroup.alpha, delegate(float v)
			{
				_canvasGroup.alpha = v;
				m_MapAreaTipBgCg.alpha = v;
			}, 0f, 2f))
			.AppendCallback(delegate
			{
				m_MapAreaTipBgCg.SetActivate(active: false);
				Close();
			});
		m_StartTime = Time.unscaledTime;
	}

	public bool IsPlaying()
	{
		if (_sequence != null)
		{
			return true;
		}
		return false;
	}

	protected override void OnClose()
	{
		base.OnClose();
		if (_sequence != null)
		{
			_sequence.Kill();
			_sequence = null;
		}
		mapAreaTip.SetActivate(active: false);
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		if (_sequence != null)
		{
			_sequence.Kill();
			_sequence = null;
		}
	}
}
