using System;
using System.Runtime.InteropServices;
using System.Text;
using LitJson;
using UnityEngine;

public sealed class HeyboxUnityClient : MonoBehaviour
{
	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate void NativeCallback(int eventType, IntPtr jsonUtf8);

	[Serializable]
	public class BasePayload
	{
		public int result;

		public string reason;
	}

	[Serializable]
	public class SelfUserPayload : BasePayload
	{
		public string open_id;

		public string union_id;

		public string nickname;

		public string avatar;
	}

	[Serializable]
	public class SessionTicketPayload : BasePayload
	{
		public bool could_play;

		public string ticket;

		public string open_id;
	}

	[Serializable]
	public class RealNamePayload : BasePayload
	{
		public bool verified;

		public int age_group;

		public bool authorized;
	}

	[Serializable]
	public class ConnectionPayload
	{
		public int state;
	}

	[Serializable]
	public class AntiAddictionPayload : BasePayload
	{
		public int status;

		public long now_timestamp;

		public long today_play_sec;
	}

	[Serializable]
	public class OpenPaymentPayload : BasePayload
	{
		public string open_id;

		public uint app_id;

		public string entity_order_id;
	}

	[Serializable]
	public class AchievementPayload
	{
		public string api_name;

		public string description;

		public bool has_unlock_rate;

		public bool hidden;

		public string unlocked_icon_url;

		public string locked_icon_url;

		public string name;

		public uint progress;

		public uint progress_target;

		public uint unlock_rate_percent;

		public bool unlocked;

		public long unlocked_at;

		public uint unlock_type;
	}

	[Serializable]
	public class AchievementListPayload : BasePayload
	{
		public uint total_count;

		public uint unlocked_count;

		public AchievementPayload[] items;
	}

	[Serializable]
	public class AchievementMutation
	{
		public string api_name;

		public bool newly_unlocked;

		public uint progress;

		public bool unlocked;

		public long unlocked_at;
	}

	[Serializable]
	public class AchievementMutationPayload : BasePayload
	{
		public AchievementMutation mutation;
	}

	[Serializable]
	public class ErrorPayload : BasePayload
	{
		public string where;
	}

	public static HeyboxUnityClient Instance;

	private const string DllName = "heybox_unity_bridge";

	public const int EVT_INIT = 1;

	public const int EVT_SELF_USER = 2;

	public const int EVT_SESSION_TICKET = 3;

	public const int EVT_REAL_NAME = 4;

	public const int EVT_CONNECTION = 5;

	public const int EVT_ANTI_ADDICTION = 6;

	public const int EVT_OPEN_PAYMENT = 7;

	public const int EVT_ACHIEVEMENT_LIST = 8;

	public const int EVT_ACHIEVEMENT_MUTATION = 9;

	public const int EVT_ERROR = 100;

	public uint AppId = 1200000139u;

	public string SessionIdentify = "unity-identify";

	public string TestAchievementApiName = "ACH_TEST";

	public uint TestAchievementProgress = 1u;

	private static NativeCallback _cbHolder;

	public event Action<SelfUserPayload> OnSelfUser;

	public event Action<SessionTicketPayload> OnSessionTicket;

	public event Action<RealNamePayload> OnRealName;

	public event Action<ConnectionPayload> OnConnection;

	public event Action<AntiAddictionPayload> OnAntiAddiction;

	public event Action<OpenPaymentPayload> OnOpenPayment;

	public event Action<AchievementListPayload> OnAchievementList;

	public event Action<AchievementMutationPayload> OnAchievementMutation;

	public event Action<ErrorPayload> OnError;

	[DllImport("heybox_unity_bridge", CallingConvention = CallingConvention.Cdecl)]
	private static extern int HXU_Init(uint appId);

	[DllImport("heybox_unity_bridge", CallingConvention = CallingConvention.Cdecl)]
	private static extern int HXU_Tick();

