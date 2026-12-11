using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

namespace KWS;

public class KW_FluidsSimulation2D : MonoBehaviour
{
	private class FluidsData
	{
		public KWS_CoreUtils.TemporaryRenderTexture DataRT = new KWS_CoreUtils.TemporaryRenderTexture();

		public KWS_CoreUtils.TemporaryRenderTexture FoamRT = new KWS_CoreUtils.TemporaryRenderTexture();

		public RenderBuffer[] MRT = new RenderBuffer[2];
	}

	public WaterBody WaterInstance;

	private FluidsData[] fluidsData = new FluidsData[4];

	public Texture2D depth_tex;

	public Texture2D foamTex;

	public KWS_CoreUtils.TemporaryRenderTexture prebakedFluidsRT = new KWS_CoreUtils.TemporaryRenderTexture();

	public Texture2D prebakedFluidsTex2D;

	private Material fluidsMaterial;

	private Vector3? lastPosition;

	private Vector3? lastPosition_lod1;

	private int frameNumber;

	private int lastWidth;

	private int lastHeight;

	private float currentJitterOffsetTime;

	private bool isDepthTextureInitialized;

	private const string fluidSimulationShaderName = "Hidden/KriptoFX/KWS/FluidSimulation";

	private const string path_fluidsFolder = "FlowMaps";

	private const string path_fluidsPrebakedSim = "PrebakedFluidsSim";

	private const string path_fluidsDepthTexture = "KW_FluidsDepthTexture";

	private const string path_fluidsDepthData = "KW_FluidsDepthData";

	private int ID_KW_FluidsDepth = Shader.PropertyToID("KW_FluidsDepthTex");

	private int ID_KW_FluidsDepthOrthoSize = Shader.PropertyToID("KW_FluidsDepthOrthoSize");

	private int ID_KW_FluidsDepthNearFarDistance = Shader.PropertyToID("KW_FluidsDepth_Near_Far_Dist");

	private int ID_KW_FluidsDepthPos = Shader.PropertyToID("KW_FluidsDepthPos");

	private const int nearPlaneDepth = -2;

	private const int farPlaneDepth = 100;

	public int skipedFrames;

	private void InitializeTextures(int width, int height)
	{
		for (int i = 0; i < 4; i++)
		{
			if (fluidsData[i] == null)
			{
				fluidsData[i] = new FluidsData();
			}
			fluidsData[i].DataRT.Alloc("fluidsDataRT", width, height, 0, GraphicsFormat.R32G32B32A32_SFloat);
			fluidsData[i].FoamRT.Alloc("fluidsFoamRT", width, height, 0, GraphicsFormat.R8_UNorm);
			KWS_CoreUtils.ClearRenderTexture(fluidsData[i].DataRT.rt, ClearFlag.Color, Color.black);
			KWS_CoreUtils.ClearRenderTexture(fluidsData[i].FoamRT.rt, ClearFlag.Color, Color.black);
			fluidsData[i].MRT[0] = fluidsData[i].DataRT.rt.colorBuffer;
			fluidsData[i].MRT[1] = fluidsData[i].FoamRT.rt.colorBuffer;
		}
		lastWidth = width;
		lastHeight = height;
	}

	private void LoadFoamTexture()
	{
		if (foamTex == null)
		{
			foamTex = Resources.Load<Texture2D>("KW_Foam");
			Shader.SetGlobalTexture("KW_FluidsFoamTex", foamTex);
		}
	}

