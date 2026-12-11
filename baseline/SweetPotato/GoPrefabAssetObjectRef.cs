using System.Collections.Generic;
using UnityEngine;

namespace SweetPotato;

public class GoPrefabAssetObjectRef : AssetObjectRef
{
	private GameObject baseGO;

	public HashSet<Mesh> meshes = new HashSet<Mesh>();

	public HashSet<Material> materials = new HashSet<Material>();

	public HashSet<Texture> textures = new HashSet<Texture>();

	public GoPrefabAssetObjectRef(Object obj)
		: base(obj)
	{
	}

	public override void Grab(Object obj)
	{
		base.Grab(obj);
		baseGO = obj as GameObject;
		if (baseGO == null)
		{
			return;
		}
		Renderer[] componentsInChildren = baseGO.GetComponentsInChildren<Renderer>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Material[] sharedMaterials = componentsInChildren[i].sharedMaterials;
			foreach (Material material in sharedMaterials)
			{
				if (material != null)
				{
					materials.Add(material);
				}
			}
		}
		SkinnedMeshRenderer[] componentsInChildren2 = baseGO.GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive: true);
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren2)
		{
			if (skinnedMeshRenderer != null && (bool)skinnedMeshRenderer.sharedMesh)
			{
				meshes.Add(skinnedMeshRenderer.sharedMesh);
			}
		}
		MeshFilter[] componentsInChildren3 = baseGO.GetComponentsInChildren<MeshFilter>(includeInactive: true);
		foreach (MeshFilter meshFilter in componentsInChildren3)
		{
			if (meshFilter.sharedMesh != null)
			{
				meshes.Add(meshFilter.sharedMesh);
			}
		}
		MeshCollider[] componentsInChildren4 = baseGO.GetComponentsInChildren<MeshCollider>(includeInactive: true);
		foreach (MeshCollider meshCollider in componentsInChildren4)
		{
			if (meshCollider.sharedMesh != null)
			{
				meshes.Add(meshCollider.sharedMesh);
			}
		}
		foreach (Material material2 in materials)
		{
			int[] texturePropertyNameIDs = material2.GetTexturePropertyNameIDs();
			foreach (int nameID in texturePropertyNameIDs)
			{
				Texture texture = material2.GetTexture(nameID);
				if (texture != null && texture.GetType() == typeof(Texture2D))
				{
					textures.Add(texture);
				}
			}
		}
		foreach (Mesh mesh in meshes)
		{
			AssetObjectRef.GrabGlobalAsset<AssetObjectRef>(mesh);
		}
		foreach (Material material3 in materials)
		{
			AssetObjectRef.GrabGlobalAsset<AssetObjectRef>(material3);
		}
		foreach (Texture texture2 in textures)
		{
			AssetObjectRef.GrabGlobalAsset<AssetObjectRef>(texture2);
		}
	}

	public void Swap(Texture src, Texture dest)
	{
		textures.Remove(src);
		textures.Add(dest);
	}

	public override void Release()
	{
		foreach (Mesh mesh in meshes)
		{
			AssetObjectRef.RemoveGlobalAsset(mesh);
		}
		foreach (Material material in materials)
		{
			AssetObjectRef.RemoveGlobalAsset(material);
		}
		foreach (Texture texture in textures)
		{
			AssetObjectRef.RemoveGlobalAsset(texture);
		}
	}
}
