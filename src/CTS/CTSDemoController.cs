using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.UI;

namespace CTS;

public class CTSDemoController : MonoBehaviour
{
	public DemoSceneType m_demotype;

	[Header("Target")]
	public GameObject m_target;

	[Header("Walk Controller")]
	public CTSWalk m_walkController;

	private CharacterController m_characterController;

	[Header("Fly Controller")]
	public CTSFly m_flyController;

	[Header("Look Controller")]
	public CTSLook m_lookController;

	[Header("Profiles")]
	public CTSProfile m_unityProfile;

	public CTSProfile m_liteProfile;

	public CTSProfile m_basicProfile;

	public CTSProfile m_advancedProfile;

	public CTSProfile m_tesselatedProfile;

	[Header("UX Text")]
	public Text m_pipeline;

	public Text m_mode;

	public Text m_instancing;

	public Text m_readme;

	public Text m_instructions;

	public UnityEngine.Object m_ppProfile;

	[Header("HDRP settings")]
	public UnityEngine.Object m_HDRP_4_8_volume_settings;

	public UnityEngine.Object m_HDRP_5_7_volume_settings;

	public UnityEngine.Object m_HDRP_5_7_pp_settings;

	public UnityEngine.Object m_HDRP_7_1_volume_settings;

	public UnityEngine.Object m_HDRP_7_1_pp_settings;

	[Header("URP settings")]
	public UnityEngine.Object m_URP_7_1_pp_settings;

	public Material m_defaultSkyboxMaterial;

	private bool m_tessellationSelected;

	private CTSConstants.EnvironmentRenderer m_lastEnvironmentRenderer;

	private bool m_lastPostProcessingState;

	[HideInInspector]
	public bool m_initialLightingSetupPerformed;

	private void Awake()
	{
		CTSSetup.UpdatePipelineDefines();
		switch (CompleteTerrainShader.GetRenderPipeline())
		{
		case CTSConstants.EnvironmentRenderer.BuiltIn:
			m_pipeline.text = "Built-In Rendering";
			break;
		case CTSConstants.EnvironmentRenderer.LightWeight:
			m_pipeline.text = "LWRP Rendering";
			break;
		case CTSConstants.EnvironmentRenderer.HighDefinition:
			m_pipeline.text = "HDRP Rendering";
			break;
		case CTSConstants.EnvironmentRenderer.Universal:
			m_pipeline.text = "URP Rendering";
			break;
		}
		if (m_target == null)
		{
			m_target = Camera.main.gameObject;
		}
		if (m_flyController == null)
		{
			m_flyController = m_target.GetComponent<CTSFly>();
		}
		if (m_flyController == null)
		{
			m_flyController = m_target.AddComponent<CTSFly>();
		}
		m_flyController.enabled = false;
		if (m_characterController == null)
		{
			m_characterController = m_target.GetComponent<CharacterController>();
		}
		if (m_characterController == null)
		{
			m_characterController = m_target.AddComponent<CharacterController>();
			m_characterController.height = 4f;
		}
		m_characterController.enabled = false;
		if (m_walkController == null)
		{
			m_walkController = m_target.GetComponent<CTSWalk>();
		}
		if (m_walkController == null)
		{
			m_walkController = m_target.AddComponent<CTSWalk>();
			m_walkController.m_controller = m_characterController;
		}
		m_walkController.enabled = false;
		if (m_lookController == null)
		{
			m_lookController = m_target.GetComponent<CTSLook>();
		}
		if (m_lookController == null)
		{
			m_lookController = m_target.AddComponent<CTSLook>();
			m_lookController._playerRootT = m_target.transform;
			m_lookController._cameraT = m_target.transform;
		}
		m_lookController.enabled = false;
		if (m_instructions != null)
		{
			string text = "";
			if (m_unityProfile != null)
			{
				text += "Controls: 1. Unity";
			}
			if (m_liteProfile != null)
			{
				text = ((text.Length <= 0) ? "Controls: 2. Lite" : (text + ", 2. Lite"));
			}
			if (m_basicProfile != null)
			{
				text = ((text.Length <= 0) ? "Controls: 3. Basic" : (text + ", 3. Basic"));
			}
			if (m_advancedProfile != null)
			{
				text = ((text.Length <= 0) ? "Controls: 4. Advanced" : (text + ", 4. Advanced"));
			}
			if (m_tesselatedProfile != null)
			{
				text = ((text.Length <= 0) ? "Controls: 5. Tesselated" : (text + ", 5. Tesselated"));
			}
			if (m_flyController != null)
			{
				text = ((text.Length <= 0) ? "Controls: 6. Fly" : (text + ", 6. Fly"));
			}
			if (m_walkController != null)
			{
				text = ((text.Length <= 0) ? "Controls: 7. Walk" : (text + ", 7. Walk"));
			}
			text = ((text.Length <= 0) ? "Controls:I. Switch Instancing" : (text + ", I. Switch Instancing"));
			text = ((text.Length <= 0) ? "Controls: ESC. Exit." : (text + ", ESC. Exit."));
			m_instructions.text = text;
		}
		SelectBasic();
		if (m_flyController != null)
		{
			m_flyController.enabled = false;
		}
		if (m_walkController != null)
		{
			m_walkController.enabled = false;
		}
		if (m_characterController != null)
		{
			m_characterController.enabled = false;
		}
		if (m_lookController != null)
		{
			m_lookController.enabled = false;
		}
	}

