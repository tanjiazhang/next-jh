using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace KWS;

[ExecuteAlways]
public class KWS_WaterPassHandler : MonoBehaviour
{
	private enum PassFlag
	{
		DepthNormalCustomPass = 1,
		VolumetricLightingCustomPass = 2,
		CausticDecalCustomPass = 4,
		ScreenSpaceReflectionCustomPass = 8,
		OffscreenRenderingCustomPass = 0x10,
		UnderwaterCustomPass = 0x20,
		DrawToDepthCustomPass = 0x40
	}

	private CustomPassVolume volumeAfterOpaque;

	private CustomPassVolume volumeBeforePreRefraction;

	private CustomPassVolume volumeBeforeTransparent;

	private CustomPassVolume volumeBeforePostProcess;

	private GameObject volumeAfterOpaqueGO;

	private GameObject volumeBeforePreRefractionGO;

	private GameObject volumeBeforeTransparentGO;

	private GameObject volumeBeforePostProcessGO;

	private KW_MaskDepthNormalCustomPass maskDepthNormalCustomPass;

	private KWS_VolumetricLightRTing_CustomPass volumetricLightingCustomPass;

	private KW_CausticDecal_CustomPass causticDecalCustomPass;

	private KW_ScreenSpaceReflection_CustomPass screenSpaceReflectionCustomPass;

	private KW_OffscreenRendering_CustomPass offscreenRenderingCustomPass;

	private KW_Underwater_CustomPass underwaterCustomPass;

	private KW_DrawToDepth_CustomPass drawToDepthCustomPass;

	public void OnEnable()
	{
		Initialize();
	}

	public void OnDisable()
	{
		KW_Extensions.SafeDestroy(volumeAfterOpaqueGO, volumeBeforePreRefractionGO, volumeBeforeTransparentGO, volumeBeforePostProcessGO);
		if (maskDepthNormalCustomPass != null && maskDepthNormalCustomPass.IsInitialized)
		{
			maskDepthNormalCustomPass.Release();
		}
		if (underwaterCustomPass != null && underwaterCustomPass.IsInitialized)
		{
			underwaterCustomPass.Release();
		}
		if (volumetricLightingCustomPass != null && volumetricLightingCustomPass.IsInitialized)
		{
			volumetricLightingCustomPass.Release();
		}
		if (causticDecalCustomPass != null && causticDecalCustomPass.IsInitialized)
		{
			causticDecalCustomPass.Release();
		}
		if (screenSpaceReflectionCustomPass != null && screenSpaceReflectionCustomPass.IsInitialized)
		{
			screenSpaceReflectionCustomPass.Release();
		}
		if (offscreenRenderingCustomPass != null && offscreenRenderingCustomPass.IsInitialized)
		{
			offscreenRenderingCustomPass.Release();
		}
		if (drawToDepthCustomPass != null && drawToDepthCustomPass.IsInitialized)
		{
			drawToDepthCustomPass.Release();
		}
	}

	public void OnBeginCameraRendering(ScriptableRenderContext ctx, Camera cam)
	{
		UpdateWaterPasses(cam);
	}

	private void Initialize()
	{
		if (volumeAfterOpaque == null)
		{
			volumeAfterOpaqueGO = new GameObject("HDRP_WaterVolume_AfterOpaque")
			{
				hideFlags = HideFlags.DontSave
			};
			volumeAfterOpaqueGO.transform.parent = base.transform;
			volumeAfterOpaque = volumeAfterOpaqueGO.AddComponent<CustomPassVolume>();
			volumeAfterOpaque.injectionPoint = CustomPassInjectionPoint.AfterOpaqueDepthAndNormal;
		}
		if (volumeBeforePreRefraction == null)
		{
			volumeBeforePreRefractionGO = new GameObject("HDRP_WaterVolume_BeforePreRefraction")
			{
				hideFlags = HideFlags.DontSave
			};
			volumeBeforePreRefractionGO.transform.parent = base.transform;
			volumeBeforePreRefraction = volumeBeforePreRefractionGO.AddComponent<CustomPassVolume>();
			volumeBeforePreRefraction.injectionPoint = CustomPassInjectionPoint.BeforePreRefraction;
		}
		if (volumeBeforeTransparent == null)
		{
			volumeBeforeTransparentGO = new GameObject("HDRP_WaterVolume_BeforeTransparent")
			{
				hideFlags = HideFlags.DontSave
			};
			volumeBeforeTransparentGO.transform.parent = base.transform;
			volumeBeforeTransparent = volumeBeforeTransparentGO.AddComponent<CustomPassVolume>();
			volumeBeforeTransparent.injectionPoint = CustomPassInjectionPoint.BeforeTransparent;
		}
		if (volumeBeforePostProcess == null)
		{
			volumeBeforePostProcessGO = new GameObject("HDRP_WaterVolume_BeforePostProcess")
			{
				hideFlags = HideFlags.DontSave
			};
			volumeBeforePostProcessGO.transform.parent = base.transform;
			volumeBeforePostProcess = volumeBeforePostProcessGO.AddComponent<CustomPassVolume>();
			volumeBeforePostProcess.injectionPoint = CustomPassInjectionPoint.BeforePostProcess;
		}
	}

