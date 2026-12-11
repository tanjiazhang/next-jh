using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
	public enum LoadStep
	{
		Check_Load,
		Load_Begin,
		Load_Finished,
		Check_UnLoad,
		UnLoad_Begin,
		UnLoad_Finished
	}

	public string sceneName;

	public float RemoveSceneDist = 150f;

	public float AddSceneDist = 100f;

	private AssetBundle assetBundle;

	private Bounds playerBounds = new Bounds(Vector3.zero, new Vector3(float.NegativeInfinity, float.NegativeInfinity, float.NegativeInfinity));

	private Vector3 InValidSize = new Vector3(float.NegativeInfinity, float.NegativeInfinity, float.NegativeInfinity);

	public bool m_bIsContainHero;

	public LoadStep m_LoadStep;

	public Bounds SceneBounds { get; set; }

	public bool IsLoading => m_LoadStep == LoadStep.Load_Begin;

	private void Start()
	{
		BoxCollider component = base.gameObject.GetComponent<BoxCollider>();
		SceneBounds = component.bounds;
		component.enabled = false;
	}

	private void OnDestroy()
	{
		StopAllCoroutines();
	}

	public Bounds GetBounds(Vector3 pos1, Vector3 pos2)
	{
		playerBounds.center = Vector3.zero;
		playerBounds.size = InValidSize;
		playerBounds.Encapsulate(pos1);
		playerBounds.Encapsulate(pos2);
		return playerBounds;
	}

	public void BeginRemoveScene()
	{
		StartCoroutine("UnLoadSceneItem");
	}

	private IEnumerator UnLoadSceneItem()
	{
		yield return SceneManager.UnloadSceneAsync(sceneName);
		yield return new WaitForSeconds(0.2f);
		m_LoadStep = LoadStep.UnLoad_Finished;
	}

	public void BeginLoadScene()
	{
		if (Debuger.EnableLog)
		{
			Debuger.Log("BeginLoadScene:" + base.gameObject.name);
		}
		StartCoroutine("LoadSceneItem");
	}
}
