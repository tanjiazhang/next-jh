using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;

namespace ProceduralWorlds.HDRPTOD;

[Serializable]
public class InteriorControllerManagerData
{
	public bool m_useInteriorControllers = true;

	public bool m_refreshControllerSystemsOnWeatherStart = true;

	public bool m_useAudioReverb = true;

	public AudioReverbPreset m_exteriorReverbPreset = AudioReverbPreset.Forest;

	public List<HDRPTimeOfDayInteriorController> m_controllers = new List<HDRPTimeOfDayInteriorController>();

	public List<VisualEffect> m_visualEffects = new List<VisualEffect>();

	public AudioReverbFilter m_reverbFilter;

	public Vector4 m_defaultParticleCollisionSettings = new Vector4(0f, 0f, 0f, 0f);

	public const string CollisionSettingsID = "CollisionSettings";

	public const string CollisionPositionSettingsID = "CollisionPositionSettings";

	public void AssignVisualEffects(List<VisualEffect> visualEffects)
	{
		m_visualEffects.Clear();
		m_visualEffects.AddRange(visualEffects);
	}

	public bool Apply(bool value, bool inMainBounds, HDRPTimeOfDayInteriorController controller, HDRPTimeOfDayComponents components, bool weatherActive, UnderwaterOverrideData underwaterData, bool isUnderwater)
	{
		SetReverbFilter(inMainBounds, controller, underwaterData, isUnderwater);
		if (weatherActive)
		{
			SetFogInvert(inMainBounds, components, controller);
			if (controller != null)
			{
				switch (controller.m_controllerData.m_onEnterRenderMode)
				{
				case InteriorParticleRenderMode.Disable:
					SetVisualEffectsState(value, controller);
					break;
				case InteriorParticleRenderMode.BoxCollision:
					SetWeatherParticleCollisions(value, controller);
					break;
				}
			}
			else
			{
				SetVisualEffectsState(value, controller);
				SetWeatherParticleCollisions(value, controller);
			}
		}
		return value;
	}

	public bool CheckControllers(out bool inMainBounds, out HDRPTimeOfDayInteriorController controller)
	{
		inMainBounds = false;
		controller = null;
		if (m_useInteriorControllers)
		{
			int num = -1;
			foreach (HDRPTimeOfDayInteriorController controller2 in m_controllers)
			{
				if (controller2.IsInBounds() && controller2.Priority > num)
				{
					num = controller2.Priority;
					controller = controller2;
					inMainBounds = controller.IsInBounds(checkMainBounds: true);
				}
			}
			return controller != null;
		}
		return false;
	}

	public void GetAllControllers()
	{
		m_controllers.Clear();
		m_controllers.AddRange(UnityEngine.Object.FindObjectsOfType<HDRPTimeOfDayInteriorController>());
	}

	public void AddController(HDRPTimeOfDayInteriorController controller)
	{
		if (!m_controllers.Contains(controller))
		{
			m_controllers.Add(controller);
		}
	}

	public void RemoveController(HDRPTimeOfDayInteriorController controller)
	{
		if (m_controllers.Contains(controller))
		{
			m_controllers.Remove(controller);
		}
	}

	public void SetupAudioReverb(Transform camera)
	{
		if (!(camera != null))
		{
			return;
		}
		AudioReverbFilter audioReverbFilter = camera.GetComponent<AudioReverbFilter>();
		if (m_useAudioReverb)
		{
			if (audioReverbFilter == null)
			{
				audioReverbFilter = camera.gameObject.AddComponent<AudioReverbFilter>();
			}
			audioReverbFilter.reverbPreset = m_exteriorReverbPreset;
			m_reverbFilter = audioReverbFilter;
		}
		else if (audioReverbFilter != null)
		{
			UnityEngine.Object.DestroyImmediate(audioReverbFilter);
		}
	}

