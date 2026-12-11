using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using LitJson;
using Steamworks;
using SweetPotato;
using SweetPotato.Upload;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using UnityWebSocket;
using rail;

public class UploadFile : Form
{
	public static UploadFile Instance;

	public Transform regisloginPart;

	public Transform regisPart;

	public Transform loginPart;

	public Transform tipsUp;

	public Transform tipsDown;

	public Transform activationcodePanel;

	public Transform activeationBangZhuPanel;

	public TextMeshProUGUI jihuomaguizheText;

	public TextMeshProUGUI jihuomatujingText;

	public Button changezhanghaoBtn;

	public RectTransform activedCodeContent;

	public RectTransform activedCodeContentPrefab;

	public List<RectTransform> createdActivedCode = new List<RectTransform>();

	public Button btnLogin;

	public Button btnRegisOpen;

	public Button btn_UserPanel;

	public TMP_InputField regisName;

	public TMP_InputField regisps1;

	public TMP_InputField regisps2;

	public TMP_InputField regisPhoneNumber;

	public TMP_InputField loginName;

	public TMP_InputField loginPassword;

	public TMP_InputField activationcodeInputField;

	public TextMeshProUGUI zhanghaoText;

	public TextMeshProUGUI loginUser;

	public TextMeshProUGUI hint;

	public static string username = "";

	public static string phonenumber = "";

	public static string uplist = "";

	public static string downlist = "";

	public static int buyflag = 0;

	public static List<string> zanidlist = new List<string>();

	public static List<string> caiidlist = new List<string>();

	public static bool m_bInForum = false;

	public static bool m_bInDLCView = false;

	public static List<int> buyedShangChengIds = new List<int>();

	public static Dictionary<string, string> filecotentInfos = new Dictionary<string, string>();

	public static List<string> m_usedActivationCodes = new List<string>();

	public static List<string> m_ActivationCodeGetItems = new List<string>();

	public static Dictionary<long, int> m_ActivatedItemIds = new Dictionary<long, int>();

	public static Dictionary<long, int> m_ActivatedItemIdsFromDlc = new Dictionary<long, int>();

	public static WebSocket m_WebSocket;

	public FaceDataPanel dataPanel;

	public UploadUserAccountPanel panel_UserAccount;

	public static string urlNew = "http://jh.inmotiongame.com/portal/code/index";

	public static string getActivateUrl = "http://jh.inmotiongame.com/portal/code/get_items";

	public static string Token = "";

	public Action m_Action;

	public bool m_NotClose;

	private int faceIndex;

	public static Dictionary<string, int> m_SendedError = new Dictionary<string, int>();

	public static bool m_WSConnected = false;

	public static WebSocket socket;

	public static string serverurl
	{
		get
		{
			if (string.IsNullOrEmpty(AppGame.Instance.m_ServerUrl))
			{
				return "http://113.44.49.187:4980";
			}
			return AppGame.Instance.m_ServerUrl;
		}
	}

	public static string serverWsUrl
	{
		get
		{
			string arg = serverurl.Split(':')[1].Substring(2);
			return $"ws://{arg}:4981";
		}
	}

	public static bool IsItemActive(long itemId)
	{
		foreach (string activationCodeGetItem in m_ActivationCodeGetItems)
		{
			if (activationCodeGetItem.Contains(itemId.ToString()))
			{
				return true;
			}
		}
		if (m_ActivatedItemIdsFromDlc.ContainsKey(itemId))
		{
			return true;
		}
		return false;
	}

	protected override void Awake()
	{
		Instance = this;
		base.Awake();
		regisloginPart.gameObject.SetActive(value: false);
		regisPart.gameObject.SetActive(value: false);
		loginPart.gameObject.SetActive(value: false);
		tipsUp.gameObject.SetActive(value: false);
		tipsDown.gameObject.SetActive(value: false);
		activedCodeContentPrefab.gameObject.SetActivate(active: false);
		activeationBangZhuPanel.SetActivate(active: false);
		dataPanel.SetActivate(active: false);
		btnRegisOpen.onClick.AddListener(ShowRegisPart);
		btn_UserPanel?.onClick.AddListener(ShowUserAccountPanel);
	}

	private new void OnEnable()
	{
		MainViewSettings.X_Instance?.SetCurOtherUIType(CurUIOtherType.Input);
	}

	private new void OnDisable()
	{
		MainViewSettings.X_Instance?.SetCurOtherUIType(CurUIOtherType.Nomal);
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		ShowRegisloginPart();
		hint.SetLocalText("");
		if (WorldManager.Instance.sendlogfile)
		{
			WorldManager.Instance.sendlogfile = false;
			OnClickSendLogFile();
		}
		if ((bool)panel_UserAccount)
		{
			panel_UserAccount.InitUserAccount(GetUserID());
		}
	}

	public void OnClickClose()
	{
		if (!Form.SafeClose(FormType.FORM_TYPE_UPLOADFILE))
		{
			Close();
		}
		if (m_bInForum && !Form.SafeClose(FormType.FORM_TYPE_FORUM))
		{
			FormManager.Instance.Find("ForumView")?.Close();
		}
	}

	public void HideAllPart()
	{
		regisPart.gameObject.SetActive(value: false);
		loginPart.gameObject.SetActive(value: false);
		tipsUp.gameObject.SetActive(value: false);
		tipsDown.gameObject.SetActive(value: false);
		regisloginPart.gameObject.SetActive(value: false);
		activationcodePanel.SetActivate(active: false);
		panel_UserAccount.SetActivate(active: false);
	}

	public void ShowRegisloginPart()
	{
		HideAllPart();
		regisloginPart.gameObject.SetActive(value: true);
		loginName.text = GameSaving.Instance.m_bUsername;
		loginPassword.text = GameSaving.Instance.m_bPassword;
	}

	public void ShowRegisPart()
	{
		if (GetUserID().Equals("-1"))
		{
			HintUILayer.Instance.PopMsgBox(LocalString.relogin);
			return;
		}
		HideAllPart();
		regisPart.gameObject.SetActive(value: true);
	}

	public void ShowUserAccountPanel()
	{
		panel_UserAccount.OpenPanel(GetUserID());
	}

	public void RemoveUserAccount(string name)
	{
		if (loginName.text.Equals(name))
		{
			loginName.text = string.Empty;
			loginPassword.text = string.Empty;
			GameSaving.Instance.m_bUsername = string.Empty;
			GameSaving.Instance.m_bPassword = string.Empty;
			Token = string.Empty;
			MPEventArgs args = new MPEventArgs(MPETypes.Delete_CloudAccount);
			MPEventManager.Instance.AddNewEventImmediately(args);
		}
	}

