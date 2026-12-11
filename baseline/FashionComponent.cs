using System;
using System.Globalization;
using SweetPotato;
using UnityEngine;

public class FashionComponent : MonoBehaviour
{
	public delegate void LoadFinishedCallback(GameObject obj);

	private enum LoadingFlag
	{
		IsLoadingBody = 1,
		IsLoadingHair = 2,
		IsLoadingWeapon = 4,
		IsLoadingHead = 8,
		IsLoadingMount = 0x10,
		IsLoadingHairColor = 0x20,
		IsLoadingBodyColor = 0x40,
		IsLoadingWeaponEffect = 0x80,
		IsLoadingSpecialEffect = 0x100,
		IsLoadingMountEffect = 0x200,
		IsLoadingPassage = 0x400,
		IsLoadingWeaponLeft = 0x800,
		IsLoadingWeaponRight = 0x1000,
		IsLoadingMonster = 0x2000,
		IsLoadingWeaponAttach = 0x4000
	}

	public GameObject m_Root;

	public static string weaponpoint = "DuanbingWuQi";

	public static string weaponattachpoint = "wingpoint";

	public uint m_weaponId;

	public string m_weaponParent;

	public uint m_weaponAttachId;

	public string m_weaponAttachParent;

	public string m_weaponEffect;

	public string m_weaponEffectParent;

	private long m_WeaponEffectHandle = -1L;

	private long m_WeaponEffectHandleLeft = -1L;

	private long m_WeaponEffectHandleRight = -1L;

	private long m_MountEffectHandle = -1L;

	private LoadFinishedCallback m_CallbackBody;

	public LoadFinishedCallback m_CallbackHair;

	public LoadFinishedCallback m_CallbackMount;

	public LoadFinishedCallback m_CallbackWeapon;

	public LoadFinishedCallback m_CallbackWeaponAttach;

	public LoadFinishedCallback m_CallbackHead;

	public LoadFinishedCallback m_CallbackMonster;

	public LoadFinishedCallback m_CallbackAll;

	public LoadFinishedCallback m_CallbackPassenger;

	private uint m_BodyCommand;

	private uint m_WeaponCommand;

	public LocatableController m_locatableController;

	private uint m_loadingFlag;

	private AssetObjectRefHolder[] fashionParts = new AssetObjectRefHolder[12];

	private string m_petSfx;

	private void Awake()
	{
		m_Root = base.gameObject;
	}

	private void Start()
	{
	}

	private void AddLoadingFlag(LoadingFlag flag, bool isAdd, GameObject go = null)
	{
		if (isAdd)
		{
			m_loadingFlag |= (uint)flag;
			return;
		}
		m_loadingFlag &= (uint)(~flag);
		if (m_loadingFlag == 0 && m_CallbackAll != null)
		{
			m_CallbackAll(go);
		}
	}

	private void OnDestroy()
	{
		for (int i = 0; i < 12; i++)
		{
			UnLoadPart((FashionPartType)i);
		}
	}

	public bool IsLoading()
	{
		return m_loadingFlag != 0;
	}

	public void SetWeaponActive(bool show)
	{
		GameObject partGameObject = GetPartGameObject(FashionPartType.FashionPartType_Weapon);
		if (partGameObject != null)
		{
			partGameObject.SetActive(show);
		}
	}

	public static Color ToColor(string colorName)
	{
		int num = int.Parse(colorName, NumberStyles.HexNumber);
		return new Color
		{
			a = (float)((double)(int)Convert.ToByte((num >> 24) & 0xFF) / 255.0),
			r = (float)((double)(int)Convert.ToByte((num >> 16) & 0xFF) / 255.0),
			g = (float)((double)(int)Convert.ToByte((num >> 8) & 0xFF) / 255.0),
			b = (float)((double)(int)Convert.ToByte(num & 0xFF) / 255.0)
		};
	}

