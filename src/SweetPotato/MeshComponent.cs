using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace SweetPotato;

public class MeshComponent : MonoBehaviour
{
	public enum LoadState
	{
		Un_Load,
		Loading,
		Loaded
	}

	[HideInInspector]
	public static float VISIBLE_DIS_SQ = 400f;

	[HideInInspector]
	public bool m_isShowMesh = true;

	[HideInInspector]
	public bool m_isShowName = true;

	[HideInInspector]
	public GameObject m_MeshObject;

	public LoadState m_eLoadMeshStep;

	protected uint m_ResourceModeId;

	public int m_LoadBodyMeshCount;

	public GameObject hairGO;

	public LocatableController m_locatableController;

	private Action m_LoadMeshComplete;

	private bool m_JustLoad;

	public void Awake()
	{
		m_eLoadMeshStep = LoadState.Un_Load;
		if (m_MeshObject == null)
		{
			m_MeshObject = new GameObject();
			m_MeshObject.name = "Mesh";
			m_MeshObject.transform.parent = base.gameObject.transform;
			m_MeshObject.transform.localRotation = Quaternion.identity;
			m_MeshObject.transform.localPosition = Vector3.zero;
		}
	}

	public void OnDestroy()
	{
		UnLoadHair(hairGO);
		VISIBLE_DIS_SQ = 400f;
		m_isShowMesh = true;
		m_isShowName = true;
		m_MeshObject = null;
		m_eLoadMeshStep = LoadState.Un_Load;
		m_ResourceModeId = 0u;
	}

	public bool IsLoadComplete()
	{
		return m_eLoadMeshStep == LoadState.Loaded;
	}

	private void ShowMesh(bool isShowMesh)
	{
		base.gameObject.SetActivate(isShowMesh);
		if (m_MeshObject != null)
		{
			m_MeshObject.SetActivate(isShowMesh);
		}
	}

	public virtual void SetObjectActive(bool state, bool save = false)
	{
		ShowSelf(state, state);
	}

	private void ShowSelf(bool isShowMesh, bool isShowName)
	{
		m_isShowMesh = isShowMesh;
		ShowMesh(m_isShowMesh);
		if (m_isShowName != isShowName)
		{
			m_isShowName = isShowName;
		}
	}

	public void RemoveMesh()
	{
		base.gameObject.GetComponent<FashionComponent>().SetBody(0u);
		base.gameObject.GetComponent<FashionComponent>().SetHead(0u);
		base.gameObject.GetComponent<FashionComponent>().SetHair(0u);
		m_eLoadMeshStep = LoadState.Un_Load;
	}

	public int GetHairIdByPlayer()
	{
		int result = 0;
		GameObject partGameObject = base.gameObject.GetComponent<FashionComponent>().GetPartGameObject(FashionPartType.FashionPartType_Body);
		for (int i = 0; i < partGameObject.transform.childCount; i++)
		{
			if (partGameObject.transform.GetChild(i).name.Contains("hair"))
			{
				if (partGameObject.transform.GetChild(i) != null && partGameObject.transform.GetChild(i).name.Split("_").Length != 0)
				{
					result = int.Parse(partGameObject.transform.GetChild(i).name.Split("_")[0]);
				}
				return result;
			}
		}
		return result;
	}

	public List<Material> LoadHairMat()
	{
		if (hairGO == null)
		{
			return null;
		}
		List<Material> list = new List<Material>();
		SkinnedMeshRenderer[] componentsInChildren = hairGO.GetComponentsInChildren<SkinnedMeshRenderer>();
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
		{
			if (skinnedMeshRenderer.sharedMaterial.shader.name.Contains("PBR_Hair") && skinnedMeshRenderer.sharedMaterial.name.Contains("hair"))
			{
				list.Add(skinnedMeshRenderer.material);
			}
		}
		return list;
	}

	public string GetHairAssetName()
	{
		if (hairGO == null)
		{
			return string.Empty;
		}
		return hairGO.name.Split('|')[0];
	}

	public void UnLoadHair(GameObject hair)
	{
		base.gameObject.GetComponent<FashionComponent>().UnLoadPart(FashionPartType.FashionPartType_Hair);
		if (hair != null)
		{
			UnityEngine.Object.DestroyImmediate(hair);
		}
	}

