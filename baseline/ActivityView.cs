using System;
using System.Collections;
using System.Collections.Generic;
using LitJson;
using SweetPotato;
using UnityEngine.Networking;
using UnityEngine.UI;

public class ActivityView : Form
{
	public Button btnClose;

	public UIItemGrid activityGrid;

	private string url = "http://jh.inmotiongame.com/portal/index/alist";

	protected override void Awake()
	{
		base.Awake();
		btnClose.onClick.AddListener(delegate
		{
			SafeClose();
		});
	}

	protected override void Start()
	{
		base.Start();
		StartCoroutine(LoadJson(url));
	}

	private IEnumerator LoadJson(string url)
	{
		using UnityWebRequest webRequest = UnityWebRequest.Get(url);
		yield return webRequest.SendWebRequest();
		if (webRequest.result == UnityWebRequest.Result.ConnectionError || webRequest.result == UnityWebRequest.Result.ProtocolError)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError(webRequest.error + "\n Json url: " + url);
			}
			yield break;
		}
		try
		{
			string text = webRequest.downloadHandler.text;
			if (Debuger.EnableLog)
			{
				Debuger.Log(text);
			}
			List<ActivtyData> list = JsonMapper.ToObject<List<ActivtyData>>(text);
			activityGrid.DataProvider = list.ConvertAll((Converter<ActivtyData, UIItemData>)((ActivtyData e) => e));
		}
		catch (Exception ex)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("Load activity Json error: " + ex?.ToString() + "\n Json url: " + url);
			}
		}
	}
}
