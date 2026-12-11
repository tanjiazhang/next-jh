using UnityEngine;

namespace SweetPotato;

public class TextureAssetObjectRef : AssetObjectRef
{
	public TextureAssetObjectRef()
	{
	}

	public TextureAssetObjectRef(string path)
	{
	}

	public override void Grab(string path)
	{
		Object obj = null;
		if (ResourceManager.Instance.HasGuiAssetBundle())
		{
			obj = ResourceManager.Instance.GetTexture(path);
		}
		if (!(obj == null))
		{
			Grab(obj);
		}
	}
}