	private void OnDrawGizmos()
	{
		SetupLightingAndPipelines();
	}

	public void SetupLightingAndPipelines()
	{
		CTSConstants.EnvironmentRenderer renderPipeline = CompleteTerrainShader.GetRenderPipeline();
		bool flag = false;
		if (m_initialLightingSetupPerformed && m_lastEnvironmentRenderer == renderPipeline && m_lastPostProcessingState == flag)
		{
			return;
		}
		Debug.Log("CTS is setting up lighting for demo scene");
		switch (renderPipeline)
		{
		case CTSConstants.EnvironmentRenderer.BuiltIn:
			RemovePPandHDRPSettings();
			switch (m_demotype)
			{
			case DemoSceneType.Landscape:
				SetupLighting(renderPipeline, 1.5f, 1.2f, 2600f, 5000f, new Color32(119, 152, 190, byte.MaxValue));
				break;
			case DemoSceneType.Performance:
				SetupLighting(renderPipeline, 1.2f, 1.2f, 100f, 1000f, new Color32(113, 119, 154, byte.MaxValue));
				break;
			case DemoSceneType.Swamp:
				SetupLighting(renderPipeline, 1.25f, 3f, 70f, 600f, new Color32(167, 184, 212, byte.MaxValue));
				break;
			}
			break;
		case CTSConstants.EnvironmentRenderer.LightWeight:
			RemovePPandHDRPSettings();
			switch (m_demotype)
			{
			case DemoSceneType.Landscape:
				SetupLighting(renderPipeline, 1.5f, 1.2f, 2600f, 5000f, new Color32(119, 152, 190, byte.MaxValue));
				break;
			case DemoSceneType.Performance:
				SetupLighting(renderPipeline, 1.2f, 1.2f, 100f, 1000f, new Color32(113, 119, 154, byte.MaxValue));
				break;
			case DemoSceneType.Swamp:
				SetupLighting(renderPipeline, 4f, 4f, 70f, 600f, new Color32(167, 184, 212, byte.MaxValue));
				break;
			}
			break;
		case CTSConstants.EnvironmentRenderer.HighDefinition:
			RemovePPandHDRPSettings();
			switch (m_demotype)
			{
			case DemoSceneType.Landscape:
				SetupLighting(renderPipeline, 15f, 1f, 2600f, 5000f, new Color32(119, 152, 190, byte.MaxValue));
				break;
			case DemoSceneType.Performance:
				SetupLighting(renderPipeline, 15f, 1.2f, 100f, 1000f, new Color32(113, 119, 154, byte.MaxValue));
				break;
			case DemoSceneType.Swamp:
				SetupLighting(renderPipeline, 20f, 10f, 70f, 600f, new Color32(167, 184, 212, byte.MaxValue));
				break;
			}
			break;
		case CTSConstants.EnvironmentRenderer.Universal:
			RemovePPandHDRPSettings();
			switch (m_demotype)
			{
			case DemoSceneType.Landscape:
				SetupLighting(renderPipeline, 1.5f, 1.2f, 2600f, 5000f, new Color32(119, 152, 190, byte.MaxValue));
				break;
			case DemoSceneType.Performance:
				SetupLighting(renderPipeline, 1.2f, 1.2f, 100f, 1000f, new Color32(113, 119, 154, byte.MaxValue));
				break;
			case DemoSceneType.Swamp:
				SetupLighting(renderPipeline, 4f, 4f, 70f, 600f, new Color32(167, 184, 212, byte.MaxValue));
				break;
			}
			break;
		}
		if ((bool)Terrain.activeTerrain && m_lastEnvironmentRenderer != renderPipeline)
		{
			CompleteTerrainShader component = Terrain.activeTerrain.GetComponent<CompleteTerrainShader>();
			if ((bool)component)
			{
				CTSSingleton<CTSTerrainManager>.Instance.BroadcastProfileUpdate(component.Profile);
			}
		}
		m_initialLightingSetupPerformed = true;
		m_lastPostProcessingState = flag;
		m_lastEnvironmentRenderer = renderPipeline;
	}

