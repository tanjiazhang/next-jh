using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Excalibur;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace SweetPotato;

public class FormManager : MonoBehaviour
{
	private static FormManager mInstance;

	private Transform m_selectedTip;

	private Camera mUiCamera;

	private List<Form> mCacheDeleteForms = new List<Form>();

	public Dictionary<int, UILayerStack> layerstacks = new Dictionary<int, UILayerStack>();

	public GameObject m_UIPool;

	private static List<string> m_NeedPoolForm;

	private List<GameObject> m_UIPoolList = new List<GameObject>();

	private List<UnityEngine.Object> m_UIPoolPrefabList = new List<UnityEngine.Object>();

	private int layerMask = -1;

	[HideInInspector]
	public static FormManager Instance => mInstance;

	public int unActiveLayerMask { get; set; }

	public int ActiveLayerMask { get; set; }

	public int NameGuilLayerMask { get; set; }

	public static void InitPoolForm()
	{
		m_NeedPoolForm = new List<string>();
		m_NeedPoolForm.Add("LearnViewNew");
		if (AppGame.Instance.graphicsMemoryLevel < GRAPHICMEMORY_LEVEL.GML_2)
		{
			m_NeedPoolForm.Add("NpcInformationView");
			m_NeedPoolForm.Add("MapAreaTipView");
		}
	}

	private void Awake()
	{
		mInstance = this;
		CreateUILayer<MainUILayer>("MainUILayer", 0);
		CreateUILayer<UILayerStack>("CinemaUILayer", 1);
		CreateUILayer<HintUILayer>("HintUILayer", 2);
		CreateUILayer<WaitingUILayer>("WaitingUILayer", 3);
		mUiCamera = GetComponentInParent<Camera>();
		if (m_UIPool == null)
		{
			m_UIPool = new GameObject("UI_POOL");
			m_UIPool.transform.parent = base.transform.parent;
		}
	}

	public void SceneCameraHide(bool isHide)
	{
		LayerMask.NameToLayer("Default");
	}

	private void Start()
	{
		unActiveLayerMask = LayerMask.NameToLayer("UnActiveGUILayer");
		ActiveLayerMask = LayerManager.GetLayerUI();
		NameGuilLayerMask = LayerMask.NameToLayer("UnitIconLayer");
		ShowNameGuilLayer(isShow: true);
		PreloadUIToPool();
		Sprite sprite = SelectableKeyListener.keySprite[13];
		m_selectedTip = CreateObject("m_selectedTip", base.transform);
		AddImage(m_selectedTip.gameObject, sprite);
	}

	private RectTransform CreateObject(string name, Transform parent)
	{
		GameObject obj = new GameObject(name);
		obj.AddComponent<RectTransform>();
		obj.transform.SetParent(parent, worldPositionStays: false);
		obj.transform.localPosition = Vector3.zero;
		obj.transform.localScale = Vector3.one;
		obj.transform.localRotation = Quaternion.identity;
		return obj.transform as RectTransform;
	}

	private void AddImage(GameObject obj, Sprite sprite)
	{
		if (!(sprite == null))
		{
			obj.AddComponent<CanvasRenderer>();
			Image image = obj.AddComponent<Image>();
			image.sprite = sprite;
			obj.GetComponent<RectTransform>().sizeDelta = new Vector2(image.sprite.rect.width, image.sprite.rect.height);
		}
	}

	public void MoveSelectedTip(Transform transform)
	{
		if (!(m_selectedTip == null))
		{
			m_selectedTip.transform.SetParent(transform, worldPositionStays: false);
			m_selectedTip.transform.localPosition = Vector3.zero;
			m_selectedTip.transform.localScale = Vector3.one;
			m_selectedTip.transform.localRotation = Quaternion.identity;
			m_selectedTip.SetAsLastSibling();
			m_selectedTip.SetActivate(WorldManager.Instance.IsShouBingMode);
		}
	}

	public void OnReset(bool isShoubingMode)
	{
		if (!(m_selectedTip == null))
		{
			m_selectedTip.transform.SetParent(base.transform, worldPositionStays: false);
			m_selectedTip.SetActivate(isShoubingMode);
		}
	}

