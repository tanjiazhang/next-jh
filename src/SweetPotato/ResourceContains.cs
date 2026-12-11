using System.Collections.Generic;
using UnityEngine;

namespace SweetPotato;

public class ResourceContains
{
	private RemovableDic<string, AssetObjectRef> m_CommonAssetCache = new RemovableDic<string, AssetObjectRef>();

	public void Update()
	{
		m_CommonAssetCache.IsLock = true;
		foreach (KeyValuePair<string, AssetObjectRef> item in m_CommonAssetCache)
		{
			if (item.Value.TryRelease())
			{
				m_CommonAssetCache.RemoveKey(item.Key);
				ResourceManager.Instance.UnLoadObjectBundle(item.Key, unloadAllLoadedObjects: true);
			}
		}
		m_CommonAssetCache.IsLock = false;
	}

	public AssetObjectRef AddCommonAsset(string sfxname, Object asset)
	{
		if (asset == null || !GameSaving.Instance.IsNoCacheResource)
		{
			return null;
		}
		if (!m_CommonAssetCache.TryGetValue(sfxname, out var value))
		{
			value = AssetObjectRef.CreateObj(asset);
			m_CommonAssetCache.Add(sfxname, value);
			value.Ref();
		}
		else
		{
			value.Ref();
		}
		return value;
	}

	public void RemoveCommonAsset(string sfxname)
	{
		AssetObjectRef value;
		if (!GameSaving.Instance.IsNoCacheResource)
		{
			m_CommonAssetCache.Clear();
		}
		else if (sfxname != null && m_CommonAssetCache.TryGetValue(sfxname, out value))
		{
			value.Del();
		}
	}

	public AssetObjectRef GetAssetObjectRef(string effectName)
	{
		if (string.IsNullOrEmpty(effectName))
		{
			return null;
		}
		AssetObjectRef value = null;
		m_CommonAssetCache.TryGetValue(effectName, out value);
		return value;
	}
}
