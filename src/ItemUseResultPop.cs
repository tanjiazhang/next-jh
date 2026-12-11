using DG.Tweening;
using SweetPotato;
using SweetPotato.BagView;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemUseResultPop : MonoBehaviour
{
	public TextMeshProUGUI text;

	public Sequence sequence;

	public RectTransform rect;

	public CanvasGroup canvasGroup;

	public Vector3 originPos;

	public Image head;

	private void OnEnable()
	{
		LearnViewNew learnViewNew = FormManager.Instance.GetForm(FormType.FORM_TYPE_LEARN_NEW) as LearnViewNew;
		if (learnViewNew != null && learnViewNew.m_IsYingDao)
		{
			BagYinDaoTip.AddCanvasAndGraphicRaycaster(base.transform);
		}
		else
		{
			BagYinDaoTip.RemoveCanvasAndGraphicRaycaster(base.transform);
		}
	}

	public void ShowPop(string popStr, float animTime = 1f, float waitTime = 1f, bool showDeBug = false)
	{
		if (showDeBug && Debuger.EnableLog)
		{
			Debuger.LogError("显示提示");
		}
		text.SetLocalText(popStr);
		if (sequence != null)
		{
			sequence.Kill();
		}
		canvasGroup.alpha = 0f;
		rect.anchoredPosition = originPos;
		sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => canvasGroup.alpha, delegate(float v)
		{
			canvasGroup.alpha = v;
		}, 1f, animTime * 0.2f))
			.AppendInterval(waitTime)
			.Append(rect.DOAnchorPosY(rect.anchoredPosition.y + (float)(Screen.height / 3), animTime))
			.Join(DOTween.To(() => canvasGroup.alpha, delegate(float v)
			{
				canvasGroup.alpha = v;
			}, 0f, animTime * 0.5f).SetEase(Ease.InOutExpo))
			.AppendCallback(delegate
			{
				base.gameObject.SetActive(value: false);
				sequence = null;
				if (showDeBug && Debuger.EnableLog)
				{
					Debuger.LogError("关闭提示");
				}
			});
		base.gameObject.SetActive(value: true);
	}

	public void ShowPopX(string popStr, NpcEntity npcinfo, float animTime = 1f, float waitTime = 1f)
	{
		text.SetLocalText(popStr);
		head.sprite = Tools.GetIconSprite(IconType.IT_HEAD, npcinfo.GetHeadIcon().ToString());
		if (sequence != null)
		{
			sequence.Kill();
		}
		canvasGroup.alpha = 0f;
		rect.anchoredPosition = originPos;
		sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(DOTween.To(() => canvasGroup.alpha, delegate(float v)
		{
			canvasGroup.alpha = v;
		}, 1f, animTime * 0.2f))
			.AppendInterval(waitTime)
			.Append(rect.DOAnchorPosY(rect.anchoredPosition.y + (float)(Screen.height / 3), animTime))
			.Join(DOTween.To(() => canvasGroup.alpha, delegate(float v)
			{
				canvasGroup.alpha = v;
			}, 0f, animTime * 0.5f).SetEase(Ease.InOutExpo))
			.AppendCallback(delegate
			{
				base.gameObject.SetActive(value: false);
				sequence = null;
			});
		base.gameObject.SetActive(value: true);
	}
}
