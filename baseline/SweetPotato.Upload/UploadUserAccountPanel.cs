using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using LitJson;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace SweetPotato.Upload;

public class UploadUserAccountPanel : MonoBehaviour
{
	public Button btn_Back;

	public ScrollRect scrollRect;

	public GameObject itemPre;

	public UploadFile fileView;

	private List<UploadUserAccountItem> m_ItemList = new List<UploadUserAccountItem>();

	private string m_UserID = "-1";

	private Dictionary<string, UserCloudAccount> m_AccountDict = new Dictionary<string, UserCloudAccount>();

	public bool IsDeleteConfirm { get; private set; }

	private void Awake()
	{
		btn_Back.onClick.AddListener(ClosePanel);
		itemPre.SetActivate(active: false);
	}

	public void OpenPanel(string userID)
	{
		base.gameObject.SetActivate(active: true);
		if (m_UserID.Equals(-1))
		{
			foreach (UploadUserAccountItem item in m_ItemList)
			{
				item.SetActivate(active: false);
			}
			return;
		}
		while (m_ItemList.Count < m_AccountDict.Count)
		{
			UploadUserAccountItem component = UnityEngine.Object.Instantiate(itemPre, scrollRect.content).GetComponent<UploadUserAccountItem>();
			m_ItemList.Add(component);
		}
		int i = 0;
		foreach (KeyValuePair<string, UserCloudAccount> item2 in m_AccountDict)
		{
			m_ItemList[i].SetActivate(active: true);
			m_ItemList[i].InitItem(item2.Key);
			i++;
		}
		for (; i < m_ItemList.Count; i++)
		{
			m_ItemList[i].SetActivate(active: false);
		}
		IsDeleteConfirm = false;
	}

	public void ClosePanel()
	{
		base.gameObject.SetActive(value: false);
	}

	public void InitUserAccount(string userID)
	{
		m_UserID = userID;
		if (Debuger.EnableLog)
		{
			Debuger.LogError("Get User Account: " + userID);
		}
		m_AccountDict.Clear();
		if (!userID.Equals("-1"))
		{
			AppGame.Instance.StartCoroutine(GetUserAccount(userID));
		}
	}

	private IEnumerator GetUserAccount(string userID)
	{
		if (Debuger.EnableLog)
		{
			Debuger.LogError("Get User Account: Start Get");
		}
		WWWForm wWWForm = new WWWForm();
		wWWForm.AddField("pid", m_UserID);
		long num = DateTime.UtcNow.Ticks / 10000;
		wWWForm.AddField("timestamp", num.ToString());
		string tokenByMD = GetTokenByMD5(m_UserID + num + "digua");
		wWWForm.AddField("token", tokenByMD);
		string uri = UploadFile.serverurl + "/getaccount";
		using UnityWebRequest request = UnityWebRequest.Post(uri, wWWForm);
		yield return request.SendWebRequest();
		if (request.result != UnityWebRequest.Result.Success)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError($"Get User Account: 获取账号数据失败： {request.error}  Status Code:  {request.responseCode}");
			}
			yield break;
		}
		UserCloudAccount[] accounts = JsonMapper.ToObject<UserCloudReasponseData>(request.downloadHandler.text).accounts;
		foreach (UserCloudAccount userCloudAccount in accounts)
		{
			m_AccountDict.Add(userCloudAccount.username, userCloudAccount);
		}
	}

	public void OnUserAccountClick(string name)
	{
		if (m_AccountDict.ContainsKey(name))
		{
			fileView.OnUserAccountSelect(name, m_AccountDict[name].password);
			ClosePanel();
		}
	}

	public void DeleteUserAccount(string name, UploadUserAccountItem item)
	{
		if (IsDeleteConfirm)
		{
			return;
		}
		(HintUILayer.Instance.FindOrElsePushForm("MessageBox") as MessageBox).Show(string.Format(LocalString.deleteyunaccount, name), delegate
		{
			if (m_AccountDict.ContainsKey(name))
			{
				StartCoroutine(DeleteAccount(name, item));
				IsDeleteConfirm = false;
			}
		}, confirmBtnOnly: false, LocalString.yes, LocalString.no, delegate
		{
			IsDeleteConfirm = false;
		});
		IsDeleteConfirm = true;
	}

	private IEnumerator DeleteAccount(string name, UploadUserAccountItem item)
	{
		if (m_UserID.Equals("-1"))
		{
			yield break;
		}
		WWWForm wWWForm = new WWWForm();
		wWWForm.AddField("pid", m_UserID);
		wWWForm.AddField("account", name);
		long num = DateTime.UtcNow.Ticks / 10000;
		wWWForm.AddField("timestamp", num.ToString());
		string tokenByMD = GetTokenByMD5(m_UserID + name + num + "digua");
		wWWForm.AddField("token", tokenByMD);
		string uri = UploadFile.serverurl + "/delaccount";
		using UnityWebRequest request = UnityWebRequest.Post(uri, wWWForm);
		yield return request.SendWebRequest();
		if (request.result != UnityWebRequest.Result.Success)
		{
			HintUILayer.Instance.PopMsgBox(LocalString.deletefailbecauseserver);
			yield break;
		}
		JsonData jsonData = JsonMapper.ToObject(request.downloadHandler.text);
		if (jsonData.ContainsKey("errcode"))
		{
			switch ((int)jsonData["errcode"])
			{
			case 0:
				HintUILayer.Instance.PopMsgBox(LocalString.deleteaccountsuccess);
				m_AccountDict.Remove(name);
				fileView.RemoveUserAccount(name);
				item.HideItem();
				break;
			case 404:
				HintUILayer.Instance.PopMsgBox(LocalString.deletefailbecausenotexist);
				break;
			case 500:
				HintUILayer.Instance.PopMsgBox(LocalString.deletefailbecauseserver);
				break;
			default:
				HintUILayer.Instance.PopMsgBox(LocalString.deleteaccountfail);
				break;
			}
		}
	}

	public string GetTokenByMD5(string inputStr)
	{
		using MD5 mD = MD5.Create();
		byte[] bytes = Encoding.UTF8.GetBytes(inputStr);
		byte[] array = mD.ComputeHash(bytes);
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < array.Length; i++)
		{
			stringBuilder.Append(array[i].ToString("x2"));
		}
		return stringBuilder.ToString();
	}

	public int GetUserAccountCount()
	{
		return m_AccountDict.Count;
	}
}
