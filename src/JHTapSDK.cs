using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using SweetPotato;
using TapSDK.Achievement;
using TapSDK.Compliance;
using TapSDK.Core;
using TapSDK.License;
using TapSDK.Login;
using TapSDK.Moment;
using UnityEngine;
using UnityEngine.Networking;

public class JHTapSDK : SingletonMonoBehaviour<JHTapSDK>, ITapAchievementCallback, ITapLicenseCallback, ITapDlcCallback
{
	public new static JHTapSDK Instance;

	private bool mInitialized;

	private static string UserID = "";

	private string m_AndroidIDMD5 = "";

	private string m_AndroidOAIDMD5 = "";

	private string m_AndroidDeviceModel = "";

	private string m_AndroidDeviceBrand = "";

	private string m_AndroidOsVersion = "";

	private string m_IPv4 = "";

	private string m_IPv6 = "";

	private string m_UserAgent = "";

	private List<string> OwnedDlcList = new List<string>();

	public bool IsInitialized => mInitialized;

	public bool IsLogin => !UserID.Equals(string.Empty);

	public bool IsDlcCheckFinish { get; private set; }

	public static bool HasLoginTapTap { get; set; }

	private Action<int, string> complianceCallback => delegate(int code, string s)
	{
		Debug.Log($"防沉迷回调: {code}，Msg：{s}");
		switch (code)
		{
		case 1002:
		case 1003:
		case 1004:
		case 1005:
		case 1006:
		case 1007:
		case 1008:
		case 1009:
		case 1010:
		case 1011:
		case 1012:
		case 1013:
		case 1014:
		case 1015:
		case 1016:
		case 1017:
		case 1018:
		case 1019:
		case 1020:
		case 1021:
		case 1022:
		case 1023:
		case 1024:
		case 1025:
		case 1026:
		case 1027:
		case 1028:
		case 1029:
		case 1030:
			_ = 1030;
			break;
		case 1031:
		case 1032:
		case 1033:
		case 1034:
		case 1035:
		case 1036:
		case 1037:
		case 1038:
		case 1039:
		case 1040:
		case 1041:
		case 1042:
		case 1043:
		case 1044:
		case 1045:
		case 1046:
		case 1047:
		case 1048:
		case 1049:
		case 1051:
		case 1052:
		case 1053:
		case 1054:
		case 1055:
		case 1056:
		case 1057:
		case 1058:
		case 1059:
		case 1060:
		case 1061:
		case 1062:
		case 1063:
		case 1064:
		case 1065:
		case 1066:
		case 1067:
		case 1068:
		case 1069:
		case 1070:
		case 1071:
		case 1072:
		case 1073:
		case 1074:
		case 1075:
		case 1076:
		case 1077:
		case 1078:
		case 1079:
		case 1080:
		case 1081:
		case 1082:
		case 1083:
		case 1084:
		case 1085:
		case 1086:
		case 1087:
		case 1088:
		case 1089:
		case 1090:
		case 1091:
		case 1092:
		case 1093:
		case 1094:
		case 1095:
		case 1096:
		case 1097:
		case 1098:
		case 1099:
		case 1100:
			_ = 1100;
			break;
		case 500:
			EnterGame();
			HasLoginTapTap = true;
			break;
		case 1000:
			if (LoginViewNew.Instance != null)
			{
				LoginViewNew.Instance.SetTapLoginVisibility(bBtnVisible: true, bMaskVisible: true);
			}
			break;
		case 1001:
			if (LoginViewNew.Instance != null)
			{
				LoginViewNew.Instance.SetTapLoginVisibility(bBtnVisible: true, bMaskVisible: true);
			}
			break;
		case 9002:
			CheckAntiAddiction();
			break;
		}
	};

