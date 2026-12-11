using System.Collections.Generic;
using DG.Tweening;
using SweetPotato;
using TMPro;
using UnityEngine;

public class ChatBubble : MonoBehaviour
{
	public RectTransform rtf_Parent;

	private RectTransform rtf_Image;

	public RectTransform rtf_Text;

	private CanvasGroup cgp_Image;

	public GameObject go_EmojiRoot;

	public TextMeshProUGUI txt_Content;

	public TextMeshProUGUI txt_Emoji;

	public static readonly float IMGMINHEIGHT = 108f;

	public static readonly float WIDTH_DELTA = 210f;

	private float fontsize;

	public Dialoguelist dia;

	private bool fadeout;

	private NpcController npc;

	private float timer;

	private float fadeInTimer;

	private float fadeInRatio;

	public float timeScale = 1f;

	private Camera cam;

	private float scaleTimer;

	public BubbleChatData bubbleData;

	private Sequence seq;

	public static int MAX_LETTER_CTN_PER_ROW
	{
		get
		{
			if (!AppGame.Instance.m_MobileTest)
			{
				return 25;
			}
			return 14;
		}
	}

	private void Awake()
	{
		rtf_Image = GetComponent<RectTransform>();
		cgp_Image = GetComponent<CanvasGroup>();
		if (cam == null)
		{
			cam = Camera.main;
		}
	}

	private void OnEnable()
	{
		if (txt_Content != null)
		{
			if (AppGame.Instance.m_MobileTest)
			{
				txt_Content.fontSize = 44f;
			}
			fontsize = txt_Content.fontSize;
		}
		fadeout = false;
	}

	private void OnDisable()
	{
		txt_Content.SetLocalText(string.Empty);
		scaleTimer = 0f;
		fadeout = false;
	}

	private void Update()
	{
		SetPosition();
		if (timer > 0f)
		{
			timer -= Time.deltaTime;
			if (timer <= 0f)
			{
				FadeOutM();
				return;
			}
			fadeInTimer += Time.deltaTime;
			fadeInRatio = fadeInTimer / NpcBubbleChatRegulator.fadeTime;
			fadeInRatio = Mathf.Clamp(fadeInRatio, 0f, 1f);
			cgp_Image.alpha = fadeInRatio;
			rtf_Image.localScale = Vector3.one * fadeInRatio;
		}
	}

