using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace KWS;

public class KW_ShorelineWaves : MonoBehaviour
{
	[Serializable]
	public class ShorelineData
	{
		[SerializeField]
		public List<ShorelineWaveInfo> ShorelineWaves = new List<ShorelineWaveInfo>();
	}

	[Serializable]
	public class ShorelineWaveInfo
	{
		[SerializeField]
		public int ID;

		[SerializeField]
		public float PositionX;

		[SerializeField]
		public float PositionZ;

		[SerializeField]
		public float EulerRotation;

		[SerializeField]
		public float ScaleX = 14f;

		[SerializeField]
		public float ScaleY = 4.5f;

		[SerializeField]
		public float ScaleZ = 16f;

		[SerializeField]
		public float TimeOffset;

		[SerializeField]
		public float DefaultScaleX = 14f;

		[SerializeField]
		public float DefaultScaleY = 4.5f;

		[SerializeField]
		public float DefaultScaleZ = 16f;
	}

	private class CustomLod
	{
		public GameObject Parent;

		public GameObject[] LodObjects;

		public GameObject[] ShadowObjects;

		public Vector3 Position;

		public int ActiveLod = -1;
	}

	private class DataQuadsMesh
	{
		private Mesh _mesh;

		private List<Vector3> _vertices = new List<Vector3>();

		private List<int> _triangles = new List<int>();

		private List<Vector2> _uv = new List<Vector2>();

		private List<Vector2> _uv2 = new List<Vector2>();

		private List<Vector2> _uv3 = new List<Vector2>();

		private List<Vector2> _uv4 = new List<Vector2>();

		private int vertOffset;

		public DataQuadsMesh(Mesh mesh)
		{
			vertOffset = 0;
			_mesh = mesh;
			_mesh.MarkDynamic();
		}

		public void WriteDataQuad(Vector3 position, Quaternion rotation, Vector3 scale, Vector2 uv2, Vector2 uv3, Vector2 uv4)
		{
			for (int i = 0; i < 4; i++)
			{
				_uv2.Add(uv2);
				_uv3.Add(uv3);
				_uv4.Add(uv4);
			}
			Matrix4x4 matrix4x = Matrix4x4.TRS(position, rotation, scale);
			_vertices.Add(matrix4x.MultiplyPoint3x4(new Vector3(-0.5f, -0.5f, 0f)));
			_vertices.Add(matrix4x.MultiplyPoint3x4(new Vector3(0.5f, -0.5f, 0f)));
			_vertices.Add(matrix4x.MultiplyPoint3x4(new Vector3(-0.5f, 0.5f, 0f)));
			_vertices.Add(matrix4x.MultiplyPoint3x4(new Vector3(0.5f, 0.5f, 0f)));
			_uv.Add(new Vector2(0f, 0f));
			_uv.Add(new Vector2(1f, 0f));
			_uv.Add(new Vector2(0f, 1f));
			_uv.Add(new Vector2(1f, 1f));
			_triangles.Add(vertOffset);
			_triangles.Add(1 + vertOffset);
			_triangles.Add(2 + vertOffset);
			_triangles.Add(2 + vertOffset);
			_triangles.Add(1 + vertOffset);
			_triangles.Add(3 + vertOffset);
			vertOffset += 4;
		}

		public void Apply()
		{
			_mesh.vertices = _vertices.ToArray();
			_mesh.triangles = _triangles.ToArray();
			_mesh.SetUVs(0, _uv);
			_mesh.SetUVs(1, _uv2);
			_mesh.SetUVs(2, _uv3);
			_mesh.SetUVs(3, _uv4);
			Bounds bounds = _mesh.bounds;
			bounds.size = Vector3.one * 100000f;
			_mesh.bounds = bounds;
		}
	}

	public WaterBody WaterInstance;

	private const string shorelineWaveBakinng_shaderName = "Hidden/KriptoFX/KWS/ShorelineWavePosition";

	private const string path_shoreLineFolder = "ShorelineMaps";

	private const string path_shoreLineWavesData = "KW_ShorelineWavesData";

	private const string path_shorelineDepthData = "KW_Shoreline_DepthData";

	private const string path_shorelineDepth = "KW_Shoreline_Depth";

	private const string path_shorelineMapUV1 = "KW_Shoreline1_UV_Angle_Alpha";

	private const string path_shorelineMapData1 = "KW_BakedWaves1_TimeOffset_Scale";

	private const string path_shorelineMapUV2 = "KW_Shoreline2_UV_Angle_Alpha";

	private const string path_shorelineMapData2 = "KW_BakedWaves2_TimeOffset_Scale";

	private const string path_ToShorelineWaveTex = "Shoreline_Pos_14x15";

	private const string path_ToShorelineWaveNormTex = "Shoreline_Norm_14x15";

	private const string path_VAT_PositionTex = "VAT_Position";

	private const string path_VAT_AlphaTex = "VAT_Alpha";

	private const string path_VAT_RangeLookupTex = "VAT_RangeLookup";

	private const string path_VAT_OffsetTex = "BeachWaveParticlesOffset";

	private int ID_KW_ShorelineAreaPos = Shader.PropertyToID("KW_ShorelineAreaPos");

	private int ID_KW_ShorelineDepth = Shader.PropertyToID("KW_ShorelineDepthTex");

	private int ID_KW_ShorelineDepthOrthoSize = Shader.PropertyToID("KW_ShorelineDepthOrthoSize");