	private Action<int, string> momentCallback => delegate(int code, string msg)
	{
		Debug.Log($"Moment Callback: {code}, Msg: {msg}");
		switch (code)
		{
		case 10000:
			Debug.Log("动态发布成功");
			break;
		case 10100:
			Debug.LogError("动态发布失败");
			break;
		case 10200:
			Debug.Log("关闭动态发布页面");
			break;
		case 20000:
			Debug.Log("获取新消息成功，新消息数量：" + msg);
			break;
		case 20100:
			Debug.LogError("获取新消息失败");
			break;
		case 30000:
			Debug.Log("动态页面打开");
			break;
		case 30100:
			Debug.Log("动态页面关闭");
			break;
		case 50000:
			Debug.Log("取消关闭所有动态界面，（弹框点击取消按钮）");
			break;
		case 50100:
			Debug.Log("确认关闭所有动态界面，（弹框点击确认按钮）");
			break;
		case 60000:
			Debug.Log("动态页面内登录成功");
			break;
		case 70000:
			Debug.Log("场景化入口回调，Msg：" + msg);
			break;
		default:
			Debug.LogError($"未知动态回调状态码: {code}，Msg：{msg}");
			break;
		}
	};

	public bool HasDlc(string dlcId)
	{
		return OwnedDlcList.Contains(dlcId);
	}

	private new void Awake()
	{
		Instance = this;
		UnityEngine.Object.DontDestroyOnLoad(this);
		m_UserAgent = GetWindowsUserAgent();
		GetPublicIPAddress();
		Debug.Log("TapTapSDKAwake!");
	}

	private void Start()
	{
		FileView.OnCreateRoleEvent = (Action)Delegate.Combine(FileView.OnCreateRoleEvent, new Action(OnCreateRoleEvent));
		InstantiateViewNewNew_mobile.OnCreateRoleEvent = (Action)Delegate.Combine(InstantiateViewNewNew_mobile.OnCreateRoleEvent, new Action(OnCreateRoleEvent));
		Debug.Log("JHTapSDKStartBegin!");
		if (!HasLoginTapTap)
		{
			Init();
		}
		UpdateGameWakeUp();
		if (!PlayerPrefs.HasKey("HasLaunchedBefore"))
		{
			Debug.Log("首次启动游戏");
			PlayerPrefs.SetString("HasLaunchedBefore", "true");
			PlayerPrefs.Save();
			SendTapTapREPEvent(1);
		}
		else
		{
			Debug.Log("非首次启动游戏");
		}
	}

	private void OnEnable()
	{
		if (!HasLoginTapTap)
		{
			Init();
			CheckLicense();
		}
	}

	private new void OnDestroy()
	{
		Debug.Log("JHTapSDKOnDestroy");
		FileView.OnCreateRoleEvent = (Action)Delegate.Remove(FileView.OnCreateRoleEvent, new Action(OnCreateRoleEvent));
		InstantiateViewNewNew_mobile.OnCreateRoleEvent = (Action)Delegate.Remove(InstantiateViewNewNew_mobile.OnCreateRoleEvent, new Action(OnCreateRoleEvent));
		TapTapMoment.SetCallback(null);
		StopAllCoroutines();
	}

