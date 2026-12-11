using System;
using UnityEngine;

namespace KWS;

[Serializable]
[ExecuteAlways]
public class FFTGPURender : MonoBehaviour
{
	public const float DomainSize = 10f;

	private const float DomainSize_LOD1 = 40f;

	private const float DomainSize_LOD2 = 160f;

	public FFT_GPU.SizeSetting FFT_SimulationSize = FFT_GPU.SizeSetting.Size_256;

	public bool UseMultipleSimulations;

	public float WindSpeed = 1.5f;

	public float WindRotation;

	public float WindTurbulence = 0.75f;

	public float TimeScale = 1f;

	public bool UseAnisotropicFiltering;

	private FFT_GPU _fft_lod0;

	private FFT_GPU _fft_lod1;

	private FFT_GPU _fft_lod2;

	private KWS_FFT_ToHeightMap _fft_HeightData;

	private bool isMultipleFFTSimInitialized;

	public FFT_GPU fft_lod0
	{
		get
		{
			if (_fft_lod0 == null)
			{
				_fft_lod0 = base.gameObject.AddComponent<FFT_GPU>();
			}
			return _fft_lod0;
		}
	}

	public FFT_GPU fft_lod1
	{
		get
		{
			if (_fft_lod1 == null)
			{
				_fft_lod1 = base.gameObject.AddComponent<FFT_GPU>();
			}
			return _fft_lod1;
		}
	}

	public FFT_GPU fft_lod2
	{
		get
		{
			if (_fft_lod2 == null)
			{
				_fft_lod2 = base.gameObject.AddComponent<FFT_GPU>();
			}
			return _fft_lod2;
		}
	}

	public KWS_FFT_ToHeightMap fft_HeightData
	{
		get
		{
			if (_fft_HeightData == null)
			{
				_fft_HeightData = base.gameObject.AddComponent<KWS_FFT_ToHeightMap>();
				_fft_HeightData.IsDataReadCompleted += delegate
				{
					isBuoyancyDataReadCompleted = true;
				};
			}
			return _fft_HeightData;
		}
	}

	public bool isBuoyancyDataReadCompleted { get; set; }

	public void UpdateFFT_HeightData(bool UseMultipleSimulations)
	{
		int size = (UseMultipleSimulations ? 256 : 64);
		fft_HeightData.UpdateHeightData(size, UseMultipleSimulations ? 160f : 10f, base.transform.position.y);
	}

	public KW_WaterSurfaceData GetWaterSurfaceData(Vector3 worldPosition)
	{
		if (!isBuoyancyDataReadCompleted)
		{
			return new KW_WaterSurfaceData
			{
				IsActualDataReady = false,
				Position = worldPosition,
				Normal = Vector3.up
			};
		}
		return fft_HeightData.GetWaterSurfaceData(worldPosition);
	}

	public async void RenderFFT(bool useMultipleSimulations, WaterBody waterBody)
	{
		float num = KW_Extensions.TotalTime();
		num *= TimeScale;
		float windTurbulence = Mathf.Lerp(0.05f, 0.5f, WindTurbulence);
		int fFT_SimulationSize = (int)FFT_SimulationSize;
		float t = (float)(Mathf.RoundToInt(Mathf.Log(fFT_SimulationSize, 2f)) - 5) / 4f;
		float num2 = Mathf.Lerp(num, num, WindTurbulence);
		num2 = Mathf.Lerp(num2, num2 * 0.6f, t);
		fft_lod0.ComputeFFT(FFT_GPU.LodPrefix.LOD0, fFT_SimulationSize, UseAnisotropicFiltering ? KWS_Settings.Water.MaxNormalsAnisoLevel : 0, 10f, windTurbulence, Mathf.Clamp(WindSpeed, 0f, 2f), WindRotation * (MathF.PI / 180f), num2, (waterBody == null) ? null : waterBody.GetWaterRenderingMaterials());
		if (useMultipleSimulations)
		{
			isMultipleFFTSimInitialized = true;
			int size = ((FFT_SimulationSize == FFT_GPU.SizeSetting.Size_512) ? 128 : 64);
			fft_lod1.ComputeFFT(FFT_GPU.LodPrefix.LOD1, size, 0, 40f, windTurbulence, Mathf.Clamp(WindSpeed, 0f, 6f), WindRotation * (MathF.PI / 180f), num * 0.9f, (waterBody == null) ? null : waterBody.GetWaterRenderingMaterials());
			fft_lod2.ComputeFFT(FFT_GPU.LodPrefix.LOD2, size, 0, 160f, windTurbulence, Mathf.Clamp(WindSpeed, 0f, 40f), WindRotation * (MathF.PI / 180f), num * 0.4f, (waterBody == null) ? null : waterBody.GetWaterRenderingMaterials());
		}
		else if (isMultipleFFTSimInitialized)
		{
			KW_Extensions.SafeDestroy(fft_lod1, fft_lod2);
			isMultipleFFTSimInitialized = false;
		}
	}

	public void ReleaseCommonResources()
	{
		if (_fft_lod0 != null)
		{
			_fft_lod0.Release();
		}
		if (_fft_lod1 != null)
		{
			_fft_lod1.Release();
		}
		if (_fft_lod2 != null)
		{
			_fft_lod2.Release();
		}
		if (_fft_HeightData != null)
		{
			_fft_HeightData.Release();
		}
	}
}