	private int ID_KW_ShorelineDepthNearFarDistance = Shader.PropertyToID("KW_ShorelineDepth_Near_Far_Dist");

	private int ID_KW_ShorelineWaveDisplacement = Shader.PropertyToID("KW_ShorelineWaveDisplacement");

	private int ID_KW_ShorelineWaveNormal = Shader.PropertyToID("KW_ShorelineWaveNormal");

	private int ID_KW_ShorelineVAT_Mesh = Shader.PropertyToID("KW_Vat_Mesh");

	private int ID_KW_ShorelineVAT_Position = Shader.PropertyToID("KW_VAT_Position");

	private int ID_KW_ShorelineVAT_Alpha = Shader.PropertyToID("KW_VAT_Alpha");

	private int ID_KW_ShorelineVAT_RangeLookup = Shader.PropertyToID("KW_VAT_RangeLookup");

	private int ID_KW_ShorelineVAT_Offset = Shader.PropertyToID("KW_VAT_Offset");

	private int ID_KW_ShorelineMapSize = Shader.PropertyToID("KW_WavesMapSize");

	private Texture2D shorelineWaveDisplacementTex;

	private Texture2D shorelineWaveNormalTex;

	private Mesh VAT_Mesh_Lod0;

	private Mesh VAT_Mesh_Lod1;

	private Mesh VAT_Mesh_Lod2;

	private Mesh VAT_Mesh_Lod3;

	private Mesh VAT_Mesh_Lod4;

	private Mesh VAT_Mesh_Lod5;

	private Mesh VAT_Mesh_Lod6;

	private Mesh VAT_Mesh_Lod7;

	public Texture2D VAT_Position;

	public Texture2D VAT_Alpha;

	private Texture2D VAT_RangeLookup;

	private Texture2D VAT_Offset;

	private Camera cam;

	private GameObject camGO;

	private Camera depthCam;

	private GameObject depthCamGO;

	private Material waveMaterial;

	private Material foamMaterial;

	private Material foamShadowMaterial;

	private Mesh tempMesh1;

	private Mesh tempMesh2;

	public KWS_CoreUtils.TemporaryRenderTexture depthRT = new KWS_CoreUtils.TemporaryRenderTexture();

	public KWS_CoreUtils.TemporaryRenderTexture wavesRT1 = new KWS_CoreUtils.TemporaryRenderTexture();

	public KWS_CoreUtils.TemporaryRenderTexture wavesRT2 = new KWS_CoreUtils.TemporaryRenderTexture();

	public KWS_CoreUtils.TemporaryRenderTexture wavesDataRT1 = new KWS_CoreUtils.TemporaryRenderTexture();

	public KWS_CoreUtils.TemporaryRenderTexture wavesDataRT2 = new KWS_CoreUtils.TemporaryRenderTexture();

	public Texture2D depth_tex;

	public Texture2D waves_tex1;

	public Texture2D waves_tex2;

	public Texture2D wavesData1_tex;

	public Texture2D wavesData2_tex;

	private List<GameObject> wavesObjects = new List<GameObject>();

	private Dictionary<int, CustomLod> foamGameObjects = new Dictionary<int, CustomLod>();

	private List<GameObject> foamLodsForLateDeactivation = new List<GameObject>();

	private ShorelineData _shorelineData;

	private KW_WaterOrthoDepth.OrthoDepthParams depthParams;

	private bool isInitializedEditorResources;

	private bool isInitializedShorelineResources;

	private const float HeightWave1 = 7000f;

	private const float HeightWave2 = 7010f;

	private const float GlobalTimeOffsetMultiplier = 34f;

	private const float GlobalTimeSpeedMultiplier = 1f;

	private const int nearPlaneDepth = -2;

	private const int farPlaneDepth = 100;

	private int _lastShorelineAreaSize;

	private Vector3 _lastShorelinePos;

	private const int VATMeshMaxParticlesCount = 385871;

	public float[] LodFoamSize = new float[8] { 0f, 0.02f, 0.045f, 0.07f, 0.11f, 0.15f, 0.22f, 0.3f };

	public float[] LodDistances_High = new float[8] { 40f, 43f, 46f, 50f, 54f, 60f, 70f, 90f };

	public float[] LodDistances_Medium = new float[8] { 20f, 25f, 30f, 35f, 40f, 45f, 50f, 70f };

	public float[] LodDistances_Low = new float[8] { 10f, 13f, 16f, 20f, 24f, 30f, 40f, 60f };

	private float UpdateEachSeconds = 0.5f;

	private float lastLodUpdateLeftTime;

	private bool updateLodTest;

	private bool lastFoamShadowsStatus;

	public void InitializeMaterials()
	{
		if (foamMaterial == null)
		{
			foamMaterial = KWS_CoreUtils.CreateMaterial(KWS_CoreUtils.GetShaderNameForPipeline(KWS_ShaderConstants.ShaderNames.ShorelineFoamParticles_shaderName));
			WaterInstance.AddMaterialToWaterRendering(foamMaterial);
		}
		if (foamShadowMaterial == null)
		{
			foamShadowMaterial = KWS_CoreUtils.CreateMaterial(KWS_CoreUtils.GetShaderNameForPipeline(KWS_ShaderConstants.ShaderNames.ShorelineFoamParticlesShadow_shaderName));
			WaterInstance.AddMaterialToWaterRendering(foamShadowMaterial);
		}
	}

