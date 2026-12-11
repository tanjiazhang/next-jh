using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AIDialogItem : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	public TextMeshProUGUI timeText;

	public RectTransform messageBGTrans;

	public TextMeshProUGUI messageText;

	public GameObject leftIcon;

	public GameObject rightIcon;

	public GameObject leftArrow;

	public GameObject rightArrow;

	private AIDialogInfo m_Info;

	private bool hasLink;

	private Dictionary<string, string> linkUrlDict;

	private PointerInOutClickComponnet PointerInOutClick;

	private void Awake()
	{
		PointerInOutClick = base.transform.GetOrAddComponent<PointerInOutClickComponnet>();
	}

	public void InitDialog(AIDialogInfo dialogInfo)
	{
		DateTime dateTime = DateTime.Parse("2020-1-1").AddSeconds(dialogInfo.sendTime).ToLocalTime();
		timeText.SetLocalText(string.Format("{0}-{1}-{2} ", dateTime.Year, dateTime.Month.ToString("#00"), dateTime.Day.ToString("#00")) + dateTime.Hour.ToString("#00") + ": " + dateTime.Minute.ToString("#00") + ": " + dateTime.Second.ToString("#00"));
		messageText.SetLocalText(dialogInfo.message);
		PointerInOutClick.On_MouseClick = null;
		if (dialogInfo.isPlayer)
		{
			messageBGTrans.eulerAngles = Vector3.up * 180f;
			leftIcon.SetActive(value: false);
			leftArrow.SetActive(value: false);
			rightIcon.GetComponent<Image>().sprite = Tools.GetIconSprite(IconType.IT_HEAD, dialogInfo.modelID ?? "");
		}
		else
		{
			messageBGTrans.eulerAngles = Vector3.zero;
			rightIcon.SetActive(value: false);
			rightArrow.SetActive(value: false);
			leftIcon.GetComponent<Image>().sprite = Tools.GetIconSprite(IconType.IT_HEAD, "1851");
			PointerInOutClick.On_MouseClick = delegate
			{
				MailChatItemSlot.CheckTextLink(messageText);
			};
		}
		m_Info = dialogInfo;
	}

	public void InitDialog(AIDialogInfo dialogInfo, MatchCollection linkMatches)
	{
		InitDialog(dialogInfo);
		hasLink = true;
		linkUrlDict = new Dictionary<string, string>();
		string text = dialogInfo.message;
		for (int i = 0; i < linkMatches.Count; i++)
		{
			string value = linkMatches[i].Groups[1].Value;
			string text2 = AIDialogPrototype.dialogPrototype.linksStr[int.Parse(value)];
			value = value + "_" + i;
			string newValue = "<link=\"" + value + "\"><u><#0024FF>" + text2 + "</color></u></link>";
			text = text.Replace(linkMatches[i].Groups[0].Value, newValue);
			linkUrlDict.Add(value, text2);
		}
		messageText.SetLocalText(text);
	}

	public void ChangeMessage(string replaceStr)
	{
		messageText.SetLocalText(replaceStr);
		m_Info.message = replaceStr;
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (!hasLink)
		{
			return;
		}
		int num = TMP_TextUtilities.FindIntersectingLink(position: new Vector3(eventData.position.x, eventData.position.y, 0f), text: messageText, camera: AppGame.Instance.m_UIGammaCorrect ? eventData.pressEventCamera : null);
		if (num != -1)
		{
			TMP_LinkInfo tMP_LinkInfo = messageText.textInfo.linkInfo[num];
			if (linkUrlDict.TryGetValue(tMP_LinkInfo.GetLinkID(), out var value))
			{
				AppGame.OpenURLHack(value);
			}
		}
	}
}
