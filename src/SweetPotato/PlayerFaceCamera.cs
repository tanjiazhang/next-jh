using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

namespace SweetPotato;

public class PlayerFaceCamera : MonoBehaviour
{
	private static PlayerFaceCamera mInstance;

	public Camera m_Camera;

	public float targetOGSize = 0.7f;

	public float targetFOV = 65f;

	public RenderTexture m_RenderTexture;

	public Transform m_CurrentLookObj;

	public Dictionary<int, AssetObjectRefHolder> m_LoadedMa = new Dictionary<int, AssetObjectRefHolder>();

	public Dictionary<string, AssetObjectRefHolder> m_LoadedWuqiTexiao = new Dictionary<string, AssetObjectRefHolder>();

	public List<int> m_Loading = new List<int>();

	public List<string> m_LoadingWuqiTexiao = new List<string>();

	public List<string> m_LoadingWuqi = new List<string>();

	public GameObject m_SunObj;

	private Action loadedMaAction;

	private Action loadedWuqiTexiaoAction;

	public Vector3[] modelPos;

	public Vector3[] modelRotationPos;

	public Vector3[] modelMaPos;

	public Vector3[] modelMaRotationPos;

	public Vector3[] modelWuqiPos;

	public Vector3[] modelWuqiRotationPos;

	public float fill = 1f;

	public int lerpSpeed = 50;

	[SerializeField]
	private float moveSpeed = 1f;

	public Transform root;

	public bool lookMa;

	public bool lookTexiao;

	private List<int> initialWeaponId = new List<int> { 45004, 45012, 45031, 45030 };

	private Dictionary<long, AssetObjectRefHolder> m_loadedInitialWeaponModel = new Dictionary<long, AssetObjectRefHolder>();

	public static PlayerFaceCamera Instance
	{
		get
		{
			if (mInstance == null)
			{
				GameObject obj = UnityEngine.Object.Instantiate(ResourceManager.Instance.GetPrefabMix<GameObject>("Prefab/Player/PlayerFaceCamera.prefab"));
				obj.name = "PlayerFaceCamera";
				UnityEngine.Object.DontDestroyOnLoad(obj);
			}
			return mInstance;
		}
		set
		{
			mInstance = value;
		}
	}

	private void Awake()
	{
		mInstance = this;
		m_Camera = GetComponent<Camera>();
		root.SetActivate(active: false);
		this.SetActivate(active: false);
	}

	private void CreateResource()
	{
		if (!(m_RenderTexture != null))
		{
			m_RenderTexture = new RenderTexture(Screen.width, Screen.height, GraphicsFormat.R8G8B8A8_SRGB, GraphicsFormat.D24_UNorm);
			m_RenderTexture.name = "PlayerFaceRT";
			m_RenderTexture.antiAliasing = 1;
			m_RenderTexture.filterMode = FilterMode.Bilinear;
			m_RenderTexture.Create();
			targetOGSize = 0.7f;
			m_Camera.targetTexture = m_RenderTexture;
			m_Camera.clearFlags = CameraClearFlags.Color;
			m_Camera.backgroundColor = new Color(0f, 0f, 0f, 0f);
			m_Camera.orthographicSize = targetOGSize;
		}
	}

	private void DestroyResource()
	{
		if (mInstance != null && m_RenderTexture != null)
		{
			m_RenderTexture.Release();
			m_RenderTexture = null;
		}
	}

	private void OnDestroy()
	{
		DestroyResource();
	}

	private void OnEnable()
	{
		uint lightLayer = 1u;
		Tools.HDRPLightToURPLight(base.gameObject, lightLayer);
		CreateResource();
	}

	private void OnDisable()
	{
		DestroyResource();
	}

	public void Show()
	{
		if (Instance == null)
		{
			Awake();
		}
		root.SetActivate(active: true);
		this.SetActivate(active: true);
		LookToPlayer();
		if (PlayerController.Instance != null)
		{
			PlayerController.Instance.m_HorseComponent?.HideHorse();
		}
	}

	public void ShowMa(int modelId, Action loadedMaAction)
	{
		if (Instance == null)
		{
			Awake();
		}
		this.loadedMaAction = loadedMaAction;
		this.SetActivate(active: true);
		LoadMaModel(modelId);
	}