	public async Task<ShorelineData> GetShorelineData(string GUID)
	{
		if (_shorelineData == null || _shorelineData.ShorelineWaves == null || _shorelineData.ShorelineWaves.Count == 0)
		{
			string text = Path.Combine(KW_Extensions.GetPathToStreamingAssetsFolder(), "ShorelineMaps", GUID);
			if (!Directory.Exists(text))
			{
				_shorelineData = new ShorelineData();
				return _shorelineData;
			}
			_shorelineData = await KW_Extensions.DeserializeFromFile<ShorelineData>(Path.Combine(text, "KW_ShorelineWavesData"));
			if (_shorelineData == null)
			{
				_shorelineData = new ShorelineData();
			}
		}
		return _shorelineData;
	}

	public async Task BakeWavesToTexture(int areaSize, Vector3 shorelineAreaPos, float curvedSurfacesQualityScale, Vector3 waterPos, string GUID)
	{
		List<ShorelineWaveInfo> shorelineWaves = (await GetShorelineData(GUID)).ShorelineWaves;
		if (shorelineWaves.Count == 0)
		{
			return;
		}
		if (!isInitializedEditorResources)
		{
			InitializeEditorResources();
		}
		if (tempMesh1 == null)
		{
			tempMesh1 = new Mesh();
		}
		if (tempMesh2 == null)
		{
			tempMesh2 = new Mesh();
		}
		DataQuadsMesh dataQuadsMesh = new DataQuadsMesh(tempMesh1);
		DataQuadsMesh dataQuadsMesh2 = new DataQuadsMesh(tempMesh2);
		int val = areaSize * 2;
		val = Math.Min(val, 4096);
		for (int i = 0; i < shorelineWaves.Count; i++)
		{
			float num = 1f * (float)areaSize / (float)val;
			Vector2 vector = new Vector2(Mathf.Round(shorelineWaves[i].PositionX / num) * num, Mathf.Round(shorelineWaves[i].PositionZ / num) * num);
			Vector2 vector2 = new Vector2(Mathf.Round(shorelineWaves[i].ScaleX / num) * num, Mathf.Round(shorelineWaves[i].ScaleZ / num) * num);
			Vector3 position = new Vector3(vector.x, 0f, vector.y);
			Quaternion rotation = Quaternion.Euler(270f, 0f, shorelineWaves[i].EulerRotation);
			Vector2 vector3 = vector2;
			Vector2 vector4 = new Vector2(num * vector3.x, num * vector3.y);
			Vector2 uv = new Vector2(1f - (vector4.x - num) / vector4.x, 1f - (vector4.y - num) / vector4.y);
			float num2 = shorelineWaves[i].ScaleY / shorelineWaves[i].DefaultScaleY;
			if (num2 < 1f)
			{
				num2 *= Mathf.Lerp(0.25f, 1f, num2);
			}
			((shorelineWaves[i].ID % 2 == 0) ? dataQuadsMesh : dataQuadsMesh2).WriteDataQuad(position, rotation, vector3, uv, new Vector2(num2, shorelineWaves[i].TimeOffset), new Vector2(rotation.eulerAngles.y % 360f / 360f, 0f));
		}
		dataQuadsMesh.Apply();
		dataQuadsMesh2.Apply();
		InitializeEditorTextures(val);
		RenderBuffer activeColorBuffer = Graphics.activeColorBuffer;
		RenderBuffer activeDepthBuffer = Graphics.activeDepthBuffer;
		waveMaterial.SetVector("KW_ShorelineAreaPos", shorelineAreaPos);
		waveMaterial.SetFloat("KW_ShorelineAreaSize", areaSize);
		waveMaterial.SetPass(0);
		Graphics.SetRenderTarget(new RenderBuffer[2]
		{
			wavesRT1.rt.colorBuffer,
			wavesDataRT1.rt.colorBuffer
		}, wavesRT1.rt.depthBuffer);
		GL.Clear(clearDepth: false, clearColor: true, new Color(0f, 0f, 0f, 0f));
		Graphics.DrawMeshNow(tempMesh1, Matrix4x4.identity);
		Graphics.SetRenderTarget(new RenderBuffer[2]
		{
			wavesRT2.rt.colorBuffer,
			wavesDataRT2.rt.colorBuffer
		}, wavesRT2.rt.depthBuffer);
		GL.Clear(clearDepth: false, clearColor: true, new Color(0f, 0f, 0f, 0f));
		Graphics.DrawMeshNow(tempMesh2, Matrix4x4.identity);
		Graphics.SetRenderTarget(activeColorBuffer, activeDepthBuffer);
		int depthTextureSize = Mathf.Min(4096, (int)((float)val * curvedSurfacesQualityScale));
		shorelineAreaPos.y = base.transform.position.y;
		KW_WaterOrthoDepth.RenderDepth(depthCam, depthRT, shorelineAreaPos, areaSize, depthTextureSize);
		if (depthParams == null)
		{
			depthParams = new KW_WaterOrthoDepth.OrthoDepthParams();
		}
		depthParams.SetData(areaSize, waterPos);
		UpdateShaderParameters();
	}

	public void SavesWavesParamsToDataFolder(string GUID, string pathToBakedDataFolder = "")
	{
		if (pathToBakedDataFolder == string.Empty)
		{
			pathToBakedDataFolder = KW_Extensions.GetPathToStreamingAssetsFolder();
		}
		KW_Extensions.SerializeToFile(Path.Combine(pathToBakedDataFolder, "ShorelineMaps", GUID, "KW_ShorelineWavesData"), _shorelineData);
	}