	public void UpdateBubble(int stringId, long npcGuid)
	{
		string stringLangById = DataManager.GetStringLangById(stringId);
		if (Tools.IsStrAvailable(stringLangById))
		{
			base.gameObject.SetActivate(!GameSaving.Instance.closeChatBubble);
			cgp_Image.alpha = 0f;
			rtf_Image.localScale = Vector3.zero;
			if (!txt_Content.text.Equals(stringLangById))
			{
				stringLangById = CheckEmojiShow(stringLangById);
				txt_Content.SetLocalText(stringLangById);
				int length = txt_Content.text.Length;
				int num = Mathf.CeilToInt((float)length / (float)MAX_LETTER_CTN_PER_ROW);
				float size = IMGMINHEIGHT + (float)num * fontsize;
				rtf_Image.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size);
				float num2 = ((length < 25) ? ((float)length * fontsize) : ((float)MAX_LETTER_CTN_PER_ROW * fontsize));
				rtf_Image.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, num2 + WIDTH_DELTA);
			}
			npc = WorldManager.Instance.GetNpc(npcGuid);
			npc.EnterPopBubble();
			timer = 3f;
			fadeInTimer = 0f;
		}
	}

	public void UpdateBubble(BubbleChatData bubbleData)
	{
		if (bubbleData == null)
		{
			return;
		}
		base.gameObject.SetActivate(!GameSaving.Instance.closeChatBubble);
		this.bubbleData = bubbleData;
		dia = bubbleData.dialogue;
		float alpha = 1f;
		if (bubbleData.tmp_ChatTimer < NpcBubbleChatRegulator.fadeTime)
		{
			alpha = bubbleData.tmp_ChatTimer / NpcBubbleChatRegulator.fadeTime;
			cgp_Image.alpha = alpha;
			rtf_Image.localScale = Vector3.one * alpha;
		}
		else if (bubbleData.tmp_ChatTimer > bubbleData.tmp_ChatTime - NpcBubbleChatRegulator.fadeTime)
		{
			fadeout = true;
			alpha = (bubbleData.tmp_ChatTime - bubbleData.tmp_ChatTimer) / NpcBubbleChatRegulator.fadeTime;
			cgp_Image.alpha = alpha;
			rtf_Image.localScale = Vector3.one * alpha;
		}
		else
		{
			cgp_Image.alpha = alpha;
			rtf_Image.localScale = Vector3.one;
		}
		if (dia == null)
		{
			return;
		}
		string text = DataManager.GetStringLangById(dia.chatlangid);
		string chatString = dia.chatString;
		if (Tools.IsStrAvailable(chatString))
		{
			text = chatString;
		}
		if (text.Contains("{0}") && !txt_Content.text.Equals(string.Empty))
		{
			long num = 0L;
			if (WorldManager.Instance.m_PlayerEntity.Revenging)
			{
				for (int i = 0; i < WorldManager.Instance.m_PlayerEntity.m_RobKillNpc.Count; i++)
				{
					long num2 = WorldManager.Instance.m_PlayerEntity.m_RobKillNpc[i];
					List<long> positiveOrNegativeRealRelation = RelationShipManager.Instance.GetPositiveOrNegativeRealRelation(dia.cameratarget, positive: true, dead: true);
					if (positiveOrNegativeRealRelation.Contains(num2))
					{
						for (int j = 0; j < positiveOrNegativeRealRelation.Count; j++)
						{
							if (num2 == positiveOrNegativeRealRelation[j])
							{
								num = num2;
								break;
							}
						}
					}
					if (num > 0)
					{
						break;
					}
				}
			}
			if (num > 0 && WorldManager.Instance.GetEntity(num) is NpcEntity npcEntity)
			{
				text = string.Format(text, npcEntity.GetNpcName());
			}
		}
		if (!txt_Content.text.Equals(text))
		{
			text = CheckEmojiShow(text);
			txt_Content.SetLocalText(text);
			int length = txt_Content.text.Length;
			int num3 = Mathf.CeilToInt((float)length / (float)MAX_LETTER_CTN_PER_ROW);
			float size = IMGMINHEIGHT + (float)num3 * fontsize;
			rtf_Image.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size);
			float num4 = ((length < 25) ? ((float)length * fontsize) : ((float)MAX_LETTER_CTN_PER_ROW * fontsize));
			rtf_Image.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, num4 + WIDTH_DELTA);
		}
		npc = WorldManager.Instance.GetNpc(dia.cameratarget);
		if (npc != null)
		{
			npc.EnterPopBubble();
		}
	}

	public string CheckEmojiShow(string str)
	{
		EmojiPrototype emojiByStr = EmojiManager.GetEmojiByStr(str);
		if (emojiByStr != null)
		{
			go_EmojiRoot.SetActivate(active: true);
			if (!txt_Emoji.text.Equals(emojiByStr.des))
			{
				txt_Emoji.SetLocalText(emojiByStr.des);
			}
		}
		else
		{
			go_EmojiRoot.SetActivate(active: false);
		}
		str = EmojiManager.RemoveEmoji(str);
		return str;
	}

	public void FadeOutM()
	{
		if (!base.gameObject.activeSelf)
		{
			return;
		}
		if (bubbleData != null && bubbleData.dialogue != null)
		{
			bubbleData.ExitDialogueAnim();
		}
		if (!base.gameObject.activeSelf || seq != null)
		{
			return;
		}
		seq = DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(cgp_Image.DOFade(0f, 0.5f))
			.AppendCallback(delegate
			{
				if (npc != null && npc.m_AnimationComponent != null)
				{
					if (npc.oldAnimBeforePlayBubbleAnim != "idle" && Tools.IsStrAvailable(npc.oldAnimBeforePlayBubbleAnim))
					{
						npc.m_AnimationComponent.PlayAnim(npc.oldAnimBeforePlayBubbleAnim);
						npc.oldAnimBeforePlayBubbleAnim = "";
					}
					else
					{
						npc.m_AnimationComponent.EnterState(STATE_ID.ACTION_STATE_IDLE, forceSetState: true);
					}
				}
				base.gameObject.SetActive(value: false);
				seq = null;
				bubbleData = null;
			});
	}

	private void SetOverTurn()
	{
		rtf_Image.localScale = new Vector3(0f - rtf_Image.localScale.x, rtf_Image.localScale.y, rtf_Image.localScale.z);
		rtf_Text.localScale = new Vector3(0f - rtf_Text.localScale.x, rtf_Text.localScale.y, rtf_Text.localScale.z);
	}

	private void SetPosition()
	{
		if (npc == null)
		{
			base.gameObject.SetActivate(active: false);
			return;
		}
		UnitController unitController = npc;
		if (!(unitController == null))
		{
			Vector3 posOffsetTop = unitController.m_PosOffsetTop;
			Vector3 position = unitController.transform.position + posOffsetTop;
			Vector3 vector = Camera.main.WorldToScreenPoint(position);
			if (AppGame.ScreenPointToLocalPointInRectangle(rtf_Parent, vector, out var localPoint))
			{
				rtf_Image.localPosition = localPoint;
			}
		}
	}

	public void SetParent()
	{
		base.transform.SetParent(rtf_Parent);
	}
}
