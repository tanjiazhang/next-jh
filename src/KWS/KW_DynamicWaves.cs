using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace KWS;

public class KW_DynamicWaves : MonoBehaviour
{
	private class WavesData
	{
		public KWS_CoreUtils.TemporaryRenderTexture DataRT = new KWS_CoreUtils.TemporaryRenderTexture();

		public KWS_CoreUtils.TemporaryRenderTexture NormalRT = new KWS_CoreUtils.TemporaryRenderTexture();

		public RenderBuffer[] MRT = new RenderBuffer[2];

		public Vector3 WorldOffset;

		public int ID;
	}

	private const string dynamicWavesShaderName = "Hidden/KriptoFX/KWS/DynamicWaves";

	private string keyword_UseRainEffect = "KW_USE_RAIN_EFFECT";

	private WavesData[] wavesData = new WavesData[3];

	private CommandBuffer cmd;

	private int frameNumber;

	private int currentDrawIdx;

	private float[] drawPointsX = new float[KW_WaterDynamicScripts.DefaultInteractWavesCapacity];

	private float[] drawPointsY = new float[KW_WaterDynamicScripts.DefaultInteractWavesCapacity];

	private float[] drawPointsSize = new float[KW_WaterDynamicScripts.DefaultInteractWavesCapacity];

	private float[] drawPointsForce = new float[KW_WaterDynamicScripts.DefaultInteractWavesCapacity];

	public Mesh GridVBO;

	private Material dynamicWavesMaterial;

	public KWS_CoreUtils.TemporaryRenderTexture dynamicObjectsRT = new KWS_CoreUtils.TemporaryRenderTexture();

	private Vector3[] vertices;

	private List<Vector2> forces;

	private List<Vector3> uv;

	private int[] triangles;

	private int lastWidth;

	private int lastHeight;

	private float rainLeftFramesBeforeSpawn;

	public RenderTexture rt1;

	public RenderTexture rt2;

	private float interactiveWaterCurrentTime;

	private Vector3 lastInteractPos;

	private Vector3 lastInteractOffset;

	public Vector3 InteractPos;

	private Vector2 shorelineWavesLastDepthPos = new Vector3(float.MaxValue, 0f);

	private float lastWaterLevel = float.MaxValue;

	private void InitializeTextures(int width, int height)
	{
		for (int i = 0; i < 3; i++)
		{
			if (wavesData[i] == null)
			{
				wavesData[i] = new WavesData();
			}
			wavesData[i].DataRT.Alloc("dynamicWavesDataRT", width, height, 0, GraphicsFormat.R32_SFloat);
			wavesData[i].NormalRT.Alloc("dynamicWavesNormalRT", width, height, 0, GraphicsFormat.R16G16_SFloat);
			wavesData[i].MRT[0] = wavesData[i].DataRT.rt.colorBuffer;
			wavesData[i].MRT[1] = wavesData[i].NormalRT.rt.colorBuffer;
			wavesData[i].ID = i + 1;
		}
		dynamicObjectsRT.Alloc("dynamicObjectsRT", width, height, 0, GraphicsFormat.R16_SFloat);
		rt1 = dynamicObjectsRT.rt;
		lastWidth = width;
		lastHeight = height;
	}

	private void InitializeMaterials()
	{
	}

	private void OnDisable()
	{
		for (int i = 0; i < 3; i++)
		{
			if (wavesData[i] != null)
			{
				wavesData[i].DataRT.Release();
				wavesData[i].NormalRT.Release();
				wavesData[i].WorldOffset = Vector3.zero;
			}
		}
		KW_Extensions.SafeDestroy(dynamicWavesMaterial, GridVBO);
		dynamicObjectsRT.Release();
		lastWidth = 0;
		lastHeight = 0;
		currentDrawIdx = 0;
		drawPointsX = new float[KW_WaterDynamicScripts.DefaultInteractWavesCapacity];
		drawPointsY = new float[KW_WaterDynamicScripts.DefaultInteractWavesCapacity];
		drawPointsSize = new float[KW_WaterDynamicScripts.DefaultInteractWavesCapacity];
		drawPointsForce = new float[KW_WaterDynamicScripts.DefaultInteractWavesCapacity];
	}

