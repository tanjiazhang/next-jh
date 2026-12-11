using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class NpcAutoChatViewXSY : Form
{
	public RectTransform m_ChatMsgPrefabXSY;

	public RectTransform m_Content;

	public ScrollRect m_ScrollRect;

	public List<ChatMsgPrefabXSY> m_CreatedChatMsgPrefabXSY = new List<ChatMsgPrefabXSY>();

	public List<ChatMsgPrefabXSY> m_ChatMsgPrefabXSYPool = new List<ChatMsgPrefabXSY>();

	private Coroutine m_Coroutine;

	private Dialoguelist m_CurrentDialog;

	private ChatMsgPrefabXSY m_CurrentChatMsgPrefabXSY;

	private Sequence _sequence;

	private Queue<int> m_WaitShowDialogIds = new Queue<int>();

	private Queue<Dialoguelist> m_WaitShowDialogs = new Queue<Dialoguelist>();

	public Action m_OnFinished;

	public float m_ShowTime = 0.5f;

	protected override void Awake()
	{
		base.Awake();
		m_ChatMsgPrefabXSY.SetActivate(active: false);
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		foreach (ChatMsgPrefabXSY item in m_CreatedChatMsgPrefabXSY)
		{
			item.SetActivate(active: false);
		}
		m_ChatMsgPrefabXSYPool.AddRange(m_CreatedChatMsgPrefabXSY);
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
		canvasGroup.alpha = 1f;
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

	public void ShowAutoDialog(int dialogId)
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
		string text = DataManager.GetStringLangById(m_CurrentDialog.nameid);
		if (m_CurrentDialog.nameid == 0L)
		{
			text = WorldManager.Instance.m_PlayerEntity.m_name;
		}
		string content = DataManager.ParseString(null, m_CurrentDialog.chatlangid);
		if (Tools.IsStrAvailable(chatString))
		{
			content = chatString;
		}
		if (m_CurrentDialog.moduleId != 0 && NpcPrototypeBase.mTemplateList.TryGetValue(m_CurrentDialog.moduleId, out var value))
		{
			_ = value.headicon;
		}
		if (m_CurrentDialognameNpcId > 0 && WorldManager.Instance.GetEntity(m_CurrentDialognameNpcId) is NpcEntity npcEntity)
		{
			text = npcEntity.GetNpcName();
			if (npcEntity.m_NpcPrototypeBase != null)
			{
				npcEntity.GetHeadIcon();
			}
			else
			{
				_ = npcEntity.guid;
			}
		}
		m_CurrentChatMsgPrefabXSY = CreateChatMsgPrefabXSY();
		m_CurrentChatMsgPrefabXSY.ShowContent(text, content, m_CurrentDialog.nextid <= 0);
		_ = m_CurrentChatMsgPrefabXSY.m_LineCount;
		CanvasGroup canvasGroup = base.transform.GetOrAddComponent<CanvasGroup>();
		while (m_CurrentChatMsgPrefabXSY != null && !m_CurrentChatMsgPrefabXSY.m_ShowFinished)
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
				m_CurrentChatMsgPrefabXSY.PauseSequece();
				yield return new WaitForEndOfFrame();
			}
			m_CurrentChatMsgPrefabXSY.ResumeSequece();
			canvasGroup.alpha = 1f;
			yield return new WaitForEndOfFrame();
		}
		float showSumTime = 0f;
		while (showSumTime <= m_ShowTime)
		{
			showSumTime += Time.deltaTime;
			while (Tools.HasOtherViewOpen())
			{
				m_CurrentChatMsgPrefabXSY.PauseSequece();
				canvasGroup.alpha = 0f;
				yield return new WaitForEndOfFrame();
			}
			m_CurrentChatMsgPrefabXSY.ResumeSequece();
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
			WorldManager.Instance.m_PlayerEntity.m_Quest.DispatchJieMiByTrigger(conditiontype.IsNpcAutoChatFinished, m_CurrentDialog.id, NewConditionType.IsNpcAutoChatFinished);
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
				foreach (ChatMsgPrefabXSY item in m_CreatedChatMsgPrefabXSY)
				{
					item.SetActivate(active: false);
				}
				m_ChatMsgPrefabXSYPool.AddRange(m_CreatedChatMsgPrefabXSY);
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

	public ChatMsgPrefabXSY CreateChatMsgPrefabXSY()
	{
		ChatMsgPrefabXSY chatMsgPrefabXSY = null;
		if (m_ChatMsgPrefabXSYPool.Count > 0)
		{
			chatMsgPrefabXSY = m_ChatMsgPrefabXSYPool.First();
			m_ChatMsgPrefabXSYPool.Remove(chatMsgPrefabXSY);
		}
		if (chatMsgPrefabXSY == null)
		{
			chatMsgPrefabXSY = UnityEngine.Object.Instantiate(m_ChatMsgPrefabXSY, m_Content).GetComponent<ChatMsgPrefabXSY>();
		}
		chatMsgPrefabXSY.SetActivate(active: true);
		chatMsgPrefabXSY.transform.SetAsLastSibling();
		m_CreatedChatMsgPrefabXSY.Add(chatMsgPrefabXSY);
		if (m_CreatedChatMsgPrefabXSY.Count >= 3)
		{
			ChatMsgPrefabXSY first = m_CreatedChatMsgPrefabXSY.First();
			first.HideContent(delegate
			{
				m_CreatedChatMsgPrefabXSY.Remove(first);
				first.SetActivate(active: false);
				m_ChatMsgPrefabXSYPool.Add(first);
			});
		}
		return chatMsgPrefabXSY;
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_NPC_AUTO_CHAT;
	}
}
