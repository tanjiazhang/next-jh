using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using SweetPotato;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using VisualDesignCafe.Rendering.Nature;

public class MySceneManager : MonoBehaviour
{
	public List<LoadConfig> m_LoadingConfig = new List<LoadConfig>();

	public List<LoadConfig> m_reOpenConfig = new List<LoadConfig>();

	private List<string> m_SceneContextMap = new List<string>();

	private bool m_UnoadDistant256Flag;

	private bool _loadDistant256Force;

	private int _loadDistant256DisStart = 1;

	private int _loadRangeBigExtra;

	private int m_loadRangeExtra;

	public int m_nBlockIndex = -1;

	public MySceneCollection m_MySceneCollection;

	private static MySceneManager mInstance;

	public Vector3 m_CustomTargetPos;

	public bool m_LoginCanUpdate;

	public bool m_IsRemovingAllScence;

	private Vector3 m_InvalidPos = new Vector3(float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity);

	private bool m_bNeedClear;

	public int m_SceneLoadingCount;

	public int m_SceneLoadingCountAll;

	private AsyncOperation m_AsyncLoadOperation;

	private Coroutine m_ReleaseUnuseAsset;

	private ResourceCollectionHashSet resourceCollectionHashSet;

	private PackedAssetBundleLoader prefabManifestTerrain;

	private PackedAssetBundleLoader prefabManifestScene;

	private Dictionary<string, AsyncOperation> asyncOperationDicAdd = new Dictionary<string, AsyncOperation>();

	private Dictionary<string, AsyncOperation> asyncOperationDicRemove = new Dictionary<string, AsyncOperation>();

	public List<SceneObjectForCull> m_DirSceneObjectListForCull = new List<SceneObjectForCull>();

	private HashSet<Terrain> terrains = new HashSet<Terrain>();

	private HashSet<UnityEngine.TerrainData> terrainDatas = new HashSet<UnityEngine.TerrainData>();

	private static readonly List<GameObject> _rootBuffer = new List<GameObject>(32);

	private static float GC_TIME = 600f;

	private float m_FreeTime;

	private ulong m_MaxSize = 4294967296uL;

	private ulong m_Inc = 524288000uL;

	private bool m_isLoadByPos;

	private bool m_IngoreUnLoad;

	public bool m_UnoadDistantFlag;

	private Coroutine m_Coroutine;

	private List<string> m_TmpSceneList = new List<string>();

	private bool m_LoadTmpScene;

	private bool m_bFirstLoad = true;

	public bool loadDistant256Force
	{
		get
		{
			return _loadDistant256Force;
		}
		set
		{
			if (_loadDistant256Force != value)
			{
				if (value)
				{
					_loadDistant256Force = value;
				}
				else
				{
					m_UnoadDistant256Flag = true;
				}
			}
		}
	}

	public int loadRangeBigExtra
	{
		get
		{
			return _loadRangeBigExtra;
		}
		set
		{
			if (_loadRangeBigExtra != value)
			{
				RecalcScene();
			}
			_loadRangeBigExtra = value;
		}
	}

	private int LoadRangeExtra
	{
		get
		{
			return m_loadRangeExtra;
		}
		set
		{
			if (value != m_loadRangeExtra)
			{
				RecalcScene();
			}
			m_loadRangeExtra = value;
		}
	}

	public int LoadRange => LoadRangeExtra + 1;

	public static MySceneManager Instance => mInstance;

	public bool EnterModEditor { get; set; }

	private void RecalcScene()
	{
		if (!(m_MySceneCollection == null))
		{
			m_MySceneCollection.m_SceneConfigSceneBig.ReCalcScene();
			m_MySceneCollection.m_SceneConfigSceneTiny.ReCalcScene();
			m_MySceneCollection.m_SceneConfigTerrain.ReCalcScene();
			m_MySceneCollection.m_SceneConfigSceneBigLP.ReCalcScene();
		}
	}

	private void Awake()
	{
		m_FreeTime = Time.realtimeSinceStartup + GC_TIME;
		mInstance = this;
	}

	public void Clear()
	{
		m_isLoadByPos = false;
		m_bNeedClear = true;
	}