	public void SaveWavesToDataFolder(string GUID)
	{
		string pathToStreamingAssetsFolder = KW_Extensions.GetPathToStreamingAssetsFolder();
		SavesWavesParamsToDataFolder(GUID, pathToStreamingAssetsFolder);
		wavesRT1.rt.SaveRenderTextureToFile(Path.Combine(pathToStreamingAssetsFolder, "ShorelineMaps", GUID, "KW_Shoreline1_UV_Angle_Alpha"), TextureFormat.RGBAHalf);
		wavesRT2.rt.SaveRenderTextureToFile(Path.Combine(pathToStreamingAssetsFolder, "ShorelineMaps", GUID, "KW_Shoreline2_UV_Angle_Alpha"), TextureFormat.RGBAHalf);
		wavesDataRT1.rt.SaveRenderTextureToFile(Path.Combine(pathToStreamingAssetsFolder, "ShorelineMaps", GUID, "KW_BakedWaves1_TimeOffset_Scale"), TextureFormat.RGHalf);
		wavesDataRT2.rt.SaveRenderTextureToFile(Path.Combine(pathToStreamingAssetsFolder, "ShorelineMaps", GUID, "KW_BakedWaves2_TimeOffset_Scale"), TextureFormat.RGHalf);
	}

	public void SaveOrthoDepth(string GUID)
	{
		string pathToStreamingAssetsFolder = KW_Extensions.GetPathToStreamingAssetsFolder();
		KW_WaterOrthoDepth.SaveDepthTextureToFile(depthRT, Path.Combine(pathToStreamingAssetsFolder, "ShorelineMaps", GUID, "KW_Shoreline_Depth"));
		KW_WaterOrthoDepth.SaveDepthDataToFile(depthParams, Path.Combine(pathToStreamingAssetsFolder, "ShorelineMaps", GUID, "KW_Shoreline_DepthData"));
	}

	public async Task<bool> RenderShorelineWavesWithFoam(int shorelineAreaSize, Vector3 shorelineAreaPos, string GUID)
	{
		List<ShorelineWaveInfo> shorelineWaves = (await GetShorelineData(GUID)).ShorelineWaves;
		if (shorelineWaves.Count == 0)
		{
			return false;
		}
		InitializeMaterials();
		if (!isInitializedShorelineResources)
		{
			await InitializeShorelineResources(GUID);
		}
		_lastShorelineAreaSize = shorelineAreaSize;
		_lastShorelinePos = shorelineAreaPos;
		UpdateShaderParameters();
		RenderFoam(shorelineWaves);
		return true;
	}

	private void RenderFoam(List<ShorelineWaveInfo> shorelineWavesData)
	{
		if (VAT_Mesh_Lod0 == null || foamMaterial == null || foamShadowMaterial == null)
		{
			return;
		}
		Mesh[] array = new Mesh[8] { VAT_Mesh_Lod0, VAT_Mesh_Lod1, VAT_Mesh_Lod2, VAT_Mesh_Lod3, VAT_Mesh_Lod4, VAT_Mesh_Lod5, VAT_Mesh_Lod6, VAT_Mesh_Lod7 };
		MaterialPropertyBlock props = new MaterialPropertyBlock();
		List<int> list = new List<int>();
		foreach (ShorelineWaveInfo shorelineWavesDatum in shorelineWavesData)
		{
			if (!foamGameObjects.ContainsKey(shorelineWavesDatum.ID))
			{
				GameObject gameObject = new GameObject("FoamParticles");
				gameObject.transform.parent = base.transform;
				CustomLod customLod = new CustomLod
				{
					Parent = gameObject,
					LodObjects = new GameObject[array.Length],
					ShadowObjects = new GameObject[array.Length]
				};
				for (int i = 0; i < array.Length; i++)
				{
					GameObject gameObject2 = CreateLodWave("FoamParticles_Lod" + i, gameObject.transform, array[i], props, shorelineWavesDatum.TimeOffset, LodFoamSize[i], useShadows: false);
					Mesh mesh = ((array.Length > i + KWS_Settings.Shoreline.ShadowParticlesDivider) ? array[i + KWS_Settings.Shoreline.ShadowParticlesDivider] : array.Last());
					GameObject gameObject3 = CreateLodWave("FoamParticlesShadow_Lod" + i, gameObject2.transform, mesh, props, shorelineWavesDatum.TimeOffset, LodFoamSize[i] + 0.25f, useShadows: true);
					customLod.LodObjects[i] = gameObject2;
					customLod.ShadowObjects[i] = gameObject3;
				}
				foamGameObjects.Add(shorelineWavesDatum.ID, customLod);
			}
			list.Add(shorelineWavesDatum.ID);
			CustomLod customLod2 = foamGameObjects[shorelineWavesDatum.ID];
			float num = Mathf.Lerp(0.15f, 0f, Mathf.Clamp01(shorelineWavesDatum.ScaleY / shorelineWavesDatum.DefaultScaleY));
			customLod2.Parent.transform.position = new Vector3(shorelineWavesDatum.PositionX, base.transform.position.y + num, shorelineWavesDatum.PositionZ);
			customLod2.Parent.transform.rotation = Quaternion.Euler(0f, shorelineWavesDatum.EulerRotation, 0f);
			customLod2.Parent.transform.localScale = new Vector3(shorelineWavesDatum.ScaleX / shorelineWavesDatum.DefaultScaleX, shorelineWavesDatum.ScaleY / shorelineWavesDatum.DefaultScaleY, shorelineWavesDatum.ScaleZ / shorelineWavesDatum.DefaultScaleZ);
			customLod2.Position = customLod2.Parent.transform.position;
		}
		RemoveNotActualFoam(list);
	}

