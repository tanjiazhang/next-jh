using System.Collections.Generic;
using UnityEngine;

public class ObjectPool
{
	private static ObjectPool mInstance = new ObjectPool();

	private List<ObjectSlot> m_ObjectContainer = new List<ObjectSlot>();

	public static ObjectPool Instance => mInstance;

	public GameObject GetGameObject(GameObject prefab)
	{
		for (int i = 0; i < m_ObjectContainer.Count; i++)
		{
			if (m_ObjectContainer[i].m_Obj != null && m_ObjectContainer[i].m_Obj.name == prefab.name)
			{
				return m_ObjectContainer[i].m_Obj;
			}
		}
		return null;
	}

	private static ObjectSlot FindGameObjectInPool(List<ObjectSlot> pools, GameObject prefab)
	{
		for (int i = 0; i < pools.Count; i++)
		{
			if (pools[i].m_Obj != null && pools[i].m_Obj.GetInstanceID() == prefab.GetInstanceID() && pools[i].m_UnUse)
			{
				pools[i].m_UnUse = false;
				return pools[i];
			}
		}
		return null;
	}

	private GameObject Real_Create(List<ObjectSlot> pools, GameObject prefab, Vector3 position, Quaternion rotation)
	{
		if (prefab == null)
		{
			return null;
		}
		ObjectSlot objectSlot = FindGameObjectInPool(pools, prefab);
		if (objectSlot != null)
		{
			objectSlot.m_Obj.transform.position = position;
			objectSlot.m_Obj.transform.rotation = rotation;
			objectSlot.m_Obj.SetActive(value: true);
			return objectSlot.m_Obj;
		}
		GameObject gameObject = Object.Instantiate(prefab, position, rotation);
		gameObject.SetActive(value: true);
		gameObject.name = prefab.name;
		ObjectSlot objectSlot2 = new ObjectSlot();
		objectSlot2.m_Obj = gameObject;
		pools.Add(objectSlot2);
		return gameObject;
	}

	public GameObject CreateObject(GameObject prefab, Vector3 position, Quaternion rotation)
	{
		if (prefab == null)
		{
			return null;
		}
		return Real_Create(m_ObjectContainer, prefab, position, rotation);
	}

	public GameObject PreCreateObject(GameObject prefab, Vector3 pp)
	{
		if (prefab != null)
		{
			GameObject gameObject = Object.Instantiate(prefab, pp, Quaternion.identity);
			gameObject.name = prefab.name;
			ObjectSlot objectSlot = new ObjectSlot();
			objectSlot.m_Obj = gameObject;
			gameObject.SetActive(value: false);
			m_ObjectContainer.Add(objectSlot);
			return gameObject;
		}
		return null;
	}

	public bool DestroyObject(GameObject gobj)
	{
		return DestroyObject(gobj, imm: true);
	}

	public bool DestroyObject(GameObject gobj, bool imm)
	{
		Object.Destroy(gobj);
		return true;
	}

	public void DestroyAllObject()
	{
		for (int i = 0; i < m_ObjectContainer.Count; i++)
		{
			if (m_ObjectContainer[i].m_Obj != null)
			{
				Object.Destroy(m_ObjectContainer[i].m_Obj);
				m_ObjectContainer[i].m_Obj = null;
			}
		}
		m_ObjectContainer.Clear();
	}

	public void ClearAllObject()
	{
		m_ObjectContainer.Clear();
	}

	public GameObject GetLocatableObject(ulong objGuid)
	{
		return null;
	}
}
