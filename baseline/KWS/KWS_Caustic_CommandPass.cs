using System.IO;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace KWS;

public class KWS_Caustic_CommandPass
{
	private KWS_CoreUtils.TemporaryRenderTexture _causticLod0 = new KWS_CoreUtils.TemporaryRenderTexture();

	private KWS_CoreUtils.TemporaryRenderTexture _causticLod1 = new KWS_CoreUtils.TemporaryRenderTexture();

	private KWS_CoreUtils.TemporaryRenderTexture _causticLod2 = new KWS_CoreUtils.TemporaryRenderTexture();

	private KWS_CoreUtils.TemporaryRenderTexture _causticLod3 = new KWS_CoreUtils.TemporaryRenderTexture();

	private Texture2D _depthTex;

	private Material _causticComputeMaterial;

	private Material _causticDecalMaterial;

	private Mesh _causticMesh;

	private Mesh _decalMesh;

	private Mesh _fastCausticMesh;

	private RenderTargetIdentifier _colorBuffer;

	private KW_WaterOrthoDepth.OrthoDepthParams _depthParams;

	private int _currentMeshResolution;

	private KW_Extensions.AsyncInitializingStatusEnum _depthTextureInitStatus;

	private static Vector4 LodSettings = new Vector4(10f, 20f, 40f, 80f);

	public void InitializeTextures()
	{
		int causticTextureSize = WaterSystem.Instance.CausticTextureSize;
		_causticLod0.Alloc("causticLod0", causticTextureSize, causticTextureSize, 0, GraphicsFormat.R8_UNorm, useMipMap: true, useRandomWrite: false, TextureDimension.Tex2D, autoGenerateMips: true, 3);
		_causticLod1.Alloc("causticLod1", causticTextureSize, causticTextureSize, 0, GraphicsFormat.R8_UNorm, useMipMap: true, useRandomWrite: false, TextureDimension.Tex2D, autoGenerateMips: true, 3);
		_causticLod2.Alloc("causticLod2", causticTextureSize, causticTextureSize, 0, GraphicsFormat.R8_UNorm);
		_causticLod3.Alloc("causticLod3", causticTextureSize, causticTextureSize, 0, GraphicsFormat.R8_UNorm);
	}

	public RenderTargetIdentifier GetTargetColorBuffer()
	{
		return _causticLod0.rt;
	}

	public void InitializeMaterials()
	{
		if (_causticComputeMaterial == null)
		{
			_causticComputeMaterial = KWS_CoreUtils.CreateMaterial(KWS_ShaderConstants.ShaderNames.CausticComputeShaderName);
			WaterSystem.Instance.AddMaterialToWaterRendering(_causticComputeMaterial);
		}
		if (_causticDecalMaterial == null)
		{
			_causticDecalMaterial = KWS_CoreUtils.CreateMaterial(KWS_CoreUtils.GetShaderNameForPipeline(KWS_ShaderConstants.ShaderNames.CausticDecalShaderName));
			WaterSystem.Instance.AddMaterialToWaterRendering(_causticDecalMaterial);
		}
	}

	public void Initialize(RenderTargetIdentifier colorBuffer)
	{
		_colorBuffer = colorBuffer;
		if (!_causticLod0.isInitialized || WaterSystem.Instance.CausticTextureSize != _causticLod0.rt.width)
		{
			InitializeTextures();
		}
		InitializeMaterials();
	}

	public void Execute(Camera cam, CommandBuffer cmd)
	{
		Transform transform = cam.transform;
		if ((cam.cullingMask & 0x10) != 0)
		{
			ComputeCaustic(transform, cmd);
			DrawCausticDecal(cmd, transform);
		}
	}

	public void Release()
	{
		_causticLod0.Release();
		_causticLod1.Release();
		_causticLod2.Release();
		_causticLod3.Release();
		KW_Extensions.SafeDestroy(_depthTex, _causticComputeMaterial, _causticDecalMaterial, _causticMesh, _fastCausticMesh, _decalMesh);
		_currentMeshResolution = 0;
		_depthTextureInitStatus = KW_Extensions.AsyncInitializingStatusEnum.NonInitialized;
		this.WaterLog("Release", KW_Extensions.WaterLogMessageType.Release);
	}

	private async void LoadDepthTexture(string GUID, CommandBuffer cmd, WaterBody _waterInstance)
	{
		string pathToStreamingAssetsFolder = KW_Extensions.GetPathToStreamingAssetsFolder();
		string pathToDepthTex = Path.Combine(pathToStreamingAssetsFolder, KWS_Settings.DataPaths.CausticFolder, GUID, KWS_Settings.DataPaths.CausticDepthTexture);
		_depthParams = await KW_Extensions.DeserializeFromFile<KW_WaterOrthoDepth.OrthoDepthParams>(Path.Combine(pathToStreamingAssetsFolder, KWS_Settings.DataPaths.CausticFolder, GUID, KWS_Settings.DataPaths.CausticDepthData));
		if (_depthParams != null)
		{
			if (_depthTex == null)
			{
				_depthTex = await KW_Extensions.ReadTextureFromFileAsync(pathToDepthTex);
			}
			UpdateDepthTextureParams(cmd, _waterInstance);
			_depthTextureInitStatus = KW_Extensions.AsyncInitializingStatusEnum.Initialized;
		}
		else
		{
			_depthTextureInitStatus = KW_Extensions.AsyncInitializingStatusEnum.Failed;
		}
	}

