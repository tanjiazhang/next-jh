using System.Collections.Generic;
using UnityEngine;

namespace Excalibur;

public class ObjectPool
{
	private Queue<GameObject> _pool;

	private GameObject _prefab;

	private Transform _root;

	public ObjectPool(Transform trans, GameObject prefab)
	{
		_root = trans;
		_prefab = prefab;
		_pool = new Queue<GameObject>();
	}

	public GameObject Get()
	{
		if (_pool.Count > 0)
		{
			return _pool.Dequeue();
		}
		return Object.Instantiate(_prefab);
	}

	public void Push(GameObject go)
	{
		if (!(go == null))
		{
			go.transform.SetParent(_root);
			go.SetActive(value: false);
			_pool.Enqueue(go);
		}
	}

	public void Clear()
	{
		foreach (GameObject item in _pool)
		{
			Object.Destroy(item);
		}
		_pool.Clear();
	}
}
