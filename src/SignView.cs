using System;
using System.Collections;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using LitJson;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class SignView : Form
{
	public InputField signName;

	public InputField signId;

	public GameObject m_NameObject;

	public GameObject m_IdObject;

	public GameObject m_checkPanel;

	public GameObject m_weitongguoPanel;

	public GameObject m_tongguoPanel;

	public Button m_BtnSure;

	public Sprite m_BtnHilightSP;

	public Sprite m_BtnSP;

	private string realname;

	private string realid;

	private float clickTime;

	protected override void Awake()
	{
		base.Awake();
		m_BtnSure.onClick.AddListener(OnClickBtnSure);
		MyBtnEvent myBtnEvent = m_BtnSure.GetOrAddComponent<MyBtnEvent>();
		MyBtnEvent myBtnEvent2 = myBtnEvent;
		myBtnEvent2.onMouseIn = (Action)Delegate.Combine(myBtnEvent2.onMouseIn, (Action)delegate
		{
			Text componentInChildren = myBtnEvent.transform.GetComponentInChildren<Text>();
			if ((bool)componentInChildren)
			{
				componentInChildren.color = Color.black;
			}
			m_BtnSure.image.sprite = m_BtnHilightSP;
		});
		MyBtnEvent myBtnEvent3 = myBtnEvent;
		myBtnEvent3.onMouseOut = (Action)Delegate.Combine(myBtnEvent3.onMouseOut, (Action)delegate
		{
			Text componentInChildren = myBtnEvent.transform.GetComponentInChildren<Text>();
			if ((bool)componentInChildren)
			{
				componentInChildren.color = Color.white;
			}
			m_BtnSure.image.sprite = m_BtnSP;
		});
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		if (GameSaving.Instance.m_bShiMing)
		{
			m_checkPanel.SetActivate(active: false);
			m_weitongguoPanel.SetActivate(active: false);
			m_tongguoPanel.SetActivate(active: true);
		}
		else
		{
			m_checkPanel.SetActivate(active: true);
			m_weitongguoPanel.SetActivate(active: false);
			m_tongguoPanel.SetActivate(active: false);
		}
	}

	public void OnClickClose()
	{
		if (!Form.SafeClose(FormType.FORM_TYPE_SIGN))
		{
			Close();
		}
	}

	public void OnClickBtnSure2()
	{
		m_checkPanel.SetActivate(active: true);
		m_weitongguoPanel.SetActivate(active: false);
		m_tongguoPanel.SetActivate(active: false);
		m_BtnSure.onClick.RemoveListener(OnClickBtnSure2);
		m_BtnSure.onClick.AddListener(OnClickBtnSure);
	}

	public void OnClickBtnSure()
	{
		if (Time.time - clickTime <= 0.2f)
		{
			return;
		}
		clickTime = Time.time;
		realname = signName.text.Trim();
		if (realname.Length <= 0)
		{
			HintUILayer.Instance.PopMsgBox(LocalString.namecantblank);
			return;
		}
		realid = signId.text.Trim();
		if (realid.Length <= 0)
		{
			HintUILayer.Instance.PopMsgBox(LocalString.idcardcantblank);
		}
		else
		{
			Gettok();
		}
	}

	public static bool CheckValidationResult(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors errors)
	{
		return true;
	}

	public void Gettok()
	{
		string url = UploadFile.serverurl + "/gettok";
		WWWForm wForm = new WWWForm();
		StartCoroutine(SendGetTok(url, wForm));
	}

	public IEnumerator SendGetTok(string _url, WWWForm _wForm)
	{
		WWW postData = new WWW(_url, _wForm);
		yield return postData;
		if (postData.error != null)
		{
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
				Submit1(tok);
			}
		}
		postData.Dispose();
	}

	public void Submit1(string tok)
	{
		string url = UploadFile.serverurl + "/verifyidname";
		WWWForm wWWForm = new WWWForm();
		wWWForm.AddField("uuuid", realid);
		wWWForm.AddField("uuuname", realname);
		wWWForm.AddField("tok", tok);
		wWWForm.AddField("device", SystemInfo.deviceUniqueIdentifier);
		StartCoroutine(SendVerifyidname(url, wWWForm));
	}

	public IEnumerator SendVerifyidname(string _url, WWWForm _wForm)
	{
		WWW postData = new WWW(_url, _wForm);
		yield return postData;
		if (postData.error != null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.Log(postData.error);
			}
		}
		else
		{
			string text = postData.text;
			JsonData jsonData = JsonMapper.ToObject(text);
			if (Debuger.EnableLog)
			{
				Debuger.Log(text);
			}
			CheckResult(jsonData);
		}
		postData.Dispose();
	}

	public void CheckResult(JsonData jsonData)
	{
		if (jsonData.Keys.Contains("errcode"))
		{
			switch ((int)jsonData["errcode"])
			{
			case 1:
				HintUILayer.Instance.PopMsgBox("error verifyidname has null info");
				break;
			case 2:
				HintUILayer.Instance.PopMsgBox("error tok info has error");
				break;
			case 3:
				HintUILayer.Instance.PopMsgBox(LocalString.yanzhengtimesmore);
				break;
			}
		}
		if (jsonData.Keys.Contains("status"))
		{
			string text = jsonData["status"].ToString();
			if (text.Equals("OK"))
			{
				if (!jsonData.Keys.Contains("result") || !jsonData["result"].IsInt)
				{
					return;
				}
				switch ((int)jsonData["result"])
				{
				case 1:
				{
					if (realid.Length < 10)
					{
						HintUILayer.Instance.PopMsgBox(LocalString.illegeidcard);
						break;
					}
					string text2 = realid.Substring(6, 8);
					if (int.TryParse(text2, out var result))
					{
						if (result < 20051103)
						{
							m_checkPanel.SetActivate(active: false);
							m_weitongguoPanel.SetActivate(active: false);
							m_tongguoPanel.SetActivate(active: true);
							GameSaving.Instance.m_bShiMing = true;
							GameSaving.Instance.m_BirthDay = text2;
							GameSaving.Instance.SaveLocalFile();
							HintUILayer.Instance.PopMsgBox(LocalString.shimingsuccess);
							m_BtnSure.onClick.RemoveListener(OnClickBtnSure);
							m_BtnSure.onClick.AddListener(OnClickClose);
						}
						else
						{
							m_checkPanel.SetActivate(active: false);
							m_weitongguoPanel.SetActivate(active: true);
							m_tongguoPanel.SetActivate(active: false);
							HintUILayer.Instance.PopMsgBox(LocalString.notto18s);
							m_BtnSure.onClick.RemoveListener(OnClickBtnSure);
							m_BtnSure.onClick.AddListener(OnClickBtnSure2);
						}
					}
					else
					{
						HintUILayer.Instance.PopMsgBox(LocalString.illegelbirthday);
					}
					break;
				}
				case 2:
					HintUILayer.Instance.PopMsgBox(LocalString.idunequalname);
					break;
				case 3:
					HintUILayer.Instance.PopMsgBox(LocalString.iderror);
					break;
				}
			}
			else if (text.Equals("INVALID_ARGUMENT") && jsonData.Keys.Contains("reason"))
			{
				string text3 = jsonData["reason"].ToString();
				if (text3.Equals("Invalid id_number"))
				{
					HintUILayer.Instance.PopMsgBox(LocalString.iderror);
				}
				else if (text3.Equals("Input parameter error"))
				{
					HintUILayer.Instance.PopMsgBox(LocalString.nameerror);
				}
			}
			else
			{
				string text4 = text + ":";
				if (jsonData.Keys.Contains("reason"))
				{
					text4 += jsonData["reason"].ToString();
				}
				HintUILayer.Instance.PopMsgBox(text4);
			}
		}
		else
		{
			HintUILayer.Instance.PopMsgBox(LocalString.illegelcode);
		}
	}

	public void SetUnabelToPlay(string hint)
	{
		m_checkPanel.SetActivate(active: true);
		m_weitongguoPanel.SetActivate(active: false);
		m_tongguoPanel.SetActivate(active: false);
	}

	public void OnClickEnterGame()
	{
		if (!Form.SafeClose(FormType.FORM_TYPE_SIGN))
		{
			Close();
		}
	}

	public void OnClickExitGame()
	{
		AppGame.Instance.RequestExitGame();
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_SIGN;
	}
}