	private void Init()
	{
		if (!mInitialized)
		{
			TapTapSdkOptions coreOption = new TapTapSdkOptions
			{
				clientId = "vxhgyszkfgwklcxjmc",
				clientToken = "IGoTCLMH3XioTfDc6GdQ00p5WsQqdz3GW7N5PK69",
				region = TapTapRegionType.CN,
				enableLog = true,
				clientPublicKey = "MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEAzVFfe5KKnM8t/Xs2PabAyvPp5it6zYmwGbQN/Bxqoq4p0DVztBtu1FYAo7K7q9q5QO5NnERlcIMDrx/o3zHqWlM3Z9H1J6dqUWSUat7uo92TNvSI22ltuVpT8DoTm99pDOP6NXpw1bHxJipM5w5j9s6znjPh0P42UYMCR0o+jGoYQP8AbOnpMTGVngza1124q+gEfuxnXNXeB0x/h26v6pU0xf+BOEH9HG07Iu4JU9gzDsMcmjFHeyfL8FWjSfiajcfBmkIpHu5+wKpnNgzFDeuzoBe1PYXfJuhAt2VatXmMG2y/Eb8NFhPDEUk0wSRlM1pG9FPCq6IXSwd2HaYu3wIDAQAB"
			};
			TapTapComplianceOption tapTapComplianceOption = new TapTapComplianceOption
			{
				showSwitchAccount = true,
				useAgeRange = false
			};
			new TapTapAchievementOptions().enableToast = true;
			TapTapSdkBaseOptions[] otherOptions = new TapTapSdkBaseOptions[1] { tapTapComplianceOption };
			TapTapSDK.Init(coreOption, otherOptions);
			TapTapCompliance.RegisterComplianceCallback(complianceCallback);
			TapTapMoment.SetCallback(momentCallback);
			StartCoroutine(FetchMomentNotificationCoroutine());
			TapTapLicense.RegisterLicenseCallBack(this);
			TapTapLicense.RegisterDLCCallback(this);
		}
	}

	public void CheckLaunchedFromTapPC()
	{
		LoginViewNew.Instance?.SetTapLoginVisibility(bBtnVisible: false, bMaskVisible: true);
		CheckLaunchedFromTapTapPC();
	}

	private async void CheckLaunchedFromTapTapPC()
	{
		if (await TapTapSDK.IsLaunchedFromTapTapPC())
		{
			Debug.Log(" TapTap PC 端校验通过");
			mInitialized = true;
			DefaultSilenceLogin();
		}
		else
		{
			Debug.Log(" TapTap PC 端校验未通过，可能是未安装 TapTap PC 客户端或未通过 TapTap PC 端登录，可能是未购买游戏");
			mInitialized = false;
		}
	}

	public void UpdateGameWakeUp()
	{
		_ = mInitialized;
	}

	private void Update()
	{
		_ = mInitialized;
	}

	public void DefaultSilenceLogin()
	{
		Init();
		SilenceLogin();
	}

	public async void SilenceLogin()
	{
		if (!mInitialized)
		{
			return;
		}
		try
		{
			Debug.Log("开始静默登录");
			UserID = "";
			if (await TapTapLogin.Instance.GetCurrentTapAccount() == null)
			{
				Debug.Log("用户未登录");
				HandleLoginFailure();
			}
			else
			{
				OnLoginFinished();
			}
		}
		catch (Exception ex)
		{
			Debug.Log("获取用户信息失败 " + ex.Message);
			HandleLoginFailure();
		}
	}

	public void OnClickLogin()
	{
		if (mInitialized)
		{
			if (LoginViewNew.Instance != null)
			{
				LoginViewNew.Instance.SetTapLoginVisibility(bBtnVisible: false, bMaskVisible: true);
			}
			Login();
		}
	}

	public void OnClickExit()
	{
		if (mInitialized)
		{
			base.gameObject.SetActive(value: true);
			Logout();
			if (LoginViewNew.Instance != null)
			{
				LoginViewNew.Instance.SetTapLoginVisibility(bBtnVisible: true, bMaskVisible: true);
			}
		}
	}

	public async void Login()
	{
		if (!mInitialized)
		{
			return;
		}
		try
		{
			List<string> list = new List<string> { "basic_info" };
			Debug.Log("登录: Pull login.");
			Debug.Log("登录: XXXXX");
			await TapTapLogin.Instance.LoginWithScopes(list.ToArray());
			OnLoginFinished();
		}
		catch (TaskCanceledException)
		{
			Debug.Log("登录取消: Task was canceled.");
			HandleLoginFailure();
		}
		catch (Exception arg)
		{
			Debug.Log($"登录失败，出现异常: {arg}");
			HandleLoginFailure();
		}
	}

