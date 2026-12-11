using System.Collections;
using System.Collections.Generic;
using CTS;
using ProceduralWorlds.HDRPTOD;
using SweetPotato;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.SceneManagement;

public class FPSDisplay : MonoBehaviour
{
	public float updateInterval = 0.5f;

	private float accum;

	private int frames;

	private float timeLeft;

	private float avgfps;

	private int fpscount;

	private GUIStyle style;

	private HDAdditionalCameraData hdAdditionalCameraData;

	private GameObject gameObject1;

	private GameObject gameObject2;

	private GameObject frustumCulling;

	public GameSaving.PIC_QUALITY m_Quality = GameSaving.PIC_QUALITY.PQ_HIGH;

	private GameSaving.PIC_QUALITY m_CurQuality = GameSaving.PIC_QUALITY.PQ_HIGH;

	public float fps;

	private int m_ShadowCount;

	public float percentValue = 50f;

	public HDAdditionalLightData mainLightData;

	private void Start()
	{
		gameObject1 = GameObject.Find("tiejiangpu11111");
		this.gameObject2 = GameObject.Find("tiejiangpu11111_Combine");
		gameObject1?.SetActive(value: false);
		this.gameObject2?.SetActive(value: false);
		if (Debuger.EnableLog)
		{
			Debuger.Log("graphicsDeviceName:" + SystemInfo.graphicsDeviceName);
		}
		if (Debuger.EnableLog)
		{
			Debuger.Log("graphicsDeviceID:" + SystemInfo.graphicsDeviceID);
		}
		if (Debuger.EnableLog)
		{
			Debuger.Log("graphicsDeviceType:" + SystemInfo.graphicsDeviceType);
		}
		if (Debuger.EnableLog)
		{
			Debuger.Log("graphicsDeviceVendor:" + SystemInfo.graphicsDeviceVendor);
		}
		if (Debuger.EnableLog)
		{
			Debuger.Log("graphicsDeviceVendorID:" + SystemInfo.graphicsDeviceVendorID);
		}
		if (Debuger.EnableLog)
		{
			Debuger.Log("graphicsDeviceVersion:" + SystemInfo.graphicsDeviceVersion);
		}
		if (Debuger.EnableLog)
		{
			Debuger.Log("graphicsMemorySize:" + SystemInfo.graphicsMemorySize);
		}
		timeLeft = updateInterval;
		style = new GUIStyle();
		style.fontSize = 40;
		style.normal.textColor = Color.red;
		HDRPTimeOfDay component = GetComponent<HDRPTimeOfDay>();
		component.m_enableSeasons = false;
		component.m_enableTimeOfDaySystem = false;
		component.UseAmbientAudio = false;
		component.UseRayTracing = false;
		component.TimeOfDayPostFxProfile.TimeOfDayPostFXData.m_postProcessingQuality = GeneralQuality.Low;
		component.TimeOfDayProfile.UnderwaterOverrideData.m_useOverrides = false;
		component.UseWeatherFX = false;
		GameObject gameObject = GameObject.Find("Wind Zone");
		if (gameObject != null)
		{
			gameObject.SetActive(value: false);
		}
		GameObject gameObject2 = GameObject.Find("Weather Blend Volume");
		if (gameObject2 != null)
		{
			gameObject2.SetActive(value: false);
		}
		GameObject gameObject3 = GameObject.Find("Preset Manager");
		if (gameObject3 != null)
		{
			gameObject3.SetActive(value: false);
		}
	}

	private void OnGUI()
	{
		GUI.Label(new Rect(10f, 40f, 100f, 20f), "FPS: " + fps, style);
		GUI.Label(new Rect(10f, 80f, 100f, 20f), "AVG FPS: " + avgfps / (float)fpscount, style);
		GUI.Label(new Rect(10f, 120f, 100f, 20f), "percentValue: " + percentValue, style);
		GUI.Label(new Rect(10f, 200f, 100f, 20f), "fbl: " + Screen.currentResolution.width + "*" + Screen.currentResolution.height, style);
	}

	public float SetDynamicResolutionScalePCT()
	{
		return percentValue;
	}

	private void Update()
	{
		if (m_Quality != m_CurQuality)
		{
			SetPicture();
		}
		if (mainLightData != null)
		{
			mainLightData.RequestSubShadowMapRendering(0);
			m_ShadowCount++;
			if (m_ShadowCount == 50)
			{
				mainLightData.RequestSubShadowMapRendering(1);
			}
			else if (m_ShadowCount == 100)
			{
				mainLightData.RequestSubShadowMapRendering(2);
			}
			else if (m_ShadowCount == 150)
			{
				mainLightData.RequestSubShadowMapRendering(3);
				m_ShadowCount = 0;
			}
		}
		timeLeft -= Time.deltaTime;
		accum += Time.timeScale / Time.deltaTime;
		frames++;
		if ((double)timeLeft <= 0.0)
		{
			fps = accum / (float)frames;
			_ = $"{fps:F2} FPS";
			timeLeft = updateInterval;
			accum = 0f;
			frames = 0;
			fpscount++;
			avgfps += fps;
		}
		UpdateKey();
	}