	private void RemovePPandHDRPSettings()
	{
		GameObject gameObject = GameObject.Find("HDRP Scene Settings");
		if ((bool)gameObject)
		{
			UnityEngine.Object.DestroyImmediate(gameObject);
		}
		GameObject gameObject2 = GameObject.Find("HDRP Post Processing");
		if ((bool)gameObject2)
		{
			UnityEngine.Object.DestroyImmediate(gameObject2);
		}
		GameObject gameObject3 = GameObject.Find("URP Post Processing");
		if ((bool)gameObject3)
		{
			UnityEngine.Object.DestroyImmediate(gameObject3);
		}
		GameObject gameObject4 = GameObject.Find("Post Processing");
		if ((bool)gameObject4)
		{
			UnityEngine.Object.DestroyImmediate(gameObject4);
		}
	}

	private void SetupLighting(CTSConstants.EnvironmentRenderer renderer, float directionalLightIntensity, float ambientLightIntensity, float fogStart, float fogEnd, Color32 fogColor)
	{
		Camera camera = Camera.main;
		if (camera == null)
		{
			camera = UnityEngine.Object.FindObjectOfType<Camera>();
		}
		if (camera != null)
		{
			HDAdditionalCameraData component = camera.GetComponent<HDAdditionalCameraData>();
			if ((bool)component)
			{
				UnityEngine.Object.DestroyImmediate(component);
			}
		}
		GameObject gameObject = GameObject.Find("Reflection Probe");
		if (gameObject != null)
		{
			Component[] components = gameObject.GetComponents<Component>();
			foreach (Component component2 in components)
			{
				if (component2.GetType() == null || (component2.GetType() != typeof(Transform) && component2.GetType() != typeof(ReflectionProbe)))
				{
					UnityEngine.Object.DestroyImmediate(component2);
				}
			}
		}
		GameObject gameObject2 = GameObject.Find("Directional Light");
		if ((bool)gameObject2)
		{
			Light component3 = gameObject2.GetComponent<Light>();
			if ((bool)component3)
			{
				component3.intensity = directionalLightIntensity;
				if (renderer != CTSConstants.EnvironmentRenderer.HighDefinition)
				{
					Component[] components = gameObject2.GetComponents<Component>();
					foreach (Component component4 in components)
					{
						if (component4.GetType() == null || (component4.GetType() != typeof(Transform) && component4.GetType() != typeof(Light)))
						{
							UnityEngine.Object.DestroyImmediate(component4);
						}
					}
				}
				else
				{
					HDAdditionalLightData hDAdditionalLightData = component3.GetComponent<HDAdditionalLightData>();
					if (!hDAdditionalLightData)
					{
						hDAdditionalLightData = component3.gameObject.AddComponent<HDAdditionalLightData>();
					}
					if ((bool)hDAdditionalLightData)
					{
						hDAdditionalLightData.lightUnit = LightUnit.Lux;
						hDAdditionalLightData.intensity = directionalLightIntensity;
					}
				}
			}
		}
		switch (renderer)
		{
		case CTSConstants.EnvironmentRenderer.HighDefinition:
		{
			Volume volume = new GameObject("HDRP Scene Settings").AddComponent<Volume>();
			volume.isGlobal = true;
			volume.weight = 1f;
			volume.priority = 0f;
			volume.sharedProfile = (VolumeProfile)m_HDRP_7_1_volume_settings;
			Volume volume2 = new GameObject("HDRP Post Processing").AddComponent<Volume>();
			volume2.isGlobal = true;
			volume2.weight = 1f;
			volume2.priority = 0f;
			volume2.sharedProfile = (VolumeProfile)m_HDRP_7_1_pp_settings;
			volume2.enabled = false;
			break;
		}
		case CTSConstants.EnvironmentRenderer.Universal:
			RenderSettings.skybox = m_defaultSkyboxMaterial;
			break;
		default:
			RenderSettings.skybox = m_defaultSkyboxMaterial;
			RenderSettings.ambientMode = AmbientMode.Flat;
			RenderSettings.ambientSkyColor = fogColor;
			RenderSettings.ambientIntensity = ambientLightIntensity;
			RenderSettings.fogMode = FogMode.Linear;
			RenderSettings.fogStartDistance = fogStart;
			RenderSettings.fogEndDistance = fogEnd;
			RenderSettings.fogColor = fogColor;
			RenderSettings.fog = true;
			break;
		}
	}