	public void HideSelectedTip()
	{
		if (!(m_selectedTip == null))
		{
			m_selectedTip.SetActivate(active: false);
		}
	}

	private void Update()
	{
		Form form = MainUILayer.Instance.TopForm();
		if (!(form != null))
		{
			return;
		}
		if (Singleton<ExInputSystem>.Instance.GetKeyDown(KeyValue.Back) || (Gamepad.current != null && WorldManager.Instance.m_PlayerInputAction != null && WorldManager.Instance.m_PlayerInputAction.UI.QuXiao.WasPerformedThisFrame()))
		{
			form.ProcessEscKey();
		}
		if (Gamepad.current != null && WorldManager.Instance.m_PlayerInputAction != null)
		{
			if (WorldManager.Instance.m_PlayerInputAction.UI.SmallMenuToLeft.WasPerformedThisFrame())
			{
				form.ProcessMenuKey(MenuKeyPairMode.SMALLMENU_KEY, -1);
			}
			if (WorldManager.Instance.m_PlayerInputAction.UI.SmallMenuToRight.WasPerformedThisFrame())
			{
				form.ProcessMenuKey(MenuKeyPairMode.SMALLMENU_KEY, 1);
			}
			if (WorldManager.Instance.m_PlayerInputAction.UI.BigMenuToLeft.WasPerformedThisFrame())
			{
				form.ProcessMenuKey(MenuKeyPairMode.BIGMENU_KEY, -1);
			}
			if (WorldManager.Instance.m_PlayerInputAction.UI.BigMenuToRight.WasPerformedThisFrame())
			{
				form.ProcessMenuKey(MenuKeyPairMode.BIGMENU_KEY, 1);
			}
			if (WorldManager.Instance.m_PlayerInputAction.UI.Select.WasPerformedThisFrame())
			{
				form.ProcessMenuKey(MenuKeyPairMode.STAR_SELECT_KEY, -1);
			}
			if (WorldManager.Instance.m_PlayerInputAction.UI.Start.WasPerformedThisFrame())
			{
				form.ProcessMenuKey(MenuKeyPairMode.STAR_SELECT_KEY, 1);
			}
			if (WorldManager.Instance.m_PlayerInputAction.UI.ZhuiZongWuPin.WasPerformedThisFrame())
			{
				form.ProcessSelectableKey(SelectableKeyCode.Y);
			}
			if (WorldManager.Instance.m_PlayerInputAction.UI.KuaiSuShiYong.WasPerformedThisFrame())
			{
				form.ProcessSelectableKey(SelectableKeyCode.X);
			}
			if (WorldManager.Instance.m_PlayerInputAction.UI.Start.WasPerformedThisFrame())
			{
				form.ProcessSelectableKey(SelectableKeyCode.Start);
			}
			if (WorldManager.Instance.m_PlayerInputAction.UI.Select.WasPerformedThisFrame())
			{
				form.ProcessSelectableKey(SelectableKeyCode.Select);
			}
			if (WorldManager.Instance.m_PlayerInputAction.UI.LeftStickPress.WasPerformedThisFrame())
			{
				form.ProcessSelectableKey(SelectableKeyCode.LStick);
			}
			if (WorldManager.Instance.m_PlayerInputAction.UI.RighStickPress.WasPerformedThisFrame())
			{
				form.ProcessSelectableKey(SelectableKeyCode.RStick);
			}
			if (WorldManager.Instance.m_PlayerInputAction.UI.QueRen.WasPerformedThisFrame())
			{
				form.ProcessSelectableKey(SelectableKeyCode.A);
			}
		}
	}

	private void PreloadUIToPool()
	{
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		foreach (string item in m_NeedPoolForm)
		{
			UnityEngine.Object gui = ResourceManager.Instance.GetGui(item);
			if (gui != null)
			{
				m_UIPoolPrefabList.Add(gui);
			}
			if (gui == null && Debuger.EnableLog)
			{
				Debuger.LogFormat("PreloadUIToPool {0} is null ", item);
			}
		}
		stopwatch.Stop();
		if (Debuger.EnableLog)
		{
			Debuger.LogFormat("PreloadUIToPool use {0}ms", stopwatch.ElapsedMilliseconds);
		}
	}

	public void ShowNameGuilLayer(bool isShow)
	{
	}

