using System.Collections.Generic;
using SweetPotato;
using UnityEngine;

namespace GameScript.Scripts.Effect;

public class ShowEffect : MonoBehaviour
{
	public List<string> effecNames = new List<string>();

	public int count = 8;

	public int split = 4;

	public float showtime = 5f;

	public bool show = true;

	public List<AssetObjectRefHolder> createdObj = new List<AssetObjectRefHolder>();

	private float timer;

	private GameObject parent;

	private void Awake()
	{
		this.GetOrAddComponent<ResourceManager>();
		this.GetOrAddComponent<EffectManager>();
	}

	public void OnDestroy()
	{
		foreach (AssetObjectRefHolder item in createdObj)
		{
			item.Clear();
		}
	}

	private void Start()
	{
		int num = 0;
		parent = new GameObject();
		parent.transform.position = Vector3.zero;
		foreach (string effecName in effecNames)
		{
			string fileName = ResourcePath.SFXDir + effecName;
			LoadFinishedProcessor loadFinishedProcessor = new LoadFinishedProcessor();
			int value = num++;
			loadFinishedProcessor.callBack = delegate(Object obj, LoadFinishedProcessor _params)
			{
				GameObject obj2 = Object.Instantiate(obj) as GameObject;
				obj2.transform.SetParent(parent.transform);
				obj2.transform.position = Vector3.up + split * Vector3.forward * (value / count) + Vector3.left * split * (value % count);
				AssetObjectRefHolder item = new AssetObjectRefHolder(obj2, loadFinishedProcessor.assetObjectRef);
				createdObj.Add(item);
			};
			ResourceManager.Instance.LoadAssetAsync<GameObject>(fileName, loadFinishedProcessor);
		}
	}

	private void Update()
	{
		timer += Time.deltaTime;
		if (show && timer > showtime)
		{
			timer = 0f;
			parent.SetActivate(active: false);
			parent.SetActivate(active: true);
		}
	}
}
