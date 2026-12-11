using System;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

namespace KWS;

public class KW_FlowMap : MonoBehaviour
{
	[Serializable]
	public class FlowMapData
	{
		[SerializeField]
		public int AreaSize;

		[SerializeField]
		public int TextureSize;
	}

	public WaterBody WaterInstance;

	private Material _flowMaterial;

	private FlowMapData _currentFlowmapData;

	public KWS_CoreUtils.TemporaryRenderTexture _flowmapRT = new KWS_CoreUtils.TemporaryRenderTexture();

	public Texture2D _flowMapTex2D;

	private Texture2D _grayTex;

	private FlowMapData _loadedFlowmapData;

	private Material FlowMaterial
	{
		get
		{
			if (_flowMaterial == null)
			{
				_flowMaterial = KWS_CoreUtils.CreateMaterial(KWS_ShaderConstants.ShaderNames.FlowMapShaderName);
			}
			return _flowMaterial;
		}
	}

	public void Release()
	{
		_flowmapRT.Release();
		KW_Extensions.SafeDestroy(_flowMaterial, _flowMapTex2D, _grayTex);
	}

	private void OnDisable()
	{
		Release();
	}

	public void ClearFlowMap(string GUID)
	{
		string pathToStreamingAssetsFolder = KW_Extensions.GetPathToStreamingAssetsFolder();
		string path = Path.Combine(pathToStreamingAssetsFolder, KWS_Settings.DataPaths.FlowmapFolder, GUID, KWS_Settings.DataPaths.FlowmapTexture + ".gz");
		string path2 = Path.Combine(pathToStreamingAssetsFolder, KWS_Settings.DataPaths.FlowmapFolder, GUID, KWS_Settings.DataPaths.FlowmapData + ".gz");
		if (File.Exists(path))
		{
			File.Delete(path);
		}
		if (File.Exists(path2))
		{
			File.Delete(path2);
		}
		KWS_CoreUtils.ClearRenderTexture(_flowmapRT.rt, ClearFlag.Color, new Color(0.5f, 0.5f, 0.5f, 0.5f));
		WaterInstance.SetTextures(KWS_ShaderConstants.FlowmapID.KW_FlowMapTex, _flowmapRT.rt);
	}

	public void InitializeFlowMapEditorResources(int size, int areaSize)
	{
		if (_flowmapRT.isInitialized && _flowmapRT.rt.width != size)
		{
			KWS_CoreUtils.TemporaryRenderTexture temporaryRenderTexture = new KWS_CoreUtils.TemporaryRenderTexture();
			temporaryRenderTexture.Alloc("_flowmapRT", size, size, 0, GraphicsFormat.R16G16B16A16_SFloat);
			Graphics.Blit(_flowmapRT.rt, temporaryRenderTexture.rt);
			_flowmapRT.Release(unlink: true);
			_flowmapRT = temporaryRenderTexture;
		}
		else
		{
			_flowmapRT.Alloc("_flowmapRT", size, size, 0, GraphicsFormat.R16G16B16A16_SFloat, ClearFlag.Color, new Color(0.5f, 0.5f, 0.5f, 0.5f));
		}
		if (_flowMapTex2D != null)
		{
			RenderTexture active = RenderTexture.active;
			Graphics.Blit(_flowMapTex2D, _flowmapRT.rt);
			RenderTexture.active = active;
			KW_Extensions.SafeDestroy(_flowMapTex2D);
		}
		if (_currentFlowmapData == null)
		{
			_currentFlowmapData = new FlowMapData();
		}
		_currentFlowmapData.AreaSize = areaSize;
		_currentFlowmapData.TextureSize = size;
		WaterInstance.SetTextures(KWS_ShaderConstants.FlowmapID.KW_FlowMapTex, _flowmapRT.rt);
	}

	public void DrawOnFlowMap(Vector3 brushPosition, Vector3 brushMoveDirection, float circleRadius, float brushStrength, bool eraseMode = false)
	{
		float num = (float)_currentFlowmapData.AreaSize / circleRadius;
		Vector2 vector = new Vector2(brushPosition.x / (float)_currentFlowmapData.AreaSize, brushPosition.z / (float)_currentFlowmapData.AreaSize) + Vector2.one * 0.5f;
		if (brushMoveDirection.magnitude < 0.001f)
		{
			brushMoveDirection = Vector3.zero;
		}
		FlowMaterial.SetVector("_MousePos", vector);
		FlowMaterial.SetVector("_Direction", new Vector2(brushMoveDirection.x, brushMoveDirection.z));
		FlowMaterial.SetFloat("_Size", num * 0.75f);
		FlowMaterial.SetFloat("_BrushStrength", brushStrength / (circleRadius * 3f));
		FlowMaterial.SetFloat("isErase", eraseMode ? 1 : 0);
		DrawFlowmapPass(0);
	}

