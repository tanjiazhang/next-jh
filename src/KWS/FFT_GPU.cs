using System;
using System.Collections.Generic;
using UnityEngine;

namespace KWS;

public class FFT_GPU : MonoBehaviour
{
	public enum SizeSetting
	{
		Size_32 = 0x20,
		Size_64 = 0x40,
		Size_128 = 0x80,
		Size_256 = 0x100,
		Size_512 = 0x200
	}

	public enum LodPrefix
	{
		LOD0,
		LOD1,
		LOD2
	}

	public RenderTexture DisplaceTexture;

	public RenderTexture NormalTexture;

	private RenderTexture spectrumInitRenderTexture;

	private RenderTexture spectrumHeight;

	private RenderTexture spectrumDisplaceX;

	private RenderTexture spectrumDisplaceZ;

	private RenderTexture fftTemp1;

	private RenderTexture fftTemp2;

	private RenderTexture fftTemp3;

	private Material normalComputeMaterial;

	private ComputeShader spectrumShader;

	private ComputeShader shaderFFT;

	private Texture2D texButterfly;

	private float prevWindTurbulence;

	private float prevWindSpeed;

	private float prevWindRotation;

	private float currentHeightDataDomainScale;

	private int kernelSpectrumInit;

	private int kernelSpectrumUpdate;

	private Color[] butterflyColors;

	private bool isInitialized;

	private int ID_DispTex = Shader.PropertyToID("KW_DispTex");

	private int ID_DispTex1 = Shader.PropertyToID("KW_DispTex_LOD1");

	private int ID_DispTex2 = Shader.PropertyToID("KW_DispTex_LOD2");

	private int ID_NormTex = Shader.PropertyToID("KW_NormTex");

	private int ID_LeanTex = Shader.PropertyToID("KW_LeanTex");

	private int ID_NormTex1 = Shader.PropertyToID("KW_NormTex_LOD1");

	private int ID_NormTex2 = Shader.PropertyToID("KW_NormTex_LOD2");

	private int ID_MipCount = Shader.PropertyToID("KW_NormMipCount");

	private int ID_MipCount1 = Shader.PropertyToID("KW_NormMipCount_LOD1");

	private int ID_MipCount2 = Shader.PropertyToID("KW_NormMipCount_LOD2");

	private int ID_FFTDomainSize = Shader.PropertyToID("KW_FFTDomainSize");

	private int ID_FFTDomainSize1 = Shader.PropertyToID("KW_FFTDomainSize_LOD1");

	private int ID_FFTDomainSize2 = Shader.PropertyToID("KW_FFTDomainSize_LOD2");

	private int ID_NormalLod = Shader.PropertyToID("KW_NormalLod");

	public void Release()
	{
		KW_Extensions.SafeDestroy(spectrumShader, shaderFFT, texButterfly, normalComputeMaterial);
		KWS_CoreUtils.ReleaseRenderTextures(spectrumInitRenderTexture, spectrumHeight, spectrumDisplaceX, spectrumDisplaceZ, fftTemp1, fftTemp2, fftTemp3, DisplaceTexture, NormalTexture);
		prevWindTurbulence = -1f;
		prevWindSpeed = -1f;
		prevWindRotation = -1f;
		isInitialized = false;
	}

