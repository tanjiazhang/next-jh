using System.Collections;
using SweetPotato;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadSceneManager : MonoBehaviour
{
	public string scenePath;

	public static string GetResourceDir()
	{
		string text = "";
		if (Application.platform == RuntimePlatform.Android)
		{
			return "jar:file://" + Application.dataPath + "!/assets/";
		}
		if (Application.platform == RuntimePlatform.IPhonePlayer)
		{
			return "file://" + Application.dataPath + "/Raw/";
		}
		return Application.dataPath + "/StreamingAssets/Scene/";
	}

	private void Start()
	{
		SceneManager.sceneLoaded += LoadFinishedScene;
		SceneManager.sceneUnloaded += LoadUnLoadScene;
		StartCoroutine(LoadSceneItem());
	}

	private void Update()
	{
	}

	private void LoadUnLoadScene(Scene scene)
	{
		DebugManager.ExDebugLog(scene.name + " UnLoad");
	}

	private void LoadFinishedScene(Scene scene, LoadSceneMode mode)
	{
		DebugManager.ExDebugLog(scene.name + " Load, LoadSceneMode" + mode);
	}

	private IEnumerator LoadSceneItem()
	{
		yield return AssetBundle.LoadFromFileAsync(GetResourceDir() + scenePath + ".assetbundle");
		SceneManager.LoadSceneAsync(scenePath, LoadSceneMode.Single).allowSceneActivation = true;
	}
}