	private void Start()
	{
		Application.backgroundLoadingPriority = ThreadPriority.Low;
		if (ResourceManager.Instance.IsHasAssetbundle("MyAssets/myasset"))
		{
			m_MySceneCollection = ResourceManager.Instance.GetLoadedBundle("MyAssets/myasset")?.LoadAsset<MySceneCollection>("MySceneCollection");
		}
		m_MySceneCollection.Init();
		resourceCollectionHashSet = new ResourceCollectionHashSet();
		m_MaxSize = 4294967296uL;
		m_Inc = 524288000uL;
		if (QualitySettings.masterTextureLimit == 1)
		{
			m_MaxSize /= 4uL;
			m_Inc /= 4uL;
		}
		else if (QualitySettings.masterTextureLimit == 2)
		{
			m_MaxSize /= 16uL;
			m_Inc /= 16uL;
		}
	}

	public string GetSceneNameBySceneIndex(int sceneIndex)
	{
		return ResoureNode.GetResoureNodeById(WorldManager.Instance.m_CurMapinfo.SceneNameid)._path + "_" + sceneIndex;
	}

	public void UpdateReleaseAsset()
	{
		if (Time.realtimeSinceStartup > m_FreeTime && m_Coroutine != null)
		{
			UnloadAssets();
		}
	}

	public void UnloadAssets()
	{
		if (Debuger.EnableLog)
		{
			Debuger.Log("XXX UnloadAssets in MySceneManager");
		}
		m_FreeTime = Time.realtimeSinceStartup + GC_TIME;
		if (m_ReleaseUnuseAsset == null)
		{
			m_ReleaseUnuseAsset = StartCoroutine(ReleaseUnuseAsset());
		}
	}

	public bool IsFinisedUnloadAssets()
	{
		return m_ReleaseUnuseAsset == null;
	}

	public void StopUnloadAssets()
	{
		if (m_ReleaseUnuseAsset != null)
		{
			StopCoroutine(m_ReleaseUnuseAsset);
			m_ReleaseUnuseAsset = null;
		}
		m_FreeTime = Time.realtimeSinceStartup + GC_TIME;
	}

	public IEnumerator ReleaseUnuseAsset()
	{
		AsyncOperation asyncOperation = Resources.UnloadUnusedAssets();
		while (!asyncOperation.isDone)
		{
			yield return null;
		}
		GC.Collect();
		if (Debuger.EnableLog)
		{
			Debuger.Log("ReleaseUnuseAsset in MySceneManager");
		}
		m_ReleaseUnuseAsset = null;
	}

	public IEnumerator ReadStreamingAssetsTxt()
	{
		string text = Path.Combine(Application.streamingAssetsPath, "apk_version.txt");
		if (Debuger.EnableLog)
		{
			Debuger.Log("ReadStreamingAssetsTxt " + text);
		}
		UnityWebRequest request = new UnityWebRequest(text)
		{
			downloadHandler = new DownloadHandlerBuffer()
		};
		yield return request.SendWebRequest();
		ResourceManager.Instance.ParseLocal(request.downloadHandler.text);
	}

