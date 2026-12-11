using System;
using SweetPotato;
using UnityEngine;

public class UnitySingleton<T> where T : MonoBehaviour
{
	private static T _instance;

	internal static Type _myType = typeof(T);

	internal static GameObject _autoCreatePrefab;

	private static int _GlobalInstanceCount = 0;

	private static bool _awakeSingletonCalled = false;

	public static T GetSingleton(bool throwErrorIfNotFound, bool autoCreate)
	{
		if (!_instance)
		{
			UnityEngine.Object obj = UnityEngine.Object.FindObjectOfType(_myType);
			if (!obj)
			{
				if (!autoCreate || !(_autoCreatePrefab != null))
				{
					return null;
				}
				UnityEngine.Object.Instantiate(_autoCreatePrefab).name = _autoCreatePrefab.name;
				obj = UnityEngine.Object.FindObjectOfType(_myType);
				if (!obj)
				{
					DebugManager.ExDebugLogError("Auto created object does not have component " + _myType.Name);
					return null;
				}
			}
			else
			{
				_AwakeSingleton(obj as T);
			}
			_instance = (T)obj;
		}
		return _instance;
	}

	private UnitySingleton()
	{
	}

	internal static void _Awake(T instance)
	{
		_GlobalInstanceCount++;
		if (_GlobalInstanceCount > 1)
		{
			DebugManager.ExDebugLogError("More than one instance of SingletonMonoBehaviour " + typeof(T).Name);
		}
		else
		{
			_instance = instance;
		}
		_AwakeSingleton(instance);
	}

	internal static void _Destroy()
	{
		if (_GlobalInstanceCount > 0)
		{
			_GlobalInstanceCount--;
			if (_GlobalInstanceCount == 0)
			{
				_awakeSingletonCalled = false;
				_instance = null;
			}
		}
	}

	private static void _AwakeSingleton(T instance)
	{
		if (!_awakeSingletonCalled)
		{
			_awakeSingletonCalled = true;
			instance.SendMessage("AwakeSingleton", SendMessageOptions.DontRequireReceiver);
		}
	}
}
