using System;
using System.Collections.Generic;
using Excalibur;
using LitJson;
using UnityEngine;

namespace SweetPotato;

public class ShangChengManager : Singleton<ShangChengManager>
{
	public List<ShangChengYuLanInfo> m_SavedYuLan = new List<ShangChengYuLanInfo>();

	public List<int> m_UnLockShangChengIds = new List<int>();

	public ShangChengYuLanInfo m_PlayerEquipedShiZhuangInfo = new ShangChengYuLanInfo();

	private Action m_BuyResultCallback;

	public void GetShangChengInfoFromServer()
	{
		UploadFile.GetUserInfo(delegate
		{
			m_UnLockShangChengIds = UploadFile.buyedShangChengIds;
		});
	}

	public bool IsUnLock(int shangchengprototypeId)
	{
		if (!AppGame.Instance.skipShangChengCheck)
		{
			m_UnLockShangChengIds = UploadFile.buyedShangChengIds;
		}
		return m_UnLockShangChengIds.Contains(shangchengprototypeId);
	}

	public void OpenShangChengView()
	{
		if (AppGame.Instance.m_IsWegame)
		{
			AppGame.Instance.WeGame_RefreshBuyedAssets(delegate
			{
				MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_ShangCheng, "ShangChengView");
			});
		}
		else if (string.IsNullOrEmpty(UploadFile.Token))
		{
			HintUILayer.Instance.PopMsgBox(LocalString.xianlogin);
			UploadFile obj = MainUILayer.Instance.FindOrElsePushForm("UploadFile") as UploadFile;
			obj.ShowRegisloginPart();
			obj.m_Action = delegate
			{
				MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_ShangCheng, "ShangChengView");
			};
		}
		else
		{
			UploadFile.GetUserInfo(delegate
			{
				MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_ShangCheng, "ShangChengView");
			});
		}
	}

	public void BuyShangChengItem(int id, Action buyResultCallback)
	{
		if (ShangChengPrototype.GetInfoById(id) == null)
		{
			return;
		}
		m_BuyResultCallback = buyResultCallback;
		if (AppGame.Instance.skipShangChengCheck)
		{
			m_UnLockShangChengIds.Add(id);
			m_BuyResultCallback?.Invoke();
			return;
		}
		if (AppGame.Instance.m_IsWegame)
		{
			AppGame.Instance.WeGame_BuyProduct(id, m_BuyResultCallback);
			return;
		}
		string url = UploadFile.serverurl + "/generatePayPage";
		WWWForm wWWForm = new WWWForm();
		wWWForm.AddField("shangChengItemId", id);
		wWWForm.AddField("payMethod", "alipay");
		AppGame.Instance.StartCoroutine(UploadFile.SendBuyOrder(url, wWWForm, delegate(JsonData jsonData)
		{
			if (jsonData.ContainsKey("payUrl") && ShangChengView.Instance != null)
			{
				ShangChengView.Instance.OpenBrowser(jsonData["payUrl"].ToString());
			}
			m_BuyResultCallback?.Invoke();
			m_BuyResultCallback = null;
		}));
	}

	public void Save(JsonWriterWrap data)
	{
		JsonWriterWrap jsonWriterWrap = data.NewJsonData("ShangCheng");
		jsonWriterWrap.WriteObjectStart();
		jsonWriterWrap.WritePropertyJson("m_SavedYuLan", m_SavedYuLan);
		jsonWriterWrap.WritePropertyJson("m_PlayerEquipedShiZhuangInfo", m_PlayerEquipedShiZhuangInfo);
		jsonWriterWrap.WriteEndObject();
	}

	public void Load(JsonData data)
	{
		if (data.ContainsKey("ShangCheng"))
		{
			JsonData jsonData = data["ShangCheng"];
			if (jsonData.ContainsKey("m_SavedYuLan"))
			{
				m_SavedYuLan = JsonMapper.ToObject<List<ShangChengYuLanInfo>>(jsonData["m_SavedYuLan"].ToString());
			}
			if (jsonData.ContainsKey("m_PlayerEquipedShiZhuangInfo"))
			{
				m_PlayerEquipedShiZhuangInfo = JsonMapper.ToObject<ShangChengYuLanInfo>(jsonData["m_PlayerEquipedShiZhuangInfo"].ToString());
			}
			if (AppGame.Instance.skipShangChengCheck)
			{
				m_UnLockShangChengIds.Add(m_PlayerEquipedShiZhuangInfo.weaponShangChengId);
				m_UnLockShangChengIds.Add(m_PlayerEquipedShiZhuangInfo.toufaShangChengId);
				m_UnLockShangChengIds.Add(m_PlayerEquipedShiZhuangInfo.nianShangChengId);
				m_UnLockShangChengIds.Add(m_PlayerEquipedShiZhuangInfo.shentiShangChengId);
				m_UnLockShangChengIds.Add(m_PlayerEquipedShiZhuangInfo.zuoqiShangChengId);
			}
		}
	}

	public void Clear()
	{
		ReGenerateInstance();
	}
}
