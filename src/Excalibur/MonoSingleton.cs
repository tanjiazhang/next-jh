using UnityEngine;

namespace Excalibur;

public class MonoSingleton<T> : MonoBehaviour where T : MonoSingleton<T>, new()
{
	private static T _instance;

	public static T Instance => _instance;

	protected virtual void Awake()
	{
		if (_instance == null)
		{
			_instance = this as T;
		}
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	public static bool InstanceInitialized()
	{
		return _instance != null;
	}
}