	private async void LoadDepthTexture(string GUID)
	{
		isDepthTextureInitialized = true;
		string pathToStreamingAssetsFolder = KW_Extensions.GetPathToStreamingAssetsFolder();
		string pathToDepthTex = Path.Combine(pathToStreamingAssetsFolder, "FlowMaps", GUID, "KW_FluidsDepthTexture");
		KW_WaterOrthoDepth.OrthoDepthParams depthParams = await KW_Extensions.DeserializeFromFile<KW_WaterOrthoDepth.OrthoDepthParams>(Path.Combine(pathToStreamingAssetsFolder, "FlowMaps", GUID, "KW_FluidsDepthData"));
		if (depthParams != null)
		{
			if (depth_tex == null)
			{
				depth_tex = await KW_Extensions.ReadTextureFromFileAsync(pathToDepthTex);
			}
			Shader.SetGlobalTexture(ID_KW_FluidsDepth, depth_tex);
			Shader.SetGlobalFloat(ID_KW_FluidsDepthOrthoSize, depthParams.OtrhograpicSize);
			Shader.SetGlobalVector(ID_KW_FluidsDepthNearFarDistance, new Vector3(-2f, 100f, 102f));
			Shader.SetGlobalVector(ID_KW_FluidsDepthPos, new Vector3(depthParams.PositionX, depthParams.PositionY, depthParams.PositionZ));
		}
	}

	private void OnDisable()
	{
		for (int i = 0; i < 4; i++)
		{
			if (fluidsData[i] != null)
			{
				fluidsData[i].DataRT.Release(unlink: true);
				fluidsData[i].FoamRT.Release(unlink: true);
			}
		}
		prebakedFluidsRT.Release(unlink: true);
		KW_Extensions.SafeDestroy(fluidsMaterial, prebakedFluidsTex2D, depth_tex);
		lastPosition = null;
		lastWidth = 0;
		lastHeight = 0;
		frameNumber = 0;
		isDepthTextureInitialized = false;
	}

	public void Release()
	{
		OnDisable();
	}

	public void AddMaterialsToWaterRendering(List<Material> waterShaderMaterials)
	{
		if (fluidsMaterial == null)
		{
			fluidsMaterial = KWS_CoreUtils.CreateMaterial("Hidden/KriptoFX/KWS/FluidSimulation");
		}
		if (!waterShaderMaterials.Contains(fluidsMaterial))
		{
			waterShaderMaterials.Add(fluidsMaterial);
		}
	}

	private Vector3 ComputeAreaSimulationJitter(float offsetX, float offsetZ)
	{
		float num = Mathf.Sin(currentJitterOffsetTime);
		float num2 = Mathf.Cos(currentJitterOffsetTime);
		Vector3 result = new Vector3(offsetX * num, 0f, offsetZ * num2);
		currentJitterOffsetTime += 2f;
		return result;
	}

	private Vector3 RayToWaterPos(Camera currentCamera, float height)
	{
		Ray ray = currentCamera.ViewportPointToRay(new Vector3(0.5f, 0f, 0f));
		if (new Plane(Vector3.down, height).Raycast(ray, out var enter))
		{
			return ray.GetPoint(enter);
		}
		return currentCamera.transform.position;
	}

	public void SaveOrthoDepth(string GUID, Vector3 position, int areaSize, int texSize)
	{
		string pathToStreamingAssetsFolder = KW_Extensions.GetPathToStreamingAssetsFolder();
		string pathToTexture = Path.Combine(pathToStreamingAssetsFolder, "FlowMaps", GUID, "KW_FluidsDepthTexture");
		string pathToData = Path.Combine(pathToStreamingAssetsFolder, "FlowMaps", GUID, "KW_FluidsDepthData");
		KW_WaterOrthoDepth.RenderAndSaveDepth(base.transform, position, areaSize, texSize, -2f, 100f, pathToTexture, pathToData);
		isDepthTextureInitialized = false;
	}