	private void RemoveNotActualFoam(List<int> activeID)
	{
		foreach (KeyValuePair<int, CustomLod> item in foamGameObjects.ToList())
		{
			if (!activeID.Contains(item.Key))
			{
				KW_Extensions.SafeDestroy(foamGameObjects[item.Key].Parent);
				foamGameObjects.Remove(item.Key);
			}
		}
	}

	private GameObject CreateLodWave(string lodName, Transform parent, Mesh mesh, MaterialPropertyBlock props, float timeOffset, float lodParticleSize, bool useShadows)
	{
		GameObject obj = new GameObject(lodName);
		obj.SetActive(value: false);
		obj.transform.parent = parent;
		obj.layer = 4;
		obj.AddComponent<MeshFilter>().sharedMesh = mesh;
		MeshRenderer meshRenderer = obj.AddComponent<MeshRenderer>();
		meshRenderer.sharedMaterial = (useShadows ? foamShadowMaterial : foamMaterial);
		meshRenderer.shadowCastingMode = (useShadows ? ShadowCastingMode.TwoSided : ShadowCastingMode.Off);
		meshRenderer.GetPropertyBlock(props);
		props.SetFloat("KW_WaveTimeOffset", timeOffset);
		props.SetFloat("KW_SizeAdditiveScale", lodParticleSize);
		meshRenderer.SetPropertyBlock(props);
		return obj;
	}

	public void ClearFoam()
	{
		if (wavesObjects != null)
		{
			foreach (GameObject wavesObject in wavesObjects)
			{
				KW_Extensions.SafeDestroy(wavesObject);
			}
			wavesObjects.Clear();
		}
		if (foamGameObjects != null)
		{
			foreach (KeyValuePair<int, CustomLod> foamGameObject in foamGameObjects)
			{
				KW_Extensions.SafeDestroy(foamGameObject.Value.Parent);
			}
			foamGameObjects.Clear();
		}
		foamLodsForLateDeactivation.Clear();
	}

	public void ClearShorelineWavesWithFoam(string GUID)
	{
		ClearFoam();
		if (_shorelineData != null && _shorelineData.ShorelineWaves != null)
		{
			_shorelineData.ShorelineWaves.Clear();
		}
		string path = Path.Combine(KW_Extensions.GetPathToStreamingAssetsFolder(), "ShorelineMaps", GUID);
		if (Directory.Exists(path))
		{
			Directory.Delete(path, recursive: true);
		}
		ReleaseEditorResources();
		isInitializedEditorResources = false;
	}

	public void Release()
	{
		OnDisable();
	}

	public void UpdateLodLevels(Vector3 camPos, int qualityLevel, bool foamCastShadows, bool foamReceiveShadows)
	{
		if (!isInitializedShorelineResources || foamGameObjects.Count == 0)
		{
			return;
		}
		foreach (GameObject item in foamLodsForLateDeactivation)
		{
			if (item != null)
			{
				item.SetActive(value: false);
			}
		}
		if (lastLodUpdateLeftTime < 0f)
		{
			lastLodUpdateLeftTime = 0f;
		}
		lastLodUpdateLeftTime += KW_Extensions.DeltaTime();
		if (lastLodUpdateLeftTime < UpdateEachSeconds)
		{
			return;
		}
		lastLodUpdateLeftTime = 0f;
		foamLodsForLateDeactivation.Clear();
		foreach (KeyValuePair<int, CustomLod> foamGameObject in foamGameObjects)
		{
			if (foamGameObject.Value == null)
			{
				continue;
			}
			CustomLod value = foamGameObject.Value;
			GameObject[] lodObjects = value.LodObjects;
			float num = Vector3.Distance(camPos, value.Position);
			int num2 = 0;
			for (int i = 0; i < lodObjects.Length; i++)
			{
				float num3 = 10f;
				switch (qualityLevel)
				{
				case 0:
					num3 = LodDistances_High[i];
					break;
				case 1:
					num3 = LodDistances_Medium[i];
					break;
				case 2:
					num3 = LodDistances_Low[i];
					break;
				}
				if (num > num3)
				{
					num2 = i;
				}
			}
			if (num2 != value.ActiveLod)
			{
				if (value.ActiveLod != -1)
				{
					foamLodsForLateDeactivation.Add(lodObjects[value.ActiveLod]);
				}
				value.ActiveLod = num2;
				lodObjects[num2].SetActive(value: true);
			}
		}
		if (lastFoamShadowsStatus != foamCastShadows)
		{
			foreach (KeyValuePair<int, CustomLod> foamGameObject2 in foamGameObjects)
			{
				if (foamGameObject2.Value != null)
				{
					GameObject[] shadowObjects = foamGameObject2.Value.ShadowObjects;
					for (int j = 0; j < shadowObjects.Length; j++)
					{
						shadowObjects[j].SetActive(foamCastShadows);
					}
				}
			}
			lastFoamShadowsStatus = foamCastShadows;
		}
		foamMaterial.SetKeyword(KWS_ShaderConstants.ShorelineKeywords.FOAM_RECEIVE_SHADOWS, foamReceiveShadows);
		UpdateFoamParameters();
	}

