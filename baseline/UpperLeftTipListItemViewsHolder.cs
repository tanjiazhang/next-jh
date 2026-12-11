using Com.TheFallenGames.OSA.Core;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using frame8.Logic.Misc.Other.Extensions;

public class UpperLeftTipListItemViewsHolder : BaseItemViewsHolder
{
	public ContentSizeFitter SizeFitter;

	public TextMeshProUGUI m_Text;

	public CanvasGroup m_CanvasGroup;

	public UpperLeftTipListAdapter _adapter;

	public UpperLeftTipListItemModel m_model;

	private RectTransform bg;

	private Sequence m_Sequence;

	private const float STAY = 5f;

	private const float DURATION = 0.5f;

	private const float POSXDELTA = 500f;

	private const float SPACING = 57f;

	private Vector3 textOriginPos;

	private Vector3 bgOriginPos;

	public override void CollectViews()
	{
		base.CollectViews();
		SizeFitter = root.GetComponent<ContentSizeFitter>();
		m_Text = root.GetComponentAtPath<TextMeshProUGUI>("content");
		m_CanvasGroup = root.GetOrAddComponent<CanvasGroup>();
		bg = root.GetComponentAtPath<RectTransform>("bg");
		bgOriginPos = bg.anchoredPosition;
		textOriginPos = m_Text.rectTransform.anchoredPosition;
	}

	public override void MarkForRebuild()
	{
		base.MarkForRebuild();
		if (SizeFitter != null)
		{
			SizeFitter.enabled = true;
		}
	}

	public override void UnmarkForRebuild()
	{
		if (SizeFitter != null)
		{
			SizeFitter.enabled = false;
		}
		base.UnmarkForRebuild();
	}

	public void UpdataFromModel(UpperLeftTipListItemModel model)
	{
		m_model = model;
		m_Text.text = model.content;
		m_CanvasGroup.alpha = 1f;
		m_Text.rectTransform.anchoredPosition = textOriginPos;
		bg.anchoredPosition = bgOriginPos;
		if (model.content.Length > 50)
		{
			bg.sizeDelta = new Vector2(500 * (model.content.Length / 50 + 1), bg.rect.height);
		}
		else
		{
			bg.sizeDelta = new Vector2(500f, bg.rect.height);
		}
		if (m_Sequence != null && m_Sequence.IsPlaying())
		{
			m_Sequence.Kill();
			m_Sequence = null;
		}
		if (!model.m_Animated)
		{
			m_CanvasGroup.alpha = 0f;
			m_Sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(m_CanvasGroup.DOFade(1f, 0.5f))
				.AppendInterval(5f)
				.Append(m_CanvasGroup.DOFade(0f, 0.5f))
				.Join(DOTween.To(() => 0f, delegate(float v)
				{
					Vector3 vector = m_Text.rectTransform.anchoredPosition;
					vector.y += 10f * v;
					m_Text.rectTransform.anchoredPosition = vector;
					vector = bg.anchoredPosition;
					vector.y += 10f * v;
					bg.anchoredPosition = vector;
				}, 1f, 0.5f))
				.AppendCallback(delegate
				{
					model.m_Animated = true;
					_adapter.CheckRemoveAllAnimatedItem();
				});
		}
	}

	public void UpdateAnimation()
	{
	}
}