	private void ComputeCaustic(Transform camT, CommandBuffer cmd)
	{
		if (_currentMeshResolution != WaterSystem.Instance.CausticMeshResolution)
		{
			_causticMesh = GeneratePlane(_causticMesh, WaterSystem.Instance.CausticMeshResolution, 1.2f);
		}
		Vector3 position = camT.position;
		Vector3 forward = camT.forward;
		WaterSystem.Instance.GetWaterRenderingMaterials().SetKeywords((KWS_ShaderConstants.CausticKeywords.USE_CAUSTIC_FILTERING, WaterSystem.Instance.UseCausticBicubicInterpolation));
		WaterSystem.Instance.GetWaterRenderingMaterials().SetFloats((KWS_ShaderConstants.CausticID.KW_CaustisStrength, WaterSystem.Instance.CausticStrength), (KWS_ShaderConstants.CausticID.KW_CausticDepthScale, WaterSystem.Instance.CausticDepthScale));
		RenderLod(cmd, position, forward, LodSettings.x, _causticLod0.rt);
		if (WaterSystem.Instance.CausticActiveLods > 1)
		{
			RenderLod(cmd, position, forward, LodSettings.y, _causticLod1.rt);
		}
		if (WaterSystem.Instance.CausticActiveLods > 2)
		{
			RenderLod(cmd, position, forward, LodSettings.z, _causticLod2.rt);
		}
		if (WaterSystem.Instance.CausticActiveLods > 3)
		{
			RenderLod(cmd, position, forward, LodSettings.w, _causticLod3.rt);
		}
	}

	private void RenderLod(CommandBuffer cmd, Vector3 camPos, Vector3 camDir, float lodSize, RenderTexture target)
	{
		Vector3 vector = camPos + camDir * lodSize * 0.5f;
		cmd.SetGlobalFloat(KWS_ShaderConstants.CausticID.KW_MeshScale, lodSize);
		cmd.SetGlobalVector(KWS_ShaderConstants.CausticID.KW_CausticCameraOffset, vector);
		KWS_SPR_CoreUtils.SetRenderTarget(cmd, target, ClearFlag.Color, Color.clear);
		cmd.DrawMesh(_causticMesh, Matrix4x4.identity, _causticComputeMaterial, 0);
	}

	private void DrawCausticDecal(CommandBuffer cmd, Transform camT)
	{
		Vector3 position = camT.position;
		Vector3 forward = camT.forward;
		float num = LodSettings[WaterSystem.Instance.CausticActiveLods - 1] * 2f;
		Vector3 pos = position;
		Vector3 vector = forward * 0.5f;
		bool item = false;
		WaterSystem.Instance.GetWaterRenderingMaterials().SetTextures((KWS_ShaderConstants.CausticID.KW_CausticLod0, _causticLod0.rt), (KWS_ShaderConstants.CausticID.KW_CausticLod1, _causticLod1.rt), (KWS_ShaderConstants.CausticID.KW_CausticLod2, _causticLod2.rt), (KWS_ShaderConstants.CausticID.KW_CausticLod3, _causticLod3.rt));
		WaterSystem.Instance.GetWaterRenderingMaterials().SetVectors((KWS_ShaderConstants.CausticID.KW_CausticLodSettings, LodSettings), (KWS_ShaderConstants.CausticID.KW_CausticLodOffset, vector), (KWS_ShaderConstants.CausticID.KW_CausticLodPosition, position));
		WaterSystem.Instance.GetWaterRenderingMaterials().SetFloats((KWS_ShaderConstants.CausticID.KW_DecalScale, num));
		WaterSystem.Instance.GetWaterRenderingMaterials().SetKeywords((KWS_ShaderConstants.CausticKeywords.USE_LOD1, WaterSystem.Instance.CausticActiveLods == 2), (KWS_ShaderConstants.CausticKeywords.USE_LOD2, WaterSystem.Instance.CausticActiveLods == 3), (KWS_ShaderConstants.CausticKeywords.USE_LOD3, WaterSystem.Instance.CausticActiveLods == 4), (KWS_ShaderConstants.CausticKeywords.USE_DEPTH_SCALE, item));
		_causticDecalMaterial.SetFloat(KWS_ShaderConstants.CausticID.KW_CaustisStrength, WaterSystem.Instance.CausticStrength);
		if (WaterSystem.Instance.UseCausticDispersion)
		{
			float num2 = 1f - (float)(Mathf.RoundToInt(Mathf.Log((float)WaterSystem.Instance.FFT_SimulationSize, 2f)) - 5) / 4f;
			if (num2 > 0.1f)
			{
				num2 = Mathf.Lerp(num2 * 0.25f, num2, (float)WaterSystem.Instance.CausticTextureSize / 1024f);
				_causticDecalMaterial.SetFloat(KWS_ShaderConstants.CausticID.KW_CausticDispersionStrength, num2);
			}
		}
		_causticDecalMaterial.SetKeyword(KWS_ShaderConstants.CausticKeywords.USE_DISPERSION, WaterSystem.Instance.UseCausticDispersion);
		Matrix4x4 matrix = Matrix4x4.TRS(pos, Quaternion.identity, new Vector3(num, 50f, num));
		if (_decalMesh == null)
		{
			GenerateDecalMesh();
		}
		KWS_SPR_CoreUtils.SetRenderTarget(cmd, _colorBuffer);
		cmd.DrawMesh(_decalMesh, matrix, _causticDecalMaterial);
	}