	public GameObject QueryRoot()
	{
		return base.gameObject;
	}

	public Camera GetUiCamera()
	{
		return mUiCamera;
	}

	public void CreateUILayer<T>(string name, int layer) where T : UILayerStack
	{
		GameObject obj = new GameObject();
		obj.name = name;
		obj.transform.parent = base.transform;
		obj.transform.localPosition = Vector3.zero;
		obj.transform.localRotation = Quaternion.identity;
		obj.transform.localScale = Vector3.one;
		obj.layer = base.gameObject.layer;
		T val = obj.AddComponent<T>();
		val.Layer = layer;
		layerstacks.Add(layer, val);
	}

	public void ClearAllForms()
	{
		Form[] array = UnityEngine.Object.FindObjectsOfType<Form>();
		for (int i = 0; i < array.Length; i++)
		{
			DeleteForm(array[i]);
		}
		StopAllCoroutines();
		Dictionary<int, UILayerStack>.Enumerator enumerator = layerstacks.GetEnumerator();
		while (enumerator.MoveNext())
		{
			enumerator.Current.Value.ClearAllForms();
		}
		enumerator.Dispose();
		HintUILayer.Instance.Close();
	}

	public void UndoDeleteForm(Form form)
	{
		if (mCacheDeleteForms.Contains(form))
		{
			mCacheDeleteForms.Remove(form);
		}
	}

	public void DeleteForm(Form form)
	{
		if (!mCacheDeleteForms.Contains(form))
		{
			form.SetActivate(active: false);
			mCacheDeleteForms.Add(form);
		}
	}

	public void UpdateDelete()
	{
		if (mCacheDeleteForms.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < mCacheDeleteForms.Count; i++)
		{
			if (mCacheDeleteForms[i] != null && mCacheDeleteForms[i].gameObject != null)
			{
				if (m_UIPool != null && m_NeedPoolForm.Contains(mCacheDeleteForms[i].gameObject.name))
				{
					mCacheDeleteForms[i].SetActivate(active: false);
					m_UIPoolList.Add(mCacheDeleteForms[i].gameObject);
				}
				else
				{
					string sfxname = mCacheDeleteForms[i].gameObject.name;
					UnityEngine.Object.DestroyImmediate(mCacheDeleteForms[i].gameObject);
					ResourceManager.Instance.GetUIResourceContain()?.RemoveCommonAsset(sfxname);
				}
			}
		}
		mCacheDeleteForms.Clear();
	}

	private IEnumerator AsyncCreateForm(string prefabPathName, GameObject parent, Action<Form> callBack)
	{
		GameObject go = null;
		UnityEngine.Object prefab = null;
		yield return ResourceManager.Instance.GetGuiAsync(prefabPathName, delegate(GameObject gameObject)
		{
			prefab = gameObject;
		});
		if (prefab == null)
		{
			DebugManager.ExDebugLog(prefabPathName);
			yield break;
		}
		if (prefab != null)
		{
			go = ((!(parent != null)) ? (UnityEngine.Object.Instantiate(prefab) as GameObject) : (UnityEngine.Object.Instantiate(prefab, parent.transform) as GameObject));
		}
		if (go != null)
		{
			if (parent != null && go.transform.parent != parent.transform)
			{
				go.transform.SetParent(parent.transform);
			}
			go.transform.localScale = Vector3.one;
			go.transform.localPosition = Vector3.zero;
			go.transform.localRotation = Quaternion.identity;
			go.name = prefabPathName;
		}
		Form obj = ((go != null) ? go.GetComponent<Form>() : null);
		callBack(obj);
	}

	public void CreateFormAsync(string prefabPathName, GameObject parent, Action<Form> callBack)
	{
		StartCoroutine(AsyncCreateForm(prefabPathName, parent, callBack));
	}

