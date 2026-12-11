using System;
using UnityEngine;

namespace AntiAddiction.StandAlone;

public class AntiAddiction : MonoBehaviour
{
	private delegate void AntiAddictionDelegate(int resultCode, string message);

	private static AndroidJavaClass AntiAddictionClass;

	private static bool sdkInited;

	private static Action<int, string> antiAddictionResult;

	public static void init(Action<int, string> onAntiAddictionResult)
	{
		sdkInited = true;
	}

	public static void checkState()
	{
	}

	public static void onResume()
	{
	}

	public static void onStop()
	{
	}

	public static void checkPayLimit(int num)
	{
	}

	public static void paySuccess(int num)
	{
	}

	public static int getUserType()
	{
		return -1;
	}

	public static void setDebug(bool isDebug)
	{
	}
}
