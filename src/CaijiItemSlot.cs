using System.Collections;
using DG.Tweening;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class CaijiItemSlot : UIItemSlot
{
	public GameCaijiView m_gameCaijiView;

	public Text text1;

	public RectTransform emptyIcon;

	public RectTransform backIcon;

	public RectTransform frontIcon;

	public Image icon;

	public Text countText;

	private float changeToReverseTime = 0.3f;

	private bool mbAlreadyFanPai;

	protected override void OnReset()
	{
	}

	protected override void OnSelected()
	{
	}

	public void OnChangeToReverse()
	{
	}

	private IEnumerator OnChangeToReverseRoutine(RectTransform nowShow, RectTransform laterShow)
	{
		nowShow.gameObject.SetActive(value: true);
		laterShow.gameObject.SetActive(value: false);
		Sequence mySequence = DOTween.Sequence();
		Tweener t = nowShow.DORotate(nowShow.localRotation.eulerAngles + new Vector3(0f, 90f, 0f), changeToReverseTime);
		Tweener t2 = laterShow.DORotate(laterShow.localRotation.eulerAngles + new Vector3(0f, -90f, 0f), changeToReverseTime);
		mySequence.Append(t);
		mySequence.Join(t2);
		yield return new WaitForSecondsRealtime(changeToReverseTime);
		nowShow.gameObject.SetActive(value: false);
		laterShow.gameObject.SetActive(value: true);
		Tweener t3 = nowShow.DORotate(nowShow.localRotation.eulerAngles + new Vector3(0f, -90f, 0f), changeToReverseTime);
		Tweener t4 = laterShow.DORotate(laterShow.localRotation.eulerAngles + new Vector3(0f, 90f, 0f), changeToReverseTime);
		mySequence.Append(t3);
		mySequence.Join(t4);
	}
}