	public void PrebakeSimulation(Vector3 waterPosition, int areaSize, int resolution, float flowSpeed, float foamStrength, string guid)
	{
		Vector3 vector = waterPosition;
		vector += ComputeAreaSimulationJitter(1f * (float)areaSize / (float)resolution, 1f * (float)areaSize / (float)resolution);
		if (!lastPosition.HasValue)
		{
			lastPosition = vector;
		}
		Vector3 value = vector;
		Vector3? vector2 = lastPosition;
		Vector3? vector3 = value - vector2;
		if (lastWidth != resolution || lastHeight != resolution)
		{
			InitializeTextures(resolution, resolution);
		}
		LoadFoamTexture();
		if (!isDepthTextureInitialized)
		{
			LoadDepthTexture(guid);
		}
		Shader.SetGlobalFloat("KW_FluidsVelocityAreaScale", 0.5f * (float)areaSize / 40f * flowSpeed);
		Shader.SetGlobalVector("KW_FluidsMapWorldPosition_lod0", vector);
		Shader.SetGlobalVector("KW_FluidsMapWorldPosition_lod1", vector * 4f);
		Shader.SetGlobalFloat("KW_FluidsMapAreaSize_lod0", areaSize);
		Shader.SetGlobalFloat("KW_FluidsMapAreaSize_lod1", areaSize * 4);
		Shader.EnableKeyword("KW_FLUIDS_PREBAKE_SIM");
		FluidsData fluidsData = RenderFluidLod(this.fluidsData[2], this.fluidsData[3], flowSpeed * 1f, areaSize, foamStrength * 5f, vector3.Value, vector, canUseNextLod: false);
		Shader.SetGlobalTexture("KW_Fluids_Lod0", fluidsData.DataRT.rt);
		Shader.SetGlobalTexture("KW_FluidsFoam_Lod0", fluidsData.FoamRT.rt);
		prebakedFluidsRT = fluidsData.DataRT;
		lastPosition = vector;
		frameNumber++;
	}

	public void SavePrebakedSimulation(string GUID)
	{
		if (prebakedFluidsRT != null)
		{
			string pathToStreamingAssetsFolder = KW_Extensions.GetPathToStreamingAssetsFolder();
			RenderTexture renderTexture = new RenderTexture(prebakedFluidsRT.rt.width, prebakedFluidsRT.rt.height, 0, RenderTextureFormat.ARGBHalf, RenderTextureReadWrite.Linear);
			Graphics.Blit(prebakedFluidsRT.rt, renderTexture, fluidsMaterial, 1);
			renderTexture.SaveRenderTextureToFile(Path.Combine(pathToStreamingAssetsFolder, "FlowMaps", GUID, "PrebakedFluidsSim"), TextureFormat.RGBA32);
			renderTexture.Release();
			renderTexture = null;
			frameNumber = 0;
			Shader.DisableKeyword("KW_FLUIDS_PREBAKE_SIM");
		}
	}

	public async Task<bool> ReadPrebakedSimulation(string GUID)
	{
		string pathToStreamingAssetsFolder = KW_Extensions.GetPathToStreamingAssetsFolder();
		if (prebakedFluidsTex2D != null)
		{
			KW_Extensions.SafeDestroy(prebakedFluidsTex2D);
		}
		if (!File.Exists(Path.Combine(pathToStreamingAssetsFolder, "FlowMaps", GUID, "PrebakedFluidsSim") + ".gz"))
		{
			return false;
		}
		prebakedFluidsTex2D = await KW_Extensions.ReadTextureFromFileAsync(Path.Combine(pathToStreamingAssetsFolder, "FlowMaps", GUID, "PrebakedFluidsSim"), linear: true, FilterMode.Bilinear, TextureWrapMode.Clamp);
		Shader.SetGlobalTexture("KW_FluidsPrebaked", prebakedFluidsTex2D);
		return true;
	}