	public void OnUserAccountSelect(string name, string pwd)
	{
		loginName.text = name;
		loginPassword.text = pwd;
	}

	public void ShowLoginPart()
	{
		HideAllPart();
		loginPart.gameObject.SetActive(value: true);
	}

	public void ShowActivationCodePanel()
	{
		HideAllPart();
		activationcodePanel.SetActivate(active: true);
		zhanghaoText.SetLocalText(username);
		jihuomaguizheText.SetLocalText(LocalString.activatecoderole);
		jihuomatujingText.SetLocalText(LocalString.activatecodetujing);
		if (string.IsNullOrEmpty(Token))
		{
			changezhanghaoBtn.GetComponentInChildren<TextMeshProUGUI>().SetLocalText(LocalString.login);
			zhanghaoText.SetActivate(active: false);
		}
		else
		{
			changezhanghaoBtn.GetComponentInChildren<TextMeshProUGUI>().SetLocalText(LocalString.changeaccount);
			zhanghaoText.SetActivate(active: true);
		}
		createdActivedCode.ClearListGameObject();
		foreach (string usedActivationCode in m_usedActivationCodes)
		{
			RectTransform rectTransform = UnityEngine.Object.Instantiate(activedCodeContentPrefab, activedCodeContent);
			rectTransform.SetActivate(active: true);
			rectTransform.GetComponent<TextMeshProUGUI>().SetLocalText(usedActivationCode);
			createdActivedCode.Add(rectTransform);
		}
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_UPLOADFILE;
	}

