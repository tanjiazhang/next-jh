using System.Collections.Generic;
using UnityEngine;

namespace ProceduralWorlds.HDRPTOD;

public class HDRPTimeOfDayPresetProfile : ScriptableObject
{
	public List<TimeOfDayPreset> TimeOfDayPresets = new List<TimeOfDayPreset>();

	public void CreatePreset(HDRPTimeOfDay timeOfDay)
	{
		int count = TimeOfDayPresets.Count;
		TimeOfDayPresets.Add(new TimeOfDayPreset(timeOfDay, count));
		Debug.Log("New preset has been saved successfuly");
	}

	public void ApplyPreset(HDRPTimeOfDay timeOfDay, int presetIndex)
	{
		GetPresetByIndex(presetIndex)?.ApplyPreset(timeOfDay);
	}

	public void ApplyPreset(HDRPTimeOfDay timeOfDay, string presetName)
	{
		GetPresetByName(presetName)?.ApplyPreset(timeOfDay);
	}

	private TimeOfDayPreset GetPresetByName(string presetName)
	{
		for (int i = 0; i < TimeOfDayPresets.Count; i++)
		{
			if (TimeOfDayPresets[i].PresetName == presetName)
			{
				return TimeOfDayPresets[i];
			}
		}
		Debug.LogWarning("Preset named: " + presetName + " could not found. Please make sure the preset profile contains the preset you are looking for.");
		return null;
	}

	private TimeOfDayPreset GetPresetByIndex(int presetIndex)
	{
		int num = TimeOfDayPresets.Count - 1;
		if (presetIndex >= 0 && presetIndex <= num)
		{
			return TimeOfDayPresets[presetIndex];
		}
		Debug.LogWarning("Preset index: " + presetIndex + " could not found or was out of range please make sure the index you are looking for is within the range of 0 - " + num);
		return null;
	}
}