	private void OnDisable()
	{
		KW_Extensions.SafeDestroy(camGO, waveMaterial, foamMaterial, foamShadowMaterial);
		ClearFoam();
		if (_shorelineData != null && _shorelineData.ShorelineWaves != null)
		{
			_shorelineData.ShorelineWaves.Clear();
		}
		ReleaseEditorResources();
		KW_Extensions.SafeDestroy(foamMaterial, foamShadowMaterial, shorelineWaveDisplacementTex, shorelineWaveNormalTex, VAT_Mesh_Lod0, VAT_Mesh_Lod1, VAT_Mesh_Lod2, VAT_Mesh_Lod3, VAT_Mesh_Lod4, VAT_Mesh_Lod5, VAT_Mesh_Lod6, VAT_Mesh_Lod7, VAT_Position, VAT_Alpha, VAT_RangeLookup, VAT_Offset);
		isInitializedShorelineResources = false;
		isInitializedEditorResources = false;
		lastLodUpdateLeftTime = 0f;
		lastFoamShadowsStatus = false;
	}

	public void ReleaseEditorResources()
	{
		KW_Extensions.SafeDestroy(waves_tex1, waves_tex2, wavesData1_tex, wavesData2_tex, depth_tex, camGO, depthCamGO, tempMesh1, tempMesh2);
		KWS_CoreUtils.ReleaseTemporaryRenderTextures(true, wavesRT1, wavesRT2, wavesDataRT1, wavesDataRT2);
		depthRT.Release(unlink: true);
	}

	public async Task InitialiseShorelineEditorResources(string GUID)
	{
		await InitializeShorelineResources(GUID);
	}

	public async Task InitializeShorelineResources(string GUID)
	{
		string pathToBakedDataFolder = KW_Extensions.GetPathToStreamingAssetsFolder();
		if (shorelineWaveDisplacementTex == null)
		{
			shorelineWaveDisplacementTex = await KW_Extensions.ReadTextureFromFileAsync(Path.Combine(pathToBakedDataFolder, "ShorelineMaps", "Shoreline_Pos_14x15"));
		}
		if (shorelineWaveNormalTex == null)
		{
			shorelineWaveNormalTex = await KW_Extensions.ReadTextureFromFileAsync(Path.Combine(pathToBakedDataFolder, "ShorelineMaps", "Shoreline_Norm_14x15"));
		}
		if (VAT_Position == null)
		{
			VAT_Position = await KW_Extensions.ReadTextureFromFileAsync(Path.Combine(pathToBakedDataFolder, "ShorelineMaps", "VAT_Position"), linear: true, FilterMode.Point);
		}
		if (VAT_Alpha == null)
		{
			VAT_Alpha = await KW_Extensions.ReadTextureFromFileAsync(Path.Combine(pathToBakedDataFolder, "ShorelineMaps", "VAT_Alpha"), linear: true, FilterMode.Point);
		}
		if (VAT_RangeLookup == null)
		{
			VAT_RangeLookup = await KW_Extensions.ReadTextureFromFileAsync(Path.Combine(pathToBakedDataFolder, "ShorelineMaps", "VAT_RangeLookup"), linear: true, FilterMode.Point);
		}
		if (VAT_Offset == null)
		{
			VAT_Offset = await KW_Extensions.ReadTextureFromFileAsync(Path.Combine(pathToBakedDataFolder, "ShorelineMaps", "BeachWaveParticlesOffset"));
		}
		if (VAT_Mesh_Lod0 == null)
		{
			Vector3 size = new Vector3(14f, 4.5f, 16f);
			VAT_Mesh_Lod0 = CreateVATMesh(385871, size, 0);
			VAT_Mesh_Lod1 = CreateVATMesh(385871, size, 1);
			VAT_Mesh_Lod2 = CreateVATMesh(385871, size, 2);
			VAT_Mesh_Lod3 = CreateVATMesh(385871, size, 3);
			VAT_Mesh_Lod4 = CreateVATMesh(385871, size, 4);
			VAT_Mesh_Lod5 = CreateVATMesh(385871, size, 5);
			VAT_Mesh_Lod6 = CreateVATMesh(385871, size, 6);
			VAT_Mesh_Lod7 = CreateVATMesh(385871, size, 7);
		}
		if (foamMaterial != null)
		{
			foamMaterial.SetTexture(ID_KW_ShorelineVAT_Position, VAT_Position);
			foamMaterial.SetTexture(ID_KW_ShorelineVAT_Alpha, VAT_Alpha);
			foamMaterial.SetTexture(ID_KW_ShorelineVAT_RangeLookup, VAT_RangeLookup);
			foamMaterial.SetTexture(ID_KW_ShorelineVAT_Offset, VAT_Offset);
		}
		if (foamShadowMaterial != null)
		{
			foamShadowMaterial.SetTexture(ID_KW_ShorelineVAT_Position, VAT_Position);
			foamShadowMaterial.SetTexture(ID_KW_ShorelineVAT_Alpha, VAT_Alpha);
			foamShadowMaterial.SetTexture(ID_KW_ShorelineVAT_RangeLookup, VAT_RangeLookup);
			foamShadowMaterial.SetTexture(ID_KW_ShorelineVAT_Offset, VAT_Offset);
		}
		if (foamMaterial != null && (bool)VAT_Mesh_Lod0 && VAT_Position != null && foamShadowMaterial != null)
		{
			isInitializedShorelineResources = true;
		}
		string pathToShorelineDirectory = Path.Combine(pathToBakedDataFolder, "ShorelineMaps", GUID);
		if (File.Exists(Path.Combine(pathToShorelineDirectory, "KW_Shoreline1_UV_Angle_Alpha.gz")))
		{
			if (waves_tex1 == null)
			{
				waves_tex1 = await KW_Extensions.ReadTextureFromFileAsync(Path.Combine(pathToShorelineDirectory, "KW_Shoreline1_UV_Angle_Alpha"), linear: true, FilterMode.Bilinear, TextureWrapMode.Clamp);
			}
			if (waves_tex2 == null)
			{
				waves_tex2 = await KW_Extensions.ReadTextureFromFileAsync(Path.Combine(pathToShorelineDirectory, "KW_Shoreline2_UV_Angle_Alpha"), linear: true, FilterMode.Bilinear, TextureWrapMode.Clamp);
			}
			if (wavesData1_tex == null)
			{
				wavesData1_tex = await KW_Extensions.ReadTextureFromFileAsync(Path.Combine(pathToShorelineDirectory, "KW_BakedWaves1_TimeOffset_Scale"), linear: true, FilterMode.Point, TextureWrapMode.Clamp);
			}
			if (wavesData2_tex == null)
			{
				wavesData2_tex = await KW_Extensions.ReadTextureFromFileAsync(Path.Combine(pathToShorelineDirectory, "KW_BakedWaves2_TimeOffset_Scale"), linear: true, FilterMode.Point, TextureWrapMode.Clamp);
			}
			depthParams = await KW_Extensions.DeserializeFromFile<KW_WaterOrthoDepth.OrthoDepthParams>(Path.Combine(pathToBakedDataFolder, "ShorelineMaps", GUID, "KW_Shoreline_DepthData"));
			if (depth_tex == null)
			{
				depth_tex = await KW_Extensions.ReadTextureFromFileAsync(Path.Combine(pathToBakedDataFolder, "ShorelineMaps", GUID, "KW_Shoreline_Depth"));
			}
			if (foamMaterial != null)
			{
				foamMaterial.SetTexture(ID_KW_ShorelineDepth, (depthRT.rt != null) ? ((Texture)depthRT.rt) : ((Texture)depth_tex));
				foamMaterial.SetFloat(ID_KW_ShorelineDepthOrthoSize, depthParams.OtrhograpicSize);
				foamMaterial.SetVector(ID_KW_ShorelineDepthNearFarDistance, new Vector3(-2f, 100f, 102f));
			}
			if (foamShadowMaterial != null)
			{
				foamShadowMaterial.SetTexture(ID_KW_ShorelineDepth, (depthRT.rt != null) ? ((Texture)depthRT.rt) : ((Texture)depth_tex));
				foamShadowMaterial.SetFloat(ID_KW_ShorelineDepthOrthoSize, depthParams.OtrhograpicSize);
				foamShadowMaterial.SetVector(ID_KW_ShorelineDepthNearFarDistance, new Vector3(-2f, 100f, 102f));
			}
		}
	}

