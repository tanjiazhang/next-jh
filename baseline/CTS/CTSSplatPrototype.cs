using UnityEngine;

namespace CTS;

public struct CTSSplatPrototype
{
	public float metallic;

	public Texture2D normalMap;

	public float smoothness;

	public Texture2D texture;

	public Vector2 tileOffset;

	public Vector2 tileSize;

	public CTSSplatPrototype(TerrainLayer terrainLayer)
	{
		metallic = 0f;
		normalMap = null;
		smoothness = 0f;
		texture = null;
		tileOffset = Vector2.zero;
		tileSize = Vector2.zero;
		if (terrainLayer != null)
		{
			metallic = terrainLayer.metallic;
			normalMap = terrainLayer.normalMapTexture;
			smoothness = terrainLayer.smoothness;
			texture = terrainLayer.diffuseTexture;
			tileOffset = terrainLayer.tileOffset;
			tileSize = terrainLayer.tileSize;
		}
	}

	public TerrainLayer Convert()
	{
		return new TerrainLayer
		{
			metallic = metallic,
			normalMapTexture = normalMap,
			smoothness = smoothness,
			diffuseTexture = texture,
			tileOffset = tileOffset,
			tileSize = tileSize
		};
	}

	public static CTSSplatPrototype[] GetCTSSplatPrototypes(Terrain terrain)
	{
		if (terrain == null || terrain.terrainData == null)
		{
			return null;
		}
		TerrainData terrainData = terrain.terrainData;
		if (terrainData.terrainLayers == null || terrainData.terrainLayers.Length == 0)
		{
			return new CTSSplatPrototype[0];
		}
		CTSSplatPrototype[] array = new CTSSplatPrototype[terrainData.terrainLayers.Length];
		for (int i = 0; i < terrainData.terrainLayers.Length; i++)
		{
			array[i] = new CTSSplatPrototype(terrainData.terrainLayers[i]);
		}
		return array;
	}

	public static int GetNumberOfTerrainTextures(TerrainData data)
	{
		return data.terrainLayers.Length;
	}

	public static void SetCTSSplatPrototypes(Terrain terrain, CTSSplatPrototype[] splats, ref CTSProfile profile)
	{
		if (!(terrain != null) || splats == null)
		{
			return;
		}
		TerrainLayer[] array = new TerrainLayer[splats.Length];
		if (profile.terrainLayerAssetRebuild)
		{
			bool flag = false;
			if (profile.cachedTerrainLayers != null)
			{
				for (int i = 0; i < profile.cachedTerrainLayers.Length; i++)
				{
					if (profile.cachedTerrainLayers[i] == null)
					{
						flag = true;
					}
				}
				if (splats.Length != profile.cachedTerrainLayers.Length)
				{
					flag = true;
				}
			}
			else
			{
				flag = true;
			}
			if (flag)
			{
				for (int j = 0; j < splats.Length; j++)
				{
					array[j] = splats[j].Convert();
				}
				RemoveTerrainLayerAssetFiles(profile);
				for (int k = 0; k < array.Length; k++)
				{
					array[k] = SaveTerrainLayerAsAsset(profile, k.ToString(), array[k]);
				}
			}
			else
			{
				for (int l = 0; l < splats.Length; l++)
				{
					profile.cachedTerrainLayers[l].metallic = splats[l].metallic;
					profile.cachedTerrainLayers[l].normalMapTexture = splats[l].normalMap;
					profile.cachedTerrainLayers[l].smoothness = splats[l].smoothness;
					profile.cachedTerrainLayers[l].diffuseTexture = splats[l].texture;
					profile.cachedTerrainLayers[l].tileOffset = splats[l].tileOffset;
					profile.cachedTerrainLayers[l].tileSize = splats[l].tileSize;
					array[l] = profile.cachedTerrainLayers[l];
				}
			}
			profile.cachedTerrainLayers = array;
			CompleteTerrainShader.SetDirty(profile, recordUndo: false, isPlayingAllowed: true);
			profile.terrainLayerAssetRebuild = false;
		}
		else
		{
			array = profile.cachedTerrainLayers;
		}
		terrain.terrainData.terrainLayers = array;
	}

	private static TerrainLayer[] LookupTerrainLayerAssetFiles(string profileName)
	{
		Debug.LogError("Runtime CTS profile generation is not supported");
		return new TerrainLayer[0];
	}

	private static bool CompareTexture(Texture2D first, Texture2D second)
	{
		Color[] pixels = first.GetPixels();
		Color[] pixels2 = second.GetPixels();
		if (pixels.Length != pixels2.Length)
		{
			return false;
		}
		for (int i = 0; i < pixels.Length; i++)
		{
			if (pixels[i] != pixels2[i])
			{
				return false;
			}
		}
		return true;
	}

	private static TerrainLayer SaveTerrainLayerAsAsset(CTSProfile profile, string layerId, TerrainLayer terrainLayer)
	{
		Debug.LogError("Runtime CTS profile generation is not supported");
		return new TerrainLayer();
	}

	private static void RemoveTerrainLayerAssetFiles(CTSProfile profile)
	{
		Debug.LogError("Runtime CTS profile generation is not supported");
	}
}