	public void SetPicture()
	{
		Tools.SetPictureQuality(m_Quality);
		m_CurQuality = m_Quality;
	}

	public IEnumerator LoadSceneSmall()
	{
		AsyncOperation asyncOperation = SceneManager.LoadSceneAsync(2);
		while (!asyncOperation.isDone)
		{
			yield return null;
		}
		GameObject[] rootGameObjects = SceneManager.GetActiveScene().GetRootGameObjects();
		foreach (GameObject gameObject in rootGameObjects)
		{
			if (gameObject.name == "Main Camera")
			{
				Object.Destroy(gameObject);
			}
		}
	}

	public bool UpdateKey()
	{
		if (Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.F1))
		{
			Scene[] allScenes = SceneManager.GetAllScenes();
			for (int i = 0; i < allScenes.Length; i++)
			{
				Scene scene = allScenes[i];
				if (!scene.name.StartsWith("art_6_world_scenebig_"))
				{
					continue;
				}
				GameObject[] rootGameObjects = scene.GetRootGameObjects();
				bool active = !rootGameObjects[0].activeSelf;
				GameObject[] array = rootGameObjects;
				foreach (GameObject gameObject in array)
				{
					if (gameObject != null)
					{
						gameObject.SetActive(active);
					}
				}
			}
			return true;
		}
		if (Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.F2))
		{
			Scene[] allScenes2 = SceneManager.GetAllScenes();
			for (int k = 0; k < allScenes2.Length; k++)
			{
				Scene scene2 = allScenes2[k];
				if (!scene2.name.StartsWith("art_6_world_scenetiny_"))
				{
					continue;
				}
				GameObject[] rootGameObjects2 = scene2.GetRootGameObjects();
				bool active2 = !rootGameObjects2[0].activeSelf;
				GameObject[] array = rootGameObjects2;
				foreach (GameObject gameObject2 in array)
				{
					if (gameObject2 != null)
					{
						gameObject2.SetActive(active2);
					}
				}
			}
			return true;
		}
		if (Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.F3))
		{
			Scene[] allScenes3 = SceneManager.GetAllScenes();
			for (int l = 0; l < allScenes3.Length; l++)
			{
				Scene scene3 = allScenes3[l];
				if (!scene3.name.StartsWith("art_6_world_terrain_"))
				{
					continue;
				}
				GameObject[] rootGameObjects3 = scene3.GetRootGameObjects();
				bool active3 = !rootGameObjects3[0].activeSelf;
				GameObject[] array = rootGameObjects3;
				foreach (GameObject gameObject3 in array)
				{
					if (gameObject3 != null)
					{
						gameObject3.SetActive(active3);
					}
				}
			}
			return true;
		}
		if (Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.F4))
		{
			Scene[] allScenes4 = SceneManager.GetAllScenes();
			for (int m = 0; m < allScenes4.Length; m++)
			{
				Scene scene4 = allScenes4[m];
				if (!scene4.name.StartsWith("art_6_world_scenebiglp_"))
				{
					continue;
				}
				GameObject[] rootGameObjects4 = scene4.GetRootGameObjects();
				bool active4 = !rootGameObjects4[0].activeSelf;
				GameObject[] array = rootGameObjects4;
				foreach (GameObject gameObject4 in array)
				{
					if (gameObject4 != null)
					{
						gameObject4.SetActive(active4);
					}
				}
			}
			return true;
		}
		if (Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.F5))
		{
			Scene[] allScenes5 = SceneManager.GetAllScenes();
			for (int n = 0; n < allScenes5.Length; n++)
			{
				Scene scene5 = allScenes5[n];
				if (!scene5.name.StartsWith("art_6_world_lp_"))
				{
					continue;
				}
				GameObject[] rootGameObjects5 = scene5.GetRootGameObjects();
				bool active5 = !rootGameObjects5[0].activeSelf;
				GameObject[] array = rootGameObjects5;
				foreach (GameObject gameObject5 in array)
				{
					if (gameObject5 != null)
					{
						gameObject5.SetActive(active5);
					}
				}
			}
			return true;
		}
		if (Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.F6))
		{
			GameObject.Find("LPTerrainHuge").SetActive(value: false);
			return true;
		}
		if (Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.F7))
		{
			GameObject.Find("Mountain").SetActive(value: false);
			return true;
		}
		if (Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.F8))
		{
			List<long> list = new List<long>();
			foreach (long key in WorldManager.Instance.m_Dir.Keys)
			{
				if (key != 1)
				{
					list.Add(key);
				}
			}
			foreach (long item in list)
			{
				WorldManager.Instance.RemoveEntity(item);
			}
			return true;
		}
		if (Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.F9))
		{
			GameObject.Find("water").SetActive(value: false);
			return true;
		}
		if (Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.F10))
		{
			GameObject.Find("GameUIRoot").SetActive(value: false);
			return true;
		}
		if (Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.F11))
		{
			Scene[] allScenes6 = SceneManager.GetAllScenes();
			for (int num = 0; num < allScenes6.Length; num++)
			{
				Scene scene6 = allScenes6[num];
				if (!scene6.name.StartsWith("art_6_world_scenebig256"))
				{
					continue;
				}
				GameObject[] rootGameObjects6 = scene6.GetRootGameObjects();
				bool active6 = !rootGameObjects6[0].activeSelf;
				GameObject[] array = rootGameObjects6;
				foreach (GameObject gameObject6 in array)
				{
					if (gameObject6 != null)
					{
						gameObject6.SetActive(active6);
					}
				}
			}
			return true;
		}
		if (Input.GetKey(KeyCode.RightControl) && Input.GetKeyDown(KeyCode.F1))
		{
			Terrain[] array2 = Resources.FindObjectsOfTypeAll<Terrain>();
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j].basemapDistance = 0f;
			}
			return true;
		}
		if (Input.GetKey(KeyCode.RightControl) && Input.GetKeyDown(KeyCode.F2))
		{
			Terrain[] array2 = Resources.FindObjectsOfTypeAll<Terrain>();
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j].materialTemplate.shader = Shader.Find("CTS/HDRP/CTS Terrain Shader Advanced");
			}
			return true;
		}
		if (Input.GetKey(KeyCode.RightControl) && Input.GetKeyDown(KeyCode.F3))
		{
			Terrain[] array2 = Resources.FindObjectsOfTypeAll<Terrain>();
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j].materialTemplate.shader = Shader.Find("CTS/HDRP/CTS Terrain Shader Basic");
			}
		}
		if (Input.GetKey(KeyCode.RightControl) && Input.GetKeyDown(KeyCode.F4))
		{
			Terrain[] array2 = Resources.FindObjectsOfTypeAll<Terrain>();
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j].materialTemplate.shader = Shader.Find("CTS/HDRP/CTS Terrain Shader Lite");
			}
			return true;
		}
		if (Input.GetKey(KeyCode.RightControl) && Input.GetKeyDown(KeyCode.F5))
		{
			Terrain[] array2 = Resources.FindObjectsOfTypeAll<Terrain>();
			foreach (Terrain obj in array2)
			{
				CompleteTerrainShader component = obj.gameObject.GetComponent<CompleteTerrainShader>();
				if (component != null)
				{
					component.Profile.m_globalBasemapDistance = 0f;
				}
				obj.basemapDistance = 0f;
			}
			return true;
		}
		if (Input.GetKey(KeyCode.RightAlt) && Input.GetKeyDown(KeyCode.F6))
		{
			gameObject1.SetActive(value: true);
			this.gameObject2.SetActive(value: false);
		}
		if (Input.GetKey(KeyCode.RightAlt) && Input.GetKeyDown(KeyCode.F7))
		{
			gameObject1.SetActive(value: false);
			this.gameObject2.SetActive(value: true);
		}
		if (Input.GetKeyDown(KeyCode.F11))
		{
			ShowTextureStreamingSummary component2 = base.gameObject.GetComponent<ShowTextureStreamingSummary>();
			if (component2 != null)
			{
				Object.Destroy(component2);
			}
			else
			{
				base.gameObject.AddComponent<ShowTextureStreamingSummary>();
			}
		}
		if (Input.GetKeyDown(KeyCode.F9))
		{
			HDAdditionalCameraData component3 = Camera.main.GetComponent<HDAdditionalCameraData>();
			component3.allowDynamicResolution = !component3.allowDynamicResolution;
			component3.allowDeepLearningSuperSampling = false;
			return true;
		}
		if (Input.GetKeyDown(KeyCode.F5))
		{
			AppGame.Instance.percentValue += 5f;
			return true;
		}
		if (Input.GetKeyDown(KeyCode.F4))
		{
			AppGame.Instance.percentValue -= 5f;
			return true;
		}
		return false;
	}
}