	public void ShowWuqiTexiao(ItemPrototype prototype, Action loadedWuqiTexiaoAction)
	{
		if (Instance == null)
		{
			Awake();
		}
		this.loadedWuqiTexiaoAction = loadedWuqiTexiaoAction;
		this.SetActivate(active: true);
		if (m_loadedInitialWeaponModel.ContainsKey(prototype.subType) && m_loadedInitialWeaponModel[prototype.subType] != null)
		{
			LoadWuqiTexiaoModel(prototype);
		}
		else
		{
			LoadWuqiAndTexiao(prototype);
		}
	}

	public void ShowWuqi(ItemPrototype prototype, Action loadedWuqiAction)
	{
		if (Instance == null)
		{
			Awake();
		}
		root.SetActivate(active: true);
		this.SetActivate(active: true);
		loadedWuqiTexiaoAction = loadedWuqiAction;
		this.SetActivate(active: true);
		if (m_loadedInitialWeaponModel.ContainsKey(prototype.itemId) && m_loadedInitialWeaponModel[prototype.itemId] != null)
		{
			LookToWuqi(prototype.itemId);
		}
		else
		{
			LoadWuqi2(prototype);
		}
	}

	public void LookToPlayer()
	{
		m_CurrentLookObj = PlayerController.Instance.transform;
		root.position = m_CurrentLookObj.position;
		lookMa = false;
		lookTexiao = false;
	}

	public void LookToMa(int modelId)
	{
		foreach (KeyValuePair<int, AssetObjectRefHolder> item in m_LoadedMa)
		{
			item.Value.gameObject.SetActivate(active: false);
		}
		foreach (KeyValuePair<string, AssetObjectRefHolder> item2 in m_LoadedWuqiTexiao)
		{
			item2.Value.gameObject.SetActivate(active: false);
		}
		foreach (KeyValuePair<long, AssetObjectRefHolder> item3 in m_loadedInitialWeaponModel)
		{
			item3.Value.gameObject.SetActivate(active: false);
		}
		m_LoadedMa[modelId].gameObject.SetActivate(active: true);
		m_CurrentLookObj = m_LoadedMa[modelId].gameObject.transform;
		root.position = m_CurrentLookObj.position;
		m_CurrentLookObj.eulerAngles = new Vector3(0f, -64f, 0f);
		loadedMaAction?.Invoke();
		lookMa = true;
		lookTexiao = false;
		m_Camera.transform.position = modelMaPos[0];
		m_Camera.transform.eulerAngles = modelMaRotationPos[0];
	}

