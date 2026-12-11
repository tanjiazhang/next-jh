using System.Collections;
using DG.Tweening;
using SweetPotato;
using UnityEngine;
using UnityEngine.Events;

public class YunTip : MonoBehaviour
{
	public RectTransform yun_left;

	public RectTransform yun_right;

	public GameObject yun_mask;

	public CanvasGroup group;

	public float waitYunTime = 0.5f;

	public float waitMaskTime = 0.3f;

	private UnityAction aciton;

	private bool _Mask;

	private void Awake()
	{
		this.SetActivate(active: false);
	}

	public void OnShow(CanvasGroup group = null, UnityAction _action = null, bool keepMask = false)
	{
		aciton = _action;
		this.group = group;
		_Mask = keepMask;
		this.SetActivate(active: true);
		StartCoroutine(WaitOpen());
	}

	public void OnClose()
	{
		StartCoroutine(Close());
	}

	private IEnumerator Close()
	{
		yun_mask.GetOrAddComponent<CanvasGroup>().DOFade(0f, waitMaskTime).SetUpdate(isIndependentUpdate: true);
		yun_left.DOAnchorPosX(0f - yun_left.rect.width, waitYunTime).SetUpdate(isIndependentUpdate: true);
		yun_right.DOAnchorPosX(yun_right.rect.width, waitYunTime).SetUpdate(isIndependentUpdate: true);
		yun_mask.SetActivate(active: false);
		yield return new WaitForSecondsRealtime(waitMaskTime);
		OnClickClose();
	}

	public void OnHide(CanvasGroup group = null, UnityAction _action = null)
	{
		this.group = group;
		aciton = _action;
		this.SetActivate(active: true);
		StartCoroutine(WaitClose());
	}

	private IEnumerator WaitOpen()
	{
		if (group != null)
		{
			group.alpha = 0f;
		}
		yun_left.DOAnchorPosX(0f, waitYunTime).SetUpdate(isIndependentUpdate: true);
		yun_right.DOAnchorPosX(0f, waitYunTime).SetUpdate(isIndependentUpdate: true);
		yield return new WaitForSecondsRealtime(waitMaskTime);
		yun_mask.SetActivate(active: true);
		yun_mask.GetOrAddComponent<CanvasGroup>().DOFade(1f, waitMaskTime).SetUpdate(isIndependentUpdate: true);
		aciton?.Invoke();
		yield return new WaitForSecondsRealtime(waitMaskTime);
		if (group != null)
		{
			group.alpha = 1f;
		}
		if (!_Mask)
		{
			yun_mask.GetOrAddComponent<CanvasGroup>().DOFade(0f, waitMaskTime).SetUpdate(isIndependentUpdate: true);
			yun_left.DOAnchorPosX(0f - yun_left.rect.width, waitYunTime).SetUpdate(isIndependentUpdate: true);
			yun_right.DOAnchorPosX(yun_right.rect.width, waitYunTime).SetUpdate(isIndependentUpdate: true);
			yun_mask.SetActivate(active: false);
			yield return new WaitForSecondsRealtime(waitMaskTime);
			OnClickClose();
		}
	}

	private IEnumerator WaitClose()
	{
		yun_left.DOAnchorPosX(0f, waitYunTime).SetUpdate(isIndependentUpdate: true);
		yun_right.DOAnchorPosX(0f, waitYunTime).SetUpdate(isIndependentUpdate: true);
		yield return new WaitForSecondsRealtime(waitMaskTime);
		yun_mask.SetActivate(active: true);
		yun_mask.GetOrAddComponent<CanvasGroup>().DOFade(1f, waitMaskTime).SetUpdate(isIndependentUpdate: true);
		aciton?.Invoke();
		yield return new WaitForSecondsRealtime(waitMaskTime);
		if (group != null)
		{
			group.alpha = 0f;
		}
		yun_mask.GetOrAddComponent<CanvasGroup>().DOFade(0f, waitMaskTime).SetUpdate(isIndependentUpdate: true);
		yun_left.DOAnchorPosX(0f - yun_left.rect.width, waitYunTime).SetUpdate(isIndependentUpdate: true);
		yun_right.DOAnchorPosX(yun_right.rect.width, waitYunTime).SetUpdate(isIndependentUpdate: true);
		yield return new WaitForSecondsRealtime(waitYunTime);
		OnClickClose();
	}

	private void OnClickClose()
	{
		this.SetActivate(active: false);
	}
}
