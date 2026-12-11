using System;
using DG.Tweening;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChatMsgPrefab : MonoBehaviour
{
	private RectTransform m_RectTransform;

	public RectTransform m_ChatMsgRect;

	public RectTransform m_ContentBgRect;

	public TextMeshProUGUI m_NameText;

	public TextMeshProUGUI m_ContentText;

	public Image m_HeadIcon;

	private float m_ChatMsgHightOffset;

	private float m_ContentHightOffset;

	[HideInInspector]
	public bool m_ShowFinished;

	[HideInInspector]
	public int m_LineCount;

	private Sequence sequence;

	public void HideContent(Action hideFinished = null)
	{
		if (sequence != null && sequence.IsPlaying())
		{
			sequence.Kill();
			sequence = null;
		}
		CanvasGroup canvasGroup = m_RectTransform.GetOrAddComponent<CanvasGroup>();
		sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		sequence.AppendInterval(0.5f).Append(DOTween.To(() => canvasGroup.alpha, delegate(float v)
		{
			canvasGroup.alpha = v;
		}, 0f, 0.5f)).AppendCallback(delegate
		{
			hideFinished?.Invoke();
		});
	}

	public void SetHeadIcon(int headIconId)
	{
		if (headIconId > 0)
		{
			Sprite iconSprite = Tools.GetIconSprite(IconType.IT_HEAD, headIconId.ToString());
			if (iconSprite == null)
			{
				m_HeadIcon.SetActivate(active: false);
				return;
			}
			m_HeadIcon.SetActivate(active: true);
			m_HeadIcon.sprite = iconSprite;
		}
		else
		{
			m_HeadIcon.SetActivate(active: false);
		}
	}

	public void ShowContent(string name, string content, Action onFinishAction)
	{
		if (m_RectTransform == null)
		{
			m_RectTransform = GetComponent<RectTransform>();
			m_ContentHightOffset = m_ContentBgRect.rect.height - m_ContentText.rectTransform.rect.height;
			m_ChatMsgHightOffset = m_ChatMsgRect.rect.height - m_ContentBgRect.rect.height;
		}
		m_ShowFinished = false;
		m_NameText.SetLocalText(name);
		m_ContentText.SetLocalText(content);
		ResetTextSize();
		CanvasGroup canvasGroup = m_RectTransform.GetOrAddComponent<CanvasGroup>();
		canvasGroup.alpha = 0f;
		m_ChatMsgRect.localScale = Vector3.one * 0f;
		Vector3 targetSize;
		Vector3 vector = (targetSize = m_RectTransform.sizeDelta);
		targetSize.y = 0f;
		m_RectTransform.sizeDelta = targetSize;
		if (sequence != null && sequence.IsPlaying())
		{
			sequence.Kill();
			sequence = null;
		}
		sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		sequence.Append(DOTween.To(() => canvasGroup.alpha, delegate(float v)
		{
			canvasGroup.alpha = v;
		}, 1f, 0.5f));
		sequence.Join(DOTween.To(() => m_RectTransform.sizeDelta.y, delegate(float v)
		{
			targetSize.y = v;
			m_RectTransform.sizeDelta = targetSize;
		}, vector.y, 0.5f));
		sequence.Join(m_ChatMsgRect.DOScale(1f, 0.5f));
		sequence.AppendCallback(delegate
		{
			sequence = null;
			m_ShowFinished = true;
			onFinishAction?.Invoke();
		});
	}

	public void PauseSequece()
	{
		if (sequence != null && sequence.IsPlaying())
		{
			sequence.Pause();
		}
	}

	public void ResumeSequece()
	{
		if (sequence != null && !sequence.IsPlaying())
		{
			sequence.Play();
		}
	}

	private void ResetTextSize()
	{
		Vector2 preferredValues = m_ContentText.GetPreferredValues(m_ContentText.text);
		m_LineCount = m_ContentText.GetTextInfo(m_ContentText.text).lineCount;
		if (m_LineCount <= 0)
		{
			m_LineCount = 1;
		}
		Vector3 vector = m_ContentBgRect.sizeDelta;
		vector.y = (float)m_LineCount * preferredValues.y + m_ContentHightOffset;
		m_ContentBgRect.sizeDelta = vector;
		Vector3 vector2 = m_ChatMsgRect.sizeDelta;
		vector2.y = m_ContentBgRect.sizeDelta.y + m_ChatMsgHightOffset;
		m_ChatMsgRect.sizeDelta = vector2;
		Vector3 vector3 = m_RectTransform.sizeDelta;
		vector3.y = m_ChatMsgRect.sizeDelta.y;
		m_RectTransform.sizeDelta = vector3;
	}
}
