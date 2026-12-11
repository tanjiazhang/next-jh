using System.Collections.Generic;
using UnityEngine;
using VisualDesignCafe.Rendering.Nature;

public class RefreshShaderHDRP : MonoBehaviour
{
	private void Start()
	{
		ReplaceShader();
	}

	private void Update()
	{
	}

	private void ReplaceShader()
	{
		foreach (Material item2 in GetAllScenceMaterial())
		{
			if (!(item2 == null) && !(item2.shader == null))
			{
				item2.shader = Shader.Find(item2.shader.name);
			}
		}
		Terrain terrain = GetTerrain();
		if (!(terrain != null))
		{
			return;
		}
		HashSet<Material> hashSet = new HashSet<Material>();
		DetailPrototype[] detailPrototypes = terrain.terrainData.detailPrototypes;
		foreach (DetailPrototype detailPrototype in detailPrototypes)
		{
			if (detailPrototype.prototype == null)
			{
				continue;
			}
			Transform[] componentsInChildren = detailPrototype.prototype.GetComponentsInChildren<Transform>(includeInactive: true);
			for (int j = 0; j < componentsInChildren.Length; j++)
			{
				Renderer component = componentsInChildren[j].GetComponent<Renderer>();
				if (component != null)
				{
					Material[] sharedMaterials = component.sharedMaterials;
					foreach (Material item in sharedMaterials)
					{
						hashSet.Add(item);
					}
				}
			}
		}
		foreach (Material item3 in hashSet)
		{
			if (!(item3 == null) && !(item3.shader == null))
			{
				item3.shader = Shader.Find(item3.shader.name);
			}
		}
		NatureRenderer component2 = terrain.GetComponent<NatureRenderer>();
		if (component2 != null)
		{
			component2.enabled = false;
			component2.enabled = true;
		}
	}

	private HashSet<Material> GetAllScenceMaterial()
	{
		HashSet<Material> hashSet = new HashSet<Material>();
		foreach (GameObject item2 in GetSceneGameObject())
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

	private List<GameObject> GetSceneGameObject()
	{
		List<GameObject> list = new List<GameObject>();
		GameObject[] rootGameObjects = base.gameObject.scene.GetRootGameObjects();
		for (int i = 0; i < rootGameObjects.Length; i++)
		{
			Transform[] componentsInChildren = rootGameObjects[i].transform.GetComponentsInChildren<Transform>(includeInactive: true);
			foreach (Transform transform in componentsInChildren)
			{
				list.Add(transform.gameObject);
			}
		}
		return list;
	}

	private Terrain GetTerrain()
	{
		GameObject[] rootGameObjects = base.gameObject.scene.GetRootGameObjects();
		for (int i = 0; i < rootGameObjects.Length; i++)
		{
			Transform[] componentsInChildren = rootGameObjects[i].transform.GetComponentsInChildren<Transform>(includeInactive: true);
			foreach (Transform transform in componentsInChildren)
			{
				if (transform.gameObject.GetComponent<Terrain>() != null)
				{
					return transform.gameObject.GetComponent<Terrain>();
				}
			}
		}
		return null;
	}
}
