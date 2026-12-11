using UnityEngine;

public class Debuger
{
	public static bool EnableLog = false;

	// Custom: 诊断耗时打点开关（普通日志 EnableLog 默认关闭，仅保留关键耗时输出）
	public static bool DiagLog = true;

	public static void DiagFormat(string format, params object[] args)
	{
		if (DiagLog)
		{
			Debug.LogFormat("[DIAG] " + format, args);
		}
	}

	public static void LogFormat(string format, params object[] args)
	{
		if (EnableLog)
		{
			Debug.LogFormat(format, args);
		}
	}

	public static void Log(object message)
	{
		Log(message, null);
	}

	public static void Log(object message, Object context)
	{
		if (EnableLog)
		{
			Debug.Log(message, context);
		}
	}

	public static void LogError(object message)
	{
		LogError(message, null);
	}

	public static void LogError(object message, Object context)
	{
		if (EnableLog)
		{
			Debug.LogError(message, context);
		}
	}

	public static void LogWarning(object message)
	{
		LogWarning(message, null);
	}

	public static void LogWarning(object message, Object context)
	{
		if (EnableLog)
		{
			Debug.LogWarning(message, context);
		}
	}

	public static void LogErrorFormat(string format, params object[] args)
	{
		if (EnableLog)
		{
			Debug.LogErrorFormat(format, args);
		}
	}

	public static void LogWarningFormat(string format, params object[] args)
	{
		if (EnableLog)
		{
			Debug.LogWarningFormat(format, args);
		}
	}
}
