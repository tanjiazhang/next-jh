using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using UnityEngine;

public class LegionZoneGameSDK : MonoBehaviour
{
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate bool DJZZ_AuditDelegate();

	private IntPtr legionZoneDLLHandle;

	private static readonly object lockVerify = new object();

	private const string SignatureName = "LENOVO";

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern IntPtr LoadLibrary(string dllPath);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool FreeLibrary(IntPtr hModule);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern IntPtr GetProcAddress(IntPtr hModule, string procName);

	private void Awake()
	{
		Debug.Log("LegionZoneGameSDK Awake");
		if (!VerifySignature(GetLegionZoneDllPath()))
		{
			Debug.LogError("DJZZ SDK 签名验证失败！请确保 DLL 文件具有合法的联想签名。");
			Application.Quit();
		}
		else
		{
			Debug.Log("DJZZ SDK 签名验证成功！");
		}
	}

	private void Start()
	{
		InitSDK();
		DJZZ_Audit();
	}

	private void OnDestroy()
	{
		UnloadDll(legionZoneDLLHandle);
		legionZoneDLLHandle = IntPtr.Zero;
	}

	private IntPtr LoadDll(string dllPath)
	{
		IntPtr intPtr = LoadLibrary(dllPath);
		if (intPtr == IntPtr.Zero)
		{
			int lastWin32Error = Marshal.GetLastWin32Error();
			throw new Exception($"无法加载 Legion Zone DLL: {dllPath}, 错误代码: {lastWin32Error}");
		}
		return intPtr;
	}

	private void UnloadDll(IntPtr dllHandle)
	{
		if (dllHandle != IntPtr.Zero)
		{
			FreeLibrary(dllHandle);
		}
	}

	private T GetFunctionDelegate<T>(IntPtr dllHandle, string functionName) where T : Delegate
	{
		IntPtr procAddress = GetProcAddress(dllHandle, functionName);
		if (procAddress == IntPtr.Zero)
		{
			int lastWin32Error = Marshal.GetLastWin32Error();
			throw new Exception($"无法找到函数 {functionName} 在 Legion Zone DLL中, 错误代码: {lastWin32Error}");
		}
		return Marshal.GetDelegateForFunctionPointer<T>(procAddress);
	}

	private void Update()
	{
	}

	private string GetLegionZoneDllPath()
	{
		return Path.GetFullPath(Path.Combine(Application.dataPath, "Plugins/x86_64/DJZZSDK.dll"));
	}

	private bool VerifySignature(string fileName)
	{
		lock (lockVerify)
		{
			try
			{
				if (string.IsNullOrEmpty(fileName) || !File.Exists(fileName))
				{
					return false;
				}
				string nameInfo = new X509Certificate2(fileName).GetNameInfo(X509NameType.SimpleName, forIssuer: false);
				if (string.IsNullOrEmpty(nameInfo) || nameInfo.ToUpper().IndexOf("LENOVO") < 0)
				{
					Debug.LogError("[VerifySignature] [Verify] 签名无效：file_name = " + fileName + " \t file_signature = " + nameInfo);
					return false;
				}
				Debug.Log("[VerifySignature] [Verify] 签名有效：file_name = " + fileName + " \t file_signature = " + nameInfo);
				return true;
			}
			catch (CryptographicException ex)
			{
				Debug.LogError("[VerifySignature] [Verify] 无签名：file_name = " + fileName + " \t ce = " + ex.Message);
				return false;
			}
			catch (Exception ex2)
			{
				Debug.LogError("[VerifySignature] [Verify] 验证签名异常：file_name = " + fileName + " \t ex = " + ex2.Message);
				return false;
			}
		}
	}

	private void InitSDK()
	{
		try
		{
			string legionZoneDllPath = GetLegionZoneDllPath();
			legionZoneDLLHandle = LoadLibrary(legionZoneDllPath);
			if (legionZoneDLLHandle == IntPtr.Zero)
			{
				int lastWin32Error = Marshal.GetLastWin32Error();
				Debug.LogError($"无法加载 Legion Zone DLL: {legionZoneDllPath}, 错误代码: {lastWin32Error}");
				Application.Quit();
			}
			else
			{
				Debug.Log("Legion Zone DLL 已加载: " + legionZoneDllPath);
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("加载 Legion Zone DLL失败： " + ex.Message);
			Debug.LogError("加载 Legion Zone DLL失败: " + ex.Message);
			throw;
		}
	}

	private void DJZZ_Audit()
	{
		try
		{
			DJZZ_AuditDelegate functionDelegate = GetFunctionDelegate<DJZZ_AuditDelegate>(legionZoneDLLHandle, "DJZZ_Audit");
			if (functionDelegate == null)
			{
				Debug.LogError("无法获取 DJZZ_Audit 函数地址");
				Application.Quit();
			}
			else if (!functionDelegate())
			{
				Debug.LogError("Legion Zone Game SDK: The boot mode is not right!");
				UnloadDll(legionZoneDLLHandle);
				Application.Quit();
			}
			else
			{
				Debug.Log("调用 DJZZ_Audit 成功");
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("调用 DJZZ_Audit 失败： " + ex.Message);
			Debug.LogError("调用 DJZZ_Audit 失败: " + ex.Message);
		}
	}
}
