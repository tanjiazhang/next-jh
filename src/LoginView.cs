using System;
using System.Collections;
using SweetPotato;
using UnityEngine;

public class LoginView : Form
{
	public RectTransform rtf_Sunlight;

	public GameObject[] gos_Object;

	public RectTransform rtf_View;

	public RectTransform rtf_ScalePos;

	public bool m_Checked;

	protected override void Awake()
	{
		base.Awake();
		StartCoroutine(WaitSetName());
		if (AppGame.Instance != null)
		{
			AppGame.Instance.AddDebugShow();
		}
	}

	private new void OnEnable()
	{
		StartCoroutine(Sunlight());
	}

	public IEnumerator WaitSetName()
	{
		while (WorldManager.Instance != null && WorldManager.Instance.m_bLoadingScene)
		{
			yield return null;
		}
		float factor = 0f;
		while (true)
		{
			factor += Time.deltaTime * 0.27f;
			if (factor < 1f)
			{
				yield return new WaitForEndOfFrame();
				continue;
			}
			break;
		}
	}

	public void Tanchishe()
	{
		MainUILayer.Instance.PushForm("SnakeView");
	}

	public void OnNewGameClicked()
	{
		Tools.PlayCloud(toScreen: true, OnButtonNewGame, reverse: true, flashScreen: true);
	}

	public void OnButtonNewGame()
	{
		if (FormManager.Instance.Find("FileView") != null)
		{
			(FormManager.Instance.Find("FileView") as FileView).OnClickClose();
		}
		if (FormManager.Instance.Find("SettingView") != null)
		{
			(FormManager.Instance.Find("SettingView") as SettingView).OnClickClose();
		}
		MainUILayer.Instance.PushForm("InstantiateView");
		SetGosActive(active: false);
	}

	public void OnButtonLoadSave()
	{
		if (!(FormManager.Instance.Find("InstantiateView") != null))
		{
			if (FormManager.Instance.Find("SettingView") != null)
			{
				(FormManager.Instance.Find("SettingView") as SettingView).OnClickClose();
			}
			(MainUILayer.Instance.PushForm("FileView") as FileView).Show(isLoad: true);
		}
	}

	public void OnButtonClick_3()
	{
		MainUILayer.Instance.PushForm("GameMakerView");
	}

	public void OnButtonClick_4()
	{
		AppGame.Instance.RequestExitGame();
	}

	public bool CheckLogin(Action action)
	{
		if (UploadFile.username == "")
		{
			(MainUILayer.Instance.PushForm("UploadFile") as UploadFile).m_Action = action;
			return false;
		}
		return true;
	}

	public void OnButtonClickDLC()
	{
		if (CheckLogin(delegate
		{
			OnButtonClickDLC();
		}))
		{
			MainUILayer.Instance.PushForm("DLCView");
		}
	}

	public void OnButtonClick_5()
	{
		if (!(FormManager.Instance.Find("InstantiateView") != null))
		{
			if (FormManager.Instance.Find("FileView") != null)
			{
				(FormManager.Instance.Find("FileView") as FileView).OnClickClose();
			}
			(MainUILayer.Instance.FindOrElsePushForm("SettingViewNew") as SettingViewNew).HideXitongButtons();
		}
	}

	private void OnVideoFirstFrameReady()
	{
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_LOGIN;
	}

	public bool CheckAndroidHasUpdate()
	{
		bool result = false;
		AndroidJavaObject androidJavaObject = new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity").Call<AndroidJavaObject>("getPackageManager", Array.Empty<object>());
		try
		{
			if (androidJavaObject.Call<AndroidJavaObject>("getPackageInfo", new object[2] { "com.taptap", 0 }) != null)
			{
				result = true;
			}
		}
		catch (Exception)
		{
			result = false;
		}
		return result;
	}

	public void CheckAndroidUpdate()
	{
		string newappurl = "taptap://taptap.com/app?app_id=app_id&source=outer|update";
		if (CheckAndroidHasUpdate())
		{
			MainUILayer.Instance.PushForm("GetNewapp");
			AppGame.Instance.newappurl = newappurl;
		}
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		SetGosActive(active: true);
		if (AppGame.Instance.m_bfcm != 0 && !GameSaving.Instance.m_bShiMing)
		{
			MainUILayer.Instance.PushForm("SignView");
		}
		if (AppGame.Instance.serverGameVersion > Tools.gameVersion)
		{
			AppGame.Instance.serverGameVersion = 0;
			MainUILayer.Instance.PushForm("GetNewapp");
		}
	}

	private IEnumerator Sunlight()
	{
		float minZ = -15f;
		float maxZ = 10f;
		float time = 15f;
		float timer = 0f;
		bool up = true;
		while (base.gameObject.activeSelf)
		{
			float z = Mathf.Lerp(minZ, maxZ, timer / time);
			timer = (up ? (timer + Time.deltaTime) : (timer - Time.deltaTime));
			if (timer > time || timer < 0f)
			{
				up = !up;
			}
			rtf_Sunlight.localRotation = Quaternion.Euler(new Vector3(0f, 0f, z));
			yield return null;
		}
	}

	public void SetGosActive(bool active)
	{
		rtf_View.localScale = (active ? Vector3.one : (Vector3.one * 1.5f));
		rtf_View.anchoredPosition = (active ? Vector2.zero : rtf_ScalePos.anchoredPosition);
		for (int i = 0; i < gos_Object.Length; i++)
		{
			gos_Object[i].SetActive(active);
		}
	}
}