	private void HandleLoginFailure()
	{
		if (mInitialized)
		{
			Debug.Log("登录失败，请检查网络连接或稍后重试。");
			if (LoginViewNew.Instance != null)
			{
				Debug.Log("显示TapTap登录按钮");
				LoginViewNew.Instance.SetTapLoginVisibility(bBtnVisible: true, bMaskVisible: true);
			}
		}
	}

	private async void OnLoginFinished()
	{
		if (!mInitialized)
		{
			return;
		}
		Debug.Log("登录完成: Login Finished");
		try
		{
			TapTapAccount tapTapAccount = await TapTapLogin.Instance.GetCurrentTapAccount();
			if (tapTapAccount == null)
			{
				Debug.Log("登录完成，但账号为空，重新登录: Login Success, but account is null");
				Logout();
				HandleLoginFailure();
			}
			else
			{
				Debug.Log("登录成功: Login Success");
				UserID = tapTapAccount.openId;
				TapTapCompliance.Startup(UserID);
			}
		}
		catch (Exception arg)
		{
			Debug.Log($"登陆完成，获取账号出现异常，重新登录: {arg}");
			Logout();
			HandleLoginFailure();
		}
	}

	public string GetUserID()
	{
		if (string.IsNullOrEmpty(UserID))
		{
			Debug.Log("获取Tap账号为空，尝试静默登录");
			DefaultSilenceLogin();
		}
		return UserID;
	}

	public void Logout()
	{
		if (mInitialized)
		{
			TapTapCompliance.Exit();
			TapTapLogin.Instance.Logout();
		}
	}

	private async void CheckAntiAddiction()
	{
		if (mInitialized)
		{
			TapTapAccount tapTapAccount = await TapTapLogin.Instance.GetCurrentTapAccount();
			if (tapTapAccount != null)
			{
				TapTapCompliance.Startup(tapTapAccount.openId);
			}
		}
	}

	private void EnterGame()
	{
		if (LoginViewNew.Instance != null)
		{
			LoginViewNew.Instance.SetTapLoginVisibility(bBtnVisible: false, bMaskVisible: false);
		}
		AppGame.Instance.CheckDlc();
	}

	public void OnAchievementSuccess(int code, TapAchievementResult result)
	{
		switch (code)
		{
		case 70001:
			Debug.Log($"成就解锁成功，成就Id：{result.AchievementId}，成就名： {result.AchievementName}，成就类型：{result.AchievementType}，当前成就进度：{result.CurrentSteps}");
			break;
		case 70002:
			Debug.Log($"成就步长增加成功，成就Id：{result.AchievementId}，成就名： {result.AchievementName}，成就类型：{result.AchievementType}，当前成就进度：{result.CurrentSteps}");
			break;
		case 80000:
			Debug.LogError("成就系统未初始化");
			break;
		case 80001:
			Debug.LogError("当前区域不支持成就系统");
			break;
		case 80002:
			Debug.LogError("当前未登录，需要登录");
			break;
		case 80010:
			Debug.LogError("当前登录失效，需要重新登录");
			break;
		case 80020:
			Debug.LogError("无效参数");
			break;
		case 80030:
			Debug.LogError("网络异常");
			break;
		case 80100:
			Debug.LogError("未知错误，如：代理导致网络错误");
			break;
		default:
			Debug.LogError($"未知成就状态码: {code}");
			break;
		}
	}

	public void OnAchievementFailure(string achievementId, int errorCode, string errorMsg)
	{
		Debug.LogError($"成就更新失败: {achievementId}, 错误码: {errorCode}, 错误信息: {errorMsg}");
		switch (errorCode)
		{
		case 80000:
			Debug.LogError("成就系统未初始化");
			break;
		case 80001:
			Debug.LogError("当前区域不支持成就系统");
			break;
		case 80002:
			Debug.LogError("当前未登录，需要登录");
			break;
		case 80010:
			Debug.LogError("当前登录失效，需要重新登录");
			break;
		case 80020:
			Debug.LogError("无效参数");
			break;
		case 80030:
			Debug.LogError("网络异常");
			break;
		case 80100:
			Debug.LogError("未知错误，如：代理导致网络错误");
			break;
		default:
			Debug.LogError($"未知成就状态码: {errorCode}");
			break;
		}
	}

