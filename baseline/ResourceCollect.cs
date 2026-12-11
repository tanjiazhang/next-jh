using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ResourceCollect : MonoBehaviour
{
	[SerializeField]
	public ResourceCollectHandle _handle = new ResourceCollectHandle();

	public void Collect()
	{
		_handle.Clear();
		HashSet<Mesh> hashSet = new HashSet<Mesh>();
		HashSet<Material> hashSet2 = new HashSet<Material>();
		HashSet<Texture> hashSet3 = new HashSet<Texture>();
		new HashSet<Image>();
		GameObject[] array = new GameObject[1] { base.gameObject.transform.parent.gameObject };
		foreach (GameObject gameObject in array)
		{
			Renderer[] componentsInChildren = gameObject.GetComponentsInChildren<Renderer>(includeInactive: true);
			for (int j = 0; j < componentsInChildren.Length; j++)
			{
				Material[] sharedMaterials = componentsInChildren[j].sharedMaterials;
				foreach (Material material in sharedMaterials)
				{
					if (material != null)
					{
						hashSet2.Add(material);
					}
				}
			}
			MeshFilter[] componentsInChildren2 = gameObject.GetComponentsInChildren<MeshFilter>(includeInactive: true);
			foreach (MeshFilter meshFilter in componentsInChildren2)
			{
				if (meshFilter.sharedMesh != null)
				{
					hashSet.Add(meshFilter.sharedMesh);
				}
			}
			MeshCollider[] componentsInChildren3 = gameObject.GetComponentsInChildren<MeshCollider>(includeInactive: true);
			foreach (MeshCollider meshCollider in componentsInChildren3)
			{
				if (meshCollider.sharedMesh != null)
				{
					hashSet.Add(meshCollider.sharedMesh);
				}
			}
			AudioSource[] componentsInChildren4 = gameObject.GetComponentsInChildren<AudioSource>(includeInactive: true);
			foreach (AudioSource audioSource in componentsInChildren4)
			{
				if (audioSource.clip != null)
				{
					_handle.audioClips.Add(audioSource.clip);
				}
			}
		}
		_handle.meshes.AddRange(hashSet);
		_handle.materials.AddRange(hashSet2);
		foreach (Material material2 in _handle.materials)
		{
			int[] texturePropertyNameIDs = material2.GetTexturePropertyNameIDs();
			foreach (int nameID in texturePropertyNameIDs)
			{
				Texture texture = material2.GetTexture(nameID);
				if (texture != null && texture.GetType() == typeof(Texture2D))
				{
					hashSet3.Add(texture);
				}
			}
		}
		_handle.textures.AddRange(hashSet3);
	}

	public static void CreateResourceCollect(GameObject parent)
	{
		GameObject gameObject = null;
		for (int i = 0; i < parent.transform.childCount; i++)
		{
			if (parent.transform.GetChild(i).gameObject.name == "_Resource_Collect_")
			{
				gameObject = parent.transform.GetChild(i).gameObject;
				break;
			}
		}
		if (gameObject == null)
		{
			gameObject = new GameObject("_Resource_Collect_");
			gameObject.AddComponent<ResourceCollect>();
			gameObject.transform.parent = parent.transform;
		}
		gameObject.GetComponent<ResourceCollect>().Collect();
	}
}