	public static Color ToColor(uint colorValue)
	{
		return new Color
		{
			a = (float)((double)(int)Convert.ToByte((colorValue >> 24) & 0xFF) / 255.0),
			r = (float)((double)(int)Convert.ToByte((colorValue >> 16) & 0xFF) / 255.0),
			g = (float)((double)(int)Convert.ToByte((colorValue >> 8) & 0xFF) / 255.0),
			b = (float)((double)(int)Convert.ToByte(colorValue & 0xFF) / 255.0)
		};
	}

	public GameObject GetPartGameObject(FashionPartType partType)
	{
		if (fashionParts[(int)partType] == null)
		{
			return null;
		}
		return fashionParts[(int)partType].gameObject;
	}

	public void SetPartFashion(FashionPartType fashionPartType, GameObject obj, AssetObjectRef assetObjectRef)
	{
		UnLoadPart(fashionPartType);
		if (fashionParts[(int)fashionPartType] == null)
		{
			fashionParts[(int)fashionPartType] = new AssetObjectRefHolder();
		}
		fashionParts[(int)fashionPartType].assetObjectRef = assetObjectRef;
		fashionParts[(int)fashionPartType].gameObject = obj;
	}

	public void LoadFashionFunc(GameObject parentGO, string prefabPath, FashionPartType fashionPartType, LoadFinishedProcessor.LoadFinishedCallback callBack, bool isLow = false)
	{
		LoadFinishedCreateObject loadFinishedCreateObject = new LoadFinishedCreateObject();
		loadFinishedCreateObject.callBack = delegate(UnityEngine.Object obj, LoadFinishedProcessor processor)
		{
			SetPartFashion(fashionPartType, obj as GameObject, processor.assetObjectRef);
			DealObj(fashionParts[(int)fashionPartType].gameObject);
			callBack(obj, processor);
		};
		loadFinishedCreateObject.parentGameObject = parentGO;
		if (AppGame.Instance.graphicsMemoryLevel >= GRAPHICMEMORY_LEVEL.GML_2 || GameSaving.Instance.m_MeshQuality != 0)
		{
			prefabPath += "_sub";
		}
		string fileName = "Prefab/" + prefabPath;
		ResourceManager.Instance.LoadAssetAsync<GameObject>(fileName, loadFinishedCreateObject);
	}

	public void LoadHairComplete(UnityEngine.Object obj, LoadFinishedProcessor _customParams)
	{
		AddLoadingFlag(LoadingFlag.IsLoadingHair, isAdd: false);
		if (m_CallbackHair != null)
		{
			m_CallbackHair(GetPartGameObject(FashionPartType.FashionPartType_Hair));
		}
	}

	public void UnLoadPart(FashionPartType fashionPartType)
	{
		if (GetPartGameObject(fashionPartType) != null)
		{
			fashionParts[(int)fashionPartType].Clear();
		}
	}

	public void LoadHeadComplete(UnityEngine.Object obj, LoadFinishedProcessor customParams)
	{
		AddLoadingFlag(LoadingFlag.IsLoadingHead, isAdd: false);
		DealObj((GameObject)obj);
		if (m_CallbackHead != null)
		{
			m_CallbackHead((GameObject)obj);
		}
	}

	public void ShowWeapon(bool show)
	{
		GameObject partGameObject = GetPartGameObject(FashionPartType.FashionPartType_Weapon);
		if (partGameObject != null)
		{
			partGameObject.SetActivate(show);
		}
	}

	public void SetWeapon(uint weapon, LoadFinishedCallback callback = null, string point = "")
	{
		string text = point;
		if (text == "")
		{
			text = weaponpoint;
		}
		m_CallbackWeapon = callback;
		m_weaponId = weapon;
		if (weapon == 0)
		{
			LoadWeaponComplete(null, null);
			return;
		}
		m_weaponParent = text;
		AddLoadingFlag(LoadingFlag.IsLoadingWeapon, isAdd: true);
		WaitSetWeapon(weapon, text);
	}