	public void UnlockAchievement(string achievementId)
	{
		if (mInitialized)
		{
			TapTapAchievement.Unlock(achievementId);
		}
	}

	public void IncrementAchievement(string achievementId, int step)
	{
		if (mInitialized)
		{
			TapTapAchievement.Increment(achievementId, step);
		}
	}

	public void SetAchievementToastEnabled(bool enabled)
	{
		if (mInitialized)
		{
			TapTapAchievement.SetToastEnable(enabled);
		}
	}

	public void ShowAchievements()
	{
		if (mInitialized)
		{
			TapTapAchievement.ShowAchievements();
		}
	}

	public void FetchMomentNotification()
	{
		if (mInitialized)
		{
			TapTapMoment.FetchNotification();
		}
	}

	private IEnumerator FetchMomentNotificationCoroutine()
	{
		if (!mInitialized)
		{
			yield break;
		}
		while (true)
		{
			FetchMomentNotification();
			yield return new WaitForSeconds(1f);
		}
	}

	public void OpenMoment()
	{
		if (mInitialized)
		{
			TapTapMoment.open();
		}
	}

	public void OpenScene(string sceneId)
	{
		if (mInitialized)
		{
			TapTapMoment.OpenScene(sceneId);
		}
	}

	public void CloseMoment()
	{
		if (mInitialized)
		{
			TapTapMoment.Close();
		}
	}

	public void CloseMomentWithTitle(string title, string desc)
	{
		if (mInitialized)
		{
			TapTapMoment.CloseWithTitle(title, desc);
		}
	}

	public void PublishMoment(string content, List<string> imagePaths)
	{
		if (mInitialized)
		{
			TapTapMoment.Publish(new PublishMetaData(content, imagePaths));
		}
	}

	public void OnLicenseSuccess()
	{
		Debug.Log("正版验证成功");
	}

	public void OnLicenseFailed()
	{
		Debug.LogError("正版验证失败");
	}

	public void CheckLicense()
	{
		if (mInitialized)
		{
			TapTapLicense.CheckLicense();
		}
	}

	public void OnQueryCallBack(TapLicenseQueryCode code, Dictionary<string, object> queryList)
	{
		switch (code)
		{
		case TapLicenseQueryCode.QUERY_RESULT_OK:
			Debug.LogError("DLC查询成功");
			if (queryList != null && queryList.Count > 0)
			{
				foreach (KeyValuePair<string, object> query in queryList)
				{
					Debug.LogError($"DLC查询结果: {query.Key} - {query.Value}");
					string key = query.Key;
					if (Convert.ToBoolean(query.Value))
					{
						OwnedDlcList.Add(key);
					}
				}
				string text = string.Empty;
				foreach (string ownedDlc in OwnedDlcList)
				{
					text += ownedDlc;
					text += "|";
				}
				Debug.LogError("dlc: owned dlc " + text);
			}
			else
			{
				Debug.LogError("DLC查询结果为空");
			}
			break;
		case TapLicenseQueryCode.QUERY_RESULT_NOT_INSTALL_TAPTAP:
			Debug.LogError("未安装 TapTap 客户端");
			break;
		case TapLicenseQueryCode.QUERY_RESULT_ERR:
			Debug.LogError("DLC查询失败");
			break;
		case TapLicenseQueryCode.ERROR_CODE_UNDEFINED:
			Debug.LogError("DLC查询未知错误");
			break;
		default:
			Debug.LogError($"DLC查询未知状态码: {code}");
			break;
		}
		IsDlcCheckFinish = true;
	}

