using System.Diagnostics;
using Cinemachine;
using SweetPotato;
using UnityEngine;

public class LoadComplete : MonoBehaviour
{
	private static bool isFirstEnterGame = true;

	public static void LoadSceneComplete()
	{
		GameObject gameObject = GameObject.Find("GameDrawManager");
		if (gameObject != null)
		{
			Object.DestroyImmediate(gameObject);
		}
		if (WorldManager.Instance.m_CurMapinfo.type == 3)
		{
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Restart();
			if (Debuger.EnableLog)
			{
				Debuger.LogFormat("LoadSceneComplete InitEntity end cost {0} ms", stopwatch.ElapsedMilliseconds);
			}
			TestManagedHeap.printMemory();
			AchievementTrigger.InitAchievementMap();
			stopwatch.Restart();
			WorldManager.Instance.LoadSceneComplete(isFromLogin: true);
			if (Debuger.EnableLog)
			{
				Debuger.LogFormat("LoadSceneComplete WorldManager.Instance.LoadSceneComplete end cost {0} ms", stopwatch.ElapsedMilliseconds);
			}
			stopwatch.Restart();
			LoadingLoginScene();
			AppGame.Instance.SetAntiAliasingFxaa(GameSaving.Instance.fxaa);
			if (Debuger.EnableLog)
			{
				Debuger.LogFormat("LoadSceneComplete LoadingLoginScene cost {0} ms", stopwatch.ElapsedMilliseconds);
			}
		}
		else
		{
			Stopwatch stopwatch2 = new Stopwatch();
			SetLoginVirtulCamera(enable: false);
			stopwatch2.Restart();
			WorldManager.Instance.LoadSceneComplete();
			if (Debuger.EnableLog)
			{
				Debuger.LogFormat("LoadSceneComplete WorldManager.Instance.LoadSceneComplete end cost {0} ms", stopwatch2.ElapsedMilliseconds);
			}
			if (PlayerController.Instance != null)
			{
				PlayerController.Instance.m_MeshComponent.SetObjectActive(state: true);
			}
			LoginViewNew.HideNewGameVirtualCamera();
		}
		if (AppGame.Instance != null)
		{
			AppGame.Instance.PostLoadScene();
		}
	}

	public static void LoadingLoginScene()
	{
		MainUILayer.Instance.FindOrElsePushForm(FormType.FORM_TYPE_LOGIN_NEW, "LoginViewNew");
		if (CameraControllerNew.Instance != null)
		{
			CameraControllerNew.Instance.enabled = false;
		}
		SetLoginVirtulCamera(enable: true);
	}

	public static void SetLoginVirtulCamera(bool enable)
	{
		if (enable)
		{
			Camera.main.transform.position = new Vector3(1161f, 421f, 1754f);
			GameObject gameObject = GameObject.Find("LoginOriginCamera");
			if (gameObject == null)
			{
				gameObject = new GameObject("LoginOriginCamera");
				gameObject.transform.position = Camera.main.transform.position;
				gameObject.transform.rotation = Quaternion.Euler(0f, -160f, 0f);
			}
			CinemachineVirtualCamera orAddComponent = gameObject.GetOrAddComponent<CinemachineVirtualCamera>();
			if (orAddComponent != null)
			{
				orAddComponent.enabled = true;
				orAddComponent.m_Lens.FieldOfView = 60f;
			}
			CinemachineBrain orAddComponent2 = Camera.main.GetOrAddComponent<CinemachineBrain>();
			if (orAddComponent2 != null)
			{
				orAddComponent2.m_DefaultBlend.m_Time = 2f;
				orAddComponent2.m_DefaultBlend.m_Style = CinemachineBlendDefinition.Style.EaseIn;
			}
		}
		else
		{
			GameObject gameObject2 = GameObject.Find("LoginOriginCamera");
			if (gameObject2 != null)
			{
				gameObject2.SetActive(value: false);
			}
			CinemachineBrain orAddComponent3 = Camera.main.GetOrAddComponent<CinemachineBrain>();
			if (orAddComponent3 != null)
			{
				orAddComponent3.m_DefaultBlend.m_Time = 0.5f;
			}
		}
	}
}