	public IEnumerator CheckSceneResources()
	{
		if (m_bFirstLoad)
		{
			m_bFirstLoad = false;
			yield return ReadStreamingAssetsTxt();
			yield return ResourceManager.Instance.LoadAssetBundle("Scene/scene_terrain_manifest", "Scene/scene_terrain_manifest", 0u, 0uL);
			yield return ResourceManager.Instance.LoadAssetBundle("Scene/scene_all_manifest", "Scene/scene_all_manifest", 0u, 0uL);
			PackedAssetBundleManifest packedAssetBundleManifest = ResourceManager.Instance.GetLoadedBundle("Scene/scene_terrain_manifest")?.LoadAsset<PackedAssetBundleManifest>("scene_terrain_manifest.asset");
			if (packedAssetBundleManifest != null)
			{
				prefabManifestTerrain = new PackedAssetBundleLoader();
				prefabManifestTerrain.Init(packedAssetBundleManifest);
				ResourceManager.Instance.UnLoadObjectBundle("Scene/scene_terrain_manifest", unloadAllLoadedObjects: true);
			}
			packedAssetBundleManifest = ResourceManager.Instance.GetLoadedBundle("Scene/scene_all_manifest")?.LoadAsset<PackedAssetBundleManifest>("scene_all_manifest.asset");
			if (packedAssetBundleManifest != null)
			{
				prefabManifestScene = new PackedAssetBundleLoader();
				prefabManifestScene.Init(packedAssetBundleManifest);
				ResourceManager.Instance.UnLoadObjectBundle("Scene/scene_all_manifest", unloadAllLoadedObjects: true);
			}
			if (!ResourceManager.Instance.IsHasAssetbundle("Scene/scene_resext") && ResourceManager.IsExistBundleFile("Scene/scene_resext"))
			{
				yield return ResourceManager.Instance.LoadAssetBundle("Scene/scene_resext", "Scene/scene_resext", 0u, 0uL);
				resourceCollectionHashSet.SceneAssetBundle = ResourceManager.Instance.GetLoadedBundle("Scene/scene_resext");
				(resourceCollectionHashSet.SceneAssetBundle?.LoadAsset<ShaderVariantCollection>("Scene_All_SC.shadervariants"))?.WarmUp();
			}
			if (!ResourceManager.Instance.IsHasAssetbundle("Scene/scene_terrain") && ResourceManager.IsExistBundleFile("Scene/scene_terrain"))
			{
				yield return ResourceManager.Instance.LoadAssetBundle("Scene/scene_terrain", "Scene/scene_terrain", 0u, 0uL);
			}
			if (!ResourceManager.Instance.IsHasAssetbundle("Scene/scene_terraindata") && ResourceManager.IsExistBundleFile("Scene/scene_terraindata"))
			{
				yield return ResourceManager.Instance.LoadAssetBundle("Scene/scene_terraindata", "Scene/scene_terraindata", 0u, 0uL);
			}
			if (!ResourceManager.Instance.IsHasAssetbundle("Scene/scene_navmesh") && ResourceManager.IsExistBundleFile("Scene/scene_navmesh"))
			{
				yield return ResourceManager.Instance.LoadAssetBundle("Scene/scene_navmesh", "Scene/scene_navmesh", 0u, 0uL);
			}
		}
	}

