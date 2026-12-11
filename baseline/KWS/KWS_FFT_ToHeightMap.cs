using Unity.Collections;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace KWS;

public class KWS_FFT_ToHeightMap : MonoBehaviour
{
	public struct FFTHeightData
	{
		public float height;

		public Vector3 normal;
	}

	public delegate void HeightDataHandler();

	private Material dataHeightMaterial;

	public RenderTexture temp;

	private KWS_CoreUtils.TemporaryRenderTexture HeighDataTexture = new KWS_CoreUtils.TemporaryRenderTexture();

	public Mesh heightDataMesh;

	private ComputeShader computeShader;

	private ComputeBuffer computeBuffer;

	private NativeArray<FFTHeightData> rawHeightData;

	private float currentHeightDataDomainScale;

	private int lastSize;

	private float waterHeight;

	private bool isHeightDataUpdated;

	public event HeightDataHandler IsDataReadCompleted;

	public void Release()
	{
		KW_Extensions.SafeDestroy(dataHeightMaterial, heightDataMesh);
		HeighDataTexture.Release();
		if (computeBuffer != null)
		{
			computeBuffer.Release();
		}
		lastSize = 0;
		isHeightDataUpdated = false;
	}

	public void InitializeMaterials()
	{
		if (dataHeightMaterial == null)
		{
			dataHeightMaterial = KWS_CoreUtils.CreateMaterial(KWS_CoreUtils.GetShaderNameForPipeline("Hidden/KriptoFX/KWS/FFT_ToHeightMap"));
			WaterSystem.Instance.AddMaterialToWaterRendering(dataHeightMaterial);
		}
	}

	private void InitializeResources(int size)
	{
		HeighDataTexture.Alloc("HeighDataRT", size, size, 0, GraphicsFormat.R16_SFloat);
		if (computeShader == null)
		{
			computeShader = (ComputeShader)Resources.Load("Common/FFT/ComputeFFT_Height");
		}
		int stride = 16;
		computeBuffer = new ComputeBuffer(size * size, stride);
		computeShader.SetTexture(0, "RawHeightDataTex", (RenderTexture)HeighDataTexture);
		computeShader.SetBuffer(0, "RawHeightData", computeBuffer);
		GeneratePlane(size, 1.1f);
		InitializeMaterials();
		lastSize = size;
		isHeightDataUpdated = false;
	}

	public KW_WaterSurfaceData GetWaterSurfaceData(Vector3 worldPosition)
	{
		if (!isHeightDataUpdated)
		{
			return new KW_WaterSurfaceData
			{
				IsActualDataReady = true,
				Position = worldPosition,
				Normal = Vector3.up
			};
		}
		float num = currentHeightDataDomainScale;
		float num2 = (worldPosition.x + num * 0.5f) % num;
		float num3 = (worldPosition.z + num * 0.5f) % num;
		if (num2 < 0f)
		{
			num2 = num + num2;
		}
		if (num3 < 0f)
		{
			num3 = num + num3;
		}
		num2 = (float)HeighDataTexture.rt.width * (num2 / num);
		num3 = (float)HeighDataTexture.rt.height * (num3 / num);
		int num4 = (int)num2 + HeighDataTexture.rt.height * (int)num3;
		if (!rawHeightData.IsCreated || num4 > rawHeightData.Length - 1)
		{
			return new KW_WaterSurfaceData
			{
				Position = worldPosition,
				Normal = Vector3.up
			};
		}
		FFTHeightData fFTHeightData = rawHeightData[num4];
		Vector3 position = new Vector3(worldPosition.x, fFTHeightData.height + waterHeight, worldPosition.z);
		return new KW_WaterSurfaceData
		{
			IsActualDataReady = true,
			Position = position,
			Normal = fFTHeightData.normal
		};
	}

	public void UpdateHeightData(int size, float domainScale, float _waterHeight)
	{
		waterHeight = _waterHeight;
		if (size != lastSize || currentHeightDataDomainScale != domainScale)
		{
			InitializeResources(size);
		}
		currentHeightDataDomainScale = domainScale;
		Graphics.SetRenderTarget(HeighDataTexture.rt);
		GL.Clear(clearDepth: false, clearColor: true, Color.black);
		dataHeightMaterial.SetFloat("KW_FFT_DomainScale", domainScale);
		dataHeightMaterial.SetVector("KW_FFT_CameraPosition", base.transform.position);
		dataHeightMaterial.SetPass(0);
		Graphics.DrawMeshNow(heightDataMesh, Matrix4x4.identity);
		Graphics.SetRenderTarget(null);
		isHeightDataUpdated = false;
		computeShader.SetFloat("RawHeightDataSize", size);
		computeShader.Dispatch(0, size / 8, size / 8, 1);
		AsyncGPUReadback.Request(computeBuffer, OnCompleteGPUReadback);
	}

	private void OnCompleteGPUReadback(AsyncGPUReadbackRequest request)
	{
		if (request.hasError)
		{
			Debug.Log("FFT HeightData GPU readback error detected.");
		}
		else if (request.done)
		{
			rawHeightData = request.GetData<FFTHeightData>();
			isHeightDataUpdated = true;
			this.IsDataReadCompleted?.Invoke();
		}
	}

	private void GeneratePlane(int meshResolution, float scale, bool useXZplane = true)
	{
		if (heightDataMesh == null)
		{
			heightDataMesh = new Mesh();
			heightDataMesh.indexFormat = IndexFormat.UInt32;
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
				if (useXZplane)
				{
					array[num] = new Vector3((float)num2 * scale / (float)meshResolution - 0.5f * scale, 0f, (float)i * scale / (float)meshResolution - 0.5f * scale);
				}
				else
				{
					array[num] = new Vector3((float)num2 * scale / (float)meshResolution - 0.5f * scale, (float)i * scale / (float)meshResolution - 0.5f * scale, 0f);
				}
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
		heightDataMesh.Clear();
		heightDataMesh.vertices = array;
		heightDataMesh.uv = array2;
		heightDataMesh.triangles = array3;
	}
}
