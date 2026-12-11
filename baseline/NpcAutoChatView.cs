using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class NpcAutoChatView : Form
{
	public RectTransform m_ChatMsgPrefab;

	public RectTransform m_Content;

	public ScrollRect m_ScrollRect;

	private List<ChatMsgPrefab> m_CreatedChatMsgPrefab = new List<ChatMsgPrefab>();

	private List<ChatMsgPrefab> m_ChatMsgPrefabPool = new List<ChatMsgPrefab>();

	private Coroutine m_Coroutine;

	private Dialoguelist m_CurrentDialog;

	private ChatMsgPrefab m_CurrentChatMsgPrefab;

	private Sequence _sequence;

	private Queue<long> m_WaitShowDialogIds = new Queue<long>();

	private Queue<Dialoguelist> m_WaitShowDialogs = new Queue<Dialoguelist>();

	public Action m_OnFinished;

	private float m_ShowTime = 2f;

	protected override void Awake()
	{
		base.Awake();
		m_ChatMsgPrefab.SetActivate(active: false);
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		foreach (ChatMsgPrefab item in m_CreatedChatMsgPrefab)
		{
			item.SetActivate(active: false);
		}
		m_ChatMsgPrefabPool.AddRange(m_CreatedChatMsgPrefab);
		DoOpenAnim();
	}

	private void DoOpenAnim()
	{
		if (_sequence != null && _sequence.IsPlaying())
		{
			_sequence.Kill();
			_sequence = null;
		}
		CanvasGroup canvasGroup = base.transform.GetOrAddComponent<CanvasGroup>();
		canvasGroup.alpha = 0f;
		_sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		_sequence.Append(DOTween.To(() => canvasGroup.alpha, delegate(float v)
		{
			canvasGroup.alpha = v;
		}, 1f, 0.5f));
		_sequence.AppendCallback(delegate
		{
			_sequence = null;
		});
	}

	protected override void OnClose()
	{
		base.OnClose();
		if (m_Coroutine != null)
		{
			StopCoroutine(m_Coroutine);
			m_Coroutine = null;
		}
		if (m_CurrentDialog != null)
		{
			Dialoguelist.IsVirtualDialogue(m_CurrentDialog.id);
		}
	}

	public void SetScrollViewPos(Vector2 pos)
	{
		m_ScrollRect.GetComponent<RectTransform>().anchoredPosition = pos;
	}

	public void ShowAutoDialogByNpcStringLang(int npcId, int stringLangId)
	{
		Dialoguelist dialoguelist = new Dialoguelist();
		dialoguelist.chatlangid = stringLangId;
		if (m_Coroutine != null)
		{
			m_WaitShowDialogs.Enqueue(dialoguelist);
			return;
		}
		m_CurrentDialog = dialoguelist;
		m_Coroutine = StartCoroutine(StartDialogChat(npcId));
	}

	public void ShowAutoDialogByNpcStr(int npcId, string str, float showTime = 2f)
	{
		Dialoguelist dialoguelist = new Dialoguelist();
		m_ShowTime = showTime;
		if (m_Coroutine != null)
		{
			m_WaitShowDialogs.Enqueue(dialoguelist);
			return;
		}
		m_CurrentDialog = dialoguelist;
		m_Coroutine = StartCoroutine(StartDialogChat(npcId, str));
	}

	public void ShowAutoDialog(long dialogId)
	{
		Dialoguelist infoById = Dialoguelist.GetInfoById(dialogId);
		if (infoById == null)
		{
			Close();
		}
		if (m_Coroutine != null)
		{
			m_WaitShowDialogIds.Enqueue(dialogId);
			return;
		}
		m_CurrentDialog = infoById;
		m_Coroutine = StartCoroutine(StartDialogChat());
	}

	private IEnumerator StartDialogChat(int m_CurrentDialognameNpcId = 0, string chatString = "")
	{
		if (m_CurrentDialog == null)
		{
			yield break;
		}
		long num = 0L;
		string text = DataManager.GetStringLangById(m_CurrentDialog.nameid);
		if (m_CurrentDialog.nameid == 0L)
		{
			text = WorldManager.Instance.m_PlayerEntity.m_name;
		}
		string text2 = DataManager.ParseString(null, m_CurrentDialog.chatlangid);
		if (Tools.IsStrAvailable(chatString))
		{
			text2 = chatString;
		}
		if (string.IsNullOrEmpty(text2) && m_CurrentDialog.chatlangid != 0L)
		{
			text2 = DataManager.ParseString(null, m_CurrentDialog.chatlangid1);
		}
		NpcPrototypeBase value;
		if (m_CurrentDialog.moduleId == 0)
		{
			num = 1L;
		}
		else if (NpcPrototypeBase.mTemplateList.TryGetValue(m_CurrentDialog.moduleId, out value))
		{
			num = value.headicon;
		}
		if (m_CurrentDialognameNpcId > 0 && WorldManager.Instance.GetEntity(m_CurrentDialognameNpcId) is NpcEntity npcEntity)
		{
			text = npcEntity.GetNpcName();
			num = ((npcEntity.m_NpcPrototypeBase == null) ? npcEntity.guid : npcEntity.GetHeadIcon());
		}
		m_CurrentChatMsgPrefab = CreateChatMsgPrefab();
		m_CurrentChatMsgPrefab.ShowContent(text, text2, null);
		m_CurrentChatMsgPrefab.SetHeadIcon((int)num);
		int m_LineCount = m_CurrentChatMsgPrefab.m_LineCount;
		CanvasGroup canvasGroup = base.transform.GetOrAddComponent<CanvasGroup>();
		while (m_CurrentChatMsgPrefab != null && !m_CurrentChatMsgPrefab.m_ShowFinished)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_Content);
			if (m_ScrollRect.verticalNormalizedPosition < 0f)
			{
				m_ScrollRect.verticalNormalizedPosition -= 5f * Time.deltaTime;
			}
			if (m_ScrollRect.verticalNormalizedPosition < 0f)
			{
				m_ScrollRect.verticalNormalizedPosition = 0f;
			}
			LoadingView loadingView = FormManager.Instance.GetForm(FormType.FORM_TYPE_LOADING) as LoadingView;
			while (Tools.HasOtherViewOpen() || MySceneManager.Instance.IsLoading() || loadingView != null || LoadingView.Instance != null)
			{
				m_CurrentChatMsgPrefab.PauseSequece();
				canvasGroup.alpha = 0f;
				yield return new WaitForEndOfFrame();
			}
			m_CurrentChatMsgPrefab.ResumeSequece();
			canvasGroup.alpha = 1f;
			yield return new WaitForEndOfFrame();
		}
		float showSumTime = 0f;
		while (showSumTime <= m_ShowTime + ((float)m_LineCount - 1.5f))
		{
			showSumTime += Time.deltaTime;
			while (Tools.HasOtherViewOpen())
			{
				m_CurrentChatMsgPrefab.PauseSequece();
				canvasGroup.alpha = 0f;
				yield return new WaitForEndOfFrame();
			}
			m_CurrentChatMsgPrefab.ResumeSequece();
			canvasGroup.alpha = 1f;
			yield return new WaitForEndOfFrame();
		}
		if (!WorldManager.Instance.m_PlayerEntity.m_NpcAutoChatFinishDialogIds.Contains(m_CurrentDialog.id))
		{
			WorldManager.Instance.m_PlayerEntity.m_NpcAutoChatFinishDialogIds.Add(m_CurrentDialog.id);
			WorldManager.Instance.m_PlayerEntity.m_MailManager.OnTrigger(AnswerViewNew.ExtraConditonType.ECT_IsNpcAutoChatFinished);
		}
		if (m_WaitShowDialogs.Count > 0)
		{
			if (m_CurrentDialog != null)
			{
				Dialoguelist.IsVirtualDialogue(m_CurrentDialog.id);
			}
			m_CurrentDialog = m_WaitShowDialogs.Dequeue();
			m_Coroutine = StartCoroutine(StartDialogChat());
		}
		else if (m_CurrentDialog.nextid > 0)
		{
			if (m_CurrentDialog != null)
			{
				Dialoguelist.IsVirtualDialogue(m_CurrentDialog.id);
			}
			m_CurrentDialog = Dialoguelist.GetInfoById(m_CurrentDialog.nextid);
			m_Coroutine = StartCoroutine(StartDialogChat());
		}
		else
		{
			OnCloseClick();
			MPEventManager.Instance.AddNewEvent(MPETypes.ON_AutoChatFinishAll);
			WorldManager.Instance.m_PlayerEntity.m_Quest.DispatchQiyuByTrigger(conditiontype.IsNpcAutoChatFinished, m_CurrentDialog.id);
		}
	}

	public void OnCloseClick()
	{
		if (_sequence != null && _sequence.IsPlaying())
		{
			_sequence.Kill();
			_sequence = null;
		}
		CanvasGroup canvasGroup = base.transform.GetOrAddComponent<CanvasGroup>();
		canvasGroup.alpha = 1f;
		_sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		_sequence.Append(DOTween.To(() => canvasGroup.alpha, delegate(float v)
		{
			canvasGroup.alpha = v;
		}, 0f, 1f));
		_sequence.AppendCallback(delegate
		{
			m_Coroutine = null;
			_sequence = null;
			if (m_WaitShowDialogIds.Count > 0)
			{
				foreach (ChatMsgPrefab item in m_CreatedChatMsgPrefab)
				{
					item.SetActivate(active: false);
				}
				m_ChatMsgPrefabPool.AddRange(m_CreatedChatMsgPrefab);
				DoOpenAnim();
				ShowAutoDialog(m_WaitShowDialogIds.Dequeue());
			}
			else
			{
				if (!SafeClose())
				{
					Close();
				}
				m_OnFinished?.Invoke();
			}
		});
	}

	public ChatMsgPrefab CreateChatMsgPrefab()
	{
		ChatMsgPrefab chatMsgPrefab = null;
		if (m_ChatMsgPrefabPool.Count > 0)
		{
			chatMsgPrefab = m_ChatMsgPrefabPool.First();
			m_ChatMsgPrefabPool.Remove(chatMsgPrefab);
		}
		if (chatMsgPrefab == null)
		{
			chatMsgPrefab = UnityEngine.Object.Instantiate(m_ChatMsgPrefab, m_Content).GetComponent<ChatMsgPrefab>();
		}
		chatMsgPrefab.SetActivate(active: true);
		chatMsgPrefab.transform.SetAsLastSibling();
		if (m_CreatedChatMsgPrefab.Count >= 3)
		{
			m_CreatedChatMsgPrefab.Sort((ChatMsgPrefab a, ChatMsgPrefab b) => (a.transform.GetSiblingIndex() > b.transform.GetSiblingIndex()) ? 1 : (-1));
			ChatMsgPrefab first = m_CreatedChatMsgPrefab.First();
			if (first != null)
			{
				first.HideContent(delegate
				{
					m_CreatedChatMsgPrefab.Remove(first);
					first.SetActivate(active: false);
					if (!m_ChatMsgPrefabPool.Contains(first))
					{
						m_ChatMsgPrefabPool.Add(first);
					}
				});
			}
		}
		if (!m_CreatedChatMsgPrefab.Contains(chatMsgPrefab))
		{
			m_CreatedChatMsgPrefab.Add(chatMsgPrefab);
		}
		return chatMsgPrefab;
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_NPC_AUTO_CHAT;
	}
}