	public void OnOrderCallBack(string sku, TapLicensePurchasedCode status)
	{
		switch (status)
		{
		case TapLicensePurchasedCode.DLC_NOT_PURCHASED:
			Debug.Log("未完成支付: " + sku);
			break;
		case TapLicensePurchasedCode.DLC_PURCHASED:
			Debug.Log("支付成功: " + sku);
			break;
		case TapLicensePurchasedCode.DLC_RETURN_ERROR:
			Debug.LogError("支付异常: " + sku);
			break;
		default:
			Debug.LogError($"未知购买状态: {status}，商品ID: {sku}");
			break;
		}
	}

	public void QueryDLCStatus(string[] productIds)
	{
		OwnedDlcList.Clear();
		IsDlcCheckFinish = false;
		if (!mInitialized)
		{
			IsDlcCheckFinish = true;
		}
		else
		{
			TapTapLicense.QueryDLC(productIds);
		}
	}

	public void PurchaseDLC(string productId)
	{
		if (mInitialized)
		{
			TapTapLicense.PurchaseDLC(productId);
		}
	}

	private string GetMD5Hash(string input)
	{
		if (string.IsNullOrEmpty(input))
		{
			return string.Empty;
		}
		using MD5 mD = MD5.Create();
		byte[] bytes = Encoding.UTF8.GetBytes(input);
		byte[] array = mD.ComputeHash(bytes);
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < array.Length; i++)
		{
			stringBuilder.Append(array[i].ToString("x2"));
		}
		return stringBuilder.ToString();
	}

	private void SendTapTapREPEvent(int eventType)
	{
	}

	private IEnumerator PostTapTapREP(string url, int eventType)
	{
		WWWForm wWWForm = new WWWForm();
		wWWForm.AddField("event_type", eventType);
		wWWForm.AddField("event_timestamp", DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString());
		int num = 0;
		if (Application.platform == RuntimePlatform.Android)
		{
			num = 1;
		}
		else if (Application.platform == RuntimePlatform.IPhonePlayer)
		{
			num = 2;
		}
		wWWForm.AddField("device_type", num.ToString());
		wWWForm.AddField("user_id", GetUserID());
		wWWForm.AddField("ipv4", m_IPv4);
		wWWForm.AddField("ipv6", m_IPv6);
		wWWForm.AddField("user_agent", m_UserAgent);
		using UnityWebRequest request = UnityWebRequest.Post(url, wWWForm);
		yield return request.SendWebRequest();
		if (request.result == UnityWebRequest.Result.Success)
		{
			string text = request.downloadHandler.text;
			Debug.Log("TapTap REP event sent successfully.  Response: " + text);
		}
		else
		{
			Debug.Log("Failed to send TapTap REP event: " + request.error);
		}
	}

	private void OnCreateRoleEvent()
	{
		SendTapTapREPEvent(2);
	}

	private void ReadLocalIPv4AndIPv6Address()
	{
		try
		{
			Debug.Log("ReadLocalIPv4AndIPv6Address");
			IPAddress[] addressList = Dns.GetHostEntry(Dns.GetHostName()).AddressList;
			foreach (IPAddress iPAddress in addressList)
			{
				if (iPAddress.AddressFamily == AddressFamily.InterNetwork)
				{
					m_IPv4 = iPAddress.ToString();
					Debug.Log("IPv4: " + m_IPv4);
				}
				if (iPAddress.AddressFamily == AddressFamily.InterNetworkV6)
				{
					m_IPv6 = iPAddress.ToString();
					Debug.Log("IPv6: " + m_IPv6);
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("获取IP地址失败: " + ex.Message);
		}
	}

	private void GetPublicIPAddress()
	{
		StartCoroutine(GetPublicIPAddressCoroutine());
	}

	private IEnumerator GetPublicIPAddressCoroutine()
	{
		string[] array = new string[3] { "https://api.ipify.org", "https://icanhazip.com", "https://ident.me" };
		string[] array2 = array;
		foreach (string uri in array2)
		{
			using UnityWebRequest request = UnityWebRequest.Get(uri);
			yield return request.SendWebRequest();
			if (request.result != UnityWebRequest.Result.Success)
			{
				continue;
			}
			string text = request.downloadHandler.text.Trim();
			if (!string.IsNullOrEmpty(text) && IsValidPublicIPAddress(text))
			{
				if (text.Contains(".") && !text.Contains(":"))
				{
					m_IPv4 = text;
					Debug.Log("通过外部服务获取公网IPv4: " + m_IPv4);
				}
				else if (text.Contains(":"))
				{
					m_IPv6 = text;
					Debug.Log("通过外部服务获取公网IPv6: " + m_IPv6);
				}
				break;
			}
		}
	}

	private bool IsValidPublicIPAddress(string ipAddress)
	{
		if (ipAddress.Contains(".") && !ipAddress.Contains(":"))
		{
			return !IsPrivateIPAddress(ipAddress);
		}
		if (ipAddress.Contains(":"))
		{
			return !IsPrivateIPv6Address(ipAddress);
		}
		return false;
	}

	private bool IsPrivateIPAddress(string ipAddress)
	{
		if (ipAddress.Contains(":") && ipAddress.Contains("."))
		{
			int num = ipAddress.LastIndexOf(":");
			ipAddress = ipAddress.Substring(num + 1);
		}
		if (ipAddress.Contains(":") && !ipAddress.Contains("]:"))
		{
			ipAddress = ipAddress.Split(':')[0];
		}
		string[] array = ipAddress.Split('.');
		if (array.Length != 4)
		{
			return false;
		}
		try
		{
			int num2 = int.Parse(array[0]);
			int num3 = int.Parse(array[1]);
			switch (num2)
			{
			case 10:
				return true;
			case 172:
				if (num3 >= 16 && num3 <= 31)
				{
					return true;
				}
				break;
			}
			if (num2 == 192 && num3 == 168)
			{
				return true;
			}
			switch (num2)
			{
			case 127:
				return true;
			case 169:
				if (num3 == 254)
				{
					return true;
				}
				break;
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	private bool IsPrivateIPv6Address(string ipAddress)
	{
		ipAddress = ipAddress.ToLower();
		if (ipAddress == "::1")
		{
			return true;
		}
		if (ipAddress.StartsWith("fe80"))
		{
			return true;
		}
		if (ipAddress.StartsWith("fc") || ipAddress.StartsWith("fd"))
		{
			return true;
		}
		if (ipAddress.StartsWith("::ffff:"))
		{
			string ipAddress2 = ipAddress.Substring(7);
			return IsPrivateIPAddress(ipAddress2);
		}
		return false;
	}

	public static string GetWindowsUserAgent()
	{
		try
		{
			_ = Environment.OSVersion.VersionString;
			string text = "Mozilla/5.0 (Windows NT " + GetWindowsVersion() + "; " + (Environment.Is64BitOperatingSystem ? "Win64; x64" : "Win32") + ") AppleWebKit/537.36 (KHTML, like Gecko) UnityPlayer/UnityWeb";
			Debug.Log("获取Windows User-Agent: " + text);
			return text;
		}
		catch (Exception ex)
		{
			Debug.LogError("获取Windows User-Agent失败: " + ex.Message);
			return "";
		}
	}

	private static string GetWindowsVersion()
	{
		Version version = Environment.OSVersion.Version;
		return version.Major switch
		{
			10 => "10.0", 
			6 => version.Minor switch
			{
				3 => "6.3", 
				2 => "6.2", 
				1 => "6.1", 
				_ => "6.0", 
			}, 
			_ => $"{version.Major}.{version.Minor}", 
		};
	}
}
