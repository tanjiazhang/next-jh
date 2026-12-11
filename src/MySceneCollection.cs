using System;
using UnityEngine;

[Serializable]
[CreateAssetMenu]
public class MySceneCollection : ScriptableObject
{
	public int tolerence = 1;

	public Vector2Int[] terrainIds;

	public string[] terrainNames;

	public string[] terrainSubNames;

	public Vector2Int[] terrainLPIds;

	public string[] terrainLPNames;

	public Vector2Int[] sceneBigIds;

	public string[] sceneBigNames;

	public Vector2Int[] sceneBigLPIds;

	public string[] sceneBigLPNames;

	public Vector2Int[] sceneTinyIds;

	public string[] sceneTinyNames;

	public Vector2Int[] sceneBigLP256Ids;

	public string[] sceneBigLP256Names;

	public Vector2Int[] sceneBigLP64Ids;

	public string[] sceneBigLP64Names;

	public SceneConfig<string> m_SceneConfigTerrain;

	public SceneConfig<string> m_SceneConfigSceneTiny;

	public SceneConfig<string> m_SceneConfigSceneBig;

	public SceneConfig<string> m_SceneConfigSceneBigLP;

	public SceneConfig<GameObject> m_SceneConfigTerrainLPHuge;

	public SceneConfig<string> m_SceneConfigSceneBigLP256;

	public SceneConfig<string> m_SceneConfigSceneBigLP64;

	public void Init()
	{
		m_SceneConfigTerrain = new SceneConfig<string>(SCENE_TYPE.ST_TERRAIN, 64, "sceneterrain", 7f);
		m_SceneConfigSceneTiny = new SceneConfig<string>(SCENE_TYPE.ST_SCENE_TINY, 32, "scenetiny", 4f);
		m_SceneConfigSceneBig = new SceneConfig<string>(SCENE_TYPE.ST_SCENE_BIG, 64, "scenebig", 7f);
		m_SceneConfigSceneBigLP = new SceneConfig<string>(SCENE_TYPE.ST_SCENE_BIG_LP, 64, "scenebiglp", 7f);
		m_SceneConfigTerrainLPHuge = new SceneConfig<GameObject>(SCENE_TYPE.ST_TERRAIN_HUGE, 256, "terrainhuge", 0.5f);
		m_SceneConfigSceneBigLP256 = new SceneConfig<string>(SCENE_TYPE.ST_SCENE_BIG_LP_256, 256, "scenebiglp256", 7f);
		m_SceneConfigSceneBigLP64 = new SceneConfig<string>(SCENE_TYPE.ST_SCENE_BIG_LP_64, 64, "scenebiglp64", 7f);
		if (terrainIds != null)
		{
			for (int i = 0; i < terrainIds.Length; i++)
			{
				m_SceneConfigTerrain.m_SceneInfoList.Add(terrainIds[i], terrainNames[i]);
			}
		}
		if (sceneBigIds != null)
		{
			for (int j = 0; j < sceneBigIds.Length; j++)
			{
				m_SceneConfigSceneBig.m_SceneInfoList.Add(sceneBigIds[j], sceneBigNames[j]);
			}
		}
		if (sceneTinyIds != null)
		{
			for (int k = 0; k < sceneTinyIds.Length; k++)
			{
				m_SceneConfigSceneTiny.m_SceneInfoList.Add(sceneTinyIds[k], sceneTinyNames[k]);
			}
		}
		if (sceneBigLPIds != null)
		{
			for (int l = 0; l < sceneBigLPIds.Length; l++)
			{
				m_SceneConfigSceneBigLP.m_SceneInfoList.Add(sceneBigLPIds[l], sceneBigLPNames[l]);
			}
		}
		if (terrainLPIds != null)
		{
			for (int m = 0; m < terrainLPIds.Length; m++)
			{
			}
		}
		if (sceneBigLP256Ids != null)
		{
			for (int n = 0; n < sceneBigLP256Ids.Length; n++)
			{
				m_SceneConfigSceneBigLP256.m_SceneInfoList.Add(sceneBigLP256Ids[n], sceneBigLP256Names[n]);
			}
		}
		if (sceneBigLP64Ids != null)
		{
			for (int num = 0; num < sceneBigLP64Ids.Length; num++)
			{
				m_SceneConfigSceneBigLP64.m_SceneInfoList.Add(sceneBigLP64Ids[num], sceneBigLP64Names[num]);
			}
		}
	}
}
