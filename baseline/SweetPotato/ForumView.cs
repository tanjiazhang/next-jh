using System;
using System.Collections;
using System.Collections.Generic;
using LitJson;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class ForumView : Form
{
	public ToggleEx togZonghe;

	public ToggleEx togWuxue;

	public ToggleEx togJuqing;

	public ToggleEx togBagua;

	public GameObject gbTieziList;

	public UIItemGrid gridTiezi;

	public GameObject gbTieziDetail;

	public UIItemGrid gridReply;

	public Text detailCol1;

	public Text detailCol2;

	public Text detailZanNum;

	public Text detailCaiNum;

	public Text detailDesc;

	public Text replydesc;

	public Text replyreply;

	public Text fatiecol1;

	public Text fatiecol2;

	public Text fatiedesc;

	public GameObject gbFatie;

	public GameObject gbHuifu;

	private int m_tag;

	private TieziItemSlot m_SelectedSlot;

	protected override void Awake()
	{
		base.Awake();
		gbTieziList.SetActive(value: false);
		gbTieziDetail.SetActive(value: false);
		gbFatie.SetActive(value: false);
		gbHuifu.SetActive(value: false);
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		gbTieziList.SetActive(value: true);
		gridTiezi._OnSelect = null;
		UIItemGrid uIItemGrid = gridTiezi;
		uIItemGrid._OnSelect = (UIItemGrid.OnSelect)Delegate.Combine(uIItemGrid._OnSelect, new UIItemGrid.OnSelect(OnTieziSlotSelect));
		gbTieziDetail.gameObject.SetActive(value: false);
		togZonghe.group.SetAllToggleExsOff();
		togZonghe.isOn = true;
		CheckLogin();
	}

	public bool CheckLogin()
	{
		if (UploadFile.username == "")
		{
			UploadFile.m_bInForum = true;
			MainUILayer.Instance.PushForm("UploadFile");
			return false;
		}
		return true;
	}

	public void OnClickZonghe()
	{
		if (togZonghe.isOn)
		{
			m_tag = 0;
			QueryTalk();
		}
	}

	public void OnClickWuxue()
	{
		if (togWuxue.isOn)
		{
			m_tag = 1;
			QueryTalk();
		}
	}

	public void OnClickJuqing()
	{
		if (togJuqing.isOn)
		{
			m_tag = 2;
			QueryTalk();
		}
	}

	public void OnClickBagua()
	{
		if (togBagua.isOn)
		{
			m_tag = 3;
			QueryTalk();
		}
	}

	public void OnClickClose()
	{
		UIItemGrid uIItemGrid = gridTiezi;
		uIItemGrid._OnSelect = (UIItemGrid.OnSelect)Delegate.Remove(uIItemGrid._OnSelect, new UIItemGrid.OnSelect(OnTieziSlotSelect));
		gridTiezi._OnSelect = null;
		Form.SafeClose(FormType.FORM_TYPE_FORUM);
	}

	public void OnClickToFatie()
	{
		if (CheckLogin())
		{
			gbFatie.SetActive(value: true);
			fatiecol1.text = UploadFile.username;
			fatiecol2.text = "";
		}
	}

	public void OnClickToReply()
	{
		if (CheckLogin())
		{
			gbHuifu.SetActive(value: true);
			replydesc.text = m_SelectedSlot.itemData.col2Text;
			replyreply.text = "";
		}
	}

	public void OnClickConfirmFatie()
	{
		if (fatiecol2.text.Length < 2)
		{
			HintUILayer.Instance.PopMsgBox(LocalString.xiantitle);
		}
		else if (fatiedesc.text.Length < 2)
		{
			HintUILayer.Instance.PopMsgBox(LocalString.xiancontent);
		}
		else
		{
			AddTalk();
		}
	}

	public void OnClickConfirmReply()
	{
		if (replyreply.text.Length < 2)
		{
			HintUILayer.Instance.PopMsgBox(LocalString.xianreplycontent);
		}
		else
		{
			AddReply();
		}
	}

	public void OnCloseFatie()
	{
		gbFatie.SetActive(value: false);
	}

	public void OnCloseReply()
	{
		gbHuifu.SetActive(value: false);
	}

	public void OnCloseTieziDetail()
	{
		ShowTieziDetail(mbShow: false);
	}

	protected override bool OnMPEventHandler(MPEventArgs args)
	{
		if (base.OnMPEventHandler(args))
		{
			_ = args.Type;
			return true;
		}
		return false;
	}

	private void OnTieziSlotSelect(UIItemSlot selected)
	{
		if (!(selected == null))
		{
			TieziItemSlot tieziItemSlot = selected as TieziItemSlot;
			if (!(tieziItemSlot == null) && selected.GetItemData<TieziItemData>() != null)
			{
				m_SelectedSlot = tieziItemSlot;
				ShowTieziDetail(mbShow: true, tieziItemSlot);
			}
		}
	}

	private void ShowTieziDetail(bool mbShow, TieziItemSlot slot = null)
	{
		gbTieziList.SetActive(!mbShow);
		gbTieziDetail.SetActive(mbShow);
		if (mbShow && !(slot == null) && slot.itemData != null)
		{
			detailCol1.text = slot.itemData.col1Text;
			detailCol2.text = slot.itemData.col2Text;
			detailZanNum.text = slot.itemData.zanNum.ToString();
			detailCaiNum.text = slot.itemData.caiNum.ToString();
			detailDesc.text = slot.itemData.detailDesc;
			QueryReply();
		}
	}

	public void RefreshList()
	{
		gridTiezi.RefreshSlots(gridTiezi.DataProvider.Count);
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_FORUM;
	}

	public void AddReply()
	{
		if (!KeywordFilter.CanPass(replyreply.text))
		{
			HintUILayer.Instance.PopMsgBox(LocalString.illegelcontent);
			return;
		}
		string url = UploadFile.serverurl + "/addreply";
		WWWForm wWWForm = new WWWForm();
		wWWForm.AddField("username", UploadFile.username);
		wWWForm.AddField("replyid", m_SelectedSlot.itemData.id);
		wWWForm.AddField("content", replyreply.text);
		StartCoroutine(SendAddReply(url, wWWForm));
	}

	public IEnumerator SendAddReply(string _url, WWWForm _wForm)
	{
		WWW postData = new WWW(_url, _wForm);
		yield return postData;
		if (postData.error != null)
		{
			HintUILayer.Instance.PopMsgBox(LocalString.replyfail + postData.error);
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
				int num = (int)jsonData["errcode"];
				switch (num)
				{
				case 0:
					HintUILayer.Instance.PopMsgBox(LocalString.replysuccess);
					OnCloseReply();
					QueryReply();
					break;
				case 11:
					HintUILayer.Instance.PopMsgBox(LocalString.replyoften);
					break;
				default:
					HintUILayer.Instance.PopMsgBox(LocalString.replyfailcode + num);
					break;
				}
			}
		}
		postData.Dispose();
	}

	public void AddTalk()
	{
		if (!KeywordFilter.CanPass(fatiecol2.text))
		{
			HintUILayer.Instance.PopMsgBox(LocalString.illegelcontent);
			return;
		}
		if (!KeywordFilter.CanPass(fatiedesc.text))
		{
			HintUILayer.Instance.PopMsgBox(LocalString.illegelcontent);
			return;
		}
		string url = UploadFile.serverurl + "/addtalk";
		WWWForm wWWForm = new WWWForm();
		wWWForm.AddField("username", UploadFile.username);
		wWWForm.AddField("title", fatiecol2.text);
		wWWForm.AddField("tag", m_tag);
		wWWForm.AddField("content", fatiedesc.text);
		StartCoroutine(SendAddTalk(url, wWWForm));
	}

	public IEnumerator SendAddTalk(string _url, WWWForm _wForm)
	{
		WWW postData = new WWW(_url, _wForm);
		yield return postData;
		if (postData.error != null)
		{
			HintUILayer.Instance.PopMsgBox(LocalString.replyfail + postData.error);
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
				int num = (int)jsonData["errcode"];
				switch (num)
				{
				case 0:
					HintUILayer.Instance.PopMsgBox(LocalString.replysuccess);
					QueryTalk();
					OnCloseFatie();
					break;
				case 11:
					HintUILayer.Instance.PopMsgBox(LocalString.replyoften2);
					break;
				default:
					HintUILayer.Instance.PopMsgBox(LocalString.replyfailcode2 + num);
					break;
				}
			}
		}
		postData.Dispose();
	}

	public void QueryTalk()
	{
		gbTieziList.SetActive(value: false);
		gbTieziDetail.SetActive(value: false);
		string url = UploadFile.serverurl + "/querytalk";
		WWWForm wWWForm = new WWWForm();
		if (m_tag != 0)
		{
			wWWForm.AddField("tag", m_tag);
		}
		StartCoroutine(SendQueryTalk(url, wWWForm));
	}

	public IEnumerator SendQueryTalk(string _url, WWWForm _wForm)
	{
		WWW postData = new WWW(_url, _wForm);
		yield return postData;
		if (postData.error != null)
		{
			HintUILayer.Instance.PopMsgBox(LocalString.checkfail + postData.error);
			if (Debuger.EnableLog)
			{
				Debuger.Log(postData.error);
			}
		}
		else
		{
			gbTieziList.SetActive(value: true);
			if (Debuger.EnableLog)
			{
				Debuger.Log(postData.text);
			}
			JsonData jsonData = JsonMapper.ToObject(postData.text);
			if (jsonData.IsArray)
			{
				List<UIItemData> list = new List<UIItemData>();
				for (int i = 0; i < jsonData.Count; i++)
				{
					JsonData jsonData2 = jsonData[i];
					TieziItemData tieziItemData = new TieziItemData();
					tieziItemData.col1Text = jsonData2["username"].ToString();
					tieziItemData.col2Text = jsonData2["title"].ToString();
					tieziItemData.zanNum = (int)jsonData2["upcount"];
					tieziItemData.caiNum = (int)jsonData2["downcount"];
					tieziItemData.detailDesc = jsonData2["content"].ToString();
					tieziItemData.id = jsonData2["_id"].ToString();
					list.Add(tieziItemData);
				}
				gridTiezi.DataProvider = list;
			}
		}
		postData.Dispose();
	}

	public void QueryReply()
	{
		string url = UploadFile.serverurl + "/queryreply";
		WWWForm wWWForm = new WWWForm();
		wWWForm.AddField("id", m_SelectedSlot.itemData.id);
		StartCoroutine(SendQueryReply(url, wWWForm));
	}

	public IEnumerator SendQueryReply(string _url, WWWForm _wForm)
	{
		WWW postData = new WWW(_url, _wForm);
		yield return postData;
		if (postData.error != null)
		{
			HintUILayer.Instance.PopMsgBox(LocalString.checkfail2 + postData.error);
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
			if (jsonData.IsArray)
			{
				List<UIItemData> list = new List<UIItemData>();
				for (int i = 0; i < jsonData.Count; i++)
				{
					JsonData jsonData2 = jsonData[i];
					TieziReplyItemData tieziReplyItemData = new TieziReplyItemData();
					tieziReplyItemData.replyerName = jsonData2["username"].ToString();
					tieziReplyItemData.replyDetail = jsonData2["content"].ToString();
					list.Add(tieziReplyItemData);
				}
				gridReply.DataProvider = list;
			}
		}
		postData.Dispose();
	}
}
