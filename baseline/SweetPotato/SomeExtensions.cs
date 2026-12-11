using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public static class SomeExtensions
{
	public static Transform FindRecursively(Transform parent, string objectname)
	{
		Transform transform = parent.Find(objectname);
		if (transform != null)
		{
			return transform;
		}
		for (int i = 0; i < parent.childCount; i++)
		{
			transform = FindRecursively(parent.GetChild(i), objectname);
			if (transform != null)
			{
				return transform;
			}
		}
		return transform;
	}

	public static Transform FindChildRecursively(this Transform transform, string objectname)
	{
		Transform transform2 = transform.Find(objectname);
		if (transform2 != null)
		{
			return transform2;
		}
		for (int i = 0; i < transform.childCount; i++)
		{
			transform2 = transform.GetChild(i).FindChildRecursively(objectname);
			if (transform2 != null)
			{
				return transform2;
			}
		}
		return transform2;
	}

	public static Transform FindChildRecursivelyStack(this Transform transform, string objectname, int stack)
	{
		stack--;
		Transform transform2 = transform.Find(objectname);
		if (transform2 != null)
		{
			return transform2;
		}
		transform2 = transform.Find(objectname + "(Clone)");
		if (transform2 != null)
		{
			return transform2;
		}
		if (stack <= 0)
		{
			return null;
		}
		for (int i = 0; i < transform.childCount; i++)
		{
			transform2 = transform.GetChild(i).FindChildRecursivelyStack(objectname, stack);
			if (transform2 != null)
			{
				return transform2;
			}
		}
		return transform2;
	}

	public static GameObject FindChildGameObjectRecursively(this Transform transform, string objectname)
	{
		Transform transform2 = transform.FindChildRecursively(objectname);
		if (transform2 != null)
		{
			return transform2.gameObject;
		}
		return null;
	}

	public static T GetChildComponentRecursively<T>(this Transform transform, string objectname) where T : Component
	{
		Transform transform2 = transform.FindChildRecursively(objectname);
		if (transform2 != null)
		{
			return transform2.GetComponent<T>();
		}
		return null;
	}

	public static T AddChildComponentRecursively<T>(this Transform transform, string objectname, out T component) where T : Component
	{
		try
		{
			GameObject gameObject = transform.FindChildGameObjectRecursively(objectname);
			T component2 = gameObject.GetComponent<T>();
			component = component2 ?? gameObject.AddComponent<T>();
			return component;
		}
		catch (NullReferenceException)
		{
			throw;
		}
	}

	public static T AddChildComponentRecursively<T>(this Transform transform, string objectname) where T : Component
	{
		try
		{
			GameObject gameObject = transform.FindChildGameObjectRecursively(objectname);
			return gameObject.GetComponent<T>() ?? gameObject.AddComponent<T>();
		}
		catch (NullReferenceException)
		{
			throw;
		}
	}

	public static T AddChildComponentRecursively<T>(this GameObject gameObject, string objectname, out T component) where T : Component
	{
		try
		{
			gameObject.transform.AddChildComponentRecursively<T>(objectname, out component);
			return component;
		}
		catch (NullReferenceException)
		{
			throw;
		}
	}

	public static T AddChildComponentRecursively<T>(this GameObject gameObject, string objectname) where T : Component
	{
		try
		{
			return gameObject.transform.AddChildComponentRecursively<T>(objectname);
		}
		catch (NullReferenceException)
		{
			throw;
		}
	}

	public static T AddComponentSelf<T>(this GameObject gameObject) where T : Component
	{
		return gameObject.GetComponent<T>() ?? gameObject.AddComponent<T>();
	}

	public static T AddComponentSelf<T>(this GameObject gameObject, out T component) where T : Component
	{
		component = gameObject.AddComponentSelf<T>();
		return component;
	}

	public static T AddComponentSelf<T>(this Transform transform) where T : Component
	{
		return transform.gameObject.AddComponentSelf<T>();
	}

	public static T AddComponentSelf<T>(this Transform transform, out T component) where T : Component
	{
		component = transform.AddComponentSelf<T>();
		return component;
	}

	public static void SetActivate<T>(this T component, bool active) where T : Component
	{
		if (!(component == null) && component.gameObject.activeSelf != active)
		{
			component.gameObject.SetActivate(active);
		}
	}

	public static void SetActivate(this GameObject gameObject, bool active)
	{
		if (!(gameObject == null) && gameObject.activeSelf != active)
		{
			gameObject.SetActive(active);
		}
	}

	public static void SetText(this Text text, string content)
	{
		if (text.text != content)
		{
			text.text = content;
		}
	}

	public static void BubbleSort<T>(this IList<T> list, Func<T, T, bool> action)
	{
		for (int i = 0; i < list.Count - 1; i++)
		{
			for (int j = 0; j < list.Count - i - 1; j++)
			{
				if (action(list[j], list[j + 1]))
				{
					T value = list[j];
					list[j] = list[j + 1];
					list[j + 1] = value;
				}
			}
		}
	}
}