	private void InitializeResources(int size, int anisoLevel)
	{
		Release();
		spectrumShader = UnityEngine.Object.Instantiate(Resources.Load<ComputeShader>("Common/FFT/Spectrum_GPU"));
		kernelSpectrumInit = spectrumShader.FindKernel("SpectrumInitalize");
		kernelSpectrumUpdate = spectrumShader.FindKernel("SpectrumUpdate");
		shaderFFT = UnityEngine.Object.Instantiate(Resources.Load<ComputeShader>("Common/FFT/ComputeFFT_GPU"));
		normalComputeMaterial = new Material(Shader.Find("KriptoFX/Water/ComputeNormal"));
		texButterfly = new Texture2D(size, Mathf.RoundToInt(Mathf.Log(size, 2f)), TextureFormat.RGBAFloat, mipChain: false, linear: true);
		spectrumInitRenderTexture = new RenderTexture(size, size, 0, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear);
		spectrumInitRenderTexture.enableRandomWrite = true;
		spectrumInitRenderTexture.Create();
		spectrumHeight = new RenderTexture(size, size, 0, RenderTextureFormat.RGFloat, RenderTextureReadWrite.Linear);
		spectrumHeight.enableRandomWrite = true;
		spectrumHeight.Create();
		spectrumDisplaceX = new RenderTexture(size, size, 0, RenderTextureFormat.RGFloat, RenderTextureReadWrite.Linear);
		spectrumDisplaceX.enableRandomWrite = true;
		spectrumDisplaceX.Create();
		spectrumDisplaceZ = new RenderTexture(size, size, 0, RenderTextureFormat.RGFloat, RenderTextureReadWrite.Linear);
		spectrumDisplaceZ.enableRandomWrite = true;
		spectrumDisplaceZ.Create();
		fftTemp1 = new RenderTexture(size, size, 0, RenderTextureFormat.RGFloat);
		fftTemp1.enableRandomWrite = true;
		fftTemp1.Create();
		fftTemp2 = new RenderTexture(size, size, 0, RenderTextureFormat.RGFloat);
		fftTemp2.enableRandomWrite = true;
		fftTemp2.Create();
		fftTemp3 = new RenderTexture(size, size, 0, RenderTextureFormat.RGFloat);
		fftTemp3.enableRandomWrite = true;
		fftTemp3.Create();
		DisplaceTexture = new RenderTexture(size, size, 0, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear);
		DisplaceTexture.enableRandomWrite = true;
		DisplaceTexture.Create();
		NormalTexture = new RenderTexture(size, size, 0, RenderTextureFormat.ARGBHalf, RenderTextureReadWrite.Linear);
		NormalTexture.filterMode = FilterMode.Trilinear;
		NormalTexture.wrapMode = TextureWrapMode.Repeat;
		NormalTexture.useMipMap = true;
		NormalTexture.anisoLevel = anisoLevel;
		InitializeButterfly(size);
		isInitialized = true;
	}

	private void OnDisable()
	{
		Release();
	}

	public void ComputeFFT(LodPrefix lodPrefix, int size, int anisoLevel, float domainSize, float windTurbulence, float windSpeed, float windRotation, float timeOffset, List<Material> waterSharedMaterials)
	{
		if (!isInitialized || DisplaceTexture.width != size || NormalTexture.anisoLevel != anisoLevel)
		{
			InitializeResources(size, anisoLevel);
		}
		if (Mathf.Abs(prevWindTurbulence - windTurbulence) > 0.001f || Mathf.Abs(prevWindSpeed - windSpeed) > 0.01f || Mathf.Abs(prevWindRotation - windRotation) > 0.01f)
		{
			prevWindTurbulence = windTurbulence;
			prevWindSpeed = windSpeed;
			prevWindRotation = windRotation;
			InitializeSpectrum(size, domainSize, windSpeed, windTurbulence, windRotation);
		}
		UpdateSpectrum(size, timeOffset, windRotation);
		DispatchFFT(size, domainSize, windSpeed);
		int num = Mathf.RoundToInt(Mathf.Log(size, 2f)) - 4;
		int num2 = Mathf.RoundToInt(Mathf.Log(size, 2f));
		if (waterSharedMaterials != null)
		{
			foreach (Material waterSharedMaterial in waterSharedMaterials)
			{
				if (!(waterSharedMaterial == null))
				{
					UpdateMaterialParameters(lodPrefix, num, domainSize, num2, waterSharedMaterial);
				}
			}
			return;
		}
		foreach (WaterBody activeWaterInstance in WaterSystem.ActiveWaterInstances)
		{
			if (!activeWaterInstance.UseGlobalWave)
			{
				continue;
			}
			foreach (Material waterSharedMaterial2 in activeWaterInstance.waterSharedMaterials)
			{
				if (!(waterSharedMaterial2 == null))
				{
					UpdateMaterialParameters(lodPrefix, num, domainSize, num2, waterSharedMaterial2);
				}
			}
		}
		foreach (Material waterSharedMaterial3 in WaterSystem.Instance.waterSharedMaterials)
		{
			if (!(waterSharedMaterial3 == null))
			{
				UpdateMaterialParameters(lodPrefix, num, domainSize, num2, waterSharedMaterial3);
			}
		}
	}