	[DllImport("heybox_unity_bridge", CallingConvention = CallingConvention.Cdecl)]
	private static extern int HXU_Shutdown();

	[DllImport("heybox_unity_bridge", CallingConvention = CallingConvention.Cdecl)]
	private static extern void HXU_SetManagedCallback(NativeCallback cb);

	[DllImport("heybox_unity_bridge", CallingConvention = CallingConvention.Cdecl)]
	private static extern int HXU_RequestSelfUser();

	[DllImport("heybox_unity_bridge", CallingConvention = CallingConvention.Cdecl)]
	private static extern int HXU_RequestSessionTicket(IntPtr identifyUtf8);

	[DllImport("heybox_unity_bridge", CallingConvention = CallingConvention.Cdecl)]
	private static extern int HXU_RequestRealNameState();

	[DllImport("heybox_unity_bridge", CallingConvention = CallingConvention.Cdecl)]
	private static extern int HXU_OpenPayment(IntPtr entityOrderIdUtf8);

	[DllImport("heybox_unity_bridge", CallingConvention = CallingConvention.Cdecl)]
	private static extern int HXU_RequestAchievements();

	[DllImport("heybox_unity_bridge", CallingConvention = CallingConvention.Cdecl)]
	private static extern int HXU_UnlockAchievement(IntPtr apiNameUtf8);

	[DllImport("heybox_unity_bridge", CallingConvention = CallingConvention.Cdecl)]
	private static extern int HXU_UpdateAchievementProgress(IntPtr apiNameUtf8, uint progress);

	[DllImport("heybox_unity_bridge", CallingConvention = CallingConvention.Cdecl)]
	private static extern int HXU_SetConnectionCallback(int enable);

	[DllImport("heybox_unity_bridge", CallingConvention = CallingConvention.Cdecl)]
	private static extern int HXU_SetAntiAddictionCallback(int enable);

	[DllImport("heybox_unity_bridge", CallingConvention = CallingConvention.Cdecl)]
	private static extern IntPtr HXU_GetLastError();

	private void Awake()
	{
		Instance = this;
		UnityEngine.Object.DontDestroyOnLoad(this);
		_cbHolder = OnNativeEvent;
		HXU_SetManagedCallback(_cbHolder);
		int num = HXU_Init(AppId);
		if (num != 0)
		{
			Debuger.LogError("HXU_Init failed: " + num + " err=" + GetLastError());
			Application.Quit();
		}
		else
		{
			HXU_SetConnectionCallback(1);
			HXU_SetAntiAddictionCallback(1);
			Debuger.Log("Heybox bridge init ok");
		}
	}

	private void Update()
	{
		int num = HXU_Tick();
		if (num != 0)
		{
			Debuger.LogWarning("HXU_Tick: " + num + " err=" + GetLastError());
		}
	}

	private void OnDestroy()
	{
		HXU_Shutdown();
	}

	public int RequestSelfUser()
	{
		return HXU_RequestSelfUser();
	}

	public int RequestSessionTicket()
	{
		return InvokeWithUtf8(SessionIdentify, HXU_RequestSessionTicket);
	}

	public int RequestRealName()
	{
		return HXU_RequestRealNameState();
	}

	public int OpenPayment(string entityOrderId)
	{
		return InvokeWithUtf8(entityOrderId, HXU_OpenPayment);
	}

	public int RequestAchievements()
	{
		return HXU_RequestAchievements();
	}

	public int UnlockAchievement(string apiName)
	{
		return InvokeWithUtf8(apiName, HXU_UnlockAchievement);
	}

	public int UpdateAchievementProgress(string apiName, uint progress)
	{
		return InvokeWithUtf8(apiName, (IntPtr ptr) => HXU_UpdateAchievementProgress(ptr, progress));
	}

