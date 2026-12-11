using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TestSceneBundle : MonoBehaviour
{
	public bool loadArt6 = true;

	public string bundlename;

	public string scenename;

	private void Start()
	{
		Object.DontDestroyOnLoad(this);
		AssetBundle.LoadFromFile(Path.Combine(Application.streamingAssetsPath, "Scene/scene_terrainext.assetbundle"));
	}

	private void Update()
	{
	}

	private void LoadAssetBundle1()
	{
		AssetBundle.LoadFromFile(Path.Combine(Application.streamingAssetsPath, "Scene/" + bundlename + ".assetbundle"));
		SceneManager.LoadSceneAsync(scenename);
	}

	private void LoadAssetBundle()
	{
		AssetBundle.LoadFromFile(Path.Combine(Application.streamingAssetsPath, "Scene/art_6_world_n.assetbundle"));
		AssetBundle.LoadFromFile(Path.Combine(Application.streamingAssetsPath, "Scene/art_6_world.assetbundle"));
		AssetBundle.LoadFromFile(Path.Combine(Application.streamingAssetsPath, "Scene/art_6_world_1406.assetbundle"));
		SceneManager.LoadSceneAsync("art_6_world");
		SceneManager.LoadSceneAsync("art_6_world_1406", LoadSceneMode.Additive);
	}

	private void RefreshShader()
	{
		foreach (Material item in GetAllScenceMaterial())
		{
			item.shader = Shader.Find(item.shader.name);
		}
	}

	private HashSet<Material> GetAllScenceMaterial()
	{
		HashSet<Material> hashSet = new HashSet<Material>();
		foreach (GameObject item2 in GetAllSceneGameObject())
		{
			Renderer component = item2.GetComponent<Renderer>();
			if (component != null)
			{
				Material[] sharedMaterials = component.sharedMaterials;
				foreach (Material item in sharedMaterials)
				{
					hashSet.Add(item);
				}
			}
		}
		return hashSet;
	}

	private List<GameObject> GetAllSceneGameObject()
	{
		List<GameObject> list = new List<GameObject>();
		Scene[] allScenes = SceneManager.GetAllScenes();
		for (int i = 0; i < allScenes.Length; i++)
		{
			GameObject[] rootGameObjects = allScenes[i].GetRootGameObjects();
			for (int j = 0; j < rootGameObjects.Length; j++)
			{
				Transform[] componentsInChildren = rootGameObjects[j].transform.GetComponentsInChildren<Transform>(includeInactive: true);
				foreach (Transform transform in componentsInChildren)
				{
					list.Add(transform.gameObject);
				}
			}
		}
		return list;
	}
}
