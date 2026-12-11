using System;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace ProceduralWorlds.HDRPTOD;

[Serializable]
public class HDRPTimeOfDayVolumeComponenets
{
	public VisualEnvironment m_visualEnvironment;

	public PhysicallyBasedSky m_physicallyBasedSky;

	public CloudLayer m_cloudLayer;

	public VolumetricClouds m_volumetricClouds;

	public GlobalIllumination m_globalIllumination;

	public Fog m_fog;

	public Exposure m_exposure;

	public ScreenSpaceReflection m_screenSpaceReflection;

	public ScreenSpaceRefraction m_screenSpaceRefraction;

	public ContactShadows m_contactShadows;

	public MicroShadowing m_microShadowing;

	public IndirectLightingController m_indirectLightingController;

	public HDShadowSettings m_shadows;

	public bool Validated(out string failedObject)
	{
		failedObject = "Unknown";
		if (m_visualEnvironment == null)
		{
			failedObject = "m_visualEnvironment";
			return false;
		}
		if (m_physicallyBasedSky == null)
		{
			failedObject = "m_physicallyBasedSky";
			return false;
		}
		if (m_cloudLayer == null)
		{
			failedObject = "m_cloudLayer";
			return false;
		}
		if (m_volumetricClouds == null)
		{
			failedObject = "m_volumetricClouds";
			return false;
		}
		if (m_globalIllumination == null)
		{
			failedObject = "m_globalIllumination";
			return false;
		}
		if (m_fog == null)
		{
			failedObject = "m_fog";
			return false;
		}
		if (m_exposure == null)
		{
			failedObject = "m_exposure";
			return false;
		}
		if (m_screenSpaceReflection == null)
		{
			failedObject = "m_screenSpaceReflection";
			return false;
		}
		if (m_screenSpaceRefraction == null)
		{
			failedObject = "m_screenSpaceRefraction";
			return false;
		}
		if (m_contactShadows == null)
		{
			failedObject = "m_contactShadows";
			return false;
		}
		if (m_microShadowing == null)
		{
			failedObject = "m_microShadowing";
			return false;
		}
		if (m_shadows == null)
		{
			failedObject = "m_shadows";
			return false;
		}
		if (m_indirectLightingController == null)
		{
			failedObject = "m_indirectLightingController";
			return false;
		}
		failedObject = null;
		return true;
	}

	public void AssignComponents(VolumeProfile profile)
	{
		if (profile != null)
		{
			profile.TryGet<VisualEnvironment>(out m_visualEnvironment);
			profile.TryGet<PhysicallyBasedSky>(out m_physicallyBasedSky);
			profile.TryGet<CloudLayer>(out m_cloudLayer);
			profile.TryGet<VolumetricClouds>(out m_volumetricClouds);
			profile.TryGet<GlobalIllumination>(out m_globalIllumination);
			profile.TryGet<Fog>(out m_fog);
			profile.TryGet<Exposure>(out m_exposure);
			profile.TryGet<ScreenSpaceReflection>(out m_screenSpaceReflection);
			profile.TryGet<ScreenSpaceRefraction>(out m_screenSpaceRefraction);
			profile.TryGet<ContactShadows>(out m_contactShadows);
			profile.TryGet<MicroShadowing>(out m_microShadowing);
			profile.TryGet<IndirectLightingController>(out m_indirectLightingController);
			profile.TryGet<HDShadowSettings>(out m_shadows);
		}
	}
}