	public void LookToWuqi(long subtype)
	{
		foreach (KeyValuePair<string, AssetObjectRefHolder> item in m_LoadedWuqiTexiao)
		{
			item.Value.gameObject.SetActivate(active: false);
		}
		foreach (KeyValuePair<int, AssetObjectRefHolder> item2 in m_LoadedMa)
		{
			item2.Value.gameObject.SetActivate(active: false);
		}
		foreach (KeyValuePair<long, AssetObjectRefHolder> item3 in m_loadedInitialWeaponModel)
		{
			item3.Value.gameObject.SetActivate(active: false);
		}
		m_loadedInitialWeaponModel[subtype].gameObject.SetActivate(active: true);
		m_CurrentLookObj = m_loadedInitialWeaponModel[subtype].gameObject.transform;
		ParticleSystem[] componentsInChildren = m_CurrentLookObj.GetComponentsInChildren<ParticleSystem>(includeInactive: true);
		if (componentsInChildren != null)
		{
			ParticleSystem[] array = componentsInChildren;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Play();
			}
		}
		root.position = m_CurrentLookObj.position;
		if (ItemEquip.GetEntry(subtype).subTypeId != 3)
		{
			m_CurrentLookObj.eulerAngles = new Vector3(64f, -64f, 90f);
			m_CurrentLookObj.localPosition = Vector3.zero;
		}
		else
		{
			m_CurrentLookObj.eulerAngles = new Vector3(180f, -64f, 0f);
			m_CurrentLookObj.localPosition = new Vector3(0f, 0.4f, 0f);
		}
		loadedWuqiTexiaoAction?.Invoke();
		lookMa = false;
		lookTexiao = true;
		m_Camera.transform.position = modelWuqiPos[0];
		m_Camera.transform.eulerAngles = modelWuqiRotationPos[0];
	}

	public void LookToWuqiTexiao(string modelName, int subtype)
	{
		foreach (KeyValuePair<string, AssetObjectRefHolder> item in m_LoadedWuqiTexiao)
		{
			item.Value.gameObject.SetActivate(active: false);
		}
		foreach (KeyValuePair<int, AssetObjectRefHolder> item2 in m_LoadedMa)
		{
			item2.Value.gameObject.SetActivate(active: false);
		}
		foreach (KeyValuePair<long, AssetObjectRefHolder> item3 in m_loadedInitialWeaponModel)
		{
			item3.Value.gameObject.SetActivate(active: false);
		}
		m_loadedInitialWeaponModel[subtype].gameObject.SetActivate(active: true);
		m_LoadedWuqiTexiao[modelName].gameObject.SetActivate(active: true);
		m_CurrentLookObj = m_loadedInitialWeaponModel[subtype].gameObject.transform;
		root.position = m_CurrentLookObj.position;
		if (subtype != 5)
		{
			m_CurrentLookObj.eulerAngles = new Vector3(64f, -64f, 90f);
			m_CurrentLookObj.localPosition = Vector3.zero;
		}
		else
		{
			m_CurrentLookObj.eulerAngles = new Vector3(180f, -64f, 0f);
			m_CurrentLookObj.localPosition = new Vector3(0f, 0.4f, 0f);
		}
		loadedWuqiTexiaoAction?.Invoke();
		lookMa = false;
		lookTexiao = true;
		m_Camera.transform.position = modelWuqiPos[0];
		m_Camera.transform.eulerAngles = modelWuqiRotationPos[0];
	}

	public void LoadMaModel(int modelId)
	{
		if (m_LoadedMa.ContainsKey(modelId) && m_LoadedMa[modelId] != null)
		{
			LookToMa(modelId);
		}
		else
		{
			if (m_Loading.Contains(modelId))
			{
				return;
			}
			m_Loading.Add(modelId);
			string text = ResoureNode.GetPathById(modelId);
			if (AppGame.Instance.graphicsMemoryLevel >= GRAPHICMEMORY_LEVEL.GML_2 || GameSaving.Instance.m_MeshQuality != 0)
			{
				text += "_sub";
			}
			LoadFinishedCreateObject loadFinishedProcessor = new LoadFinishedCreateObject();
			loadFinishedProcessor.callBack = delegate(UnityEngine.Object obj, LoadFinishedProcessor param)
			{
				if (!m_LoadedMa.ContainsKey(modelId) || m_LoadedMa[modelId] == null)
				{
					m_LoadedMa[modelId] = new AssetObjectRefHolder();
				}
				m_LoadedMa[modelId].gameObject = obj as GameObject;
				m_LoadedMa[modelId].assetObjectRef = loadFinishedProcessor.assetObjectRef;
				Tools.SetLayer(m_LoadedMa[modelId].gameObject, LayerManager.layerPlayer);
				LookToMa(modelId);
				m_Loading.Remove(modelId);
			};
			loadFinishedProcessor.parentGameObject = AppGame.Instance.transform.gameObject;
			ResourceManager.Instance.LoadAssetAsync<GameObject>("Prefab/Creature/" + text, loadFinishedProcessor);
		}
	}

	public void LoadWuqiTexiaoModel(ItemPrototype prototype)
	{
		if (m_LoadedWuqiTexiao.ContainsKey(prototype.miscvalue1) && m_LoadedWuqiTexiao[prototype.miscvalue1] != null)
		{
			LookToWuqiTexiao(prototype.miscvalue1, prototype.subType);
		}
		else
		{
			if (m_LoadingWuqiTexiao.Contains(prototype.miscvalue1))
			{
				return;
			}
			float result = 0f;
			float.TryParse(prototype.miscvalue2, out result);
			result = ((result == 0f) ? 1f : result);
			m_LoadingWuqiTexiao.Add(prototype.miscvalue1);
			string fileName = ResourcePath.SFXDir + prototype.miscvalue1;
			LoadFinishedCreateObject loadFinishedProcessor = new LoadFinishedCreateObject();
			loadFinishedProcessor.callBack = delegate(UnityEngine.Object obj, LoadFinishedProcessor param)
			{
				if (!m_LoadedWuqiTexiao.ContainsKey(prototype.miscvalue1) || m_LoadedWuqiTexiao[prototype.miscvalue1] == null)
				{
					m_LoadedWuqiTexiao[prototype.miscvalue1] = new AssetObjectRefHolder();
				}
				m_LoadedWuqiTexiao[prototype.miscvalue1].assetObjectRef = loadFinishedProcessor.assetObjectRef;
				m_LoadedWuqiTexiao[prototype.miscvalue1].gameObject = obj as GameObject;
				Tools.SetLayer(m_LoadedWuqiTexiao[prototype.miscvalue1].gameObject, LayerManager.layerPlayer);
				m_LoadedWuqiTexiao[prototype.miscvalue1].gameObject.transform.localScale = Vector3.one;
				LookToWuqiTexiao(prototype.miscvalue1, prototype.subType);
				m_LoadingWuqiTexiao.Remove(prototype.miscvalue1);
			};
			if (prototype.subType == 5)
			{
				Transform transform = m_loadedInitialWeaponModel[prototype.subType].gameObject.transform.FindChildRecursively("Bip001 R Forearm");
				if (transform != null)
				{
					loadFinishedProcessor.parentGameObject = transform.gameObject;
				}
				else
				{
					loadFinishedProcessor.parentGameObject = m_loadedInitialWeaponModel[prototype.subType].gameObject;
				}
			}
			else
			{
				loadFinishedProcessor.parentGameObject = m_loadedInitialWeaponModel[prototype.subType].gameObject;
			}
			ResourceManager.Instance.LoadEffectAsync<GameObject>(fileName, loadFinishedProcessor);
		}
	}

	private void LoadWuqi2(ItemPrototype prototype)
	{
		int appearanceByShenFenXianId = (int)prototype.GetAppearanceByShenFenXianId(WorldManager.Instance.m_CharacterLine);
		string weaponPrefabPath = ResoureNode.GetPathById(appearanceByShenFenXianId);
		if (AppGame.Instance.graphicsMemoryLevel >= GRAPHICMEMORY_LEVEL.GML_2 || GameSaving.Instance.m_MeshQuality != 0)
		{
			weaponPrefabPath += "_sub";
		}
		if ((m_loadedInitialWeaponModel.ContainsKey(prototype.itemId) && m_loadedInitialWeaponModel[prototype.itemId] != null) || m_LoadingWuqi.Contains(weaponPrefabPath))
		{
			return;
		}
		m_LoadingWuqi.Add(weaponPrefabPath);
		LoadFinishedCreateObject loadFinishedProcessor = new LoadFinishedCreateObject();
		loadFinishedProcessor.callBack = delegate(UnityEngine.Object obj, LoadFinishedProcessor param)
		{
			if (!m_loadedInitialWeaponModel.ContainsKey(prototype.itemId) || m_loadedInitialWeaponModel[prototype.itemId] == null)
			{
				m_loadedInitialWeaponModel[prototype.itemId] = new AssetObjectRefHolder();
			}
			m_loadedInitialWeaponModel[prototype.itemId].assetObjectRef = loadFinishedProcessor.assetObjectRef;
			m_loadedInitialWeaponModel[prototype.itemId].gameObject = obj as GameObject;
			Tools.SetLayer(m_loadedInitialWeaponModel[prototype.itemId].gameObject, LayerManager.layerPlayer);
			m_LoadingWuqi.Remove(weaponPrefabPath);
			LookToWuqi(prototype.itemId);
		};
		loadFinishedProcessor.parentGameObject = AppGame.Instance.transform.gameObject;
		ResourceManager.Instance.LoadAssetAsync<GameObject>("Prefab/Creature/" + weaponPrefabPath, loadFinishedProcessor);
	}

	private void LoadWuqiAndTexiao(ItemPrototype prototype)
	{
		int id = 0;
		ItemPrototype itemPrototype = ItemPrototype.GetItemPrototype(initialWeaponId[prototype.subType - 2]);
		if (itemPrototype != null)
		{
			id = (int)itemPrototype.GetAppearanceByShenFenXianId(WorldManager.Instance.m_CharacterLine);
		}
		string weaponPrefabPath = ResoureNode.GetPathById(id);
		if (AppGame.Instance.graphicsMemoryLevel >= GRAPHICMEMORY_LEVEL.GML_2 || GameSaving.Instance.m_MeshQuality != 0)
		{
			weaponPrefabPath += "_sub";
		}
		if ((m_loadedInitialWeaponModel.ContainsKey(prototype.subType) && m_loadedInitialWeaponModel[prototype.subType] != null) || m_LoadingWuqi.Contains(weaponPrefabPath))
		{
			return;
		}
		m_LoadingWuqi.Add(weaponPrefabPath);
		LoadFinishedCreateObject loadFinishedProcessor = new LoadFinishedCreateObject();
		loadFinishedProcessor.callBack = delegate(UnityEngine.Object obj, LoadFinishedProcessor param)
		{
			if (!m_loadedInitialWeaponModel.ContainsKey(prototype.subType) || m_loadedInitialWeaponModel[prototype.subType] == null)
			{
				m_loadedInitialWeaponModel[prototype.subType] = new AssetObjectRefHolder();
			}
			m_loadedInitialWeaponModel[prototype.subType].assetObjectRef = loadFinishedProcessor.assetObjectRef;
			m_loadedInitialWeaponModel[prototype.subType].gameObject = obj as GameObject;
			Tools.SetLayer(m_loadedInitialWeaponModel[prototype.subType].gameObject, LayerManager.layerPlayer);
			m_LoadingWuqi.Remove(weaponPrefabPath);
			LoadWuqiTexiaoModel(prototype);
		};
		loadFinishedProcessor.parentGameObject = AppGame.Instance.transform.gameObject;
		ResourceManager.Instance.LoadAssetAsync<GameObject>("Prefab/Creature/" + weaponPrefabPath, loadFinishedProcessor);
	}

	private void Update()
	{
		if (m_Camera.orthographicSize != targetOGSize)
		{
			if (Mathf.Abs(m_Camera.orthographicSize - targetOGSize) <= 0.001f)
			{
				m_Camera.orthographicSize = targetOGSize;
			}
			else
			{
				m_Camera.orthographicSize = Mathf.Lerp(m_Camera.orthographicSize, targetOGSize, 1f * Time.unscaledDeltaTime);
			}
		}
	}

	public void OnLerpPos()
	{
		if (lookMa)
		{
			m_Camera.transform.DOLocalMove(Vector3.Lerp(modelMaPos[0], modelMaPos[1], fill), moveSpeed);
			m_Camera.transform.DOLocalRotate(Vector3.Lerp(modelMaRotationPos[0], modelMaRotationPos[1], fill), moveSpeed);
		}
		else if (lookTexiao)
		{
			m_Camera.transform.DOLocalMove(Vector3.Lerp(modelWuqiPos[0], modelWuqiPos[1], fill), moveSpeed);
			m_Camera.transform.DOLocalRotate(Vector3.Lerp(modelWuqiRotationPos[0], modelWuqiRotationPos[1], fill), moveSpeed);
		}
		else
		{
			m_Camera.transform.DOLocalMove(Vector3.Lerp(modelPos[0], modelPos[1], fill), moveSpeed);
			m_Camera.transform.DOLocalRotate(Vector3.Lerp(modelRotationPos[0], modelRotationPos[1], fill), moveSpeed);
		}
	}

	public void RevertPos()
	{
		if (lookMa)
		{
			m_Camera.transform.DOLocalMove(Vector3.Lerp(modelMaPos[0], modelMaPos[1], 0f), 0.1f);
			m_Camera.transform.DOLocalRotate(Vector3.Lerp(modelMaRotationPos[0], modelMaRotationPos[1], 0f), 0.1f);
		}
		else if (lookTexiao)
		{
			m_Camera.transform.DOLocalMove(Vector3.Lerp(modelWuqiPos[0], modelWuqiPos[1], 0f), 0.1f);
			m_Camera.transform.DOLocalRotate(Vector3.Lerp(modelWuqiRotationPos[0], modelWuqiRotationPos[1], 0f), 0.1f);
		}
		else
		{
			m_Camera.transform.DOLocalMove(Vector3.Lerp(modelPos[0], modelPos[1], 0f), 0.1f);
			m_Camera.transform.DOLocalRotate(Vector3.Lerp(modelRotationPos[0], modelRotationPos[1], 0f), 0.1f);
		}
	}

	public void Hide()
	{
		RenderTexture active = RenderTexture.active;
		RenderTexture.active = m_RenderTexture;
		GL.Clear(clearDepth: true, clearColor: true, Color.clear);
		RenderTexture.active = active;
		root.SetActivate(active: false);
		this.SetActivate(active: false);
	}

	public void ClearModels()
	{
		foreach (KeyValuePair<int, AssetObjectRefHolder> item in m_LoadedMa)
		{
			item.Value.Clear();
		}
		m_LoadedMa.Clear();
		foreach (KeyValuePair<long, AssetObjectRefHolder> item2 in m_loadedInitialWeaponModel)
		{
			item2.Value.Clear();
		}
		m_loadedInitialWeaponModel.Clear();
		foreach (KeyValuePair<string, AssetObjectRefHolder> item3 in m_LoadedWuqiTexiao)
		{
			item3.Value.Clear();
		}
		m_LoadedWuqiTexiao.Clear();
		m_Loading.Clear();
		m_LoadingWuqiTexiao.Clear();
		m_LoadingWuqi.Clear();
	}
}
