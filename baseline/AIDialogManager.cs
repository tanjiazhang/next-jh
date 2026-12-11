using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Excalibur;
using LitJson;
using SweetPotato;
using UnityEngine;

public class AIDialogManager : Singleton<AIDialogManager>
{
	[Serializable]
	public class AIDialogData
	{
		public long lastLoginTime;

		public int totalSendCountPerDay;

		public int curSendCount;

		public AIDialogInfo[] dialogInfoArray;
	}

	public static List<AIDialogInfo> dialogHistoryList;

	public static List<AIDialogInfo> dialogTemplateList = new List<AIDialogInfo>();

	public int historyIndex = -1;

	public bool isFirstOpen = true;

	private static string DialogHistoryPath = GameSaving.GetLocalPath() + "unitypackage.json";

	private AIDialogData dialogData;

	public int CurSendCount
	{
		get
		{
			if (dialogData == null)
			{
				CreateDialogData();
			}
			return dialogData.curSendCount;
		}
	}

	public int TotalSendCount
	{
		get
		{
			if (dialogData == null)
			{
				CreateDialogData();
			}
			return dialogData.totalSendCountPerDay;
		}
	}

	protected override void Init()
	{
		base.Init();
		LoadDialogHistory();
	}

	private void LoadDialogHistory()
	{
		if (File.Exists(DialogHistoryPath))
		{
			StreamReader streamReader = new StreamReader(DialogHistoryPath);
			string json = streamReader.ReadToEnd();
			dialogData = JsonMapper.ToObject<AIDialogData>(json);
			dialogData.totalSendCountPerDay = 20;
			dialogHistoryList = dialogData.dialogInfoArray.ToList();
			streamReader.Close();
		}
		dialogTemplateList = new List<AIDialogInfo>();
		RestHistoryIndex();
	}

	public void SaveDialogHistory()
	{
		if (dialogTemplateList.Count == 0)
		{
			if (Debuger.EnableLog)
			{
				Debuger.Log("DonotHaveNewDialog_1");
			}
			return;
		}
		if (dialogData == null)
		{
			dialogData = new AIDialogData();
		}
		if (dialogHistoryList == null)
		{
			dialogHistoryList = dialogTemplateList;
		}
		else
		{
			for (int i = dialogHistoryList.Count - (historyIndex + 1); i < dialogTemplateList.Count; i++)
			{
				dialogHistoryList.Add(dialogTemplateList[i]);
			}
		}
		dialogData.dialogInfoArray = dialogHistoryList.ToArray();
		string value = JsonMapper.ToJson(dialogData);
		StreamWriter streamWriter = new StreamWriter(DialogHistoryPath);
		streamWriter.Write(value);
		streamWriter.Close();
	}

	public void RestHistoryIndex()
	{
		if (dialogHistoryList == null || dialogHistoryList.Count == 0)
		{
			historyIndex = -1;
		}
		else
		{
			historyIndex = dialogHistoryList.Count - 1;
		}
	}

	public bool CanDialogWithAI()
	{
		if (dialogData == null)
		{
			CreateDialogData();
		}
		if (IsAnotherDay())
		{
			dialogData.curSendCount = 0;
			dialogData.lastLoginTime = (long)DateTime.Now.ToUniversalTime().Subtract(new DateTime(2020, 1, 1)).TotalSeconds;
		}
		return true;
	}

	public void SendDialogToAI()
	{
		dialogData.curSendCount++;
		dialogData.lastLoginTime = (long)DateTime.Now.ToUniversalTime().Subtract(new DateTime(2020, 1, 1)).TotalSeconds;
	}

	public void AIConnectError()
	{
		dialogData.curSendCount--;
		dialogData.curSendCount = Mathf.Clamp(dialogData.curSendCount, 0, dialogData.totalSendCountPerDay);
	}

	private bool IsAnotherDay()
	{
		DateTime now = DateTime.Now;
		DateTime dateTime = DateTime.Parse("2020-1-1").AddSeconds(dialogData.lastLoginTime).ToLocalTime();
		if (now.Date != dateTime.Date)
		{
			return true;
		}
		return false;
	}

	private void CreateDialogData()
	{
		dialogData = new AIDialogData();
		dialogData.lastLoginTime = (long)DateTime.Now.ToUniversalTime().Subtract(new DateTime(2020, 1, 1)).TotalSeconds;
		dialogData.totalSendCountPerDay = 20;
		dialogData.curSendCount = 0;
	}
}
