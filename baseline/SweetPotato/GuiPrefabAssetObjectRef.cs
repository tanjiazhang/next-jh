using UnityEngine;
using UnityEngine.UI;

namespace SweetPotato;

public class GuiPrefabAssetObjectRef : AssetObjectRef
{
	private Image[] images;

	private RawImage[] rawImages;

	private GameObject baseGO;

	public GuiPrefabAssetObjectRef(Object obj)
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
		images = baseGO.GetComponentsInChildren<Image>(includeInactive: true);
		rawImages = baseGO.GetComponentsInChildren<RawImage>(includeInactive: true);
		Image[] array = images;
		foreach (Image image in array)
		{
			if (!image.m_SoftAssetObjectPath.objPath.Contains("Resources/unity_builtin_extra"))
			{
				image.sprite = AssetObjectRef.GrabGlobalAsset<SpriteAssetObjectRef>(image.m_SoftAssetObjectPath.objPath, image.sprite) as Sprite;
			}
		}
		RawImage[] array2 = rawImages;
		foreach (RawImage rawImage in array2)
		{
			rawImage.texture = AssetObjectRef.GrabGlobalAsset<TextureAssetObjectRef>(rawImage.m_SoftAssetObjectPath.objPath, rawImage.texture) as Texture;
		}
	}

	public override void Release()
	{
		if (images != null)
		{
			Image[] array = images;
			for (int i = 0; i < array.Length; i++)
			{
				AssetObjectRef.RemoveGlobalAsset(array[i].m_SoftAssetObjectPath);
			}
		}
		if (rawImages != null)
		{
			RawImage[] array2 = rawImages;
			for (int i = 0; i < array2.Length; i++)
			{
				AssetObjectRef.RemoveGlobalAsset(array2[i].m_SoftAssetObjectPath);
			}
		}
	}
}