	public IEnumerator LoadAddRemoveScene(List<LoadConfig> processLoadConfig)
	{
		float diagT0 = Time.realtimeSinceStartup;
		if (processLoadConfig.Count == 0)
		{
			yield break;
		}
		int num;
		int batchCount = 0;
		int baseLoading = ResourceManager.loadingCount;
		for (int i = 0; i < processLoadConfig.Count; i = num)
		{
			LoadConfig loadConfig = processLoadConfig[i];
			if (loadConfig.m_Load && ResourceManager.Instance.GetLoadedBundle(loadConfig.m_Name) == null)
			{
				PackedAssetBundleInfo value2;
				if (loadConfig.m_Name.Contains("terrain"))
				{
					if (prefabManifestTerrain != null && prefabManifestTerrain.manifestData.TryGetValue(loadConfig.m_Name, out var value))
					{
						StartCoroutine(ResourceManager.Instance.LoadAssetBundle("Scene/scene_terrain_merger", loadConfig.m_Name, 0u, value.offset));
						batchCount++;
					}
				}
				else if (prefabManifestScene != null && prefabManifestScene.manifestData.TryGetValue(loadConfig.m_Name, out value2))
				{
					StartCoroutine(ResourceManager.Instance.LoadAssetBundle("Scene/scene_all_merger", loadConfig.m_Name, 0u, value2.offset));
					batchCount++;
				}
				if (batchCount >= 16)
				{
					batchCount = 0;
					while (ResourceManager.loadingCount > baseLoading)
					{
						yield return null;
					}
				}
			}
			num = i + 1;
		}
		while (ResourceManager.loadingCount > baseLoading)
		{
			yield return null;
		}
		Debuger.DiagFormat("LoadAddRemoveScene bundle done cost {0}ms count={1}", (Time.realtimeSinceStartup - diagT0) * 1000f, processLoadConfig.Count);
		if (GameSaving.Instance.IsNoCacheResource && ResourceManager.Instance.GetLoadedBundle("Scene/scene_resext") != null)
		{
			resourceCollectionHashSet.Collect(processLoadConfig);
			yield return resourceCollectionHashSet.ResolveResource();
		}
		asyncOperationDicAdd.Clear();
		asyncOperationDicRemove.Clear();
		for (int i = 0; i < processLoadConfig.Count; num = i + 1, i = num)
		{
			LoadConfig loadConfig2 = processLoadConfig[i];
			string text = loadConfig2.m_Name;
			if (loadConfig2.m_Load)
			{
				try
				{
					if (SceneManager.GetSceneByName(text).isLoaded)
					{
						continue;
					}
					AsyncOperation value3 = SceneManager.LoadSceneAsync(text, LoadSceneMode.Additive);
					if (!m_SceneContextMap.Contains(text))
					{
						m_SceneContextMap.Add(text);
					}
					asyncOperationDicAdd.Add(text, value3);
					goto IL_02f9;
				}
				catch (Exception)
				{
					Debuger.Log("loadSceneAsync not found");
					goto IL_02f9;
				}
			}
			if (!m_IngoreUnLoad)
			{
				Scene sceneByName = SceneManager.GetSceneByName(text);
				if (sceneByName.isLoaded)
				{
					SceneUnLoadPre(sceneByName);
					try
					{
						AsyncOperation value4 = SceneManager.UnloadSceneAsync(text);
						asyncOperationDicRemove.Add(text, value4);
					}
					catch (Exception)
					{
						Debuger.Log("UnloadSceneAsync not found");
					}
					if (m_SceneContextMap.Contains(text))
					{
						m_SceneContextMap.Remove(text);
					}
				}
				else
				{
					Debuger.Log("UnloadSceneAsync not found");
				}
			}
			goto IL_02f9;
			IL_02f9:
			if (i != 0 && i % 10 == 0)
			{
				yield return null;
			}
		}
		foreach (KeyValuePair<string, AsyncOperation> item in asyncOperationDicAdd)
		{
			string sceneNameNew = item.Key;
			AsyncOperation operation = item.Value;
			if (operation == null)
			{
				m_SceneLoadingCount--;
				continue;
			}
			while (!operation.isDone)
			{
				yield return null;
			}
			Scene scene = SceneManager.GetSceneByName(sceneNameNew);
			while (!scene.isLoaded)
			{
				yield return null;
			}
			m_SceneLoadingCount--;
			if (scene.IsValid())
			{
				SceneLoadCompleted(scene);
				if (sceneNameNew.Contains("art_6_world_terrain_"))
				{
					TerrainLoadCompleted(scene);
				}
				else if (sceneNameNew.Contains("art_6_world_scenebiglp"))
				{
					SceneBigLPLoadCompleted(scene);
				}
				WorldManager.Instance.ResetDemolishObjectByIndex(sceneNameNew);
			}
		}
		Debuger.DiagFormat("LoadAddRemoveScene scene done cost {0}ms", (Time.realtimeSinceStartup - diagT0) * 1000f);
		foreach (KeyValuePair<string, AsyncOperation> item2 in asyncOperationDicRemove)
		{
			_ = item2.Key;
			AsyncOperation operation = item2.Value;
			while (operation != null && !operation.isDone)
			{
				yield return null;
			}
			m_SceneLoadingCount--;
		}
		if (asyncOperationDicRemove.Count <= 0)
		{
			yield break;
		}
		foreach (KeyValuePair<string, AsyncOperation> item3 in asyncOperationDicRemove)
		{
			resourceCollectionHashSet.RemoveResource(item3.Key);
		}
	}

	public bool HasReLoadScene(string sceneName)
	{
		foreach (LoadConfig item in m_reOpenConfig)
		{
			if (item.m_Name == sceneName)
			{
				return true;
			}
		}
		return false;
	}

	public IEnumerator LoadAddRemoveScene()
	{
		yield return CheckSceneResources();
		while (m_ReleaseUnuseAsset != null)
		{
			yield return null;
		}
		yield return LoadAddRemoveScene(m_LoadingConfig);
		yield return LoadAddRemoveScene(m_reOpenConfig);
		for (int i = 0; i < m_LoadingConfig.Count; i++)
		{
			if (!m_LoadingConfig[i].m_Load && !HasReLoadScene(m_LoadingConfig[i].m_Name))
			{
				ResourceManager.Instance.UnLoadObjectBundle(m_LoadingConfig[i].m_Name, unloadAllLoadedObjects: true);
			}
		}
		m_SceneLoadingCount = 0;
		m_SceneLoadingCountAll = 0;
		m_LoadingConfig.Clear();
		m_reOpenConfig.Clear();
		WorldManager.Instance.LoadSceneState();
		WorldManager.Instance.RefreshShadow();
		m_Coroutine = null;
	}

