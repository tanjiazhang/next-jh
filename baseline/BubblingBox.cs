using System.Collections;
using DG.Tweening;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class BubblingBox : Form
{
	public Text tipsLabel;

	public Text tipsLabelQuest;

	private Canvas m_basePanel;

	public DOTweenAnimation m_tween;

	public RectTransform m_tweenQuest;

	public Vector3 oldpos;

	public Vector3 oldPosQuest;

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_BUBBLINGBOX;
	}

	protected override void Awake()
	{
		base.Awake();
		oldpos = m_tween.gameObject.transform.localPosition;
		oldPosQuest = m_tweenQuest.gameObject.transform.localPosition;
	}

	public void ShowBox(string tips, bool bQuest = false)
	{
		if (bQuest)
		{
			m_tween.gameObject.SetActive(value: false);
			m_tweenQuest.gameObject.transform.localPosition = oldPosQuest;
			if (m_basePanel == null)
			{
				m_basePanel = base.gameObject.GetComponent<Canvas>();
				if (AppGame.Instance != null)
				{
					m_basePanel.worldCamera = AppGame.Instance.uiCamera;
				}
			}
			m_basePanel.sortingOrder = 10000;
			if (!string.IsNullOrEmpty(tips))
			{
				tipsLabelQuest.text = tips;
			}
			else
			{
				tipsLabelQuest.gameObject.SetActive(value: false);
			}
			m_tweenQuest.gameObject.SetActive(value: true);
			StartCoroutine(ExeAnimation());
			return;
		}
		m_tweenQuest.gameObject.SetActive(value: false);
		m_tween.gameObject.SetActive(value: true);
		m_tween.gameObject.transform.localPosition = oldpos;
		if (m_basePanel == null)
		{
			m_basePanel = base.gameObject.GetComponent<Canvas>();
			if (AppGame.Instance != null)
			{
				m_basePanel.worldCamera = AppGame.Instance.uiCamera;
			}
		}
		m_basePanel.sortingOrder = 10000;
		if (!string.IsNullOrEmpty(tips))
		{
			tipsLabel.text = tips;
		}
		else
		{
			tipsLabel.gameObject.SetActive(value: false);
		}
		m_tween.DORestart();
	}

	private IEnumerator ExeAnimation()
	{
		RectTransform rect = GetComponent<RectTransform>();
		Vector3 vector = rect.TransformPoint(new Vector3(350f, 0f, 0f));
		m_tweenQuest.DOMoveX(vector.x, 0.2f);
		yield return new WaitForSeconds(3f);
		vector = rect.TransformPoint(oldPosQuest);
		m_tweenQuest.DOMoveX(vector.x, 0.2f);
		yield return new WaitForSeconds(0.2f);
		OnFinishAnim();
	}

	public void OnFinishAnim()
	{
		m_tween.gameObject.SetActive(value: false);
		HintUILayer.Instance.DeQueue();
	}

	public void SetTips(string tips)
	{
		if (!string.IsNullOrEmpty(tips))
		{
			tipsLabel.text = tips;
		}
		else
		{
			tipsLabel.gameObject.SetActive(value: false);
		}
	}
}
