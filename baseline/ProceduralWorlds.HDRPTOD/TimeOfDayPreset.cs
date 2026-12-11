using System;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

namespace ProceduralWorlds.HDRPTOD;

[Serializable]
public class TimeOfDayPreset
{
	public string PresetName;

	public Texture2D PresetImage;

	public bool RenameEnabled;

	public bool ReplaceImageEnabled;

	[Range(0f, 24f)]
	public float TimeOfDay = 10f;

	[Range(0f, 360f)]
	public float DirectionY;

	public VolumetricClouds.CloudPresets CloudPreset = VolumetricClouds.CloudPresets.Cloudy;

	[Range(0.01f, 10f)]
	public float GlobalLightIntensityMultiplier = 1f;

	[Range(0.01f, 10f)]
	public float GlobalAmbientIntensityMultiplier = 1f;

	[Range(0.001f, 15f)]
	public float GlobalNearFogMultiplier = 1f;

	[Range(0.001f, 15f)]
	public float GlobalFarFogMultiplier = 1f;

	[Range(0.001f, 2f)]
	public float GlobalFogHeightMultiplier = 1f;

	public void ApplyPreset(HDRPTimeOfDay timeOfDay)
	{
		if (timeOfDay != null)
		{
			HDRPTimeOfDayProfile timeOfDayProfile = timeOfDay.TimeOfDayProfile;
			if (timeOfDayProfile != null)
			{
				timeOfDayProfile.TimeOfDayData.m_cloudPresets = CloudPreset;
				timeOfDayProfile.TimeOfDayData.m_globalLightMultiplier = GlobalLightIntensityMultiplier;
				timeOfDayProfile.TimeOfDayData.m_ambientIntensityMultiplier = GlobalAmbientIntensityMultiplier;
				timeOfDayProfile.TimeOfDayData.m_globalFogMultiplier = GlobalNearFogMultiplier;
				timeOfDayProfile.TimeOfDayData.m_globalFogDistanceMultiplier = GlobalFarFogMultiplier;
				timeOfDayProfile.TimeOfDayData.m_globalFogHeightMultiplier = GlobalFogHeightMultiplier;
				timeOfDay.TimeOfDay = TimeOfDay;
				timeOfDay.DirectionY = DirectionY;
				Debug.Log("Preset: " + PresetName + " applied successfully.");
			}
		}
	}

	public TimeOfDayPreset(HDRPTimeOfDay timeOfDay, int countId)
	{
		if (timeOfDay != null)
		{
			PresetName = "New Preset " + countId;
			PresetImage = null;
			TimeOfDay = timeOfDay.TimeOfDay;
			DirectionY = timeOfDay.DirectionY;
			HDRPTimeOfDayProfile timeOfDayProfile = timeOfDay.TimeOfDayProfile;
			if (timeOfDayProfile != null)
			{
				CloudPreset = timeOfDayProfile.TimeOfDayData.m_cloudPresets;
				GlobalLightIntensityMultiplier = timeOfDayProfile.TimeOfDayData.m_globalLightMultiplier;
				GlobalAmbientIntensityMultiplier = timeOfDayProfile.TimeOfDayData.m_ambientIntensityMultiplier;
				GlobalNearFogMultiplier = timeOfDayProfile.TimeOfDayData.m_globalFogMultiplier;
				GlobalFarFogMultiplier = timeOfDayProfile.TimeOfDayData.m_globalFogDistanceMultiplier;
				GlobalFogHeightMultiplier = timeOfDayProfile.TimeOfDayData.m_globalFogHeightMultiplier;
			}
		}
	}

	public TimeOfDayPreset()
	{
	}
}