	public void Release()
	{
		OnDisable();
	}

	private void IncreaseDrawArray()
	{
		int num = (int)((float)drawPointsX.Length * 1.5f);
		Array.Resize(ref drawPointsX, num);
		Array.Resize(ref drawPointsY, num);
		Array.Resize(ref drawPointsSize, num);
		Array.Resize(ref drawPointsForce, num);
		KW_Extensions.SafeDestroy(GridVBO);
		CreateGridVBO(num);
	}

	public void AddPositionToDrawArray(Vector3 areaPos, Vector3 position, float size, float force, float areaSize)
	{
		if (currentDrawIdx >= drawPointsX.Length)
		{
			IncreaseDrawArray();
		}
		areaSize *= 0.5f;
		position -= areaPos;
		drawPointsX[currentDrawIdx] = position.x / areaSize * 0.5f + 0.5f;
		drawPointsY[currentDrawIdx] = position.z / areaSize * 0.5f + 0.5f;
		drawPointsSize[currentDrawIdx] = size;
		drawPointsForce[currentDrawIdx] = force;
		currentDrawIdx++;
	}

	private Vector3 ComputeAreaSimulationJitter(float offset)
	{
		float f = Time.time * (float)UnityEngine.Random.Range(20, 60);
		float num = Mathf.Sin(f);
		float num2 = Mathf.Cos(f);
		return new Vector3(offset * num, 0f, offset * num2);
	}

	public void RenderWaves(Camera currentCamera, int fps, int areaSize, int pixelsPerMeter, float propagationSpeed, float rainStrength)
	{
		int a = pixelsPerMeter * areaSize;
		a = Mathf.Min(a, 2048);
		if (lastWidth != a || lastHeight != a || wavesData[0] == null)
		{
			InitializeTextures(a, a);
		}
		if (GridVBO == null)
		{
			CreateGridVBO(KW_WaterDynamicScripts.DefaultInteractWavesCapacity);
		}
		if (dynamicWavesMaterial == null)
		{
			dynamicWavesMaterial = KWS_CoreUtils.CreateMaterial("Hidden/KriptoFX/KWS/DynamicWaves");
		}
		int endIdx;
		KW_InteractWithWater[] interactScriptsInArea = KW_WaterDynamicScripts.GetInteractScriptsInArea(InteractPos, areaSize, out endIdx);
		InteractPos = KW_Extensions.GetRelativeToCameraAreaPos(currentCamera, areaSize, currentCamera.transform.position.y);
		InteractPos += ComputeAreaSimulationJitter(5f / (float)a);
		for (int i = 0; i < endIdx; i++)
		{
			KW_InteractWithWater kW_InteractWithWater = interactScriptsInArea[i];
			float force = kW_InteractWithWater.GetForce();
			float intersectionSize = kW_InteractWithWater.GetIntersectionSize();
			AddPositionToDrawArray(InteractPos, kW_InteractWithWater.t.position + kW_InteractWithWater.Offset, intersectionSize, force, areaSize);
		}
		UpdateVBO(areaSize);
		foreach (WaterBody activeWaterInstance in WaterSystem.ActiveWaterInstances)
		{
			if (activeWaterInstance.UseDynamicWaves)
			{
				activeWaterInstance.SetFloats((KWS_ShaderConstants.DynamicWaves.KW_DynamicWavesAreaSize, areaSize));
				activeWaterInstance.SetVectors((KWS_ShaderConstants.DynamicWaves.KW_DynamicWavesWorldPos, InteractPos));
				activeWaterInstance.SetTextures(KWS_ShaderConstants.DynamicWaves.KW_DynamicObjectsMap, dynamicObjectsRT.rt);
			}
		}
		dynamicWavesMaterial.SetVector(KWS_ShaderConstants.DynamicWaves.KW_DynamicWavesWorldPos, InteractPos);
		dynamicWavesMaterial.SetFloat(KWS_ShaderConstants.DynamicWaves.KW_DynamicWavesAreaSize, areaSize);
		dynamicWavesMaterial.SetTexture(KWS_ShaderConstants.DynamicWaves.KW_DynamicObjectsMap, dynamicObjectsRT.rt);
		Vector3 offset = (InteractPos - lastInteractPos) / areaSize;
		if ((double)rainStrength > 0.001)
		{
			float value = Mathf.Lerp(0.9999999f, 0.9992f, rainStrength);
			dynamicWavesMaterial.SetFloat("KW_DynamicWavesRainThreshold", value);
			float value2 = Mathf.Lerp(0.05f, 0.25f, Mathf.Pow(rainStrength, 5f));
			dynamicWavesMaterial.SetFloat("KW_DynamicWavesRainStrength", value2);
			dynamicWavesMaterial.EnableKeyword(keyword_UseRainEffect);
		}
		else
		{
			dynamicWavesMaterial.DisableKeyword(keyword_UseRainEffect);
		}
		DrawInstancedArrayToTexture(dynamicObjectsRT.rt, dynamicWavesMaterial);
		UpdateDynamicWavesLod(wavesData[0], wavesData[1], wavesData[2], areaSize, propagationSpeed, offset);
		lastInteractPos = InteractPos;
		lastInteractOffset = offset;
	}

