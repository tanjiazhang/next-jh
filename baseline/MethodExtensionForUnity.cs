using System;
using UnityEngine;

public static class MethodExtensionForUnity
{
	public static T GetOrAddComponent<T>(this Component child, bool set_enable = false) where T : Component
	{
		T val = child.GetComponent<T>();
		if (val == null)
		{
			val = child.gameObject.AddComponent<T>();
		}
		Behaviour behaviour = val as Behaviour;
		if (set_enable && behaviour != null)
		{
			behaviour.enabled = true;
		}
		return val;
	}

	public static T GetOrAddComponent<T>(this GameObject go) where T : Component
	{
		T val = go.transform.GetComponent<T>();
		if (val == null)
		{
			val = go.AddComponent<T>();
		}
		Behaviour behaviour = val as Behaviour;
		if (behaviour != null)
		{
			behaviour.enabled = true;
		}
		return val;
	}

	public static void walk(this GameObject o, Action<GameObject> f)
	{
		f(o);
		int childCount = o.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			o.transform.GetChild(i).gameObject.walk(f);
		}
	}
}
