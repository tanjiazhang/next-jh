using System;
using System.Collections;
using System.Collections.Generic;
using SweetPotato;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ResourceCollectionHashSet
{
	public HashSet<ResourceInstanceId> material = new HashSet<ResourceInstanceId>();

	public HashSet<ResourceInstanceId> textures = new HashSet<ResourceInstanceId>();

	public HashSet<ResourceInstanceId> meshes = new HashSet<ResourceInstanceId>();

	public Dictionary<string, AssetBundleResourceDescription> m_AssetBundleResourceDescription = new Dictionary<string, AssetBundleResourceDescription>();

	private List<AssetBundleRequest> requests = new List<AssetBundleRequest>();

	public static bool isDebugRes => false;

	public AssetBundle SceneAssetBundle { get; set; }

	public void Clear()
	{
		material.Clear();
		textures.Clear();
		meshes.Clear();
	}

	public void Collect(List<LoadConfig> loadConfigs)
	{
		Clear();
		for (int i = 0; i < loadConfigs.Count; i++)
		{
			LoadConfig loadConfig = loadConfigs[i];
			string name = loadConfig.m_Name;
			if (!loadConfig.m_Load)
			{
				continue;
			}
			if (!m_AssetBundleResourceDescription.TryGetValue(name, out var value))
			{
				value = ResourceManager.Instance.GetLoadedBundle("Scene/scene_resext")?.LoadAsset<AssetBundleResourceDescription>($"Scene_All_{name}.asset");
				if (value != null)
				{
					m_AssetBundleResourceDescription.Add(name, value);
				}
			}
			if (value == null)
			{
				continue;
			}
			List<ResourceDescription> resourceDescriptions = value.m_ResourceDescriptions;
			if (resourceDescriptions == null || resourceDescriptions.Count == 0)
			{
				continue;
			}
			foreach (ResourceInstanceId material in resourceDescriptions[0].materials)
			{
				this.material.Add(material);
			}
			foreach (ResourceInstanceId texture in resourceDescriptions[0].textures)
			{
				textures.Add(texture);
			}
			foreach (ResourceInstanceId mesh in resourceDescriptions[0].meshes)
			{
				meshes.Add(mesh);
			}
		}
	}

	private ResourceDescription GetSceneResourceDescription(string sceneName)
	{
		if (m_AssetBundleResourceDescription != null && m_AssetBundleResourceDescription.TryGetValue(sceneName, out var value))
		{
			List<ResourceDescription> resourceDescriptions = value.m_ResourceDescriptions;
			if (resourceDescriptions != null && resourceDescriptions.Count >= 0)
			{
				return resourceDescriptions[0];
			}
		}
		return null;
	}

	public IEnumerator ResolveResource()
	{
		requests.Clear();
		foreach (ResourceInstanceId texture in textures)
		{
			if (!AssetObjectRef.HasSceneResourceAsset(texture.instanceId))
			{
				requests.Add(SceneAssetBundle.LoadAssetAsync<Texture>(texture.name));
			}
		}
		yield return null;
		foreach (ResourceInstanceId item2 in material)
		{
			if (!AssetObjectRef.HasSceneResourceAsset(item2.instanceId))
			{
				requests.Add(SceneAssetBundle.LoadAssetAsync<Material>(item2.name));
			}
		}
		yield return null;
		foreach (ResourceInstanceId mesh in meshes)
		{
			if (!AssetObjectRef.HasSceneResourceAsset(mesh.instanceId))
			{
				requests.Add(SceneAssetBundle.LoadAssetAsync<Mesh>(mesh.name));
			}
		}
		MySceneManager.Instance.m_SceneLoadingCountAll += requests.Count;
		MySceneManager.Instance.m_SceneLoadingCount = MySceneManager.Instance.m_SceneLoadingCountAll;
		foreach (AssetBundleRequest item in requests)
		{
			while (!item.isDone)
			{
				yield return null;
			}
			MySceneManager.Instance.m_SceneLoadingCount--;
		}
	}

	public void RemoveResource(string sceneName)
	{
		if (!GameSaving.Instance.IsNoCacheResource || sceneName.Contains("terrain"))
		{
			return;
		}
		ResourceDescription sceneResourceDescription = GetSceneResourceDescription(sceneName);
		if (sceneResourceDescription == null)
		{
			return;
		}
		foreach (ResourceInstanceId material in sceneResourceDescription.materials)
		{
			if (isDebugRes)
			{
				Debug.Log("1111  Material Scene Remove : " + sceneName + " " + material.name);
			}
			AssetObjectRef.RemoveGlobalAssetScene(material.instanceId);
		}
		foreach (ResourceInstanceId texture in sceneResourceDescription.textures)
		{
			if (isDebugRes)
			{
				Debug.Log("1111 Texture Scene Remove : " + sceneName + " " + texture.name + " " + texture.instanceId);
			}
			AssetObjectRef.RemoveGlobalAssetScene(texture.instanceId);
		}
		foreach (ResourceInstanceId mesh in sceneResourceDescription.meshes)
		{
			if (isDebugRes)
			{
				Debug.Log("1111 Mesh Scene Remove : " + sceneName + " " + mesh.name + " " + mesh.instanceId);
			}
			AssetObjectRef.RemoveGlobalAssetScene(mesh.instanceId);
		}
		m_AssetBundleResourceDescription.TryGetValue(sceneName, out var value);
		Resources.UnloadAsset(value);
		m_AssetBundleResourceDescription.Remove(sceneName);
	}

	private void GrabSceneResource<T>(List<ResourceInstanceId> objRefList, AssetBundle assetBundle, string sceneName) where T : UnityEngine.Object
	{
		for (int i = 0; i < objRefList.Count; i++)
		{
			ResourceInstanceId resourceInstanceId = objRefList[i];
			if (isDebugRes)
			{
				Debug.Log("1111 Grab : " + sceneName + " " + resourceInstanceId.name);
			}
			if (!AssetObjectRef.GrabGlobalAssetScene(resourceInstanceId.instanceId))
			{
				UnityEngine.Object obj = assetBundle.LoadAsset<T>(resourceInstanceId.name);
				resourceInstanceId.Object = new WeakReference<UnityEngine.Object>(obj);
				if (obj != null)
				{
					AssetObjectRef.AddGlobalAssetScene(resourceInstanceId.instanceId, obj);
				}
			}
		}
	}

	public void GrabSceneResource(Scene scene)
	{
		if (GameSaving.Instance.IsNoCacheResource && !scene.name.Contains("terrain"))
		{
			AssetBundle loadedBundle = ResourceManager.Instance.GetLoadedBundle("Scene/scene_resext");
			string name = scene.name;
			ResourceDescription sceneResourceDescription = GetSceneResourceDescription(name);
			if (sceneResourceDescription != null && loadedBundle != null)
			{
				GrabSceneResource<Texture>(sceneResourceDescription.textures, loadedBundle, name);
				GrabSceneResource<Material>(sceneResourceDescription.materials, loadedBundle, name);
				GrabSceneResource<Mesh>(sceneResourceDescription.meshes, loadedBundle, name);
			}
		}
	}
}