	public static void PraseUplist()
	{
		zanidlist.Clear();
		caiidlist.Clear();
		string[] array = uplist.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			zanidlist.Add(array[i]);
		}
		array = downlist.Split('|');
		for (int j = 0; j < array.Length; j++)
		{
			caiidlist.Add(array[j]);
		}
	}

	public IEnumerator SendLogin(string _url, WWWForm _wForm)
	{
		WWW postData = new WWW(_url, _wForm);
		yield return postData;
		if (postData.error != null)
		{
			HintUILayer.Instance.PopMsgBox(string.Format(LocalString.loginerror, postData.error));
			if (Debuger.EnableLog)
			{
				Debuger.Log(postData.error);
			}
		}
		else
		{
			if (Debuger.EnableLog)
			{
				Debuger.Log(postData.text);
			}
			JsonData jsonData = JsonMapper.ToObject(postData.text);
			if (jsonData.Keys.Contains("errcode"))
			{
				switch ((int)jsonData["errcode"])
				{
				case 0:
				{
					username = jsonData["username"].ToString();
					if (jsonData.Keys.Contains("uplist"))
					{
						uplist = jsonData["uplist"].ToString();
					}
					if (jsonData.Keys.Contains("downlist"))
					{
						downlist = jsonData["downlist"].ToString();
					}
					buyflag = 0;
					if (jsonData.Keys.Contains("buyflag"))
					{
						buyflag = (int)jsonData["buyflag"] << 16;
					}
					if (jsonData.ContainsKey("token"))
					{
						Token = jsonData["token"].ToString();
					}
					filecotentInfos.Clear();
					for (int i = 0; i < 8; i++)
					{
						string text = $"filecontent{i}Info";
						if (jsonData.ContainsKey(text))
						{
							filecotentInfos[text] = jsonData[text].ToString();
						}
					}
					if (jsonData.Keys.Contains("usedActivationCodes"))
					{
						try
						{
							List<string> collection = JsonMapper.ToObject<List<string>>(jsonData["usedActivationCodes"].ToJson());
							m_usedActivationCodes.Clear();
							m_usedActivationCodes.AddRange(collection);
						}
						catch (Exception message)
						{
							if (Debuger.EnableLog)
							{
								Debuger.LogError(message);
							}
						}
					}
					if (jsonData.Keys.Contains("activationCodeGetItems"))
					{
						try
						{
							List<string> collection2 = JsonMapper.ToObject<List<string>>(jsonData["activationCodeGetItems"].ToJson());
							m_ActivationCodeGetItems.Clear();
							m_ActivationCodeGetItems.AddRange(collection2);
							m_ActivatedItemIds.Clear();
							foreach (string activationCodeGetItem in m_ActivationCodeGetItems)
							{
								string[] array = activationCodeGetItem.Split("&");
								for (int j = 0; j < array.Length; j++)
								{
									string[] array2 = array[j].Split("|");
									if (array2.Length >= 2 && int.TryParse(array2[0], out var result) && int.TryParse(array2[1], out var result2) && ItemPrototype.GetItemPrototype(result) != null)
									{
										if (!m_ActivatedItemIds.ContainsKey(result))
										{
											m_ActivatedItemIds[result] = 0;
										}
										m_ActivatedItemIds[result] += result2;
									}
								}
							}
						}
						catch (Exception message2)
						{
							if (Debuger.EnableLog)
							{
								Debuger.LogError(message2);
							}
						}
					}
					if (jsonData.ContainsKey("phonenumber"))
					{
						phonenumber = jsonData["phonenumber"].ToString();
					}
					PraseUplist();
					if (m_bInForum)
					{
						Form.SafeClose(FormType.FORM_TYPE_UPLOADFILE);
						ForumView forumView = FormManager.Instance.Find("ForumView") as ForumView;
						if (forumView != null)
						{
							forumView.RefreshList();
						}
					}
					else
					{
						_ = m_Action;
					}
					if (m_Action != null)
					{
						if (!m_NotClose)
						{
							OnClickClose();
						}
						m_Action();
						m_Action = null;
						m_NotClose = false;
					}
					else if (FileView.Instance != null && FileView.Instance.gameObject.activeInHierarchy)
					{
						OnClickClose();
						FileView.Instance.Dirty(isRightNow: true);
					}
					if (jsonData.ContainsKey("dbVersion"))
					{
						AppGame.Instance.serverDBVersion = (int)jsonData["dbVersion"];
					}
					string bPassword = jsonData["password"].ToString();
					HintUILayer.Instance.PopMsgBox(LocalString.loginsuccess);
					loginUser.SetLocalText(username);
					GameSaving.Instance.m_bUsername = username;
					GameSaving.Instance.m_bPassword = bPassword;
					GameSaving.Instance.SaveLocalFile();
					if (WorldManager.Instance.m_PlayerEntity != null)
					{
						WorldManager.Instance.m_PlayerEntity.m_itemStorage?.GetActiveItem();
					}
					break;
				}
				case 1:
					HintUILayer.Instance.PopMsgBox(LocalString.nameorpwnonstamdard);
					break;
				case 2:
					HintUILayer.Instance.PopMsgBox(LocalString.namenotexist);
					break;
				case 3:
					HintUILayer.Instance.PopMsgBox(LocalString.pwerror);
					break;
				}
			}
		}
		postData.Dispose();
	}

	private IEnumerator GetCodeItem(string userID)
	{
		WWWForm wWWForm = new WWWForm();
		long num = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
		wWWForm.AddField("uid", userID);
		wWWForm.AddField("time", $"{num}");
		string value = Encrypt(userID + num + "digua").Substring(8, 16);
		wWWForm.AddField("token", value);
		WWW postData1 = new WWW(getActivateUrl, wWWForm);
		yield return postData1;
		try
		{
			JsonData jsonData = JsonMapper.ToObject(postData1.text);
			if (!jsonData.Keys.Contains("errcode"))
			{
				yield break;
			}
			if ((int)jsonData["errcode"] == 0)
			{
				if (!jsonData.ContainsKey("data"))
				{
					yield break;
				}
				JsonData jsonData2 = jsonData["data"];
				for (int i = 0; i < jsonData2.Count; i++)
				{
					if (!m_ActivationCodeGetItems.Contains(jsonData2[i].ToString()))
					{
						m_ActivationCodeGetItems.Add(jsonData2[i].ToString());
					}
				}
				try
				{
					foreach (string activationCodeGetItem in m_ActivationCodeGetItems)
					{
						string[] array = activationCodeGetItem.Split("&");
						for (int j = 0; j < array.Length; j++)
						{
							string[] array2 = array[j].Split("|");
							if (array2.Length >= 2 && int.TryParse(array2[0], out var result) && int.TryParse(array2[1], out var result2) && ItemPrototype.GetItemPrototype(result) != null)
							{
								if (!m_ActivatedItemIds.ContainsKey(result))
								{
									m_ActivatedItemIds[result] = 0;
								}
								m_ActivatedItemIds[result] += result2;
							}
						}
					}
					yield break;
				}
				catch (Exception exception)
				{
					Debug.LogException(exception);
					yield break;
				}
			}
			string requestfail = LocalString.requestfail;
			if (jsonData.Keys.Contains("errinfo"))
			{
				_ = requestfail + "：" + jsonData["errinfo"];
			}
		}
		catch (Exception exception2)
		{
			Debug.LogException(exception2);
		}
		finally
		{
			postData1.Dispose();
		}
	}

	public IEnumerator SendRegis(string _url, WWWForm _wForm, Action successAction)
	{
		WWW postData = new WWW(_url, _wForm);
		yield return postData;
		if (postData.error != null)
		{
			HintUILayer.Instance.PopMsgBox(string.Format(LocalString.registfail, postData.error));
			if (Debuger.EnableLog)
			{
				Debuger.Log(postData.error);
			}
		}
		else
		{
			if (Debuger.EnableLog)
			{
				Debuger.Log(postData.text);
			}
			JsonData jsonData = JsonMapper.ToObject(postData.text);
			if (jsonData.Keys.Contains("errcode"))
			{
				switch ((int)jsonData["errcode"])
				{
				case 0:
					HintUILayer.Instance.PopMsgBox(LocalString.registsuccess);
					successAction?.Invoke();
					break;
				case 1:
					HintUILayer.Instance.PopMsgBox(LocalString.nameorpwnonstamdard);
					break;
				case 2:
					HintUILayer.Instance.PopMsgBox(LocalString.nameexisted);
					break;
				case 3:
				{
					string text = LocalString.registfail2;
					if (jsonData.Keys.Contains("errinfo"))
					{
						text += jsonData["errinfo"];
					}
					HintUILayer.Instance.PopMsgBox(text);
					break;
				}
				case 5:
					HintUILayer.Instance.PopMsgBox(LocalString.limitregistnum);
					break;
				}
			}
		}
		postData.Dispose();
	}

	public IEnumerator SendUpload(string _url, WWWForm _wForm)
	{
		_wForm.AddField("token", Token);
		WWW postData = new WWW(_url, _wForm);
		yield return postData;
		if (postData.error != null)
		{
			hint.SetLocalText(LocalString.uploadfail2, postData.error);
			if (Debuger.EnableLog)
			{
				Debuger.Log(postData.error);
			}
		}
		else
		{
			if (Debuger.EnableLog)
			{
				Debuger.Log(postData.text);
			}
			JsonData jsonData = JsonMapper.ToObject(postData.text);
			if (jsonData.Keys.Contains("errcode"))
			{
				switch ((int)jsonData["errcode"])
				{
				case 0:
					hint.SetLocalText(LocalString.uploadsuccess);
					break;
				case 401:
					hint.SetLocalText(LocalString.loginlose);
					break;
				default:
				{
					string text = null;
					if (jsonData.Keys.Contains("errinfo"))
					{
						text = jsonData["errinfo"].ToString();
					}
					hint.SetLocalText(LocalString.uploadfail2, text ?? "");
					break;
				}
				}
			}
		}
		postData.Dispose();
	}

	public void GetFaceData(string uid, MPETypes type, int index)
	{
		faceIndex = index;
		string url = serverurl + "/getNieNianData";
		WWWForm wWWForm = new WWWForm();
		wWWForm.AddField("uid", uid);
		StartCoroutine(SendGetFaceData(url, wWWForm, type, uid));
	}

	public IEnumerator SendGetFaceData(string _url, WWWForm _wForm, MPETypes type, string uid)
	{
		_wForm.AddField("token", Token);
		WWW postData = new WWW(_url, _wForm);
		yield return postData;
		if (postData.error != null)
		{
			hint.SetLocalText(LocalString.uploadfail2, postData.error);
			if (Debuger.EnableLog)
			{
				Debuger.Log(postData.error);
			}
		}
		else
		{
			if (Debuger.EnableLog)
			{
				Debuger.Log(postData.text);
			}
			JsonData jsonData = JsonMapper.ToObject(postData.text);
			if (jsonData.Keys.Contains("errcode"))
			{
				switch ((int)jsonData["errcode"])
				{
				case 0:
				{
					hint.SetLocalText(LocalString.uploadsuccess);
					MPEventArgs e = new MPEventArgs(type);
					e.Params.Add(faceIndex);
					e.Params.Add(postData.text);
					e.Params.Add(uid);
					MPEventManager.Instance.AddNewEventImmediately(e);
					break;
				}
				case 401:
					hint.SetLocalText(LocalString.loginlose);
					break;
				default:
				{
					string text = null;
					if (jsonData.Keys.Contains("errinfo"))
					{
						text = jsonData["errinfo"].ToString();
					}
					hint.SetLocalText(LocalString.uploadfail2, text ?? "");
					break;
				}
				}
			}
		}
		postData.Dispose();
	}

	public void UpFaceData(int index)
	{
		faceIndex = index;
		JsonData jsonData = new JsonData();
		JsonWriterWrap jsonWriterWrap = new JsonWriterWrap();
		jsonWriterWrap.jsonData = jsonData;
		WorldManager.Instance.m_PlayerEntity.GetCurFaceInfo().Save(jsonWriterWrap);
		string url = serverurl + "/uploadNieNianData";
		WWWForm wWWForm = new WWWForm();
		wWWForm.AddField("jsonBase64Data", jsonData.ToJson());
		StartCoroutine(SendUpFace(url, wWWForm));
	}

	public IEnumerator SendUpFace(string _url, WWWForm _wForm)
	{
		_wForm.AddField("token", Token);
		WWW postData = new WWW(_url, _wForm);
		yield return postData;
		if (postData.error != null)
		{
			hint.SetLocalText(LocalString.uploadfail2, postData.error);
			if (Debuger.EnableLog)
			{
				Debuger.Log(postData.error);
			}
		}
		else
		{
			if (Debuger.EnableLog)
			{
				Debuger.Log(postData.text);
			}
			JsonData jsonData = JsonMapper.ToObject(postData.text);
			if (jsonData.Keys.Contains("errcode"))
			{
				switch ((int)jsonData["errcode"])
				{
				case 0:
				{
					hint.SetLocalText(LocalString.uploadsuccess);
					MPEventArgs e = new MPEventArgs(MPETypes.FaceUpFinish);
					e.Params.Add(faceIndex);
					e.Params.Add(postData.text);
					MPEventManager.Instance.AddNewEventImmediately(e);
					break;
				}
				case 401:
					hint.SetLocalText(LocalString.loginlose);
					break;
				default:
				{
					string text = null;
					if (jsonData.Keys.Contains("errinfo"))
					{
						text = jsonData["errinfo"].ToString();
					}
					hint.SetLocalText(LocalString.uploadfail2, text ?? "");
					break;
				}
				}
			}
		}
		postData.Dispose();
	}

	public IEnumerator SendDownload(string _url, WWWForm _wForm)
	{
		_wForm.AddField("token", Token);
		WWW postData = new WWW(_url, _wForm);
		yield return postData;
		if (postData.error != null)
		{
			hint.SetLocalText(LocalString.downloadfail2, postData.error);
			if (Debuger.EnableLog)
			{
				Debuger.Log(postData.error);
			}
		}
		else
		{
			if (Debuger.EnableLog)
			{
				Debuger.Log(postData.text);
			}
			JsonData jsonData = JsonMapper.ToObject(postData.text);
			if (!postData.text.Contains("filecontent"))
			{
				hint.SetLocalText(LocalString.servornodata);
			}
			if (jsonData.Keys.Contains("errcode"))
			{
				switch ((int)jsonData["errcode"])
				{
				case 0:
				{
					for (int i = 0; i < 8; i++)
					{
						string text = jsonData["filecontent" + i].ToString();
						if (text.Length <= 20)
						{
							continue;
						}
						string text2 = GameSaving.GetSavePath() + GameSaving.savefilename + i;
						if (File.Exists(text2))
						{
							File.Delete(text2);
						}
						if (File.Exists(text2 + ".json"))
						{
							File.Delete(text2 + ".json");
						}
						using FileStream fileStream = new FileStream(text2, FileMode.Create);
						if (fileStream != null)
						{
							byte[] array = Decompress(Convert.FromBase64String(text));
							fileStream.Write(array, 0, array.Length);
							fileStream.Flush();
							fileStream.Close();
						}
					}
					hint.SetLocalText(LocalString.downloadsuccess2);
					FileView fileView = FormManager.Instance.Find("FileView") as FileView;
					if (fileView != null)
					{
						fileView.Dirty(isRightNow: true);
					}
					break;
				}
				case 401:
					hint.SetLocalText(LocalString.loginlose);
					break;
				}
			}
		}
		postData.Dispose();
	}

	public IEnumerator SendUseActivationCode(string _url, string token, WWWForm _wForm, Action<JsonData> success)
	{
		_wForm.AddField("token", token);
		WWW postData = new WWW(_url, _wForm);
		yield return postData;
		if (postData.error != null)
		{
			HintUILayer.Instance.PopMsgBox(string.Format(LocalString.requestfail2, postData.error));
			if (Debuger.EnableLog)
			{
				Debuger.Log(postData.error);
			}
			yield break;
		}
		if (Debuger.EnableLog)
		{
			Debuger.Log(postData.text);
		}
		JsonData jsonData = JsonMapper.ToObject(postData.text);
		if (!jsonData.Keys.Contains("errcode"))
		{
			yield break;
		}
		switch ((int)jsonData["errcode"])
		{
		case 0:
			HintUILayer.Instance.PopMsgBox(LocalString.requestsuccess);
			success?.Invoke(jsonData);
			break;
		case 1:
			HintUILayer.Instance.PopMsgBox(LocalString.signerror);
			success?.Invoke(jsonData);
			break;
		case 2:
			HintUILayer.Instance.PopMsgBox(LocalString.activatecodeerror);
			success?.Invoke(jsonData);
			break;
		case 3:
			HintUILayer.Instance.PopMsgBox(LocalString.activatecodeused);
			success?.Invoke(jsonData);
			break;
		case 4:
			HintUILayer.Instance.PopMsgBox(LocalString.received);
			success?.Invoke(jsonData);
			break;
		case 5:
			HintUILayer.Instance.PopMsgBox(LocalString.sametypecodeused);
			success?.Invoke(jsonData);
			break;
		case 6:
			HintUILayer.Instance.PopMsgBox(LocalString.parammissing);
			success?.Invoke(jsonData);
			break;
		case 98:
			HintUILayer.Instance.PopMsgBox(LocalString.cantfounditembycode);
			success?.Invoke(jsonData);
			break;
		case 99:
			HintUILayer.Instance.PopMsgBox(LocalString.updatecodestatefail);
			success?.Invoke(jsonData);
			break;
		case 100:
			HintUILayer.Instance.PopMsgBox(string.Format("{0}", jsonData["errcode"]));
			success?.Invoke(jsonData);
			break;
		case 401:
			HintUILayer.Instance.PopMsgBox(LocalString.loginlose);
			ShowRegisloginPart();
			break;
		default:
		{
			string text = LocalString.readdatafail;
			if (jsonData.Keys.Contains("errinfo"))
			{
				text = text + "：" + jsonData["errinfo"];
			}
			HintUILayer.Instance.PopMsgBox(text);
			break;
		}
		}
		postData.Dispose();
	}

	public static IEnumerator SendDownloadNewDB(string _url, WWWForm _wForm, Action<JsonData> success)
	{
		WWW postData = new WWW(_url, _wForm);
		yield return postData;
		if (postData.error != null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("download db failed:" + postData.error);
			}
		}
		else
		{
			JsonData jsonData = JsonMapper.ToObject(postData.text);
			if (jsonData.Keys.Contains("errcode"))
			{
				switch ((int)jsonData["errcode"])
				{
				case 0:
					success?.Invoke(jsonData);
					break;
				case 401:
					HintUILayer.Instance.PopMsgBox(LocalString.loginlose);
					break;
				default:
				{
					string text = LocalString.requestfail;
					if (jsonData.Keys.Contains("errinfo"))
					{
						text = text + "：" + jsonData["errinfo"];
					}
					HintUILayer.Instance.PopMsgBox(text);
					break;
				}
				}
			}
		}
		postData.Dispose();
	}

	public static IEnumerator SendGetNewDBVersion(string _url, WWWForm _wForm, Action<JsonData> success)
	{
		WWW postData = new WWW(_url, _wForm);
		yield return postData;
		if (postData.error != null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("send quest db version failed:" + postData.error);
			}
		}
		else
		{
			JsonData jsonData = JsonMapper.ToObject(postData.text);
			if (jsonData.Keys.Contains("errcode"))
			{
				switch ((int)jsonData["errcode"])
				{
				case 0:
					success?.Invoke(jsonData);
					break;
				case 401:
					HintUILayer.Instance.PopMsgBox(LocalString.loginlose);
					break;
				default:
				{
					string text = LocalString.requestfail;
					if (jsonData.Keys.Contains("errinfo"))
					{
						text = text + "：" + jsonData["errinfo"];
					}
					HintUILayer.Instance.PopMsgBox(text);
					break;
				}
				}
			}
		}
		postData.Dispose();
	}

	public static IEnumerator SendBuyOrder(string _url, WWWForm _wForm, Action<JsonData> success)
	{
		_wForm.AddField("token", Token);
		WWW postData = new WWW(_url, _wForm);
		yield return postData;
		if (postData.error != null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("SendBuyOrder failed:" + postData.error);
			}
		}
		else
		{
			JsonData jsonData = JsonMapper.ToObject(postData.text);
			if (jsonData.Keys.Contains("errcode"))
			{
				switch ((int)jsonData["errcode"])
				{
				case 0:
					success?.Invoke(jsonData);
					break;
				case 401:
					HintUILayer.Instance.PopMsgBox(LocalString.loginlose);
					(MainUILayer.Instance.FindOrElsePushForm("UploadFile") as UploadFile).ShowRegisloginPart();
					break;
				default:
				{
					string text = LocalString.requestfail;
					if (jsonData.Keys.Contains("errinfo"))
					{
						text = text + "：" + jsonData["errinfo"];
					}
					HintUILayer.Instance.PopMsgBox(text);
					break;
				}
				}
			}
		}
		postData.Dispose();
	}

	public static IEnumerator SendUserInfo(string _url, WWWForm _wForm, Action<JsonData> success)
	{
		_wForm.AddField("token", Token);
		WWW postData = new WWW(_url, _wForm);
		yield return postData;
		if (postData.error != null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("SendUserInfo failed:" + postData.error);
			}
		}
		else
		{
			JsonData jsonData = JsonMapper.ToObject(postData.text);
			if (jsonData.Keys.Contains("errcode"))
			{
				switch ((int)jsonData["errcode"])
				{
				case 0:
					success?.Invoke(jsonData);
					break;
				case 401:
					HintUILayer.Instance.PopMsgBox(LocalString.loginlose);
					(MainUILayer.Instance.FindOrElsePushForm("UploadFile") as UploadFile).ShowRegisloginPart();
					break;
				default:
				{
					string text = LocalString.requestfail;
					if (jsonData.Keys.Contains("errinfo"))
					{
						text = text + "：" + jsonData["errinfo"];
					}
					HintUILayer.Instance.PopMsgBox(text);
					break;
				}
				}
			}
		}
		postData.Dispose();
	}

	public static IEnumerator SendUserDeviceInfo(string _url, WWWForm _wForm, Action<JsonData> success = null)
	{
		WWW postData = new WWW(_url, _wForm);
		yield return postData;
		if (postData.error != null && Debuger.EnableLog)
		{
			Debuger.LogError("SendUserDeviceInfo failed:" + postData.error);
		}
		postData.Dispose();
	}

	public static IEnumerator SendClientErrorInfo(string _url, WWWForm _wForm, Action<JsonData> success = null)
	{
		WWW postData = new WWW(_url, _wForm);
		yield return postData;
		if (postData.error != null && Debuger.EnableLog)
		{
			Debuger.LogError("SendClientErrorInfo failed:" + postData.error);
		}
		postData.Dispose();
	}

	public static void UploadPlayerLogFile(byte[] fileData)
	{
		AppGame.Instance.StartCoroutine(UploadPlayerLogFileIE(fileData));
	}

	public static IEnumerator UploadPlayerLogFileIE(byte[] fileData)
	{
		string uri = serverurl + "/uploadPlayerLogFile";
		WWWForm wWWForm = new WWWForm();
		wWWForm.AddBinaryData("Player.log", fileData, "Player.log", "application/octet-stream");
		using UnityWebRequest www = UnityWebRequest.Post(uri, wWWForm);
		yield return www.SendWebRequest();
		if (www.result == UnityWebRequest.Result.Success)
		{
			if (Debuger.EnableLog)
			{
				Debuger.Log("文件上传成功");
			}
		}
		else if (Debuger.EnableLog)
		{
			Debuger.Log("文件上传失败: " + www.error);
		}
	}

	public static void UploadUserDeviceInfo(string deviceId, string info)
	{
	}

	public static void SendClientErrorInfo(string errorinfostr)
	{
		bool flag = false;
		int num = 1;
		if (!m_SendedError.ContainsKey(errorinfostr))
		{
			m_SendedError.Add(errorinfostr, 1);
			flag = true;
			num = 1;
		}
		else
		{
			m_SendedError[errorinfostr]++;
			num = m_SendedError[errorinfostr];
			if (num % 50 == 0)
			{
				flag = true;
			}
		}
		if (flag)
		{
			string url = serverurl + "/uploadClientErrorInfo";
			WWWForm wWWForm = new WWWForm();
			wWWForm.AddField("errorInfo", "counter:" + num + " str:" + errorinfostr + " UserName:" + username + ",PhoneNumber:" + phonenumber + "; ");
			AppGame.Instance?.StartCoroutine(SendClientErrorInfo(url, wWWForm));
		}
		if (m_SendedError.Count > 10000)
		{
			m_SendedError.Clear();
		}
	}

	public static void GetUserInfo(Action callback)
	{
		string url = serverurl + "/userInfo";
		WWWForm wForm = new WWWForm();
		AppGame.Instance.StartCoroutine(SendUserInfo(url, wForm, delegate(JsonData jsonData)
		{
			if (jsonData.ContainsKey("userInfo") && jsonData["userInfo"].ContainsKey("buyedProdectIds"))
			{
				if (jsonData["userInfo"].ContainsKey("username") && FileView.Instance != null)
				{
					FileView.Instance.txt_Name.SetLocalText(jsonData["userInfo"]["username"].ToString());
				}
				buyedShangChengIds = JsonMapper.ToObject<List<int>>(jsonData["userInfo"]["buyedProdectIds"].ToJson());
				filecotentInfos.Clear();
				for (int i = 0; i < 8; i++)
				{
					string text = $"filecontent{i}Info";
					if (jsonData["userInfo"].ContainsKey(text))
					{
						filecotentInfos[text] = jsonData["userInfo"][text].ToString();
					}
				}
				if (jsonData["userInfo"].ContainsKey("usedActivationCodes"))
				{
					try
					{
						List<string> collection = JsonMapper.ToObject<List<string>>(jsonData["userInfo"]["usedActivationCodes"].ToJson());
						m_usedActivationCodes.Clear();
						m_usedActivationCodes.AddRange(collection);
					}
					catch (Exception message)
					{
						if (Debuger.EnableLog)
						{
							Debuger.LogError(message);
						}
					}
				}
				if (jsonData.ContainsKey("phonenumber"))
				{
					phonenumber = jsonData["phonenumber"].ToString();
				}
				callback?.Invoke();
			}
		}));
	}

	public static IEnumerator SendQueryOrderInfo(string _url, WWWForm _wForm, Action<JsonData> success)
	{
		_wForm.AddField("token", Token);
		WWW postData = new WWW(_url, _wForm);
		yield return postData;
		if (postData.error != null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("SendQueryOrderInfo failed:" + postData.error);
			}
		}
		else
		{
			JsonData jsonData = JsonMapper.ToObject(postData.text);
			if (jsonData.Keys.Contains("errcode"))
			{
				switch ((int)jsonData["errcode"])
				{
				case 0:
					success?.Invoke(jsonData);
					break;
				case 401:
					HintUILayer.Instance.PopMsgBox(LocalString.loginlose);
					(MainUILayer.Instance.FindOrElsePushForm("UploadFile") as UploadFile).ShowRegisloginPart();
					break;
				default:
				{
					string text = LocalString.requestfail;
					if (jsonData.Keys.Contains("errinfo"))
					{
						text = text + "：" + jsonData["errinfo"];
					}
					HintUILayer.Instance.PopMsgBox(text);
					break;
				}
				}
			}
		}
		postData.Dispose();
	}

	public static void QueryOrderInfo(Action callBack)
	{
		string url = serverurl + "/checkOrderInfo";
		WWWForm wForm = new WWWForm();
		AppGame.Instance.StartCoroutine(SendQueryOrderInfo(url, wForm, delegate
		{
			callBack?.Invoke();
		}));
	}

	public static void WSConnect()
	{
		socket = new WebSocket(serverWsUrl);
		socket.OnOpen += WsOnOpen;
		socket.OnClose += WsOnClose;
		socket.OnMessage += WsOnMessage;
		socket.OnError += WsOnError;
		socket.ConnectAsync();
	}

	public static void WsSendData(byte[] data)
	{
		socket.SendAsync(data);
	}

	public static void WsOnOpen(object sender, OpenEventArgs args)
	{
		m_WSConnected = true;
	}

	public static void WsOnClose(object sender, CloseEventArgs args)
	{
		m_WSConnected = false;
	}

	public static void WsOnMessage(object sender, MessageEventArgs args)
	{
	}

	public static void WsOnError(object sender, UnityWebSocket.ErrorEventArgs args)
	{
	}

	public static byte[] Compress(byte[] data)
	{
		using MemoryStream memoryStream = new MemoryStream();
		using (GZipStream gZipStream = new GZipStream(memoryStream, System.IO.Compression.CompressionLevel.Optimal, leaveOpen: true))
		{
			gZipStream.Write(data, 0, data.Length);
		}
		byte[] array = memoryStream.ToArray();
		Console.WriteLine($"Compressed {data.Length:N0} bytes to {array.Length:N0} bytes.");
		return array;
	}

	public static byte[] Decompress(byte[] data)
	{
		using MemoryStream stream = new MemoryStream(data);
		using GZipStream gZipStream = new GZipStream(stream, CompressionMode.Decompress);
		using MemoryStream memoryStream = new MemoryStream();
		gZipStream.CopyTo(memoryStream);
		byte[] array = memoryStream.ToArray();
		Console.WriteLine($"Decompressed {data.Length:N0} bytes to {array.Length:N0} bytes.");
		return array;
	}

	public bool IsRegularChar(char c)
	{
		if ((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9'))
		{
			return true;
		}
		if (c >= '一' && c <= '龥')
		{
			return true;
		}
		return false;
	}

	public bool IsRegularString(string str)
	{
		return true;
	}

	public void OnClickSendRegis()
	{
		if (regisName.text.Length <= 0)
		{
			HintUILayer.Instance.PopMsgBox(LocalString.usernamecantblank);
			return;
		}
		if (regisName.text.Length <= 5)
		{
			HintUILayer.Instance.PopMsgBox(LocalString.usernameless6l);
			return;
		}
		if (regisps1.text.Length <= 0)
		{
			HintUILayer.Instance.PopMsgBox(LocalString.pwcantblank);
			return;
		}
		if (regisps1.text.Length <= 5)
		{
			HintUILayer.Instance.PopMsgBox(LocalString.pwless6l);
			return;
		}
		if (regisps2.text.Length <= 0)
		{
			HintUILayer.Instance.PopMsgBox(LocalString.pwcantblank);
			return;
		}
		if (!IsRegularString(regisName.text))
		{
			HintUILayer.Instance.PopMsgBox(LocalString.usernameillegel);
			return;
		}
		if (!KeywordFilter.CanPass(regisName.text))
		{
			HintUILayer.Instance.PopMsgBox(LocalString.usernameillegel2);
			return;
		}
		if (!IsRegularString(regisps1.text))
		{
			HintUILayer.Instance.PopMsgBox(LocalString.pwillegel);
			return;
		}
		if (!IsRegularString(regisps2.text))
		{
			HintUILayer.Instance.PopMsgBox(LocalString.pwillegel);
			return;
		}
		if (!long.TryParse(regisPhoneNumber.text, out var _) || regisPhoneNumber.text.Length != 11)
		{
			HintUILayer.Instance.PopMsgBox(LocalString.luckynumerror);
			return;
		}
		if (regisps1.text != regisps2.text)
		{
			HintUILayer.Instance.PopMsgBox(LocalString.twopwsdiff);
			return;
		}
		string url = serverurl + "/newregis";
		WWWForm wWWForm = new WWWForm();
		wWWForm.AddField("username", regisName.text);
		wWWForm.AddField("password1", regisps1.text);
		wWWForm.AddField("password2", regisps2.text);
		string userID = GetUserID();
		userID = GetUserID();
		wWWForm.AddField("pid", userID);
		wWWForm.AddField("phonenumber", regisPhoneNumber.text);
		StartCoroutine(SendRegis(url, wWWForm, delegate
		{
			loginName.text = regisName.text;
			loginPassword.text = regisps1.text;
			OnClickSendLogin();
		}));
	}

	public string GetUserID()
	{
		string empty = string.Empty;
		if (AppGame.Instance.m_IsSteamTest && SteamManager.Initialized)
		{
			return "2_" + SteamUser.GetSteamID().m_SteamID;
		}
		if (AppGame.Instance.m_IsWegame && RailManager.Initialized)
		{
			return "1_" + rail_api.RailFactory().RailPlayer().GetRailID()
				.id_;
		}
		if (AppGame.Instance.m_IsTapTap)
		{
			empty = JHTapSDK.Instance.GetUserID();
			if (empty.Equals(string.Empty))
			{
				return "-1";
			}
			return "3_" + empty;
		}
		if (AppGame.Instance.m_IsLenovoLegionZoneGame)
		{
			empty = NetworkInterface.GetAllNetworkInterfaces().FirstOrDefault((NetworkInterface nic) => nic.OperationalStatus == OperationalStatus.Up && nic.NetworkInterfaceType != NetworkInterfaceType.Loopback)?.GetPhysicalAddress().ToString();
			if (string.IsNullOrEmpty(empty))
			{
				return "-1";
			}
			return "4_" + empty;
		}
		if (AppGame.Instance.m_IsHey)
		{
			empty = NetworkInterface.GetAllNetworkInterfaces().FirstOrDefault((NetworkInterface nic) => nic.OperationalStatus == OperationalStatus.Up && nic.NetworkInterfaceType != NetworkInterfaceType.Loopback)?.GetPhysicalAddress().ToString();
			if (string.IsNullOrEmpty(empty))
			{
				return "-1";
			}
			return "5_" + empty;
		}
		if (empty.Equals(string.Empty))
		{
			return "-1";
		}
		return empty;
	}

	public void OnClickSendLogin()
	{
		if (loginName.text.Length <= 0)
		{
			HintUILayer.Instance.PopMsgBox(LocalString.usernamecantblank);
			return;
		}
		if (loginPassword.text.Length <= 0)
		{
			HintUILayer.Instance.PopMsgBox(LocalString.pwcantblank);
			return;
		}
		if (!IsRegularString(loginName.text))
		{
			HintUILayer.Instance.PopMsgBox(LocalString.usernameillegel);
			return;
		}
		if (!IsRegularString(loginPassword.text))
		{
			HintUILayer.Instance.PopMsgBox(LocalString.pwillegel);
			return;
		}
		string url = serverurl + "/login";
		WWWForm wWWForm = new WWWForm();
		wWWForm.AddField("username", loginName.text);
		wWWForm.AddField("password", loginPassword.text);
		StartCoroutine(SendLogin(url, wWWForm));
	}

	public void OnClickSendLogFile()
	{
		string[] array = new string[8];
		for (int i = 0; i < 8; i++)
		{
			array[i] = "";
		}
		for (int j = 0; j < 1; j++)
		{
			string path = GameSaving.GetSavePath() + GameSaving.logfilename;
			if (File.Exists(path))
			{
				FileStream fileStream = new FileStream(path, FileMode.Open);
				if (fileStream != null)
				{
					byte[] array2 = new byte[(int)fileStream.Length];
					fileStream.Read(array2, 0, array2.Length);
					byte[] inArray = Compress(array2);
					array[j] = Convert.ToBase64String(inArray);
					fileStream.Close();
				}
			}
		}
		string url = serverurl + "/upload";
		WWWForm wWWForm = new WWWForm();
		wWWForm.AddField("username", "debuglogfile");
		for (int k = 0; k < 8; k++)
		{
			wWWForm.AddField("filecontent" + k, array[k]);
		}
		StartCoroutine(SendUpload(url, wWWForm));
	}

	public void Gettok()
	{
		hint.SetLocalText(LocalString.uploading);
		string url = serverurl + "/gettok";
		WWWForm wForm = new WWWForm();
		StartCoroutine(SendGetTok(url, wForm));
	}

	public IEnumerator SendGetTok(string _url, WWWForm _wForm)
	{
		WWW postData = new WWW(_url, _wForm);
		yield return postData;
		if (postData.error != null)
		{
			hint.SetLocalText(LocalString.uploadfail2, postData.error);
			if (Debuger.EnableLog)
			{
				Debuger.Log(postData.error);
			}
		}
		else
		{
			JsonData jsonData = JsonMapper.ToObject(postData.text);
			if (jsonData.Keys.Contains("tok"))
			{
				string tok = Tools.compileStr(jsonData["tok"].ToString());
				yield return SubmitUpload(tok);
			}
			else
			{
				hint.SetLocalText(LocalString.uploadfail);
			}
		}
		postData.Dispose();
	}

	public IEnumerator SubmitUpload(string tok)
	{
		if (username == "")
		{
			HintUILayer.Instance.PopMsgBox(LocalString.xianlogin);
			yield break;
		}
		hint.SetLocalText(LocalString.filecompressing);
		List<Task> tasks = new List<Task>();
		string[] filestr = new string[8];
		for (int i = 0; i < 8; i++)
		{
			filestr[i] = "";
			string path = GameSaving.GetSavePath() + GameSaving.savefilename + i;
			if (!File.Exists(path))
			{
				continue;
			}
			int index = i;
			Task item = Task.Run(delegate
			{
				if (File.Exists(path + ".json"))
				{
					byte[] array = File.ReadAllBytes(path);
					byte[] array2 = File.ReadAllBytes(path + ".json");
					byte[] array3 = new byte[array.Length + array2.Length];
					Buffer.BlockCopy(array, 0, array3, 0, array.Length);
					Buffer.BlockCopy(array2, 0, array3, array.Length, array2.Length);
					byte[] inArray = Compress(array3);
					lock (filestr)
					{
						filestr[index] = Convert.ToBase64String(inArray);
						return;
					}
				}
				byte[] inArray2 = Compress(File.ReadAllBytes(path));
				lock (filestr)
				{
					filestr[index] = Convert.ToBase64String(inArray2);
				}
			});
			tasks.Add(item);
		}
		foreach (Task item2 in tasks)
		{
			if (item2.Status != TaskStatus.RanToCompletion)
			{
				yield return new WaitForEndOfFrame();
			}
		}
		Task.WaitAll(tasks.ToArray());
		string url = serverurl + "/upload";
		WWWForm wWWForm = new WWWForm();
		wWWForm.AddField("username", username);
		wWWForm.AddField("password", GameSaving.Instance.m_bPassword);
		wWWForm.AddField("tok", tok);
		for (int num = 0; num < 8; num++)
		{
			wWWForm.AddField("filecontent" + num, filestr[num]);
		}
		StartCoroutine(SendUpload(url, wWWForm));
	}

	public void OnClickUpload()
	{
		tipsUp.gameObject.SetActive(value: true);
	}

	public void OnClickDownload()
	{
		tipsDown.gameObject.SetActive(value: true);
	}

	public void CloseTip()
	{
		tipsUp.gameObject.SetActive(value: false);
		tipsDown.gameObject.SetActive(value: false);
	}

	public void OnSureTipUp()
	{
		CloseTip();
		Gettok();
	}

	public void OnSureTipDown()
	{
		CloseTip();
		hint.SetLocalText(LocalString.downloading);
		string url = serverurl + "/download";
		WWWForm wWWForm = new WWWForm();
		wWWForm.AddField("username", username);
		StartCoroutine(SendDownload(url, wWWForm));
	}

	public void OnUseActivateCodeBtnClick(string activeCode, Action action)
	{
		if (string.IsNullOrEmpty(Token))
		{
			HintUILayer.Instance.PopMsgBox(LocalString.xianlogin);
		}
		else if (string.IsNullOrEmpty(activeCode))
		{
			HintUILayer.Instance.PopMsgBox(LocalString.inputactivatecode);
		}
		else
		{
			if (PlayerController.Instance == null)
			{
				return;
			}
			WWWForm wWWForm = new WWWForm();
			wWWForm.AddField("activecode", activeCode);
			if (activeCode.Length == 10)
			{
				long num = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
				string text = "";
				if (string.IsNullOrEmpty(text))
				{
					text = Token;
				}
				wWWForm.AddField("uid", text);
				wWWForm.AddField("time", $"{num}");
				string token = Encrypt(activeCode + text + "digua" + num).Substring(8, 16);
				AppGame.Instance.StartCoroutine(SendUseActivationCode(urlNew, token, wWWForm, delegate(JsonData resJson)
				{
					HandleItems(resJson, action);
				}));
			}
			else
			{
				string url = serverurl + "/activecode/use";
				AppGame.Instance.StartCoroutine(SendUseActivationCode(url, Token, wWWForm, delegate(JsonData resJson)
				{
					HandleItems(resJson, action);
				}));
			}
		}
	}

	public static string Encrypt(string input)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(input);
		using MD5 mD = MD5.Create();
		return BitConverter.ToString(mD.ComputeHash(bytes)).Replace("-", "").ToLowerInvariant();
	}

	private void HandleItems(JsonData resJson, Action action)
	{
		if (resJson.ContainsKey("itemIds"))
		{
			string text = resJson["itemIds"].ToString();
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			bool flag = false;
			string[] array = text.Split("&");
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split("|");
				if (array2.Length >= 2 && int.TryParse(array2[0], out var result) && int.TryParse(array2[1], out var result2))
				{
					dictionary[result] = result2;
					if (!GameSaving.Instance.itemListByKey.Contains(result))
					{
						GameSaving.Instance.itemListByKey.Add(result);
						flag = true;
					}
					if (!WorldManager.Instance.m_PlayerEntity.m_KeyItemList.Contains(result))
					{
						WorldManager.Instance.m_PlayerEntity.m_KeyItemList.Add(result);
					}
				}
			}
			if (flag)
			{
				GameSaving.Instance.SaveLocalFile();
			}
			if (!m_ActivationCodeGetItems.Contains(text))
			{
				m_ActivationCodeGetItems.Add(text);
			}
			try
			{
				foreach (string activationCodeGetItem in m_ActivationCodeGetItems)
				{
					array = activationCodeGetItem.Split("&");
					for (int i = 0; i < array.Length; i++)
					{
						string[] array3 = array[i].Split("|");
						if (array3.Length >= 2 && int.TryParse(array3[0], out var result3) && int.TryParse(array3[1], out var result4) && ItemPrototype.GetItemPrototype(result3) != null)
						{
							if (!m_ActivatedItemIds.ContainsKey(result3))
							{
								m_ActivatedItemIds[result3] = 0;
							}
							m_ActivatedItemIds[result3] += result4;
						}
					}
				}
				if (WorldManager.Instance.m_PlayerEntity != null)
				{
					WorldManager.Instance.m_PlayerEntity.m_itemStorage?.GetActiveItem();
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		}
		GetUserInfo(delegate
		{
			action?.Invoke();
		});
	}

	public void OnChangezhanghaoBtnClick()
	{
		ShowRegisloginPart();
		m_NotClose = true;
		m_Action = delegate
		{
			GetUserInfo(delegate
			{
				ShowActivationCodePanel();
			});
		};
	}

	public void OnBangZhuBtnClick()
	{
		if (activeationBangZhuPanel.gameObject.activeSelf)
		{
			activeationBangZhuPanel.gameObject.SetActivate(active: false);
		}
		else
		{
			activeationBangZhuPanel.gameObject.SetActivate(active: true);
		}
	}

	public static Dictionary<long, int> GetDlcItems()
	{
		Dictionary<long, int> dictionary = new Dictionary<long, int>();
		foreach (KeyValuePair<long, int> activatedItemId in m_ActivatedItemIds)
		{
			if (!dictionary.ContainsKey(activatedItemId.Key))
			{
				dictionary[activatedItemId.Key] = 0;
			}
			dictionary[activatedItemId.Key] += activatedItemId.Value;
		}
		foreach (KeyValuePair<long, int> item in m_ActivatedItemIdsFromDlc)
		{
			if (!dictionary.ContainsKey(item.Key))
			{
				dictionary[item.Key] = 0;
			}
			dictionary[item.Key] += item.Value;
		}
		return dictionary;
	}

	public override bool ProcessEscKey()
	{
		if (panel_UserAccount.gameObject.activeInHierarchy)
		{
			if (panel_UserAccount.IsDeleteConfirm)
			{
				return false;
			}
			panel_UserAccount.ClosePanel();
			return false;
		}
		if (regisPart.gameObject.activeInHierarchy)
		{
			ShowRegisloginPart();
			return false;
		}
		return base.ProcessEscKey();
	}
}