	public void SetWeaponAttach(uint weaponAttach, LoadFinishedCallback callback = null, string point = "")
	{
		string text = point;
		if (text == "")
		{
			text = weaponattachpoint;
		}
		m_CallbackWeaponAttach = callback;
		if (weaponAttach == 0)
		{
			LoadWeaponAttachComplete(null, null);
			return;
		}
		m_weaponAttachId = weaponAttach;
		m_weaponAttachParent = text;
		AddLoadingFlag(LoadingFlag.IsLoadingWeaponAttach, isAdd: true);
		WaitSetWeaponAttach(weaponAttach, text);
	}

	public void SetHair(uint hair, LoadFinishedCallback callBack = null)
	{
		m_CallbackHair = callBack;
		if (hair == 0)
		{
			LoadHairComplete(null, null);
			return;
		}
		AddLoadingFlag(LoadingFlag.IsLoadingHair, isAdd: true);
		string prefabPath = "Creature/" + ResoureNode.GetPathById((int)hair);
		LoadFashionFunc(m_Root, prefabPath, FashionPartType.FashionPartType_Hair, LoadHairComplete);
	}

	public void SetHead(uint head, LoadFinishedCallback callBack = null)
	{
		m_CallbackHead = callBack;
		if (head == 0)
		{
			LoadHeadComplete(null, null);
			return;
		}
		AddLoadingFlag(LoadingFlag.IsLoadingHead, isAdd: true);
		string prefabPath = "Creature/" + ResoureNode.GetPathById((int)head);
		LoadFashionFunc(m_Root, prefabPath, FashionPartType.FashionPartType_Head, LoadHeadComplete);
	}

	public void LoadBodyComplete(UnityEngine.Object obj, LoadFinishedProcessor customParams)
	{
		m_BodyCommand = 0u;
		GameObject partGameObject = GetPartGameObject(FashionPartType.FashionPartType_Body);
		AddLoadingFlag(LoadingFlag.IsLoadingBody, isAdd: false, partGameObject);
		if (m_CallbackBody != null)
		{
			m_CallbackBody(partGameObject);
		}
		WaitSetWeapon(m_weaponId, m_weaponParent);
		WaitSetWeaponAttach(m_weaponAttachId, m_weaponAttachParent);
	}

	private bool LodProcess(GameObject obj)
	{
		if (obj == null)
		{
			return true;
		}
		bool flag = false;
		for (int i = 0; i < obj.transform.childCount; i++)
		{
			Transform child = obj.transform.GetChild(i);
			if (child.name.StartsWith("high"))
			{
				flag = true;
			}
			if (child.name.StartsWith("mid"))
			{
				UnityEngine.Object.DestroyImmediate(child.gameObject);
				flag = true;
			}
			if (child.name.StartsWith("low"))
			{
				UnityEngine.Object.DestroyImmediate(child.gameObject);
				flag = true;
			}
			if (!flag)
			{
				LodProcess(child.gameObject);
			}
		}
		return flag;
	}

	public void DealObj(GameObject obj)
	{
		if (!(obj == null) && obj.GetComponentInChildren<LODGroup>(includeInactive: true) == null)
		{
			LodProcess(obj);
		}
	}

	public void SetBody(uint body, LoadFinishedCallback callBack = null, bool isLow = false)
	{
		m_CallbackBody = callBack;
		if (body == 0)
		{
			LoadBodyComplete(null, null);
		}
		else if (m_BodyCommand != body)
		{
			m_BodyCommand = body;
			AddLoadingFlag(LoadingFlag.IsLoadingBody, isAdd: true);
			string prefabPath = "Creature/" + ResoureNode.GetPathById((int)body);
			LoadFashionFunc(m_Root, prefabPath, FashionPartType.FashionPartType_Body, LoadBodyComplete, isLow);
		}
	}

	public void LoadWeaponComplete(UnityEngine.Object obj, LoadFinishedProcessor _customParams)
	{
		m_WeaponCommand = 0u;
		AddLoadingFlag(LoadingFlag.IsLoadingWeapon, isAdd: false);
		GameObject partGameObject = GetPartGameObject(FashionPartType.FashionPartType_Weapon);
		if (obj != null)
		{
			((GameObject)obj).transform.localScale = new Vector3(1f, 1f, 1f);
		}
		if (m_CallbackWeapon != null)
		{
			m_CallbackWeapon(partGameObject);
		}
		partGameObject?.SetActivate(obj != null);
	}

