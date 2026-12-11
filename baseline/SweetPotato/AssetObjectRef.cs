using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class AssetObjectRef
{
	private static Dictionary<string, AssetObjectRef> resourceAssetDir = new Dictionary<string, AssetObjectRef>();

	private static Dictionary<int, AssetObjectRef> RawResourceAssetDir = new Dictionary<int, AssetObjectRef>();

	private static ObjectPoolBase<AssetObjectRef> AssetObjectRefPool = new ObjectPoolBase<AssetObjectRef>(() => new AssetObjectRef(), null, null);

	private static Dictionary<int, AssetObjectRef> SceneResourceAssetDir = new Dictionary<int, AssetObjectRef>();

	private UnityEngine.Object obj;

	private int nCount;

	private float nTime;

	public int Count => nCount;

	public AssetObjectRef()
	{
	}

	public static AssetObjectRef CreateObj(UnityEngine.Object obj)
	{
		AssetObjectRef assetObjectRef = AssetObjectRefPool.CreateObj();
		assetObjectRef.Grab(obj);
		return assetObjectRef;
	}

	public static void FreeObj(AssetObjectRef assetRef)
	{
		assetRef.obj = null;
		assetRef.nCount = 0;
		assetRef.nTime = 0f;
		AssetObjectRefPool.FreeObj(assetRef);
	}

	public AssetObjectRef(UnityEngine.Object obj)
	{
		Grab(obj);
	}

	public virtual void Grab(string path)
	{
	}

	public virtual void Grab(UnityEngine.Object obj)
	{
		this.obj = obj;
		nTime = Time.realtimeSinceStartup;
	}

	public UnityEngine.Object Ref()
	{
		nCount++;
		nTime = 0f;
		return obj;
	}

	public virtual void Release()
	{
		if (!(obj == null) && (obj is AnimationClip || obj is AudioClip || obj is Sprite || (GameSaving.Instance.IsNoCacheResource && obj as GameObject == null)))
		{
			if (ResourceCollectionHashSet.isDebugRes)
			{
				Debug.Log("UnLoad Asset: " + obj.name + " " + obj.GetInstanceID());
			}
			Resources.UnloadAsset(obj);
			FreeObj(this);
		}
	}

	public bool TryRelease(bool isIgnoreCheckTime = false)
	{
		if (nCount > 0)
		{
			return false;
		}
		if (isIgnoreCheckTime || (double)(Time.realtimeSinceStartup - nTime) > 5.0)
		{
			Release();
			return true;
		}
		return false;
	}

	public void Del()
	{
		nCount--;
		if (nCount <= 0)
		{
			nTime = Time.realtimeSinceStartup;
		}
	}

	public UnityEngine.Object RawObject()
	{
		return obj;
	}

	public static bool HasSceneResourceAsset(int hasCode)
	{
		return SceneResourceAssetDir.ContainsKey(hasCode);
	}

	public static UnityEngine.Object GrabGlobalAsset<T>(string path, UnityEngine.Object rawObject) where T : AssetObjectRef
	{
		if (string.IsNullOrEmpty(path))
		{
			return null;
		}
		AssetObjectRef value = null;
		if (resourceAssetDir.TryGetValue(path, out value))
		{
			value.Ref();
			return value.RawObject();
		}
		value = (T)Activator.CreateInstance(typeof(T));
		if (rawObject == null)
		{
			value.Grab(path);
		}
		else
		{
			value.Grab(rawObject);
		}
		if (value.RawObject() == null)
		{
			return null;
		}
		value.Ref();
		resourceAssetDir.Add(path, value);
		return value.RawObject();
	}

	public static void RemoveGlobalAsset(SoftAssetObjectPath softAssetObjectPath)
	{
		if (softAssetObjectPath == null || string.IsNullOrEmpty(softAssetObjectPath.objPath))
		{
			return;
		}
		AssetObjectRef value = null;
		if (resourceAssetDir.TryGetValue(softAssetObjectPath.objPath, out value))
		{
			value.Del();
			if (value.TryRelease(isIgnoreCheckTime: true))
			{
				resourceAssetDir.Remove(softAssetObjectPath.objPath);
			}
		}
	}

	public static void GrabGlobalAsset<T>(UnityEngine.Object obj) where T : AssetObjectRef
	{
		if (!(obj == null))
		{
			AssetObjectRef value = null;
			if (RawResourceAssetDir.TryGetValue(obj.GetInstanceID(), out value))
			{
				value.Ref();
				return;
			}
			value = (T)Activator.CreateInstance(typeof(T));
			value.Grab(obj);
			value.Ref();
			RawResourceAssetDir.Add(obj.GetInstanceID(), value);
		}
	}

	public static void RemoveGlobalAsset(UnityEngine.Object obj)
	{
		if (obj == null)
		{
			return;
		}
		AssetObjectRef value = null;
		if (RawResourceAssetDir.TryGetValue(obj.GetInstanceID(), out value))
		{
			_ = obj.name;
			int instanceID = obj.GetInstanceID();
			value.Del();
			if (value.TryRelease(isIgnoreCheckTime: true))
			{
				RawResourceAssetDir.Remove(instanceID);
			}
		}
	}

	public static bool GrabGlobalAssetScene(int instanceId)
	{
		if (SceneResourceAssetDir.TryGetValue(instanceId, out var value))
		{
			value.Ref();
			return true;
		}
		return false;
	}

	public static void AddGlobalAssetScene(int instanceId, UnityEngine.Object obj)
	{
		AssetObjectRef assetObjectRef = CreateObj(obj);
		assetObjectRef.Ref();
		SceneResourceAssetDir.Add(instanceId, assetObjectRef);
	}

	public static void RemoveGlobalAssetScene(int instanceId)
	{
		if (SceneResourceAssetDir.TryGetValue(instanceId, out var value))
		{
			value.Del();
			if (value.TryRelease(isIgnoreCheckTime: true))
			{
				SceneResourceAssetDir.Remove(instanceId);
			}
		}
	}
}