	private void SceneUnLoadPre(Scene scene)
	{
		if (scene.rootCount <= 0)
		{
			return;
		}
		_rootBuffer.Clear();
		scene.GetRootGameObjects(_rootBuffer);
		SceneObjectForCull sceneObjectForCull = m_DirSceneObjectListForCull.Find((SceneObjectForCull item) => item.sceneGameObject == _rootBuffer[0]);
		if (sceneObjectForCull != null)
		{
			m_DirSceneObjectListForCull.Remove(sceneObjectForCull);
		}
		WorldManager.Instance.RefreshCullInfo();
		if (scene.name.Contains("terrain"))
		{
			foreach (GameObject item in _rootBuffer)
			{
				Terrain componentInChildren = item.GetComponentInChildren<Terrain>();
				if (componentInChildren != null)
				{
					terrainDatas.Add(componentInChildren.terrainData);
					terrains.Remove(componentInChildren);
				}
			}
		}
		_rootBuffer.Clear();
	}

	private void SceneLoadCompleted(Scene scene)
	{
		WorldManager.Instance.SetSceneState(scene);
		if (scene.rootCount > 0)
		{
			scene.GetRootGameObjects()[0].GetOrAddComponent<PreSceneProcess>();
			GameObject[] rootGameObjects = scene.GetRootGameObjects();
			SceneBounder component = rootGameObjects[0].GetComponent<SceneBounder>();
			if (component != null)
			{
				SceneObjectForCull sceneObjectForCull = new SceneObjectForCull();
				sceneObjectForCull.sceneGameObject = rootGameObjects[0];
				sceneObjectForCull.m_SceneBounder = rootGameObjects[0].GetComponent<SceneBounder>();
				sceneObjectForCull.position = component.center + rootGameObjects[0].transform.position;
				sceneObjectForCull.radius = component.radius;
				m_DirSceneObjectListForCull.Add(sceneObjectForCull);
			}
			if (scene.name == "art_6_world_scenetiny_33_35")
			{
				for (int i = 0; i < rootGameObjects[0].transform.childCount; i++)
				{
					GameObject gameObject = rootGameObjects[0].transform.GetChild(i).gameObject;
					if (!(gameObject != null) || !(gameObject.name == "qiyu_shandong_01"))
					{
						continue;
					}
					gameObject.GetComponent<MeshRenderer>();
					AssetBundle loadedBundle = ResourceManager.Instance.GetLoadedBundle("Scene/scene_resext");
					if (!(loadedBundle != null))
					{
						continue;
					}
					Material material = loadedBundle.LoadAsset<Material>("Assets/Art/6.0/cave/Modular Dungeon Catacombs - Mobile/Materials/Materials_Mesh/CaveCliffCATAM.mat");
					if (material != null)
					{
						MeshRenderer[] componentsInChildren = gameObject.GetComponentsInChildren<MeshRenderer>();
						for (int j = 0; j < componentsInChildren.Length; j++)
						{
							componentsInChildren[j].sharedMaterial = material;
						}
					}
				}
			}
			WorldManager.Instance.RefreshCullInfo();
		}
		resourceCollectionHashSet.GrabSceneResource(scene);
	}

	public void InitWaterVisibility()
	{
		if (WorldManager.Instance.m_CullingGroup == null)
		{
			return;
		}
		foreach (SceneObjectForCull item in m_DirSceneObjectListForCull)
		{
			bool active = WorldManager.Instance.m_CullingGroup.IsVisible(item.m_Index);
			item.sceneGameObject.SetActive(active);
		}
	}

	private void SceneBigLPLoadCompleted(Scene scene)
	{
		GameObject[] rootGameObjects = scene.GetRootGameObjects();
		for (int i = 0; i < rootGameObjects.Length; i++)
		{
			LODGroup[] componentsInChildren = rootGameObjects[i].GetComponentsInChildren<LODGroup>();
			for (int j = 0; j < componentsInChildren.Length; j++)
			{
				UnityEngine.Object.Destroy(componentsInChildren[j]);
			}
		}
	}

	public void SetTerrainGrassDesity(Terrain terrain, float desity)
	{
	}