	public void SetFogInvert(bool value, HDRPTimeOfDayComponents components, HDRPTimeOfDayInteriorController controller)
	{
		if (!(components.m_localVolumetricFog != null))
		{
			return;
		}
		if (controller != null && controller.m_controllerData.m_blendFog)
		{
			components.m_localVolumetricFog.parameters.invertFade = value;
			if (value)
			{
				Vector3 localFogBlendRange = GetLocalFogBlendRange(controller.Bounds.size, controller.m_controllerData.m_fogFadeAmount, components);
				components.m_localVolumetricFog.parameters.negativeFade = (value ? localFogBlendRange : new Vector3(0.005f, 0.005f, 0.005f));
				components.m_localVolumetricFog.parameters.positiveFade = (value ? localFogBlendRange : new Vector3(0.005f, 0.005f, 0.005f));
			}
			else
			{
				Vector3 localFogBlendRange2 = GetLocalFogBlendRange(Vector3.one, 1f, components);
				components.m_localVolumetricFog.parameters.negativeFade = localFogBlendRange2;
				components.m_localVolumetricFog.parameters.positiveFade = localFogBlendRange2;
			}
		}
		else
		{
			Vector3 localFogBlendRange3 = GetLocalFogBlendRange(Vector3.one, 1f, components);
			components.m_localVolumetricFog.parameters.invertFade = false;
			components.m_localVolumetricFog.parameters.negativeFade = localFogBlendRange3;
			components.m_localVolumetricFog.parameters.positiveFade = localFogBlendRange3;
		}
	}

	public void SetVisualEffectsState(bool value, HDRPTimeOfDayInteriorController controller)
	{
		foreach (VisualEffect visualEffect in m_visualEffects)
		{
			if (controller != null && visualEffect != null)
			{
				if (controller.m_controllerData.m_onEnterRenderMode == InteriorParticleRenderMode.Disable)
				{
					if (value)
					{
						visualEffect.Stop();
						visualEffect.enabled = false;
					}
					else
					{
						visualEffect.Play();
						visualEffect.enabled = true;
					}
				}
			}
			else
			{
				visualEffect.enabled = true;
				visualEffect.Play();
			}
		}
	}

	public void SetReverbFilter(bool value, HDRPTimeOfDayInteriorController controller, UnderwaterOverrideData underwaterData, bool isUnderwater)
	{
		if (m_useAudioReverb && m_reverbFilter != null)
		{
			if (controller != null)
			{
				m_reverbFilter.reverbPreset = (value ? controller.m_controllerData.m_interiorReverbPreset : m_exteriorReverbPreset);
			}
			else
			{
				m_reverbFilter.reverbPreset = m_exteriorReverbPreset;
			}
			if (underwaterData.m_useUnderwaterReverb && isUnderwater)
			{
				m_reverbFilter.reverbPreset = AudioReverbPreset.Underwater;
			}
		}
	}

	public void SetWeatherParticleCollisions(bool value, HDRPTimeOfDayInteriorController controller)
	{
		foreach (VisualEffect visualEffect in m_visualEffects)
		{
			visualEffect.enabled = true;
			visualEffect.Play();
			if (visualEffect.HasVector4("CollisionSettings"))
			{
				if (controller != null)
				{
					if (value)
					{
						if (controller.m_controllerData.m_useBoundsSettings)
						{
							visualEffect.SetVector4("CollisionSettings", controller.Bounds.size);
						}
						else
						{
							visualEffect.SetVector4("CollisionSettings", controller.m_controllerData.m_particleCollisionSettings);
						}
					}
					else
					{
						visualEffect.SetVector4("CollisionSettings", m_defaultParticleCollisionSettings);
					}
				}
				else
				{
					visualEffect.SetVector4("CollisionSettings", m_defaultParticleCollisionSettings);
				}
			}
			if (visualEffect.HasVector3("CollisionPositionSettings") && controller != null && value)
			{
				if (controller.m_controllerData.m_useBoundsSettings)
				{
					visualEffect.SetVector3("CollisionPositionSettings", controller.transform.position);
				}
				else
				{
					visualEffect.SetVector3("CollisionPositionSettings", controller.MainCamera.position);
				}
			}
		}
	}

	public Vector3 GetLocalFogBlendRange(Vector3 controlerSize, float multiplier, HDRPTimeOfDayComponents components)
	{
		return new Vector3(controlerSize.x / components.m_localVolumetricFog.parameters.size.x, controlerSize.y / components.m_localVolumetricFog.parameters.size.y, controlerSize.z / components.m_localVolumetricFog.parameters.size.z) / multiplier;
	}
}