	private void UpdateMaterialParameters(LodPrefix lodPrefix, float normalLodSize, float domainSize, float mipCount, Material material)
	{
		switch (lodPrefix)
		{
		case LodPrefix.LOD0:
			material.SetTexture(ID_DispTex, DisplaceTexture);
			material.SetTexture(ID_NormTex, NormalTexture);
			material.SetFloat(ID_FFTDomainSize, domainSize);
			material.SetFloat(ID_NormalLod, normalLodSize);
			material.SetFloat(ID_MipCount, mipCount);
			break;
		case LodPrefix.LOD1:
			material.SetTexture(ID_DispTex1, DisplaceTexture);
			material.SetTexture(ID_NormTex1, NormalTexture);
			material.SetFloat(ID_FFTDomainSize1, domainSize);
			material.SetFloat(ID_MipCount1, mipCount);
			break;
		case LodPrefix.LOD2:
			material.SetTexture(ID_DispTex2, DisplaceTexture);
			material.SetTexture(ID_NormTex2, NormalTexture);
			material.SetFloat(ID_FFTDomainSize2, domainSize);
			material.SetFloat(ID_MipCount2, mipCount);
			break;
		}
	}

	private void UpdateComputeParameters(LodPrefix lodPrefix, float normalLodSize, float domainSize, float mipCount, ComputeShader computeShader, List<int> kernels)
	{
		foreach (int kernel in kernels)
		{
			switch (lodPrefix)
			{
			case LodPrefix.LOD0:
				computeShader.SetTexture(kernel, ID_DispTex, DisplaceTexture);
				computeShader.SetTexture(kernel, ID_NormTex, NormalTexture);
				computeShader.SetFloat(ID_FFTDomainSize, domainSize);
				computeShader.SetFloat(ID_NormalLod, normalLodSize);
				computeShader.SetFloat(ID_MipCount, mipCount);
				break;
			case LodPrefix.LOD1:
				computeShader.SetTexture(kernel, ID_DispTex1, DisplaceTexture);
				computeShader.SetTexture(kernel, ID_NormTex1, NormalTexture);
				computeShader.SetFloat(ID_FFTDomainSize1, domainSize);
				computeShader.SetFloat(ID_MipCount1, mipCount);
				break;
			case LodPrefix.LOD2:
				computeShader.SetTexture(kernel, ID_DispTex2, DisplaceTexture);
				computeShader.SetTexture(kernel, ID_NormTex2, NormalTexture);
				computeShader.SetFloat(ID_FFTDomainSize2, domainSize);
				computeShader.SetFloat(ID_MipCount2, mipCount);
				break;
			}
		}
	}

	private void InitializeButterfly(int size)
	{
		int num = Mathf.RoundToInt(Mathf.Log(size, 2f));
		butterflyColors = new Color[size * num];
		int num2 = 1;
		int num3 = size >> 1;
		for (int i = 0; i < num; i++)
		{
			int num4 = i * size;
			int num5 = 0;
			int num6 = 2 * num2;
			for (int j = 0; j < num3; j++)
			{
				float num7 = 0f;
				for (int k = num5; k < num6; k += 2)
				{
					float f = MathF.PI * 2f * num7 * (float)num3 / (float)size;
					float num8 = Mathf.Cos(f);
					float num9 = Mathf.Sin(f);
					butterflyColors[num4 + k / 2] = new Color(num8, 0f - num9, 0f, 1f);
					butterflyColors[num4 + k / 2 + num2] = new Color(0f - num8, num9, 0f, 1f);
					num7 += 1f;
				}
				num5 += 4 * num2;
				num6 = num5 + 2 * num2;
			}
			num3 >>= 1;
			num2 <<= 1;
		}
		texButterfly.SetPixels(butterflyColors);
		texButterfly.Apply();
	}

