using System;
using DG.Tweening;
using SweetPotato;
using TMPro;
using UnityEngine;

public class ChatMsgPrefabXSY : MonoBehaviour
{
	public RectTransform m_RectTransform;

	public TextMeshProUGUI m_ContentText;

	private float m_ChatMsgHightOffset;

	private float m_ContentHightOffset;

	[HideInInspector]
	public bool m_ShowFinished;

	[HideInInspector]
	public int m_LineCount;

	private Sequence sequence;

	public NpcAutoChatViewXSY m_MainView;

	private bool end;

	public void HideContent(Action hideFinished = null)
	{
		if (sequence != null && sequence.IsPlaying())
		{
			sequence.Kill();
			sequence = null;
		}
		CanvasGroup canvasGroup = m_RectTransform.GetOrAddComponent<CanvasGroup>();
		canvasGroup.alpha = 1f;
		if (!end)
		{
			m_RectTransform.DOScale(0.75f, 0.3f);
			m_RectTransform.DOAnchorPosY(0f, 0.3f);
		}
		sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		sequence.AppendInterval(0.3f).Append(DOTween.To(() => canvasGroup.alpha, delegate(float v)
		{
			canvasGroup.alpha = v;
		}, 0f, 0.3f)).AppendCallback(delegate
		{
			hideFinished?.Invoke();
		});
	}

	public void ShowContent(string name, string content, bool End = false)
	{
		end = End;
		if (m_RectTransform == null)
		{
			m_RectTransform = GetComponent<RectTransform>();
		}
		m_RectTransform.localScale = Vector3.one * 0.9f;
		m_RectTransform.DOAnchorPosY(-70f, 0f);
		m_ShowFinished = false;
		m_ContentText.SetLocalText(content);
		m_RectTransform.DOScale(1f, 0.2f);
		m_RectTransform.DOAnchorPosY(-50f, 0.2f);
		m_RectTransform.GetOrAddComponent<CanvasGroup>().alpha = 1f;
		Vector3 targetSize;
		Vector3 vector = (targetSize = m_RectTransform.sizeDelta);
		targetSize.y = vector.y - 1f;
		m_RectTransform.sizeDelta = targetSize;
		if (sequence != null && sequence.IsPlaying())
		{
			sequence.Kill();
			sequence = null;
		}
		sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		sequence.Join(DOTween.To(() => m_RectTransform.sizeDelta.y, delegate(float v)
		{
			targetSize.y = v;
			m_RectTransform.sizeDelta = targetSize;
		}, vector.y, 0.5f));
		sequence.AppendCallback(delegate
		{
			sequence = null;
			m_ShowFinished = true;
			HideContent(delegate
			{
				m_MainView.m_CreatedChatMsgPrefabXSY.Remove(this);
				this.SetActivate(active: false);
				m_MainView.m_ChatMsgPrefabXSYPool.Add(this);
			});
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
}
