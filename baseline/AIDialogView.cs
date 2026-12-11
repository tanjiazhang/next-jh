using System;
using System.Collections;
using System.Net;
using System.Net.Sockets;
using System.Text.RegularExpressions;
using Excalibur;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class AIDialogView : Form
{
	public static AIDialogView Instance;

	[Header("DialogView")]
	public GameObject dialogItemPre;

	public Button btnClose;

	public TextMeshProUGUI tipCountText;

	[Header("DialogArea")]
	public ScrollRect contentScroll;

	public RectTransform dialogArea;

	public Button btnHistory;

	[Header("InputArea")]
	public TMP_InputField inputText;

	public Button btnSubmit;

	public Button btnActivity;

	private static string URL = "http://jh.inmotiongame.com/portal/dashuju/index?q=";

	private static int TIMEOUT_TIME = 10000;

	private RectTransform scrollRectTrans;

	private bool isAIAnswer;

	private Coroutine sendAICo;

	private Coroutine webRequestCo;

	private UnityWebRequest connectRequest;

	private AIDialogItem answerItem;

	private MatchCollection linkMatches;

	private bool updateScrollToEnd;

	private float scrollTimer;

	private bool isDrag;

	private new void OnEnable()
	{
		MainViewSettings.X_Instance?.AddCurUIType(CurUIType.AIDialogView);
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_AIDIALOG;
	}

	protected override void Awake()
	{
		base.Awake();
		Instance = this;
		DragComponent orAddComponent = contentScroll.GetOrAddComponent<DragComponent>();
		orAddComponent.On_BeginDrag = delegate
		{
			isDrag = true;
		};
		orAddComponent.On_EndDrag = delegate
		{
			isDrag = false;
		};
		scrollRectTrans = contentScroll.GetComponent<RectTransform>();
		tipCountText.transform.parent.SetActivate(active: false);
	}

	protected override void Start()
	{
		base.Start();
		InitForm();
		LoadTemplateHistory();
		if (Singleton<AIDialogManager>.Instance.isFirstOpen)
		{
			string str = Stringlang.GetStr(AIDialogPrototype.dialogPrototype.welcomeStr);
			if (!string.IsNullOrEmpty(str))
			{
				SendNewDialog(DataManager.GetOrigStringLangByStr(str), isPlayer: false, isDirect: true);
			}
			Singleton<AIDialogManager>.Instance.isFirstOpen = false;
		}
		updateScrollToEnd = true;
	}

	protected override void Update()
	{
		base.Update();
		if (!updateScrollToEnd)
		{
			return;
		}
		scrollTimer += Time.smoothDeltaTime;
		if (scrollTimer >= 0.1f)
		{
			scrollTimer = 0f;
			updateScrollToEnd = false;
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(dialogArea);
		if (isAIAnswer)
		{
			if (!isDrag && contentScroll.content.sizeDelta.y - contentScroll.content.anchoredPosition.y - scrollRectTrans.sizeDelta.y < 50f)
			{
				contentScroll.verticalScrollbar.value = 0f;
			}
		}
		else
		{
			contentScroll.verticalScrollbar.value = 0f;
		}
	}

	protected override void OnClose()
	{
		base.OnClose();
		if (webRequestCo != null)
		{
			StopCoroutine(webRequestCo);
			webRequestCo = null;
		}
	}

	private new void OnDisable()
	{
		MainViewSettings.X_Instance?.RemoveCurUIType(CurUIType.AIDialogView);
		if (webRequestCo != null)
		{
			if (connectRequest != null)
			{
				connectRequest.Abort();
				connectRequest.Dispose();
				connectRequest = null;
			}
			StopCoroutine(webRequestCo);
			webRequestCo = null;
		}
	}

	private void OnDestroy()
	{
		Singleton<AIDialogManager>.Instance.SaveDialogHistory();
	}

	public void InitForm()
	{
		btnClose.onClick.AddListener(BtnCloseClick);
		btnHistory.gameObject.SetActive(Singleton<AIDialogManager>.Instance.historyIndex != -1);
		btnSubmit.onClick.AddListener(BtnSubmitClick);
		btnHistory.onClick.AddListener(LoadHistory);
		btnActivity.onClick.AddListener(BtnActivityClick);
		inputText.onValueChanged.AddListener(delegate(string value)
		{
			if (!KeywordFilter.CanPass(value, out var _))
			{
				Tools.MsgBox(LocalString.illegelinput, null, confirmBtnOnly: true);
				inputText.SetTextWithoutNotify("");
			}
		});
		Singleton<AIDialogManager>.Instance.CanDialogWithAI();
		tipCountText.SetLocalText(Singleton<AIDialogManager>.Instance.CurSendCount + "/" + Singleton<AIDialogManager>.Instance.TotalSendCount);
	}

	public void BtnCloseClick()
	{
		Form.SafeClose(GetFormType());
	}

	public void BtnSubmitClick()
	{
		if (!inputText.text.Equals(string.Empty))
		{
			string text = inputText.text.Trim();
			inputText.text = string.Empty;
			if (!text.Equals(string.Empty))
			{
				SendNewDialog(text, isPlayer: true);
			}
		}
	}

	private void BtnActivityClick()
	{
		if (!AIDialogPrototype.dialogPrototype.activityInfo.Equals(string.Empty))
		{
			SendNewDialog(DataManager.GetOrigStringLangByStr(Stringlang.GetStr(AIDialogPrototype.dialogPrototype.activityInfo)), isPlayer: false, isDirect: true);
		}
	}

	private void LoadHistory()
	{
		for (int i = 0; i < 10; i++)
		{
			AIDialogInfo aIDialogInfo = AIDialogManager.dialogHistoryList[Singleton<AIDialogManager>.Instance.historyIndex--];
			SendDialog(aIDialogInfo).transform.SetAsFirstSibling();
			AIDialogManager.dialogTemplateList.Insert(0, aIDialogInfo);
			LayoutRebuilder.ForceRebuildLayoutImmediate(dialogArea);
			if (Singleton<AIDialogManager>.Instance.historyIndex < 0)
			{
				break;
			}
		}
		if (Singleton<AIDialogManager>.Instance.historyIndex < 0)
		{
			btnHistory.gameObject.SetActive(value: false);
		}
		else
		{
			btnHistory.transform.SetAsFirstSibling();
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(dialogArea);
		LayoutRebuilder.ForceRebuildLayoutImmediate(dialogArea);
	}

	private void LoadTemplateHistory()
	{
		if (AIDialogManager.dialogTemplateList != null && AIDialogManager.dialogTemplateList.Count > 0)
		{
			for (int i = 0; i < AIDialogManager.dialogTemplateList.Count; i++)
			{
				AIDialogInfo info = AIDialogManager.dialogTemplateList[i];
				SendDialog(info);
			}
			LayoutRebuilder.ForceRebuildLayoutImmediate(dialogArea);
		}
		updateScrollToEnd = true;
		scrollTimer = 0f;
	}

	private AIDialogItem SendDialog(AIDialogInfo info)
	{
		AIDialogItem component = UnityEngine.Object.Instantiate(dialogItemPre, dialogArea).GetComponent<AIDialogItem>();
		if (!info.isPlayer && HasLink(info.message))
		{
			component.InitDialog(info, linkMatches);
		}
		else
		{
			component.InitDialog(info);
		}
		return component;
	}

	private void SendNewDialog(string message, bool isPlayer, bool isDirect = false)
	{
		AIDialogInfo aIDialogInfo = new AIDialogInfo();
		aIDialogInfo.isPlayer = isPlayer;
		if (isPlayer)
		{
			aIDialogInfo.modelID = WorldManager.Instance.m_PlayerEntity.modelClothesId.ToString();
		}
		aIDialogInfo.sendTime = (long)DateTime.Now.ToUniversalTime().Subtract(new DateTime(2020, 1, 1)).TotalSeconds;
		aIDialogInfo.message = message;
		AIDialogManager.dialogTemplateList.Add(aIDialogInfo);
		AIDialogItem component = UnityEngine.Object.Instantiate(dialogItemPre, dialogArea).GetComponent<AIDialogItem>();
		if (!isPlayer && isDirect && HasLink(message))
		{
			component.InitDialog(aIDialogInfo, linkMatches);
		}
		else
		{
			component.InitDialog(aIDialogInfo);
		}
		updateScrollToEnd = true;
		scrollTimer = 0f;
		if (isPlayer || (!isPlayer && isDirect))
		{
			if (sendAICo != null)
			{
				StopCoroutine(sendAICo);
				sendAICo = null;
			}
			if (webRequestCo != null)
			{
				if (connectRequest != null)
				{
					connectRequest.Abort();
					connectRequest.Dispose();
					connectRequest = null;
				}
				StopCoroutine(webRequestCo);
				webRequestCo = null;
				isAIAnswer = false;
			}
			if (answerItem != null)
			{
				answerItem = null;
			}
		}
		if (isPlayer)
		{
			sendAICo = StartCoroutine(SendQuestionToAI(message, !Singleton<AIDialogManager>.Instance.CanDialogWithAI()));
		}
		if (!isPlayer && !isDirect)
		{
			answerItem = component;
		}
	}

	private bool HasLink(string messsage)
	{
		string pattern = "\\[link:(.*?)\\]";
		linkMatches = Regex.Matches(messsage, pattern);
		return linkMatches.Count > 0;
	}

	private IEnumerator SendQuestionToAI(string question, bool isOverAsk = false)
	{
		yield return new WaitForSeconds(0.05f);
		if (isOverAsk)
		{
			if (AIDialogPrototype.dialogPrototype.overAskStr.Equals(string.Empty))
			{
				SendNewDialog(LocalString.timeout, isPlayer: false, isDirect: true);
			}
			else
			{
				SendNewDialog(DataManager.GetOrigStringLangByStr(Stringlang.GetStr(AIDialogPrototype.dialogPrototype.overAskStr)), isPlayer: false, isDirect: true);
			}
		}
		else
		{
			webRequestCo = StartCoroutine(SendWebQuestion(question));
			isAIAnswer = true;
			tipCountText.SetLocalText(Singleton<AIDialogManager>.Instance.CurSendCount + "/" + Singleton<AIDialogManager>.Instance.TotalSendCount);
		}
		sendAICo = null;
	}

	private void ChangeAnswerContent(string content)
	{
		if (answerItem != null)
		{
			answerItem.ChangeMessage(content);
		}
		updateScrollToEnd = true;
		scrollTimer = 0f;
	}

	private IEnumerator SendWebQuestion(string question)
	{
		connectRequest = UnityWebRequest.Get(URL + question + "&t=content");
		connectRequest.timeout = TIMEOUT_TIME;
		connectRequest.SendWebRequest();
		if (connectRequest.result == UnityWebRequest.Result.ConnectionError || connectRequest.result == UnityWebRequest.Result.ProtocolError)
		{
			SendNewDialog(LocalString.neterror, isPlayer: false, isDirect: true);
			tipCountText.SetLocalText(Singleton<AIDialogManager>.Instance.CurSendCount + "/" + Singleton<AIDialogManager>.Instance.TotalSendCount);
			isAIAnswer = false;
			answerItem = null;
			connectRequest.Dispose();
			connectRequest = null;
			webRequestCo = null;
			yield break;
		}
		int strCount = 0;
		int resCount = 0;
		while (!connectRequest.isDone)
		{
			if (connectRequest.downloadHandler is DownloadHandlerBuffer downloadHandlerBuffer && strCount != downloadHandlerBuffer.text.Length)
			{
				string[] array = downloadHandlerBuffer.text.Split("\n\n\n\n");
				if (array.Length != 0)
				{
					string text = array[Mathf.Clamp(array.Length - 2, 0, array.Length - 2)];
					if (text.Length != resCount)
					{
						resCount = text.Length;
						if (!text.Equals(string.Empty))
						{
							if (answerItem == null)
							{
								SendNewDialog(text, isPlayer: false);
							}
							else
							{
								ChangeAnswerContent(text);
							}
						}
					}
				}
				strCount = downloadHandlerBuffer.text.Length;
			}
			yield return null;
		}
		if (connectRequest.downloadHandler is DownloadHandlerBuffer downloadHandlerBuffer2)
		{
			string[] array = downloadHandlerBuffer2.text.Split("\n\n\n\n");
			if (array.Length > 1)
			{
				string text2 = array[^2];
				if (!text2.Equals(string.Empty))
				{
					if (answerItem == null)
					{
						SendNewDialog(text2, isPlayer: false);
					}
					else
					{
						ChangeAnswerContent(text2);
					}
				}
			}
		}
		Singleton<AIDialogManager>.Instance.SendDialogToAI();
		connectRequest.Dispose();
		connectRequest = null;
		isAIAnswer = false;
		webRequestCo = null;
		answerItem = null;
	}

	private string GetIPAddress()
	{
		string result = string.Empty;
		try
		{
			IPAddress[] addressList = Dns.GetHostEntry(Dns.GetHostName()).AddressList;
			foreach (IPAddress iPAddress in addressList)
			{
				if (iPAddress.AddressFamily == AddressFamily.InterNetwork)
				{
					result = iPAddress.ToString();
					break;
				}
			}
		}
		catch (Exception)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("IP获取失败");
			}
		}
		return result;
	}
}
