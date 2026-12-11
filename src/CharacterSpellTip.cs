using System.Collections;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CharacterSpellTip : MonoBehaviour
{
	[SerializeField]
	private Sprite[] player_KeyFrames;

	[Header("Player")]
	[SerializeField]
	private RectTransform rect_PlayerTip;

	[SerializeField]
	private Image img_PlayerSpellTip;

	[SerializeField]
	private Image fill_PlayerVP;

	[SerializeField]
	private CanvasGroup cg_PlayerVPTip;

	[SerializeField]
	private TextMeshProUGUI txt_PlayerSpellTip;

	[Header("Boss")]
	[SerializeField]
	private RectTransform rect_BossTip;

	[SerializeField]
	private Image fill_BossVP;

	[SerializeField]
	private CanvasGroup cg_BossBGTip;

	[SerializeField]
	private TextMeshProUGUI txt_BossSpellTip;

	private Coroutine co_PlayerTip;

	private Coroutine co_BossTip;

	private void Awake()
	{
		img_PlayerSpellTip.gameObject.SetActive(value: false);
		rect_BossTip.gameObject.SetActive(value: false);
	}

	public void ExhibitionSpell(UnitController controller, SpellPrototype spellPrototype)
	{
		if (spellPrototype == null || spellPrototype.designType <= 0)
		{
			return;
		}
		if (WorldManager.Instance.IsPlayer(controller.guid))
		{
			if (co_PlayerTip != null)
			{
				StopCoroutine(co_PlayerTip);
			}
			co_PlayerTip = StartCoroutine(ExhibitionPlayerSpellTip(controller, spellPrototype));
		}
		else
		{
			if (co_BossTip != null)
			{
				StopCoroutine(co_BossTip);
			}
			co_BossTip = StartCoroutine(ExhibitionBossSpellTip(controller, spellPrototype));
		}
	}

	public void StopExhibitionSpell()
	{
		StopAllCoroutines();
		img_PlayerSpellTip.gameObject.SetActive(value: false);
		rect_BossTip.gameObject.SetActive(value: false);
	}

	private IEnumerator ExhibitionPlayerSpellTip(UnitController controller, SpellPrototype spellPrototype)
	{
		AppGame.ScreenPointToLocalPointInRectangle((RectTransform)base.transform, Camera.main.WorldToScreenPoint(controller.Position), out var localPoint);
		rect_PlayerTip.anchoredPosition = new Vector2(localPoint.x + rect_PlayerTip.rect.width * 0.2f, localPoint.y + rect_PlayerTip.rect.height * 0.35f);
		fill_PlayerVP.fillAmount = 0f;
		cg_PlayerVPTip.alpha = 1f;
		txt_PlayerSpellTip.SetLocalText(SpellPrototype.GetNameStr(spellPrototype.id, mbUseQualityColor: false));
		img_PlayerSpellTip.color = new Color(1f, 1f, 1f, 1f);
		float time = (float)spellPrototype.totalTime / 1000f;
		float timer = 0f;
		int frameIndex = 0;
		img_PlayerSpellTip.gameObject.SetActive(value: true);
		while (frameIndex < 3)
		{
			timer += Time.unscaledDeltaTime;
			img_PlayerSpellTip.sprite = player_KeyFrames[frameIndex++];
			yield return null;
		}
		time -= timer;
		timer = 0f;
		while (timer < time * 0.35f)
		{
			fill_PlayerVP.fillAmount = timer / (time * 0.25f);
			timer += Time.unscaledDeltaTime;
			yield return null;
		}
		time -= timer;
		timer = 0f;
		while (timer < time)
		{
			if (frameIndex < player_KeyFrames.Length)
			{
				img_PlayerSpellTip.sprite = player_KeyFrames[frameIndex++];
			}
			else
			{
				img_PlayerSpellTip.color = new Color(1f, 1f, 1f, 0f);
			}
			timer += Time.unscaledDeltaTime;
			cg_PlayerVPTip.alpha = 1f - timer / time;
			yield return null;
		}
		img_PlayerSpellTip.gameObject.SetActive(value: false);
	}

	private IEnumerator ExhibitionBossSpellTip(UnitController controller, SpellPrototype spellPrototype)
	{
		AppGame.ScreenPointToLocalPointInRectangle((RectTransform)base.transform, Camera.main.WorldToScreenPoint(controller.Position + Vector3.up * 0.1f), out var localPoint);
		rect_BossTip.anchoredPosition = new Vector2(localPoint.x - rect_PlayerTip.rect.width * 0.05f, localPoint.y + controller.m_PosOffsetTop.y);
		txt_BossSpellTip.SetLocalText(SpellPrototype.GetNameStr(spellPrototype.id, mbUseQualityColor: false));
		float timer = 0f;
		float time = (float)spellPrototype.totalTime / 1000f;
		fill_BossVP.fillAmount = 0f;
		cg_BossBGTip.alpha = 1f;
		rect_BossTip.gameObject.SetActive(value: true);
		while (timer < time * 0.7f)
		{
			if (controller == null || controller.gameObject == null)
			{
				rect_BossTip.gameObject.SetActive(value: false);
				yield break;
			}
			timer += Time.unscaledDeltaTime;
			fill_BossVP.fillAmount = timer / 0.1f;
			AppGame.ScreenPointToLocalPointInRectangle((RectTransform)base.transform, Camera.main.WorldToScreenPoint(controller.Position + Vector3.up * 0.1f), out localPoint);
			rect_BossTip.anchoredPosition = new Vector2(localPoint.x - rect_PlayerTip.rect.width * 0.05f, localPoint.y + controller.m_PosOffsetTop.y);
			yield return null;
		}
		fill_BossVP.fillAmount = 1f;
		time -= time * 0.7f;
		timer = 0f;
		while (timer < time)
		{
			timer += Time.unscaledDeltaTime;
			cg_BossBGTip.alpha = 1f - timer / time;
			Vector2 anchoredPosition = rect_BossTip.anchoredPosition;
			anchoredPosition += new Vector2(-1f, 1f) * 10f;
			rect_BossTip.anchoredPosition = anchoredPosition;
			yield return null;
		}
		rect_BossTip.gameObject.SetActive(value: false);
	}
}