	private void TerrainLoadCompleted(Scene scene)
	{
		GameObject[] rootGameObjects = scene.GetRootGameObjects();
		if (rootGameObjects.Length == 0)
		{
			return;
		}
		Terrain component = rootGameObjects[0].GetComponent<Terrain>();
		if (component != null)
		{
			Tools.SetTerrainQuality(component, GameSaving.Instance.m_PictureQuality);
			component.terrainData.baseMapResolution = 16;
			component.treeBillboardDistance = 50000f;
			component.drawTreesAndFoliage = true;
			if (component.GetComponent<NatureRenderer>() != null)
			{
				component.treeDistance = 0f;
				component.drawTreesAndFoliage = false;
				component.treeMaximumFullLODCount = 0;
				component.terrainData.treeInstances = new List<TreeInstance>().ToArray();
			}
			component.GetOrAddComponent<TerrainGrassModifier>().m_InitDetailObjectDensity = component.detailObjectDensity;
			terrains.Add(component);
			SetTerrainGrassDesity(component, (float)GameSaving.Instance.m_grassDensity / 100f);
		}
	}

	public static int GetBlockIndexByPos(Vector3 pos)
	{
		int num = (int)(pos.x / 256f) + 10;
		int num2 = (int)(pos.z / 256f);
		return num * 100 + num2;
	}

	public static bool IsPositionInBlock<T>(Vector3 position, SceneConfig<T> sceneConfig)
	{
		if ((double)Mathf.Abs(position.x - ((float)sceneConfig.m_nCurrentIndex.x + 0.5f) * (float)sceneConfig.m_BlockSize) > (double)sceneConfig.m_BlockSize * 0.5 + (double)sceneConfig.m_fTolerence || (double)Mathf.Abs(position.z - ((float)sceneConfig.m_nCurrentIndex.y + 0.5f) * (float)sceneConfig.m_BlockSize) > (double)sceneConfig.m_BlockSize * 0.5 + (double)sceneConfig.m_fTolerence)
		{
			return false;
		}
		return true;
	}

	public void LoadSceneByPos(bool isLoadByPos, Vector3 pos, int extRange)
	{
		m_isLoadByPos = isLoadByPos;
		m_CustomTargetPos = pos;
		LoadRangeExtra = extRange;
	}

	public void LoadTerrainLP()
	{
		if (WorldManager.Instance.m_LPTerrainHuge == null)
		{
			GameObject prefabMix = ResourceManager.Instance.GetPrefabMix<GameObject>("Prefab/Player/LPTerrainHuge.prefab");
			WorldManager.Instance.m_LPTerrainHuge = UnityEngine.Object.Instantiate(prefabMix);
			WorldManager.Instance.m_LPTerrainHuge.transform.position = WorldManager.Instance.m_LPTerrainHuge.transform.position - Vector3.up * 3f;
			WorldManager.Instance.m_LPTerrainHuge.name = "LPTerrainHuge";
			m_MySceneCollection.m_SceneConfigTerrainLPHuge.m_SceneInfoList.Clear();
			for (int i = 0; i < WorldManager.Instance.m_LPTerrainHuge.transform.childCount; i++)
			{
				GameObject gameObject = WorldManager.Instance.m_LPTerrainHuge.transform.GetChild(i).gameObject;
				gameObject.SetActivate(active: false);
				string[] array = gameObject.name.Split('_');
				int x = int.Parse(array[1]);
				int y = int.Parse(array[2]);
				m_MySceneCollection.m_SceneConfigTerrainLPHuge.m_SceneInfoList.Add(new Vector2Int(x, y), gameObject);
			}
		}
	}

