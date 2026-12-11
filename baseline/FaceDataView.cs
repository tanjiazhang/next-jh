using System;
using LitJson;
using SweetPotato;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class FaceDataView : MonoBehaviour
{
	public FaceDataItem[] items;

	public TMP_InputField m_InputField;

	public Button btn_Input;

	public RectTransform inputRoot;

	public TextMeshProUGUI text_Input;

	public Button btn_Cancel;

	public bool saveFaceData;

	private void Awake()
	{
		inputRoot.SetActivate(active: false);
		btn_Cancel.onClick.AddListener(HideInput);
		m_InputField.onValueChanged.AddListener(delegate(string newStr)
		{
			string key = "";
			if (Tools.IsStrAvailable(newStr) && !KeywordFilter.CanPass(newStr, out key))
			{
				btn_Input.interactable = false;
				Tools.MsgBox(LocalString.illegelremark, null, confirmBtnOnly: true);
				m_InputField.text = LocalString.remarkinfo;
			}
			else if (!saveFaceData && newStr.Length > 7)
			{
				btn_Input.interactable = false;
				Tools.MsgBox(LocalString.remarktoolong, null, confirmBtnOnly: true);
				m_InputField.text = newStr.Substring(0, 7);
			}
			else if (Tools.IsStrAvailable(newStr))
			{
				btn_Input.interactable = true;
			}
			else
			{
				btn_Input.interactable = false;
			}
		});
	}

	public void HideInput()
	{
		inputRoot.SetActivate(active: false);
	}

	public void SetInput(string title, UnityAction<string> action, string des = "")
	{
		saveFaceData = false;
		inputRoot.SetActivate(active: true);
		text_Input.text = title;
		m_InputField.text = des;
		btn_Input.onClick.RemoveAllListeners();
		btn_Input.onClick.AddListener(delegate
		{
			action(m_InputField.text);
		});
	}

	public void Refresh()
	{
		GameSaving.Instance.ReadLocalFile();
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
		MPEventManager instance2 = MPEventManager.Instance;
		instance2.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance2.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
		if (AppGame.Instance.faceDataList == null || AppGame.Instance.faceDataList.Length < 10)
		{
			AppGame.Instance.faceDataList = new string[10];
			for (int i = 0; i < AppGame.Instance.faceDataList.Length; i++)
			{
				AppGame.Instance.faceDataList[i] = string.Empty;
			}
		}
		if (AppGame.Instance.faceDataListBeiZhu == null || AppGame.Instance.faceDataListBeiZhu.Length < 10)
		{
			AppGame.Instance.faceDataListBeiZhu = new string[10];
			for (int j = 0; j < AppGame.Instance.faceDataListBeiZhu.Length; j++)
			{
				AppGame.Instance.faceDataListBeiZhu[j] = string.Empty;
			}
		}
		for (int k = 0; k < items.Length; k++)
		{
			items[k].SetIndex(k);
			items[k].Init(AppGame.Instance.faceDataList[k]);
		}
	}

	private void OnDisable()
	{
		MPEventManager instance = MPEventManager.Instance;
		instance.onMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.onMPEvent, new MPEventManager.OnEventHandler(OnEvent));
	}

	private bool OnEvent(MPEventArgs args)
	{
		if (args.Type == MPETypes.FaceUpFinish)
		{
			int num = int.Parse(args.Params[0].ToString());
			JsonData jsonData = JsonMapper.ToObject(args.Params[1].ToString());
			string uid = "";
			if (jsonData.Keys.Contains("nieNianUid"))
			{
				uid = jsonData["nieNianUid"].ToString();
			}
			items[num].SaveComplete(res: true, uid);
			GameSaving.Instance.SaveLocalFile();
			HideUpLoadFile();
		}
		else if (args.Type == MPETypes.FaceDataSave)
		{
			int num2 = int.Parse(args.Params[0].ToString());
			JsonData jsonData2 = JsonMapper.ToObject(args.Params[1].ToString());
			items[num2].SaveComplete(jsonData2.Keys.Contains("jsonData"), args.Params[2].ToString());
			GameSaving.Instance.SaveLocalFile();
			HideUpLoadFile();
		}
		else if (args.Type == MPETypes.FaceDownFinish)
		{
			int.Parse(args.Params[0].ToString());
			JsonData jsonData3 = JsonMapper.ToObject(args.Params[1].ToString());
			if (jsonData3.Keys.Contains("jsonData"))
			{
				JsonData data = JsonMapper.ToObject(jsonData3["jsonData"].ToString());
				WorldManager.Instance.m_PlayerEntity.GetCurFaceInfo().Load(data);
				PlayerController.Instance.SetFaceInfo();
				FaceSetView.Instance.ScreenShotFaceParam.Init();
			}
			GameSaving.Instance.SaveLocalFile();
			HideUpLoadFile();
		}
		return true;
	}

	public void HideUpLoadFile()
	{
		(MainUILayer.Instance.FindOrElsePushForm("UploadFile") as UploadFile).Close();
	}
}