	public static bool NeedDepthNormalCustomPass(WaterBody WaterInstance)
	{
		if (!WaterInstance.UseVolumetricLight && !WaterInstance.UseCausticEffect)
		{
			return WaterInstance.UseUnderwaterEffect;
		}
		return true;
	}

	private void UpdateWaterPasses(Camera cam)
	{
		Vector2Int cameraScreenSizeLimited = KWS_CoreUtils.GetCameraScreenSizeLimited(cam);
		KWS_RTHandles.SetReferenceSize(cameraScreenSizeLimited.x, cameraScreenSizeLimited.y, MSAASamples.None);
		int num = 0;
		if (WaterSystem.Instance.UseOffscreenRendering)
		{
			num |= 0x10;
		}
		foreach (WaterBody activeWaterInstance in WaterSystem.ActiveWaterInstances)
		{
			if (NeedDepthNormalCustomPass(activeWaterInstance))
			{
				num |= 1;
			}
			if (activeWaterInstance.UseVolumetricLight)
			{
				num |= 2;
			}
			if (activeWaterInstance.UseCausticEffect && WaterSystem.Instance.UseCausticEffect)
			{
				num |= 4;
			}
			if (WaterSystem.Instance.ReflectionMode == WaterSystem.ReflectionModeEnum.ScreenSpaceReflection)
			{
				num |= 8;
			}
			if (activeWaterInstance.UseUnderwaterEffect)
			{
				num |= 0x20;
			}
			if (activeWaterInstance.DrawToPosteffectsDepth)
			{
				num |= 0x40;
			}
		}
		if ((num & 1) != 0 && maskDepthNormalCustomPass == null)
		{
			maskDepthNormalCustomPass = (KW_MaskDepthNormalCustomPass)volumeAfterOpaque.AddPassOfType<KW_MaskDepthNormalCustomPass>();
		}
		if (maskDepthNormalCustomPass != null)
		{
			maskDepthNormalCustomPass.enabled = (num & 1) != 0;
		}
		if ((num & 2) != 0)
		{
			_ = volumetricLightingCustomPass;
		}
		if (volumetricLightingCustomPass != null)
		{
			volumetricLightingCustomPass.enabled = (num & 2) != 0;
		}
		if ((num & 4) != 0 && causticDecalCustomPass == null)
		{
			causticDecalCustomPass = (KW_CausticDecal_CustomPass)volumeBeforePreRefraction.AddPassOfType<KW_CausticDecal_CustomPass>();
		}
		if (causticDecalCustomPass != null)
		{
			causticDecalCustomPass.enabled = (num & 4) != 0;
		}
		if ((num & 8) != 0 && screenSpaceReflectionCustomPass == null)
		{
			screenSpaceReflectionCustomPass = (KW_ScreenSpaceReflection_CustomPass)volumeBeforeTransparent.AddPassOfType<KW_ScreenSpaceReflection_CustomPass>();
		}
		if (screenSpaceReflectionCustomPass != null)
		{
			screenSpaceReflectionCustomPass.enabled = (num & 8) != 0;
		}
		if ((num & 0x10) != 0 && offscreenRenderingCustomPass == null)
		{
			offscreenRenderingCustomPass = (KW_OffscreenRendering_CustomPass)volumeBeforeTransparent.AddPassOfType<KW_OffscreenRendering_CustomPass>();
		}
		if (offscreenRenderingCustomPass != null)
		{
			offscreenRenderingCustomPass.enabled = (num & 0x10) != 0;
		}
		if ((num & 0x20) != 0 && underwaterCustomPass == null)
		{
			underwaterCustomPass = (KW_Underwater_CustomPass)volumeBeforePostProcess.AddPassOfType<KW_Underwater_CustomPass>();
		}
		if (underwaterCustomPass != null)
		{
			underwaterCustomPass.enabled = (num & 0x20) != 0;
		}
		if ((num & 0x40) != 0 && drawToDepthCustomPass == null)
		{
			drawToDepthCustomPass = (KW_DrawToDepth_CustomPass)volumeBeforePostProcess.AddPassOfType<KW_DrawToDepth_CustomPass>();
		}
		if (drawToDepthCustomPass != null)
		{
			drawToDepthCustomPass.enabled = (num & 0x40) != 0;
		}
	}
}
