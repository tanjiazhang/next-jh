using System;
using System.Collections.Generic;
using KWS;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

public class DemoGUI : MonoBehaviour
{
	public GameObject button;

	public GameObject slider;

	public Camera cam;

	public Light sun;

	public GameObject environment;

	public WaterBody water;

	public GameObject terrain;

	public Terrain terrainDetails;

	public PlayableDirector timeline;

	private int buttonOffset = 35;

	private int sliderOffset = 25;

	private Vector2 currentElementOffset;

	private List<GameObject> waterUIElements = new List<GameObject>();

	private int shorelineQuality = 1;

	private GameObject CreateButton(string text, Action action, bool currentActive, bool isWaterElement, params string[] prefixStatus)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(button, base.transform);
		if (isWaterElement)
		{
			waterUIElements.Add(gameObject);
		}
		KWS_DemoUIElement component = gameObject.GetComponent<KWS_DemoUIElement>();
		component.Initialize(text, action, currentActive, prefixStatus);
		component.Rect.anchoredPosition = currentElementOffset;
		currentElementOffset.y -= buttonOffset;
		return gameObject;
	}

	private GameObject CreateSlider(string text, Action<float> action, bool isWaterElement = false)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(slider, base.transform);
		if (isWaterElement)
		{
			waterUIElements.Add(gameObject);
		}
		KWS_DemoUIElement component = gameObject.GetComponent<KWS_DemoUIElement>();
		component.Initialize(text, action);
		component.Rect.anchoredPosition = currentElementOffset;
		currentElementOffset.y -= sliderOffset;
		return gameObject;
	}

	private void Start()
	{
		currentElementOffset = new Vector2(10f, -10f);
		CreateButton("Next Scene", delegate
		{
			int buildIndex = SceneManager.GetActiveScene().buildIndex;
			buildIndex = ((buildIndex < SceneManager.sceneCountInBuildSettings - 1) ? (buildIndex + 1) : 0);
			SceneManager.LoadScene(buildIndex);
		}, true, false);
		CreateButton("Previous Scene", delegate
		{
			int buildIndex = SceneManager.GetActiveScene().buildIndex;
			buildIndex = ((buildIndex > 0) ? (buildIndex - 1) : 0);
			SceneManager.LoadScene(buildIndex);
		}, true, false);
		if (sun != null)
		{
			CreateButton("Shadows", delegate
			{
				Light light = sun;
				int shadows;
				if (sun.shadows != LightShadows.None)
				{
					shadows = 0;
				}
				else
				{
					LightShadows lightShadows = (sun.shadows = LightShadows.Soft);
					shadows = (int)lightShadows;
				}
				light.shadows = (LightShadows)shadows;
			}, true, false, "On", "Off");
		}
		if (environment != null)
		{
			CreateButton("Environment", delegate
			{
				environment.gameObject.SetActive(!environment.gameObject.activeSelf);
			}, true, false, "On", "Off");
		}
		if (terrain != null)
		{
			CreateButton("Terrain", delegate
			{
				terrain.SetActive(!terrain.activeSelf);
			}, true, false, "On", "Off");
		}
		if (terrainDetails != null)
		{
			CreateButton("Terrain details", delegate
			{
				terrainDetails.drawTreesAndFoliage = !terrainDetails.drawTreesAndFoliage;
			}, true, false, "On", "Off");
		}
		if (water != null)
		{
			CreateButton("Water", delegate
			{
				water.gameObject.SetActive(!water.gameObject.activeSelf);
				SetWaterUIElementsActiveStatus(water.gameObject.activeSelf);
			}, true, false, "On", "Off");
		}
		InitializeWaterUI();
		CreateButton("Quit", delegate
		{
			Application.Quit();
		}, true, false);
	}

	private void SetWaterUIElementsActiveStatus(bool isActive)
	{
		foreach (GameObject waterUIElement in waterUIElements)
		{
			waterUIElement.SetActive(isActive);
		}
	}

	private void InitializeWaterUI()
	{
		currentElementOffset.y -= 50f;
		CreateSlider("Transparent", delegate(float sliderVal)
		{
			water.Transparent = Mathf.Lerp(0.1f, 20f, sliderVal);
		}, isWaterElement: true);
		CreateButton("Flowing", delegate
		{
			water.UseFlow = !water.UseFlow;
		}, water.UseFlow, true, "On", "Off");
		CreateButton("Shoreline", delegate
		{
			water.UseShorelineRendering = !water.UseShorelineRendering;
		}, water.UseShorelineRendering, true, "On", "Off");
		CreateButton("Foam Quality", delegate
		{
			shorelineQuality++;
			if (shorelineQuality == 3)
			{
				shorelineQuality = 0;
			}
			if (shorelineQuality == 0)
			{
				water.FoamLodQuality = WaterBody.QualityEnum.Low;
				water.FoamCastShadows = false;
				water.FoamReceiveShadows = false;
			}
			else if (shorelineQuality == 1)
			{
				water.FoamLodQuality = WaterBody.QualityEnum.Medium;
				water.FoamCastShadows = true;
				water.FoamReceiveShadows = true;
			}
			else if (shorelineQuality == 2)
			{
				water.FoamLodQuality = WaterBody.QualityEnum.High;
				water.FoamCastShadows = true;
				water.FoamReceiveShadows = true;
			}
		}, water.UseShorelineRendering, true, "Medium", "High", "Low");
		CreateButton("Volumetric Lighting", delegate
		{
			water.UseVolumetricLight = !water.UseVolumetricLight;
		}, water.UseVolumetricLight, true, "On", "Off");
		CreateButton("Caustic Effect", delegate
		{
			water.UseCausticEffect = !water.UseCausticEffect;
		}, water.UseCausticEffect, true, "On", "Off");
		CreateButton("Underwater Effect", delegate
		{
			water.UseUnderwaterEffect = !water.UseUnderwaterEffect;
		}, water.UseUnderwaterEffect, true, "On", "Off");
		CreateButton("Draw to Depth", delegate
		{
			water.DrawToPosteffectsDepth = !water.DrawToPosteffectsDepth;
		}, water.DrawToPosteffectsDepth, true, "On", "Off");
		CreateButton("Use Tesselation", delegate
		{
			water.UseTesselation = !water.UseTesselation;
			water.InitializeWaterMaterial(water.UseTesselation);
		}, water.UseTesselation, true, "On", "Off");
	}
}
