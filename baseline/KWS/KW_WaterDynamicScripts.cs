using System;
using System.Collections.Generic;
using UnityEngine;

namespace KWS;

public static class KW_WaterDynamicScripts
{
	public static List<Light> ActiveLights = new List<Light>();

	public static int DefaultInteractWavesCapacity = 2;

	private static List<KW_InteractWithWater> interactScripts = new List<KW_InteractWithWater>(DefaultInteractWavesCapacity);

	private static KW_InteractWithWater[] nearScripts = new KW_InteractWithWater[DefaultInteractWavesCapacity];

	public static int DefaultBuoyancyCapacity = 2;

	private static List<KW_Buoyancy> buoyancyScripts = new List<KW_Buoyancy>(DefaultBuoyancyCapacity);

	public static void AddInteractScript(KW_InteractWithWater script)
	{
		if (!interactScripts.Contains(script))
		{
			interactScripts.Add(script);
		}
	}

	public static void RemoveInteractScript(KW_InteractWithWater script)
	{
		if (interactScripts.Contains(script))
		{
			interactScripts.Remove(script);
		}
	}

	public static KW_InteractWithWater[] GetInteractScriptsInArea(Vector3 areaPos, int areaSize, out int endIdx)
	{
		if (interactScripts.Count > nearScripts.Length)
		{
			Array.Resize(ref nearScripts, (int)((float)interactScripts.Count * 1.5f));
		}
		int num = 0;
		foreach (KW_InteractWithWater interactScript in interactScripts)
		{
			if (Vector3.Distance(interactScript.t.position, areaPos) < (float)areaSize)
			{
				nearScripts[num] = interactScript;
				num++;
			}
		}
		endIdx = num;
		return nearScripts;
	}

	public static void AddBuoyancyScript(KW_Buoyancy script)
	{
		if (!buoyancyScripts.Contains(script))
		{
			buoyancyScripts.Add(script);
		}
	}

	public static void RemoveBuoyancyScript(KW_Buoyancy script)
	{
		if (buoyancyScripts.Contains(script))
		{
			buoyancyScripts.Remove(script);
		}
	}

	public static List<KW_Buoyancy> GetBuoyancyScripts()
	{
		return buoyancyScripts;
	}

	public static bool IsRequiredBuoyancyRendering()
	{
		return buoyancyScripts.Count > 0;
	}
}