	public void Update()
	{
		UpdateReleaseAsset();
		// Custom: 登录地图（type==3）无实质功能，跳过所有 3D 分块场景加载，只保留 UI
		if (WorldManager.Instance != null && WorldManager.Instance.m_CurMapinfo != null && WorldManager.Instance.m_CurMapinfo.type == 3)
		{
			return;
		}
		if ((!EnterModEditor && (AppGame.Instance.mbCreateFloyd || (WorldManager.Instance.m_CurMapinfo != null && WorldManager.Instance.m_CurMapinfo.type != 1 && WorldManager.Instance.m_CurMapinfo.type != 3) || WorldManager.Instance.m_bLoadingSceneMain || (m_CustomTargetPos == Vector3.zero && WorldManager.Instance != null && WorldManager.Instance.m_CurMapinfo.type == 3 && !m_LoginCanUpdate))) || m_Coroutine != null)
		{
			return;
		}
		Vector3 zero = Vector3.zero;
		if (EnterModEditor)
		{
			zero = Camera.main.transform.position;
			m_IngoreUnLoad = false;
		}
		else if (m_isLoadByPos)
		{
			zero = m_CustomTargetPos;
			m_IngoreUnLoad = true;
		}
		else if (PlayerController.Instance != null)
		{
			zero = PlayerController.Instance.transform.position;
			m_IngoreUnLoad = false;
		}
		else
		{
			m_IngoreUnLoad = false;
			if (WorldManager.Instance.m_bEnterEditMode)
			{
				zero = Camera.main.transform.position;
			}
			else
			{
				if (!(m_CustomTargetPos != Vector3.zero))
				{
					return;
				}
				zero = m_CustomTargetPos;
				m_CustomTargetPos = Vector3.zero;
			}
		}
		bool flag = false;
		bool isLoginMap = WorldManager.Instance.m_CurMapinfo != null && WorldManager.Instance.m_CurMapinfo.type == 3;
		if (!isLoginMap)
		{
			flag |= UpdateSceneConfig(m_MySceneCollection.m_SceneConfigSceneTiny, zero, LoadRange, 7);
			flag |= UpdateSceneConfig(m_MySceneCollection.m_SceneConfigSceneBig, zero, LoadRange + loadRangeBigExtra, 5);
		}
		flag |= UpdateSceneConfig(m_MySceneCollection.m_SceneConfigTerrain, zero, isLoginMap ? 1 : LoadRange, 6);
		if (AppGame.Instance.loadDistant)
		{
			if (m_UnoadDistantFlag)
			{
				zero = m_InvalidPos;
			}
			else
			{
				LoadTerrainLP();
			}
			if (!IsPositionInBlock(zero, m_MySceneCollection.m_SceneConfigTerrainLPHuge) && WorldManager.Instance.m_LPTerrainHuge != null)
			{
				int intIndex = GetIntIndex(zero.x / (float)m_MySceneCollection.m_SceneConfigTerrainLPHuge.m_BlockSize);
				int intIndex2 = GetIntIndex(zero.z / (float)m_MySceneCollection.m_SceneConfigTerrainLPHuge.m_BlockSize);
				if (intIndex != m_MySceneCollection.m_SceneConfigTerrainLPHuge.m_nCurrentIndex.x || intIndex2 != m_MySceneCollection.m_SceneConfigTerrainLPHuge.m_nCurrentIndex.y)
				{
					List<GameObject> needLoads = null;
					List<GameObject> newRemoves = null;
					m_MySceneCollection.m_SceneConfigTerrainLPHuge.GetAroundBlock(intIndex, intIndex2, 2, ref needLoads, ref newRemoves, centerEmpty: true);
					for (int i = 0; i < needLoads.Count; i++)
					{
						needLoads[i].SetActivate(active: true);
					}
					for (int j = 0; j < newRemoves.Count; j++)
					{
						newRemoves[j].SetActivate(active: false);
					}
				}
			}
			if (!WorldManager.Instance.m_bEnteredMap)
			{
				zero = m_InvalidPos;
			}
			flag |= UpdateSceneConfigExtend(m_MySceneCollection.m_SceneConfigSceneBigLP, zero, LoadRange + loadRangeBigExtra, AppGame.Instance.m_LoadExtend, 4);
			if (AppGame.Instance.m_DefaultConstPic == GameSaving.PIC_QUALITY.PQ_ULTRA || loadDistant256Force)
			{
				if (m_UnoadDistant256Flag)
				{
					zero = m_InvalidPos;
					m_UnoadDistant256Flag = false;
					_loadDistant256Force = false;
				}
				flag |= UpdateSceneConfigExtend(m_MySceneCollection.m_SceneConfigSceneBigLP256, zero, _loadDistant256DisStart, AppGame.Instance.distantDis, 2);
			}
			if (m_UnoadDistantFlag)
			{
				AppGame.Instance.loadDistant = false;
				m_UnoadDistantFlag = false;
				UnityEngine.Object.Destroy(WorldManager.Instance.m_LPTerrainHuge);
				WorldManager.Instance.m_LPTerrainHuge = null;
			}
		}
		if (flag || m_bNeedClear)
		{
			AdditiveLoadScene();
		}
	}

