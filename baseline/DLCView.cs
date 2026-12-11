using System.Collections;
using System.Collections.Generic;
using LitJson;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class DLCView : Form
{
	public List<Toggle> toggles;

	public List<GameObject> panels;

	public DLCitem selectitem;

	public UIItemGrid jvqingrid;

	public Button restore;

	public Button buy;

	public GameObject AndroidBuyPanel;

	private static DLCView instance;

	private bool isbuying;

	public GameObject closeButton;

	private GameObject hintObj;

	private float m_fBuyingTime;

	private int m_nSendTime;

	protected override void OnOpen()
	{
		instance = this;
		closeButton = base.transform.Find("Close").gameObject;
		List<UIItemData> list = new List<UIItemData>();
		foreach (KeyValuePair<int, DLCPrototype> mTemplate in DLCPrototype.mTemplateList)
		{
			list.Add(mTemplate.Value);
		}
		jvqingrid.AutoSelect = true;
		jvqingrid.DataProvider = list;
		base.OnOpen();
	}

	public void CloseAndoridBuyPanel()
	{
		AndroidBuyPanel.SetActive(value: false);
	}

	public void ShowAndoridBuyPanel()
	{
		AndroidBuyPanel.SetActive(value: true);
	}

	public static void Refresh()
	{
		if (instance != null)
		{
			instance.OnOpen();
		}
	}

	public void HideHint()
	{
		hintObj.SetActive(value: false);
		closeButton.SetActive(value: true);
	}

	public void Buy()
	{
		if (selectitem.data.id == 0 || (selectitem.data.id & (UploadFile.buyflag >> 16)) != 0)
		{
			massageitemslot.ShowTips("购买已完成", base.transform);
		}
	}

	public void WXPay()
	{
		CloseAndoridBuyPanel();
	}

	public void AliPay()
	{
		CloseAndoridBuyPanel();
	}

	public void OnClickClose()
	{
		base.SafeClose();
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_DLCView;
	}

	public void Restore()
	{
	}

	protected override void Update()
	{
		if (isbuying)
		{
			StartCoroutine(GetBuyflagResult(1));
		}
		if (m_fBuyingTime > 0f)
		{
			m_fBuyingTime -= Time.deltaTime;
			if (m_fBuyingTime <= 0f)
			{
				HideHint();
				m_fBuyingTime = 0f;
			}
		}
	}

	public void ConfirmServer()
	{
		HintUILayer.Instance.PopMsgBox("支付宝回调");
		if (UploadFile.username != null && GameSaving.Instance.m_bUsername == UploadFile.username)
		{
			m_nSendTime = 0;
			StartCoroutine(GetBuyflagResult(10));
		}
	}

	public void LoginBuyInfo()
	{
		if (UploadFile.username != null && GameSaving.Instance.m_bUsername == UploadFile.username)
		{
			m_nSendTime = 0;
			StartCoroutine(GetBuyflagResult(1));
		}
	}

	public IEnumerator GetBuyflagResult(int count)
	{
		while (m_nSendTime < count)
		{
			string url = UploadFile.serverurl + "/login";
			WWWForm wWWForm = new WWWForm();
			wWWForm.AddField("username", GameSaving.Instance.m_bUsername);
			wWWForm.AddField("password", GameSaving.Instance.m_bPassword);
			WWW postData = new WWW(url, wWWForm);
			yield return postData;
			if (postData.error == null)
			{
				JsonData jsonData = JsonMapper.ToObject(postData.text);
				if (jsonData.Keys.Contains("errcode") && (int)jsonData["errcode"] == 0 && jsonData.Keys.Contains("buyflag"))
				{
					UploadFile.buyflag = (int)jsonData["buyflag"] << 16;
					if ((int)jsonData["buyflag"] > 0)
					{
						(MainUILayer.Instance.PushForm("MessageBox1") as MessageBox1).Show("购买成功");
						Refresh();
						isbuying = false;
					}
					break;
				}
			}
			yield return new WaitForSecondsRealtime(5f);
			postData.Dispose();
			m_nSendTime++;
		}
	}

	public void EnterGame()
	{
		Form.SafeClose(FormType.FORM_TYPE_DLCView);
		Form.SafeClose(FormType.FORM_TYPE_LOGIN);
		GameSaving.Instance.m_DLC_version = selectitem.data.id;
		MainUILayer.Instance.PushForm("InitialCharacterView");
	}
}
