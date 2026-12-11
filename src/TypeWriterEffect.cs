using System;
using System.Collections;
using System.Collections.Generic;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TypeWriterEffect : MonoBehaviour
{
	public delegate void OnFinishEvent();

	public float charsPerSecond = 0.05f;

	private string words;

	private string tempStr;

	private bool isActive;

	private float timer;

	private TextMeshProUGUI myText;

	private Text myTextOld;

	private int currentPos;

	public OnFinishEvent _OnFinishEvent;

	private bool hasBr;

	private bool hasColor;

	private bool hasEmoji;

	private bool fromChat;

	private List<string> emojiList = new List<string>();

	public bool IsWriting()
	{
		return isActive;
	}

	private void Start()
	{
	}

	private void Update()
	{
		OnStartWriter();
	}

	public void StartEffect(bool _fromChat = false)
	{
		fromChat = _fromChat;
		timer = 0f;
		emojiList.Clear();
		myText = GetComponent<TextMeshProUGUI>();
		if (myText != null)
		{
			words = myText.text;
			myText.text = "";
		}
		else
		{
			myTextOld = GetComponent<Text>();
			words = myTextOld.text;
			myTextOld.text = "";
		}
		currentPos = 0;
		isActive = true;
		if (words.Contains("<nobr"))
		{
			hasBr = true;
		}
		if (words.Contains("<color"))
		{
			hasColor = true;
		}
		if (words.Contains("<sprite"))
		{
			hasEmoji = true;
		}
		tempStr = words.Replace("<nobr>", "").Replace("</nobr>", "");
	}

	private void OnStartWriter()
	{
		if (!isActive)
		{
			return;
		}
		timer += Time.unscaledDeltaTime;
		if (!(timer >= charsPerSecond) || tempStr.Length <= 0)
		{
			return;
		}
		timer = 0f;
		currentPos++;
		string text = tempStr.Substring(0, currentPos);
		if (hasColor && text[currentPos - 1] == '<' && tempStr[currentPos] == 'c')
		{
			int num = tempStr.Substring(currentPos, tempStr.Length - text.Length).IndexOf("</color>") + text.Length;
			if (num != -1)
			{
				num += 8;
				currentPos = num;
				text = tempStr.Substring(0, currentPos);
			}
		}
		if (fromChat && hasEmoji)
		{
			if (text[currentPos - 1] == '<' && tempStr[currentPos] == 's')
			{
				int num2 = tempStr.Substring(currentPos, tempStr.Length - text.Length).IndexOf("e>") + text.Length;
				if (num2 != -1)
				{
					string text2 = tempStr.Substring(currentPos - 1, num2 + 2 - (text.Length - 1));
					MPEventArgs e = new MPEventArgs(MPETypes.NpcChatShowEmoji);
					e.Params.Add(text2);
					MPEventManager.Instance.AddNewEvent(e);
					emojiList.Add(text2);
					currentPos = num2 + 2;
					text = tempStr.Substring(0, text.Length - 1);
				}
			}
			for (int i = 0; i < emojiList.Count; i++)
			{
				text = text.Replace(emojiList[i], string.Empty);
			}
		}
		if (currentPos >= tempStr.Length)
		{
			OnFinish();
			return;
		}
		if (hasBr)
		{
			text = "<nobr>" + text + "</nobr>";
		}
		if (myText != null)
		{
			myText.text = text;
		}
		else
		{
			myTextOld.text = text;
		}
	}

	public void OnFinish()
	{
		isActive = false;
		timer = 0f;
		currentPos = 0;
		if (!fromChat || !hasEmoji)
		{
			if (myText != null)
			{
				myText.text = words;
			}
			else
			{
				myTextOld.text = words;
			}
		}
		hasBr = false;
		hasColor = false;
		hasEmoji = false;
		emojiList.Clear();
		CheckAutoTalk();
		if (_OnFinishEvent != null)
		{
			_OnFinishEvent();
		}
	}

	private IEnumerator WaitDoOnClickNext()
	{
		NpcChatView npcChatView = FormManager.Instance.FindStack("NpcChatView") as NpcChatView;
		long curId = npcChatView.m_lstDlg.id;
		while (Tools.IsStrAvailable(NpcChatView.m_LastAudio))
		{
			yield return null;
		}
		AppGame.Instance.WaitTimeDo(1f, delegate
		{
			NpcChatView npcChatView2 = FormManager.Instance.FindStack("NpcChatView") as NpcChatView;
			if (npcChatView2 != null && curId == npcChatView2.m_lstDlg.id)
			{
				npcChatView2.OnClickNext();
			}
		});
	}

	public void CheckAutoTalk()
	{
		if (!AppGame.Instance.autoTalk || !AppGame.Instance.m_AutoTalkTest)
		{
			return;
		}
		NpcChatView npcChatView = FormManager.Instance.FindStack("NpcChatView") as NpcChatView;
		if (npcChatView != null && npcChatView.isActiveAndEnabled)
		{
			_OnFinishEvent = null;
			_OnFinishEvent = (OnFinishEvent)Delegate.Combine(_OnFinishEvent, (OnFinishEvent)delegate
			{
				StartCoroutine(WaitDoOnClickNext());
			});
		}
	}
}