	public void RenderFluids(Camera currentCamera, Vector3 waterPosition, int areaSize, int resolution, float flowSpeed, float foamStrength, string GUID)
	{
		if (!(prebakedFluidsTex2D == null))
		{
			Vector3 vector = RayToWaterPos(currentCamera, waterPosition.y);
			Vector3 vector2 = vector + currentCamera.transform.forward * areaSize * 0.5f;
			vector2 += ComputeAreaSimulationJitter(1f * (float)areaSize / (float)resolution, 1f * (float)areaSize / (float)resolution);
			if (!lastPosition.HasValue)
			{
				lastPosition = vector2;
			}
			Vector3 value = vector2;
			Vector3? vector3 = lastPosition;
			Vector3? vector4 = value - vector3;
			Vector3 vector5 = vector;
			vector5 += ComputeAreaSimulationJitter(1f * (float)areaSize / (float)resolution, 1f * (float)areaSize / (float)resolution);
			if (!lastPosition_lod1.HasValue)
			{
				lastPosition_lod1 = vector5;
			}
			value = vector5;
			vector3 = lastPosition_lod1;
			Vector3? vector6 = value - vector3;
			if (lastWidth != resolution || lastHeight != resolution)
			{
				InitializeTextures(resolution, resolution);
			}
			LoadFoamTexture();
			if (!isDepthTextureInitialized)
			{
				LoadDepthTexture(GUID);
			}
			Shader.SetGlobalFloat("KW_FluidsRequiredReadPrebakedSim", (frameNumber == 0) ? 1 : 0);
			Shader.SetGlobalFloat("KW_FluidsVelocityAreaScale", 0.5f * (float)areaSize / 40f * flowSpeed);
			Shader.SetGlobalVector("KW_FluidsMapWorldPosition_lod0", vector2);
			Shader.SetGlobalVector("KW_FluidsMapWorldPosition_lod1", vector5);
			Shader.SetGlobalFloat("KW_FluidsMapAreaSize_lod0", areaSize);
			Shader.SetGlobalFloat("KW_FluidsMapAreaSize_lod1", areaSize * 4);
			FluidsData fluidsData = RenderFluidLod(this.fluidsData[0], this.fluidsData[1], flowSpeed * 0.5f, areaSize * 4, foamStrength * 2.5f, vector6.Value, vector5, canUseNextLod: false);
			FluidsData fluidsData2 = RenderFluidLod(this.fluidsData[2], this.fluidsData[3], flowSpeed * 1f, areaSize, foamStrength * 5f, vector4.Value, vector2, canUseNextLod: true, fluidsData.DataRT.rt);
			Shader.SetGlobalTexture("KW_Fluids_Lod0", fluidsData2.DataRT.rt);
			Shader.SetGlobalTexture("KW_FluidsFoam_Lod0", fluidsData2.FoamRT.rt);
			Shader.SetGlobalTexture("KW_Fluids_Lod1", fluidsData.DataRT.rt);
			Shader.SetGlobalTexture("KW_FluidsFoam_Lod1", fluidsData.FoamRT.rt);
			lastPosition = vector2;
			lastPosition_lod1 = vector5;
			frameNumber++;
		}
	}

	private FluidsData RenderFluidLod(FluidsData data1, FluidsData data2, float flowSpeedMultiplier, float areaSize, float foamTexelOffset, Vector3 offset, Vector3 worldPos, bool canUseNextLod, RenderTexture nextLod = null)
	{
		if (canUseNextLod)
		{
			fluidsMaterial.EnableKeyword("CAN_USE_NEXT_LOD");
			fluidsMaterial.SetTexture("_FluidsNextLod", nextLod);
		}
		else
		{
			fluidsMaterial.DisableKeyword("CAN_USE_NEXT_LOD");
		}
		fluidsMaterial.SetFloat("_FlowSpeed", flowSpeedMultiplier);
		fluidsMaterial.SetFloat("_AreaSize", areaSize);
		fluidsMaterial.SetFloat("_FoamTexelOffset", foamTexelOffset);
		FluidsData obj = ((frameNumber % 2 == 0) ? data1 : data2);
		FluidsData fluidsData = ((frameNumber % 2 == 0) ? data2 : data1);
		fluidsMaterial.SetVector("_CurrentPositionOffset", offset / areaSize);
		fluidsMaterial.SetVector("_CurrentFluidMapWorldPos", worldPos);
		Graphics.SetRenderTarget(fluidsData.MRT, fluidsData.DataRT.rt.depthBuffer);
		Graphics.Blit(obj.DataRT.rt, fluidsMaterial, 0);
		return fluidsData;
	}
}
