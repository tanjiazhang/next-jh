using System.Collections.Generic;
using SweetPotato;
using Unity.Profiling;

public class CallFunc
{
	public string funcName;

	public int argc;

	public List<AutomatToken> argcs = new List<AutomatToken>();

	public int kwargc;

	public string[] kwargc_names = new string[16];

	public List<AutomatToken> kwargcs = new List<AutomatToken>();

	public bool GetToken(int idx, ref AutomatToken tok)
	{
		if (idx >= 0 && idx < argcs.Count)
		{
			tok = argcs[idx];
			return true;
		}
		return false;
	}

	public bool GetToken(string name, ref AutomatToken tok)
	{
		for (int i = 0; i < kwargcs.Count; i++)
		{
			if (name == funcName)
			{
				tok = kwargcs[i];
				return true;
			}
		}
		return false;
	}

	public float GetNumber(int idx)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (GetToken(idx, ref tok))
		{
			return tok.number;
		}
		return 0f;
	}

	public float GetNumber(string name)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (GetToken(name, ref tok))
		{
			return tok.number;
		}
		return 0f;
	}

	public float GetNumber(int idx, float defaultvalue)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (GetToken(idx, ref tok))
		{
			return tok.number;
		}
		return defaultvalue;
	}

	public float GetNumber(string name, float defaultvalue)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (GetToken(name, ref tok))
		{
			return tok.number;
		}
		return defaultvalue;
	}

	public string GetString(int idx)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (GetToken(idx, ref tok))
		{
			return tok.str;
		}
		return null;
	}

	public string GetString(string name)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (GetToken(name, ref tok))
		{
			return tok.str;
		}
		return null;
	}

	public string GetString(int idx, string defaultvalue)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (GetToken(idx, ref tok))
		{
			return tok.str;
		}
		return defaultvalue;
	}

	public string GetString(string name, string defaultvalue)
	{
		AutomatToken tok = new AutomatToken(AutomatToken.Token.INVALID);
		if (GetToken(name, ref tok))
		{
			return tok.str;
		}
		return defaultvalue;
	}

	public void Clear()
	{
		funcName = "";
		argc = 0;
		kwargc = 0;
		kwargcs.Clear();
		argcs.Clear();
	}

	public bool Execute(AutomatScript automat)
	{
		AutomatManager.HandlerExeFunc value = null;
		AutomatManager.handlerMap.TryGetValue(funcName, out value);
		ProfilerMarker profilerMarker = new ProfilerMarker(funcName);
		if (value != null)
		{
			using (profilerMarker.Auto())
			{
				return value(automat, this);
			}
		}
		DebugManager.ExDebugLog("Script function Not find:" + funcName);
		return false;
	}
}