	private void UpdateInstancingDisplay()
	{
		if (Terrain.activeTerrains.Length != 0)
		{
			bool drawInstanced = Terrain.activeTerrains[0].drawInstanced;
			if (m_instancing != null)
			{
				m_instancing.text = "Instancing: " + drawInstanced;
			}
		}
	}

	public void SelectUnity()
	{
		if (m_unityProfile != null)
		{
			m_tessellationSelected = false;
			CTSSingleton<CTSTerrainManager>.Instance.BroadcastProfileSelect(m_unityProfile);
			if (m_mode != null)
			{
				m_mode.text = "Unity";
			}
			UpdateInstancingDisplay();
		}
	}

	public void SelectLite()
	{
		if (m_liteProfile != null)
		{
			m_tessellationSelected = false;
			CTSSingleton<CTSTerrainManager>.Instance.BroadcastProfileSelect(m_liteProfile);
			if (m_mode != null)
			{
				m_mode.text = "Lite";
			}
			UpdateInstancingDisplay();
		}
	}

	public void SelectBasic()
	{
		if (m_basicProfile != null)
		{
			m_tessellationSelected = false;
			CTSSingleton<CTSTerrainManager>.Instance.BroadcastProfileSelect(m_basicProfile);
			if (m_mode != null)
			{
				m_mode.text = "Basic";
			}
			UpdateInstancingDisplay();
		}
	}

	public void SelectAdvanced()
	{
		if (m_advancedProfile != null)
		{
			m_tessellationSelected = false;
			CTSSingleton<CTSTerrainManager>.Instance.BroadcastProfileSelect(m_advancedProfile);
			if (m_mode != null)
			{
				m_mode.text = "Advanced";
			}
			UpdateInstancingDisplay();
		}
	}

	public void SelectTesselated()
	{
		if (m_tesselatedProfile != null)
		{
			m_tessellationSelected = true;
			CTSSingleton<CTSTerrainManager>.Instance.BroadcastProfileSelect(m_tesselatedProfile);
			if (m_mode != null)
			{
				m_mode.text = "Tesselated";
			}
			UpdateInstancingDisplay();
		}
	}

	public void Fly()
	{
		if (m_flyController != null && !m_flyController.isActiveAndEnabled)
		{
			if (m_characterController != null)
			{
				m_characterController.enabled = false;
			}
			if (m_walkController != null && m_walkController.isActiveAndEnabled)
			{
				m_walkController.enabled = false;
			}
			if (m_lookController != null)
			{
				m_lookController.enabled = true;
			}
			m_flyController.enabled = true;
		}
	}

	public void Walk()
	{
		if (m_walkController != null && !m_walkController.isActiveAndEnabled)
		{
			if (m_flyController != null && m_flyController.isActiveAndEnabled)
			{
				m_flyController.enabled = false;
			}
			if (m_characterController != null)
			{
				m_characterController.enabled = true;
			}
			if (m_lookController != null)
			{
				m_lookController.enabled = true;
			}
			m_walkController.enabled = true;
		}
	}