	public void SaveFlowMap(int areaSize, string GUID)
	{
		if (_currentFlowmapData == null)
		{
			_currentFlowmapData = new FlowMapData
			{
				AreaSize = areaSize
			};
		}
		string pathToStreamingAssetsFolder = KW_Extensions.GetPathToStreamingAssetsFolder();
		_flowmapRT.rt.SaveRenderTextureToFile(Path.Combine(pathToStreamingAssetsFolder, KWS_Settings.DataPaths.FlowmapFolder, GUID, KWS_Settings.DataPaths.FlowmapTexture), TextureFormat.RGBAHalf);
		KW_Extensions.SerializeToFile(Path.Combine(pathToStreamingAssetsFolder, KWS_Settings.DataPaths.FlowmapFolder, GUID, KWS_Settings.DataPaths.FlowmapData), _currentFlowmapData);
	}

	public void RedrawFlowMap(int newAreaSize)
	{
		float value = (float)newAreaSize / (float)_currentFlowmapData.AreaSize;
		_currentFlowmapData.AreaSize = newAreaSize;
		FlowMaterial.SetFloat("_UvScale", value);
		DrawFlowmapPass(1);
	}

	private void DrawFlowmapPass(int pass)
	{
		KWS_CoreUtils.TemporaryRenderTexture temporaryRenderTexture = new KWS_CoreUtils.TemporaryRenderTexture("_TempRT", _flowmapRT);
		RenderTexture active = RenderTexture.active;
		Graphics.Blit(_flowmapRT.rt, temporaryRenderTexture.rt, FlowMaterial, pass);
		Graphics.Blit(temporaryRenderTexture.rt, _flowmapRT.rt);
		RenderTexture.active = active;
		temporaryRenderTexture.Release();
	}

	public async Task<bool> ReadFlowMap(string GUID)
	{
		string pathToDepthDataFolder = KW_Extensions.GetPathToStreamingAssetsFolder();
		_loadedFlowmapData = await KW_Extensions.DeserializeFromFile<FlowMapData>(Path.Combine(pathToDepthDataFolder, KWS_Settings.DataPaths.FlowmapFolder, GUID, KWS_Settings.DataPaths.FlowmapData));
		if (_loadedFlowmapData == null || _loadedFlowmapData.AreaSize == 0)
		{
			WaterInstance.SetTextures(KWS_ShaderConstants.FlowmapID.KW_FlowMapTex, GrayScaleTexture());
			Debug.Log("Flow map reading data error. Probably not found flow map file or file version doesn't match with the water version. You need to draw new flow map in 'FlowMap Painter' and save it again.");
			return false;
		}
		_currentFlowmapData = _loadedFlowmapData;
		if (_flowMapTex2D != null)
		{
			KW_Extensions.SafeDestroy(_flowMapTex2D);
		}
		_flowMapTex2D = await KW_Extensions.ReadTextureFromFileAsync(Path.Combine(pathToDepthDataFolder, KWS_Settings.DataPaths.FlowmapFolder, GUID, KWS_Settings.DataPaths.FlowmapTexture), linear: true, FilterMode.Bilinear, TextureWrapMode.Clamp);
		if (_flowMapTex2D == null)
		{
			return false;
		}
		WaterInstance.SetTextures(KWS_ShaderConstants.FlowmapID.KW_FlowMapTex, _flowMapTex2D);
		return true;
	}

	private Texture2D GrayScaleTexture()
	{
		if (_grayTex == null)
		{
			_grayTex = new Texture2D(2, 2, TextureFormat.ARGB32, mipChain: false, linear: true);
			Color[] array = new Color[4];
			array[0] = (array[1] = (array[2] = (array[3] = Color.gray)));
			_grayTex.SetPixels(array);
			_grayTex.Apply();
		}
		return _grayTex;
	}

	public FlowMapData GetFlowMapDataFromFile()
	{
		return _loadedFlowmapData;
	}
}
