using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ExBtnEffect : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	[SerializeField]
	private EffectType effectType;

	[SerializeField]
	private RectTransform scaleTarget;

	[SerializeField]
	private float targetScale;

	[SerializeField]
	private Image alphaTarget;

	[SerializeField]
	private float beginAlpha;

	[SerializeField]
	private float endAlpha;

	[SerializeField]
	private GameObject[] go_OnShow;

	private const float fullTime = 0.15f;

	public void OnPointerEnter(PointerEventData eventData)
	{
		StopAllCoroutines();
		StartCoroutine(PointerEnterExit(enter: true));
		go_OnShow[0].SetActive(value: false);
		go_OnShow[1].SetActive(value: true);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		StopAllCoroutines();
		StartCoroutine(PointerEnterExit(enter: false));
		go_OnShow[0].SetActive(value: true);
		go_OnShow[1].SetActive(value: false);
	}

	public void OnClicked()
	{
		OnPointerExit(null);
	}

	private IEnumerator PointerEnterExit(bool enter)
	{
		float currentS = scaleTarget.localScale.x;
		float currentA = alphaTarget.color.a;
		float num = (enter ? ((targetScale - currentS) / (targetScale - 1f)) : ((currentS - 1f) / (targetScale - 1f)));
		float time = Mathf.Max(num * 0.15f, 0.0001f);
		float beginS = currentS;
		float beginA = currentA;
		float timer = 0f;
		yield return new WaitUntil(delegate
		{
			if (effectType == EffectType.LoginView)
			{
				currentS = (enter ? Mathf.Lerp(beginS, targetScale, timer / time) : Mathf.Lerp(beginS, 1f, timer / time));
				currentA = (enter ? Mathf.Lerp(beginA, endAlpha, timer / time) : Mathf.Lerp(beginA, beginAlpha, timer / time));
				scaleTarget.localScale = Vector2.one * currentS;
				alphaTarget.color = new Color(alphaTarget.color.r, alphaTarget.color.g, alphaTarget.color.b, currentA / 255f);
			}
			timer += Time.deltaTime;
			return timer > time;
		});
		scaleTarget.localScale = (enter ? (Vector2.one * targetScale) : Vector2.one);
		alphaTarget.color = (enter ? new Color(alphaTarget.color.r, alphaTarget.color.g, alphaTarget.color.b, endAlpha / 255f) : new Color(alphaTarget.color.r, alphaTarget.color.g, alphaTarget.color.b, beginAlpha / 255f));
	}
}