	public void PostFX()
	{
		switch (CompleteTerrainShader.GetRenderPipeline())
		{
		case CTSConstants.EnvironmentRenderer.BuiltIn:
			SwitchRegularPP();
			break;
		case CTSConstants.EnvironmentRenderer.LightWeight:
			SwitchRegularPP();
			break;
		case CTSConstants.EnvironmentRenderer.HighDefinition:
			SwitchHDRPPP();
			break;
		case CTSConstants.EnvironmentRenderer.Universal:
			SwitchURPPP();
			break;
		}
	}

	private void SwitchHDRPPP()
	{
		GameObject gameObject = GameObject.Find("HDRP Post Processing");
		if ((bool)gameObject)
		{
			Volume component = gameObject.GetComponent<Volume>();
			if ((bool)component)
			{
				component.enabled = !component.enabled;
			}
		}
	}

	private void SwitchURPPP()
	{
	}

	private void SwitchRegularPP()
	{
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Alpha1))
		{
			SelectUnity();
		}
		else if (Input.GetKeyDown(KeyCode.Alpha2))
		{
			SelectLite();
		}
		else if (Input.GetKeyDown(KeyCode.Alpha3))
		{
			SelectBasic();
		}
		else if (Input.GetKeyDown(KeyCode.Alpha4))
		{
			SelectAdvanced();
		}
		else if (Input.GetKeyDown(KeyCode.Alpha5))
		{
			SelectTesselated();
		}
		else if (Input.GetKeyDown(KeyCode.Alpha6))
		{
			Fly();
		}
		else if (Input.GetKeyDown(KeyCode.Alpha7))
		{
			Walk();
		}
		else if (Input.GetKeyDown(KeyCode.P))
		{
			PostFX();
		}
		else if (Input.GetKeyDown(KeyCode.I))
		{
			SwitchInstancing();
		}
		else if (Input.GetKeyDown(KeyCode.Escape))
		{
			Application.Quit();
		}
	}

	private void SwitchInstancing()
	{
		if (Terrain.activeTerrains.Length != 0)
		{
			bool flag = true;
			if (!m_tessellationSelected)
			{
				flag = Terrain.activeTerrains[0].drawInstanced;
			}
			else
			{
				Debug.LogWarning("Tessellation Profile is active, enabling instancing at the same time is not possible.");
			}
			Terrain[] activeTerrains = Terrain.activeTerrains;
			for (int i = 0; i < activeTerrains.Length; i++)
			{
				activeTerrains[i].drawInstanced = !flag;
			}
			if (m_instancing != null)
			{
				m_instancing.text = "Instancing: " + !flag;
			}
		}
	}

	public static Type GetType(string TypeName)
	{
		Type type = Type.GetType(TypeName);
		if (type != null)
		{
			return type;
		}
		if (TypeName.Contains("."))
		{
			string assemblyString = TypeName.Substring(0, TypeName.IndexOf('.'));
			try
			{
				Assembly assembly = Assembly.Load(assemblyString);
				if (assembly == null)
				{
					return null;
				}
				type = assembly.GetType(TypeName);
				if (type != null)
				{
					return type;
				}
			}
			catch (Exception)
			{
			}
		}
		Assembly callingAssembly = Assembly.GetCallingAssembly();
		if (callingAssembly != null)
		{
			type = callingAssembly.GetType(TypeName);
			if (type != null)
			{
				return type;
			}
		}
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		for (int i = 0; i < assemblies.GetLength(0); i++)
		{
			type = assemblies[i].GetType(TypeName);
			if (type != null)
			{
				return type;
			}
		}
		AssemblyName[] referencedAssemblies = callingAssembly.GetReferencedAssemblies();
		for (int j = 0; j < referencedAssemblies.Length; j++)
		{
			Assembly assembly2 = Assembly.Load(referencedAssemblies[j]);
			if (assembly2 != null)
			{
				type = assembly2.GetType(TypeName);
				if (type != null)
				{
					return type;
				}
			}
		}
		return null;
	}
}
