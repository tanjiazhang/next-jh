using SweetPotato;
using UnityEngine;

public static class ViewHelper
{
	public static Transform FindChildCustom(this Transform parent, string childName)
	{
		if (parent == null)
		{
			return null;
		}
		Transform transform = parent.Find(childName);
		if (transform != null)
		{
			return transform;
		}
		for (int i = 0; i < parent.childCount; i++)
		{
			transform = parent.GetChild(i).FindChildCustom(childName);
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}

	public static T FindChildCustom<T>(this Transform parent, string childName) where T : Component
	{
		Transform transform = parent.FindChildCustom(childName);
		if (transform == null)
		{
			return null;
		}
		return transform.GetComponent<T>();
	}

	public static T FindChildCustom<T>(this Transform parent) where T : Component
	{
		T component = parent.GetComponent<T>();
		if (component != null)
		{
			return component;
		}
		for (int i = 0; i < parent.childCount; i++)
		{
			component = parent.GetChild(i).FindChildCustom<T>();
			if (component != null)
			{
				return component;
			}
		}
		return null;
	}

	public static GameObject InstantiateChild(this GameObject parent, int index)
	{
		if (parent == null)
		{
			return null;
		}
		if (parent.transform.childCount <= 0)
		{
			DebugManager.ExDebugLogError(parent.name + "没有子物体");
			return null;
		}
		return ((index >= parent.transform.childCount - 1) ? Object.Instantiate(parent.transform.GetChild(0).gameObject, parent.transform).transform : parent.transform.GetChild(index + 1)).gameObject;
	}
}