	public void LoadWeaponAttachComplete(UnityEngine.Object obj, LoadFinishedProcessor _customParams)
	{
		AddLoadingFlag(LoadingFlag.IsLoadingWeaponAttach, isAdd: false);
		GameObject gameObject = GetPartGameObject(FashionPartType.FashionPartType_WeaponAttach);
		if (obj != null)
		{
			gameObject = (GameObject)obj;
			gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
		}
		if (m_CallbackWeaponAttach != null)
		{
			m_CallbackWeaponAttach(gameObject);
		}
		gameObject?.SetActivate(obj != null);
	}

	public void WaitSetWeapon(uint weapon, string parent)
	{
		if ((m_loadingFlag & 1) != 0 || (m_loadingFlag & 4) == 0)
		{
			return;
		}
		GameObject partGameObject = GetPartGameObject(FashionPartType.FashionPartType_Body);
		if (!(partGameObject == null))
		{
			GameObject gameObject = UnityHelper.FindContain(partGameObject, m_weaponParent);
			if (m_weaponParent == "root")
			{
				gameObject = m_Root;
			}
			if (gameObject == null || m_weaponId == 0)
			{
				AddLoadingFlag(LoadingFlag.IsLoadingWeapon, isAdd: false);
			}
			else if (m_WeaponCommand != weapon)
			{
				m_WeaponCommand = weapon;
				AddLoadingFlag(LoadingFlag.IsLoadingWeapon, isAdd: true);
				string prefabPath = "Creature/" + ResoureNode.GetPathById((int)m_weaponId);
				LoadFashionFunc(gameObject, prefabPath, FashionPartType.FashionPartType_Weapon, LoadWeaponComplete);
			}
		}
	}

	public void WaitSetWeaponAttach(uint weaponAttach, string parent)
	{
		if ((m_loadingFlag & 1) != 0 || (m_loadingFlag & 0x4000) == 0)
		{
			return;
		}
		GameObject partGameObject = GetPartGameObject(FashionPartType.FashionPartType_Body);
		if (!(partGameObject == null))
		{
			GameObject gameObject = UnityHelper.FindContain(partGameObject, parent);
			if (gameObject == null || weaponAttach == 0)
			{
				AddLoadingFlag(LoadingFlag.IsLoadingWeaponAttach, isAdd: false);
				return;
			}
			string prefabPath = "Creature/" + ResoureNode.GetPathById((int)weaponAttach);
			LoadFashionFunc(gameObject, prefabPath, FashionPartType.FashionPartType_WeaponAttach, LoadWeaponAttachComplete);
		}
	}

	public void LoadWeaponEffectComplete(UnityEngine.Object obj, LoadFinishedProcessor _params)
	{
		if (m_CallbackWeapon != null)
		{
			m_CallbackWeapon(obj as GameObject);
		}
		AddLoadingFlag(LoadingFlag.IsLoadingWeaponEffect, isAdd: false);
	}

	public bool TryFindSocketTransform(string socketInfo, out Transform socketTransform)
	{
		GameObject partGameObject = GetPartGameObject(FashionPartType.FashionPartType_Body);
		socketTransform = null;
		if (partGameObject == null)
		{
			return false;
		}
		string value = string.Empty;
		string text = socketInfo;
		if (socketInfo.Contains('|'))
		{
			string[] array = socketInfo.Split('|');
			value = array[0];
			text = array[1];
			if (string.IsNullOrWhiteSpace(value) || string.IsNullOrWhiteSpace(text))
			{
				return false;
			}
		}
		if (string.IsNullOrEmpty(value))
		{
			socketTransform = partGameObject.transform.FindChildRecursively(text);
		}
		else
		{
			foreach (Transform item in partGameObject.transform)
			{
				if (item.name.Contains(value))
				{
					socketTransform = item.FindChildRecursively(text);
					break;
				}
			}
		}
		return socketTransform != null;
	}
}
