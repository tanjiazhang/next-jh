using System.Collections.Generic;
using CTS;
using SweetPotato;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.SceneManagement;

public class FPSDisplayPlayer : MonoBehaviour
{
	public static FPSDisplayPlayer Instance;

	public float updateInterval = 0.25f;

	public string deviceInfo = "";

	private float accum;

	private int frames;

	private float timeLeft;

	private float avgfps = 60f;

	private int fpscount;

	private GUIStyle style;

	private int graphicsMemorySize;

	private string graphicsDeviceName = "";

	private HDAdditionalCameraData hdAdditionalCameraData;

	public bool show;

	public string fpstext = "";

	public float fps;

	private int m_ShadowCount;

	private float fpstextUpdateCD = 0.5f;

	private void Start()
	{
		Instance = this;
		deviceInfo = SystemInfo.deviceUniqueIdentifier;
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
		graphicsMemorySize = SystemInfo.graphicsMemorySize;
		graphicsDeviceName = Tools.GetGraphicDeviceName();
		timeLeft = updateInterval;
		style = new GUIStyle();
		style.fontSize = 20;
		style.normal.textColor = Color.red;
		hdAdditionalCameraData = Camera.main.GetComponent<HDAdditionalCameraData>();
	}

	public bool ManagedUpdate()
	{
		if (!show)
		{
			return false;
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
			avgfps = fps * 0.005f + avgfps * 0.995f;
		}
		fpstextUpdateCD -= Time.deltaTime;
		if (fpstextUpdateCD <= 0f)
		{
			fpstextUpdateCD = 0.5f;
			fpstext = $"2 gpum:{graphicsMemorySize} gpu:{graphicsDeviceName} fps:{(int)fps} t:{(int)Time.realtimeSinceStartup} {Screen.width}*{Screen.height} q:{(int)GameSaving.Instance.m_PictureQuality} ";
			fpstext = fpstext + " per:" + AppGame.Instance.percentValue + " dlss:" + (hdAdditionalCameraData.allowDynamicResolution && hdAdditionalCameraData.allowDeepLearningSuperSampling);
			fpstext = fpstext + " tl:" + QualitySettings.masterTextureLimit;
			fpstext = fpstext + " tm:" + (float)Texture.totalTextureMemory / 1024f / 1024f;
			fpstext = fpstext + " tf:" + GameSaving.Instance.m_LockFrameRate;
		}
		if (show)
		{
			return UpdateKey();
		}
		return false;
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
			return true;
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
		if (Input.GetKey(KeyCode.RightAlt) && Input.GetKeyDown(KeyCode.F5))
		{
			Terrain[] array2 = Resources.FindObjectsOfTypeAll<Terrain>();
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j].materialTemplate = Resources.Load<Material>("Materials/DefaultHDTerrainMaterial 1");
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
		if (Input.GetKey(KeyCode.RightControl) && Input.GetKeyDown(KeyCode.F6))
		{
			Scene[] allScenes7 = SceneManager.GetAllScenes();
			for (int num2 = 0; num2 < allScenes7.Length; num2++)
			{
				Scene scene7 = allScenes7[num2];
				if (!scene7.name.StartsWith("art_6_world_terrain_"))
				{
					continue;
				}
				GameObject[] array = scene7.GetRootGameObjects();
				foreach (GameObject gameObject7 in array)
				{
					if (!(gameObject7 != null))
					{
						continue;
					}
					Terrain componentInChildren = gameObject7.GetComponentInChildren<Terrain>();
					if (componentInChildren != null)
					{
						CompleteTerrainShader component2 = componentInChildren.gameObject.GetComponent<CompleteTerrainShader>();
						if (component2 != null)
						{
							component2.Profile.m_globalBasemapDistance = 0f;
						}
						componentInChildren.basemapDistance = 0f;
					}
				}
			}
		}
		if (Input.GetKey(KeyCode.RightControl) && Input.GetKeyDown(KeyCode.F8))
		{
			Scene[] allScenes8 = SceneManager.GetAllScenes();
			for (int num3 = 0; num3 < allScenes8.Length; num3++)
			{
				Scene scene8 = allScenes8[num3];
				if (!scene8.name.StartsWith("art_6_world_terrain_"))
				{
					continue;
				}
				GameObject[] array = scene8.GetRootGameObjects();
				foreach (GameObject gameObject8 in array)
				{
					if (!(gameObject8 != null))
					{
						continue;
					}
					Terrain componentInChildren2 = gameObject8.GetComponentInChildren<Terrain>();
					if (componentInChildren2 != null)
					{
						CompleteTerrainShader component3 = componentInChildren2.gameObject.GetComponent<CompleteTerrainShader>();
						if (component3 != null)
						{
							component3.Profile.m_globalBasemapDistance = 20f;
						}
						componentInChildren2.basemapDistance = 20f;
					}
				}
			}
		}
		if (Input.GetKeyDown(KeyCode.F11))
		{
			ShowTextureStreamingSummary component4 = base.gameObject.GetComponent<ShowTextureStreamingSummary>();
			if (component4 != null)
			{
				Object.Destroy(component4);
			}
			else
			{
				base.gameObject.AddComponent<ShowTextureStreamingSummary>();
			}
			return true;
		}
		if (Input.GetKeyDown(KeyCode.F9))
		{
			HDAdditionalCameraData component5 = Camera.main.GetComponent<HDAdditionalCameraData>();
			component5.allowDynamicResolution = !component5.allowDynamicResolution;
			component5.allowDeepLearningSuperSampling = false;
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
