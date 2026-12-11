using System.Collections.Generic;
using UnityEngine;

namespace SweetPotato;

public class MaterialAssetObjectRef : AssetObjectRef
{
	private List<Texture> textures = new List<Texture>();

	public MaterialAssetObjectRef()
	{
	}

	public MaterialAssetObjectRef(Object obj)
		: base(obj)
	{
	}

	public override void Grab(Object obj)
	{
		base.Grab(obj);
		Material material = obj as Material;
		int[] texturePropertyNameIDs = material.GetTexturePropertyNameIDs();
		foreach (int nameID in texturePropertyNameIDs)
		{
			Texture texture = material.GetTexture(nameID);
			if (texture != null && texture.GetType() == typeof(Texture2D))
			{
				textures.Add(texture);
			}
		}
		foreach (Texture texture2 in textures)
		{
			AssetObjectRef.GrabGlobalAsset<AssetObjectRef>(texture2);
		}
	}

	public override void Release()
	{
		base.Release();
		foreach (Texture texture in textures)
		{
			AssetObjectRef.RemoveGlobalAsset(texture);
		}
	}
}
