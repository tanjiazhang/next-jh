using System;

namespace ProceduralWorlds.HDRPTOD;

[Serializable]
public class RTLightOptimization : IComparable<RTLightOptimization>
{
	public HDRPTimeOfDayLightComponent Component;

	public bool RTCheckEnabled;

	public float Distance { get; set; }

	public int CompareTo(RTLightOptimization other)
	{
		if (other == null)
		{
			return 1;
		}
		return Distance.CompareTo(other.Distance);
	}
}