	private void InitializeEditorTextures(int size)
	{
		wavesRT1.Alloc("waves1_rt", size, size, 0, GraphicsFormat.R16G16B16A16_SFloat);
		wavesRT2.Alloc("waves2_rt", size, size, 0, GraphicsFormat.R16G16B16A16_SFloat);
		wavesDataRT1.Alloc("wavesData1_rt", size, size, 0, GraphicsFormat.R16G16B16A16_SFloat);
		wavesDataRT2.Alloc("wavesData2_rt", size, size, 0, GraphicsFormat.R16G16B16A16_SFloat);
	}

	private void InitializeEditorResources()
	{
		waveMaterial = KWS_CoreUtils.CreateMaterial("Hidden/KriptoFX/KWS/ShorelineWavePosition");
		depthCam = KW_WaterOrthoDepth.InitializeDepthCamera(-2f, 100f, base.transform);
		depthCamGO = depthCam.gameObject;
		isInitializedEditorResources = true;
	}

	public Mesh CreateVATMesh(int maxParticlesCount, Vector3 size, int lodLevel)
	{
		float num = Mathf.Pow(2f, lodLevel);
		int num2 = (int)(1f * (float)maxParticlesCount / num);
		Vector3[] array = new Vector3[3 * num2];
		int[] array2 = new int[3 * num2];
		List<Vector3> list = new List<Vector3>(3 * num2);
		int num3 = 0;
		int num4 = 0;
		Vector3 vector = new Vector3(0f, 0f, 0f);
		Vector3 vector2 = new Vector3(1f, 0f, 0f);
		Vector3 vector3 = new Vector3(1f, 1f, 0f);
		for (int i = 0; i < num2; i++)
		{
			array[num3] = vector;
			array[num3 + 1] = vector2;
			array[num3 + 2] = vector3;
			array2[num4] = num3;
			array2[num4 + 1] = num3 + 1;
			array2[num4 + 2] = num3 + 2;
			list.Add(new Vector3(0f, 0f, 1f * (float)i * num));
			list.Add(new Vector3(1f, 0f, 1f * (float)i * num));
			list.Add(new Vector3(1f, 1f, 1f * (float)i * num));
			num3 += 3;
			num4 += 3;
		}
		Mesh mesh = new Mesh();
		mesh.indexFormat = IndexFormat.UInt32;
		mesh.vertices = array;
		mesh.triangles = array2;
		mesh.SetUVs(0, list);
		mesh.bounds = new Bounds(Vector3.zero, size);
		return mesh;
	}