	public void LoadHairByPlayer(int modelId)
	{
		string text = "";
		if ((m_locatableController.m_entity as PlayerEntity).m_PlayerPrototype.sex == 4)
		{
			text = "man";
		}
		else if ((m_locatableController.m_entity as PlayerEntity).m_PlayerPrototype.sex == 8)
		{
			text = "woman";
		}
		string path = $"Prefab/Creature/{text}_hero_hair/{modelId}_{text}_hero_hair";
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(path);
		GameObject gameObject = null;
		FashionComponent component = base.gameObject.GetComponent<FashionComponent>();
		GameObject partGameObject = component.GetPartGameObject(FashionPartType.FashionPartType_Body);
		for (int i = 0; i < partGameObject.transform.childCount; i++)
		{
			if (partGameObject.transform.GetChild(i).name.Contains("hair"))
			{
				hairGO = partGameObject.transform.GetChild(i).gameObject;
			}
			else if (partGameObject.transform.GetChild(i).name.Contains("head"))
			{
				gameObject = partGameObject.transform.GetChild(i).gameObject;
			}
		}
		if (!(hairGO != null) || !hairGO.name.Equals(fileNameWithoutExtension))
		{
			if (hairGO != null)
			{
				UnLoadHair(hairGO);
				hairGO = null;
			}
			Animator component2 = gameObject.GetComponent<Animator>();
			AssetObjectRefHolder assetObjectRefHolder = ResourceManager.Instance.SyncLoadAssetExt("Prefab/prefabs_merger", path);
			if (assetObjectRefHolder != null && assetObjectRefHolder.gameObject != null)
			{
				AnimationComponent animationComponent = PlayerController.Instance.m_AnimationComponent;
				hairGO = UnityEngine.Object.Instantiate(assetObjectRefHolder.gameObject, partGameObject.transform);
				hairGO.name = Path.GetFileNameWithoutExtension(path) + "|Dynamic";
				UnityHelper.SetGameObjectLayer(hairGO, PlayerController.Instance.gameObject.layer);
				hairGO.GetComponentsInChildren<Animator>()[0].runtimeAnimatorController = component2.runtimeAnimatorController;
				string curAnim = animationComponent.GetCurAnim();
				animationComponent.ReInit(STATE_ID.STATE_ID_NONE);
				animationComponent.PlayAnim(curAnim);
				component.SetPartFashion(FashionPartType.FashionPartType_Hair, hairGO, assetObjectRefHolder.assetObjectRef);
				PlayerController.Instance.SetAnimatorInfo();
			}
		}
	}

	public void LoadMesh(uint modeId, Action loadMeshComplete = null, bool justLoad = false)
	{
		m_LoadMeshComplete = loadMeshComplete;
		m_eLoadMeshStep = LoadState.Loading;
		m_ResourceModeId = modeId;
		m_JustLoad = justLoad;
		FashionComponent component = base.gameObject.GetComponent<FashionComponent>();
		if (component != null)
		{
			component.m_Root = m_MeshObject;
			component.SetBody(m_ResourceModeId, LoadBodyComplete);
			m_LoadBodyMeshCount++;
		}
	}

	public void LoadHead(uint headId)
	{
		FashionComponent component = base.gameObject.GetComponent<FashionComponent>();
		if (component != null)
		{
			component.SetHead(headId, LoadBodyComplete);
			m_LoadBodyMeshCount++;
		}
	}

	public void LoadHair(uint hairId)
	{
		FashionComponent component = base.gameObject.GetComponent<FashionComponent>();
		if (component != null)
		{
			component.SetHair(hairId, LoadBodyComplete);
			m_LoadBodyMeshCount++;
		}
	}

	public void RefreshWeapon()
	{
		FashionComponent component = base.gameObject.GetComponent<FashionComponent>();
		if (component != null)
		{
			component.SetWeapon(component.m_weaponId, LoadWeaponComplete, component.m_weaponParent);
		}
	}

	public void LoadWeapon(uint weaponId, string weaponPoint = "")
	{
		FashionComponent component = base.gameObject.GetComponent<FashionComponent>();
		if (component != null)
		{
			component.SetWeapon(weaponId, LoadWeaponComplete, weaponPoint);
		}
	}

	public uint GetWeapon()
	{
		FashionComponent component = base.gameObject.GetComponent<FashionComponent>();
		if (component != null)
		{
			return component.m_weaponId;
		}
		return 0u;
	}

	public void LoadWeaponComplete(GameObject go)
	{
		FashionComponent component = base.gameObject.GetComponent<FashionComponent>();
		if (component != null)
		{
			component.m_CallbackAll = null;
		}
		LocatableController component2 = base.gameObject.GetComponent<LocatableController>();
		if (component2 != null)
		{
			component2.LoadWeaponComplete(go);
		}
		int num = 0;
		if (go != null && go.transform.parent != null)
		{
			num = go.transform.parent.gameObject.layer;
		}
		if (num > 0)
		{
			Collider[] componentsInChildren = go.GetComponentsInChildren<Collider>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].gameObject.layer = num;
			}
		}
	}

	public void LoadBodyComplete(GameObject go)
	{
		LoadBodyComplete(go, null);
	}

	private void LoadBodyComplete(UnityEngine.Object obj, LoadFinishedProcessor _customParams)
	{
		m_LoadBodyMeshCount--;
		if (m_LoadBodyMeshCount <= 0)
		{
			m_eLoadMeshStep = LoadState.Loaded;
		}
		FashionComponent component = base.gameObject.GetComponent<FashionComponent>();
		if (component != null)
		{
			component.m_CallbackAll = null;
		}
		LocatableController component2 = base.gameObject.GetComponent<LocatableController>();
		if (component2 != null)
		{
			component2.LoadBodyComplete(obj, _customParams);
		}
		m_LoadMeshComplete?.Invoke();
		m_LoadMeshComplete = null;
	}
}