	public void AdditiveLoadScene()
	{
		if (m_bNeedClear)
		{
			if (m_SceneContextMap.Count > 0)
			{
				foreach (string item in m_SceneContextMap)
				{
					if (!item.Contains("art_6_world_scenebig_") && !item.Contains("art_6_world_scenetiny_"))
					{
						continue;
					}
					bool flag = false;
					foreach (LoadConfig item2 in m_LoadingConfig)
					{
						if (item2.m_Name == item && !item2.m_Load)
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						m_LoadingConfig.Add(new LoadConfig(load: false, item, 0));
						m_reOpenConfig.Add(new LoadConfig(load: true, item, 0));
					}
				}
			}
			m_bNeedClear = false;
		}
		m_LoadingConfig.Sort((LoadConfig x, LoadConfig y) => x.priority.CompareTo(y.priority));
		m_SceneLoadingCountAll = m_LoadingConfig.Count + m_reOpenConfig.Count;
		m_SceneLoadingCount = m_SceneLoadingCountAll;
		m_Coroutine = StartCoroutine(LoadAddRemoveScene());
	}

	public void SetLoadDistantChange()
	{
	}

	public void AddTmpLoadScene(List<string> sceneList)
	{
		m_TmpSceneList = sceneList;
		m_LoadTmpScene = true;
	}

	public void ClearTmpLoadScene()
	{
		m_TmpSceneList.Clear();
	}

	public int GetIntIndex(float fIndex)
	{
		return Mathf.FloorToInt(fIndex);
	}

	public bool UpdateSceneConfigExtend(SceneConfig<string> sceneConfig, Vector3 targetPos, int loadRange, int loadExtend, int prio = 1)
	{
		bool result = false;
		if (!IsPositionInBlock(targetPos, sceneConfig))
		{
			int intIndex = GetIntIndex(targetPos.x / (float)sceneConfig.m_BlockSize);
			int intIndex2 = GetIntIndex(targetPos.z / (float)sceneConfig.m_BlockSize);
			if (intIndex != sceneConfig.m_nCurrentIndex.x || intIndex2 != sceneConfig.m_nCurrentIndex.y)
			{
				List<string> needLoads = null;
				List<string> newRemoves = null;
				sceneConfig.GetAroundBlockExtend(intIndex, intIndex2, loadRange, loadExtend, ref needLoads, ref newRemoves);
				for (int i = 0; i < needLoads.Count; i++)
				{
					m_LoadingConfig.Add(new LoadConfig(load: true, needLoads[i], prio));
					if (Debuger.EnableLog)
					{
						Debuger.Log("UpdateSceneConfigExtend Load Scene " + needLoads[i]);
					}
				}
				for (int j = 0; j < newRemoves.Count; j++)
				{
					m_LoadingConfig.Add(new LoadConfig(load: false, newRemoves[j], prio));
					if (Debuger.EnableLog)
					{
						Debuger.Log("UpdateSceneConfigExtend Remove Scene " + newRemoves[j]);
					}
				}
				result = true;
			}
		}
		return result;
	}

	public bool UpdateSceneConfig(SceneConfig<string> sceneConfig, Vector3 targetPos, int range, int prio = 1)
	{
		bool result = false;
		if (!IsPositionInBlock(targetPos, sceneConfig))
		{
			int intIndex = GetIntIndex(targetPos.x / (float)sceneConfig.m_BlockSize);
			int intIndex2 = GetIntIndex(targetPos.z / (float)sceneConfig.m_BlockSize);
			if (intIndex != sceneConfig.m_nCurrentIndex.x || intIndex2 != sceneConfig.m_nCurrentIndex.y)
			{
				List<string> needLoads = null;
				List<string> newRemoves = null;
				sceneConfig.GetAroundBlock(intIndex, intIndex2, range, ref needLoads, ref newRemoves);
				for (int i = 0; i < needLoads.Count; i++)
				{
					m_LoadingConfig.Add(new LoadConfig(load: true, needLoads[i], prio));
					if (Debuger.EnableLog)
					{
						Debuger.Log("UpdateSceneConfigExtend Load Scene " + needLoads[i]);
					}
				}
				for (int j = 0; j < newRemoves.Count; j++)
				{
					m_LoadingConfig.Add(new LoadConfig(load: false, newRemoves[j], prio));
					if (Debuger.EnableLog)
					{
						Debuger.Log("UpdateSceneConfigExtend Remove Scene " + newRemoves[j]);
					}
				}
				result = true;
			}
		}
		return result;
	}

	public bool IsLoading()
	{
		return m_SceneLoadingCountAll > 0;
	}
}
