using System.Collections;
using LitJson;
using SweetPotato;
using UnityEngine;
using UnityEngine.UI;

public class TieziItemSlot : UIItemSlot
{
	public TieziItemData itemData;

	public Text col1;

	public Text col2;

	public Text zanNum;

	public Text caiNum;

	public Image zanImage;

	public Image caiImage;

	protected override void OnReset()
	{
		base.OnReset();
		itemData = GetItemData<TieziItemData>();
		if (itemData != null)
		{
			if (col1 != null)
			{
				col1.text = itemData.col1Text;
			}
			if (col2 != null)
			{
				col2.text = itemData.col2Text;
			}
			if (zanNum != null)
			{
				zanNum.text = itemData.zanNum.ToString();
			}
			if (caiNum != null)
			{
				caiNum.text = itemData.caiNum.ToString();
			}
			if (UploadFile.zanidlist.Contains(itemData.id))
			{
				zanImage.color = Color.red;
			}
			else
			{
				zanImage.color = Color.white;
			}
			if (UploadFile.caiidlist.Contains(itemData.id))
			{
				caiImage.color = Color.red;
			}
			else
			{
				caiImage.color = Color.white;
			}
		}
	}

	public void OnClickZan()
	{
		bool enable = true;
		if (UploadFile.zanidlist.Contains(itemData.id))
		{
			enable = false;
		}
		AddZan(enable);
	}

	public void OnClickCai()
	{
		bool enable = true;
		if (UploadFile.caiidlist.Contains(itemData.id))
		{
			enable = false;
		}
		AddCai(enable);
	}

	public void AddZan(bool enable)
	{
		string url = UploadFile.serverurl + "/addup";
		WWWForm wWWForm = new WWWForm();
		wWWForm.AddField("username", UploadFile.username);
		wWWForm.AddField("id", itemData.id);
		if (!enable)
		{
			wWWForm.AddField("isquxiao", "1");
		}
		StartCoroutine(SendAddZan(url, wWWForm));
	}

	public IEnumerator SendAddZan(string _url, WWWForm _wForm)
	{
		WWW postData = new WWW(_url, _wForm);
		yield return postData;
		if (postData.error != null)
		{
			HintUILayer.Instance.PopMsgBox(string.Format(LocalString.opfail, postData.error));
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
				if (num == 0)
				{
					HintUILayer.Instance.PopMsgBox(LocalString.opsuccess);
					GetUpList();
				}
				else
				{
					HintUILayer.Instance.PopMsgBox(string.Format(LocalString.operror, num));
				}
			}
		}
		postData.Dispose();
	}

	public void AddCai(bool enable)
	{
		string url = UploadFile.serverurl + "/adddown";
		WWWForm wWWForm = new WWWForm();
		wWWForm.AddField("username", UploadFile.username);
		wWWForm.AddField("id", itemData.id);
		if (!enable)
		{
			wWWForm.AddField("isquxiao", "1");
		}
		StartCoroutine(SendAddCai(url, wWWForm));
	}

	public IEnumerator SendAddCai(string _url, WWWForm _wForm)
	{
		WWW postData = new WWW(_url, _wForm);
		yield return postData;
		if (postData.error != null)
		{
			HintUILayer.Instance.PopMsgBox(string.Format(LocalString.opfail, postData.error));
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
				if (num == 0)
				{
					HintUILayer.Instance.PopMsgBox(LocalString.opsuccess);
					GetUpList();
				}
				else
				{
					HintUILayer.Instance.PopMsgBox(string.Format(LocalString.operror, num));
				}
			}
		}
		postData.Dispose();
	}

	public void GetUpList()
	{
		string url = UploadFile.serverurl + "/getuseruplist";
		WWWForm wWWForm = new WWWForm();
		wWWForm.AddField("username", UploadFile.username);
		StartCoroutine(SendGetUpList(url, wWWForm));
	}

	public IEnumerator SendGetUpList(string _url, WWWForm _wForm)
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
			if (Debuger.EnableLog)
			{
				Debuger.Log(postData.text);
			}
			JsonData jsonData = JsonMapper.ToObject(postData.text);
			if (jsonData.Keys.Contains("errcode") && (int)jsonData["errcode"] == 0)
			{
				if (jsonData.Keys.Contains("uplist"))
				{
					UploadFile.uplist = jsonData["uplist"].ToString();
				}
				if (jsonData.Keys.Contains("downlist"))
				{
					UploadFile.downlist = jsonData["downlist"].ToString();
				}
				UploadFile.PraseUplist();
				ForumView forumView = FormManager.Instance.Find("ForumView") as ForumView;
				if (forumView != null)
				{
					forumView.QueryTalk();
				}
			}
		}
		postData.Dispose();
	}
}
