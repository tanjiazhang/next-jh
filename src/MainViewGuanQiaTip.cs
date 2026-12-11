using System;
using System.Collections;
using DG.Tweening;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainViewGuanQiaTip : MonoBehaviour
{
	private CanvasGroup m_CanvasGroup;

	public TextMeshProUGUI m_FuBenTitle;

	public TextMeshProUGUI m_RemainCount;

	public TextMeshProUGUI m_BoShuCount;

	public Image img_Result;

	public CanvasGroup canvasGroup;

	public Sprite[] spList;

	public Image img_CountDown;

	public Sprite[] sp_CountDown;

	private Coroutine co_CountDown;

	private void Awake()
	{
		m_CanvasGroup = this.GetOrAddComponent<CanvasGroup>();
		m_CanvasGroup.alpha = 0f;
		img_Result.SetActivate(active: false);
		img_CountDown.SetActivate(active: false);
	}

	public void Update()
	{
		if (m_CanvasGroup.alpha != 0f && Singleton<GuanQiaManager>.Instance != null)
		{
			int remainNpcCount = Singleton<GuanQiaManager>.Instance.RemainNpcCount;
			if (!m_RemainCount.text.Equals(remainNpcCount.ToString()))
			{
				m_RemainCount.SetLocalText(remainNpcCount.ToString());
			}
		}
	}

	public void OnRoundRefresh(GuanQiaInfo info)
	{
		if (info == null)
		{
			Hide();
			return;
		}
		Show();
		m_FuBenTitle.SetLocalText(Stringlang.GetStr(info.title));
		int num = Singleton<GuanQiaManager>.Instance.Round + 1;
		if (Singleton<GuanQiaManager>.Instance.IsZhanShenTa)
		{
			int num2 = (num - 1) / Singleton<GuanQiaManager>.Instance.MaxRound + 1;
			m_BoShuCount.SetLocalText(string.Format(LocalString.lunci, num2));
		}
		else
		{
			m_BoShuCount.SetLocalText($"{num}/{Singleton<GuanQiaManager>.Instance.MaxRound}");
		}
	}

	public void ShowResult(bool result)
	{
		if (co_CountDown != null)
		{
			StopCoroutine(co_CountDown);
			co_CountDown = null;
			img_CountDown.SetActivate(active: false);
		}
		img_Result.sprite = spList[(!result) ? 1u : 0u];
		if (result)
		{
			AudioController.PlayBtn("Sound_UI_ChallengeSuccessful");
		}
		else
		{
			AudioController.PlayBtn("Sound_UI_ChallengeFail");
		}
		StartCoroutine(ShowResult());
	}

	private IEnumerator ShowResult()
	{
		img_Result.SetActivate(active: true);
		canvasGroup.alpha = 1f;
		img_Result.transform.localScale = Vector3.one * 2f;
		img_Result.transform.DOScale(1f, 0.3f).SetUpdate(isIndependentUpdate: true);
		yield return new WaitForSecondsRealtime(2f);
		canvasGroup.DOFade(0f, 1f).SetUpdate(isIndependentUpdate: true).OnComplete(delegate
		{
			img_Result.SetActivate(active: false);
		});
	}

	public void ShowCountDown(Action callback)
	{
		co_CountDown = StartCoroutine(CountDown(callback));
	}

	private IEnumerator CountDown(Action callback)
	{
		img_CountDown.SetActivate(active: true);
		float timer = 0f;
		int spIndex = 0;
		float scale = 5f;
		float lasttime = Time.time;
		img_CountDown.sprite = sp_CountDown[spIndex];
		while (spIndex < sp_CountDown.Length)
		{
			if (timer < 0.3f)
			{
				float t = timer / 0.3f;
				scale = Mathf.Lerp(scale, 1.2f, t);
				img_CountDown.rectTransform.localScale = Vector3.one * 1.5f * scale;
			}
			else if (timer < 0.9f && img_CountDown.rectTransform.localScale != Vector3.one * 1.5f)
			{
				img_CountDown.rectTransform.localScale = Vector3.one * 1.5f;
			}
			timer += Time.time - lasttime;
			lasttime = Time.time;
			if (timer > 1.2f)
			{
				timer = 0f;
				scale = 5f;
				spIndex++;
				if (spIndex < sp_CountDown.Length)
				{
					img_CountDown.sprite = sp_CountDown[spIndex];
				}
			}
			yield return null;
		}
		callback?.Invoke();
		img_CountDown.SetActivate(active: false);
		co_CountDown = null;
	}

	public void Show()
	{
		m_CanvasGroup.alpha = 1f;
		m_CanvasGroup.blocksRaycasts = false;
		m_CanvasGroup.interactable = false;
	}

	public void Hide()
	{
		m_CanvasGroup.alpha = 0f;
		m_CanvasGroup.blocksRaycasts = false;
		m_CanvasGroup.interactable = false;
	}
}
