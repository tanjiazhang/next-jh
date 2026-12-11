using System;
using System.Collections;
using System.Collections.Generic;
using Excalibur;
using SweetPotato;
using UnityEngine;
using UnityEngine.Playables;

public class TimelineManager : MonoSingleton<TimelineManager>
{
	public GameObject m_TimeLineRoot;

	private Dictionary<string, MyTimeline> m_LoadedMyTimelines = new Dictionary<string, MyTimeline>();

	private bool isBlackScreen;

	public Action m_OnTimeLineFinished;

	private static List<Light> m_Lights = new List<Light>();

	public string m_LoadingTimeLine = "";

	protected override void Awake()
	{
		base.Awake();
		CreateRoot();
	}

	public void CreateRoot()
	{
		if (m_TimeLineRoot == null)
		{
			m_TimeLineRoot = new GameObject("TimeLineRoot");
			UnityEngine.Object.DontDestroyOnLoad(m_TimeLineRoot);
		}
	}

	public void LoadTimeLine(string timelineAssetPath, bool blackScreen = false)
	{
		StartCoroutine(AsyncLoadTimeLine(timelineAssetPath, blackScreen));
	}

	private void CloseLight(GameObject instance)
	{
	}

	public IEnumerator AsyncLoadTimeLine(string timelineAssetPath, bool blackScreen = false, Action<MyTimeline> callBack = null)
	{
		m_LoadingTimeLine = timelineAssetPath;
		string path = "Timeline/" + timelineAssetPath;
		if (timelineAssetPath.Contains("youying_root"))
		{
			path += "_mobile";
		}
		GameObject timelineObj = null;
		yield return ResourceManager.Instance.LoadAssetBundle("Timeline/timeline", "Timeline/timeline", 0u, 0uL);
		yield return ResourceManager.Instance.AsyncLoadAsset("Timeline/timeline", path, delegate(GameObject go)
		{
			timelineObj = go;
		});
		if (timelineObj == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("Resources {0} not exist", path);
			}
			m_LoadingTimeLine = "";
			yield break;
		}
		MonoSingleton<TimelineManager>.Instance.CreateRoot();
		GameObject gameObject = UnityEngine.Object.Instantiate(timelineObj, MonoSingleton<TimelineManager>.Instance.m_TimeLineRoot.transform);
		gameObject.name = timelineObj.name;
		CloseLight(gameObject);
		PlayableDirector componentInChildren = gameObject.transform.GetComponentInChildren<PlayableDirector>();
		if (componentInChildren == null)
		{
			if (Debuger.EnableLog)
			{
				Debuger.LogErrorFormat("PlayableDirector {0} not exist", gameObject.name);
			}
			UnityEngine.Object.DestroyImmediate(gameObject);
			m_LoadingTimeLine = "";
			yield break;
		}
		MyTimeline myTimeline = null;
		myTimeline = componentInChildren.transform.GetComponent<MyTimeline>();
		if (componentInChildren.extrapolationMode == DirectorWrapMode.None)
		{
			if (MainView.instance != null)
			{
				MainView.instance.gameObject.SetActivate(active: false);
			}
			componentInChildren.stopped += delegate(PlayableDirector playableDirector)
			{
				OnTimelineFinished(playableDirector, myTimeline);
			};
		}
		if (myTimeline != null)
		{
			myTimeline.m_TimeLineName = timelineAssetPath;
			m_LoadedMyTimelines[timelineAssetPath] = myTimeline;
		}
		else if (Debuger.EnableLog)
		{
			Debuger.LogErrorFormat("MyTimeline {0} not exist", timelineAssetPath);
		}
		callBack?.Invoke(myTimeline);
		yield return new WaitForSeconds(0.5f);
		yield return null;
		yield return null;
		m_LoadingTimeLine = "";
	}

	public void OnTimelineFinished(PlayableDirector playableDirector, MyTimeline myTimeline)
	{
		if (MainView.instance != null)
		{
			MainView.instance.gameObject.SetActivate(active: true);
		}
		if ((bool)WorldManager.Instance || WorldManager.Instance.m_IsModSetSceneLoadDistance)
		{
			WorldManager.Instance.UnSetSceneLoadDistance();
		}
		if (Debuger.EnableLog)
		{
			Debuger.Log("OnTimelineFinished " + playableDirector.transform.gameObject.name);
		}
		m_OnTimeLineFinished?.Invoke();
		if (myTimeline != null && !string.IsNullOrEmpty(myTimeline.m_TimeLineName) && WorldManager.Instance != null && WorldManager.Instance.m_PlayerEntity != null && !WorldManager.Instance.m_PlayerEntity.m_FinishedTimeLienPaths.Contains(myTimeline.m_TimeLineName))
		{
			WorldManager.Instance.m_PlayerEntity.m_FinishedTimeLienPaths.Add(myTimeline.m_TimeLineName);
		}
		foreach (KeyValuePair<string, MyTimeline> loadedMyTimeline in m_LoadedMyTimelines)
		{
			if (loadedMyTimeline.Value == myTimeline)
			{
				m_LoadedMyTimelines.Remove(loadedMyTimeline.Key);
				break;
			}
		}
		if (m_LoadedMyTimelines.Count == 0)
		{
			AssetBundle loadedBundle = ResourceManager.Instance.GetLoadedBundle("Timeline/timeline");
			if (loadedBundle != null)
			{
				loadedBundle.Unload(unloadAllLoadedObjects: true);
			}
		}
	}

	public void StopTimeline(string timelineAssetPath)
	{
		if (m_LoadedMyTimelines.TryGetValue(timelineAssetPath, out var myTimeline))
		{
			PlayableDirector componentInChildren = myTimeline.transform.GetComponentInChildren<PlayableDirector>();
			componentInChildren.stopped -= delegate(PlayableDirector playableDirector)
			{
				OnTimelineFinished(playableDirector, myTimeline);
			};
			componentInChildren.stopped += delegate(PlayableDirector playableDirector)
			{
				OnTimelineFinished(playableDirector, myTimeline);
			};
			myTimeline.StopTimeline();
			myTimeline.Stop();
			if (myTimeline != null && myTimeline.transform != null)
			{
				UnityEngine.Object.Destroy(myTimeline.transform.parent.gameObject);
			}
		}
	}

	public bool IsTimelineFinished(string timelineAssetPath)
	{
		if (m_LoadingTimeLine.Equals(timelineAssetPath))
		{
			return false;
		}
		if (m_LoadedMyTimelines.ContainsKey(timelineAssetPath) && m_LoadedMyTimelines[timelineAssetPath] != null)
		{
			return m_LoadedMyTimelines[timelineAssetPath].IsFinished();
		}
		return true;
	}

	public bool CheckHavePlaying()
	{
		bool result = true;
		foreach (KeyValuePair<string, MyTimeline> loadedMyTimeline in m_LoadedMyTimelines)
		{
			if (loadedMyTimeline.Value != null)
			{
				PlayableDirector playableDirector = null;
				playableDirector = loadedMyTimeline.Value.transform.GetComponent<PlayableDirector>();
				if ((loadedMyTimeline.Value.IsPlaying() && playableDirector.extrapolationMode == DirectorWrapMode.None) || (playableDirector.extrapolationMode == DirectorWrapMode.Hold && playableDirector.duration < playableDirector.time - 0.10000000149011612))
				{
					return false;
				}
			}
		}
		return result;
	}

	public MyTimeline GetMyTimeLine(string timelineAssetPath)
	{
		if (m_LoadedMyTimelines.ContainsKey(timelineAssetPath))
		{
			return m_LoadedMyTimelines[timelineAssetPath];
		}
		return null;
	}

	public bool IsTimeLineLoadFinished(string timelineAssetPath)
	{
		if (m_LoadedMyTimelines.ContainsKey(timelineAssetPath))
		{
			return true;
		}
		return false;
	}

	public void PauseTimeLine(string timelineAssetPath)
	{
		MyTimeline myTimeLine = GetMyTimeLine(timelineAssetPath);
		if ((bool)myTimeLine && (bool)myTimeLine.playableDirector)
		{
			myTimeLine.playableDirector.Pause();
		}
	}

	public void ResumeTimeLine(string timelineAssetPath)
	{
		MyTimeline myTimeLine = GetMyTimeLine(timelineAssetPath);
		if ((bool)myTimeLine && (bool)myTimeLine.playableDirector)
		{
			myTimeLine.playableDirector.Play();
		}
	}
}
