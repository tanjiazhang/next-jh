using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.U2D;
using UnityEngine.UI;

namespace SweetPotato;

public class ResourceManager : MonoBehaviour
{
	public ResourceContains[] m_ResourceContains = new ResourceContains[2];

	private Dictionary<string, AssetBundle> m_LoadedBundle = new Dictionary<string, AssetBundle>();

	private List<string> m_LoadingBundle = new List<string>();

	private static ResourceManager mInstance;

	public List<Texture2D> mouseTexs = new List<Texture2D>();

	private bool isRequestLoadResources;

	private AnimationClipDescriptionList animationClipDescriptionList;

	private PackedAssetBundleLoader[] prefabManifest = new PackedAssetBundleLoader[2];

	private List<string> ApkFiles = new List<string>();

	public static int loadingCount;

	public static ResourceManager Instance => mInstance;

	private void Start()
	{
		UnityEngine.Object.DontDestroyOnLoad(this);
	}

	public void ParseLocal(string localVersion)
	{
		Debug.Log("APK ParseLocal : " + localVersion);
		string[] array = localVersion.Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(' ');
			if (array2 != null && array2.Length >= 2)
			{
				string text = array2[0].Trim();
				array2[1].Trim();
				Debug.Log("Apk Exist File: " + text);
				ApkFiles.Add(text);
			}
		}
	}

	private ResourceContains GetEffectResourceContain()
	{
		return m_ResourceContains[0];
	}

	private ResourceContains GetFashionResourceContain()
	{
		return m_ResourceContains[1];
	}

	public ResourceContains GetUIResourceContain()
	{
		return null;
	}

	private void Update()
	{
		if (!isRequestLoadResources)
		{
			for (int i = 0; i < m_ResourceContains.Length; i++)
			{
				m_ResourceContains[i]?.Update();
			}
		}
	}

	private void Awake()
	{
		if (Instance != null)
		{
			OnDestroy();
			return;
		}
		mInstance = this;
		for (int i = 0; i < m_ResourceContains.Length; i++)
		{
			m_ResourceContains[i] = new ResourceContains();
		}
		LakePolygon.LoadMeshFunc = LoadLakeMesh;
	}

	public void LoadLakeMesh(LakePolygon.LoadLakePolygonHandler callBack)
	{
		StartCoroutine(LoadLakeMeshAsync(callBack));
	}

	public IEnumerator LoadLakeMeshAsync(LakePolygon.LoadLakePolygonHandler callBack)
	{
		AssetBundle loadedBundle = GetLoadedBundle("Prefab/prefabmix");
		if (loadedBundle != null)
		{
			AssetBundleRequest request = loadedBundle.LoadAssetAsync<Mesh>(callBack.path);
			while (!request.isDone)
			{
				yield return null;
			}
			callBack.LoadFinished(request.asset as Mesh);
		}
		else
		{
			Mesh mesh = null;
			callBack.LoadFinished(mesh);
		}
	}

	private void OnDestroy()
	{
		if (mInstance == this)
		{
			mInstance = null;
		}
		LakePolygon.LoadMeshFunc = null;
	}

	public void PreLoadAssetBundle()
	{
		string[] array = new string[12]
		{
			"Gui/gui", "Audio/audio", "Prefab/prefabmix", "Prefab/prefabanimtionclip", "Prefab/prefabext", "Prefab/prefabs_manifest", "SFX/sfxext", "SFX/sfxs_manifest", "SFX/sfx", "Shader/shader",
			"NavMesh/navmesh", "MyAssets/myasset"
		};
		foreach (string text in array)
		{
			if (m_LoadedBundle.ContainsKey(text))
			{
				continue;
			}
			string assetResourcePath = GetAssetResourcePath(text);
			if (assetResourcePath.Length != 0)
			{
				AssetBundle assetBundle = AssetBundle.LoadFromFile(assetResourcePath);
				if (assetBundle != null)
				{
					m_LoadedBundle.Add(text, assetBundle);
				}
			}
		}
		animationClipDescriptionList = GetLoadedBundle("Prefab/prefabext")?.LoadAsset<AnimationClipDescriptionList>("animationclipdescriptions.asset");
		animationClipDescriptionList?.Init();
		SelectableKeyListener.keySprite[3] = Tools.GetIconSprite(IconType.IT_GamePadTip, "A");
		SelectableKeyListener.keySprite[4] = Tools.GetIconSprite(IconType.IT_GamePadTip, "B");
		SelectableKeyListener.keySprite[1] = Tools.GetIconSprite(IconType.IT_GamePadTip, "X");
		SelectableKeyListener.keySprite[2] = Tools.GetIconSprite(IconType.IT_GamePadTip, "Y");
		SelectableKeyListener.keySprite[5] = Tools.GetIconSprite(IconType.IT_GamePadTip, "Start");
		SelectableKeyListener.keySprite[6] = Tools.GetIconSprite(IconType.IT_GamePadTip, "Select");
		SelectableKeyListener.keySprite[7] = Tools.GetIconSprite(IconType.IT_GamePadTip, "LB");
		SelectableKeyListener.keySprite[8] = Tools.GetIconSprite(IconType.IT_GamePadTip, "RB");
		SelectableKeyListener.keySprite[9] = Tools.GetIconSprite(IconType.IT_GamePadTip, "LT");
		SelectableKeyListener.keySprite[10] = Tools.GetIconSprite(IconType.IT_GamePadTip, "RT");
		SelectableKeyListener.keySprite[11] = Tools.GetIconSprite(IconType.IT_GamePadTip, "L3");
		SelectableKeyListener.keySprite[12] = Tools.GetIconSprite(IconType.IT_GamePadTip, "R3");
		SelectableKeyListener.keySprite[13] = Tools.GetIconSprite(IconType.IT_GamePadTip, "zhizhen_rein");
		Sprite iconSprite = Tools.GetIconSprite(IconType.IT_GamePadTip, "zhizhen");
		Sprite iconSprite2 = Tools.GetIconSprite(IconType.IT_GamePadTip, "zhizhen_rein");
		if (iconSprite != null)
		{
			mouseTexs.Add(iconSprite.texture);
		}
		if (iconSprite2 != null)
		{
			mouseTexs.Add(iconSprite2.texture);
		}
		if (iconSprite != null)
		{
			Cursor.SetCursor(mouseTexs[0], Vector2.zero, CursorMode.Auto);
		}
		PackedAssetBundleManifest packedAssetBundleManifest = Instance.GetLoadedBundle("Prefab/prefabs_manifest")?.LoadAsset<PackedAssetBundleManifest>("prefabs_manifest.asset");
		if (packedAssetBundleManifest != null)
		{
			prefabManifest[0] = new PackedAssetBundleLoader();
			prefabManifest[0].Init(packedAssetBundleManifest);
			Instance.UnLoadObjectBundle("Prefab/prefabs_manifest", unloadAllLoadedObjects: true);
		}
		packedAssetBundleManifest = Instance.GetLoadedBundle("SFX/sfxs_manifest")?.LoadAsset<PackedAssetBundleManifest>("sfxs_manifest.asset");
		if (packedAssetBundleManifest != null)
		{
			prefabManifest[1] = new PackedAssetBundleLoader();
			prefabManifest[1].Init(packedAssetBundleManifest);
			Instance.UnLoadObjectBundle("SFX/sfxs_manifest", unloadAllLoadedObjects: true);
		}
	}

	public bool HasGuiAssetBundle()
	{
		return IsHasAssetbundle("Gui/gui");
	}

	public bool IsHasAssetbundle(string prefabPath)
	{
		if (m_LoadedBundle.ContainsKey(prefabPath))
		{
			return true;
		}
		return false;
	}

	public static bool IsExistBundleFile(string prefabPath)
	{
		if (File.Exists(ResourcePath.GetPersistentPath() + prefabPath + ".assetbundle"))
		{
			return true;
		}
		string text = prefabPath + ".assetbundle";
		foreach (string apkFile in Instance.ApkFiles)
		{
			if (apkFile == text)
			{
				return true;
			}
		}
		return false;
	}

	public T GetAsset<T>(string abPath, string editorPath, string assetName) where T : ScriptableObject
	{
		T result = null;
		if (Instance.IsHasAssetbundle(abPath))
		{
			return Instance.GetLoadedBundle(abPath).LoadAsset<T>(assetName);
		}
		return result;
	}

	public UnityEngine.Object GetLoadedObjectBundle(string prefabPath)
	{
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(prefabPath);
		return GetLoadedObjectBundle(prefabPath, fileNameWithoutExtension);
	}

	public UnityEngine.Object GetLoadedObjectBundle(string prefabPath, string fileName)
	{
		AssetBundle loadedBundle = GetLoadedBundle(prefabPath);
		if (loadedBundle != null)
		{
			fileName = Path.GetFileNameWithoutExtension(fileName);
			return loadedBundle.LoadAsset(fileName);
		}
		return null;
	}

	public void UnLoadObjectBundle(string prefabPath, bool unloadAllLoadedObjects)
	{
		AssetBundle loadedBundle = GetLoadedBundle(prefabPath);
		if (loadedBundle != null)
		{
			loadedBundle.Unload(unloadAllLoadedObjects);
			m_LoadedBundle.Remove(prefabPath);
		}
	}

	public AssetBundle GetLoadedBundle(string prefabPath)
	{
		if (m_LoadedBundle.ContainsKey(prefabPath))
		{
			return m_LoadedBundle[prefabPath];
		}
		return null;
	}

	public static string GetAssetResourcePath(string prefabPath)
	{
		string text = ResourcePath.GetPersistentPath() + "PatchAssetBundle/" + prefabPath + ".assetbundle";
		if (File.Exists(text))
		{
			return text;
		}
		text = ResourcePath.GetPersistentPath() + prefabPath + ".assetbundle";
		if (File.Exists(text))
		{
			return text;
		}
		string text2 = prefabPath + ".assetbundle";
		foreach (string apkFile in Instance.ApkFiles)
		{
			if (apkFile == text2)
			{
				text = Application.streamingAssetsPath + "/" + prefabPath + ".assetbundle";
				Debug.Log("APK Find " + text);
				return text;
			}
		}
		return "";
	}

	public IEnumerator LoadAssetBundle(string filePath, string assetBundleName, uint crc = 0u, ulong offset = 0uL)
	{
		loadingCount++;
		m_LoadingBundle.Add(assetBundleName);
		string assetResourcePath = GetAssetResourcePath(filePath);
		if (assetResourcePath.Length != 0)
		{
			AssetBundleCreateRequest acq = AssetBundle.LoadFromFileAsync(assetResourcePath, crc, offset);
			yield return acq;
			if (acq.assetBundle != null)
			{
				m_LoadedBundle[assetBundleName] = acq.assetBundle;
			}
		}
		// Custom: 无论是否找到资源路径都必须归零，否则 loadingCount 泄漏，Loading 界面会等满 10 秒上限
		m_LoadingBundle.Remove(assetBundleName);
		loadingCount--;
	}

	public void LoadAssetAsync<T>(string fileName, LoadFinishedProcessor callBack) where T : UnityEngine.Object
	{
		StartCoroutine(LoadAsset<T>(fileName, callBack));
	}

	public void LoadEffectAsync<T>(string fileName, LoadFinishedProcessor callBack) where T : UnityEngine.Object
	{
		LoadAssetAsync<GameObject>(fileName, callBack);
	}

	private string FindFromBundle(string fileName)
	{
		if (fileName.StartsWith(ResourcePath.SFXDir))
		{
			return "SFX/sfx";
		}
		if (fileName.StartsWith("Prefab/Audio"))
		{
			return "Audio/audio";
		}
		if (fileName.StartsWith("Prefab/Creature"))
		{
			return "Prefab/prefab";
		}
		return null;
	}

	private IEnumerator LoadAsset<T>(string fileName, LoadFinishedProcessor callBack) where T : UnityEngine.Object
	{
		if (fileName.EndsWith(" "))
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogError("策划检查配表，加载资源名" + fileName + "包含空格");
			}
			string text = fileName.TrimEnd();
			fileName = text;
		}
		if (string.IsNullOrEmpty(fileName))
		{
			yield break;
		}
		string text2 = FindFromBundle(fileName);
		ResourceContains resourceContains = null;
		if (text2 == "SFX/sfx")
		{
			resourceContains = GetEffectResourceContain();
		}
		if (text2 == "Prefab/prefab")
		{
			resourceContains = GetFashionResourceContain();
		}
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
		AssetObjectRef assetObjectRef = resourceContains?.GetAssetObjectRef(fileNameWithoutExtension);
		if (assetObjectRef != null && callBack != null)
		{
			callBack.assetObjectRef = assetObjectRef;
			if (callBack.OnLoadAssetFinished(assetObjectRef.RawObject()))
			{
				assetObjectRef.Ref();
			}
			yield break;
		}
		if (text2 != null)
		{
			_ = text2.Length == 0;
		}
		if (text2 == "Prefab/prefab")
		{
			_ = prefabManifest[0];
		}
		else if (text2 == "SFX/sfx")
		{
			_ = prefabManifest[1];
		}
		if (false)
		{
			yield return LoadAssetFromResouces<T>(fileName, callBack);
		}
		else
		{
			yield return LoadAssetFromBundle<T>(text2, fileName, callBack);
		}
	}

	private IEnumerator LoadAssetFromResouces<T>(string fileName, LoadFinishedProcessor callBack) where T : UnityEngine.Object
	{
		loadingCount++;
		ResourceRequest resourceRequest = Resources.LoadAsync<T>(fileName);
		while (!resourceRequest.isDone)
		{
			yield return null;
		}
		loadingCount--;
		UnityEngine.Object asset = resourceRequest.asset;
		if (asset != null)
		{
			callBack?.OnLoadAssetFinished(asset);
		}
		else
		{
			callBack?.OnLoadAssetFail();
		}
	}

	private IEnumerator LoadAssetFromBundle<T>(string filePath, string fileName, LoadFinishedProcessor callBack) where T : UnityEngine.Object
	{
		if (string.IsNullOrEmpty(filePath))
		{
			yield break;
		}
		string assetBundleName = filePath;
		uint crc = 0u;
		ulong offset = 0uL;
		if (filePath == "Prefab/prefab")
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
			if (prefabManifest[0] != null)
			{
				if (!prefabManifest[0].manifestData.TryGetValue(fileNameWithoutExtension, out var value))
				{
					if (callBack.failCallBack != null)
					{
						callBack.failCallBack(callBack);
					}
					yield break;
				}
				filePath = "Prefab/prefabs_merger";
				assetBundleName = fileNameWithoutExtension;
				crc = 0u;
				offset = value.offset;
			}
		}
		else if (filePath == "SFX/sfx")
		{
			string fileNameWithoutExtension2 = Path.GetFileNameWithoutExtension(fileName);
			if (prefabManifest[1] != null)
			{
				if (!prefabManifest[1].manifestData.TryGetValue(fileNameWithoutExtension2, out var value2))
				{
					if (callBack.failCallBack != null)
					{
						callBack.failCallBack(callBack);
					}
					yield break;
				}
				filePath = "SFX/sfxs_merger";
				assetBundleName = fileNameWithoutExtension2;
				crc = 0u;
				offset = value2.offset;
			}
		}
		AssetBundle loadedBundle = GetLoadedBundle(assetBundleName);
		if (loadedBundle != null)
		{
			yield return LoadAssetObject<T>(loadedBundle, fileName, callBack);
			yield break;
		}
		if (m_LoadingBundle.Contains(assetBundleName))
		{
			while (m_LoadingBundle.Contains(assetBundleName))
			{
				yield return new WaitForEndOfFrame();
			}
			loadedBundle = GetLoadedBundle(assetBundleName);
			yield return LoadAssetObject<T>(loadedBundle, fileName, callBack);
			yield break;
		}
		yield return LoadAssetBundle(filePath, assetBundleName, crc, offset);
		loadedBundle = GetLoadedBundle(assetBundleName);
		if (loadedBundle == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.Log("loadedBundle == null Error Resource has problem:" + assetBundleName);
			}
			callBack?.OnLoadAssetFinishedFailed(null);
		}
		else
		{
			yield return LoadAssetObject<T>(loadedBundle, fileName, callBack);
		}
	}

	private IEnumerator LoadAssetObject<T>(AssetBundle loadedBundle, string fileName, LoadFinishedProcessor callBack) where T : UnityEngine.Object
	{
		if (loadedBundle == null || string.IsNullOrEmpty(fileName))
		{
			yield break;
		}
		string resourceName = Path.GetFileNameWithoutExtension(fileName);
		if (string.IsNullOrEmpty(resourceName))
		{
			if (Debuger.EnableLog)
			{
				Debuger.Log("Resource Empty");
			}
			yield break;
		}
		isRequestLoadResources = true;
		string text = resourceName;
		if (loadedBundle == GetLoadedBundle("SFX/sfx"))
		{
			text += ".prefab";
		}
		AssetBundleRequest assetbundleRequest = loadedBundle.LoadAssetAsync<T>(text);
		yield return assetbundleRequest;
		isRequestLoadResources = false;
		UnityEngine.Object asset = assetbundleRequest.asset;
		if (asset != null)
		{
			if (callBack != null)
			{
				AssetObjectRef assetObjectRef = null;
				if (fileName.StartsWith("SFX/"))
				{
					assetObjectRef = GetEffectResourceContain()?.AddCommonAsset(resourceName, asset);
				}
				else if (fileName.StartsWith("Prefab/"))
				{
					assetObjectRef = GetFashionResourceContain()?.AddCommonAsset(resourceName, asset);
				}
				callBack.assetObjectRef = assetObjectRef;
				if (!callBack.OnLoadAssetFinished(asset))
				{
					assetObjectRef?.Del();
				}
			}
		}
		else
		{
			callBack?.OnLoadAssetFail();
		}
	}

	public Shader GetShader(string name)
	{
		Shader shader = null;
		if (IsHasAssetbundle("Shader/shader"))
		{
			return GetLoadedObjectBundle("Shader/shader", name) as Shader;
		}
		return Shader.Find(name);
	}

	public IEnumerator GetGuiAsync(string name, Action<GameObject> callBack)
	{
		string prefabPath = ResourcePath.GuiDir + name;
		AssetBundle assetBundle = GetLoadedBundle("Gui/gui");
		string text = prefabPath;
		if (AppGame.Instance.m_MobileTest && !prefabPath.EndsWith("_mobile"))
		{
			text += "_mobile";
		}
		UnityEngine.Object asset;
		if ((bool)assetBundle)
		{
			AssetBundleRequest req = assetBundle.LoadAssetAsync<GameObject>(Path.GetFileNameWithoutExtension(text));
			while (!req.isDone)
			{
				yield return null;
			}
			asset = req.asset;
			if (asset == null)
			{
				req = assetBundle.LoadAssetAsync<GameObject>(Path.GetFileNameWithoutExtension(prefabPath));
				while (!req.isDone)
				{
					yield return null;
				}
				asset = req.asset;
			}
		}
		else
		{
			ResourceRequest req2 = Resources.LoadAsync(text);
			while (!req2.isDone)
			{
				yield return null;
			}
			asset = req2.asset;
			if (asset == null)
			{
				req2 = Resources.LoadAsync(prefabPath);
				while (!req2.isDone)
				{
					yield return null;
				}
				asset = req2.asset;
			}
		}
		callBack(asset as GameObject);
	}

	public UnityEngine.Object GetSubGui(string prefabName)
	{
		UnityEngine.Object obj = null;
		AssetBundle loadedBundle = GetLoadedBundle("Gui/gui");
		if ((bool)loadedBundle)
		{
			obj = loadedBundle.LoadAsset(prefabName);
			if (obj == null)
			{
				obj = loadedBundle.LoadAsset(Path.GetFileNameWithoutExtension(prefabName));
			}
		}
		else
		{
			obj = Resources.Load(prefabName);
			if (obj == null)
			{
				obj = Resources.Load(Path.GetFileNameWithoutExtension(prefabName));
			}
		}
		return obj;
	}

	public UnityEngine.Object GetGui(string name)
	{
		UnityEngine.Object obj = null;
		string text = ResourcePath.GuiDir + name;
		AssetBundle assetBundle = null;
		assetBundle = GetLoadedBundle("Gui/gui");
		string text2 = text;
		if (AppGame.Instance.m_MobileTest && !text.EndsWith("_mobile"))
		{
			text2 += "_mobile";
		}
		if ((bool)assetBundle)
		{
			obj = assetBundle.LoadAsset<GameObject>(Path.GetFileNameWithoutExtension(text2));
			if (obj == null)
			{
				obj = assetBundle.LoadAsset<GameObject>(Path.GetFileNameWithoutExtension(text));
			}
		}
		else
		{
			obj = Resources.Load(text2, typeof(GameObject));
			if (obj == null)
			{
				obj = Resources.Load(text, typeof(GameObject));
			}
		}
		return obj;
	}

	public static string GetFileNameWithoutExtension(string path)
	{
		if (path != null)
		{
			int length;
			if ((length = path.LastIndexOf('.')) == -1)
			{
				return path;
			}
			return path.Substring(0, length);
		}
		return null;
	}

	public T GetPrefabMix<T>(string name) where T : UnityEngine.Object
	{
		T val = null;
		AssetBundle loadedBundle = GetLoadedBundle("Prefab/prefabmix");
		if ((bool)loadedBundle)
		{
			string text = "Assets/Resources/" + name;
			val = loadedBundle.LoadAsset<T>(text);
			if (val == null)
			{
				val = loadedBundle.LoadAsset<T>(name);
			}
		}
		else
		{
			val = Resources.Load<T>(GetFileNameWithoutExtension(name));
		}
		return val;
	}

	public bool HasSprite(string path)
	{
		AssetBundle assetBundle = null;
		assetBundle = GetLoadedBundle("Gui/gui");
		if (assetBundle == null)
		{
			return false;
		}
		return assetBundle.Contains(Path.GetFileNameWithoutExtension(path));
	}

	public Sprite GetIconSpriteByName(string pathName)
	{
		AssetBundle assetBundle = null;
		assetBundle = GetLoadedBundle("Gui/gui");
		GameObject gameObject = null;
		if (assetBundle != null)
		{
			pathName = "Assets/Resources/" + pathName + ".prefab";
			gameObject = assetBundle.LoadAsset<GameObject>(pathName.ToLower());
		}
		else
		{
			gameObject = Resources.Load(pathName) as GameObject;
		}
		if (null == gameObject)
		{
			return null;
		}
		return gameObject.GetComponent<SpriteRenderer>().sprite;
	}

	public Sprite GetSprite(string path)
	{
		return GetAssetObjectSprite(path);
	}

	public Sprite GetAssetObjectSprite(string path)
	{
		AssetBundle loadedBundle = GetLoadedBundle("Gui/gui");
		Sprite sprite = null;
		if (loadedBundle != null)
		{
			if (!path.Contains("Assets/"))
			{
				path = "Assets/Resources/" + path + ".png";
			}
			return loadedBundle.LoadAsset<Sprite>(path.ToLower());
		}
		return Resources.Load<Sprite>(path);
	}

	public Sprite GetSpriteFromAtlas(string path)
	{
		AssetBundle loadedBundle = GetLoadedBundle("Gui/gui");
		Sprite sprite = null;
		if (loadedBundle != null)
		{
			if (!path.Contains("Assets/"))
			{
				path = "Assets/Resources/" + path;
			}
			string[] array = path.Split("/");
			string text = array[^2];
			string text2 = array[^1];
			SpriteAtlas spriteAtlas = loadedBundle.LoadAsset<SpriteAtlas>(text);
			if (spriteAtlas != null)
			{
				sprite = spriteAtlas.GetSprite(text2);
			}
			if (sprite == null)
			{
				sprite = loadedBundle.LoadAsset<Sprite>(path.ToLower() + ".png");
			}
		}
		else
		{
			string[] array2 = path.Split("/");
			string path2 = array2[^2];
			string text3 = array2[^1];
			SpriteAtlas spriteAtlas2 = Resources.Load<SpriteAtlas>(path2);
			if (spriteAtlas2 != null)
			{
				sprite = spriteAtlas2.GetSprite(text3);
			}
			if (sprite == null)
			{
				sprite = Resources.Load<Sprite>(path);
			}
		}
		return sprite;
	}

	public Texture GetTexture(string path)
	{
		Texture texture = null;
		AssetBundle assetBundle = null;
		assetBundle = GetLoadedBundle("Gui/gui");
		if (assetBundle != null)
		{
			if (!path.Contains("Assets/"))
			{
				path = ((!path.Contains("MakeUp")) ? ("Assets/Resources/" + path + ".png") : ("Assets/Resources/" + path + ".tga"));
			}
			return assetBundle.LoadAsset<Texture>(path.ToLower());
		}
		return Resources.Load(path) as Texture;
	}

	public AssetObjectRefHolder SyncLoadAssetExt(string filePath, string path)
	{
		AssetObjectRefHolder assetObjectRefHolder = null;
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(path);
		AssetBundle assetBundle = GetLoadedBundle(fileNameWithoutExtension);
		if (assetBundle == null && prefabManifest[0] != null && assetBundle == null && prefabManifest[0].manifestData.TryGetValue(fileNameWithoutExtension, out var value))
		{
			assetBundle = AssetBundle.LoadFromFile(GetAssetResourcePath(filePath), 0u, value.offset);
			if (assetBundle != null)
			{
				m_LoadedBundle.Add(fileNameWithoutExtension, assetBundle);
			}
		}
		if (assetBundle != null)
		{
			assetObjectRefHolder = new AssetObjectRefHolder();
			fileNameWithoutExtension += ".prefab";
			assetObjectRefHolder.gameObject = assetBundle.LoadAsset<GameObject>(fileNameWithoutExtension);
			if (path.StartsWith("Prefab"))
			{
				assetObjectRefHolder.assetObjectRef = GetFashionResourceContain()?.AddCommonAsset(Path.GetFileNameWithoutExtension(path), assetObjectRefHolder.gameObject);
			}
			return assetObjectRefHolder;
		}
		assetObjectRefHolder = new AssetObjectRefHolder();
		assetObjectRefHolder.gameObject = Resources.Load<GameObject>(path);
		return assetObjectRefHolder;
	}

	public T SyncLoadAsset<T>(string assetbundleName, string path) where T : UnityEngine.Object
	{
		AssetBundle loadedBundle = GetLoadedBundle(assetbundleName);
		if (loadedBundle != null)
		{
			string text = Path.GetFileNameWithoutExtension(path);
			if (loadedBundle == GetLoadedBundle("Prefab/prefab"))
			{
				text += ".prefab";
			}
			return loadedBundle.LoadAsset<T>(text);
		}
		return Resources.Load<T>(path);
	}

	public IEnumerator AsyncLoadAsset<T>(string assetbundleName, string path, Action<T> callBack) where T : UnityEngine.Object
	{
		AssetBundle loadedBundle = GetLoadedBundle(assetbundleName);
		T obj;
		if (loadedBundle != null)
		{
			AssetBundleRequest req = loadedBundle.LoadAssetAsync<T>(Path.GetFileNameWithoutExtension(path));
			while (!req.isDone)
			{
				yield return null;
			}
			obj = req.asset as T;
		}
		else
		{
			ResourceRequest req2 = Resources.LoadAsync<T>(path);
			while (!req2.isDone)
			{
				yield return null;
			}
			obj = req2.asset as T;
		}
		callBack(obj);
	}

	public AnimationClipDescription GetAnimationClipList(RuntimeAnimatorController runtimeAnimator)
	{
		if (animationClipDescriptionList != null)
		{
			return animationClipDescriptionList.GetAnimationClipDescription(runtimeAnimator.name);
		}
		return null;
	}

	public AnimationClip GetAnimationClip(string animtionClipPath)
	{
		AssetBundle loadedBundle = GetLoadedBundle("Prefab/prefabanimtionclip");
		if (loadedBundle != null)
		{
			return loadedBundle.LoadAsset<AnimationClip>(animtionClipPath);
		}
		return null;
	}
}
