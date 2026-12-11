using UnityEngine;

namespace SweetPotato;

public static class DebugManager
{
	public static void ExDebugLog(object message)
	{
		if (AppGame.Instance != null && AppGame.Instance.debug && Debuger.EnableLog)
		{
			Debuger.Log(message);
		}
	}

	public static void ExDebugLogFormat(string format, params object[] args)
	{
		if (AppGame.Instance.showBattleLog && AppGame.Instance != null && AppGame.Instance.debug && Debuger.EnableLog)
		{
			Debuger.LogFormat(format, args);
		}
	}

	public static void ExDebugLogErrorFormat(string format, params object[] args)
	{
		if (AppGame.Instance != null && AppGame.Instance.debug && Debuger.EnableLog)
		{
			Debuger.LogErrorFormat(format, args);
		}
	}

	public static void ExDebugLogError(object message)
	{
		if (AppGame.Instance != null && AppGame.Instance.debug && Debuger.EnableLog)
		{
			Debuger.LogError(message);
		}
	}

	public static void ExDebugLogWarningFormat(string format, params object[] args)
	{
		if (AppGame.Instance.showBattleLog && AppGame.Instance != null && AppGame.Instance.debug)
		{
			Debug.LogWarningFormat(format, args);
		}
	}

	public static void ExDebugLogWarning(object message)
	{
		if (AppGame.Instance != null && AppGame.Instance.debug && Debuger.EnableLog)
		{
			Debuger.LogWarning(message);
		}
	}
}