	private void InitializeSpectrum(int size, float domainSize, float windSpeed, float windTurbulence, float windRotation)
	{
		spectrumShader.SetInt("size", size);
		spectrumShader.SetFloat("domainSize", domainSize);
		spectrumShader.SetFloats("turbulence", windTurbulence);
		spectrumShader.SetFloat("windSpeed", windSpeed);
		spectrumShader.SetFloat("windRotation", windRotation);
		spectrumShader.SetTexture(kernelSpectrumInit, "resultInit", spectrumInitRenderTexture);
		spectrumShader.Dispatch(kernelSpectrumInit, size / 8, size / 8, 1);
	}

	private void UpdateSpectrum(int size, float timeOffset, float windRotation)
	{
		spectrumShader.SetFloat("time", timeOffset);
		spectrumShader.SetTexture(kernelSpectrumUpdate, "init0", spectrumInitRenderTexture);
		spectrumShader.SetTexture(kernelSpectrumUpdate, "resultHeight", spectrumHeight);
		spectrumShader.SetTexture(kernelSpectrumUpdate, "resultDisplaceX", spectrumDisplaceX);
		spectrumShader.SetTexture(kernelSpectrumUpdate, "resultDisplaceZ", spectrumDisplaceZ);
		spectrumShader.Dispatch(kernelSpectrumUpdate, size / 8, size / 8, 1);
	}

	private void DispatchFFT(int size, float domainSize, float windSpeed)
	{
		RenderTexture active = RenderTexture.active;
		int num = 0;
		switch (size)
		{
		case 32:
			num = 0;
			break;
		case 64:
			num = 2;
			break;
		case 128:
			num = 4;
			break;
		case 256:
			num = 6;
			break;
		case 512:
			num = 8;
			break;
		}
		shaderFFT.SetTexture(num, "inputH", spectrumHeight);
		shaderFFT.SetTexture(num, "inputX", spectrumDisplaceX);
		shaderFFT.SetTexture(num, "inputZ", spectrumDisplaceZ);
		shaderFFT.SetTexture(num, "inputButterfly", texButterfly);
		shaderFFT.SetTexture(num, "output1", fftTemp1);
		shaderFFT.SetTexture(num, "output2", fftTemp2);
		shaderFFT.SetTexture(num, "output3", fftTemp3);
		shaderFFT.Dispatch(num, 1, size, 1);
		shaderFFT.SetTexture(num + 1, "inputH", fftTemp1);
		shaderFFT.SetTexture(num + 1, "inputX", fftTemp2);
		shaderFFT.SetTexture(num + 1, "inputZ", fftTemp3);
		shaderFFT.SetTexture(num + 1, "inputButterfly", texButterfly);
		shaderFFT.SetTexture(num + 1, "output", DisplaceTexture);
		shaderFFT.Dispatch(num + 1, size, 1, 1);
		normalComputeMaterial.SetFloat("KW_FFTDomainSize", domainSize);
		normalComputeMaterial.SetTexture("_DispTex", DisplaceTexture);
		int num2 = Mathf.RoundToInt(Mathf.Log(size, 2f)) - 4;
		normalComputeMaterial.SetFloat("_SizeLog", num2);
		normalComputeMaterial.SetFloat("_WindSpeed", windSpeed);
		Graphics.SetRenderTarget(NormalTexture);
		Graphics.Blit(null, NormalTexture, normalComputeMaterial, 0);
		RenderTexture.active = active;
	}
}