	public Form Create(string prefabPathName, GameObject parent)
	{
		UnityEngine.Object obj = null;
		AssetObjectRef assetObjectRef = ResourceManager.Instance.GetUIResourceContain()?.GetAssetObjectRef(prefabPathName);
		if (assetObjectRef != null)
		{
			obj = assetObjectRef.Ref();
		}
		else
		{
			obj = ResourceManager.Instance.GetGui(prefabPathName);
			if (obj != null)
			{
				ResourceManager.Instance.GetUIResourceContain()?.AddCommonAsset(prefabPathName, obj);
			}
		}
		if (obj == null)
		{
			DebugManager.ExDebugLog(prefabPathName);
		}
		GameObject gameObject = null;
		if (obj != null)
		{
			gameObject = ((!(parent != null)) ? (UnityEngine.Object.Instantiate(obj) as GameObject) : (UnityEngine.Object.Instantiate(obj, parent.transform) as GameObject));
		}
		if (gameObject != null)
		{
			if (parent != null && gameObject.transform.parent != parent.transform)
			{
				gameObject.transform.SetParent(parent.transform);
			}
			gameObject.transform.localScale = Vector3.one;
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.identity;
			gameObject.name = prefabPathName;
		}
		if (!(gameObject != null))
		{
			return null;
		}
		return gameObject.GetComponent<Form>();
	}

	public Form Find(string formName)
	{
		Form result = null;
		GameObject gameObject = null;
		Form[] componentsInChildren = QueryRoot().GetComponentsInChildren<Form>(includeInactive: true);
		string text = formName + "(Clone)";
		Form[] array = componentsInChildren;
		foreach (Form form in array)
		{
			if (form.gameObject.name == formName || form.gameObject.name == text)
			{
				gameObject = form.gameObject;
				break;
			}
		}
		if (gameObject != null && !m_UIPoolList.Contains(gameObject))
		{
			result = gameObject.GetComponent<Form>();
		}
		return result;
	}

	public Form FindStack(string formName)
	{
		Form result = null;
		Transform transform = QueryRoot().transform.FindChildRecursivelyStack(formName, 2);
		UpdateDelete();
		if (transform != null && !m_UIPoolList.Contains(transform.gameObject))
		{
			result = transform.gameObject.GetComponent<Form>();
		}
		return result;
	}

	public Form FindFormInPool(string formName)
	{
		Form form = null;
		if (m_NeedPoolForm.Contains(formName) && m_UIPool != null)
		{
			for (int i = 0; i < m_UIPoolList.Count; i++)
			{
				GameObject gameObject = m_UIPoolList[i];
				if (gameObject != null && gameObject.name.Equals(formName))
				{
					form = gameObject.GetComponent<Form>();
					form.transform.SetAsLastSibling();
					m_UIPoolList.Remove(gameObject);
					break;
				}
			}
		}
		if (form == null)
		{
			for (int j = 0; j < mCacheDeleteForms.Count; j++)
			{
				if (!(mCacheDeleteForms[j] == null) && !(mCacheDeleteForms[j].gameObject == null) && mCacheDeleteForms[j].gameObject.name == formName && mCacheDeleteForms[j].IsClosed())
				{
					form = mCacheDeleteForms[j];
					mCacheDeleteForms.RemoveAt(j);
					break;
				}
			}
		}
		return form;
	}

	public Form GetForm(string formName, GameObject parent = null)
	{
		Form form = FindFormInPool(formName);
		if (form == null)
		{
			form = Instance.Create(formName, parent);
		}
		if (form != null)
		{
			if (parent != null)
			{
				if (form.gameObject.transform.parent != parent.transform)
				{
					form.gameObject.transform.SetParent(parent.transform);
				}
			}
			else if (form.gameObject.transform.parent != QueryRoot().transform)
			{
				form.gameObject.transform.SetParent(QueryRoot().transform);
			}
			form.gameObject.transform.localPosition = new Vector3(0f, 0f, -1000f);
			form.gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
		}
		return form;
	}

	public Form GetForm(FormType type)
	{
		foreach (KeyValuePair<int, UILayerStack> layerstack in layerstacks)
		{
			foreach (UILayerStack.FormDecs item in layerstack.Value.mFormStack)
			{
				if (item.form != null && item.form.GetFormType() == type)
				{
					return item.form;
				}
			}
		}
		return null;
	}

	public void ForcePopForm(Form form)
	{
		if (layerstacks == null)
		{
			return;
		}
		for (int i = 0; i < layerstacks.Count; i++)
		{
			UILayerStack uILayerStack = layerstacks[i];
			if (!(uILayerStack == null))
			{
				uILayerStack.ForceRemoveForm(form);
			}
		}
	}
}