	private void UpdateDepthTextureParams(CommandBuffer cmd, WaterBody _waterInstance)
	{
		_waterInstance.SetTextures(cmd, (KWS_ShaderConstants.CausticID.KW_CausticDepthTex, _depthTex));
		_waterInstance.SetFloats(cmd, (KWS_ShaderConstants.CausticID.KW_CausticDepthOrthoSize, _depthParams.OtrhograpicSize));
		Vector3 vector = new Vector3(KWS_Settings.Caustic.CausticCameraDepth_Near, KWS_Settings.Caustic.CausticCameraDepth_Far, KWS_Settings.Caustic.CausticCameraDepth_Far - KWS_Settings.Caustic.CausticCameraDepth_Near);
		Vector3 vector2 = new Vector3(_depthParams.PositionX, _depthParams.PositionY, _depthParams.PositionZ);
		_waterInstance.SetVectors(cmd, (KWS_ShaderConstants.CausticID.KW_CausticDepth_Near_Far_Dist, vector), (KWS_ShaderConstants.CausticID.KW_CausticDepthPos, vector2));
	}

	private Mesh GeneratePlane(Mesh mesh, int meshResolution, float scale)
	{
		_currentMeshResolution = meshResolution;
		if (mesh == null)
		{
			mesh = new Mesh();
			mesh.hideFlags = HideFlags.DontSave;
			mesh.indexFormat = IndexFormat.UInt32;
		}
		Vector3[] array = new Vector3[(meshResolution + 1) * (meshResolution + 1)];
		Vector2[] array2 = new Vector2[array.Length];
		int[] array3 = new int[meshResolution * meshResolution * 6];
		int num = 0;
		for (int i = 0; i <= meshResolution; i++)
		{
			int num2 = 0;
			while (num2 <= meshResolution)
			{
				array[num] = new Vector3((float)num2 * scale / (float)meshResolution - 0.5f * scale, (float)i * scale / (float)meshResolution - 0.5f * scale, 0f);
				array2[num] = new Vector2((float)num2 * scale / (float)meshResolution, (float)i * scale / (float)meshResolution);
				num2++;
				num++;
			}
		}
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		while (num5 < meshResolution)
		{
			int num6 = 0;
			while (num6 < meshResolution)
			{
				array3[num3] = num4;
				array3[num3 + 3] = (array3[num3 + 2] = num4 + 1);
				array3[num3 + 4] = (array3[num3 + 1] = num4 + meshResolution + 1);
				array3[num3 + 5] = num4 + meshResolution + 2;
				num6++;
				num3 += 6;
				num4++;
			}
			num5++;
			num4++;
		}
		mesh.Clear();
		mesh.vertices = array;
		mesh.uv = array2;
		mesh.triangles = array3;
		return mesh;
	}

	private void GenerateDecalMesh()
	{
		Vector3[] vertices = new Vector3[8]
		{
			new Vector3(-0.5f, -0.5f, -0.5f),
			new Vector3(0.5f, -0.5f, -0.5f),
			new Vector3(0.5f, 0.5f, -0.5f),
			new Vector3(-0.5f, 0.5f, -0.5f),
			new Vector3(-0.5f, 0.5f, 0.5f),
			new Vector3(0.5f, 0.5f, 0.5f),
			new Vector3(0.5f, -0.5f, 0.5f),
			new Vector3(-0.5f, -0.5f, 0.5f)
		};
		int[] triangles = new int[36]
		{
			0, 2, 1, 0, 3, 2, 2, 3, 4, 2,
			4, 5, 1, 2, 5, 1, 5, 6, 0, 7,
			4, 0, 4, 3, 5, 4, 7, 5, 7, 6,
			0, 6, 7, 0, 1, 6
		};
		if (_decalMesh == null)
		{
			_decalMesh = new Mesh();
			_decalMesh.hideFlags = HideFlags.DontSave;
		}
		_decalMesh.Clear();
		_decalMesh.vertices = vertices;
		_decalMesh.triangles = triangles;
		_decalMesh.RecalculateNormals();
	}
}