	private void UpdateDynamicWavesLod(WavesData data1, WavesData data2, WavesData data3, int areaSize, float pixelSpeed, Vector3 offset)
	{
		WavesData wavesData;
		WavesData wavesData2;
		WavesData wavesData3;
		if (frameNumber == 0)
		{
			wavesData = data1;
			wavesData2 = data2;
			wavesData3 = data3;
		}
		else if (frameNumber == 1)
		{
			wavesData = data2;
			wavesData2 = data3;
			wavesData3 = data1;
		}
		else
		{
			wavesData = data3;
			wavesData2 = data1;
			wavesData3 = data2;
		}
		frameNumber++;
		if (frameNumber > 2)
		{
			frameNumber = 0;
		}
		wavesData3.WorldOffset = offset;
		dynamicWavesMaterial.SetFloat(KWS_ShaderConstants.DynamicWaves.KW_InteractiveWavesPixelSpeed, pixelSpeed);
		dynamicWavesMaterial.SetTexture(KWS_ShaderConstants.DynamicWaves._PrevTex, wavesData.DataRT.rt);
		dynamicWavesMaterial.SetVector(KWS_ShaderConstants.DynamicWaves.KW_AreaOffset, offset);
		dynamicWavesMaterial.SetVector(KWS_ShaderConstants.DynamicWaves.KW_LastAreaOffset, wavesData2.WorldOffset + offset);
		RenderTexture active = RenderTexture.active;
		Graphics.SetRenderTarget(wavesData3.MRT, wavesData3.DataRT.rt.depthBuffer);
		Graphics.Blit(wavesData2.DataRT.rt, dynamicWavesMaterial, 1);
		RenderTexture.active = active;
		foreach (WaterBody activeWaterInstance in WaterSystem.ActiveWaterInstances)
		{
			if (activeWaterInstance.UseDynamicWaves)
			{
				activeWaterInstance.SetTextures((KWS_ShaderConstants.DynamicWaves.KW_DynamicWaves, wavesData3.DataRT.rt), (KWS_ShaderConstants.DynamicWaves.KW_DynamicWavesPrev, wavesData2.DataRT.rt), (KWS_ShaderConstants.DynamicWaves.KW_DynamicWavesNormal, wavesData3.NormalRT.rt), (KWS_ShaderConstants.DynamicWaves.KW_DynamicWavesNormalPrev, wavesData2.NormalRT.rt));
				activeWaterInstance.SetFloats((KWS_ShaderConstants.DynamicWaves.KW_DynamicWavesAreaSize, areaSize));
			}
		}
		dynamicWavesMaterial.SetFloat(KWS_ShaderConstants.DynamicWaves.KW_InteractiveWavesAreaSize, areaSize);
		dynamicWavesMaterial.SetTexture(KWS_ShaderConstants.DynamicWaves.KW_DynamicWaves, wavesData3.DataRT.rt);
		dynamicWavesMaterial.SetTexture(KWS_ShaderConstants.DynamicWaves.KW_DynamicWavesPrev, wavesData2.DataRT.rt);
		dynamicWavesMaterial.SetTexture(KWS_ShaderConstants.DynamicWaves.KW_DynamicWavesNormal, wavesData3.NormalRT.rt);
		dynamicWavesMaterial.SetTexture(KWS_ShaderConstants.DynamicWaves.KW_DynamicWavesNormalPrev, wavesData2.NormalRT.rt);
		dynamicWavesMaterial.SetFloat(KWS_ShaderConstants.DynamicWaves.KW_DynamicWavesAreaSize, areaSize);
		rt2 = wavesData3.DataRT.rt;
	}

