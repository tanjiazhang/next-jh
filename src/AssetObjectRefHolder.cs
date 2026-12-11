using SweetPotato;
using UnityEngine;

public class AssetObjectRefHolder
{
	public GameObject gameObject;

	public AssetObjectRef assetObjectRef;

	public AssetObjectRefHolder()
	{
	}

	public AssetObjectRefHolder(GameObject go, AssetObjectRef assetObjectRef)
	{
		gameObject = go;
		this.assetObjectRef = assetObjectRef;
	}

	public void Clear()
	{
		if (gameObject != null)
		{
			Object.DestroyImmediate(gameObject);
			gameObject = null;
		}
		if (assetObjectRef != null)
		{
			assetObjectRef.Del();
			assetObjectRef = null;
		}
	}
}