	private void UpdateShaderParameters()
	{
		Texture item = ((wavesRT1.rt != null) ? ((Texture)wavesRT1.rt) : ((Texture)waves_tex1));
		Texture item2 = ((wavesRT2.rt != null) ? ((Texture)wavesRT2.rt) : ((Texture)waves_tex2));
		Texture item3 = ((wavesDataRT1.rt != null) ? ((Texture)wavesDataRT1.rt) : ((Texture)wavesData1_tex));
		Texture item4 = ((wavesDataRT2.rt != null) ? ((Texture)wavesDataRT2.rt) : ((Texture)wavesData2_tex));
		WaterInstance.SetTextures((KWS_ShaderConstants.ShorelineID.KW_BakedWaves1_UV_Angle_Alpha, item), (KWS_ShaderConstants.ShorelineID.KW_BakedWaves2_UV_Angle_Alpha, item2), (KWS_ShaderConstants.ShorelineID.KW_BakedWaves1_TimeOffset_Scale, item3), (KWS_ShaderConstants.ShorelineID.KW_BakedWaves2_TimeOffset_Scale, item4), (ID_KW_ShorelineWaveDisplacement, shorelineWaveDisplacementTex), (ID_KW_ShorelineWaveNormal, shorelineWaveNormalTex));
		WaterInstance.SetFloats((KWS_ShaderConstants.ShorelineID.KW_GlobalTimeOffsetMultiplier, 34f), (KWS_ShaderConstants.ShorelineID.KW_GlobalTimeSpeedMultiplier, 1f), (ID_KW_ShorelineMapSize, _lastShorelineAreaSize));
		WaterInstance.SetVectors((ID_KW_ShorelineAreaPos, _lastShorelinePos));
		if (depthParams != null)
		{
			WaterInstance.SetTextures(ID_KW_ShorelineDepth, (depthRT.rt != null) ? ((Texture)depthRT.rt) : ((Texture)depth_tex));
			WaterInstance.SetFloats((ID_KW_ShorelineDepthOrthoSize, depthParams.OtrhograpicSize));
			WaterInstance.SetVectors((ID_KW_ShorelineDepthNearFarDistance, new Vector3(-2f, 100f, 102f)));
		}
	}

	private void UpdateFoamParameters()
	{
		if (!(foamMaterial == null) && !(foamShadowMaterial == null))
		{
			foamMaterial.SetFloat(KWS_ShaderConstants.ShorelineID.KW_GlobalTimeOffsetMultiplier, 34f);
			foamMaterial.SetFloat(KWS_ShaderConstants.ShorelineID.KW_GlobalTimeSpeedMultiplier, 1f);
			if (depthParams != null)
			{
				foamMaterial.SetTexture(ID_KW_ShorelineDepth, (depthRT.rt != null) ? ((Texture)depthRT.rt) : ((Texture)depth_tex));
				foamMaterial.SetFloat(ID_KW_ShorelineDepthOrthoSize, depthParams.OtrhograpicSize);
				foamMaterial.SetVector(ID_KW_ShorelineDepthNearFarDistance, new Vector3(-2f, 100f, 102f));
			}
			foamMaterial.SetTexture(ID_KW_ShorelineWaveDisplacement, shorelineWaveDisplacementTex);
			foamMaterial.SetTexture(ID_KW_ShorelineWaveNormal, shorelineWaveNormalTex);
			foamMaterial.SetFloat(ID_KW_ShorelineMapSize, _lastShorelineAreaSize);
			foamMaterial.SetVector(ID_KW_ShorelineAreaPos, _lastShorelinePos);
			foamShadowMaterial.SetFloat(KWS_ShaderConstants.ShorelineID.KW_GlobalTimeOffsetMultiplier, 34f);
			foamShadowMaterial.SetFloat(KWS_ShaderConstants.ShorelineID.KW_GlobalTimeSpeedMultiplier, 1f);
			if (depthParams != null)
			{
				foamShadowMaterial.SetTexture(ID_KW_ShorelineDepth, (depthRT.rt != null) ? ((Texture)depthRT.rt) : ((Texture)depth_tex));
				foamShadowMaterial.SetFloat(ID_KW_ShorelineDepthOrthoSize, depthParams.OtrhograpicSize);
				foamShadowMaterial.SetVector(ID_KW_ShorelineDepthNearFarDistance, new Vector3(-2f, 100f, 102f));
			}
			foamShadowMaterial.SetTexture(ID_KW_ShorelineWaveDisplacement, shorelineWaveDisplacementTex);
			foamShadowMaterial.SetTexture(ID_KW_ShorelineWaveNormal, shorelineWaveNormalTex);
			foamShadowMaterial.SetFloat(ID_KW_ShorelineMapSize, _lastShorelineAreaSize);
			foamShadowMaterial.SetVector(ID_KW_ShorelineAreaPos, _lastShorelinePos);
			bool state = WaterInstance.WindSpeed > 3.01f;
			foamMaterial.SetKeyword(KWS_ShaderConstants.ShorelineKeywords.FOAM_COMPUTE_WATER_OFFSET, state);
			foamShadowMaterial.SetKeyword(KWS_ShaderConstants.ShorelineKeywords.FOAM_COMPUTE_WATER_OFFSET, state);
		}
	}
}