	private void DrawInstancedArrayToTexture(RenderTexture rt, Material mat)
	{
		if (cmd == null)
		{
			cmd = new CommandBuffer
			{
				name = "Water.DynamicWavesObjects"
			};
		}
		cmd.Clear();
		cmd.SetRenderTarget(rt);
		cmd.ClearRenderTarget(clearDepth: false, clearColor: true, Color.clear);
		cmd.DrawMesh(GridVBO, Matrix4x4.identity, mat, 0, 0);
		Graphics.ExecuteCommandBuffer(cmd);
	}

	private void UpdateVBO(int areaSize)
	{
		int num = 0;
		for (int i = 0; i < currentDrawIdx; i++)
		{
			float num2 = 2f * drawPointsSize[i] / (float)areaSize;
			float num3 = num2 / 2f;
			vertices[num].x = drawPointsX[i] - num3;
			vertices[num].y = drawPointsY[i] - num2 * 0.28867513f;
			vertices[num + 1].x = drawPointsX[i];
			vertices[num + 1].y = drawPointsY[i] + num2 * 0.57735026f;
			vertices[num + 2].x = drawPointsX[i] + num3;
			vertices[num + 2].y = drawPointsY[i] - num2 * 0.28867513f;
			List<Vector2> list = forces;
			int index = num;
			List<Vector2> list2 = forces;
			int index2 = num + 1;
			Vector2 vector = (forces[num + 2] = drawPointsForce[i] * Vector2.one);
			Vector2 value = (list2[index2] = vector);
			list[index] = value;
			num += 3;
		}
		int num4 = vertices.Length;
		Vector2 zero = Vector2.zero;
		for (int j = num; j < num4; j++)
		{
			vertices[j] = zero;
		}
		GridVBO.vertices = vertices;
		GridVBO.SetUVs(1, forces);
		currentDrawIdx = 0;
	}

	private void CreateGridVBO(int trisCount)
	{
		GridVBO = new Mesh();
		vertices = new Vector3[trisCount * 3];
		forces = new List<Vector2>();
		uv = new List<Vector3>();
		triangles = new int[vertices.Length];
		for (int i = 0; i < vertices.Length; i += 3)
		{
			float num = (float)i / (float)vertices.Length;
			vertices[i] = new Vector3(num, num);
			vertices[i + 1] = new Vector3(1f / (float)trisCount + num, num);
			vertices[i + 2] = new Vector3(num, 1f / (float)trisCount + num);
			uv.Add(new Vector3(1f, 0f, 0f));
			uv.Add(new Vector3(0f, 1f, 0f));
			uv.Add(new Vector3(0f, 0f, 1f));
			forces.Add(Vector2.zero);
			forces.Add(Vector2.zero);
			forces.Add(Vector2.zero);
			triangles[i] = i;
			triangles[i + 1] = i + 1;
			triangles[i + 2] = i + 2;
		}
		GridVBO.vertices = vertices;
		GridVBO.triangles = triangles;
		GridVBO.SetUVs(0, uv);
		GridVBO.MarkDynamic();
	}
}
