using UnityEngine;

namespace SweetPotato;

public class SpriteAssetObjectRef : AssetObjectRef
{
	private string _path;

	public SpriteAssetObjectRef()
	{
	}

	public SpriteAssetObjectRef(string path)
	{
	}

	public SpriteAssetObjectRef(Object obj)
		: base(obj)
	{
	}

	public override void Grab(string path)
	{
		_path = path;
		Object obj = null;
		if (ResourceManager.Instance.HasGuiAssetBundle())
		{
			obj = ResourceManager.Instance.GetAssetObjectSprite(path);
		}
		if (!(obj == null))
		{
			Grab(obj);
		}
	}

	public override void Grab(Object obj)
	{
		base.Grab(obj);
		AssetObjectRef.GrabGlobalAsset<AssetObjectRef>((obj as Sprite).texture);
	}

	public override void Release()
	{
		if (RawObject() != null)
		{
			Texture2D texture = (RawObject() as Sprite).texture;
			base.Release();
			AssetObjectRef.RemoveGlobalAsset(texture);
		}
	}
}