	private static int InvokeWithUtf8(string value, Func<IntPtr, int> nativeCall)
	{
		if (string.IsNullOrEmpty(value))
		{
			return -1;
		}
		byte[] bytes = Encoding.UTF8.GetBytes(value + "\0");
		IntPtr intPtr = Marshal.AllocHGlobal(bytes.Length);
		try
		{
			Marshal.Copy(bytes, 0, intPtr, bytes.Length);
			return nativeCall(intPtr);
		}
		finally
		{
			Marshal.FreeHGlobal(intPtr);
		}
	}

	private static string PtrToStringUtf8(IntPtr ptr)
	{
		if (ptr == IntPtr.Zero)
		{
			return string.Empty;
		}
		return Marshal.PtrToStringUTF8(ptr) ?? string.Empty;
	}

	private void OnNativeEvent(int eventType, IntPtr jsonPtr)
	{
		string text = PtrToStringUtf8(jsonPtr);
		if (string.IsNullOrEmpty(text))
		{
			Debuger.LogWarning("Heybox event with empty payload, type=" + eventType);
			return;
		}
		try
		{
			switch (eventType)
			{
			case 2:
				this.OnSelfUser?.Invoke(JsonMapper.ToObject<SelfUserPayload>(text));
				break;
			case 3:
				this.OnSessionTicket?.Invoke(JsonMapper.ToObject<SessionTicketPayload>(text));
				break;
			case 4:
				this.OnRealName?.Invoke(JsonMapper.ToObject<RealNamePayload>(text));
				break;
			case 5:
				this.OnConnection?.Invoke(JsonMapper.ToObject<ConnectionPayload>(text));
				break;
			case 6:
				this.OnAntiAddiction?.Invoke(JsonMapper.ToObject<AntiAddictionPayload>(text));
				break;
			case 7:
				this.OnOpenPayment?.Invoke(JsonMapper.ToObject<OpenPaymentPayload>(text));
				break;
			case 8:
				this.OnAchievementList?.Invoke(JsonMapper.ToObject<AchievementListPayload>(text));
				break;
			case 9:
				this.OnAchievementMutation?.Invoke(JsonMapper.ToObject<AchievementMutationPayload>(text));
				break;
			case 100:
				this.OnError?.Invoke(JsonMapper.ToObject<ErrorPayload>(text));
				break;
			case 1:
				Debuger.Log("Heybox init event: " + text);
				break;
			default:
				Debuger.Log("Unknown Heybox event type=" + eventType + " json=" + text);
				break;
			}
		}
		catch (Exception ex)
		{
			Debuger.LogError("Parse Heybox event failed. type=" + eventType + " json=" + text + " ex=" + ex.Message);
		}
	}

	private static string GetLastError()
	{
		return PtrToStringUtf8(HXU_GetLastError());
	}

	[ContextMenu("Test RequestSelfUser")]
	private void TestRequestSelfUser()
	{
		Debuger.Log("RequestSelfUser ret=" + RequestSelfUser());
	}

	[ContextMenu("Test RequestSessionTicket")]
	private void TestRequestSessionTicket()
	{
		Debuger.Log("RequestSessionTicket ret=" + RequestSessionTicket());
	}

	[ContextMenu("Test RequestRealName")]
	private void TestRequestRealName()
	{
		Debuger.Log("RequestRealName ret=" + RequestRealName());
	}

	[ContextMenu("Test RequestAchievements")]
	private void TestRequestAchievements()
	{
		Debuger.Log("RequestAchievements ret=" + RequestAchievements());
	}

	[ContextMenu("Test UnlockAchievement")]
	private void TestUnlockAchievement()
	{
		Debuger.Log("UnlockAchievement ret=" + UnlockAchievement(TestAchievementApiName) + " api=" + TestAchievementApiName);
	}

	[ContextMenu("Test UpdateAchievementProgress")]
	private void TestUpdateAchievementProgress()
	{
		int num = UpdateAchievementProgress(TestAchievementApiName, TestAchievementProgress);
		Debuger.Log("UpdateAchievementProgress ret=" + num + " api=" + TestAchievementApiName + " progress=" + TestAchievementProgress);
	}
}
