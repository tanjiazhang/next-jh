using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using UnityEngine;

namespace ModSpace;

public class FormMgr : MonoSingleton<FormMgr>
{
	public Stack<Form> mFormStack = new Stack<Form>();

	public GameObject rootGo;

	public RectTransform tipRoot;

	private AssetBundle bundle;

	private bool isFirstCheck = true;

	public GameObject QuestPrototypeGridForm;

	private void Start()
	{
	}

	private void OnDestroy()
	{
		if (bundle != null)
		{
			bundle.Unload(unloadAllLoadedObjects: true);
			bundle = null;
		}
	}

	private void Update()
	{
		Singleton<DataMgr>.Instance.Update();
	}

	public void OpenQuestPrototypeGrid()
	{
		QuestPrototypeGridForm.SetActive(value: true);
	}

	public Form TopForm()
	{
		while (mFormStack.Count > 0)
		{
			Form form = ((mFormStack.Count > 0) ? mFormStack.Peek() : null);
			if (form == null)
			{
				mFormStack.Pop();
				continue;
			}
			return form;
		}
		return null;
	}

	public void LoadAssetBundle()
	{
		if (!isFirstCheck)
		{
			return;
		}
		isFirstCheck = false;
		if (bundle == null)
		{
			string assetResourcePath = ResourceManager.GetAssetResourcePath("ModGui/modgui");
			if (assetResourcePath.Length != 0)
			{
				bundle = AssetBundle.LoadFromFile(assetResourcePath);
			}
		}
	}

	public Form CreateForm(string name)
	{
		foreach (Form item in mFormStack)
		{
			if (item.gameObject.name.Contains(name) && !item.gameObject.active)
			{
				item.gameObject.SetActive(value: true);
				return item;
			}
		}
		LoadAssetBundle();
		GameObject gameObject = null;
		gameObject = ((!(bundle != null)) ? (Resources.Load("Mod/Gui/" + name) as GameObject) : bundle.LoadAsset<GameObject>(name));
		if (gameObject == null)
		{
			return null;
		}
		return Object.Instantiate(gameObject).GetComponent<Form>();
	}

	public Form CreateAndPushForm(string name)
	{
		Form form = CreateForm(name);
		PushForm(form);
		return form;
	}

	public virtual void PushForm(Form f)
	{
		if (!(f != null))
		{
			return;
		}
		if (rootGo != null)
		{
			f.gameObject.transform.SetParent(rootGo.transform);
		}
		else
		{
			rootGo = new GameObject("UIRoot");
			rootGo.transform.SetParent(base.gameObject.transform);
			rootGo.transform.SetSiblingIndex(0);
			f.gameObject.transform.SetParent(rootGo.transform);
		}
		int num = ((mFormStack.Count == 0) ? 1 : (mFormStack.Peek().Depth + 1));
		foreach (Form item in mFormStack)
		{
			if (item.Depth >= num)
			{
				num = item.Depth + 1;
			}
		}
		mFormStack.Push(f);
		f.SetDepth(num, 0);
		f.Open();
	}

	public bool IsTopmostFormType(FormType formType)
	{
		if (mFormStack.Count > 0 && mFormStack.Peek().GetFormType() == formType)
		{
			return true;
		}
		return false;
	}

	public void DeleteForm(Form f)
	{
		if (f != null)
		{
			mFormStack.Pop();
			Object.Destroy(f.gameObject);
		}
	}

	public void ShowTips(Vector3 pos, string text)
	{
		if (TipsForm.Instance == null)
		{
			CreateForm("TipNew");
		}
		TipsForm.Instance.ShowTips(pos, text);
	}

	public void CloseTopForm()
	{
		if (mFormStack.Count > 0)
		{
			mFormStack.Peek().Close();
		}
	}

	public void CloseAllForm()
	{
		while (mFormStack.Count > 0)
		{
			mFormStack.Peek()?.Close();
		}
	}
}
